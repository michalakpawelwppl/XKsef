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
