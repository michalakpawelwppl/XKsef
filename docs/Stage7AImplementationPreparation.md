# 7A — przygotowanie implementacji profilu sprzedawcy

Data: **2026-12-30**. Status: **plan wykonawczy do decyzji właściciela; bez rozpoczęcia implementacji i bez formalnego odbioru 7A**. Jedynym nowym trwałym artefaktem tej pracy jest niniejszy dokument. Nazwy nowych klas, pól transportowych i kodów poniżej są projektem wykonawczym, nie opisem istniejącej funkcji.

## 1. Stan referencyjny i podstawa

HEAD i lokalne referencje są sprawdzane względem **`f237f7030f897c4f74f7b14de630ea918037d3da`**, master: `Formally accept Stage 7 implementation plan and close Stage 7.0`. Na wejściu working tree czyste, staging pusty. Nie wykonywano fetch, połączenia ze zdalnym Git, uruchomienia aplikacji, buildów, testów, migracji ani jakichkolwiek operacji bazowych. Stan wdrożenia i rzeczywista historia migracji bazy roboczej nie zostały potwierdzone.

Podstawę stanowią przeczytane materiały: [formalny odbiór 7.0](Stage7PlanAcceptance20261229.md), [aktualna analiza](Stage7SalesInvoiceFormAnalysisUpdated.md), [zaakceptowany plan 7.0–7J](Stage7SalesInvoiceFormImplementationPlan.md), [kontrakty 7.0](Stage7ContractDecisions20261229.md), [pierwotny audyt](Stage7IndependentPlanAudit20261229.md), [poprawki](Stage7PlanRemediation20261229.md) i [pozytywny reaudyt](Stage7IndependentPlanReaudit20261229.md). Uwzględniono [kontekst architektury](XKSEF_CONTEXT.md), historyczne kontrakty 3E/3F/C1 i ich odbiory w [głównym planie](SalesInvoiceImplementationPlan.md), [odbiór etapu 6](Stage6EAcceptance20261228.md) oraz [otwarte ustalenia](OpenFindings.md). Historyczne „niezaakceptowany” w dokumentach przygotowawczych zastępuje decyzja odbiorowa z 2026-12-29; nie redaguje się oryginałów.

**7.0 zamknięte.** Wszystkie 18 decyzji D01–D10/U01–U07/GUS-01 pozostaje wiążących. S7-PLAN-AUD-R01/R02/R03 zamknięte wyłącznie dokumentacyjnie. Nie otwiera się ich ponownie; ich wymagania wykonawcze nadal obowiązują. Dla 7A kluczowe są D01 A+A1+L1, właściwe pola D02-C, przygotowanie D03, U05-A, U06-A oraz R03-V05 i dostarczenie EmailFormat-v1. O01 obu audytów rozstrzygnięte: **7A odbiera profil/provider/prawa, pełna ochrona przyjmowania Seller na fakturze jest dopiero w 7C/7I**.

| Rozłączny zestaw | Historyczny formalny baseline |
|---|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794/4794 |
| GUS offline | 13/13 |
| React | 1223/1223 |
| Standardowy Playwright | 409/409 |
| Rzeczywiste React–API–SQL | 68/68 |
| **Razem** | **6507/6507** |

Baseline nie jest wynikiem tej sesji; przyrost **0**. Pięć Low pozostaje otwartych: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**. 4B-B Deferred; WPF poza rozwojem i obowiązkową regresją, z zachowaniem jego kodu, testów i problemów. Nie zmienia się finansów, decyzji VAT, poświadczeń lub zasad interpretacji prawa.

## 2. Zakres i granice 7A

| ID wymagania | Wynik należący do 7A |
|---|---|
| A-R01 | Jeden opcjonalny profil per TenantId; NIP z tenantowego TaxEntity, osobne dane profilu, brak współdzielenia ich według NIP |
| A-R02 | Name, Address, CorrespondenceAddress, Contacts, Eori z dokładnymi limitami; niekompletność dopuszczona, obecność profilu odrębna od kompletności |
| A-R03 | Wersja całego agregatu, serwerowy audyt, ochrona pierwszego create i kolejnych zapisów, atomowość, brak DELETE |
| A-R04 | SellerProfile.Manage: Admin default tak/User default nie, Inherit/Allow/Deny; niezależne od Read/EditDraft; GET przez Manage lub Read |
| A-R05 | Delegowanie przez istniejący mechanizm administratora i dostępny w React panel nowego prawa, bez nadania zwykłemu managerowi profilu prawa delegowania |
| A-R06 | GET/PUT, strict DTO/presence, stabilne błędy, CSRF, tenant i aktualne prawa także po wait/przed COMMIT |
| A-R07 | Chronione transakcje, stała kolejność tożsamość→profil, kontrola namespace, rzeczywistej transakcji/połączenia i zakaz DML bez ochrony |
| A-R08 | Ustawienia React: read-only NIP, pola opcjonalne, klawiatura, dirty, konflikt i unknown bez utraty danych lub automatycznego ponowienia |
| A-R09 | Typowany provider i addytywny stan źródła form-options; brak/niekompletny profil i brak mutacji istniejących faktur |
| A-R10 | Zamrożony czysty EmailFormat-v1 dla nowych kontaktów, do użycia w 7B i później 7G, bez zmiany bieżącego issuance-v2 |
| A-R11 | Addytywna migracja M7-A, świeża instalacja/upgrade/bezpieczny Down i plan restore, bez backfill oraz zmian starych migracji |
| A-R12 | Własne dowody jednostkowe/API/SQL/React/Playwright i realne przekroje, pełna regresja względem 6507, osobny niezależny audyt i decyzja odbiorowa |

Nie należą do 7A: compare/resolve/intencje stron, pięć masek refresh Seller, kontrola nowych intencji podczas zapisu faktury, nowe metadane pochodzenia faktury, sales-invoice/v5, fa3-model-v4, issuance-v3, pełne C01–C06 kartoteki, wspólne jądro U04 i rejestr kontrahenta, GUS, edytory faktury z 7D, reconciliation faktur z 7H. Nie dodaje się nowego procesu approve/issue, autosave, lease, auto-merge, XML/PDF, integracji live lub nowych zależności. Rozwiązanie lokalnej niepewności PUT ustawień jest częścią karty 7A, nie implementacją całego 7H.

## 3. Zweryfikowany stan kodu

Ścieżki w tej sekcji wskazują istniejące pliki referencji; nowe pliki są wyszczególnione dopiero w §10. Wnioski wynikają z odczytu implementacji i asercji, bez ich uruchamiania.

| Istniejący plik / mechanizm | Fakt i konsekwencja wykonawcza |
|---|---|
| [Tenant](../XKsef.Domain/Tenants/Tenant.cs), [TaxEntity](../XKsef.Domain/Tenants/TaxEntity.cs), [konfiguracja Tenant](../xKsef.Infrastructure/Persistance/Configuration/TenantConfiguration.cs), [konfiguracja TaxEntity](../xKsef.Infrastructure/Persistance/Configuration/TaxEntityConfiguration.cs) | Tenant ma Id/Name/IsActive/DefaultIsKsefRequired/TaxEntityId; FK Restrict. TaxEntity ma Id/Nip/Name; Nip max 10 unique, Name max 200. Nie ma profilu, adresu lub tokenu profilu. Profil nie może rozszerzać współdzielonego rekordu jako ustawień firmy |
| [TenantService](../xKsef.Infrastructure/Tenants/TenantService.cs) | Create ponownie używa TaxEntity dla istniejącego NIP; nowy tenant i jego Admin są niezależni. GetTaxEntity filtruje aktywny tenant. W przejrzanych ścieżkach nie ma funkcji edycji istniejącego NIP/TaxEntityId; nowa funkcja nie ma jej dodawać |
| [AppDbContext](../xKsef.Infrastructure/Persistance/AppDbContext.cs) | ApplyConfigurationsFromAssembly, jawne SaveChanges guardów/historii; brak ogólnego filtra tenantów. TenantSellerProfiles wymaga własnego jawnego scope i guardu. Dodanie DbSet bez obsługi write path nie zapewni izolacji/autoryzacji |
| [TenantAccessService](../xKsef.Infrastructure/Tenants/TenantAccessService.cs), [TenantPermissionService](../xKsef.Infrastructure/Tenants/TenantPermissionService.cs) | Fakty członkostwa/roli/aktywności i nadpisania odczytywane aktualnie, w ochronie ReadFactsAsync. Serwis sprawdza zgodność kontekstów faktów. Nie zastępować ich claimem roli z logowania lub innym DbContext |
| [TenantPermissions](../xKesf.Application/Tenants/ITenantPermissionService.cs), [polityka](../xKesf.Application/Tenants/TenantPermissionPolicy.cs) | Allow/Deny/Inherit; PermissionsManage tylko Admin. Wyjątki dla produktów i serii, inne prawa wiążą się z SalesInvoices.Read. Potrzebna osobna gałąź Manage, przed końcową zależnością od Read. Nie zmieniać polityki dokumentów |
| [administracja](../xKsef.Infrastructure/Tenants/TenantPermissionAdministrationService.cs), [API grantów](../xKsef.Api/Controllers/TenantPermissionsController.cs), [konfiguracja nadpisań](../xKsef.Infrastructure/Persistance/Configuration/TenantPermissionOverrideConfiguration.cs) | Lista generowana z Business; Set sprawdza dokładną nazwę i enum, wersję wiersza, bieżącego administratora i członkostwo celu. Autoryzacja Exclusive, Tenant UPDLOCK/HOLDLOCK. W bazie CHECK dotyczy Value, nie zamkniętej listy nazw: nowe prawo nie wymaga migracji/seed istniejących grantów |
| [TenantAuthorizationTransactions](../xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs), [SqlTransactionLocks](../xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs) | SQL READ COMMITTED, authorization Shared dla biznesu/Exclusive dla administracji, 10 s applock, rozpoznana natywna transakcja/połączenie, OrderIds jako ordinal pełnego GUID N. BeforeLockAsync nie zna nowego namespace profilu. BeginBusiness z zakończoną deklaracją nie jest dowolnym kontenerem na późniejsze zasoby |
| [SourceLocks](../xKsef.Infrastructure/Persistance/SalesInvoiceSourceLocks.cs), [ProductWriteGuard](../xKsef.Infrastructure/Persistance/ProductWriteGuard.cs), [interceptor DML](../xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs) | Źródła produktów mają odrębne deklarowanie/weryfikację, kontrolę przed DML i guard zapisu. Są wzorcem ochrony, nie gotową obsługą profilu. Rozszerzenie tabel chronionych musi zachować obecne kształty SQL i negatywne testy; nie ogłaszać rozwiązania OPT1 |
| [TenantAuthorizationFilter](../xKsef.Api/Authorization/TenantAuthorizationFilter.cs), [TenantsController](../xKsef.Api/Controllers/TenantsController.cs) | Tenant z X-Tenant-Id i bieżącego dostępu. Istniejące API tenantów dotyczy m.in. tworzenia/listy i preferowanego poświadczenia; nie jest ogólnym API profilu firmy. Nowy endpoint nie korzysta z uprawnień CredentialService |
| [VatSettingsController](../xKsef.Api/Controllers/VatSettingsController.cs), [VatSettingsService](../xKsef.Infrastructure/ReferenceData/VatSettingsService.cs) | Istniejący wzorzec oddzielnych ustawień, tokenu i krótkich transakcji. Nie kopiować wymogu Read dla zapisu ani zależności od katalogu VAT do nowego profilu. Limit VAT 16000 B nie jest automatycznie limitem pełnego profilu |
| [Service.FormOptionsAsync/PrepareAsync](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs), [DTO](../xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs) | Form-options bierze nazwę/NIP z TaxEntity, a Prepare poza NIP przyjmuje dane Seller klienta. Nowy provider ma zastąpić źródło read modelu; sam ten przyrost nie zamyka luki źródłowego zapisu Seller. Prepare/protokół/intencje w 7C |
| [formState](../xKsef.Web/src/features/salesInvoices/formState.ts), [SalesInvoiceForm](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx) | newDraft kopiuje options.seller. Load używa loaded.draft przed newDraft; GET/save nie należy zastępować nowymi options. Istnieje useBlocker/registerLeaveGuard/beforeunload oraz ochrona nowszej lokalnej rewizji |
| [App](../xKsef.Web/src/app/App.tsx), [AppShell](../xKsef.Web/src/app/AppShell.tsx), [VAT page](../xKsef.Web/src/features/referenceData/VatSettingsPage.tsx) | Lazy routing /app/settings/vat, menu Ustawienia; brak trasy profilu. VAT page jest wzorcem umiejscowienia, lecz nie kompletnym wzorcem dirty/unknown/generacji wymaganych w nowym formularzu |
| [ProductPermissions](../xKsef.Web/src/features/products/ProductPermissions.tsx) | Jedyny znaleziony panel granularnych grantów React filtruje Products.* i jest otwierany z produktów. Nie wystarczy dopisać Manage do backendu: potrzebny ograniczony panel prawa profilu dostępny bez Products.Read/SalesInvoices.Read. Nie rozbudowywać przy tym całej administracji |
| [ApiClient](../xKsef.Web/src/platform/api/ApiClient.ts), [RequestContext](../xKsef.Web/src/platform/session/RequestContext.ts), [BrowserSessionStore](../xKsef.Web/src/platform/session/BrowserSessionStore.ts) | Tenant/session generations, Abort i assertCurrent, CSRF, brak automatycznego replay mutacji, unknownMutationOutcome. Lista rozpoznanych permission w 403 nie zawiera SellerProfile.Manage: wymaga wąskiego rozszerzenia, aby odmowa prawa nie usuwała aktywnego tenanta |
| [SalesInvoiceApiConfiguration](../xKsef.Api/Controllers/SalesInvoiceApiConfiguration.cs), [handler](../xKsef.Api/ExceptionHandlers/SalesInvoiceExceptionHandler.cs) | Mapowanie ProblemDetails jest ograniczone ścieżką sprzedaży/grantów; nowa trasa profilu nie jest automatycznie objęta. Zaplanować własne ograniczone mapowanie, nie poszerzać wszystkich KeyNotFoundException do jednego 404 |

Stan źródeł migracji: **25** plików metadanych głównego AppDbContext, ostatnia `20261218080429_AddSalesInvoiceProductSources`. Nie jest to stwierdzenie o migracjach zastosowanych na bazie roboczej.

### 3.1. Istniejące testy stanowiące punkt odniesienia

Odczytane m.in. [TenantPermissionPolicyTests](../xKsef.Tests/Application/TenantPermissionPolicyTests.cs), [TenantPermissionServiceTests](../xKsef.Tests/Infrastructure/TenantPermissionServiceTests.cs), [TenantAuthorizationContractTests](../xKsef.Tests/Infrastructure/TenantAuthorizationContractTests.cs), [TransactionTests](../xKsef.Tests/Integration/TenantAuthorizationTransactionTests.cs), [SharedTransactionTests](../xKsef.Tests/Integration/TenantAuthorizationSharedTransactionTests.cs), [AuditTests](../xKsef.Tests/Integration/TenantAuthorizationAuditTests.cs), [TenantUsersTests](../xKsef.Tests/Integration/TenantUsersTests.cs), [ProductDmlGuardTests](../xKsef.Tests/Integration/ProductDmlGuardTests.cs), [ProductMigrationTests](../xKsef.Tests/Integration/ProductMigrationTests.cs) i [settings-navigation.spec](../xKsef.Web/tests/e2e/settings-navigation.spec.ts).

Konkretne kolizje przyszłej zmiany z obecnymi asercjami: `ReadDenyBlocksDocumentRightsIncludingExplicitAllows` iteruje Business poza starymi wyjątkami i uznałby nowe Manage za prawo dokumentu; zawęzić jego zbiór do rzeczywistych praw dokumentowych i dodać osobną asercję niezależności, zachowując obie istniejące rejestracje ról. Test nawigacji oczekuje jednego linku ustawień: dostosować oczekiwanie do dwóch kategorii, nadal badając VAT, oba viewporty, Tab/Escape i brak utraty tenanta po 403. Nie usuwać/skip starych przypadków. Testy MARS/RCSI i shared transaction badają faktyczny natywny COMMIT oraz rollback; nie zastępować ich InMemory.

## 4. Model domenowy, pola i walidacja

Projekt: `TenantSellerProfile` w Domain/Tenants, osobny od Tenant i Contractor. Klucz TenantId, `SellerProfileData` w formacie v1, RowVersion, CreatedAt/By i UpdatedAt/By. Data zawiera wyłącznie pola tabeli poniżej; JSON przechowuje wersję formatu, a nie token współbieżności. Wersja formatu `1` i 8-bajtowy rowversion mają różne znaczenie. Nie ma osobnej rewizji faktury ani OperationId profilu.

| Pole danych | Typ i reguły zapisu | Pustka i granice |
|---|---|---|
| Name | nullable string, max 512 jednostek UTF-16 tak jak .NET | null i jawny pusty tekst przechowywane bez cichego trim; nazwa nie jest wymagana do zapisu profilu. Brak wartości nie oznacza gotowości faktury |
| Address | nullable typowany obiekt CountryCode/Line1/Line2/Gln | null odróżnione od istniejącego niekompletnego adresu; utworzenie obiektu wymaga CountryCode `[A-Z]{2}` |
| CorrespondenceAddress | osobny obiekt tego samego typu | Nie alias do Address/Line2; samo otwarcie sekcji UI nie tworzy obiektu |
| CountryCode obu adresów | string dwóch wielkich liter, wymagany technicznie w istniejącym obiekcie | Nie wyprowadzać z NIP/korespondencji; słownik gotowości FA(3) dopiero przez właściwy walidator faktury, nie nowa interpretacja podatkowa |
| Line1/Line2 obu adresów | nullable string, każda max 512 | Linie nie są parsowane na ulicę/miasto; techniczny zapis nie wymaga kompletnego adresu |
| Gln obu adresów | nullable string max 13 | Tekst `ABC` i zera wiodące dozwolone; bez nowej reguły cyfr/checksum |
| Contacts | lista 0..3 uporządkowanych nie-null par Email?/Phone? | Pusta lista kanoniczna []; brak sortowania/deduplikacji, para null/null jawnie przesłana pozostaje parą. Nie dodawać takich par samym renderem |
| Email | nullable string, surowy limit 255, EmailFormat-v1 dla jawnie przesłanej listy | null dopuszczony; pusty tekst jest inną wartością i nie przechodzi EmailFormat-v1. Nie zamieniać go automatycznie na null |
| Phone | nullable string max 16 | Bez wymyślonej walidacji numeru/formatowania, zachowane plusy i zera |
| Eori | nullable string max 256 | Bez zewnętrznego rejestru, potwierdzania statusu lub zastępowania NIP |
| NIP w read modelu | read-only string z TaxEntity po relacji aktywnego tenanta | Nie jest właściwością zapisywanego ProfileData; żadnej lokalnej kopii profilu służącej jako autorytet NIP |

**Brak profilu:** brak wiersza, data=null, version=null, status Missing. **Istniejący pusty/niekompletny profil:** jest wiersz z wersją, data z optional null/[], status Present. Nie usuwać pustego profilu i nie zamieniać go na Missing. Przy istnieniu pustej nazwy nie podkładać TaxEntity.Name. Obecność profilu nie oznacza gotowości do wystawienia. Read model może zawierać informację o brakującej nazwie/adresie; nie deklaruje pełnego `isReadyForIssuance`.

### 4.1. Obecność właściwości i merge

Nowa ścieżka nie ma starego klienta profilu, ale już w 7A zachowuje wymagane przez T7-A1/R03 rozróżnienie missing i nowego inputu. Request `data` jest obiektem, nie null; `expectedVersion` ma obowiązkową obecność. Pola Data są opcjonalne w transporcie z typowanym znacznikiem obecności aż do merge pod blokadą. Bez uniwersalnego JSON Patch i bez dziedziczenia defaultów z nadesłanego niepełnego DTO.

| Wejście | Create | Update z poprawną wersją |
|---|---|---|
| Pole pominięte | null lub [] dla Contacts | Zachować bieżącą zapisaną wartość |
| Name/Eori jawnie null | null | Świadomie wyczyścić |
| Address/CorrespondenceAddress null | null | Usunąć wskazany obiekt razem z jego GLN; UI uprzednio pokazuje rzeczywistą utratę |
| Obiekt adresu, liść pominięty | Domyślne nullable liście; kraj nadal wymagany | Zachować dany liść istniejącego obiektu; przy utworzeniu wymagany kraj |
| Nullable liść adresu null | null | Wyczyścić liść; CountryCode=null w zachowanym obiekcie odrzucić |
| Contacts pominięte | [] | Zachować dokładny tekst i kolejność, bez ponownego traktowania historii jako nowego inputu |
| Contacts=null lub [] | [] | Jawne wyczyszczenie listy |
| Contacts jako lista | Walidacja wszystkich par, potem zapis | Całkowita zamiana listy z walidacją wszystkich par, bez merge po indeksie |

Nieznany człon (w tym nip/tenantId/actorId/audit/version wewnątrz Data), zły typ lub zduplikowany człon JSON daje 400. Rozróżnienie presence musi przetrwać request→command→repository. Walidacja składni i limitu żądania może być przed transakcją; walidacja scalonego stanu wymaga aktualnego odczytu pod ochroną. Nie zwracać danych profilu przy błędzie uprawnienia.

### 4.2. EmailFormat-v1 i granica R03

7A dostarcza jedną czystą, zamrożoną regułę Domain, opartą na lokalnym [TAdresEmail](analysis/fa3-sources/ElementarneTypyDanych_v10-0E.xsd). Widok do walidacji wykonuje wyłącznie XML whitespace collapse xsd:token (spacja/tab/CR/LF), min 3/max 255 i zamrożony wzorzec `(.)+@(.)+`. Nie zastępować go .NET MailAddress, pełnym RFC, DNS/MX, liczeniem pojedynczego @ lub wymogiem kropki domeny. Nie używać ogólnego Trim/collapse całego Unicode zamiast kontraktu XML. Surowa długość 255 i dotychczasowe ograniczenia XML nadal obowiązują. Sprawdzanie kopii nie zmienia zapisanej wartości.

Nowa jawna lista kontaktów profilu z niepoprawnym Email daje **400 InvalidEmailFormat** z `data.contacts[index].email`, atomowo. Pominięta lista przy update pozostaje bez zmian. `a@b` i null nie blokują; `abc`, `a@`, `@b`, pusty tekst nie przechodzą. Testy obejmują też XML whitespace, wiele @ zgodnie z zamrożonym wzorcem, Unicode, limit/over i raw przed/po. Wartości graniczne weryfikować niezależnymi oczekiwaniami i zamrożonym lokalnym typem, nie wyłącznie helperem porównanym do siebie.

7A **nie zmienia** SalesInvoiceIssuanceValidator, RulesVersion capture ani czytników historii. 7B użyje tej reguły dla C05; 7G dopiero zwiąże ją z issuance-v3, walidacją faktur i nowym capture. Nowy zapis źródłowych kontaktów ma celowo ostrzejszy warunek niż technicznie dopuszczalny zwykły save starego Draft z niewłaściwym e-mail. Nie tworzyć zależności Domain od UI/7G.

## 5. Persystencja i plan migracji M7-A

Projekt tabeli `TenantSellerProfiles`:

| Kolumna / ograniczenie | Ustalenie wykonawcze |
|---|---|
| TenantId uniqueidentifier NOT NULL | PK i FK→Tenants.Id, ValueGeneratedNever, DeleteBehavior.Restrict. Jedyny tenantowy profil, bez klucza po TaxEntityId/NIP |
| Data nvarchar(max) NOT NULL | Typowany JSON SellerProfileData z `Version=1`; converter i comparer robią bezstratne kopie list/adresów jak istniejący SalesInvoiceJson, bez mutowania współdzielonych instancji |
| RowVersion rowversion NOT NULL | EF IsRowVersion/ConcurrencyToken, 8 bajtów; obejmuje cały Data i audit jednego wiersza |
| CreatedAt/UpdatedAt datetimeoffset NOT NULL | UTC TimeProvider z serwera, UpdatedAt>=CreatedAt; przy materialnej zmianie i nierosnącym zegarze zapewnić monotoniczny audit jak istniejące wzorce |
| CreatedBy/UpdatedBy nvarchar(450) NOT NULL | Aktor z kontekstu; CreatedBy/At i TenantId niemutowalne. Bez nowego kaskadowego FK do użytkownika zmieniającego historyczny audyt |
| CHECK Data/Version | Poprawny obiekt JSON, wspierana wersja 1 z jawnym warunkiem nie-null; nie opierać CHECK wyłącznie na porównaniu dającym SQL UNKNOWN dla brakującej wersji. Wyrażenie ma bezpiecznie obsługiwać malformed JSON |
| CHECK audit/identyfikacja | UpdatedAt>=CreatedAt, brak pustego klucza/aktora według ustalonego kontraktu. PK/FK/NOT NULL/rowversion weryfikowane rzeczywistym SQL |

Limity i kształty zagnieżdżonych danych egzekwuje czysty walidator agregatu na każdej chronionej ścieżce tracked write; CHECK ISJSON nie jest deklarowany jako pełna walidacja semantyczna Data. Oddzielne negatywne testy SQL badają rzeczywiste gwarancje PK/FK/JSON/version/audit. DML poza kontrolowanym EF jest blokowane przez rozszerzony guard, z zachowaniem jawnego wyjątku dla migracji/izolowanego maintenance. Nie ma obietnicy odporności na właściciela bazy wykonującego dowolny SQL poza aplikacją.

Jedna logiczna migracja M7-A tworzy tabelę i ograniczenia; wygenerować pliki EF i nowy snapshot dopiero w implementacji, bez ręcznego timestampu w tym planie. Nie edytować 25 istniejących metadanych/migracji. Brak INSERT SELECT z TaxEntities, grantów dla wszystkich użytkowników, zmian Tenants/TaxEntities/faktur/operacji/approval i kopiowania starej nazwy do nowego profilu. Prawa Inherit wynikają z kodu, bez masowych wpisów.

Kolejność przyszłej weryfikacji:

1. Kandydat ze spisem migracji i oryginalnymi plikami. Na własnej syntetycznej bazie dojść do ostatniej referencji; zasiać dwa tenanty jednego TaxEntity, trzeci obcy, role/granty, stare Draft/Approved, historię/receipt, katalogi i produkty.
2. Zapisać wartości/JSON/audyt/tokenty istniejących rekordów; zastosować M7-A. Potwierdzić zero nowych profili oraz zgodność wszystkich wcześniejszych danych, modelu i historii migracji. Osobno pełna świeża instalacja przez cały łańcuch; historycznych preflight nie obchodzić.
3. Utworzyć profile i wykonać kontrolowane zapisy. Sprawdzić ograniczenia i concurrency na SQL Server, MARS/RCSI według §8/§11. Token i audyt mają odnosić się do pełnego stanu po COMMIT.
4. Down przy jakimkolwiek zapisanym profilu **odmawia** przed utratą danych, także dla pustego profilu. Konserwatywnie odmawia również przy istniejących nadpisaniach SellerProfile.Manage, których stare binaria nie obsłużą. Bez danych i takich nadpisań round-trip Down/Up jest dopuszczalny na syntetycznej bazie. Nie usuwać danych automatycznie, żeby umożliwić Down.
5. Backup/restore lub roll-forward sprawdzić na własnej bazie, także z profilami i grantami. Nie traktować starego binarium jako bezpiecznej degradacji po użyciu nowych danych. Osobno opisać zachowanie całego zestawu schema/API/UI; nie zmieniać CredentialService.

7A nie jest samodzielnym wdrożeniem pełnego źródłowego Seller. Przyszły rollout etapu po integracji zachowuje U06: odcięte stare writery, zgodne migracje/binarne API/UI, osobna autoryzacja wdrożenia. Nie zakłada się mieszanego rolling deployment. Baza robocza/live nie jest zasobem testowym.

## 6. API, DTO i usługi

### 6.1. Usługi i granica odpowiedzialności

Application: `ISellerProfileService.ReadAsync/WriteAsync(tenant, actor, ...)`, command z presence i expectedVersion oraz `ISellerProfileSourceReader` zwracający typowany odczyt. Infrastructure realizuje repository/unit of work, blokady, aktualne permission checks i audyt. Domain zna dane/reguły, Contracts zna transport, API mapuje bez utraty presence. Rejestracje scoped w istniejącym DependencyInjection; brak nowego mediatora lub ogólnego jądra komend. Nowa funkcja nie woła VAT settings, kartoteki lub poświadczeń, aby ustalić prawo zapisu profilu.

### 6.2. Read model i request

Trasa zgodna z 7.0: **GET/PUT `/api/tenant/seller-profile`**, `[Authorize]`, `TenantAuthorizationFilter`, NoStore, scope tenant. Nie ma ID profilu w URL/body; wybiera go wyłącznie zweryfikowany X-Tenant-Id. NIP/TaxEntityId/tenant/aktor nie są nadpisywalnym inputem. Wstrzyknięte obce identyfikatory są nieznanymi polami, nie sugestią innego źródła.

GET i PUT success zwracają: `status: Missing|Present`, `data: ProfileFields|null`, `version: base64|null`, `nip`, `canManage`, `dataFormatVersion: 1` oraz przydatną wyłącznie w ustawieniach `suggestedName` z TaxEntity.Name dla Missing. Dla Present dane zawierają wszystkie kanoniczne pola, Contacts zawsze tablica; Version musi mieć dokładnie 8 bajtów po dekodowaniu. Brak profilu to **200 Missing**, nie 404 ani tworzenie w tle. Name suggestion to nie nazwa źródłowa. Odczyt profilu nie zależy od gotowości katalogu VAT.

PUT: `{ expectedVersion: null|base64, data: { name?, address?, correspondenceAddress?, contacts?, eori? } }`. `expectedVersion` musi wystąpić; null jest wyłącznie zamiarem create. `data` musi wystąpić jako obiekt; `{}` może utworzyć pusty profil. Missing pól stosuje §4.1. Nowy UI zwykle wysyła wszystkie świadomie edytowane wartości; pominiętej listy nie zamienia na [] przez default w mapperze.

| Stan istniejący / token | Skutek |
|---|---|
| Brak wiersza i expectedVersion=null | Jeden create, 200 Present z nowym tokenem |
| Istnieje wiersz i expectedVersion=null | 409 SellerProfileAlreadyExists, również dla takiej samej treści |
| Brak wiersza i poprawny token nie-null | 409 SellerProfileVersionConflict, bez tworzenia wiersza |
| Istnieje i zgodny token | Merge, walidacja; materialna zmiana daje nowy rowversion/audyt; poprawny no-op zwraca 200 bez sztucznego UPDATE/tokena |
| Istnieje i nieaktualny token | 409 SellerProfileVersionConflict przed DML, także przy identycznej końcowej treści |
| Błędne Base64, inna długość, pusta wartość, pominięty token | 400 InvalidSellerProfileVersion/InvalidRequest, nie próba dopasowania tokena |

Nie ma POST, DELETE, PATCH ani gwarancji OperationId/replay. Ponowienie create po sukcesie nie jest replay: ma konflikt. Wersja nie jest czasem i klient nie generuje jej sam. Błędu rowversion nie rozwiązywać automatycznym GET→podstaw Version→PUT.

### 6.3. Statusy i błędy

| HTTP / kod | Warunek / postcondition |
|---|---|
| 200 | Spójny odczyt lub zatwierdzony zapis/no-op profilu; bez dodatkowej mutacji faktur |
| 400 InvalidTenantHeader | Brak/zły X-Tenant-Id, zachowany filtr |
| 400 InvalidRequest / InvalidSellerProfileVersion | Nieczytelny JSON, unknown/duplicate member, złe typy/envelope/token; brak skutków biznesowych |
| 400 InvalidSellerProfile / InvalidEmailFormat | Issues z dokładnym path/kodem: limit, kraj, contact count/null element, email; atomowa odmowa całego zapisu |
| 400 CSRF | Dotychczasowy browser filter; brak automatycznego replay po pobraniu nowego tokena |
| 401 | Brak/utrata sesji; dotychczasowe wyczyszczenie kontekstu |
| 403 PermissionDenied | Brak Manage na PUT lub obu Manage/Read na GET, przy nadal ważnym dostępie. `permission: SellerProfile.Manage` jako rozpoznany kod modułu, dla GET opis alternatywy Read w komunikacie/kontrakcie, bez nowego prawa SellerProfile.Read |
| 403 z istniejącego filtra | Brak członkostwa/aktywny tenant niedostępny; dotychczasowa weryfikacja dostępu i bezpieczna zmiana kontekstu |
| 409 SellerProfileAlreadyExists / SellerProfileVersionConflict | Wyścig create/token; zapis i audyt bez częściowego skutku |
| 409 SellerProfileLockUnavailable | Kontrolowany brak uzyskania zasobu; po pewnym rollback brak zapisu. To nie konflikt wersji i nie sukces |
| 413 PayloadTooLarge | Normatywny limit nowego endpointu, brak skutków SQL. Sprawdzić realny ingress; odziedziczone 500/413 na dawnych endpointach nie uzasadnia kodowania nowego 500 jako poprawnego |
| 500 UnexpectedError / transport / uszkodzone 2xx | Nie ujawniać SQL/PII; klient traktuje wynik wysłanej mutacji jako unknown, jeżeli nie ma dowodu bezskutecznej odmowy. Brak nowego sztucznego trwałego Failed |

Własne mapowanie wyjątków/model-state ograniczyć do trasy profilu (i istniejących wyjątków, które faktycznie wywołuje). Zwracać application/problem+json, traceId, code i indeksowane issues; bez surowych danych, nazw wewnętrznych baz, stack trace. Zachować obecne mapowanie grantów w module sprzedaży. Brak profilu nie uruchamia KeyNotFound→InvoiceUnavailable.

Projekt limitu całego envelope: **32000 B UTF-8**, odrębny od VAT 16000 i bez podnoszenia istniejących limitów. Przy maksymalnych długościach jest 3659 jednostek UTF-16 wartości tekstowych; standardowe escapowanie do sześciu ASCII bajtów na jednostkę to 21954 B plus mały stały envelope/token/pola. W implementacji zmierzyć dokładny największy kanoniczny request/escaped Unicode, n/n+1 B, Content-Length i odczyt strumienia bez niego. Nie obiecywać przyjęcia dowolnej nadmiarowej ilości whitespace. Obsługa 413 dotyczy nowej trasy; S6B-AUD-R03 dawnych tras pozostaje otwarte.

### 6.4. Niepewny PUT ustawień

Backend buduje wynik ze stanu po SaveChanges w tej samej transakcji, sprawdza prawa i wykonuje COMMIT przed sukcesem HTTP. Timeout/zerwane połączenie/wyjątek COMMIT nie dowodzą rollbacku. UI zachowuje oddzielnie bazowy profil z tokenem, **dokładnie wysłany payload** oraz aktualną lokalną edycję i ewentualny później pobrany serwer. GET po unknown jest osobną akcją do bufora porównania, nie nadpisaniem formularza. Zgodne wartości nie dowodzą, który request zrobił COMMIT.

Nie ma auto retry, auto merge lub automatycznego nowego create. Użytkownik może świadomie przyjąć odczytany serwer (z ostrzeżeniem utraty realnej lokalnej pracy), anulować porównanie bez zmian albo po zapoznaniu się z różnicami przygotować nową edycję na jawnie przyjętej wersji. Stare wysłane wejście i nowsza lokalna praca pozostają rozróżnione. Utrata całej przeglądarki nie ma gwarancji odzyskania; brak localStorage/autosave. Reakcja na 401 i potwierdzoną utratę członkostwa ma pierwszeństwo przed dirty.

## 7. Macierz uprawnień i delegowanie

Warunek wspólny: aktualne członkostwo Admin/User i aktywny tenant. Nieznana rola/brak członkostwa nie otrzymuje praw przez sam Allow. Permission facts i ochrona korzystają z tej samej rzeczywistej transakcji i kontekstu.

| Rola / efektywne nadpisania | GET profilu | PUT profilu | Faktury | Granty |
|---|---|---|---|---|
| Admin, wszystko Inherit | Tak | Tak | Według dotychczasowej polityki | Tak |
| User, wszystko Inherit | Tak przez domyślne Read | Nie | Dotychczasowe Read/EditDraft/DeleteDraft | Nie |
| User, Manage Allow, Read Deny | Tak przez Manage | Tak | Brak praw zależnych od Read | Nie |
| Admin/User, Manage Deny, Read Allow | Tak read-only | Nie | Według pozostałych praw | Tylko Admin |
| Admin/User, Manage Deny i Read Deny | Nie | Nie | Bez praw zależnych od Read | Admin nadal tak |
| User, Manage Inherit, EditDraft Allow | Według Read | Nie | EditDraft nadal zależy od Read | Nie |
| Nieznana rola/nieaktywny tenant/brak członkostwa z dawnym Allow | Nie | Nie | Bez nowych uprawnień | Nie |

Dodać stałą `SellerProfileManage="SellerProfile.Manage"` i pozycję Business. Policy: po weryfikacji roli i znanej nazwy dla tego prawa zwracać samo Effective(Manage), bez koniunkcji z Read; Inherit oznacza admin. Nie dodać go do zbioru praw dokumentowych; pozostałe gałęzie i znaczenie PermissionsManage bez zmian. Granularny odczyt profilu jest logicznym OR dwóch aktualnych praw, nie wymogiem obu.

Delegowanie zachowuje istniejące GET/PUT `/api/tenants/{tenantId}/users/{userId}/permissions/{permission}`, Value Inherit/Allow/Deny oraz Version nadpisania. Sprawdzić cel w bieżącym tenancie; jawnie testować równoległy grant, konflikt wersji, utratę Admin i cofnięcie członkostwa. Uprawnienie Manage profilu nie daje PermissionsManage i nie daje zarządzania użytkownikami. Nie tworzy się Contractors.Write, globalnej roli lub nowej tabeli ACL.

Panel nowego prawa musi być osiągalny dla administratora także przy Deny obu praw biznesowych oraz bez Products.Read. Dlatego przycisk „Uprawnienia profilu sprzedawcy” jest na poziomie kontenera ustawień, poza warunkiem udanego GET danych profilu; używa istniejącego endpointu administracji i jego autorytetu. Rola w sesji służy wyłącznie widoczności przycisku, serwer ponownie autoryzuje. Zwykły manager bez Admin nie widzi panelu i API odmawia próby. Nie otwierać ogólnego panelu wszystkich praw.

ApiClient rozszerza rozpoznanie modułowej odmowy 403 o dokładne SellerProfile.Manage. Taka odmowa nie wzywa onTenantForbidden i nie kasuje pracy/wybranego tenanta. Brak członkostwa nadal idzie dotychczasową ścieżką weryfikacji; nie uznawać wszystkich 403 za nieszkodliwą odmowę biznesową. canManage jest wskazówką UI ze spójnego odczytu, nie uprawnieniem na przyszły PUT.

## 8. Transakcje, blokady i współbieżność

### 8.1. Zasoby i ich kolejność

| Ścieżka | Stała kolejność / właściciel |
|---|---|
| GET profilu / provider standalone | Własny krótki chroniony read: authorization Shared → aktualne prawa → spójny odczyt relacji Tenant/TaxEntity → profile key Shared → aktualny profil → prawa → COMMIT odczytu |
| PUT profilu | Własna czysta chroniona transakcja: authorization Shared → prawa Manage → relacja Tenant/TaxEntity → profile key Exclusive → ponowne prawa po wait → odczyt/expectedVersion/merge/validate → DML profilu → prawa i weryfikacja ochrony → COMMIT |
| Nadanie/odebranie prawa, rola, aktywność, członkostwo | Istniejący authorization Exclusive → obecne zasoby administracji → DML/COMMIT; nie pobiera profile key |
| Provider w rozpoznanym rodzicu read | Tylko jawnie zadeklarowany, właściwy tenant/connection/transaction i zgodna faza. Brak zagnieżdżonego BeginTransaction. Nowy writer ustawień nie adoptuje rodzica |
| Przyszły zapis faktury w 7C | Obecna kolejność auth→operation→invoice/header→serie/liczniki→VAT/katalog/produkty, następnie spójna tożsamość/źródła stron i profil Shared przed kontrahentem. 7A dostarcza prymityw odczytu źródła, nie podłącza tej ścieżki faktury |

Projekt klucza profilu: **`xKsef:seller-profile:{tenant:N}`**, Transaction owner; chroni również nieistniejący rekord. Shared i Exclusive mają ten sam klucz; żaden klucz po NIP/TaxEntityId i żaden globalny tenant Exclusive dla zwykłego zapisu. Różne tenanty wspólnego TaxEntity mają różne klucze i kompatybilny odczyt tożsamości. Upsert nie zaczyna od Shared, by potem konwertować do Exclusive: od początku bierze Exclusive, potem sprawdza istnienie i token. PK/FK są drugą linią ochrony wyścigu, nie zamiennikiem protokołu.

Spójność NIP: wewnątrz tej transakcji odczytać Tenant→TaxEntity parametryzowanym query z utrzymanym Shared/HOLDLOCK na wierszach tożsamości (także przy RCSI), zanim pobierze się profil. Nie żądać UPDLOCK/X wspólnego TaxEntity. Nie przechodzić później do aktualizacji TaxEntity lub faktury. W 7A nie istnieje operacja zmiany relacji/NIP; ewentualna przyszła administracja tej relacji musi mieć osobny uzgodniony protokół, nie ukryty efekt zapisu profilu.

### 8.2. Wpięcie w rzeczywisty guard

Sama nazwa applock nie wystarcza: BeforeLockAsync obecnie ignoruje nierozpoznane namespace, a BeforeWrite używa fazy DML od poziomu 7. Zaplanować małe typowane rozszerzenie stanu `TenantAuthorizationTransactions` dla zadeklarowanych zasobów profilu, ich trybu i końca pobierania źródeł, wraz z weryfikacją APPLOCK_MODE. Zachować względną kolejność istniejących poziomów 1–6 i moment DML; nie wstawić nowego poziomu po obecnym sentinel 7, który pozwoliłby ponownie brać źródła po zapisie. Stan fazy może mieć osobny znacznik rozpoczęcia DML; zmiana wymaga regresji wszystkich obecnych guardów. Nie budować nowej uniwersalnej platformy locków lub koordynatora 7B.

Nowy właściciel transakcji profilu deklaruje zasób przed jakimkolwiek stagingiem i korzysta z istniejącego BeginOwnedBusiness/ochrony auth; nie próbuje dopisywać zasobów do zamkniętej deklaracji BeginBusiness([]). Odczyt ma wariant standalone i wariant w jawnie rozpoznanym/deklarowanym scope, potrzebny w 7C. Obcy ambient/UseTransaction, inny tenant, zły connection/isolation, dirty context i S→X są odrzucane przed SQL biznesowym. Ten zakres read scope nie jest zgodą na zapis ustawień wewnątrz transakcji faktury.

Nowy SellerProfileWriteGuard podłączony do SaveChanges kontroluje pełny agregat, tenant/niemutowalność klucza i audytu, zadeklarowany Exclusive i aktualne uprawnienie aktora przed DML; bez automatycznego samodzielnego otwierania transakcji po stagingu. Service utrzymuje końcową autoryzację po SaveChanges/przed COMMIT. Chroniona ścieżka odrzuca modyfikację profilu równocześnie z grantami, innym tenantem lub fakturą. Usuwanie profilu przez normalne EF zabronione. Rozszerzyć istniejący interceptor o tabelę profilu przeciw ExecuteUpdate/Delete/raw DML aplikacji, z testami wspieranych kształtów i bez przebudowy parsera OPT1. Nie ufać wyłącznie polu WritingProtectedAuthorization bez sprawdzenia konkretnego zasobu/aktora w guardzie.

Po błędzie przed COMMIT rollback całej własnej transakcji i wycofanie/odrzucenie śledzonego stanu profilu; nie wywołać później SaveChanges na pozostawionych zmianach. Awaria rollback/utrata locka powoduje odrzucenie rzeczywistej transakcji/połączenia zgodnie ze wzorcem persistence scope. Nie ma wcześniejszej pracy rodzica do zachowania, savepoint/rejestr trwałych odmów nie są tu potrzebne. Niepewny COMMIT jest raportowany jako niepewność, nie gwarantowany rollback.

### 8.3. Cofnięcie prawa — uczciwy model czasowy

Authorization Shared trwa od odczytu faktów do rzeczywistego COMMIT. Gdy odmowa/grant Exclusive **zacommitowały wcześniej**, żądanie po uzyskaniu ochrony/po wait musi zobaczyć aktualny fakt i odmówić. Gdy zapis ma już Shared, konkurencyjny revoke czeka (lub kontrolowanie przekracza timeout), aż zakończy się biznesowy COMMIT/rollback. Nie wymaga się, aby niezacommitowana próba revoke „przebiła” utrzymywane Shared. Końcowe sprawdzenie i brak dirty read są wymagane niezależnie od powtórnego sprawdzania prawa w service. Po committed revoke następna operacja jest odmawiana.

Testy z prawdziwymi oddzielnymi połączeniami i barierą tuż przed natywnym COMMIT, MARS on/off × RCSI on/off, badają obie kolejności, rollback administracji i timeout/cancellation. Nie opisywać samego wywołania revoke podczas wait jako gwarancji, że commit revoke wygrał. Writer profilu po jego locku nie czeka na fakturę; dwa profile jednego NIP nie powinny blokować się logicznym kluczem. Krótkie fizyczne blokady/escalation i zasoby środowiska nadal mogą istnieć; brak gwarancji braku wszystkich deadlocków/SLA.

## 9. Plan React i przekazanie źródła

### 9.1. Ustawienia i formularz

Nowa lazy trasa **`/app/settings/seller-profile`**, kategoria **„Profil sprzedawcy”** obok VAT w AppShell. Sesja/tenant wymagane; link do sekcji nie daje prawa odczytu. Do czasu potwierdzenia aktualnych capabilities formularz pozostaje niedostępny, bez optymistycznego przyznania Manage z roli. Dostęp Read-only pokazuje profil i braki bez inputów umożliwiających zmianę. Panel administracji pozostaje osobno zgodnie z §7; brak prawa do danych nie może odciąć administratorowi delegacji.

Sekcje: nazwa; NIP jako zwykła wartość/readonly input niewysyłany w PUT; opcjonalny adres główny; osobna korespondencja; GLN właściwego adresu; lista max trzech par e-mail/telefon; EORI. Name z TaxEntity może zostać jawnie użyte przyciskiem „Użyj proponowanej nazwy” tylko w ustawieniach Missing, nie automatycznym efektem otwarcia. Nie dodawać adresu kraju PL lub pustej pary przez otwarcie/zwinięcie sekcji. Dodanie obiektu bez kraju jest lokalnie niekompletne i blokuje jego niepoprawny zapis, bez blokowania zapisu poprawnego profilu bez tego obiektu. Nie obcinać wczytanych wartości maxLength ani nie przekształcać Email na lowercase/null.

Model formularza rozdziela base/version, wartości lokalne, raw/invalid, localRevision, savedRevision, pending snapshot i server comparison. Błąd walidacji mapuje się na odpowiednią kontrolkę oraz listę z fokusem. Puste pole email istniejącej pary ma jawne „Usuń e-mail” ustawiające null; użytkownik odróżnia pozostawiony niepoprawny pusty tekst od braku wartości. Usunięcie niepustego adresu/kontaktu pokazuje zakres utraty i możliwość anulowania, bez osobnego potwierdzenia każdego klawisza.

Zapis bez podwójnego kliknięcia; przy pending można zablokować edycję, lecz logika odpowiedzi i tak sprawdza revision. 200 nie usuwa nowszej lokalnej pracy; 400/409 pozostawiają wartości/dirty/fokus. 409 oferuje osobny aktualny odczyt i diff, bez automatycznego podstawienia tokena. Unknown obsługuje §6.4. Późny sukces/błąd/finally GET/PUT nie może nadpisać nowszego kontekstu ani zakończyć innej operacji.

Lokalny token żądania: tenantId + sessionGeneration + tenantGeneration + instanceKey + requestGeneration + localRevision. Korzystać z ApiClient/RequestContext i AbortController, a obok nich sprawdzać własną generację po decode/wyborze/przed zmianą formularza; sam Abort nie wystarcza. Przełączenie A→B→A nie przywraca starego wyniku. Na potwierdzonej zmianie tenanta/sesji wyczyścić poprzednie dane i pending, zamknąć dialog grantów, dopiero potem załadować nowy scope. Nie przechowywać edycji innego tenanta jako ukrytego cache.

Nawigacja/zmiana tenanta/wylogowanie korzysta z istniejących leave guards. Anulowanie planowego wyjścia zachowuje całą pracę. Wymuszone wygaśnięcie sesji/potwierdzona utrata członkostwa usuwa wrażliwy kontekst bez oczekiwania na zgodę. Przy samej odmowie Manage i zachowanym Read można zachować lokalną pracę w pamięci, zablokować save i pokazać odświeżenie dostępu; brak obu praw usuwa widok danych po potwierdzeniu, bez przelewania ich do nowego tenanta. Bez automatycznego wysłania po ponownym logowaniu.

Dostępność: natywne label/fieldset/button, aria-describedby do błędów, role alert/status, Tab/Shift+Tab/Enter/Spacja, Escape w dialogu i powrót fokusu do przycisku. Adresy i kontakty nie tracą fokusu przy walidacji; elementy lokalnej listy mają stabilne klucze UI (bez nowych biznesowych identyfikatorów kontaktu w API). Test mały viewport 800 i standardowy 1600; bez force-click. Teksty opisują dane i stan zapisu, bez oceny podatkowej.

### 9.2. Provider/form-options i granice 7C/7G

Provider zwraca świeży, spójny, niemutowalny read model: identyfikacja tenanta/TaxEntity i NIP, ProfileStatus, SourceVersion/null, FormatVersion, pełne pięć grup danych lub jawny brak profilu. Name/oba adresy/Contacts/Eori to własność profilu; TaxIdentity jest tylko kontrolowanym NIP. Missing nie staje się pięcioma „odświeżonymi null” o fikcyjnej wersji. checkedAt może być informacją odczytu, nigdy dowodem trwałego przyjęcia danych.

7A dodaje do form-options typowany `sellerSource` (status/version/format i pięć grup) oraz spójną projekcję istniejącego `seller` z providera. Dla Missing `seller` zawiera NIP i brak danych profilu, bez TaxEntity.Name jako gotowej nazwy. Dla Present odwzorowuje dokładne dane, w tym profil niekompletny. `suggestedName` pozostaje wyłącznie w ustawieniach, nie trafia do seller. `SalesApiClient` otrzymuje jawny reader nowych pól; brak właściwości w odpowiedzi nie jest źródłowym null. Stary format form-options może być odczytany jako stan źródła Unknown bez pochodzenia, nie jako dowód nowego profilu; zgodny nowy zestaw API/UI ma pełną odpowiedź.

Istniejące newDraft może korzystać z projekcji seller tylko podczas pierwszej inicjalizacji nowego widoku; ta projekcja jest **kopią początkowych danych**, nie nową zweryfikowaną intencją zapisu. Nie dodawać nowych partySourceMetadata/protocolVersion, aby upozorować wykonanie 7C. Otwarty lub wczytany istniejący Draft/Approved korzysta z zapisanego Party; ponowny GET options, zmiana profilu i powrót z ustawień niczego tam nie podmieniają. Ewentualna informacja MissingProfile nie jest blokadą samego odczytu kompletnej historii ani żądaniem rebind.

**Granica odbioru 7A:** ustawienia→GET/SQL profilu→provider/form-options→początkowy/read-only widok nowego formularza oraz niezmienność starego dokumentu. Obecna akceptacja danych klienta Seller poza NIP pozostaje znaną granicą kodu referencyjnego, usuwaną w 7C; nie dodaje się przejściowego bypassu, feature flag osłabiającego ochronę, fikcyjnego provenance lub wyjątku dla fixture. Nie przedstawiać poprawnego zapisu faktury obecnym endpointem jako dowodu źródłowości. Kandydat 7A nie jest publikowany jako pełne rozwiązanie U06.

| Odbiorca | Co dostarcza 7A | Co należy dopiero do odbiorcy |
|---|---|---|
| 7B | EmailFormat-v1 i jego zamrożone wektory/limity bez zależności od UI | C05, root token kontrahenta, presence katalogu, U04/rejestr create |
| 7C | Dane/version/status/NIP providera, jawny odczyt pod zadeklarowaną ochroną Shared, namespace/kolejność i kontrakt Missing/Present | compare/resolve, maski i baseline per grupa, walidacja aktualności intencji przy save, protected Seller, nowe provenance/formaty faktur |
| 7G | Limity/pola profilu i helper formatu; rozróżnienie Missing/niekompletności, brak full readiness w profilu | Walidacja bieżącego Draft, issuance-v3/capture, cele faktury; MissingProfile nie blokuje kompletnej dawnej strony |
| 7I/7J | Dossier profilu, migracja, aktualne prawa, negatywne próby locków i historia regresji | Pełny settings→source protocol→save/GET/SQL faktury, integracja wszystkich pakietów, niezależny audyt całości/rollout |

## 10. Podział wykonawczy i kolejność

Kolejność rekomendowana: **7A0 → 7A1 → 7A2 → 7A3 → 7A4 → 7A5 → 7A6 → 7A7**. Testy danego pakietu powstają wraz z nim; końcowa regresja nie zastępuje celowanych prób. Numery są roboczym podziałem wewnętrznym, nie nowymi etapami lub upoważnieniem do działania.

| Pakiet | Zakres i zależności | Obszary zmian po zleceniu | Testy / kryterium zakończenia / granica i ryzyko |
|---|---|---|---|
| 7A0 — kandydat i kontrakty | Po decyzji właściciela zamrozić wejście, inwentarz 6507, odpowiedzi/profile presence/kody i miejsca guardów | Przyszłe dossier i test fixtures; bez redakcji planu 7.0 | A-M01/A-X01. Zgodne referencje, jawna lista plików/ryzyk; bez rzekomego zaliczenia 7C |
| 7A1 — domena i kontrakty | A-R01/R02/R10, po 0; typy Data/command/DTO z presence i EmailFormat-v1 | Nowe Domain/Tenants/TenantSellerProfile, SellerProfileData/validation; czysta reguła kontaktów; Contracts/Tenants; Application/Tenants interfejsy | A-D01–D08, A-V01–V04. Dokładne limity/null/blank/kolejność i readonly NIP; brak zmiany invoice validator/R03 historii |
| 7A2 — polityka i delegacja API | A-R04/R05 po 1; nowe Business/gałąź policy | ITenantPermissionService.cs, TenantPermissionPolicy; istniejąca administracja tylko jeśli konieczne do zgodnego kontraktu | A-P01–P07. Default/grant/deny/Read niezależne, zachowana administracja/wersja nadpisania; bez Contractors.Write i zmiany praw faktur |
| 7A3 — model, M7-A, ochrona i repository | A-R03/R07/R11 po 1/2; deklaracja, root guard, read/write | Nowa EF configuration, DbSet i guard profilu, TenantAuthorizationTransactions/SqlTransactionLocks w potrzebnym zakresie, interceptor DML, nowa migracja+snapshot, Infrastructure/Tenants | A-S01–S06, A-M01–M04, A-C01–C09. Rzeczywisty SQL/lock ownership, tenant i atomicity; ryzyko regresji C1, obowiązkowe negatywne próby |
| 7A4 — endpointy i provider | A-R06/R09 po 3, łącznie z auth/kodami/body | SellerProfileService/repository/source reader, nowy controller/ograniczony handler/model-state, DI; addytywne form-options DTO/Service | A-H01–H08, A-I01–I04. Dane/profile API i provider zgodne, bez zależności zapisu ustawień od VAT; bez compare/resolve i modyfikowania faktur |
| 7A5 — React ustawienia i granty | A-R08/R05 po 4 | Nowe features/sellerProfile client/readers/form/page/permission dialog; App/AppShell/styles; ApiClient odmowy; jawne Options/source types/readers/SellerSummary dla informacji | A-RC01–RC08, A-W01–W05. Dirty/unknown/context/klawiatura i panel bez Read produktów/faktur; brak uniwersalizacji wszystkich formularzy |
| 7A6 — realne przekroje i zgodność | Po 5, własne syntetyczne hosty/bazy | Nowe testy API/SQL i React–API–SQL, migracji/awarii, fixtures; jedynie uzasadnione poprawki we wcześniejszych obszarach | A-L01–L05, A-X01–X03, pełna regresja §12. Każda próba ma końcową kontrolę SQL/wersji, failed zachowane; brak live i przyrostu fikcyjnych rejestracji |
| 7A7 — dossier do niezależnego audytu | Po 6; zamrozić kandydata i dowody | Raport wykonania, macierz wymaganie→kod→asercja→raw, manifesty i cleanup własnych zasobów | Kryteria A-K01–K10. Materiał gotowy do osobno zleconego audytu; nie audytować własnej implementacji jako niezależnej, nie akceptować 7A/baseline ani nie commitować bez zlecenia |

Testy przyszłe lokalizować zgodnie ze strukturą: xKsef.Tests/Domain, Application, Infrastructure, Integration; React `features/sellerProfile/*.test.*`; standard `tests/e2e/seller-profile*.spec.ts`; rzeczywiste `tests` w konfiguracji syntetycznej zgodnie z §12. Konkretny podział plików i timestamp migracji wynikną z implementacji, nie wymagają nowej decyzji biznesowej.

## 11. Macierz testów wykonawczych

Każdy wiersz określa rodzinę przyszłych scenariuszy, nie liczbę rejestracji. Iloczyny wskazanych wartości są obowiązkowe tam, gdzie rozróżniają kontrakt; nie mnożyć identycznych asercji dla licznika. Domyślne fixture: A/B współdzielą TaxEntity X, C ma TaxEntity Y; osobne Admin/User, kontrolowane zegary i połączenia. Wszystkie dane syntetyczne. A-K to kryteria §13; nadrzędne T7-A1/A2/A3 pozostają zachowane.

### 11.1. Domena, limity, persystencja i migracja

| ID / warstwa | Stan początkowy | Operacja | Oczekiwany wynik | Wymaganie / odbiór |
|---|---|---|---|---|
| A-D01 Domain | Brak profilu, nazwa TaxEntity X | Zbuduj Missing i osobno pusty Present | Różne status/data/version; brak fallback nazwy i automatycznego profilu | R01/R02, K01 |
| A-D02 Domain/API | Name/Eori null, empty, max 512/256 i +1, Unicode | Create/update każdego pola | Do max zachowane dokładnie; over odmowa bez cięcia; brak obowiązkowej nazwy | R02, K02 |
| A-D03 Domain/API | Oba adresy niezależne, null lub częściowe | Każdy liść max/+1; kraj PL/pl/P/ZZ; nowy obiekt bez kraju | Dokładne limity; uppercase 2 technicznie, bez dopisania kraju; ZZ nie przedstawiane jako dowód gotowości FA(3); niezależne GLN | R02, K02 |
| A-D04 Domain/API | GLN null/empty/ABC/0000000000000/14 znaków | Zapis obu adresów | Tekst bez checksum/number; 14 odmowa, pozostałe zgodnie z limitem | R02, K02 |
| A-D05 Domain/API | Contacts 0/1/3/4, null element, pary null/null, powtórzenia | Create/list replace/reorder | 4/null element odmowa; jawne pary/kolejność/powtórzenia zachowane, brak sortowania | R02/R10, K02 |
| A-D06 Domain/API | Email null/a@b/abc/a@/@b/empty; Phone 16/17 | Wyślij nową listę | Dokładny InvalidEmailFormat/index lub limit telefonu; cała operacja atomowa | R02/R10, K02 |
| A-D07 Domain | Email XML whitespace/Unicode/wiele @/255/256 oraz niedozwolony XML | Wywołaj zamrożoną regułę na kopii | Wynik zamrożonego typu + surowe limity/XML; tekst oryginalny nie zmieniony, bez RFC/DNS | R10, K02 |
| A-D08 Domain/EF | Dwa obiekty Data z niezależnymi listami | Kopia, zmiana kontaktu/adresu jednego, porównanie | Brak aliasowania; comparer wykrywa zmianę całego agregatu, druga kopia bez zmian | R02/R03, K03 |
| A-V01 API/Application/SQL | Istnieje pełny profil V1 | PUT pomija każde pole i podzbiory, Contacts osobno | Zachowane aktualne pominięte dane i tekst kontaktów; nie defaults od klienta | R02/R06, K02/K04 |
| A-V02 API/SQL | Pełne adresy/GLN/lista | Jawne null scalar/rodzic/lista, [] i null liść | Tylko zadeklarowany zakres usunięty; Contacts kanoniczne []; kraj null w zachowanym obiekcie odmowa | R02/R06, K02/K04 |
| A-V03 API/SQL | Niepełny profil, poprawna wersja | Obiekt adresu z pominiętym line2/gln, osobno nowy bez kraju | Preserve istniejących liści; nowy brak kraju 400, bez częściowego zapisu | R02/R06, K02/K04 |
| A-V04 Application/SQL | Syntetyczny utrwalony stary tekst kontaktu niezgodny z helperem | Update Name bez Contacts; osobno ta lista jawnie present | Missing preserve; present invalid lista 400, Name i token bez zmiany przy odmowie. Fixture nie wprowadza produkcyjnego bypassu | R10, K02/K06 |
| A-S01 EF/SQL | Aktywne tenanty, brak profili | Insert A; duplikat A; FK do nieistniejącego tenanta | Jedna PK tenantowa; duplicate/FK odmowa SQL; brak zmiany B/X | R01/R03, K01/K03 |
| A-S02 EF/SQL | Profil V1 i pełne Data | Każda materialna zmiana Name/adres/liść/list order/Eori | Nowy 8B token całego agregatu, właściwy audit; Created*/TenantId stałe | R03, K03 |
| A-S03 EF/SQL | V1, zegar stały/cofnięty | Update, identyczny no-op, stale-token no-op | Materialne dane→monotoniczny audit; zgodny no-op bez UPDATE; stale nadal 409 | R03, K03 |
| A-S04 SQL | Prawidłowy schemat M7-A | Próby malformed/non-object JSON, brak/zła wersja, NULL Data/audit | Rzeczywista odmowa opisanych CHECK/NOT NULL; nie uznać samego ISJSON za pełną walidację limitów | R11, K03/K06 |
| A-S05 EF/SQL | Brak kontrolowanego scope lub profil obcego tenanta | Tracked write/delete/key/audit change | Guard odmawia przed DML, brak częściowych zmian i profilu w innym scope | R01/R07, K01/K05 |
| A-S06 SQL interceptor | Tabela profilu i istniejące chronione tabele | Raw/ExecuteUpdate/Delete, alias/qualified/nested kształty; dozwolone unrelated SQL | Profil chroniony, stare negatywne i unrelated przypadki zachowane; bez deklaracji kompletnego parsera | R07, K05 |
| A-M01 migracja | Baza na ostatniej referencji z historią i profilami nieistniejącymi | M7-A upgrade i osobno fresh install | Nowa tabela pusta; stare dane/JSON/tokenty/granty nietknięte, model zgodny i +właściwa migracja | R11, K06 |
| A-M02 migracja | Po M7-A bez danych; osobno pusty/pełny profil lub nadpisanie Manage | Down, osobno Up | Bez danych bezpieczny round-trip; z danymi/grantem jawna odmowa przed utratą, historia migracji spójna | R11, K06 |
| A-M03 restore | Własna baza z profilami A/B, grantami i dawnymi dokumentami | Backup/restore lub roll-forward z uzgodnionymi binariami | Pełny odczyt wszystkich danych i grantów, brak fikcyjnego rebind/snapshotu | R11, K06 |
| A-M04 migracja/static | 25 oryginalnych metadanych/pliki fixture | Porównanie przed/po, pending model check po przyszłym build | Stare migracje niezmienione; żadnego backfill Tenant/TaxEntity/faktury; stan live nie deklarowany | R11, K06/K10 |

### 11.2. API, uprawnienia i współbieżność

| ID / warstwa | Stan początkowy | Operacja | Oczekiwany wynik | Wymaganie / odbiór |
|---|---|---|---|---|
| A-P01 policy/API | Admin/User Inherit i każda kombinacja Allow/Deny/Read | GET/PUT profilu | Dokładna macierz §7, także Manage Allow+Read Deny | R04, K04 |
| A-P02 policy/API | Manage Allow bez Read/EditDraft; odwrotnie EditDraft bez Manage | Profil i próby GET/PUT faktury/admin praw | Manage nie daje faktur/grantów; EditDraft nie daje zarządzania profilem | R04, K04 |
| A-P03 API/SQL | Admin i User A/B, ten sam X | Admin nadaje/odbiera/resetuje prawo User A | Zmieniony wyłącznie grant A; właściwe effective/version; B niezależne | R05, K01/K04 |
| A-P04 API/SQL | Dwie wersje tego samego nadpisania, dwóch administratorów | Równoległy pierwszy grant i stale version update | Jeden zgodny wynik, drugi kontrolowany konflikt; bez lost update | R05, K04 |
| A-P05 API/SQL | User-manager i obcy administrator | Próba delegacji/odczytu użytkowników/grantu innego tenanta | Odmowa bieżącego dostępu/PermissionsManage bez ujawnienia danych | R05, K01/K04 |
| A-P06 API/SQL | Rola nieznana/brak membership/tenant inactive z dawnym Allow | Wszystkie operacje profilu/provider | Odmowa, brak danych/DML; prawa nie wynikają ze starego claimu | R04/R06, K01/K04 |
| A-P07 API/SQL | Admin z Manage Deny+Read Deny | Delegacja przez istniejące API, odczyt profilu osobno | Admin nadal zarządza grantami, profil przed zmianą odmawiany; brak implikacji biznesowej | R04/R05, K04 |
| A-H01 HTTP/SQL | Profil Missing, uprawniony | GET, PUT null token data={}, GET | Pierwszy GET 200 Missing zero DML; create 200 Present z tokenem; pusty profil trwały | R01/R03/R06, K03/K04 |
| A-H02 HTTP/SQL | Profil V1/brak wiersza | Wszystkie gałęzie tabeli tokenów §6.2 | Jednoznaczne 200/400/409; nieaktywny token nigdy nie tworzy/nie nadpisuje | R03/R06, K03/K04 |
| A-H03 HTTP/SQL | Własny tenant A, obce ID i próba NIP | NIP w Data/top-level, TenantId/TaxEntityId/actor/audit, unknown/duplicate/wrong type | 400; NIP/X/profil B/faktury bez zmian, brak cichego ignorowania | R01/R06, K01/K04 |
| A-H04 HTTP/SQL | Brak sesji/header/CSRF, osobno ważna sesja bez prawa | GET/PUT z każdą wadą | Właściwe 401/400/403, odmowa bez skutku; żadnych sekretów/SQL w ProblemDetails | R06, K04 |
| A-H05 HTTP/SQL | Maksymalne pola, Unicode/escaped Unicode | Request kanoniczny max, envelope n/n+1 B z i bez Content-Length | Legalny request mieści się; dokładny limit 32000, normatywne 413 bez SQL; dawne Low nie zamknięte | R02/R06, K02/K04 |
| A-H06 HTTP/SQL | Existing profile i wymuszony validation/SQL failure przed commit | PUT nowej nazwy i kontaktów | Kontrolowana odmowa/awaria, całość rollback; audyt/token/dane SQL bez częściowej zmiany | R03/R06, K03/K05 |
| A-H07 HTTP/SQL | Zapis w oknie przed COMMIT i osobno po COMMIT | Zerwij odpowiedź/połączenie, potem osobny GET | Prawdziwy końcowy SQL: stary albo nowy cały stan; klient unknown, GET nie jest dowodem autora COMMIT | R03/R08, K03/K07 |
| A-H08 HTTP | Nowy route i błędy handlera/modelstate | Missing route/method, malformed success/error, wyjątek z syntetycznym szczegółem | Brak HTML sukcesu/wycieku; 405 dla nieobsługiwanej metody, ograniczone mapowanie wyjątków; UI nie ogłasza sukcesu uszkodzonego 2xx | R06, K04/K07 |
| A-C01 SQL/API | Dwa create A z token=null, różne payloady i osobno identyczne | Zablokuj pierwszego na profile key, puść oba | Dokładnie jeden wiersz/200, drugi 409 AlreadyExists; identyczny nie udaje replay | R03/R07, K03/K05 |
| A-C02 SQL/API | Dwa update A z V1, zmieniają różne grupy | Równoległy PUT w kontrolowanym oknie | Jeden commit, drugi VersionConflict, brak scalenia i utraty danych zwycięzcy | R03/R07, K03/K05 |
| A-C03 SQL/API | A/B jeden TaxEntity, C inny | Równoległy zapis profili z barierą przed COMMIT A | B/C wykonują niezależne operacje; brak logicznego X po X/NIP i brak cudzych danych; końcowa kontrola każdego profilu | R01/R07, K01/K05 |
| A-C04 SQL/API | Committed deny/removal/deactivation przed biznesem, osobno admin utrzymuje X i rollback | Uruchom PUT/GET czekający na authorization | Po commit odmowa i zero DML; po rollback dawne committed prawa, bez dirty read; MARS/RCSI | R04/R07, K04/K05 |
| A-C05 SQL/API | Business ma S i końcową autoryzację przed natywnym COMMIT | Revoke/rola/removal/inactive równolegle | Admin nie commitował wcześniej: czeka/timeout; biznes zgodnie z jego prawem; po committed revoke następne żądanie odmawia | R04/R07, K04/K05 |
| A-C06 SQL/API | Czytelnik/autor czeka na profile key, prawo zmieniane w dozwolonej kolejności | Zwolnij barierę, sprawdź prawa po wait i przed commit | Aktualny committed stan i posiadane auth S; żadnego dopuszczenia przez canManage ze starego GET | R04/R07, K04/K05 |
| A-C07 SQL guards | Foreign/native ambient/shared wrong tenant/dirty context, RCSI/MARS | Spróbuj read/write z błędnym scope, S→X, invoice po profilu | Odmowa przed mutacją, brak nowego zasobu po DML/zamkniętej deklaracji; dotychczasowe shared contexts nadal działają | R07, K05 |
| A-C08 SQL guards | Poprawny scope, potem utrata applock/rollback/cancellation | Następny read/write/commit i reuse kontekstu/połączenia | Utrata ochrony wykryta; przerwanie rzeczywistej transakcji, bez późnego SaveChanges lub odziedziczenia starego scope | R07, K05 |
| A-C09 SQL/API | Czytany profil podczas update, także token+Data przy RCSI | Przepleć read i DML oraz timeout 10 s | Response to jeden spójny stan/version, żadnej mieszanki; timeout jawny i atomowy, dane/błędy wszystkich prób zachowane | R03/R07, K03/K05 |

### 11.3. Provider, React, Playwright i realne przekroje

| ID / warstwa | Stan początkowy | Operacja | Oczekiwany wynik | Wymaganie / odbiór |
|---|---|---|---|---|
| A-I01 Application/API | A Missing, B pełny, C Present niekompletny | Provider i form-options przy Read bez Manage | Kontrolowany NIP i osobne source status/version/grupy; Missing nie dziedziczy nazwy X, brak zapisu/utworzenia | R01/R09, K01/K08 |
| A-I02 Application/API | Profil changed, stary Draft i Approved z kompletnym historycznym Seller | GET/options/zwykły dozwolony save starego Draft | Wartości/snapshot/provenance historii bez podmiany; Missing nie wymusza rebind. Nie jest to dowód protected Seller 7C | R09, K06/K08 |
| A-I03 React/API | Nowy widok, source Missing lub Present niekompletny | Pierwsza inicjalizacja; potem profil zmieniony/utworzony | Nowy widok ma właściwe początkowe dane i braki; już otwarty zachowuje kopię. Brak auto-refresh lub fikcyjnego provenance | R09, K08 |
| A-I04 provider guards | Rozpoznany read parent i obcy/niezadeklarowany rodzic | Read w scope i standalone | Właściwe ownership/ochrona; bez nested BeginTransaction i bez przejęcia COMMIT rodzica | R07/R09, K05/K08 |
| A-RC01 React | Missing/Present/Read-only, błędna odpowiedź GET | Render sekcji/otwarcie/zamknięcie | Brak samoczynnych obiektów/list/zapisów; błędny response nie staje się null profilem | R02/R08, K07 |
| A-RC02 React | Pełny profil, optional null/empty, max/over | Wpisanie/clear/add/remove/cancel kontaktu/adresu | Dokładny model/presence, lokalne błędy i właściwy zakres utraty; zero cichego trim/cięcia | R02/R08, K02/K07 |
| A-RC03 React | Dirty lokalne dane z błędem serwera | 400/409/lock conflict | Praca/raw/fokus/dirty zachowane, osobny diff i cancel, brak podstawienia Version/auto PUT | R08, K07 |
| A-RC04 React/API client | Wysłany PUT, timeout/5xx/uszkodzone 2xx | Odczyt do porównania, accept/cancel, nowsza revision | Unknown i odrębne bufory; równość bez deklaracji COMMIT; żadnego retry ukrytego w kliencie | R08, K07 |
| A-RC05 React/session | Żądania R1/R2, zmiana tenant/sesji A→B→A | Spóźniony success/error/finally mimo Abort | Tylko aktualna generacja wpływa na widok/loading; brak danych/notice poprzedniego scope | R08, K01/K07 |
| A-RC06 React/session | Dirty profil przy planowej nawigacji i wymuszonej utracie sesji | Cancel/accept leave; osobno 401/potwierdzony brak dostępu | Cancel zachowuje; accepted switch czyści przed nowym load; wymuszona utrata nie blokuje bezpieczeństwa | R08, K07 |
| A-RC07 React/API client | Modułowy 403 Manage vs brak członkostwa, osobno Read-only | PUT/GET i aktualizacja praw | Modułowy deny nie wylogowuje/nie usuwa tenanta; prawdziwa utrata dostępu respektowana; bez optimistycznego grantu | R04/R08, K04/K07 |
| A-RC08 React | Admin bez Read/ProductsRead/Manage, zwykły manager bez Admin | Otwórz grant panel i zmień użytkownika/tenant przy pending | Admin ma osobny panel/grant, User nie; stary response nie zmienia praw innego celu/tenanta | R05/R08, K04/K07 |
| A-W01 Playwright | Standardowe fixture obu viewportów | Menu → profil/VAT mysz, Enter/Space/Tab/Shift+Tab/Escape | Spójna nawigacja/fokus, VAT zachowane; bez force-click i naruszenia sesji | R08, K07 |
| A-W02 Playwright | Read-only i Manage bez Read | Edycja/submit, próba modyfikacji DOM NIP, direct route | NIP nie trafia do requestu, capabilities właściwe; wymuszona podmiana HTTP odmawiana w API oddzielnie | R04/R08, K04/K07 |
| A-W03 Playwright | Wypełniony formularz, błąd/conflict/unknown | Natywny zapis, odczyt/diff/close | Lokalna praca nie ginie, log żądań bez automatycznego PUT, ogłoszenia i cele błędów dostępne | R08, K07 |
| A-W04 Playwright | Dirty forma oraz zmiana tenant/sesji/prawa | Leave cancel/accept, opóźnione odpowiedzi, revoke | Poprawna utrata/ochrona według kontekstu; brak ujawnienia między tenantami | R08, K01/K07 |
| A-W05 Playwright | Admin i User, panel delegowania | Grant/Deny/Inherit, konflikt/stary target response | Czytelny effective i token grantu, dostęp bez praw produktów/faktur; User bez delegacji | R05/R08, K04/K07 |
| A-L01 React–API–SQL | Własny host, konto Admin A, brak profilu | UI create pełny profil, reopen/update | Rzeczywisty COMMIT, dokładny JSON/rowversion/audit/NIP; brak mutacji TaxEntity/faktur | R01/R03/R08, K01/K03/K09 |
| A-L02 React–API–SQL | A/B wspólny X; User z Read Deny | Admin grant Manage User, User zapis A i próba B | Delegacja działa bez Read faktur; B niedostępny; dane A/B i X sprawdzone końcowo | R01/R04/R05, K01/K04/K09 |
| A-L03 React–API–SQL | Dwie przeglądarki z V1 | Równoległa edycja i stale save | Jeden nowy stan, 409 drugiego i zachowana praca; SQL potwierdza pełny zwycięski agregat | R03/R08, K03/K07/K09 |
| A-L04 React–API–SQL | Kontrolowane okno przed i po rzeczywistym COMMIT | Utrata odpowiedzi PUT profilu, ręczny GET/diff | UI unknown bez duplikatu/retry; SQL zweryfikowany dla obu okien i każdego profilu, nie sama odpowiedź HTTP | R03/R08, K03/K07/K09 |
| A-L05 React–API–SQL | Pełny, pusty i brak profilu; stare dokumenty | Ustawienia→form-options→nowy widok, GET starego Draft/Approved | Rzeczywisty odczyt profilu i brak mutacji historii; nie przypisywać fixture/mockowi dowodu 7C | R09, K06/K08/K09 |
| A-X01 regresja | Zachowany inwentarz referencji | Pełne pięć rozłącznych zestawów po implementacji | Wszystkie wcześniejsze przypadki rozliczone, jawny rzeczywisty przyrost, bez fikcyjnej sumy | R12, K09/K10 |
| A-X02 regresja/SQL | Dotychczasowe faktury/produkty i auth C1 | Transakcje/locki/history/replay/CSRF, stare snapshoty/contact invalid | Bez zmiany kontraktów 3E–3F/1–6, helper źródeł nie podnosi issuance do v3; brak objęcia Read Deny nowym Manage | R07/R10/R12, K05/K06/K09 |
| A-X03 static/koszt | Profil o max polach i faktury 1/100/10000 linii | Odczyt provider/options, zapis ustawień, request bytes/SQL rounds | Stały koszt źródła niezależny od linii, brak I/O per klawisz/per linia; wyniki i ograniczenia jawne, bez SLA | R09/R12, K08/K10 |

## 12. Plan pełnej regresji po implementacji

Pełna obowiązkowa regresja jest warunkiem zakończenia przyszłej implementacji 7A, nie tylko 7I. Utrwalić inwentarz pięciu zestawów z §1 przed zmianami i końcowy po nich. Wykazać zachowane przypadki, uzasadnione korekty asercji z §3.1 i przyrost rzeczywiście zarejestrowanych nowych testów; nie utożsamiać sumy wierszy §11 z liczbą nowych testów. Baseline formalny nadal 6507 aż do odrębnej decyzji właściciela.

Przyszłe wykonanie obejmuje build właściwych projektów .NET/TypeScript/frontend, model↔migracje, kontrolę licencji według istniejących skryptów bez aktualizacji zależności, następnie wszystkie pięć zestawów: .NET z wyłączeniem wyłącznie dokładnego namespace WPF; GUS offline; pełny Vitest; **jeden pełny standardowy Playwright z retries=0**; rzeczywiste React–API–SQL. Testów SQL nie zastępować InMemory, wszystkich testów współdzielonych nie wyłączać z powodu targetu Windows. Kontrolowane nowe próby awarii i MARS/RCSI prowadzić oddzielnie od księgowania baseline, chyba że są formalnie rejestrowanymi testami zestawu.

Przejrzane [package.json](../xKsef.Web/package.json), [standardowy config](../xKsef.Web/playwright.config.ts) i [config live](../xKsef.Web/playwright.live.config.ts) pokazują rzeczywiste skrypty i rozdzielenie zestawów. Historyczny live README/launcher wskazuje stałą lokalną bazę `xKsef`: **nie uruchamiać go wprost jako zasobu tej implementacji**. Rzeczywiste przekroje 7A mają dedykowany syntetyczny host HTTPS, bazę o unikalnej nazwie i potwierdzone ownership/connection/origin, zgodnie z izolowanymi próbami etapów 6. Dostosowanie dedykowanego harnessu jest pracą testową przyszłej implementacji, bez omijania preflight, TLS/CSRF lub dodawania produkcyjnego bypassu. Bez operacji na bazie roboczej i bez live KSeF/GUS.

Współbieżność: barreiry wskazują konkretny zasób/connection i native COMMIT, nie arbitralne sleep. Każda operacja ma finalny odczyt całego profilu, wersji/audytu oraz kontrolę braku zmian w drugim tenancie/TaxEntity/fakturach; nie ma receipt profilu do replay. Odczytowe próby nie wykonują biznesowego DML. Po błędzie/timeout muszą zostać końcowe kontrole również ostatnich operacji, nie tylko odpowiedzi 200.

W dossier zachować pierwszy failed/timeout/trace, kolejne wykonania i wyjaśnienie. Nie zwiększać deadline ani sklejać zielonego wyniku z podzbiorów. Pierwsze historyczne 402/409 i E9 26/38 pozostają poza baseline. Nowych błędów nie przypisywać automatycznie do pięciu starych Low. Normatywne próby 413 dla dawnych ścieżek nadal rozliczają S6B-AUD-R03 jako niezgodne poza zielonym liczeniem; bez skip/xfail maskujących problem. Nowy błąd nowej trasy wymaga własnej naprawy/oceny.

Sprzątać wyłącznie własne hosty/bazy/konta/keyringi po dowodzie ownership, zachować historyczne dowody. Manifest źródeł/buildów/testów oraz nowe raw wyniki opisać zgodnie z faktycznym przechowaniem. Zewnętrzna kopia nie jest domyślnie wykonana; czysty klon nie zawiera historycznych surowych artefaktów. Wszystkie wymienione uruchomienia są **przyszłym planem**, w tej sesji ich nie wykonywano.

## 13. Macierz wymaganie–pakiet–test–kryterium i niezależny audyt

| Wymaganie | Pakiet wykonawczy | Planowane dowody | Kryterium niezależnego odbioru / ślad nadrzędny |
|---|---|---|---|
| A-R01 izolacja/NIP | 1/3/4/5/6 | D01, S01/S05, H03, C03, I01, L01/L02 | **A-K01:** oddzielne A/B wspólnego X, brak możliwości wyboru obcego profilu/NIP i zero mutacji X/innej faktury; K7-02/19, T7-A2 |
| A-R02 pola/presence | 1/3/4/5/6 | D02–D08, V01–V04, RC01/02, L01 | **A-K02:** pełne pola i limity, missing/null/empty/list order/raw i EmailFormat-v1, bez utraty/cięcia/fallback; K7-13/19, T7-A1 |
| A-R03 wersja/atomowość | 3/4/6 | S01–S03, H01/02/06/07, C01/02/09, L03/04 | **A-K03:** jeden profil, poprawny optimistic token każdej materialnej zmiany, audyt serwerowy i pełne rollback/unknown; K7-20, T7-A1 |
| A-R04/A-R05 prawa/delegacja | 2/4/5/6 | P01–P07, C04–C06, RC07/08, W02/05, L02 | **A-K04:** Manage niezależne, OR odczytu, Admin/User/Allow/Deny/Inherit i aktualna autoryzacja/delegacja realnym API, bez eskalacji; K7-02/08/19, T7-A2 |
| A-R06/A-R07 API/locki | 3/4/6 | H01–H08, S05/06, C01–C09, I04 | **A-K05:** jawny namespace w hierarchii, brak konwersji/foreign/DML-before-declare, realne MARS/RCSI i auth aż do native COMMIT; K7-20, T7-A1/A2 |
| A-R11 historia/migracje | 3/6 | M01–M04, I02, X02 | **A-K06:** upgrade/fresh/Down refusal/restore i niezmienione stare rekordy/snapshoty/replay/migracje, brak backfill; K7-09/12, T7-A3 |
| A-R08 UI i awarie | 5/6 | RC01–RC08, W01–W05, L03/04 | **A-K07:** natywna klawiatura, dirty/unknown/version diff/cancel, generacje i bezpieczna utrata sesji; bez automatycznych PUT i utraty lokalnej pracy; K7-08/10 |
| A-R09/A-R10 przekazanie | 1/4/5/6 | D07, I01–I04, L05, X02/03 | **A-K08:** provider/data/status/token i helper gotowe, widok nowego Draft/stara historia rozróżnione; **nie zalicza U06/protected Seller 7C**; K7-02/09/13/19, T7-A3 |
| A-R12 regresja | 6 | L01–L05, X01/02, pięć zestawów §12 | **A-K09:** zachowane 6507 i jawny rzeczywisty przyrost bez podwójnego liczenia, końcowe SQL, brak pomijania failed; K7-11 |
| A-R12 dossier/zakres | 0/6/7 | M04, X01–X03, manifesty/cleanup | **A-K10:** jeden zamrożony kandydat, macierz do konkretnych asercji/raw, wszystkie niepowodzenia i ograniczenia, brak rozszerzenia do 7B–7J; K7-12 |

W powyższej tabeli skróty D/S/V/P/H/C/I/RC/W/L/X oznaczają pełne identyfikatory **A-…** z §11; numery pakietów oznaczają **7A…** z §10. Nie są wynikami testów ani nowymi formalnie zamkniętymi kryteriami całego etapu.

Przyszły niezależny audyt 7A jest osobno zleconą oceną zamrożonego kandydata. Audytor musi samodzielnie:

1. Odtworzyć próbę A/B jednego TaxEntity i C, z odczytem i zapisem bez uprawnień, wstrzyknięciem tenant/NIP i kontrolą całych danych SQL; sam filtr frontendowy nie wystarcza.
2. Przejść wszystkie kombinacje praw, realne nadawanie/odbieranie, admina z oboma Deny, User Manage bez Read i cofnięcie membership/roli/aktywności w kontrolowanych oknach. Odróżnić próbę revoke od jego committed skutku.
3. Sprawdzić rzeczywiste namespace/fazy i własność transakcji, blokadę nieistniejącego profilu, create/update race, S→X, DML-before-declare, dirty/foreign parent, utratę locka i ponowne użycie połączenia. Sprawdzić finalny COMMIT, nie tylko komentarze lub listę applocków.
4. Zweryfikować migrację i ochronę istniejących danych, oba adresy/GLN/Contacts/Eori, pominięte liście, token/audyt, brak profili z backfill i Down refusal. Sam EF InMemory lub nowa tabela nie są dowodem migracji SQL.
5. Użyć własnych wartości brzegowych e-mail/tekst/Unicode/kraj/payload, a nie wyłącznie helpera implementatora jako oracle. Potwierdzić, że helper nie zmienił gotowości/capture/historii faktur przed 7G.
6. W prawdziwej przeglądarce potwierdzić grant bez praw produktów/faktur, NIP read-only, klawiaturę, odmowę 403 bez utraty tenanta, konflikt/unknown/utraconą odpowiedź, context A→B→A i cancel bez podmiany pracy.
7. Zweryfikować surowe wyniki pięciu zestawów, realne UI–API–SQL i wszystkie końcowe kontrole operacji, historię failed/timeoutów, manifesty oraz cleanup. Własne dodatkowe próby liczyć oddzielnie od baseline.
8. Porównać diff z zakresem D01/D02/U05/U06/R03: brak odświeżania Seller, protokołu faktur, jądra U04, C01–C06, nowych edytorów 7D, aktualizacji zależności lub zmian WPF. Pełne U06 dopiero w 7C/7I; nie żądać jego pozornego zaliczenia readonly inputem w 7A.

Wyciek/mutacja innego tenanta, możliwość zmiany NIP, nieautoryzowany zapis/grant, utrata nowego pola przez missing, niekontrolowany COMMIT albo zmiana historii blokują pozytywną rekomendację. Każdą nową niezgodność klasyfikuje audytor; plan nie narzuca z góry severity i nie nadaje identyfikatorów za nieistniejące błędy. Formalny odbiór 7A, zmiana baseline oraz publikacja pozostają decyzjami właściciela po audycie/ewentualnym reaudycie.

## 14. Ryzyka i ograniczenia

| Ryzyko | Kontrola / odpowiedzialność |
|---|---|
| Pomieszanie globalnego TaxEntity z profilem | Klucz TenantId, brak zapisywanego NIP, immutable identyfikacja i dwa profile jednego X; A-K01 |
| Nowe prawo ukrycie zależne od Read albo panelu produktów | Osobna policy branch, zmiana dotychczasowego szerokiego testu i osobny panel delegacji; A-K04 |
| Modułowe 403 usuwa tenant/dirty | Dokładny kod permission w API i ApiClient, rozróżnienie utraty członkostwa; A-K07 |
| Nowy applock poza guardem lub po sentinel DML | Deklarowana faza i jawna weryfikacja namespace/APPLOCK_MODE, regresja C1 oraz source/product; A-K05 |
| Revoke opisany niezgodnie z utrzymywanym Shared | Dwie kolejności committed zmian i native COMMIT, bez obietnicy preempcji niezacommitowanej administracji; A-K04/K05 |
| Źródło wygląda poprawnie, ale faktura nadal przyjmuje dowolnego Seller | Jawna granica O01: dowód profilu/read modelu teraz, protected write i pełny cykl 7C/7I później; brak wdrożenia samotnego 7A jako U06 |
| Niepewny PUT utraci pracę lub zmieni się w pozorne replay | Oddzielne bufory, jawny odczyt/diff, brak auto retry/merge i gwarancji OperationId; A-K07 |
| Pominięta lista/JSON comparer nie obejmują realnej zmiany | Presence do merge pod ochroną i root rowversion, pełny SQL round-trip; A-K02/K03 |
| Nowy helper zaostrzy stare Draft/approval | Brak podłączenia issuance/capture w 7A, rozdzielone future 7G i historyczne fixture; A-K06/K08 |
| Stary harness dotknie bazy roboczej lub uruchomi integracje | Unikalna baza/host i ownership, własny preflight, brak live GUS/KSeF, plan §12; A-K09/K10 |
| Dziedziczone Low zostaną „naprawione” samym zielonym przebiegiem | Wszystkie pięć pozostaje otwartych. Celowane lock tests nie są kampanią skali S6E-AUD-R02; nowe timeouty wymagają własnej diagnozy |
| SQL interceptor nie jest pełnym parserem | Rozszerzyć wspierane kształty i przeprowadzić wymaganą analizę negatywną przy zmianie objętego SQL. OPT1-AUD-R01 nie zamyka się; brak ogólnej przebudowy parsera |

To analiza statyczna lokalnych źródeł i kontraktów. Nie ma nowych dowodów uruchomieniowych migracji/restore/COMMIT/UI/SQL, aktualności prawa/schematu zewnętrznego lub SLA. Lokalne zamrożone XSD służy regule pola, nie certyfikacji podatkowej. Nie odtwarzano surowych archiwów wcześniejszych etapów ani nie wykonywano zewnętrznej kopii dowodów. Ograniczenia E9, 4B-B Deferred, pięciu Low oraz wycofanego WPF pozostają w mocy.

## 15. Nierozstrzygnięte kwestie i punkt zatrzymania

**Nie wykryto koniecznej nowej decyzji biznesowej ani sprzeczności wymagającej ponownego wyboru spośród 18 zaakceptowanych decyzji.** Konkrety wykonawcze powyżej — format Data v1, nazwy kodów/read modelu, presence, no-op, 32000 B, ograniczony panel prawa i typowane rozszerzenie guardu — są projektem w istniejących granicach, do weryfikacji w implementacji i niezależnym audycie. Nie zmieniają zaakceptowanych dokumentów 7.0.

Nie ma technicznego powodu do przeniesienia refresh/pełnego protected Seller z 7C do 7A. W razie żądania wcześniejszego samodzielnego wdrożenia 7A potrzebna byłaby odrębna decyzja zakresowa, bo nie wolno ogłaszać wtedy realizacji całego U06; obecny plan takiego wdrożenia nie proponuje. Jeśli podczas wykonania ujawni się rzeczywista niewykonalność kontraktu, trzeba przedstawić konkretną sprzeczność, warianty i rekomendację właścicielowi przed zależną zmianą, bez samowolnej korekty decyzji.

W tej sesji przygotowano wyłącznie **`docs/Stage7AImplementationPreparation.md`**. Bez implementacji kodu, zmian testów, tworzenia migracji, baz, buildów/testów/regresji, zmian planu/kontraktów 7.0 lub raportów historycznych, commita/push i zmian stagingu. **Baseline 6507/6507 bez zmian. 7A implementacyjnie nierozpoczęte i nieodebrane; 7B–7J nierozpoczynane.** Po sprawdzeniu dokumentacji praca zatrzymana; oczekiwanie na decyzję właściciela o rozpoczęciu implementacji 7A.
