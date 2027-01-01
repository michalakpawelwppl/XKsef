# M7-A — procedura operatorska aktualizacji xKsef do schematu 7A

Wersja 2026-12-31. Dotyczy `AppDbContext`, migracji **20261230115702_AddTenantSellerProfiles** i zgodnych API/React 7A. Procedura jest materiałem do osobno zatwierdzonego wdrożenia. Sporządzenie i próba na bazach syntetycznych nie upoważniają do wykonania jej na lokalnej bazie właściciela ani produkcji. 7A nie stanowi jeszcze wdrożenia pełnej ochrony źródła Seller z 7C/7I; rollout całego etapu wymaga odrębnej decyzji.

## 1. Warunki i odpowiedzialność

Operator musi mieć zatwierdzone okno przerwy, tożsamość serwera i bazy, wersję pakietu aplikacji i manifest jego plików, działające poświadczenia wdrożeniowe, zgodny SDK/runtime oraz sprawdzony plan wycofania. Pakiet musi zawierać również nowe pliki 7A, obecnie nieśledzone w repozytorium: sam checkout HEAD sprzed implementacji nie jest pakietem 7A. Nie wdrażać bez formalnej decyzji właściciela. Nie pobierać migracji przez automatyczne aktualizowanie zależności podczas okna.

W repozytorium są projekty `xKsef.Infrastructure`, `xKsef.Api`, `xKsef.Web`; nazwa Application to **xKesf.Application**. Fabryka projektowa `AppDbContextFactory` służy generowaniu modelu i wskazuje `offline.invalid/AppModelOnly`. Dlatego update zawsze wymaga jawnego `--connection`. Nie zmieniać fabryki, historii migracji lub guardu startupu, aby obejść błąd połączenia.

Wymagane narzędzia: PowerShell, właściwy `dotnet`/EF tool zgodny z rozwiązaniem, `sqlcmd`, Node/npm do zbudowania React. W tej próbie: SDK 11.0.101, target .NET 10, runtime 10.0.16, Node 22.15.0. Sprawdzić wymagania zatwierdzonego pakietu, nie instalować automatycznie „latest”. Na produkcji konto operatora migracji i konto API mogą mieć różne uprawnienia; DDL/backup/restore wykonuje uprawniony operator SQL, API nie potrzebuje automatycznych migracji.

## 2. Identyfikacja celu i historia — przed jakimkolwiek zapisem

Lokalna konfiguracja właściciela wskazuje `(LocalDB)\MSSQLLocalDB`, bazę `xKsef`, Windows authentication w `xKsef.Api/appsettings.Development.json`. To **wskazówka konfiguracji, nie potwierdzenie bieżącego stanu bazy**. Sprawdzić efektywną konfigurację uruchamianego procesu: zmienne środowiskowe, User Secrets, profil VS i konfigurację hostingu mogą ją nadpisywać. Nie kopiować connection stringa z harnessu `xKsef_Tests_*` do wdrożenia ani odwrotnie.

Na produkcji ustalić instancję SQL, nazwę bazy, konto, ważny certyfikat serwera i sieć. Connection string wprowadzić zatwierdzonym kanałem sekretów do `XKSEF_MIGRATION_CONNECTION`; nie umieszczać hasła w skrypcie, historii powłoki lub logu. Dla SQL z zaufanym certyfikatem stosować szyfrowane połączenie z weryfikacją certyfikatu. `TrustServerCertificate=True` w lokalnym LocalDB/harnessie nie jest wzorcem produkcyjnym. Nie zrzucać całego środowiska lub konfiguracji do dossier.

Odczyt wykonać narzędziem SQL na **tym samym celu**, który ma otrzymać migrację:

```sql
SELECT @@SERVERNAME AS ServerName, DB_NAME() AS DatabaseName,
       SERVERPROPERTY('IsLocalDB') AS IsLocalDB,
       DATABASEPROPERTYEX(DB_NAME(),'Status') AS DatabaseStatus;
SELECT MigrationId,ProductVersion FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;
```

Zapisać wynik, wersję aplikacji, identyfikator zatwierdzenia celu i godzinę. Zatwierdzona referencja schematu 7.0 ma **25 znanych migracji**, ostatnia `20261218080429_AddSalesInvoiceProductSources`. Nie wnioskować o zgodności wyłącznie z liczby 25: porównać wszystkie identyfikatory z pakietem. Brak historii, nieznane ID, inny serwer/baza, niespójny model lub niewyjaśnione ręczne zmiany schematu oznaczają **STOP**. Starsza lokalna baza może nadal mieć 23 migracje; ta procedura nie zezwala automatycznie na pominięcie osobnej kontroli wcześniejszych aktualizacji.

W katalogu rozwiązania, na zbudowanym zatwierdzonym pakiecie:

```powershell
dotnet --info
dotnet ef --version
dotnet build xKsef.Infrastructure/xKsef.Infrastructure.csproj --no-restore
dotnet build xKsef.Api/xKsef.Api.csproj --no-restore
dotnet ef migrations list --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build --no-connect
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build
```

`--no-connect` listuje migracje pakietu, nie stan celu. Stan celu potwierdza SQL powyżej. W środowisku bez SDK operator używa wcześniej przygotowanego i przejrzanego skryptu SQL, wygenerowanego dokładnie z tego pakietu; nie uruchamia narzędzi modelu na przypadkowym innym buildzie.

## 3. Zatrzymanie writerów i kopia

Wyłączyć dopływ ruchu i zatrzymać wszystkie instancje API oraz procesy/zadania/workerów piszące do wskazanego AppDbContext, także starsze egzemplarze aplikacji lub otwarte sesje developerskie. Zamknąć klienty, które mogą wysyłać zapisy. Statyczny React nie pisze sam do SQL, ale nie może nadal kierować użytkowników do starego API. Nie zakładać mieszanego rolling deployment. W lokalnym VS zatrzymać uruchomione profile API i odpowiednie procesy, sprawdzając PID/ścieżkę przed zatrzymaniem. Na produkcji użyć właściwego service managera/IIS/orchestratora, zanotować nazwy i stan zatrzymania; nie stosować ogólnego kill wszystkich procesów dotnet. CredentialService zatrzymywać zgodnie z zależnościami instalacji, jeżeli jest writerem/uczestnikiem wymagającym spójnego zatrzymania; nie zmieniać jego poświadczeń lub mechanizmów szyfrowania.

Administrator SQL potwierdza brak pozostałych writerów i trwających transakcji celu. Zachować poprzedni zgodny pakiet API/UI i konfigurację oraz bezpieczną kopię istniejącego keyringu i wymaganych sekretów według polityki instalacji. Kopia SQL nie zastępuje kopii kluczy potrzebnych aplikacji. Nie generować nowego keyringu w celu „naprawy” aktualizacji. Kopie mogą zawierać dane i sekrety: ograniczyć ACL, retencję i dostęp; przechować poza repozytorium oraz zgodnie z polityką kopii poza hostem.

Jeżeli instalacja używa TDE lub szyfrowania backupu SQL, DBA musi zapewnić dostępność wymaganych certyfikatów/kluczy przy odtwarzaniu i sprawdzić ją w izolacji. Przy odtwarzaniu na innym serwerze sprawdzić także mapowania loginów/użytkowników, konta usług, uprawnienia i zależności poza bazą. Sama zgodność tabel nie potwierdza gotowości takiego środowiska; hasła i materiały kluczowe nie należą do logu operacji.

Przykład SQL **po podstawieniu i ponownym potwierdzeniu zatwierdzonej nazwy**:

```sql
-- Uruchomić w kontekście zatwierdzonej bazy docelowej.
IF DB_NAME() <> N'<zatwierdzona-baza>' THROW 51190,'Wrong database; stop.',1;
BACKUP DATABASE [<zatwierdzona-baza>]
 TO DISK=N'<unikalna-sciezka-na-serwerze-SQL-do-nowego-pliku.bak>'
 WITH COPY_ONLY,CHECKSUM;
RESTORE VERIFYONLY
 FROM DISK=N'<ta-sama-sciezka-na-serwerze-SQL.bak>' WITH CHECKSUM;
RESTORE FILELISTONLY FROM DISK=N'<ta-sama-sciezka-na-serwerze-SQL.bak>';
```

Ścieżka jest widziana przez **serwer SQL**: LocalDB działa jako lokalny użytkownik, produkcyjny SQL jako konto usługi. Operator zapewnia miejsce i ACL oraz nową, nieistniejącą nazwę pliku; nie używać `INIT`/`FORMAT` do nadpisania cudzej kopii. VERIFYONLY nie zastępuje rzeczywistej próby restore. Przed dopuszczeniem aktualizacji odtworzyć tę kopię do oddzielnej, własnej bazy z osobnymi plikami, porównać historię, dane, JSON, granty i RowVersion oraz potwierdzić zgodność starego pakietu. Zanotować rozmiar i sumę pliku, wynik weryfikacji i dowód możliwości odtworzenia. Nie nadpisywać bazy użytkownika podczas próby kopii.

## 4. Przejrzany SQL i jawna migracja

W repozytorium/gotowym katalogu rozwiązania:

```powershell
dotnet ef migrations script 20261218080429_AddSalesInvoiceProductSources 20261230115702_AddTenantSellerProfiles --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build --output '<nowy-plik-M7-A-do-przegladu.sql>'
```

Przejrzeć plik i związać sumą z pakietem. Oczekiwane: nowa `TenantSellerProfiles`, PK/FK Restrict, CHECK JSON/audytu, rowversion i nowy wpis historii. Brak przepisywania TaxEntities/faktur, masowego tworzenia profili/grantów lub usuwania starych danych. Sprawdzić także hash 25 wcześniejszych migracji. Wybrać **jedną** ścieżkę zastosowania:

```powershell
# Po zatwierdzeniu celu i kopii. Zmienna zawiera połączenie wyłącznie zatwierdzonej bazy.
dotnet ef database update 20261230115702_AddTenantSellerProfiles --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
if ($LASTEXITCODE -ne 0) { throw 'Migration failed; keep writers stopped and diagnose.' }
```

Albo operator SQL wykonuje przejrzany skrypt na dokładnie zweryfikowanym celu z włączonym przerywaniem na błędzie. Nie wykonywać obu ścieżek „na wszelki wypadek”. Zachować log bez sekretów i wynik operacji. Po użyciu usunąć zmienną połączenia z procesu, jeżeli nie jest już potrzebna. Przy nieznanym wyniku połączenia nie zakładać rollbacku i nie stosować automatycznego retry — najpierw ustalić stan bazy.

## 5. Kontrola po migracji i start API/React

Powtórzyć odczyt tożsamości i **całej** historii. Oczekiwane: dokładnie 26 znanych ID, poprzednie 25 bez zmian i M7-A jako ostatnia. Potwierdzić strukturę/FK/CHECK/rowversion, zero profili bez świadomego utworzenia i brak backfill. Porównać wcześniejsze dane, tokeny, audyt, historyczne Party, granty i katalogi ze stanem przed migracją. Przy eksportach `FOR JSON` czytać **wszystkie wiersze/fragmenty** przez reader i walidować kompletność JSON; samo ExecuteScalar może dać niepełny dowód dużej tabeli.

`VerifyDatabaseMigrationsAsync` w `xKsef.Api/Program.cs` działa przed Development seeding i uruchomieniem hosted services. Porównuje zbiór znanych ID z zastosowanymi; brakujące, nieznane lub nieczytelna historia przerywają start. **Nie wykonuje migracji, rollbacku ani naprawy schematu**. Przed M7-A nowy API ma odmówić startu z brakującym ID M7-A; po poprawnym upgrade weryfikacja ma przejść i API może wystartować. Sprawdzenie ID nie wykrywa wszystkich ręcznych zmian tabel — dlatego potrzebna jest osobna kontrola danych/modelu. Nie usuwać guardu ani nie dopisywać ręcznie wpisu historii.

Lokalnie użyć istniejącej, sprawdzonej konfiguracji sekretów/TLS aplikacji, jawnie ustawiając właściwe połączenie. Profil Development może seedować użytkownika po pozytywnym preflight; operator musi znać i zatwierdzić ten skutek oraz istniejącą konfigurację `DevelopmentUser:Password`. Produkcja korzysta z istniejącej konfiguracji Production i konta usługi; bez developerskiego seedowania. Nie kopiować syntetycznych ustawień JWT, kont, keyringów lub guardu testowego do wdrożenia.

React zbudować ze zgodnego pakietu:

```powershell
# W xKsef.Web, z zależnościami zatwierdzonego lockfile i wersją Node.
npm ci
npm run build
```

Do produkcji używać artefaktu `dist` przygotowanego przed oknem, bez pobierania zależności podczas migracji. API potrafi serwować React przy `BrowserFrontend__Path` ustawionym na **bezwzględną ścieżkę istniejącego dist z index.html**, np. lokalnie `C:\Users\pmichalak\source\repos\XKsef\xKsef.Web\dist`, a w produkcji katalog opublikowanego, zgodnego UI. Brak tej opcji wyłącza hosting UI; błędna ścieżka przerywa start. Zachować obecne poprawne TLS/bindingi; lokalny profil https w repo wskazuje 7127/5102, a port 7183 należy do harnessu testowego, nie jest domyślnym portem właściciela.

Przykład lokalnego uruchomienia z katalogu rozwiązania, po przygotowaniu wszystkich istniejących wymaganych ustawień:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ASPNETCORE_URLS = 'https://localhost:7127'
$env:ConnectionStrings__DefaultConnection = $env:XKSEF_MIGRATION_CONNECTION
$env:BrowserFrontend__Path = 'C:\Users\pmichalak\source\repos\XKsef\xKsef.Web\dist'
dotnet run --project xKsef.Api --no-build --no-launch-profile
```

Nie uruchamiać tego przykładu w tle bez kontroli celu. Na produkcji uruchomić zainstalowaną usługę/host zgodnie z jej konfiguracją i manifestem wydania, sprawdzić listener, log preflight oraz rzeczywiste połączenie SQL procesu. Nie uruchamiać Vite preview jako serwera produkcyjnego. Przy osobnym hostingu UI utrzymać istniejącą zatwierdzoną konfigurację same-origin/reverse proxy, bez nowej liberalnej polityki CORS/cookies. Przywracać ruch dopiero po smoke, jedną zgodną wersją writerów.

## 6. Smoke i akceptacja operacji

Na własnym przeznaczonym do kontroli tenancie lub według zatwierdzonego planu smoke sprawdzić:

1. Logowanie, odczyt chronionej trasy (anonim → 401) i wybór poprawnej firmy; brak dostępu do obcego tenanta.
2. Odczyt profilu Missing bez automatycznego tworzenia danych, NIP read-only; administrator/manager ma właściwe prawa, sam Read nie daje Manage.
3. Jawny zapis kontrolnego profilu, GET/reopen i no-op bez zmiany tokena; brak zmian drugiego tenanta. Zapisu kontrolnego nie wykonywać na rzeczywistym profilu bez osobnego zatwierdzenia danych smoke.
4. Historia faktury zachowuje Seller i wersję; brak profilu jest informacją, nie wymusza rebind. Nie uruchamiać wystawiania/live KSeF/GUS w ramach tego smoke.
5. Zapis z błędnym tokenem lub bez CSRF odmawia bez zmian danych; prawidłowe CL/chunked działają, >32000 B → 413, wadliwy chunked → 400 InvalidRequest bez zmian danych biznesowych. Agresywne próby ingressu wykonywać w izolowanym rehearsal, nie na ruchu produkcyjnym.

Zapisać rezultat, tożsamość celu, wersje API/UI, migracje i decyzję o przywróceniu ruchu. Błąd któregokolwiek wymagania oznacza brak odbioru operacji.

## 7. Niepowodzenie i odtworzenie

Pozostawić ruch i writery zatrzymane. Zabezpieczyć logi, kopię i aktualny stan, sprawdzić serwer/bazę, historię i rzeczywisty schemat. Nie usuwać profili/grantów w celu umożliwienia Down, nie edytować `__EFMigrationsHistory`, nie zmieniać starej migracji. Jeśli update nie doszedł do skutku i stan jest dokładnie poprzedni, powrót starego pakietu wymaga potwierdzenia tej zgodności. Jeśli nowy format został użyty lub wynik jest niepewny, stary program nie jest bezpiecznym rollbackiem.

M7-A Down jawnie odmawia SQL **51171** przy jakimkolwiek profilu (także pustym) lub nadpisaniu SellerProfile.Manage. Pusty Down/Up jest scenariuszem syntetycznych testów, nie domyślną strategią odzyskiwania. Wybrać zatwierdzony roll-forward albo restore poprzedniej kopii wraz ze zgodnym poprzednim zestawem API/UI/konfiguracji. Restore oznacza utratę zapisów po punkcie kopii; operator uzgadnia RPO i ewentualne odtworzenie logów według istniejącej polityki SQL. COPY_ONLY full nie zastępuje całego planu disaster recovery.

Najpierw odtworzyć do **nowej bazy weryfikacyjnej**. Operator z `RESTORE FILELISTONLY` ustala wszystkie logiczne pliki i przypisuje każdemu osobną fizyczną ścieżkę na serwerze SQL:

```sql
-- master; nazwa i ścieżki są jawnie zatwierdzone i różne od plików użytkownika.
IF DB_ID(N'<nowa-baza-weryfikacyjna>') IS NOT NULL THROW 51191,'Target exists; stop.',1;
RESTORE DATABASE [<nowa-baza-weryfikacyjna>]
 FROM DISK=N'<zweryfikowana-kopia.bak>'
 WITH MOVE N'<logiczny-plik-danych>' TO N'<nowy-pelny-plik-danych.mdf>',
      MOVE N'<logiczny-plik-logu>' TO N'<nowy-pelny-plik-logu.ldf>', CHECKSUM;
```

Dla baz z większą liczbą plików podać MOVE dla **każdego**, nie ograniczać do dwóch. Bez `WITH REPLACE` na przypadkowym celu. Potwierdzić pełną historię, dane/JSON/audyt/tokeny i prawa, sprawdzić odczyt zgodną wersją aplikacji w izolacji oraz zachować wynik. Dopiero po osobnej decyzji operator przełącza usługę na zweryfikowaną odtworzoną bazę, aktualizuje konfigurację celu i powtarza smoke. Jeśli konieczne jest nadpisanie oryginalnego celu, wymaga to odrębnie zatwierdzonego planu DBA: zachowania bieżącej uszkodzonej/nowej wersji do analizy, sprawdzenia celu i plików, wyłącznego dostępu i świadomego REPLACE. Niniejszy przykład nie wykonuje takiego nadpisania.

## 8. Weryfikacja tej procedury

Próba wykonawcza drugiej rundy remediation wykorzystuje tylko własne `xKsef_Tests_<GUID>`, odcięty outbound, osobny keyring i API na 7184. Sprawdza aktualizację referencji 25→26 przez powyższe EF CLI, pełne dane 46 istniejących tabel, odmowę startu przed M7-A i poprawny start po niej. Oddzielny native backup/VERIFYONLY/restore porównuje kompletne dane 47 tabel z profilami, historią i Manage bez Read. Fizyczne pliki restore pochodzą z metadanych wyłącznie własnego celu; `REPLACE` w tym harnessie dotyczy tylko świeżo utworzonej własnej bazy, nie bazy użytkownika. Kopie robocze i bazy harnessu są usuwane, logi/dowody pozostają.

Dodatkowy rehearsal kolejności wykonuje na nowej własnej bazie: referencja 25 → BACKUP COPY_ONLY/CHECKSUM i VERIFYONLY → M7-A 26 → odtworzenie kopii sprzed aktualizacji → ponowne dokładne porównanie 46 tabel i historii 25. Potwierdza to także ścieżkę odzyskiwania poprzedniego schematu, zamiast polegania na samym VERIFYONLY lub Down.

Dokładny wynik, ograniczenia i dossier podaje raport drugiej rundy remediation. Lokalny test nie certyfikuje topologii produkcyjnej, uprawnień kont usług, nośnika/retencji kopii ani pełnego RPO/RTO instalacji. Te warunki muszą być potwierdzone przez operatora przed rzeczywistą aktualizacją. Nie wykonano migracji ani odtworzenia bazy właściciela.
