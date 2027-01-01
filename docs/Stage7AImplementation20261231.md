# Implementacja 7A — profil sprzedawcy

Prace: **2026-12-30–31**. Data raportu: **2026-12-31**. **7A0–7A7 wykonane i zweryfikowane; końcowa regresja 6656/6656, +149 względem 6507/6507. Gotowe do osobno zleconego niezależnego audytu.** Ten dokument jest raportem wykonawcy; nie stanowi niezależnego audytu, formalnego odbioru ani zgody na wdrożenie. Formalny baseline pozostaje **6507/6507**.

## 1. Stan referencyjny i zakres

Właściciel zlecił wszystkie pakiety 7A0–7A7. HEAD, lokalny master i lokalny origin/master na wejściu: `f237f7030f897c4f74f7b14de630ea918037d3da`. Jedynym nieśledzonym plikiem wejściowym był [plan wykonawczy](Stage7AImplementationPreparation.md). Zamrożono 1302 pliki w `artifacts/stage7a-implementation-20261230/entry-sources.json` oraz stan Git w `entry-git.txt`.

Potwierdzono sumy ośmiu dokumentów wymienionych w [formalnym odbiorze 7.0](Stage7PlanAcceptance20261229.md). Kontrakty 7.0 mają pierwszeństwo przed planem wykonawczym. Zachowano wszystkie 18 decyzji właściciela, dokumentacyjne zamknięcie S7-PLAN-AUD-R01–R03 i historyczne ograniczenia dowodowe. Nie redagowano zaakceptowanych analiz, kontraktów, audytów, raportów historycznych ani 25 wcześniejszych migracji.

Zakres obejmuje źródło danych sprzedawcy per tenant, delegowane prawo, persystencję, chronione odczyty i zapisy, API, provider i ustawienia React. Nie obejmuje protokołu przyjęcia/odświeżenia Seller na fakturze z 7C, issuance-v3/validate-draft z 7G, koordynatora 7B ani pozostałych 7B–7J. WPF nie rozwijano; kompiluje się jako istniejąca zależność zestawu testów, jego dokładny namespace jest wyłączony z regresji.

## 2. Rozliczenie pakietów

| Pakiet | Wykonanie i dowód przed przejściem dalej |
|---|---|
| 7A0 | Zamrożenie 1302 plików, referencji Git i integralności kontraktów |
| 7A1 | Domena, presence, DTO, EmailFormat-v1; 30/30 w `7a1/7a1-domain-contracts.trx` |
| 7A2 | Niezależne Manage i istniejące delegowanie; 72/72 w `7a2/7a2-permissions.trx` |
| 7A3 | M7-A, rzeczywiste SQL, scope i MARS×RCSI; końcowe 20/20 w `7a3/7a3-persistence-observer-fixed.trx` |
| 7A4 | API, ograniczone mapowanie błędów, provider/form-options; 62/62 w `7a4/7a4-api-provider-csrf-fixed.trx` |
| 7A5 | Ustawienia i panel grantów; React 38/38, przeglądarka 18/18, build poprawny |
| 7A6 | Rozszerzenie do 84 nowych przypadków .NET; wykonania 80/80 + 1/1 + 3/3, React 39/39, osiem rzeczywistych przekrojów 8/8; dalsze poprawki w końcowej regresji opisano w §12 |
| 7A7 | Pięć pełnych zestawów: 6656/6656; zachowane wszystkie wcześniejsze przypadki, manifesty źródeł/wyników, dossier i końcowa kontrola sprzątania dziesięciu własnych hostów/baz/keyringów |

Wyniki pakietów nakładają się i nie są sumowane do baseline. `progress.json` zachowuje kolejność i obserwacje. Ostateczne liczenie pochodzi wyłącznie z rozłącznych końcowych zestawów §9.

## 3. Zmiany domenowe, bazodanowe, backendowe i frontendowe

- `XKsef.Domain/Tenants/SellerProfileData.cs`, `TenantSellerProfile.cs`: jeden agregat, opcjonalne dane, zamrożona lista kontaktów, dokładne wartości i uporządkowanie, monotoniczny audyt zmian. Missing różni się od istniejącego pustego profilu.
- `xKsef.Contracts/Tenants/SellerProfileContracts.cs`, `xKesf.Application/Tenants/ISellerProfileService.cs`: typowane presence/merge, ścisły request, oddzielny read model ustawień i źródła. Nieznane/zdublowane pola wejściowe są odrzucane, także NIP, tenant, TaxEntity i audyt.
- `ITenantPermissionService.cs`, `TenantPermissionPolicy.cs`: `SellerProfile.Manage` jako niezależne prawo biznesowe. Dotychczasowa administracja grantami obsługuje je bez nowego systemu uprawnień.
- `TenantSellerProfileConfiguration.cs`, `AppDbContext.cs`, `SellerProfileTransactions.cs`, `TenantAuthorizationTransactions.cs`, `AuthorizationWriteInterceptor.cs`, `SellerProfileRepository.cs`: model, ochrona transakcji i DML oraz wersjonowane repozytorium.
- `SellerProfileService.cs`, `DependencyInjection.cs`, `SellerProfileController.cs`, `SellerProfileExceptionHandler.cs`, `SalesInvoiceApiConfiguration.cs`: GET/PUT, provider, limit 32000 B, sanitowane ProblemDetails i rejestracja usług.
- `SalesInvoiceContracts.cs`, `SalesInvoiceService.cs`: addytywne `sellerSource` i projekcja profilu przy inicjalizacji formularza. TaxEntity.Name jest wyłącznie propozycją w ustawieniach Missing.
- `xKsef.Web/src/features/sellerProfile`: klient z walidacją odpowiedzi, model edycji i formularz. `App`, `AppShell`, style, istniejący `ProductPermissions` i allowlista modułowych odmów API otrzymały potrzebne rozszerzenia. Domyślne zachowanie panelu produktów zachowano.
- Typy/options reader i `SellerSummary` prezentują dostępne grupy oraz informację Missing. Nie dodano edytora ani przycisku Refresh sprzedawcy na fakturze.

Pełny końcowy wykaz plików znajduje się w §17, a ich sumy w dossier. Zmiany istniejących testów zachowują ich rejestracje i cele: test zależności praw faktur wyodrębnia zakres `SalesInvoices.*`; nawigacja oczekuje dwóch kategorii ustawień; bootstrap i listy migracji oczekują 25 dawnych migracji oraz M7-A i jej tabeli; fixture usuwa własny profil przed usunięciem tenanta. Dawne dodatnie próby form-options i approval 6C mają jawnie utworzony profil, zachowują wcześniejsze asercje i wzmacniają porównanie źródła. Adapter SQLite zachowuje wszystkie tabele, indeksy, FK i CHECK, tłumacząc wyłącznie składnię typów i funkcji SQL Server. Dwa przeładowania w nowych testach 7A jawnie wybierają własnego tenanta, ponieważ istniejące odtwarzanie sesji wybiera pierwszego dostępnego tenanta.

Pomocniczy `TestEvidenceDirectory` kieruje wyniki zachowanych prób do własnego `XKSEF_TEST_EVIDENCE_ROOT` w repozytoryjnym artifacts. Skrypt pomiaru transportu React przeniesiono jako kod testowy do `xKsef.Tests/Infrastructure/measure-react-transport.mjs`, zachowując obliczenia i asercje. Nie zmieniono produkcyjnego koordynatora ani zależności aplikacji.

## 4. Migracja M7-A

Nowa migracja: `20261230115702_AddTenantSellerProfiles`, wraz z designerem i snapshotem modelu. Powstaje `TenantSellerProfiles`: PK/FK TenantId z Restrict, Data w wersjonowanym JSON, RowVersion, CreatedAt/By i UpdatedAt/By. CHECK sprawdza poprawny obiekt JSON z Version=1 oraz podstawowe warunki audytu; nie udaje pełnego walidatora wszystkich pól JSON. Limity i reguły danych egzekwują domena, mapowanie i chroniony writer.

Migracja nie tworzy profili, nie kopiuje nazwy z TaxEntity, nie wykonuje backfill faktur ani seed grantów. Down odmawia przed utratą danych, gdy istnieje jakikolwiek profil, także pusty, albo jakiekolwiek nadpisanie `SellerProfile.Manage` — SQL 51171. Zweryfikowano świeży schemat, round-trip pustego schematu, zachowanie dawnych rekordów, odmowę obu wariantów Down oraz brak pending model changes.

`NativeBackupRestoreRetainsBothTenantProfilesPermissionsAndHistoricalInvoice` wykonał natywny BACKUP COPY_ONLY i RESTORE do drugiej, osobno utworzonej i zweryfikowanej bazy syntetycznej. Porównał profile i tokeny A/B, grant, historycznego sprzedawcę faktury, jej wersję i historię migracji. Obie bazy i własny plik kopii usuwa fixture. To lokalna próba odtwarzania; nie wykonano zewnętrznej kopii ani migracji bazy roboczej.

## 5. Uprawnienia i izolacja

GET wymaga bieżącego dostępu i `SellerProfile.Manage OR SalesInvoices.Read`; PUT wyłącznie Manage. Admin dziedziczy Manage, User domyślnie go nie ma. Allow/Deny/Inherit zachowują obecną semantykę. Manage nie daje praw do faktur, produktów ani delegowania; EditDraft nie daje Manage. Administrator bez obu praw biznesowych nadal może użyć istniejącego panelu grantów.

Tenant i aktor pochodzą z kontekstu serwera. NIP odczytywany jest przez relację Tenant→TaxEntity i nie występuje w komendzie zapisu. Testy SQL i rzeczywista przeglądarka obejmują tenantów współdzielących TaxEntity, osobne profile/tokeny, niezależny zapis B podczas transakcji A oraz odmowę obcego tenanta. Nie zapisuje się TaxEntity przez profil.

Rzeczywiste próby MARS=false/true × RCSI=false/true obejmują committed deny oraz rollback administracji, zmianę roli, usunięcie członkostwa i dezaktywację. Osobny test zatrzymuje biznes przed natywnym COMMIT i potwierdza w DMV oczekiwanie revoke; po zwolnieniu biznes kończy się przed revoke, a następny PUT odmawia. Nie utożsamia się canManage z dawnego GET z aktualnym uprawnieniem.

## 6. Współbieżność i hierarchia blokad

Zapis używa własnej czystej transakcji: authorization Shared → chroniony odczyt Tenant/TaxEntity → `xKsef:seller-profile:{tenant:N}` Exclusive → sprawdzenie tokenu → merge/walidacja → DML → ponowna ochrona/prawa → natywny COMMIT. Odczyt używa Shared tego samego zasobu, także dla Missing. Ochrona identyfikacji i profilu jest spójna; odczyt Data i tokenu zwraca jedną wersję.

Deklaracja jest związana z rzeczywistą transakcją, połączeniem, tenantem, aktorem i trybem. Nie adoptuje foreign/ambient/dirty parent, nie konwertuje Shared→Exclusive i nie przechodzi po profilu do nowej blokady faktury, serii, VAT ani produktu. Provider może współdzielić wyłącznie rozpoznany własny read scope, pozostawiając COMMIT rodzicowi. Guard odrzuca mieszanie jednostek pracy, delete, zmianę klucza/audytu utworzenia i niechroniony DML. Mutacja profilu przez CTE jest jawnie odmawiana; nie zadeklarowano kompletnego parsera SQL.

Dwa create, również z identycznym payloadem, dają jednego zwycięzcę i AlreadyExists drugiego. Dwa update z V1 dają jeden COMMIT i VersionConflict drugiego. Zgodny no-op nie wykonuje materialnego UPDATE; stale no-op nadal odmawia. Utrata applock prowadzi do wykrycia i przerwania rzeczywistej transakcji; odrzucony kontekst nie jest używany ponownie. Zweryfikowany timeout 10 s zwraca LockUnavailable i pozostawia profile bez zmian.

Awaria przed natywnym COMMIT i awaria odpowiedzi po nim mają niezależną końcową kontrolę SQL całego stanu. Po COMMIT nie deklaruje się rollback na podstawie samego wyjątku. Profil nie ma receipt/replay; klient nie wykonuje automatycznego retry.

## 7. Macierz wymaganie–implementacja–test–dowód

Wszystkie ścieżki dowodów poniżej są względne do `artifacts/stage7a-implementation-20261230`. Szczegółowe rodziny z §11 planu są mapowane na konkretne asercje, nie traktowane jako licznik testów.

| Wymaganie / rodziny | Implementacja i konkretne próby | Dowód |
|---|---|---|
| A-R01; D01, S01/S05, H03, C03, I01, L01/L02 | TenantId PK/FK, ścisły request, readonly NIP; `MissingPartialFullAndUpdatesKeepTenantIdentityAndAllSourceData`, testy foreign/API i realne A/B wspólnego X | .NET 7A3/7A4/7A6, `7a6-real-second.json` |
| A-R02; D02–D08, V01–V04, RC01/02 | `SellerProfileTests`, w tym `AllOptionalBoundariesPreserveExactTextAndReportIndexedErrors`, merge missing/null, list replace/reorder, max/+1 i surowy tekst; nowa lista walidowana, historyczna pominięta zachowana | `7a1`, `7a6/7a6-expanded-final.trx`, `7a6-final-gaps.trx`, React |
| A-R03; S02/S03, H01/H02/H06/H07, C01/C02/C09 | RowVersion całego agregatu, monotoniczny audit/no-op, równoległy create/update, `FailureBeforeOrAfterNativeCommitHasAnIndependentlyVerifiedAtomicOutcome`, timeout/read-wait | .NET 7A3/7A6 i realne conflict/unknown |
| A-R04/A-R05; P01–P07, C04–C06, RC07/08, W02/W05 | `SellerProfilePermissionTests`, lifecycle API, MARS×RCSI deny/role/removal/inactive, natywna bariera COMMIT, realne grant/revoke bez Read faktur | `7a2`, `7a4`, `7a6` i `7a6-real-second.json` |
| A-R06; H01–H08 | Ścisły JSON/token, 400/401/403/405/409/413, limit 32000/32001 z/bez Content-Length, trailing slash, niepoprawne odpowiedzi 2xx | .NET API, klient React, standardowe testy outcome |
| A-R07; S04–S06, C01–C09, I04 | CHECK/FK, tracked/root/raw/CTE/ExecuteDelete, foreign/ambient/dirty parent, actor/tenant/S→X, utrata applock, native COMMIT i read scope | .NET SQL; `7a6-parent-guard.trx`, `7a6-final-gaps.trx` |
| A-R08; RC01–RC08, W01–W05, L03/L04 | Osobne base/sent/local/server i revision, ręczny diff/accept/cancel, dirty leave, 5xx/transport/invalid2xx unknown, nowe dane podczas save, A→B→A, utrata sesji i dwa odczyty w tym samym scope | React, standard Playwright, test red wyścigu i końcowy pełny przebieg, realne utraty odpowiedzi |
| A-R09; I01–I04, L05, X03 | Provider status/data/sourceVersion/NIP, inicjalizacja nowego widoku i brak auto-refresh; stary Draft/Approved bez podmiany; profil max i dokumenty 1/100/10000 | .NET historia, realne inicjalizacja/historia i załącznik pomiarów |
| A-R10; D06/D07, V01–V04, X02 | Zamrożony EmailFormat-v1, XML whitespace na kopii, Unicode, wiele @, limity, brak reinterpretacji historycznej nieprzesłanej listy; bez zmiany issuance-v2 | Domain, React, `HistoricalContactTextIsPreservedByOmissionAndEveryMaterialGroupChangesTheRootVersion`, dawna regresja snapshotów |
| A-R11; M01–M04, I02 | Addytywne M7-A, Down refusal profilu/grantu, restore, niezmienione dawne migracje i dokumenty | .NET SQL, manifest integralności |
| A-R12; X01–X03 | Pięć rozłącznych końcowych zestawów, surowe failed/interrupted, jawne pomiary i granice zakresu | §9–§13 i manifesty |

Weryfikacja obejmuje granice 7A; macierz nie zalicza protected Seller/source intentions z 7C ani gotowości issuance-v3 z 7G. Dowody dla zmiany praw w 3E–3F obejmują także zachowane wcześniejsze testy w pełnej regresji.

## 8. Wyniki celowane i historia wykonań

| Próba | Wynik | Rozliczenie |
|---|---:|---|
| 7A1 | 30/30 | Domena i kontrakty |
| 7A2 | 72/72 | Zawiera 35 wcześniejszych przypadków, nie jest przyrostem 72 |
| 7A3 pierwszy / rozszerzony / poprawiony | 8/8; 12/20; 20/20 | Observer DMV poprawiony dla rzeczywiście własnej bazy; failed zachowane |
| 7A4 pierwszy / poprawiony | 61/62; 62/62 | Fixture pobiera CSRF po loginie; mechanizm produkcyjny bez obejścia |
| 7A5 React | 38/38 | Pierwszy sandbox nie uruchomił workera; raport i log zachowane |
| 7A5 przeglądarka | 13/15; 18/18; 18/18 | Dwa nieprawidłowe selektory label zastąpiono rolą combobox; bez force-click |
| 7A6 .NET rozszerzony | 69/71; 71/71; błąd kompilacji; 74/74; 80/80; 1/1; 3/3 | CTE naprawione; test przerwanej transakcji i literówka nowego testu poprawione |
| 7A6 React / UI | 39/39; 13/13 | Presence zachowuje historyczne kontakty; UI zachowuje pracę |
| 7A6 rzeczywiste | 6/6; 8/8 | Nowe źródło, SQL, granty, konflikty, utraty odpowiedzi, historia i pomiary |
| 7A7 wyścig odczytów, stary build | 0/1 | Kontrolowane red; trace zachowany, poprawka generacji objęta końcowym zestawem |
| Pierwszy pełny .NET | 4763/4878, 115 failed | 111 błędów adaptera SQLite; trzy stare oczekiwania migracji i dodatnia próba nazwy bez profilu |
| Drugi pełny .NET | 4875/4879, 4 failed | Adapter naprawiony; pozostały oczekiwania migracji i fixture nazwy, następnie poprawione |
| Kontrola korekt przed ostatnim .NET | 54/55, następnie 56/56 | Uwzględniono osobne COMMIT poszczególnych Down i jawny profil w próbie 4C; oryginalne asercje zachowane |
| Pierwszy ukończony pełny standardowy Playwright | 421/426, 5 failed | Jedno ENOSPC przy zamykaniu kontekstu; cztery błędy przygotowania próby ignorującej Abort |
| Poprawione próby starego GET 200/401/403/500 | 4/4 | Wrapper fetch instalowany przed startem aplikacji przez reload; aplikacja zachowuje nowszy stan |
| Końcowy rzeczywisty 6C, pierwszy / poprawiony | 16/17; 17/17 | E06 tworzy jawny profil zamiast polegać na usuniętym fallbacku TaxEntity; powtórzono pełne 17 przypadków |
| Końcowy rzeczywisty 7A, pierwszy / poprawiony | 7/8; 8/8 | Po reload test jawnie wybiera swojego tenanta; powtórzono pełne osiem przypadków |
| Dodatkowy odczytowy pomiar SQL | 9/9 obserwacji | Po trzy odczyty przy 1/100/10000 liniach; poza licznikiem regresji |

Katalogi i nazwy raw rozróżniają wszystkie kolejne wykonania, również błędne i przerwane. Końcowej sumy nie skleja się z ich podzbiorów.

## 9. Pełna regresja

| Zestaw | Formalny baseline | Końcowy wynik | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794/4794 | 4879/4879 | +85 |
| GUS offline | 13/13 | 13/13 | +0 |
| React | 1223/1223 | 1262/1262 | +39 |
| Standardowy Playwright, jeden pełny przebieg, retries=0 | 409/409 | 426/426 | +17 |
| Rzeczywiste React–API–SQL | 68/68 | 76/76 | +8 |
| Razem | **6507/6507** | **6656/6656** | **+149** |

W końcowych zestawach: **0 błędów, 0 pominięć, 0 flaky; Playwright retries=0**. Pierwszy pełny .NET ujawnił brak adaptacji składni SQLite nowej tabeli oraz dawne oczekiwania źródła nazwy/migracji. Dwa wcześniejsze standardowe przebiegi przerwano po zmianie kandydata związanego z wyścigiem odczytów. Pierwszy ukończony przebieg 421/426 rozliczono oddzielnie, bez uznawania pięciu błędów za pominięte lub flaky. Pierwsze rzeczywiste 6C 16/17 i 7A 7/8 pozostają zachowane; ich pełne poprawione zestawy mają 17/17 i 8/8.

Końcowy kandydat testów jest skompilowany w osobnym katalogu Debug, z osobnymi plikami pośrednimi i niezmienionymi zależnościami produkcyjnymi. Dowiązania twarde ograniczają miejsce zajmowane przez zależności; sam zestaw testów ma osobny plik. `candidate-binary-manifest.json` potwierdza zgodność bibliotek produkcyjnych z aplikacją. Filtr wyklucza wyłącznie dokładny namespace WPF, SQL quota jest włączona przez dotychczasowe runsettings. Nie uruchomiono testów na bazie roboczej.

Build rozwiązania, TypeScript/Vite, kontrola licencji i diagnostyki sekretów zakończyły się powodzeniem, bez zmiany zależności. Po obu końcowych korektach fixture testów rzeczywistych ponownie sprawdzono TypeScript. Istniejące ostrzeżenia NuGet NU1902/NU1903, NU1510, CS8765/CS8602 i ostrzeżenia narzędzi nie są ukrywane. Nie wykonano aktualizacji pakietów poza zakresem.

Zakończone zestawy: `complete-dotnet/complete-dotnet.trx`, `complete-gus/complete-gus-offline.trx`, `verified-react.json` i `complete-standard.json`. Źródła sześciu konfiguracji rzeczywistych podaje tabela §10. `final-result-selection.json` wskazuje całe wybrane zestawy, a `final-regression-results.json` kontroluje TRX/JSON, exit codes, brak retry i sumę. `case-inventory-comparison.json` potwierdza zachowanie wszystkich **4794** wcześniejszych przypadków .NET, **1223** React, **409** standardowego Playwright i **68** rzeczywistych. Nowe rejestracje wynoszą odpowiednio 85, 39, 17 i 8; nie są zamiennikami usuniętych przypadków. GUS offline zachowuje 13/13. Końcowy standardowy Playwright: jeden pełny przebieg 426/426.

## 10. Rzeczywiste przekroje i pomiary

Dedykowany `playwright.stage7a.config.ts` korzysta z istniejącego preflight weryfikującego faktyczny PID, ścieżkę API i jedyną bazę jego sesji SQL. Każdy host ma unikalną syntetyczną bazę, własny keyring, wyłączony zewnętrzny HTTP i kontrolę sprzątania. Konta, hasła i dane są syntetyczne. Nie użyto launchera wskazującego bazę roboczą `xKsef`.

| Pełna konfiguracja | Wynik | Końcowy raw w głównym dossier |
|---|---:|---|
| VAT | 4/4 | `complete-real-vat.json` |
| Produkty | 13/13 | `complete-real-products.json` |
| Źródła produktów | 5/5 | `complete-real-sources.json` |
| 6C | 17/17 | `remediated-real-stage6c.json` |
| 6D | 29/29 | `complete-real-stage6d.json` |
| Nowe 7A | 8/8 | `confirmed-real-stage7a.json` |
| Razem | **76/76** | Sześć rozłącznych konfiguracji, retries=0 |

Osiem scenariuszy 7A sprawdza UI→API→SQL dla pełnego profilu, no-op/reload/provider, wspólnego TaxEntity, konfliktu z zachowaniem lokalnych danych, przerwanego transportu przed wysłaniem do serwera i utraty odpowiedzi po rzeczywistym 200/COMMIT, delegowania/revoke, nowego/starego widoku oraz kosztu przy 1/100/10000 liniach. Przed natywnym COMMIT dodatkowo wstrzykuje awarię interceptor transakcji w teście .NET; nie przypisuje się browser abort-before-send dowodu przerwania trwającego COMMIT.

Maksymalny profil zapisano przez prawdziwe API. Pomiary przeglądarkowe obejmują bajty żądania i odpowiedzi, czas pojedynczego odczytu form-options oraz końcową liczbę linii SQL każdego dokumentu. Odczytowy tryb `--seller-profile` istniejącego projektu `sql-probe` dodatkowo zmierzył niezależnie komendy EF i rundy protokołu SqlClient. Wszystkie **9/9** odczytów — po trzy przy dokumentach **1/100/10000** linii — dały **10 komend EF, 25 rund protokołu, 36711 B odebranych, 12390 B wysłanych i 16851 B serializowanego DTO**, bez zmiany danych/tokenu i bez DML. Pierwszy odczyt trwał 190,4235 ms, następne 5,3977–8,1917 ms; nie ukryto kosztu pierwszego uruchomienia ścieżki diagnostycznej.

Raw: `artifacts/stage6c-implementation/stage7a-20261230-regression-confirmed-stage7a/seller-profile-sql-cost.json`, log i exit=0 w `confirmed-profile-sql-cost.*`. Wybór dokumentów wykonano poza interwałem pomiaru. Repozytorium źródła nie przyjmuje identyfikatora faktury i nie czyta jej linii, dlatego mierzy się koszt odczytu jednego korzenia w obecności tych dokumentów, bez przypisywania mu kosztu całego ładowania faktury. Są to lokalne obserwacje, bez SLA, zimnego cache i produkcyjnego obciążenia. Pełna regresja zachowuje wcześniejsze pomiary kartoteki 100000 produktów i dokumentów 10000 linii z ich ograniczeniami.

## 11. Przyrost i sposób liczenia

Do końcowej sumy liczy się każdą zarejestrowaną próbę raz, w jej właściwym zestawie. Celowane przebiegi, test red, nieudane/przerwane próby, bootstrap/preflight, build, kontrola licencji, pomiary załączone do testów i manifesty nie zwiększają baseline. Formalny baseline nie zostaje zmieniony przez niniejsze wykonanie.

Przyrost **149 = 85 .NET + 39 React + 17 standardowy Playwright + 8 rzeczywistych**. Nowe .NET: 31 domena/kontrakty, 7 prawa, 32 SQL/persystencja i 15 API. Dodatkowy przypadek przerwania natywnego COMMIT z kontrolą ponownego użycia kontekstu uzupełnił 84 próby z 7A6 do końcowych 85. Pełne porównanie nazw przypadków nie wykazało żadnego ubytku starej regresji. Wynik wykonawcy **6656/6656** nie jest nowym formalnym baseline.

## 12. Błędy wykryte podczas wykonania

1. Kompilator .NET i worker Vitest w sandboxie nie miały dostępu do wymaganych procesów/named pipes. Zachowano logi przerwania i błędów; wykonania ponowiono z odpowiednim uprawnieniem środowiska.
2. Własny test DMV początkowo korzystał z obserwatora dopuszczającego wyłącznie globalną bazę fixture. Dodano observer z kontrolą rzeczywiście utworzonej osobnej bazy, zachowując rygor starego observera. Usunięto wtórne maskowanie wyniku przez cleanup MARS.
3. Fixture CSRF używał tokenu sprzed loginu; poprawiono kolejność pobrania. Dwa selektory browser label obejmowały tekst opcji; użyto dostępnych ról, bez zmiany produktu.
4. Nowy guard tabeli profilu przepuszczał DML przez CTE. Dodano ograniczoną odmowę tego kształtu, trwała próba SQL jest zielona. Nie jest to naprawa całego odziedziczonego OPT1-AUD-R01.
5. Test utraty applock próbował wycofać transakcję już przerwaną przez ochronę. Teraz potwierdza odrzucenie kontekstu i dalszą kontrolę prowadzi z nowego kontekstu.
6. Literówka nazwy DbSet w nowych testach restore/grantu spowodowała błąd kompilacji; poprawiona, następne 74/74.
7. Pełny .NET wykrył brak adaptacji `nvarchar(max)` i `LEFT` w pomocniczym SQLite. Adapter tłumaczy je na równoważne TEXT/substr, zachowując ograniczenia i dane; ponowna pełna regresja rozlicza wynik.
8. Kontrola żądań ujawniła wyścig pierwszego i nowszego GET w tym samym scope. Stary build odtwarza błąd 0/1. Pierwszy GET używa teraz tego samego licznika generacji co kolejne operacje; test jest w standardowym zestawie. Nie oparto naprawy wyłącznie na Abort.
9. Cztery rozszerzone próby błędów starego GET oczekiwały odpowiedzi po anulowaniu, lecz wrapper ignorujący Abort nie był instalowany w istniejącym dokumencie SPA. Dodano reload przed otwarciem formularza; poprawione próby przeszły 4/4. Nie usunięto żadnej z odpowiedzi 200/401/403/500.
10. Statyczne oczekiwania ostatniej migracji/tabeli wymagały dodania M7-A. Po bezpiecznym Down pustego M7-A późniejszy guard 6B pozostawia 25 migracji, ponieważ EF zatwierdza każdą migrację osobno; test potwierdza zachowanie historii i powrót do 26. Dawna próba 4C nie może już otrzymywać nazwy z automatycznego fallbacku TaxEntity — dostała jawny profil i zachowała wcześniejsze asercje.
11. Kopia dodatkowego katalogu zależności spowodowała ENOSPC, także przy zamykaniu jednego kontekstu Playwright. Własną niepełną kopię usunięto, a niezmienione zależności połączono dowiązaniami twardymi. Nie kasowano historycznych dowodów. Po zakończeniu wcześniejszych procesów i ich baz odzyskano ponad 11 GB. Błąd MSB3030 prototypu odrębnego katalogu pośredniego rozliczono przez CLI `UseAppHost=false` dla nieprzebudowywanych referencji; projektów aplikacji nie zmieniano.
12. Automatyczny przegląd zatwierdzeń 2026-12-30 nie mógł wykonać kolejnego polecenia z powodu wyczerpania kredytów workspace. Polecenie nie wystartowało; prace wznowiono 2026-12-31 po poleceniu właściciela. Nie obchodzono kontroli zatwierdzeń.
13. Rzeczywisty 6C E06 po usunięciu fallbacku TaxEntity nie miał nazwy wymaganej przy approval. Dodano jawny profil syntetyczny przed form-options, zachowując asercje approval, historii, zmiany produktu i replay oraz dodając kontrolę nazwy źródła. Pierwszy kompletny wynik 16/17 zachowany; powtórzony cały zestaw 17/17.
14. Nowy test 7A po reload zakładał zachowanie wybranego tenanta, podczas gdy istniejące odtwarzanie sesji wybiera pierwszego z listy. Odebrany profil „Preserved unknown” pochodził z innego własnego tenanta poprzedniego scenariusza. Po obu reload jawnie wybiera się właściwe ID, zachowując kontrolę zamrożenia kopii i historii SQL. Kod aplikacji nie wymagał zmiany; pierwszy pełny wynik 7/8 i trace zachowane, kolejne pełne osiem przypadków 8/8.

## 13. Nierozstrzygnięte obserwacje i ograniczenia

Pięć odziedziczonych Low pozostaje otwartych: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**. 4B-B pozostaje Deferred. Historyczne 402/409, E9 26/38, niewyjaśnione opóźnienia i luki dowodowe nie są zamykane wynikiem 7A. Nowy limit 413 trasy profilu nie naprawia starego 500/413.

Weryfikacja jest lokalna, na SQL Server LocalDB i Chromium, bez produkcyjnej topologii, obciążenia wielowęzłowego, live KSeF/GUS i rollout. Interceptor DML nie jest kompletnym parserem SQL ani barierą przeciw dowolnemu bezpośredniemu dostępowi administratora do bazy. Profile mają jeden wersjonowany format; nie deklaruje się zgodności ze starszym writerem po M7-A.

Odczyt po unknown potwierdza aktualny stan, nie autorstwo COMMIT. Formularz zachowuje rozdzielone bufory i wymaga świadomego przyjęcia odczytu. Po potwierdzonej utracie dostępu/sesji dane widoku są usuwane zgodnie z ochroną sesji.

## 14. Zgodność z kontraktami 7.0

Wykonano D01 i zakres 7A, U05-A oraz źródłową część R03-V05: opcjonalny profil, delegowanie, ścisłe presence i walidacja nowych kontaktów. Nie zmieniono decyzji podatkowych ani algorytmów finansowych. Nie nadano nowych oznaczeń hash/projection/rules faktury i nie reinterpretowano historycznego approval. Kontrakty 7.0 pozostają niezmienione.

## 15. Granice przekazania do 7C i 7G

7C otrzymuje chroniony provider, rozróżnienie Missing/Present, DataFormatVersion=1, sourceVersion i wszystkie grupy profilu oraz NIP. **7A nie dowodzi chronionego przyjęcia lub odświeżenia Seller, nie zamyka U06 i nie wdraża intencji sales-invoice/v5.** Zwykłe historyczne odczyty/zapisy pozostają zachowane; nie tworzono fikcyjnego provenance.

7B/7G otrzymują zamrożony helper EmailFormat-v1 bez zależności od UI gotowości. 7G dopiero wiąże go z issuance-v3 i validate-draft; 7I sprawdza pełny przekrój źródło→faktura→approval. W tej sesji tych pakietów nie rozpoczęto.

## 16. Dossier dla niezależnego audytu

Główny katalog dowodów: `artifacts/stage7a-implementation-20261230`. Zawiera wejście, raw TRX/JSON/logi/trace, skrypty wykonawcze, osobne próby failed/interrupted, pomiary i końcowe manifesty. Dowody hostów: nowe katalogi `artifacts/stage6c-implementation/stage7a-20261230-*`; dotychczasowe historyczne katalogi pozostają zachowane. Skrypty używają kontroli własności istniejącego harnessu.

`reference-integrity.json` potwierdza 8/8 zaakceptowanych dokumentów, 50/50 plików wcześniejszych migracji i 18/18 plików zależności/projektów. `candidate-code-manifest.json` zamraża 1258 plików kodu/zasobów, osobno od końcowej redakcji Markdown. Kolejne `final-code-manifest.json` i `handoff-code-manifest.json` zachowują stan sprzed dwóch korekt fixture. **Ostateczny** `final-candidate-source-manifest.json` obejmuje **1259 plików** i rozlicza wszystkie późniejsze zmiany: dwie fixture rzeczywiste, odczytowy tryb istniejącego SQL probe oraz jego jeden nowy plik. Potwierdza niezmienność kodu aplikacji, .NET, React i standardowego Playwright względem pełnych zielonych wykonań. Oba zmienione zestawy rzeczywiste powtórzono w całości. `diagnostic-binary-manifest.json` utrwala oddzielny program pomiarowy.

Zastane trzy pliki pomiarów 6D miały zachowane oryginały; wyniki wcześniejszych prób zapisujących stare ścieżki odłożono w dossier i przywrócono oryginalne bajty oraz sumy. `historical-measurements-restored.json` potwierdza 3/3. Dodatkowe 226 plików diagnostycznych wygenerowanych przez zachowane próby w dawnym katalogu 6B skopiowano z kontrolą sum; nie usuwano historycznych plików. Końcowy przebieg zapisuje nowe pomiary w osobnym katalogu.

`final-source-manifest.json`, `final-change-manifest.json` i `final-readiness-verification.json` wiążą końcowe źródła, dokumentację, zachowanie dawnych przypadków, niezmienność zależności/migracji/kontraktów i stan Git. `final-evidence-manifest.json` indeksuje raw dossier oraz własnych hostów; pliki binarne i build frontendu mają oddzielne manifesty. Do audytu należy przekazać także lokalny katalog artefaktów; jest ignorowany przez Git i czysty klon go nie zawiera. Nie wykonano zewnętrznej kopii tych dowodów. Następnym krokiem jest **osobno zlecony niezależny audyt 7A**, następnie decyzja właściciela. **7A i cały etap 7 nie są formalnie odebrane; 7B–7J nie rozpoczęto.**

## 17. Git i własne zasoby

Bez commita, push, stagingu i zmiany referencyjnego HEAD. Zmiany kodu/testów/migracji oraz dokumentacja pozostają w katalogu roboczym do przeglądu. Końcowy wykaz i kontrola whitespace są częścią dossier.

`final-cleanup-verification.json` potwierdza sprzątnięcie **10/10** własnych uruchomień hosta, ich baz i keyringów; znane własne bazy z wcześniejszych wykonań .NET również nie istnieją. Fixture .NET zakończyły disposal; plików kopii `xksef-stage7a-*.bak` nie ma. Odczyt katalogu LocalDB wykazał 11 dawnych baz testowych utworzonych 2026-11-28–2026-12-22, a więc przed tą implementacją; `historical-test-databases-preserved.json` utrwala ich daty. Pozostawiono je bez zmian. Nie wykonywano zapytań danych bazy roboczej. Zachowano dowody i zbudowane pliki potrzebne do odtworzenia kandydata; nie usuwa się cudzych procesów, baz, danych ani historycznych artefaktów.

Wykaz zmienionych plików (`M` — istniejący zmodyfikowany, `A` — nowy w tej implementacji; 61 plików):

```text
M AGENTS.md
A docs/Stage7AImplementation20261231.md
M xKesf.Application/SalesInvoices/SalesInvoiceService.cs
A xKesf.Application/Tenants/ISellerProfileService.cs
M xKesf.Application/Tenants/ITenantPermissionService.cs
M xKesf.Application/Tenants/TenantPermissionPolicy.cs
M xKsef.Api/Controllers/SalesInvoiceApiConfiguration.cs
A xKsef.Api/Controllers/SellerProfileController.cs
A xKsef.Api/ExceptionHandlers/SellerProfileExceptionHandler.cs
M xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs
A xKsef.Contracts/Tenants/SellerProfileContracts.cs
A XKsef.Domain/Tenants/SellerProfileData.cs
A XKsef.Domain/Tenants/TenantSellerProfile.cs
M xKsef.Infrastructure/DependencyInjection.cs
A xKsef.Infrastructure/Migrations/20261230115702_AddTenantSellerProfiles.cs
A xKsef.Infrastructure/Migrations/20261230115702_AddTenantSellerProfiles.Designer.cs
M xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs
M xKsef.Infrastructure/Persistance/AppDbContext.cs
M xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs
A xKsef.Infrastructure/Persistance/Configuration/TenantSellerProfileConfiguration.cs
A xKsef.Infrastructure/Persistance/SellerProfileTransactions.cs
M xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs
A xKsef.Infrastructure/Tenants/SellerProfileRepository.cs
A xKsef.Infrastructure/Tenants/SellerProfileService.cs
A xKsef.Tests/Application/SellerProfilePermissionTests.cs
M xKsef.Tests/Application/TenantPermissionPolicyTests.cs
M xKsef.Tests/Domain/ProductSourceTests.cs
A xKsef.Tests/Domain/SellerProfileTests.cs
A xKsef.Tests/Infrastructure/measure-react-transport.mjs
M xKsef.Tests/Infrastructure/SqliteTestSchema.cs
M xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs
A xKsef.Tests/Infrastructure/TestEvidenceDirectory.cs
M xKsef.Tests/Integration/BrowserAuthenticationFixture.cs
M xKsef.Tests/Integration/ProductSourceSqlTests.cs
M xKsef.Tests/Integration/SalesInvoice4CTests.cs
M xKsef.Tests/Integration/SalesInvoiceTests.cs
A xKsef.Tests/Integration/SellerProfileApiTests.cs
A xKsef.Tests/Integration/SellerProfilePersistenceTests.cs
M xKsef.Tests/Integration/Stage6DSqlMeasurements.cs
A xKsef.Web/playwright.stage7a.config.ts
M xKsef.Web/src/app/App.tsx
M xKsef.Web/src/app/AppShell.tsx
M xKsef.Web/src/app/styles.css
M xKsef.Web/src/features/products/ProductPermissions.tsx
M xKsef.Web/src/features/salesInvoices/SalesApiClient.ts
M xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx
M xKsef.Web/src/features/salesInvoices/SellerSummary.tsx
M xKsef.Web/src/features/salesInvoices/types.ts
A xKsef.Web/src/features/sellerProfile/profileEditor.ts
A xKsef.Web/src/features/sellerProfile/SellerProfileClient.test.ts
A xKsef.Web/src/features/sellerProfile/SellerProfileClient.ts
A xKsef.Web/src/features/sellerProfile/SellerProfilePage.tsx
M xKsef.Web/src/platform/api/ApiClient.ts
A xKsef.Web/tests/e2e/seller-profile.spec.ts
M xKsef.Web/tests/e2e/settings-navigation.spec.ts
M xKsef.Web/tests/stage6c/host/bootstrap/Program.cs
M xKsef.Web/tests/stage6c/product-integration.spec.ts
M xKsef.Web/tests/stage6d/sql-probe/Program.cs
A xKsef.Web/tests/stage6d/sql-probe/SellerProfileMeasurements.cs
A xKsef.Web/tests/stage7a/README.md
A xKsef.Web/tests/stage7a/seller-profile-real.spec.ts
```

`docs/Stage7AImplementationPreparation.md` pozostaje nieśledzonym plikiem wejściowym właściciela, z niezmienioną sumą; nie jest nowym wynikiem tej implementacji.
