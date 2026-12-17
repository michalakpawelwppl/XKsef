# Pakiet 6A — katalog produktów i usług

Data: 2026-12-15. **6A zaimplementowany i zweryfikowany; gotowy do niezależnego audytu. Bez formalnego odbioru 6A i etapu 6.** Plan 6A–6E oraz A1–A6 zaakceptowane przez właściciela z PLAN-R01–R05; zlecono wyłącznie 6A. Prace zatrzymane po implementacji i weryfikacji. Następny krok: niezależny audyt 6A, bez rozpoczynania 6B.

## Stan wejściowy i granice

Gałąź master, HEAD `e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`. Na wejściu dwa nieśledzone dokumenty Stage6ProductCatalogAnalysis/ImplementationPlan, brak zmian śledzonych/stagingu. Bez fetch, commita i push.

Formalny baseline etapu 5: **5760/5760** = .NET bez WPF 4539 + GUS offline 13 + React 908 + Playwright 296 + rzeczywiste API/SQL 4. Nie zmieniamy tego formalnego baseline przez sam raport implementacji.

Nie dodano SourceProductId do pozycji, nowych snapshotów faktur, Resolve/Select/LinkCreated/Refresh, zmian waluty ani formularza faktury. 6B–6D nierozpoczęte. Brak zmian algorytmów finansowych, WPF, istniejących migracji i ochrony poświadczeń. Baza robocza nie była migrowana ani używana do testowych zapisów.

## Implementacja

- Product i ProductPrice per tenant: nazwa/typ/indeks/jednostka/opis/GTIN/klasyfikacje/GTU/procedura/Annex15, domyślność VAT i trzy stany podstawy, ceny per waluta netto albo brutto. Brak ilości i metody VAT produktu.
- Indeks: .NET Trim, pusty jako null, jawna kolacja `Latin1_General_100_CI_AS_SC`, filtrowany UNIQUE `(TenantId, Code)` także dla nieaktywnych. Nazwy i GTIN powtarzalne, zera GTIN zachowane.
- Trzy prawa Products.Read/Write/ChangeActiveStatus w dotychczasowej polityce Inherit/Allow/Deny. User domyślnie Read, Admin wszystkie; Read wymagane dla mutacji produktu. Katalog działa z Deny SalesInvoices.Read. Panel katalogu korzysta z istniejących API użytkowników/nadpisań, bez nowego systemu ról.
- Serwis Application i repozytorium Infrastructure: chroniona transakcja, kontrole praw także przed COMMIT, blokada konkretnego produktu, RowVersion całego agregatu i wymuszenie UPDATE korzenia po zmianie ceny. Guard obejmuje bezpośredni tracked zapis cen/tożsamości/usunięcia, interceptor odrzuca omijające protokół raw/ExecuteUpdate/Delete. Szczegóły i rekordy jednej strony listy odczytywane są pod uporządkowanymi blokadami Shared produktu; piszący używa tych samych zasobów Exclusive. Lista wykonuje Count + wybór ID + paczkowy odczyt agregatów, a blokady dotyczą maksymalnie jednej strony, nie całego katalogu.
- Create: stabilny GUID, niezmienny fingerprint `product-create/v1` kanonicznego wejścia, uporządkowane ceny i dokładne decimal. Retry tej samej próby/inicjatora zwraca jawnie bieżący stan bez odtwarzania późniejszych zmian. Zmienione żądanie konfliktuje. Kopia nowa/aktywna, z pustym indeksem, historyczne referencje weryfikowane po źródłowym produkcie i wersji. Brak CreateSource faktury w 6A.
- API: lista/szczegóły/form-options, create/update, odrębne active-status; wyszukiwanie prefiksowe nazwy/kodu/GTIN, filtry typu/aktywności, jawne sortowanie i paginacja serwerowa. Granice q/stron/cennika/body, ExactDecimal, ścisłe typy, kontrolowane błędy. Bez DELETE.
- React: Kartoteki → Produkty i usługi, `/app/products`, AG Grid Community, serwerowy pasek filtrów i stron, prezentacja ceny wybranej waluty; wspólny formularz create/edit/copy z cenami, źródłem podstawy, błędami i zachowaniem edycji przy 409. Jawne wczytanie bieżącego produktu/źródła kopii rozwiązuje konflikt wersji bez cichego nadpisania formularza; odświeżenie kopii zachowuje docelowy GUID i czyści indeks. Osobna aktywacja/dezaktywacja i panel trzech praw. RequestContext i anulowanie chronią kontekst sesji/firmy; odrębny 403 prawa katalogu nie usuwa aktywnego tenanta.

Dane niebędące kluczami wyszukiwania przechowuje wersjonowany przez agregat ProductData JSON przy użyciu istniejącego mapowania JSON projektu. Name/Kind/Code/Gtin mają indeksowane kolumny i guard zgodności z ProductData; Prices jest odrębną relacyjną kolekcją. Nie zmieniono architektury ani bibliotek. Źródła VAT/podstaw i waluty tworzy backend, nie DTO klienta; niezwiązany zapis zachowuje historyczne źródło.

## PLAN-R01–R05 i hierarchia blokad

PLAN-R02: przejrzano rzeczywisty TenantAuthorizationTransactions: poziom 1 autoryzacja, 2 operacja, 3 dokument, 4 nagłówek, 5 seria, 6 licznik, 7 zapis. BeginBusinessAsync odmawia niekontrolowanego rodzica i zmian staged przed deklaracją. Nie zmieniono tej hierarchii ani kodu blokowania wcześniejszych dokumentów/serii. Katalog 6A: autoryzacja Shared → katalog referencyjny Shared → uporządkowane blokady ProductId Exclusive → zapis; aktywność wymaga wyłącznie autoryzacji i produktu. Kopia blokuje oba ID w tej samej kolejności. Publikacja katalogu nie bierze blokad produktów. Rewokacja praw zachowuje istniejącą wyłączną blokadę autoryzacji; brak wyłącznej blokady całego tenanta do edycji produktu.

PLAN-R01/R03/R04/R05 zapisano w zaakceptowanym planie jako obowiązki 6B: wszystkie źródła rozstrzygnięcia zamiast samej wersji produktu; składanie intencji per grupa źródłowa; prawa źródłowej faktury i retry bez ponownego tworzenia ze zmienionego źródła; pierwsze pomiary dużego Draft już w 6B. W 6A nie udostępniono wejścia CreateSource faktury. Aktualizacja dokumentacji nie jest rozpoczęciem 6B.

## Migracja

`20261215190830_AddTenantProductCatalog` z Designer i bieżącym ModelSnapshot. Nowe Products/ProductPrices, composite FK tenant–produkt, indeksy wyszukiwania i unikalności, rowversion i CHECK. Brak DML/backfill produktów i zmian dawnych faktur. Down odmawia utraty niepustej kartoteki/cen lub nadpisań praw produktów (SQL 51160), przed DDL.

Test migracyjny wykonuje upgrade od 23 migracji, Up/Down/Up, zachowanie starego tenanta, zapis ceny 8 miejsc, odmowę Down przy danych oraz ponowną migrację po kontrolowanym sprzątnięciu wyłącznie izolowanych danych. Nowe migracje wykonywano tylko na automatycznie tworzonych `xKsef_Tests_<GUID>`. Ostatni udokumentowany stan roboczy to 23 migracje; nie odczytywano go ponownie ani nie modyfikowano w tej sesji; aktualizacja aplikacji na bazie roboczej wymaga osobnego wdrożenia nowej migracji.

## Wyniki weryfikacji

Pełna obowiązkowa regresja: **5824/5824**, **+64** względem formalnego baseline **5760/5760**, 0 błędów i pominięć w końcowych zestawach. Pełny .NET: 4575/4575, 30 min 35 s. Po nim uzupełniono wyłącznie formularz React i scenariusze Playwright o jawne odświeżenie źródła kopii po konflikcie. Hashe wszystkich 24 zmienionych/nowych plików C# pozostały identyczne; po uzupełnieniu UI ponowiono React, celowane i pełne Playwright oraz rzeczywiste API/SQL. Końcowy pełny Playwright: 299/299, 14 min 53 s, bez retry/flaky. Hashe 34 plików kodu/konfiguracji były identyczne przed i po ostatnich testach Web. Późniejsze zmiany dotyczą wyłącznie dokumentacji i rozmieszczenia artefaktów.

| Zestaw | Wynik | Nowe przypadki względem etapu 5 |
|---|---:|---:|
| .NET bez WPF | 4575/4575 | +36 |
| React/Vitest | 932/932 | +24 |
| Playwright standardowy | 299/299 | +3 |
| Playwright rzeczywisty React→API→SQL | 5/5 | +1 |
| GUS offline | 13/13 | 0 |
| **Razem obowiązkowe, bez powtórzeń** | **5824/5824** | **+64** |
| .NET celowane (łącznie z istniejącymi modelami/prawami) | 82/82 | Nie doliczać powtórzeń |

82 celowane potwierdzają m.in. rzeczywiste oczekiwanie piszącego na Shared odczytu produktu (DMV SQL, nie samo upłynięcie czasu). Pięć rzeczywistych scenariuszy obejmuje nowy przepływ katalogu z edycją, kopiowaniem, ceną, własną podstawą, aktywnością i panelem Inherit/Allow/Deny oraz cztery dotychczasowe scenariusze VAT/faktur. Full Playwright i real API/SQL mają 0 retry/flaky/pominięć. Build całego rozwiązania .NET i TypeScript/Vite poprawny; model EF zgodny, bez niepowiązanych zmian schematu. Diagnostyka sekretów poprawna. Kontrola licencji: 93 zależności lockfile, 16 runtime, bez zmiany wersji i treści licencji; normalizacja lokalnego CRLF/LF notices była konieczna dla dokładnego porównania istniejącego skryptu.

Nowe trwałe .NET: 20 Domain, 3 Application, 12 API/SQL, 1 migracyjny — 36. Nowe React: 24; Playwright standardowy 3; rzeczywisty 1. Nie usunięto ani nie pominięto testów. Cztery istniejące przypadki .NET dostosowano do jawnych wymagań: dwie parametryzacje praw dokumentowych wyłączają z tej grupy nowe niezależne prawa katalogu (A2), jeden test listy migracji/tabel dopisuje nowe tabele i migrację, jeden test faktury oczekuje nowego ostatniego ID migracji. Zachowano wszystkie ich wcześniejsze asercje ochrony starego zakresu. SQLite dostał wyłącznie rejestrację kolacji dla nowego modelu; normatywną unikalność testuje rzeczywisty SQL.

## Niepowodzenia pośrednie i ograniczenia dowodów

- Pierwszy równoległy build API z domyślną równoległością zakończył się komunikatem failed bez diagnostycznego błędu; sekwencyjny `-m:1` przeszedł.
- TypeScript wykrył odwołanie do nieistniejącego ApiError.problem; zmieniono na istniejące details.
- Pierwsze testy SQL: 46 zaliczonych, 5 niezaliczonych z powodu niedostępnego LocalDB w sandboxie. Powtórzenie z dostępem procesu do LocalDB: 51/51; rozszerzony zestaw 73/73. Nie zaliczamy nieudanej próby jako pominiętej.
- Pierwsza próba npm test z sandboxa zatrzymana przez spawnSync git EPERM w istniejącej diagnostyce; ponowienie z wymaganym dostępem procesów: 926/926.
- Pierwszy celowany Playwright: 2/3, timeout kopiowania, ponieważ nie działało zaznaczenie wiersza. Dodano wymagany RowSelectionModule i włączono wybór kliknięciem; zachowane trace/screenshot/error-context. Kolejne wyniki osobno poniżej.
- Weryfikacja ujawniła niezgodny typ rodzaju podstawy w nowym formularzu: zastosowano istniejący tekstowy kontrakt i validExemption. Poprawiono również kodowanie tekstów tworzonego UI. Nie zmieniano wspólnych kontraktów VAT faktur.
- Przy starcie pomocniczego API walidacja odrzuciła key ring w repozytorium; użyto osobnego katalogu tymczasowego z dotychczasową ochroną DPAPI. Pierwsze przygotowanie syntetycznego JWT użyło metody niedostępnej w PowerShell 5; poprawiono sam launcher testowy. Bazę roboczą pominięto we wszystkich konfiguracjach.
- Pomocniczy restore zgłosił NU1902/NU1903 dla zastanych pakietów Identity oraz wcześniejsze ostrzeżenia kompilacji. Nie zmieniano wersji zależności w pakiecie 6A.

WPF wykluczony tylko przez namespace `xKsef.Tests.Wpf.`; jego kod/testy i nierozwiązane problemy zachowane. Brak live KSeF/GUS, audytu niezależnego, produkcyjnego benchmarku i testów funkcji 6B. Formalny odbiór i baseline pozostają decyzją właściciela.


Dodatkowe przebiegi i ograniczenia pośrednie:

- Pierwszy pełny .NET zakończył się **4566/4566**, 0 błędów/pominięć, 26 min 54 s; obejmował wcześniejszą implementację. Po finalizacji granicy serwis/repozytorium i walidacji wykonano 81/81 celowanych. Następny pełny przebieg przerwano w celu doprecyzowania spójności odczytu produktu/cen. Nie zaliczono mu wyniku końcowego; identyfikowano wyłącznie własny proces i testowe zasoby, bez usuwania nieprzypisanych baz. Końcowy zestaw 82/82 poprzedza pełną weryfikację zamrożonej wersji.
- Pierwszy pełny standardowy Playwright: 298/299, jedno niepowodzenie nowego kopiowania; końcowy po poprawce zaznaczania: 299/299. Oba raporty oraz ślady błędów zachowane; bez zwiększania timeoutów i retry.
- Pierwszy rzeczywisty test katalogu: 0/1 przez niepasujący dokładny getByLabel dla selectu VAT. Snapshot pokazał obecny i używalny combobox. Zmieniono selektory testowe na role/nazwy dostępności i uniezależniono syntetyczny NIP kolejnych prób. Bez zmiany aplikacji, timeoutów i retry; kolejne rzeczywiste przebiegi 1/1, w tym panel praw, oraz istniejące 4/4 przeszły. Zachowano trace/screenshot/error-context pierwszego błędu.
- TypeScript po doprecyzowaniu rodzaju podstawy zgłosił nieużywany indeks map; usunięto go. Końcowy build poprawny.
- Nie wprowadzano dodatkowego wykrywania zmian encji dla faktur: guard katalogu najpierw sprawdza obecność jego encji z czasowo wyłączonym auto-detect i przy braku produktów pozostawia dawną ścieżkę bez dodatkowego pełnego DetectChanges. Chroniony protokół dokumentów/serii nie został zmieniony.
- Real API działało tylko na loopback z izolowanymi bazami. Wcześniejsza baza po trzech dodatnich próbach: 24 migracje, 6 produktów / 6 cen. Końcowa nowa baza po rozszerzonym scenariuszu konfliktu kopii i czterech dotychczasowych scenariuszach faktur: 24 migracje, 2 produkty / 2 ceny. Obie bazy, własne procesy API i tymczasowe syntetyczne key ringi zostały usunięte po zapisaniu dowodów. Nie usuwano procesów, baz i kluczy użytkownika.

Artefakty pozostają w `artifacts/stage6a/`, logach `artifacts-stage6a-*.log` oraz TRX projektów testowych. Manifest `artifacts/stage6a/change-manifest.json`; hashe backendu przed ostatnią zmianą UI `artifacts/stage6a/frozen-before-copy-recovery.json`, końcowe hashe 34 plików kodu/konfiguracji `artifacts/stage6a/frozen-source.json`. Plik `third-party-notices.txt` ma wyłącznie lokalną normalizację końców linii; treść i pakiety identyczne. Nowy katalog wyników Playwright jest ignorowany w Git, aby nie włączać śladów sesji syntetycznych do zmian produktu.

## Polecenia i dowody dla audytu

- Pełna regresja: `dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName!~xKsef.Tests.Wpf." --logger "trx;LogFileName=stage6a-regression-verified.trx"`; [TRX](../xKsef.Tests/TestResults/stage6a-regression-verified.trx) i [log](../artifacts-stage6a-dotnet-verified.log).
- GUS offline: ten sam tryb `dotnet test` dla `xKsef.GusBir.ManualTests`, filtr `FullyQualifiedName~GusBirLoginOnlySafetyTests`; [TRX](../xKsef.GusBir.ManualTests/TestResults/stage6a-gus-verified.trx).
- `dotnet build XKsef.slnx --no-restore -m:1`: [log](../artifacts-stage6a-build-verified.log), 0 błędów / 4 zastane ostrzeżenia (NU1510, NU1902, xUnit2031). `dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build`: [log](../artifacts-stage6a-model.log), brak różnic modelu.
- W `xKsef.Web`: `npx vitest run --reporter=json --outputFile=../artifacts-stage6a-react-recovery-final.json`, `npm run security:diagnostics`, `npm run licenses:check`, `npm run build`; [ostatni build](../artifacts-stage6a-web-recovery-final.log). Vite zachował ostrzeżenie rozmiaru chunku ponad 500 kB; nie jest to błąd kompilacji.
- W `xKsef.Web`: `npx playwright test --reporter=json`, osobno `--config playwright.products.config.ts` i `--config playwright.vat.config.ts`. Rzeczywiste konfiguracje przed zapisem sprawdzają proces nasłuchujący API i dokładną nazwę jego izolowanej bazy; zmienna `XKSEF_STAGE5_DATABASE` zachowuje dotychczasową nazwę techniczną, nie wskazuje bazy roboczej. Końcowy dowód SQL: [24 migracje / 2 produkty / 2 ceny](../artifacts/stage6a/final-isolated-sql-recovery.txt).

Końcowe raporty maszynowe: [React 932](../artifacts/stage6a/artifacts-stage6a-react-recovery-final.json), [Playwright 299](../artifacts/stage6a/artifacts-stage6a-playwright-recovery-final.json), [rzeczywisty katalog 1](../artifacts/stage6a/artifacts-stage6a-real-recovery-final.json), [rzeczywiste faktury 4](../artifacts/stage6a/artifacts-stage6a-real-vat-recovery-final.json). Celowany [Playwright 3/3](../artifacts/stage6a/artifacts-stage6a-focused-recovery.json) nie jest ponownie doliczany do sumy.

Pomocnicza agregacja JSON raz zatrzymała się na składni potoku `foreach` w PowerShell 5; poprawiono samą komendę i zapisano wyniki w `artifacts/stage6a/recovery-verification.json`. Nie był to przebieg testów ani zmiana aplikacji. Raporty JSON/ERR przenoszone są po zakończeniu procesów do ignorowanego `artifacts/stage6a/`, z zachowaniem nazw.

## Otwarte zagadnienia i następny krok

Nie stwierdzono konfliktu wymagającego zmiany architektury, zabezpieczeń ani zaakceptowanych A1–A6. Nie przeprowadzono niezależnego audytu i nie ma formalnej akceptacji 6A ani etapu 6. Formalny baseline nadal **5760/5760**; wyniki implementacji nie zastępują decyzji odbiorowej.

4B-B pozostaje Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące w dotychczasowym zakresie. Wdrożenie migracji do bazy roboczej nie zostało wykonane. Następny krok: niezależny audyt **wyłącznie 6A**; bez rozpoczęcia 6B i pozostałych pakietów, commita i push.

## Wykaz 41 plików pakietu

Końcowy stan repozytorium: 17 zmienionych plików śledzonych i 24 nieśledzone, staging pusty, HEAD bez zmian. `git diff --check`, kontrola kodowania oraz linków raportu poprawne. Nie zmieniono istniejących plików migracji poza bieżącym ModelSnapshot; dodano nową migrację z Designer. `M` oznacza zmieniony plik śledzony, `??` plik nieśledzony. Dokumenty analizy i planu były nieśledzone już na wejściu. Zbiorcze rozliczenie wyników: [final-results.json](../artifacts/stage6a/final-results.json).

- [AGENTS.md](../AGENTS.md) — M
- [docs/Stage6AImplementation20261215.md](../docs/Stage6AImplementation20261215.md) — ??
- [docs/Stage6ProductCatalogAnalysis.md](../docs/Stage6ProductCatalogAnalysis.md) — ??
- [docs/Stage6ProductCatalogImplementationPlan.md](../docs/Stage6ProductCatalogImplementationPlan.md) — ??
- [docs/XKSEF_CONTEXT.md](../docs/XKSEF_CONTEXT.md) — M
- [xKesf.Application/Products/IProductService.cs](../xKesf.Application/Products/IProductService.cs) — ??
- [xKesf.Application/Products/ProductService.cs](../xKesf.Application/Products/ProductService.cs) — ??
- [xKesf.Application/Tenants/ITenantPermissionService.cs](../xKesf.Application/Tenants/ITenantPermissionService.cs) — M
- [xKesf.Application/Tenants/TenantPermissionPolicy.cs](../xKesf.Application/Tenants/TenantPermissionPolicy.cs) — M
- [xKsef.Api/Controllers/ProductsController.cs](../xKsef.Api/Controllers/ProductsController.cs) — ??
- [xKsef.Contracts/Products/ProductContracts.cs](../xKsef.Contracts/Products/ProductContracts.cs) — ??
- [XKsef.Domain/Products/Product.cs](../XKsef.Domain/Products/Product.cs) — ??
- [xKsef.Infrastructure/DependencyInjection.cs](../xKsef.Infrastructure/DependencyInjection.cs) — M
- [xKsef.Infrastructure/Migrations/20261215190830_AddTenantProductCatalog.cs](../xKsef.Infrastructure/Migrations/20261215190830_AddTenantProductCatalog.cs) — ??
- [xKsef.Infrastructure/Migrations/20261215190830_AddTenantProductCatalog.Designer.cs](../xKsef.Infrastructure/Migrations/20261215190830_AddTenantProductCatalog.Designer.cs) — ??
- [xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs](../xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs) — M
- [xKsef.Infrastructure/Persistance/AppDbContext.cs](../xKsef.Infrastructure/Persistance/AppDbContext.cs) — M
- [xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs](../xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs) — M
- [xKsef.Infrastructure/Persistance/Configuration/ProductConfiguration.cs](../xKsef.Infrastructure/Persistance/Configuration/ProductConfiguration.cs) — ??
- [xKsef.Infrastructure/Persistance/ProductWriteGuard.cs](../xKsef.Infrastructure/Persistance/ProductWriteGuard.cs) — ??
- [xKsef.Infrastructure/Products/ProductRepository.cs](../xKsef.Infrastructure/Products/ProductRepository.cs) — ??
- [xKsef.Tests/Application/ProductServiceTests.cs](../xKsef.Tests/Application/ProductServiceTests.cs) — ??
- [xKsef.Tests/Application/TenantPermissionPolicyTests.cs](../xKsef.Tests/Application/TenantPermissionPolicyTests.cs) — M
- [xKsef.Tests/Domain/ProductTests.cs](../xKsef.Tests/Domain/ProductTests.cs) — ??
- [xKsef.Tests/Infrastructure/SqliteTestSchema.cs](../xKsef.Tests/Infrastructure/SqliteTestSchema.cs) — M
- [xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs](../xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs) — M
- [xKsef.Tests/Integration/ProductCatalogTests.cs](../xKsef.Tests/Integration/ProductCatalogTests.cs) — ??
- [xKsef.Tests/Integration/ProductMigrationTests.cs](../xKsef.Tests/Integration/ProductMigrationTests.cs) — ??
- [xKsef.Tests/Integration/SalesInvoiceTests.cs](../xKsef.Tests/Integration/SalesInvoiceTests.cs) — M
- [xKsef.Web/.gitignore](../xKsef.Web/.gitignore) — M
- [xKsef.Web/playwright.products.config.ts](../xKsef.Web/playwright.products.config.ts) — ??
- [xKsef.Web/public/third-party-notices.txt](../xKsef.Web/public/third-party-notices.txt) — M
- [xKsef.Web/src/app/App.tsx](../xKsef.Web/src/app/App.tsx) — M
- [xKsef.Web/src/app/AppShell.tsx](../xKsef.Web/src/app/AppShell.tsx) — M
- [xKsef.Web/src/features/products/ProductClient.test.ts](../xKsef.Web/src/features/products/ProductClient.test.ts) — ??
- [xKsef.Web/src/features/products/ProductClient.ts](../xKsef.Web/src/features/products/ProductClient.ts) — ??
- [xKsef.Web/src/features/products/ProductPermissions.tsx](../xKsef.Web/src/features/products/ProductPermissions.tsx) — ??
- [xKsef.Web/src/features/products/ProductsPage.tsx](../xKsef.Web/src/features/products/ProductsPage.tsx) — ??
- [xKsef.Web/src/platform/api/ApiClient.ts](../xKsef.Web/src/platform/api/ApiClient.ts) — M
- [xKsef.Web/tests/e2e/products.spec.ts](../xKsef.Web/tests/e2e/products.spec.ts) — ??
- [xKsef.Web/tests/stage6a/products-real.spec.ts](../xKsef.Web/tests/stage6a/products-real.spec.ts) — ??
