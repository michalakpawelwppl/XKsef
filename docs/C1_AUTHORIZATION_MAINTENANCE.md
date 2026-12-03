# 3F-C1 — protokół autoryzacji i utrzymania

> **Formalne zamknięcie 3F-C1 — 2026-12-03.** Właściciel zaakceptował i zamknął pakiet, C1.1–C1.6, A01/A02 oraz R01–R04. Poniższe wcześniejsze zapisy o oczekiwaniu na odbiór i niezamkniętym pakiecie pozostają historią sprzed tej decyzji.
>
> Nowy formalny baseline: **4555/4555** (.NET 3978, GUS offline 13, React 400, Playwright 164), 0 błędów/pominięć; macierz MARS/RCSI 112/112 jest zawarta w tych wynikach. Przyrost +234 względem historycznego formalnego 4321 i +92 względem implementacji C1 4463. Diagnostyka R05 potwierdziła TRX i logi, bez kolejnej pełnej regresji i bez doliczania pomiarów.
>
> Pierwotny niezależny audyt: 0 Critical/High/Medium, 2 Low, obsłużone w R01/R02. R03/R04 to dodatkowe zadania testowe. Właściciel zaakceptował ograniczenie R03: brak deterministycznego anulowania dokładnie wewnątrz natywnego APPLOCK_MODE; pozostałe scenariusze przeszły, mapowanie wyjątków w tym oknie potwierdzono analizą kodu. Ograniczenie nie blokuje odbioru; nie planujemy teraz dodatkowej instrumentacji wyłącznie w tym celu.
>
> **R05 pozostaje nienaprawione — wariant B zaakceptowany.** To osobne ustalenie Medium dotyczące współbieżności/wydajności, niezależne od klasyfikacji pierwotnego audytu. Nie blokuje zamknięcia C1. Następny, jeszcze nierozpoczęty zakres: **„Osobny pakiet optymalizacji współbieżności persystencji faktur sprzedaży – rozwiązanie ustalenia 3F-C1-R05”**. Bezpośrednio po zamknięciu C1 ma nastąpić analiza i akceptacja projektu technicznego tego pakietu, następnie realizacja z osobnym commitem. Nie rozpoczynamy innych funkcjonalności przed jego rozstrzygnięciem. Kierunki analizy nie są zaakceptowanym rozwiązaniem implementacyjnym.


Decyzje C1.1–C1.6 są zaakceptowane. Odbiór implementacji 3F-C1 pozostaje osobną decyzją. Mechanizm dotyczy lokalnej persystencji sprzedaży/numeracji i replay; nie projektuje przyszłej autoryzacji komunikacji z KSeF.

## Transakcje aplikacyjne

Kanoniczny zasób to `xKsef:authorization:` + TenantId w formacie `N`, małymi literami. SQL Server kwalifikuje applock także bazą i principalem `public`. Właścicielem jest rzeczywista transakcja (`Transaction`), a nie sesja, żądanie ani DbContext.

Chroniona praca biznesowa pobiera S przed pozostałymi zasobami. Zmiana członkostwa, roli, nadpisania, aktywności lub istnienia tenanta pobiera X przed tenant U i DML. X czeka na wcześniejsze transakcje S; skuteczne odebranie praw następuje dopiero po COMMIT zmiany. Timeout, anulowanie i rollback nie są sukcesem administracyjnym. Dwie operacje S nie wykluczają się na bramce. Blokada nie trwa przez otwarcie formularza, HTTP, PDF ani komunikację z usługą zewnętrzną.

Zwykły odczyt polityki korzysta z krótkiej transakcji READ COMMITTED i S przez odczyt całego zestawu faktów. Zapobiega to połączeniu starej roli z nowymi nadpisaniami przy RCSI ON i OFF, pod warunkiem udziału wszystkich writerów w protokole. Po odczycie praw transakcja kończy się przed długim odczytem danych biznesowych. W chronionej transakcji odczyt praw wykorzystuje jej ochronę. Weryfikacja praw pozostaje świeża; nie ma cache skutecznych praw.

Po poprawce 3F-C1-R01 odczyt `TenantUsersService.GetAsync` również używa S: obejmuje aktualną kontrolę aktywnego tenanta/roli administratora i materializację listy użytkowników. Nie pobiera X ani jawnego tenant U. Własna transakcja kończy się przed serializacją HTTP. Add/SetRole/Remove zachowują X, tenant U i LastAdmin. Nie znaleziono analogicznego dodatkowego odczytu pobierającego zbędne X w bezpośrednio powiązanych serwisach.

Nie przejmujemy dowolnej transakcji otwartej przez `Database.BeginTransaction/UseTransaction` ani `System.Transactions.TransactionScope`. Kontrolowany rodzic jest rozpoczynany przez `TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, invoices, series, counters)`. Deklaracja następuje przed stagingiem zmian. Metoda pobiera wszystkie zadeklarowane zasoby przed zwróceniem rzeczywistego `IDbContextTransaction`. Biznes obejmuje jednego tenanta. Koordynator rejestrowanych operacji nadal odrzuca zewnętrzną transakcję.

Fabryka i bramka nie nadają uprawnień: wykonawcę nadal sprawdzają serwisy aplikacyjne. Dotychczasowe serwisy administracyjne samodzielnie rozpoczynają swoje transakcje; rodzic X służy kontrolowanym śledzonym zmianom, a nie zagnieżdżaniu tych serwisów. Nie rozszerzono dawniej nieobsługiwanej kompozycji administracji serii z rodzicem faktur.

Kolejność: autoryzacja → OperationId → wszystkie dokumenty → wszystkie nagłówki U → serie S → liczniki → DML → historia/wynik → COMMIT. Pełne klucze GUID porównujemy jako małoliterowe `N` z `StringComparer.Ordinal`; okresy licznika liczbowo. Ponowne użycie istniejącego zasobu jest dozwolone, nowy wcześniejszy poziom lub niezadeklarowany zasób rodzica jest odrzucany przed pozyskaniem blokady/zapisem. Administracja serii: S autoryzacji → tenant U → serie X w tym samym porządku. Zmiany autoryzacji używają od początku osobnej transakcji X. Oba rodzaje pracy nie mogą być mieszane w żadnej kolejności; nie ma konwersji S→X.

| Zasób applock | Tryb i poziom |
|---|---|
| `xKsef:authorization:{tenant:N}` | S/X, pierwszy poziom, principal public |
| `xKsef:operation:{tenant:N}:{operation:N}` | X przed dokumentem, gdy operacja rejestrowana |
| `xKsef:invoice:{tenant:N}:{invoice:N}` | X dla zapisu; S dla samodzielnego odczytu agregatu po osobnej autoryzacji |
| `xKsef:series:{tenant:N}:{series:N}` | S dla numeracji, X dla administracji; towarzyszy dotychczasowym HOLDLOCK/XLOCK wiersza konfiguracji |
| `xKsef:counter:{tenant:N}:{series:N}:{period}` | X, okres dziesiętny bez separatorów |

Applock serii pozwala sprawdzać rzeczywistą własność poziomu konfiguracji po savepointach; wszyscy aplikacyjni writerzy serii respektują X. Nie zastępuje walidacji konfiguracji ani blokad kluczy SQL. Wszystkie powyższe applocki mają właściciela Transaction.

Właściwa izolacja to READ COMMITTED, także z RCSI. Nie dodano obsługi SNAPSHOT, READ UNCOMMITTED, REPEATABLE READ ani SERIALIZABLE dla chronionego rodzica. Inne providery nie uzyskują gwarancji applock; numeracja nadal wymaga SQL Server.

Rejestr kontraktu jest związany z natywnym obiektem transakcji. Przy wejściu i ponownym użyciu applocka sprawdzamy `APPLOCK_MODE(...,'Transaction')` na jej połączeniu; flaga w pamięci nie zastępuje własności SQL. Brak zadeklarowanej blokady powoduje porzucenie transakcji i kontekstu. Zasoby kontrolowanego rodzica są pobrane przed jego savepointami. Jawne checkpointy operacji, niezależny token rollbacku, kontrola XACT_STATE i fizyczne unieważnienie połączenia przy nieudanym rollbacku pozostają wymaganiami A02. MARS nie uprawnia do równoległego używania DbContext ani pozostawiania otwartego readera między poleceniami.

`UseTransaction` nie nadaje ochrony obcej transakcji. Sekwencyjne użycie drugiego AppDbContext z tym samym połączeniem i natywną kontrolowaną transakcją korzysta ze wspólnej deklaracji i hierarchii; nie tworzy osobnego właściciela ochrony. Lokalny scope i dispose wrappera drugiego kontekstu nie kończą rodzica. Utrata możliwości bezpiecznego rollbacku w którymkolwiek kontekście unieważnia wspólną rzeczywistą transakcję. Nowa transakcja na tym samym połączeniu wymaga nowej ochrony. Nie rozszerza to kontraktu o dowolnych rodziców ani równoległe operacje.

Testy R03 obserwują niezmienione komendy przez SqlClient DiagnosticListener: osobno anulowanie przed wywołaniem, w zdarzeniu przed wysłaniem i po zakończeniu natywnego ExecuteScalar. Nie jest to dowód deterministycznego anulowania wewnątrz samego wykonania APPLOCK_MODE. Nie dodano opóźnień ani punktów testowych do produkcji.

## Audyt writerów

| Ścieżka | Zabezpieczenie |
|---|---|
| TenantUsersService.Add/SetRole/Remove | X przed tenant U; aktualny administrator i LastAdmin sprawdzane wewnątrz |
| TenantPermissionAdministrationService.Set | X przed tenant U; ponowna kontrola PermissionsManage; INSERT i UPDATE nadpisania |
| TenantService.Create | SaveChanges obejmuje utworzenie tenanta i pierwszego członkostwa własną transakcją X |
| Śledzone dodanie/usunięcie nadpisania, zmiana roli, dezaktywacja/usunięcie tenanta | Guard SaveChanges/SaveChangesAsync rozpoznaje tenanty; własne X lub weryfikacja kontrolowanego rodzica X |
| Kaskady po usunięciu tenanta/członkostwa | Chronione tym samym X przed bazowym DELETE |
| Usunięcie użytkownika z możliwymi kaskadami wielu tenantów | Aplikacyjna ścieżka śledzona i zbiorcza odrzucona; wymagany protokół utrzymaniowy |
| DevelopmentUserSeeder / tworzenie Identity | Tworzą użytkownika, nie nadają członkostwa ani praw tenantowych; przyszłe nadanie podlega guardowi |
| PreferredKsefCredentialId, nazwa/email/security stamp użytkownika | Nie są faktami TenantPermissionPolicy; brak zmiany reguł poświadczeń i uwierzytelniania |
| ExecuteUpdate/Delete i jawny DML danych autoryzacyjnych przez AppDbContext | Interceptor odrzuca istniejące rozpoznawane formy SQL; zamiast nich śledzone SaveChanges pod X |
| Migracje | Osobny proces wdrożeniowy/utrzymaniowy; interceptor nie zastępuje protokołu migracji |
| Skrypty/natywny SqlConnection/inne procesy | Obowiązkowy protokół poniżej; bez domniemania ochrony przez interceptor |

Audyt modułów importu, kontrahentów, sesji, preferencji i poświadczeń nie wykazał dodatkowego produkcyjnego writera roli/nadpisań poza wymienionymi serwisami. Nie przebudowano transakcji tych niezależnych procesów ani nie rozszerzono na nie gwarancji utrzymania praw do COMMIT. Testowe przygotowanie danych używa śledzonych zmian; usuwanie użytkowników w izolowanych fixture jest jawnym kodem utrzymaniowym, bez produkcyjnego przełącznika omijającego guard.

## Obowiązkowy protokół SQL

Wszyscy writerzy, również utrzymaniowi, muszą pobrać X na tym samym zasobie przed blokadami danych. Nie wystarczy applock w innym połączeniu, sesyjny lock ani osobna transakcja. Nie wolno zwalniać go przed COMMIT/ROLLBACK. Dla wielu tenantów trzeba wcześniej ustalić kompletny zestaw i pobrać wszystkie X w porządku kanonicznych TenantId przed jakimkolwiek DML lub niższą blokadą. Jeśli nie można zagwarantować kompletności zestawu (np. równoczesne przypisywanie usuwanego użytkownika do kolejnych tenantów), operacja wymaga okna serwisowego.

Przykład zmiany istniejącego lub brakującego nadpisania Read. Parametry `@TenantId`, `@ActorId`, `@UserId` muszą być dostarczone przez operatora. Skrypt nie zmienia ról ani reguły LastAdmin.

```sql
SET XACT_ABORT ON;
SET LOCK_TIMEOUT 10000;
DECLARE @Resource nvarchar(255) = N'xKsef:authorization:' + LOWER(REPLACE(CONVERT(char(36), @TenantId), '-', ''));
DECLARE @Result int;
BEGIN TRY
    BEGIN TRANSACTION;
    EXEC @Result = sys.sp_getapplock @Resource=@Resource, @LockMode='Exclusive',
        @LockOwner='Transaction', @DbPrincipal='public', @LockTimeout=10000;
    IF @Result < 0 THROW 51080, 'Authorization lock unavailable; no change committed', 1;

    IF NOT EXISTS (SELECT 1 FROM Tenants WITH (UPDLOCK,HOLDLOCK) WHERE Id=@TenantId AND IsActive=1)
        THROW 51081, 'Tenant unavailable', 1;
    IF NOT EXISTS (SELECT 1 FROM UserTenants WHERE TenantId=@TenantId AND UserId=@ActorId AND Role=N'Admin')
        THROW 51082, 'Administrator permission required', 1;
    IF NOT EXISTS (SELECT 1 FROM UserTenants WHERE TenantId=@TenantId AND UserId=@UserId)
        THROW 51083, 'Membership required', 1;

    UPDATE TenantPermissionOverrides SET Value=2, UpdatedBy=@ActorId, UpdatedAt=SYSUTCDATETIME()
        WHERE TenantId=@TenantId AND UserId=@UserId AND Permission=N'SalesInvoices.Read';
    IF @@ROWCOUNT=0
        INSERT TenantPermissionOverrides (TenantId,UserId,Permission,Value,UpdatedBy,UpdatedAt)
        VALUES (@TenantId,@UserId,N'SalesInvoices.Read',2,@ActorId,SYSUTCDATETIME());
    COMMIT TRANSACTION;
    SELECT N'Committed' AS Result;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
```

Produkcja wymaga minimalnych uprawnień kont aplikacyjnych i operatorskich oraz kontroli dostępu do narzędzi wykonujących SQL. Applock nie zatrzymuje dowolnego DML omijającego protokół. Interceptor jest zabezpieczeniem przed przypadkowym obejściem znanych ścieżek aplikacyjnych, nie parserem bezpieczeństwa dowolnego T-SQL ani granicą wobec kodu używającego natywnego połączenia.

Operacje utrzymaniowe zmieniające role, członkostwa lub usuwające użytkowników muszą również zachować LastAdmin i pozostałe reguły biznesowe; samo posiadanie X nie jest uprawnieniem do ich pominięcia. Wielotenantowy zbiór X jest wspierany dla jawnie zadeklarowanych zmian autoryzacji, a nie dla wielotenantowego biznesu.

Operacje omijające protokół są dopuszczalne wyłącznie w kontrolowanym oknie serwisowym po zatrzymaniu wszystkich procesów chronionych i zakończeniu ich transakcji. Migracje i kaskadowe usuwanie użytkowników wymagają uwzględnienia wszystkich zależności, backupu i procedury właściwej dla danego wdrożenia. Nie uruchomiono tej procedury na roboczej bazie.

## Odłożone prace

Nie wdrożono D2 per użytkownik–tenant, triggerów, obowiązkowych procedur składowanych, wielotenantowych transakcji biznesowych, automatycznego retry, nowych batchy ani przyszłych faz KSeF. Wymuszanie protokołu w bazie pozostaje możliwym wzmocnieniem przed produkcją. Nie deklarujemy wyeliminowania wszystkich deadlocków ani zmierzonej przepustowości docelowej skali.

## OPT1 — kontrakt ordinali i dostępu indeksowego (03.12.2026)

Implementacja OPT1 nie zmienia hierarchii C1, A01/A02 ani kontraktu kontrolowanego rodzica. Repozytorium po ochronie dokumentu/nagłówka pobiera świeżą RowVersion oraz mapy Id/Ordinal Lines i Participants jednym natywnym batchem. Reader jest zamykany przed następnym poleceniem. Nie ma cache stanu między zapisami, kontekstami ani po rollbacku. Prepare i staging pozostają wewnątrz SalesInvoicePersistenceScope i jego checkpointu. Nie wolno przenosić ich przed ten scope ani wywoływać AcceptAllChanges pomiędzy stagingiem i końcowym EF SaveChanges.

Ordinale pierwotne i docelowe muszą być unikalne, 1..10000 dla Lines oraz 1..100 dla Participants, w granicach dotychczasowych limitów domeny. Przed pierwszym DML sprawdzane są obie kolekcje, pełny graf, stany EF i zgodność OriginalValues z SQL. Niespójność danych pierwotnych jest błędem integralności/technicznym; nie wolno przedstawiać jej jako walidacji użytkownika. Kontrole arytmetyczne używają long. Przestrzeń tymczasowa jest rozłączna z pierwotną/docelową: Lines 10001..20000, Participants 101..200. Nie ma offsetu dynamicznego.

Jeśli docelowy ordinal należał do innego trwałego Id (także usuwanego), przesuwana jest cała pierwotna kolekcja: dokładnie jeden parametryzowany UPDATE z filtrem tenant/dokument. Liczba zmienionych rekordów musi zgadzać się z mapą. Wszystkie pozostające istniejące dzieci, również nieprzestawione, otrzymują końcowy zapis ordinalu; Deleted jest usuwane, Added nie jest przesuwane. Przygotowanie jest lokalne dla DbContext, natywnej transakcji i dokładnych map docelowych; using usuwa metadane także przy wyjątkach. W razie błędu obowiązuje dotychczasowy rollback i odłączenie grafu, a przy fatalnym rollbacku fizyczne unieważnienie całej transakcji/połączenia A02.

Guard AppDbContext odrzuca kolizję Added/Deleted/zmienionego ordinalu bez właściwego przygotowania. Nie wykonuje automatycznego stagingu. Nie dotyczy zmian samych wartości, numeracji czy statusu bez zmiany ordinali. Usunięcie całego agregatu pozostaje obsługiwane. Guard nie jest granicą bezpieczeństwa wobec dowolnego natywnego DML; writer utrzymaniowy musi zachować dotychczasowe protokoły i integralność ordinali.

Wymagane istniejące indeksy i kolejność ich pierwszych kluczy:

| Tabela | Indeks | Początek klucza |
|---|---|---|
| SalesInvoiceLines | IX_SalesInvoiceLines_TenantId_SalesInvoiceId_Ordinal | TenantId, SalesInvoiceId, Ordinal |
| SalesInvoiceParticipants | IX_SalesInvoiceParticipants_TenantId_SalesInvoiceId_Ordinal | TenantId, SalesInvoiceId, Ordinal |
| SalesInvoiceTaxSummaries | IX_SalesInvoiceTaxSummaries_TenantId_SalesInvoiceId_TaxCode | TenantId, SalesInvoiceId, TaxCode |

UPDATE używa INDEX, bez FORCESEEK na celu UPDATE. INDEX nie stanowi gwarancji seeka przy wszystkich danych/wersjach SQL Server. FORCESEEK z pierwszymi dwoma kluczami obejmuje tylko mapy i trzy jawnie oznaczone, bezpośrednie SELECT agregatu. Ich potrzeba wynika z odtworzonych scanów/oczekiwań RCSI OFF; nie stosujemy hintów do wszystkich odczytów. Wąski interceptor wymaga jednego oczekiwanego dostępu do tabeli i odrzuca nieobsługiwany kształt SQL. Po aktualizacji EF/providerów lub zmianie indeksów należy ponowić testy materializacji owned, macierz współbieżności i diagnostykę planów. Nie wolno dodawać cichego fallbacku. Brak indeksu, SQL 8622 i problemy translacji są błędami technicznymi, obsługiwanymi przez istniejący mechanizm błędów; nie mapować ich na zwykłą walidację ani ujawniać klientowi SQL. Nie dodano retry.

RCSI ON jest rekomendowane dla środowiska produkcyjnego po kontroli operatora. Nie zastępuje applocków, ochrony nagłówka, wersji i atomowości, nie usuwa blokowania UPDATE ani wszystkich możliwych deadlocków/eskalacji. Aplikacja nadal wspiera READ COMMITTED przy RCSI ON i OFF, MARS ON i OFF. Nie zmieniono konfiguracji roboczej bazy ani izolacji transakcji.

Przed włączeniem RCSI operator powinien zweryfikować politykę backupu/odtworzenia i okno zmiany oraz pojemność magazynu wersji i dysku. W eksploatacji trzeba monitorować rozmiar/przyrost version store, wolną przestrzeń i I/O tempdb (lub właściwego persistent version store przy używanym ADR), długotrwałe transakcje/odczyty opóźniające czyszczenie wersji oraz blokady, timeouty i deadlocki. Alarmy i pojemność wymagają pomiaru lokalnego obciążenia; profile LocalDB nie wyznaczają progów produkcyjnych. Ten pakiet nie testował konfiguracji ADR/PVS ani nie wdraża monitoringu.

Pełny raport, pomiary, ograniczenia i manifest: §15 `SalesInvoiceImplementationPlan.md`. C1 jest formalnie zamknięte; OPT1 oczekuje niezależnego przeglądu i formalnej akceptacji. Ustalenie R05 jest rozwiązane implementacyjnie w badanych scenariuszach, bez samodzielnego formalnego zamknięcia przez wykonawcę.

## Formalny odbiór OPT1 — 2026-12-03

OPT1, decyzje OPT1.1–OPT1.8 oraz T01–T08 formalnie zaakceptowane i zamknięte. R05 zamknięte w granicach zaakceptowanych scenariuszy; OPT1-A01 rozwiązane i zamknięte. Obowiązujący baseline projektu: 4739/4739 (4162 .NET, 13 GUS offline, 400 React, 164 Playwright), zero błędów/pominięć, +184 względem historycznego C1 4555. Audyt: 0 Critical/High/Medium, 1 Low; niezależne 64/64 testy bez doliczania do baseline. Brak poprawek blokujących.

OPT1-AUD-R01 pozostaje otwarte i nieblokujące: obecna kontrola FROM nie obejmuje dodatkowego self-joinu, a marker poprzedzony komentarzem może być pominięty. Zalecane lokalne uszczelnienie pełnego markera i kontroli odwołań do tabeli oraz testy. Ponowna analiza jest wymagana najpóźniej przy aktualizacji EF Core lub zmianie zapytań objętych interceptorem. W tym pakiecie poprawki nie implementowano. Wcześniejszy opis odrzucania nieobsługiwanego SQL należy odczytywać z tym ograniczeniem, nie jako pełną walidację dowolnego kształtu SQL.

Pozostałe ograniczenia, estymowany charakter XML planów, rzeczywiste pomiary STATISTICS IO/DMV oraz rekomendacja RCSI ON i wymagania monitorowania powyżej pozostają aktualne. Zachowano informację o niewymuszonym 8622 i pojedynczej niepotwierdzonej obserwacji schowka WPF. Brak gwarancji usunięcia wszystkich blokad/deadlocków; LocalDB nie jest benchmarkiem produkcyjnym. Przy zamknięciu zmieniono tylko dokumentację, bez ponawiania regresji.

Punkt wznowienia: końcowe rozliczenie i formalny odbiór całego etapu 3 / 3F według §6 planu, na osobne zlecenie; etap 4 dopiero po odbiorze etapu 3. Kolejnego pakietu nie rozpoczęto. Optymalizacje infrastrukturalne wynikają z potwierdzonych problemów lub konkretnych wymagań; unikamy nieuzasadnionego rozszerzania architektury.
