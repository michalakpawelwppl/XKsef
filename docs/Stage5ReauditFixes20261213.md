# Etap 5 — drugi pakiet poprawek audytowych, 2026-12-13

Zakres: wyłącznie S5-REAUD-01 (Medium) i S5-REAUD-02 (Low) z [pełnego reaudytu](Stage5IndependentReaudit20261213.md). To implementacja poprawek i ich weryfikacja, bez niezależnego reaudytu w tej sesji ani formalnego odbioru. Decyzja o odbiorze należy do właściciela. Etapu 6 nie rozpoczęto.

**Oba ustalenia poprawione implementacyjnie. Pełna regresja bez WPF: 5760/5760, +97 względem 5663/5663, 0 błędów i 0 pominięć w końcowych zestawach.** Zachowano wszystkie wcześniejsze testy i zmiany. Zgodny model EF, 23 zgodne migracje, kompilacja .NET/TypeScript i kontrola diff poprawne. Raport nie stanowi niezależnego audytu ani decyzji o odbiorze.

## 1. S5-REAUD-01 — historyczna preferencja podstawy zwolnienia

**Przyczyna:** serwer wyszukiwał ID w bieżącym katalogu przed rozpoznaniem zachowania istniejącej preferencji. Po zmianie/usunięciu ID poprawny niezwiązany zapis kończył się `400 InvalidExemptionReference`. Równolegle walidator odpowiedzi React wymagał przynależności utrwalonego ID do aktualnego katalogu: prawidłowy GET 200 stawał się błędem klienta 502. Samo usunięcie tej kontroli nie wystarczało — select musiał zawierać opcję istniejącego historycznego wyboru.

**Poprawka:** w `VatSettingsService.WriteAsync` najpierw sprawdzany jest ten sam ID w tej samej zapisanej preferencji firmy/użytkownika. Serwer zachowuje jej rodzaj, treść i cały `ExemptionSource`, także null starszego formatu; nie ufa podmienionej treści przesłanej przez klienta. Nowy ID nadal musi istnieć w aktualnym katalogu. Kopia historycznego ID do innego wiersza preferencji nie staje się automatycznie nowym dozwolonym wyborem. Nadal obowiązują CAS/RowVersion, uprawnienia, transakcje, blokady publikacji i izolacja tenantów.

Walidator odpowiedzi akceptuje historyczną referencję z poprawnym skalarnym ID do 80 znaków, trybem Explicit i poprawną utrwaloną podstawą. Nie wymaga bieżącej przynależności ID. To walidacja odczytanej odpowiedzi; autorytatywna walidacja nowego wyboru pozostaje na serwerze. Ekran zawiera opcję z rzeczywistą zapisaną treścią i etykietą „zapisany wybór historyczny”; nie zastępuje jej nowym ID, treścią lub wersją. Zapis niezwiązanej stawki i ponowne otwarcie zachowują ten wybór. Użytkownik może przejść na aktualną propozycję, własną treść albo świadomy brak podstawy.

Przejrzano cały przepływ: DTO → zapis SettingsJson → odczyt → VatPreferenceResolver → form-options → React i tworzenie faktury. Resolver dziedziczenia już korzystał z utrwalonego ExemptionSource, więc nie wymagał dodatkowej zmiany. Dziedziczenie starej podstawy działa także wtedy, gdy ID zniknął. Starszy brak źródła nadal oznacza nieznane pochodzenie; nie przypisuje się domniemanej publikacji. Istniejące dokumenty, hashe, algorytmy i formaty snapshotów pozostają bez zmian.

**Trwałe testy .NET (14):** osiem kombinacji firma/użytkownik × pełne/legacy metadane × zastąpienie/usunięcie ID. Każda publikuje następny rzeczywisty katalog w izolowanej bazie, odczytuje preferencję, zapisuje niezwiązaną zmianę, sprawdza kanoniczną treść i źródło w SQL, dziedziczy ją w nowej fakturze, zatwierdza, wykonuje replay create/approve, ponowny GET i odczyt utrwalonego snapshotu zatwierdzenia. Sprawdza też 400 dla nowego nieznanego ID i dla przeniesienia historycznego ID do innej preferencji, bez zmiany wersji danych. Kolejne sześć przypadków sprawdza świadomą zmianę firmy/użytkownika na bieżący katalog, tekst własny lub None, wraz ze źródłem/null źródła.

## 2. S5-REAUD-02 — rzeczywiste typy DTO

**Przyczyna:** `String(value)` przed sprawdzeniem enumu dopuszczało m.in. `["System"]`, `["PolishLaw"]` i `["None"]`. GET i PUT przyjmowały obiekty niezgodne z kontraktem. Form-options pomijało kontrolę `defaultTaxOrigin`. W analogicznej walidacji źródeł katalogu regex SHA-256 i konstruktor URL również dokonywały konwersji tablic na tekst.

**Poprawka:** enumy wymagają `typeof value === 'string'` przed sprawdzeniem wartości. Wspólna mała funkcja sprawdza dozwolone pochodzenie VAT także w form-options; pochodzenie podstawy nie dopuszcza None. Źródła katalogu wymagają rzeczywistych stringów URL/SHA-256. Pozostałe porównania enumów katalogu już używały ścisłego includes/porównania, co objęto dodatkowymi negatywnymi testami. Bez biblioteki i nowej warstwy.

Niepoprawne odpowiedzi są odrzucane kontrolowanym ApiError 502 przed aktualizacją stanu komponentu. Dodatkowe Playwright sprawdzają alert dla GET i PUT oraz brak strony błędu routera; niepoprawny PUT zachowuje dotychczasową edycję. Prawidłowe enumy, podstawa z version 1 lub bez version oraz wcześniejsze form-options bez nowych pól pozostają obsługiwane. Opcjonalny brak `defaultTaxOrigin` zachowano dla starszych odpowiedzi; obecne błędne pole, także null/tablica/obiekt, jest odrzucane.

## 3. Reprodukcje i weryfikacja celowana

Artefakty sesji: `%TEMP%/xksef-stage5-reaudit-fixes-20261213/`. Stan wejściowy i kopie 97 zastanych zmodyfikowanych/nowych plików zabezpieczono jako `input-status.txt`, `input-hashes.json` i `input/`.

Przed implementacją wykonano oryginalną reprodukcję API: po prawidłowej publikacji zastępującej ID GET zwrócił zachowaną preferencję, a niezwiązany PUT **400**, zamiast sukcesu (`before-api.trx`). Osiem prób tablic GET/PUT i błędny origin form-options także potwierdziły przyjmowanie niewłaściwych DTO. Pierwsze uruchomienia historycznej próby klienta i przeglądarki miały brak zmiennej wskazującej plik JSON; tych błędów konfiguracji nie uznano za dowody produktu. Wszystkie dziesięć prób następnie odtworzono na zabezpieczonych kopiach wejściowych klientów z rzeczywistą odpowiedzią API: **0/10 wymaganych zachowań** (`before-client-source.json`). Importy kopii skierowano do rzeczywistych zależności; nie cofano kodu roboczego.

| Weryfikacja po poprawkach | Wynik |
|---|---:|
| Trwałe .NET obu pakietów, VAT, preferencje, historia i hashe | **104/104** |
| Trwałe React klientów/katalogu i nowych ustaleń | **129/129** |
| Trwałe Playwright nawigacji, obu pakietów i obsługi DTO | **25/25** |
| Dziesięć oryginalnych prób klienta reaudytu | **10/10** |
| Dwie oryginalne reprodukcje API: brak ID oraz krotka źródła/zatwierdzenie/replay | **2/2** |
| Oryginalna reprodukcja historycznej odpowiedzi na ekranie | **1/1** |
| Rzeczywiste React → API → SQL | **4/4** |

Pierwotne reprodukcje S5-AUD-01–04 i R05 przeszły przed rozpoczęciem pełnej regresji: krotka źródła po publikacji, kompletność VAT/waluty, zachowanie obu edycji/resetów/409 i zmian tenanta oraz kontrolowana obsługa malformed DTO. Nowe próby obejmują brak dawnego ID, a nie tylko dawny scenariusz zmiany treści pod tym samym ID.

Pośredni błąd kompilacji nowych asercji snapshotu wynikał z porównania różnych typów kontraktu i zatwierdzonego snapshotu; zastąpiono go porównaniem wszystkich rzeczywistych pól, bez pomijania pochodzenia. Pośrednie nowe testy UI miały niedopasowane dokładne getByLabel dla labela zawierającego select; używają teraz roli combobox i dostępnej nazwy. Wstępna konfiguracja Playwright w TEMP wymagała bezwzględnego testDir. Te próby zachowano w logach; nie zmieniano istniejących asercji ani oczekiwanego działania produktu.

Pierwszy pełny Playwright: **295/296**. Wcześniejszy test `contractor-edit.spec.ts:84` zatrzymał się przed logowaniem: pusty ekran, brak pola Login, timeout 30 s. Jego start `19:45:52` zbiegł się ze znacznikiem przebudowy `dist/index.html` i zakończenia Vite (`19:45:52`). Regresję uruchomiono omyłkowo równolegle z końcowym buildem plików obsługiwanych przez preview. Zachowano `playwright-first.json/log`; nie ma trace dowodzącego konkretnego błędu pobrania zasobu, więc nie przypisuje się mu niezaobserwowanego statusu HTTP. Bez zmian kodu/testów przypadek przeszedł osobno **1/1**, 2 s (`playwright-focused.json`); następnie uruchomiono cały zestaw ponownie przy gotowym, niezmienianym dist. Nowe testy przeszły także w pierwszym pełnym przebiegu. Nie zwiększano timeoutów ani retry i nie zastąpiono pełnej regresji sumą ponowień pojedynczych testów.

## 4. Pełna regresja i inwentarz

| Zestaw | Poprzedni wynik bez WPF | Końcowy wynik | Nowe | Usunięte |
|---|---:|---:|---:|---:|
| .NET współdzielony / domena / API / Infrastructure / SQL / bezpieczeństwo | 4525/4525 | **4539/4539** | 14 | 0 |
| GUS offline | 13/13 | **13/13** | 0 | 0 |
| React | 835/835 | **908/908** | 73 | 0 |
| Playwright standardowy | 286/286 | **296/296** | 10 | 0 |
| Playwright rzeczywisty API/SQL | 4/4 | **4/4** | 0 | 0 |
| Razem | **5663/5663** | **5760/5760** | **97** | **0** |

Końcowe zestawy: **0 błędów, 0 pominięć, 0 flaky**, bez retry. .NET trwał 18 min 53 s, standardowy Playwright 9 min 29 s, rzeczywiste API/SQL 20,5 s. React i GUS również zakończyły się bez błędów/pominięć. To wynik weryfikacji, bez ustanowienia nowego formalnego baseline. Historyczny 5739/5745 pozostaje bez zmian; jego porównywalny odpowiednik bez WPF to 5496/5496, więc obecny zestaw ma +264 przypadki.

Nowe trwałe pliki testowe: `Stage5ReauditFixTests.cs` (14 przypadków), `Stage5ReauditFix.test.ts` (73), `stage5-reaudit-fixes.spec.ts` (10). **Zmodyfikowane istniejące testy: 0. Usunięte testy: 0.** Nie modyfikowano istniejących plików testowych ani ich asercji. Multizbiory tożsamości z surowych TRX/JSON potwierdzają +14 .NET, +73 React, +10 standardowego Playwright, po 0 usuniętych; wcześniejsze 4 rzeczywiste przypadki zachowano. Zestawów celowanych i oryginalnych prób reaudytu nie dolicza się ponownie do regresji.

Pełny .NET zakończył się **4539/4539**, 0 błędów/pominięć, 18 min 53 s. Multizbiór testId + testName: **+14 / −0** względem 4525. Klasy z `xKsef.Tests.Wpf.`: **0** wykonanych. Zachowano wszystkie poprzednie testy wspólne: 2357 Domain, 698 Infrastructure, 274 Application i 76 pozostałych parserów/transformacji; Integration ma 1134 przypadki (1120 + 14). W szczególności profil `GusQuota.Sql.runsettings` nadal włącza SQL quota. WPF zachowano: InvoiceContextIsolation 149, TenantUsers 16, NewUser 47, NewTenant 37 — razem 249 poza wybranym zakresem.

Rozliczenie nowych React: 32 negatywne typy czterech enumów dla GET/PUT, 8 poprawnych historycznych preferencji, 2 przypadki wszystkich poprawnych kombinacji enumów, 12 błędnych referencji historycznych, 6 niepoprawnych pochodzeń form-options, 5 poprawnych/starszych pochodzeń, 1 starszy form-options bez nowych pól, 4 błędne typy źródeł katalogu i 3 błędne typy pozostałych enumów katalogu — razem **73**. Pętle wielu poprawnych enumów wewnątrz jednego testu nie są liczone jako osobne przypadki.

Nowe Playwright: 2 odczyty i niezwiązane zapisy z ponownym otwarciem (firma/użytkownik), 6 świadomych zmian (oba panele × katalog/własna treść/brak), 2 kontrolowane błędy typów GET/PUT — razem **10**. Cztery rzeczywiste scenariusze API/SQL są zachowane bez zmiany asercji i uruchomione ponownie; nie dolicza się ich drugi raz do zestawu standardowego.

Wymagana kompilacja `dotnet build XKsef.slnx --no-restore` przeszła: 0 błędów, dwa zastane NU1510. `npm run build` wykonał TypeScript i Vite; pozostało wcześniejsze ostrzeżenie rozmiaru pakietu. Diagnostyka sekretów: 3 pliki, 0 wykryć; Node zgłasza eksperymentalny type stripping. Pełny build zależności podczas testów celowanych pokazał również dwa wcześniejsze ostrzeżenia nullable Infrastructure; bez zmian ich kodu i zależności.

`dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build`: brak zmian modelu. Historia roboczej `xKsef`: **23 oczekiwane / 23 zastosowane / 0 różnic**. Nadal sequence **2**, `central-technical-2026-12-13`, SHA-256 `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Pliki migracji i snapshot modelu są identyczne z wejściem. Nie wyłączano zabezpieczenia zgodności historii.

Polecenie pełnej regresji .NET zachowuje profil SQL i wyklucza tylko WPF:

```powershell
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --settings xKsef.Tests/GusQuota.Sql.runsettings --filter 'FullyQualifiedName!~xKsef.Tests.Wpf.'
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore --filter 'Category!=ManualGusBirLive'
```

React: `vitest run`; standardowy Playwright: wszystkie `tests/e2e`, workers 1, retries 0. Tymczasowa konfiguracja używa istniejącego lokalnego preview 4173 i wyłącza trace, zachowując zrzuty błędów. Rzeczywiste scenariusze: `playwright.vat.config.ts`, który sprawdza własny proces API i zgodność aktywnych sesji SQL z jawnie wskazaną izolowaną bazą. Własny proces zatrzymano, tę bazę i plik połączenia usunięto; istniejącego preview użytkownika nie zatrzymywano. W API testowym warmup KSeF był wyłączony.

Końcowe artefakty: `dotnet-final.trx`, `gus.trx`, `react.json`, `playwright-final.json`, `playwright-real.json`, `dotnet-inventory.json`, `web-inventory.json`, `excluded-wpf-counts.json`, `migration-comparison.json`, `preservation.json`. Dodatkowe reprodukcje: `before-api.trx`, `before-client-source.json`, `after-api-original.trx`, `after-client-final.json`, `after-ui-original.json`, `targeted-final.trx`, `react-targeted-final.json`, `pw-targeted-final.json`. Wyniki pośrednie, w tym pierwszy nieudany pełny Playwright, pozostawiono do wglądu. `git diff --check`: kod 0; dodatkowo sprawdzono whitespace nowych plików i hashami zachowanie pozostałych zastanych zmian.

## 5. Zmienione pliki tego pakietu

- `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs` — zachowanie historycznej preferencji przed kontrolą nowego wyboru.
- `xKsef.Web/src/features/referenceData/VatSettingsClient.ts` — historyczne referencje i ścisłe typy enumów.
- `xKsef.Web/src/features/referenceData/VatSettingsPage.tsx` — widoczna historyczna opcja i świadoma zmiana.
- `xKsef.Web/src/features/referenceData/ReferenceCatalogClient.ts` — typy URL i SHA-256 źródeł.
- `xKsef.Web/src/features/salesInvoices/SalesApiClient.ts` — walidacja defaultTaxOrigin.
- `xKsef.Tests/Integration/Stage5ReauditFixTests.cs` — 14 nowych regresji API/SQL.
- `xKsef.Web/src/features/referenceData/Stage5ReauditFix.test.ts` — 73 nowe regresje kontraktów.
- `xKsef.Web/tests/e2e/stage5-reaudit-fixes.spec.ts` — 10 nowych testów ekranu.
- `AGENTS.md`, `docs/XKSEF_CONTEXT.md`, `docs/SalesInvoiceImplementationPlan.md`, `docs/VatConfigurationStage5.md` i niniejszy raport — aktualny status i wyniki pakietu.

Lista dotyczy różnicy względem wejścia do tej sesji, nie wszystkich wcześniejszych niezacommitowanych prac etapu 5. Raportów audytu i reaudytu ani historycznych dokumentów nie zmieniano.

## 6. Ograniczenia i status

Nie wykonano niezależnego reaudytu w tej sesji. WPF pozostaje zachowany, wyłączony z obowiązkowej regresji decyzją właściciela; jego nierozwiązane problemy nie są uznane za naprawione. Wyłączenie dotyczy tylko namespace `xKsef.Tests.Wpf.` (249 przypadków); wspólne komponenty, domena, API, Infrastructure, SQL i bezpieczeństwo pozostają w pełnym zestawie.

Starsze preferencje bez źródła i wcześniejsze krótkie snapshoty nadal zachowują nieznane metadane; pakiet ich nie uzupełnia. Pierwszy timeout pustego ekranu opisano z granicą dowodu w sekcji 3; końcowy pełny zestaw przeszedł bez zmian produktu/testów i bez zwiększania timeoutów. Dalszy niezależny reaudyt oraz formalna decyzja właściciela pozostają poza tą sesją.

Zapisy i publikacje syntetyczne wykonano wyłącznie na izolowanych `xKsef_Tests_<GUID>`. Roboczą bazę odczytano wyłącznie kontrolnie; nie wykonywano jej migracji ani publikacji. Nie zmieniano zastosowanych migracji, historycznych faktur, hashy, algorytmów finansowych ani zaakceptowanych założeń i UX poza naprawą wyboru historycznego. Brak backfill, wywołań live KSeF/GUS, zmian zależności, commita/push i etapu 6. Nie przywrócono interpretacji prawa podatkowego. Formalny odbiór etapu 5 pozostaje decyzją właściciela.
