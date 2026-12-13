# Etap 5 — działająca konfiguracja VAT, 2026-12-13

Zrealizowano zlecony przepływ ustawień firmy/użytkownika i formularza React. Podział 5A–5D jest wewnętrzny; nie oznacza kolejnych odrębnych odbiorów. Właściciel 2026-12-13 zaakceptował funkcjonalność i UX etapu 5, zlecił zmianę nawigacji na Ustawienia → VAT i pełną regresję. Etap 5 nie jest formalnie zamknięty. Baseline 5739/5745 i ograniczenie sześciu testów schowka WPF pozostają bez zmian. Niezależny audyt zostanie zlecony osobno po wynikach regresji.

## Dostęp dla użytkownika

W lewym menu aplikacji znajduje się ikona koła zębatego z tooltipem **Ustawienia**. Kliknięcie rozwija listę kategorii; obecnie zawiera ona **VAT**, prowadzące do istniejącej trasy `/app/settings/vat`. Osobna pozycja VAT/Ustawienia VAT została usunięta. Kategorie są zdefiniowane w jednej liście `settingsCategories` w `AppShell.tsx`. Przycisk i linki zachowują natywną obsługę Enter/Spacji/Tab; Escape zamyka listę i oddaje fokus przyciskowi. Najpierw należy wybrać firmę w polu **Aktywny tenant**. Konto musi mieć członkostwo i `SalesInvoices.Read`. Zmiana ustawień firmy dodatkowo wymaga istniejącego administracyjnego uprawnienia `Tenant.PermissionsManage`; nie dodawano nowych ról ani członkostw.

Administrator widzi wszystkie 14 kodów, zmienia dostępność nowych wyborów, kolejność i domyślną stawkę oraz przywraca ustawienia systemowe. Użytkownik zmienia własną kolejność i domyślność w tej firmie, dziedziczy kolejność firmy albo resetuje własne preferencje. Nie może włączyć VAT wyłączonego przez firmę. Oba zakresy pozwalają ustalić domyślną podstawę zwolnienia: dziedziczenie, świadomy brak, katalog lub własny rodzaj A/B/C i tekst.

Hierarchia: jawny wybór pozycji, następnie przewidziany produkt (kartoteka produktów nadal niewdrożona), użytkownik–firma, firma, system. Niedostępny ogólny domyślny wybór przechodzi niżej; gdy żaden nie jest dostępny, nowa pozycja pozostaje bez VAT do ręcznego wyboru. Nie wybiera się arbitralnie pierwszej stawki. Częściowe kolejności są uzupełniane pozostałymi kodami. Domyślność systemowa VAT: 23; waluta: PLN. Dostępność VAT nie zależy od dat.

## Formularz, snapshoty i bezpieczeństwo

Formularz korzysta z jednego produkcyjnego źródła opcji: opublikowanego katalogu i ustawień rozstrzyganych na serwerze. Nowy dokument oraz pozycje dodawane przyciskiem/Tab otrzymują ten sam właściwy domyślny VAT. Zachowana wyłączona stawka pozostaje na istniejącej pozycji; samo wejście do jej edytora nie zmienia wartości. Po zmianie na inną stawkę niedostępny kod nie jest ponownie oferowany. Duplikowanie zachowuje treść podstawy. Zmiana zw→inna usuwa podstawę; ponowny wybór zw w trybie dziedziczenia stosuje aktualne domyślne.

Waluty pochodzą z katalogu centralnego, z przecięcia aktywności, skali 2, FA(3) i możliwości sales-v4 (135 walut w bieżącym wydaniu, PLN pierwsze). Wcześniejsza waluta jest zachowywana. Statyczne dane kalkulatorów pozostają danymi arytmetycznymi/kompatybilności, nie drugim źródłem konfiguracji formularza. Algorytmy i skale finansowe bez zmian.

W szczegółach pozycji zw dostępne są wybór podstawy, świadomy brak i własny tekst z rodzajem A/B/C. Zachowano siedem dotychczasowych pól, dwie kolumny, ikonę/dwuklik, zamknięcie i klawiaturę. Dodatkowe pola podstawy są pokazywane wyłącznie dla zw.

Serwer tworzy snapshoty VAT/waluty/podstawy z wersją i sekwencją publikacji oraz pochodzeniem System/Company/User/Explicit. Rejestruje również pochodzenie świadomego braku podstawy. Treść snapshotów przesłana przez klienta nie ustanawia metadanych. Niezmieniony wybór zachowuje wcześniejszy snapshot, także po publikacji nowego katalogu. Zwykła edycja starego dokumentu nie uzupełnia nieznanych metadanych. Nie ma backfill ani automatycznego odświeżania historii.

Nowe wejścia zawierające wybory referencyjne używają hasha `sales-invoice/v3`. Zamrożone v1/v2 zachowano; replay korzysta z zapisanej wersji, a nowe pola nie są ignorowane pod starym hashem. Snapshot zatwierdzenia z referencjami ma projekcję `fa3-model-v2`; starsze odczyty pozostają obsługiwane. Metadane referencji nie trafiają do publicznej projekcji faktury.

Ustawienia są rozdzielone przez tenant i użytkownika, mają RowVersion i kontrolę konfliktu. Zapis i rozstrzyganie działają pod istniejącą bramką autoryzacji oraz transakcyjnymi blokadami konfiguracji/katalogu. Ponowne sprawdzenie przed zapisem dokumentu chroni przed zmianą dostępności między przygotowaniem a commitem. Brak uprawnienia do administracji VAT nie usuwa aktywnego tenanta. Brak migracji nadal blokuje start API.

## Baza robocza i publikacja

Cel: `(LocalDb)\MSSQLLocalDB`, `xKsef`, Windows Integrated Security. Fabryka EF nadal celowo używa `offline.invalid / AppModelOnly` do generowania modelu.

Po sprawdzeniu 22 wcześniejszych migracji wykonano kopię `COPY_ONLY, CHECKSUM` i pomyślne `RESTORE VERIFYONLY`: `%TEMP%/xksef-stage5-20261213/xKsef-before-vat-stage5-20261213-092253.bak`.

Zastosowano **20261213100000_AddVatPreferencesAndReferenceSnapshots**: tabela `VatPreferences`, sześć nullable kolumn snapshotów/wyborów w istniejących tabelach faktur i pozycji. Historia ma 23 zgodne migracje. Dwóch wcześniej zastosowanych migracji 5A nie modyfikowano. Porównanie liczników wszystkich istniejących tabel i SHA-256 pełnych wierszy faktur sprzedaży oraz pozycji przed/po wykazało zero różnic. Nowe metadane dotychczasowych dokumentów pozostały NULL.

Kontrolowanie opublikowano wydanie **central-technical-2026-12-13**, schema 3, sequence 2: 14 VAT, 7 podstaw, 307 walut. SHA-256: `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Powtórzenie zwróciło `Identical publication already exists.` Zachowano osiem triggerów ochrony publikacji. Użytkownik nie musi wykonywać SQL, EF ani publikacji, aby korzystać z funkcji.

API uruchomiono na bazie roboczej z profilem TEST: HTTP 5102, HTTPS 7127. OpenAPI i trasa ustawień zwróciły 200; anonimowy endpoint ustawień prawidłowo 401. Tylko w próbie wyłączono sieciowy warmup KSeF; konfiguracja Visual Studio bez zmian. Nie wykonano live KSeF/GUS. Po weryfikacji własne procesy diagnostyczne są zatrzymywane, aby zwolnić porty dla Visual Studio.

## Historyczna weryfikacja przed akceptacją właściciela

Przed testami sprawdzono wolne miejsce: około 5,8 GB. Nie uruchamiano pełnej regresji.

| Zestaw | Wynik |
|---|---|
| Celowane .NET: domena, katalog, API/SQL, uprawnienia, snapshoty, replay i powiązane 4C | 176/176, 0 pominiętych |
| Celowane React/transport API/domysły formularza i wcześniejsze zachowanie wierszy | 73/73 |
| Playwright: rzeczywisty React → API → odrębna baza LocalDB, bez atrap HTTP | 4/4 |
| Playwright: powiązane wcześniejsze szczegóły pozycji i klawiatura | 17/17 |
| TypeScript, Vite, kompilacja API | Poprawne |

Rzeczywiste scenariusze obejmują zmianę dostępności/kolejności/domysłu przez administratora, ponowne logowanie, prywatne preferencje użytkownika i reset, brak możliwości włączenia wyłączonego VAT, odmowę zapisu firmowego, izolację dwóch firm/użytkowników, nową fakturę i pozycje z domyślnym VAT, zachowanie starego kodu po zmianie ustawień i zapisaniu dokumentu oraz dziedziczoną/własną podstawę. API sprawdza wszystkie 14 kodów dla dat 2017, 2026 i 2049 (w zakresie technicznym FA(3)). SQL sprawdza brak backfill, zachowanie snapshotów po publikacji i edycji oraz zatwierdzenie z nową projekcją.

Trwałe testy przeglądarkowe: `xKsef.Web/tests/stage5/vat-settings.spec.ts`, konfiguracja `playwright.vat.config.ts`. Przed jakąkolwiek mutacją konfiguracja sprawdza proces API słuchający na 7183 i rzeczywistą bazę jego sesji SQL; wymaga zadeklarowanej, izolowanej nazwy `xKsef_Tests_<GUID>`. Nie wolno uruchamiać ich przeciw bazie roboczej. Testowe API wyłącza warmup, a przeglądarka odrzuca zewnętrzne żądania. Dane syntetyczne były tworzone wyłącznie w bazie izolowanej.

Przebiegi pośrednie wykryły: brak sprzątania nowej tabeli w fixture, niewłaściwe daty spoza technicznego zakresu FA(3), obsługę null w wyborze wersji starego hasha oraz selektory/oczekiwanie na wylogowanie w testach UI. Poprawiono przyczyny. Limity logowania pozostały włączone; między pełnymi próbami restartowano własne testowe API. Nie wyciszano błędów ani nie pomijano scenariuszy. Ostrzeżenia istniejące: NU1510, dwa ostrzeżenia nullable w niezmienionych komponentach i duży pakiet Vite.

Artefakty lokalne: `%TEMP%/xksef-stage5-20261213/` (backup, skrypt migracji, kontrolne hashe/liczniki, log testów backendu i startu API).

## R01–R08 i pozostałe ograniczenia

| Ustalenie | Rozliczenie implementacyjne |
|---|---|
| R01, R02, R06, R07, R08 | Wycofano mechanizmy/macierz interpretacji prawa; żaden wybór VAT nie jest ograniczany datą. Wszystkie 14 kodów potwierdzone testami. Nie przenoszono silnika do innego pakietu. |
| R03 | Zachowano ochronę INSERT/UPDATE/DELETE, protokół publikacji, wspólny odczyt, kontrolę hasha oraz testy niezmienności, atomowości, konfliktu i idempotencji. |
| R04 | Odmowa ma 403 i rozpoznawalne `permission`; klient zachowuje tenant przy odmowie prawa do katalogu/administracji VAT. Testy API i transportu. |
| R05 | Techniczna walidacja katalogu/DTO, kodów, list, typów i limitów; ustawienia i snapshoty są rozstrzygane na serwerze. Testy domenowe/API/klienta. |

To rozliczenie zmian, nie formalne zamknięcie audytu. Pełną regresję wykonano po akceptacji funkcjonalnej i UX; wynik opisuje aktualizacja poniżej. Niezależny audyt całego etapu 5 zostanie zlecony osobno. Nie wdrażano produktów, WPF, rabatu globalnego, generowania XML ani wysyłki do KSeF. Obecny formularz pozostaje formularzem Draft zgodnie z 4C. Wybory finansowe i istniejące techniczne kontrole FA(3) pozostają bez zmian.

## Krótka weryfikacja właściciela

1. Uruchom zwykły profil z Visual Studio, zaloguj się na konto z dostępem do firmy i wybierz właściwą firmę.
2. Otwórz **Ustawienia** (koło zębate) → **VAT**, ustaw dostępność, kolejność i domyślną stawkę firmy, zapisz. Sprawdź własne preferencje i reset.
3. Przejdź przez **Handel → Sprzedaż → Nowa faktura**. Sprawdź domyślny VAT pierwszej i dodanej pozycji.
4. Zapisz projekt, zmień ustawienia VAT i otwórz projekt dwuklikiem z listy. Zapisane stawki pozostają, nowa pozycja używa nowych ustawień.
5. Dla zw otwórz szczegóły i sprawdź podstawę z katalogu, własny tekst oraz świadomy brak. Wybór daty dokumentu nie zmienia dostępności VAT.

Aktywny tenant jest obecnie kontekstem sesji klienta; pełne przeładowanie strony może wybrać pierwszą dostępną firmę. Dlatego zawsze należy sprawdzić pasek firmy. Nie zmieniano tego wcześniejszego zachowania w zakresie ustawień VAT.

## Manifest plików tego zlecenia

- Domain: `ReferenceData/VatPreferences.cs`, `SalesInvoices/SalesInvoiceTypes.cs`, `SalesInvoices/SalesInvoice.cs`.
- Application: `ReferenceData/IVatSettingsService.cs`, `ReferenceData/ReferenceCatalogReadService.cs`, `SalesInvoices/SalesInvoiceService.cs`, `SalesInvoices/SalesInvoiceContractMapper.cs`, `SalesInvoices/Operations/SalesInvoiceOperationHash.cs`, `SalesInvoices/Snapshots/ApprovedSalesInvoiceData.cs`, `SalesInvoices/Snapshots/SalesInvoiceSnapshotCapture.cs`, `SalesInvoices/Snapshots/SalesInvoiceSnapshotDisclosure.cs`.
- Contracts: `ReferenceData/VatSettingsContracts.cs`, `SalesInvoices/SalesInvoiceContracts.cs`.
- Infrastructure: `DependencyInjection.cs`, `ReferenceData/VatPreferencesModel.cs`, `ReferenceData/VatSettingsService.cs`, `ReferenceData/SqlReferenceCatalog.cs`, `Persistance/Configuration/SalesInvoiceConfiguration.cs`, `Persistance/Repositories/SalesInvoiceOperationExecutor.cs`, nowa migracja `20261213100000` z Designer i `AppDbContextModelSnapshot.cs`.
- API: `Controllers/VatSettingsController.cs`, `ExceptionHandlers/SalesInvoiceExceptionHandler.cs`.
- React: `.gitignore`, `playwright.vat.config.ts`, `app/App.tsx`, `app/AppShell.tsx`, `app/styles.css`, `features/referenceData/VatSettingsClient.ts`, `VatSettingsPage.tsx`, `vatFormDefaults.test.ts`, `features/salesInvoices/types.ts`, `formState.ts`, `SalesInvoiceForm.tsx`, `LineGrid.tsx`, `LineDetails.tsx`, `platform/api/ApiClient.ts`, `ApiClient.test.ts`, `tests/stage5/vat-settings.spec.ts`.
- .NET tests: `Domain/VatPreferenceTests.cs`, `Integration/VatSettingsApiTests.cs`, `BrowserAuthenticationFixture.cs`, `ReferenceCatalogApiTests.cs`, `ReferenceCatalogSqlTests.cs`, `TenantAuthorizationAuditTests.cs`, `Application/SalesInvoiceApprovalTests.cs`, `SalesInvoiceOperationHashTests.cs`.
- Dokumentacja: niniejszy raport, `AGENTS.md`, `XKSEF_CONTEXT.md`, `ReferenceData5A.md`, `SalesInvoiceFunctionalSpecification.md`, `SalesInvoiceImplementationPlan.md`.

Wcześniejsze niezacommitowane zmiany zachowano. Bez commita/push i formalnego odbioru.

## Akceptacja właściciela, nawigacja i pełna regresja

Właściciel zaakceptował funkcjonalność i UX etapu 5. Na jego zlecenie usunięto samodzielny VAT z menu, dodając koło zębate Ustawienia → VAT, bez zmian pozostałych ekranów i uprawnień. Pięć nowych testów sprawdza mysz, Enter/Spację/Tab/Shift+Tab/Escape, ponowne otwarcie po zwinięciu panelu, dwa rozmiary okna oraz zachowanie firmy przy odmowie dostępu.

Pełna regresja: .NET **4757/4763**, GUS offline **13/13**, React **813/813**, Playwright **276/276 + 4/4** (rzeczywiste React–API–SQL). Razem **5863/5869**, przyrost **+124** względem formalnego baseline **5739/5745**, który pozostaje bez zmian. Sześć niepowodzeń to dokładnie zaakceptowane przypadki schowka WPF; pozostałe **243/243** testów WPF przeszły. Brak pominiętych testów i nowych niepowodzeń poza tym ograniczeniem. Model EF zgodny, **23/23** migracje bez różnic, kompilacja .NET/TypeScript/Vite i `git diff --check` poprawne.

Naprawiono problemy ujawnione pełną regresją: zgodność starych snapshotów historii, walidację wersji modelu przed normalizacją oraz zachowanie jawnych podstaw zwolnienia. Uzupełniono istniejące testy modelu/migracji i kontekst transakcji testu współbieżności, bez osłabiania ich asercji. [Przyczyny, pełny inwentarz nowych/usuniętych/zmodyfikowanych testów, pliki i przebiegi](Stage5Regression20261213.md).

Niezależnego audytu nie wykonano. Etap 5 nie jest formalnie zamknięty; etap 6 nie został rozpoczęty. Bez commita/push.

## Pakiet poprawek audytu etapu 5 — zakończenie implementacji

S5-AUD-01–04 oraz R05 poprawione implementacyjnie. Pełna regresja poza definitywnie wycofanym WPF: .NET 4525/4525, GUS offline 13/13, React 835/835, Playwright 286/286 + 4/4 rzeczywiste API/SQL; **5663/5663**, 0 błędów/pominięć. +43 nowe przypadki względem 5620/5620 przed pakietem bez WPF. 249 testów WPF zachowano, lecz wyłączono z dalszej obowiązkowej regresji decyzją właściciela; nierozwiązane problemy nie są naprawione. Historyczny baseline 5739/5745 ma porównywalny odpowiednik 5496/5496 bez WPF. Bez migracji/backfill/danych roboczych, zmiany algorytmów, reaudytu, commita/push i etapu 6. Gotowe do niezależnego reaudytu, bez formalnego odbioru. Szczegóły: Stage5AuditFixes20261213.md.

## Drugi pakiet poprawek po reaudycie etapu 5 — 2026-12-13

S5-REAUD-01 i S5-REAUD-02 poprawione implementacyjnie: historyczna preferencja po zmianie/usunięciu ID zachowuje treść i pochodzenie, nowe nieznane ID są odrzucane; walidacja DTO wymaga rzeczywistych typów enumów i pochodzenia form-options. Pełna regresja bez WPF: .NET 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 + 4/4 API/SQL, razem **5760/5760** (+97 względem 5663/5663), 0 błędów/pominięć. Nowe: 14 .NET, 73 React, 10 Playwright; 0 zmodyfikowanych istniejących i 0 usuniętych testów. Zgodny model EF, 23/23 migracje, build .NET/TypeScript i git diff --check poprawne. 249 testów WPF zachowano poza obowiązkowym zakresem; ich nierozwiązanych problemów nie uznano za naprawione. Bez migracji/backfill/danych roboczych, live KSeF/GUS, zmian algorytmów, commita/push. Bez niezależnego reaudytu w tej sesji i bez formalnego odbioru etapu 5; etap 6 nierozpoczęty. Raport: [Stage5ReauditFixes20261213.md](Stage5ReauditFixes20261213.md).

## Formalny odbiór etapu 5 — decyzja właściciela 2026-12-13

Właściciel formalnie zaakceptował i zamknął cały etap 5 (5A–5D), wszystkie poprawki audytowe i poprawki reaudytów, na podstawie pozytywnego Stage5FinalReaudit20261213.md oraz regresji 5760/5760. R01/R02/R06/R07/R08 zamknięte przez wycofanie zakresu interpretacyjnego; R03/R04/R05, S5-AUD-01–04 oraz S5-REAUD-01/02 zamknięte po potwierdzonych poprawkach. Końcowy reaudyt przyjęty. Wcześniejsze rekomendacje „do poprawek” i „nieodebrany” pozostają historią, zastąpioną tą decyzją; ich dowody i ograniczenia nie są usuwane.

Nowy formalny baseline: **5760/5760**, .NET bez WPF 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 oraz 4/4 rzeczywiste API/SQL. 0 błędów/pominięć. Poprzedni formalny 5739/5745 zawierał 249 WPF (243 zaliczone, 6 niezaliczonych); jego porównywalny zakres bez WPF to 5496/5496. Przyrost **+264**: .NET +109, React +124, Playwright +31, GUS 0. Wyłączenie WPF nie jest naprawą ani dodatkowym zaliczeniem; zachowano jego kod/testy i nierozwiązane problemy.

Stan wdrożony lokalnie: **23 zgodne zastosowane migracje**, opublikowany **central-technical-2026-12-13**, sequence 2, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**. Odbiór nie wykonuje nowych operacji bazy ani migracji. Użytkownik odpowiada za wybór VAT; brak interpretera prawa pozostaje ostateczną zasadą projektu. Zabezpieczenia techniczne FA(3), autoryzacja i algorytmy finansowe bez zmian.

4B-B pozostaje Deferred; OPT1-AUD-R01 oraz 4C-REAUD-R01 pozostają otwarte, nieblokujące, w dotychczasowych warunkach wznowienia. Zachowano późniejsze przypisanie kursów, rat, autosave/lease, rozbudowy formularza i wystawiania; bez rozszerzenia odbioru. Ograniczenia reaudytu (w tym brak trace/screenshot pierwszego timeoutu, celowany zakres i współdzielony fixture) pozostają opisane w Stage5FinalReaudit20261213.md.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z istniejącym planem; potem plan i wymagane decyzje przed implementacją. Etap 6 pozostaje nierozpoczęty. W tej sesji odbioru nie powtarza się regresji/audytu i nie wykonuje jego analizy. Szczegółowy rejestr odbioru: Stage5Acceptance20261213.md.