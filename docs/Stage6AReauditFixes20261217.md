# Poprawki po niezależnym reaudycie 6A — S6A-REAUD-R01/R02, 2026-12-17

**Oba ustalenia są poprawione implementacyjnie i oczekują na niezależną weryfikację.** Nie przeprowadzano kolejnego niezależnego reaudytu ani formalnego odbioru. 6A/etap 6 pozostają nieodebrane, 6B–6E nierozpoczęte. Formalny baseline właściciela nadal **5760/5760**.

Podstawa: [niezależny reaudyt](Stage6AIndependentReaudit20261217.md) i jego [końcowa weryfikacja](../artifacts/stage6a-reaudit/final-verification.json), AGENTS.md, XKSEF_CONTEXT, analiza i zaakceptowany plan etapu 6 oraz zachowane raporty implementacji, audytu i napraw. A1–A6 oraz PLAN-R01–R05 pozostają bez zmian. Pierwotne S6A-AUD-R02/R04/R05/R06 zachowują techniczny status z reaudytu; niniejsze prace nie są ich ponownym formalnym zamknięciem.

## Świeża pełna regresja

| Zestaw | Poprzedni wynik | Wynik tego pakietu | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. | 4626 | **4650/4650** | +24 |
| GUS offline | 13 | **13/13** | 0 |
| React | 959 | **983/983** | +24 |
| Standardowy Playwright | 322 | **331/331** | +9 |
| Rzeczywiste React–API–SQL | 11 | **17/17** | +6 |
| **Razem** | **5931** | **5994/5994** | **+63** |

Końcowe zestawy mają **0 błędów, pominięć i flaky**, bez automatycznych retry. Liczby oznaczają wykonane przypadki; powtórzeń, asercji, wcześniejszych przebiegów i pomocniczych pomiarów nie dodano do sumy. WPF zachowano, bez rozwoju/napraw i bez wliczania do obowiązkowego zakresu. GUS offline jest oddzielny od 13 testów GusQuotaSqlServerTests w pełnym .NET; te ostatnie uruchomiono z istniejącym runsettings opt-in.

Build całego rozwiązania .NET i TypeScript/Vite poprawny. Build rozwiązania ma 0 błędów i 13 zastanych ostrzeżeń pakietów (NU1510/NU1902/NU1903); zależności nie zmieniono. W pierwszej kompilacji odnotowano także istniejące CS8765/CS8602. EF: brak zmian modelu od ostatniej migracji. Izolowana baza API miała **24 zgodne istniejące migracje**; roboczej bazy nie otwierano. Diagnostyka sekretów: **3 pliki, 0 ustaleń**. Licencje: **93 zależności lockfile /16 runtime**, poprawne. Końcowy git diff --check: kod 0.

Cały wcześniejszy wspólny transport (sesje, CSRF, tenant, kontrahenci/GUS, faktury, VAT, PDF i operacje) oraz interceptor objęto świeżymi pełnymi zestawami. Aktualny odczyt kodu potwierdza, że mutationOutcomeUnknown steruje zamrożeniem wyłącznie formularza tworzenia/kopii produktu. Pozostali konsumenci otrzymują dotychczasowe statusy, wiadomości, walidację, szczegóły i callbacki; nowe metadane nie wprowadzają u nich retry. Zachowane R02 obejmuje realne 1205/1222 i rollback, R04 ranking i granice paginacji, R05 focus/kontekst/busy, R06 spójność/rewokacje/anulowanie/długie oczekiwania oraz budżety rund 8/24 dla stron 1/50/100. Nie wykonywano nowego benchmarku produkcyjnego ani nie zmieniano poziomów blokad, timeoutów i autoryzacji.

## Zakres i przyczyny

R01: status HTTP nie dowodzi braku skutku mutacji. ProductRepository zatwierdza transakcję, a ProductService ponownie sprawdza uprawnienia po powrocie z repozytorium. Awaria tego zapytania może zakończyć się ogólnym HTTP 500 mimo zapisanego produktu; sama odmowa Products.Write też nie określa fazy. Typowe odpowiedzi bramy 502/503 również nie potwierdzają odrzucenia.

ApiClient oznacza błędy serwera/bramy wysłanej mutacji jako mutationOutcomeUnknown i przyjmuje opcjonalny predykat rozpoznający kontrakt odrzucenia konkretnego API. ProductClient rozpoznaje zgodne status/title/code błędów domenowych (jawne zbiory kodów 400/409), specyficzne ReferenceCatalogNotPublished/503 oraz walidację ApiController przed akcją. Ogólne, nieczytelne lub niezgodne błędy oraz odmowa Products.Write pozostają nieustalone. Istniejące zasady CSRF zachowano: pobranie tokenu jest przed wysłaniem mutacji, potwierdzona odmowa tokenu czyści go bez retry. Kontrola starego kontekstu i anulowania nadal poprzedza klasyfikację odpowiedzi. Inni konsumenci nie korzystają z flagi do zmiany swojego zachowania.

ProductDialog już zachowuje głęboką kopię pierwotnego żądania, docelowy GUID, CopySourceId/CopySourceVersion i zamrożenie wszystkich pól oraz reload źródła. Nie zmieniano tego kodu ani backendowej autoryzacji/idempotencji. Nowa klasyfikacja kieruje wykryte niejednoznaczne odpowiedzi do tego istniejącego mechanizmu. Jedynym ponowieniem jest jawny identyczny retry użytkownika; późniejsze odrzucenie retry nie uwalnia zamrożonej pierwotnej próby.

R02: tekstowo pierwsze FROM/JOIN mogło pochodzić ze skalarnego podzapytania SET. Dodatkowo pierwszeństwo chronionej nazwy uniemożliwiało rozpoznanie tak nazwanego aliasu niepowiązanej tabeli. Interceptor maskuje komentarze/literały, oblicza głębokości nawiasów i rozpatruje wiązania aliasów UPDATE/DELETE wyłącznie w tym samym zakresie DML i partii rozdzielonej średnikiem. Najpierw rozstrzyga zewnętrzne wiązanie niekwalifikowanego celu, nawet jeżeli alias ma nazwę Products/Tenants. Kwalifikowany cel pozostaje nazwą tabeli. Zachowano ochronę tracked SaveChanges, agregatów produktów, tabel autoryzacji i zakaz usuwania AspNetUsers poza protokołem utrzymaniowym.

## Testy i zmiany wcześniejszych oczekiwań

- 24 nowe .NET: 20 ProductDmlGuardTests (12 chronionych wariantów zakresów, 6 niepowiązanych aliasów UPDATE/DELETE, 2 usunięcia użytkownika) i 4 ProductMutationOutcomeTests (rzeczywisty post-COMMIT 500 create/copy oraz dwa zapisy chronionej ceny/członkostwa). W testach z rzeczywistymi danymi odrzucenie guardu zachowuje całe DTO, RowVersion i rolę.
- 24 nowe React: 7 ApiMutationOutcome (3 preflight 5xx, 3 GET 5xx, anulowanie) i 17 ProductRejectionContract. Zachowane 16+11 przypadków poprzednich napraw nie są nowymi testami.
- 9 nowych standardowych Playwright: 6 create/copy × 500/502/503, 2 utrzymania zamrożenia po późniejszym konflikcie i blokady reload kopii, 1 rozpoznany ReferenceCatalogNotPublished/503.
- 6 nowych rzeczywistych Playwright: create/copy × 500/502/503 po przepuszczonym POST i potwierdzonym COMMIT; niezależny GET, ten sam payload przy jawnym retry, Replayed=true, licznik produktów zwiększony dokładnie o jeden.

Zmiany istniejących asercji: ApiMutationOutcome zmienia mutationOutcomeUnknown false→true dokładnie dla ogólnych 500/502/503; pięć 4xx ma niezmienione oczekiwania (zmieniono nazwę parametryzacji). ProductMutationOutcome zmienia false→true dla ogólnego 502, zachowując status i scenariusz. W products-audit-fixes stary przypadek 502 teraz wymaga wyłączonej nazwy i widocznego „Ponów zapis”; stare 400/409 nadal wymagają edytowalności, a fixture zwraca rzeczywiste ProblemDetails zamiast fikcyjnego code=Rejected. products.spec uzupełnia fixture konfliktu create i update o istniejące status/title, bez zmiany asercji. Żadnego testu nie usunięto; zmienione nazwy są osobno rozliczone w inwentarzu.

Inwentarz rozróżnia **63 nowe przypadki**, **12 przemianowanych** (9 React, 3 Playwright), jeden dalszy istniejący przypadek z samą korektą fixture i **0 usuniętych**. Łącznie 13 istniejących przypadków zmieniono lub przemianowano: 5 zmian asercji, 3 zmiany samych fixture i 5 zmian nazwy bez zmiany asercji. Wszystkie przejścia starych nazw do nowych są jawnie powiązane w final-results.json; sama różnica nazw nie jest liczona jako usunięcie i nowy test.

## Niepowodzenia pośrednie

- Sandbox zablokował spawnSync git w skrypcie manifestu; ponowienie z wymaganym dostępem lokalnych procesów przeszło.
- Pierwsze celowane .NET: 48/50, dwa błędy nowej asercji porównującej JSON niesortowanego wejścia i kanonicznie posortowanego cennika odpowiedzi (oraz formatowania decimal). Porównanie zamieniono na uporządkowane trójki waluta/wartość/basis. Po dodaniu dwóch dalszych przypadków wynik 52/52. Implementacji nie zmieniano z powodu tych niepowodzeń.
- PowerShell Stop potraktował standardowe ostrzeżenie Node o strip-types jako wyjątek przed Vitest. Launcher sprawdza teraz natywny exit code; pełny React 983/983.
- Pomocnicza konfiguracja Playwright wymagała type=module; osobne argumenty defineConfig łączyły dwa webservery, z których pierwszy miał zły cwd. Trzy próby zakończyły się przed testami, dowody zachowano. Użyto pojedynczej konfiguracji ze spread. Jeden późniejszy częściowy Playwright przerwano w celu jawnego zachowania starego przypadku 502 oraz dodania odrębnego rozpoznanego 503; wynik końcowy pochodzi z nowego pełnego przebiegu.
- Kopia bootstrapu miała początkowo o jeden poziom za długi ProjectReference; kompilacja zakończyła się przed CREATE DATABASE. Poprawiona kopia utworzyła własną bazę i zastosowała istniejące 24 migracje.
- Pierwsza konfiguracja rzeczywistych testów miała niepoprawne tuple reporterów; zatrzymała się przed testami.
- Pierwszy VAT po testach produktów: 1 pass, 1 failure, 2 did-not-run. Logowanie otrzymało 429 po przekroczeniu wspólnego limitu pięciu logowań/minutę z tego samego loopback. Bez zmiany limitu i testów ponowiono cały zestaw po wygaśnięciu okna: 4/4. Pierwsze screenshoty i trace zachowano.
- Sprzątanie zatrzymało się po usunięciu własnego API/bazy na tekstowej różnicy długiej/8.3 ścieżki TEMP; keyring pozostał. Po porównaniu nazwy i tożsamości katalogu oraz ponownej kontroli bezwzględnego celu pod TEMP i reparse points usunięto wyłącznie własny keyring.

## Granice

Nie dodano pełnego parsera T-SQL. Obsługiwany zakres obejmuje statyczne cele tabel, aliasy UPDATE/DELETE FROM/JOIN w tym samym zakresie oraz partie rozdzielone średnikiem; CTE/derived target, dowolny dynamiczny SQL i pełna składnia identyfikatorów nie są objęte rozszerzeniem. Guard jest obroną przed przypadkowym obejściem protokołu przez kod aplikacyjny, nie granicą ochrony przed dowolnym kodem z natywnym dostępem SQL. Nie zamknięto OPT1-AUD-R01.

Rozpoznanie odrzucenia jest związane z istniejącym kontraktem API i znaną fazą wyjątków. Nowy/nieznany kontrakt jest konserwatywnie traktowany jako nieustalony. Inna lokalizacja lub treść ProblemDetails wymaga jawnego uzupełnienia predykatu i testów. Nie dodano automatycznego retry, nie usunięto końcowej autoryzacji, nie zmieniono architektury.

Rzeczywisty backendowy 500 używa fault injection SQL po zaobserwowanym TransactionCommitted; nie zastępuje odpowiedzi HTTP. Sześć scenariuszy UI 500/502/503 zastępuje odpowiedź na granicy transportu po prawdziwym zapisie; nie stanowią dowodu naturalnego generowania przez kontroler 502/503 po COMMIT. Nie przeprowadzano live KSeF/GUS ani testów 6B–6E, niezależnego audytu, formalnego odbioru ani benchmarku produkcyjnego.



## Pliki objęte tym pakietem

To **14 plików względem manifestu wejścia**, a nie cała zastana implementacja 6A. Trzy produkcyjne:

- [ApiClient.ts](../xKsef.Web/src/platform/api/ApiClient.ts).
- [ProductClient.ts](../xKsef.Web/src/features/products/ProductClient.ts).
- [AuthorizationWriteInterceptor.cs](../xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs).

Osiem testowych:

- [ProductDmlGuardTests.cs](../xKsef.Tests/Integration/ProductDmlGuardTests.cs).
- Nowy [ProductMutationOutcomeTests.cs](../xKsef.Tests/Integration/ProductMutationOutcomeTests.cs).
- [ApiMutationOutcome.test.ts](../xKsef.Web/src/platform/api/ApiMutationOutcome.test.ts).
- [ProductMutationOutcome.test.ts](../xKsef.Web/src/features/products/ProductMutationOutcome.test.ts).
- Nowy [ProductRejectionContract.test.ts](../xKsef.Web/src/features/products/ProductRejectionContract.test.ts).
- [products-audit-fixes.spec.ts](../xKsef.Web/tests/e2e/products-audit-fixes.spec.ts).
- [products.spec.ts](../xKsef.Web/tests/e2e/products.spec.ts).
- [products-retry-real.spec.ts](../xKsef.Web/tests/stage6a/products-retry-real.spec.ts).

Trzy dokumentacyjne: [AGENTS.md](../AGENTS.md), [XKSEF_CONTEXT.md](XKSEF_CONTEXT.md) i niniejszy nowy raport. Pomocniki/konfiguracje/manifesty i surowe wyniki zapisano osobno w ignorowanym katalogu artifacts/stage6a-reaudit-fixes/. Nie edytowano historycznych raportów, planu, analizy, migracji ani snapshotu modelu.

## Stan repozytorium i zasobów

Wejście: master, HEAD i lokalne origin/master **e7a6847fd4e411f2b1968b978ba2d12ab7b9137e**, pusty staging, **19 zmienionych śledzonych i 39 nieśledzonych**. [Manifest wejścia](../artifacts/stage6a-reaudit-fixes/input.json) obejmuje SHA-256 1192 plików drzewa, porównanie zachowanej końcowej weryfikacji reaudytu i hashe 595 wcześniejszych artefaktów (bez bin/obj/node_modules). Odczyt Git był wyłącznie lokalny, bez fetch/kontaktu z origin.

Wyjście: te same gałąź/refy i pusty staging, **19 zmienionych śledzonych i 42 nieśledzone**. Przybyły dwa trwałe pliki testów i raport. Manifest porównuje cały stan z wejściem, również zastane nieśledzone pliki 6A; samo git diff nie opisuje pełnego pakietu. Końcowe hashe **1097/1097 zamrożonych plików kodu/konfiguracji** są zgodne. Jedynie fixture odpowiedzi POST/PUT w jednym istniejącym teście konfliktu oraz jawna asercja 502 w Playwright doprecyzowano po pierwszym zamrożeniu; zachowano oba wcześniejsze manifesty. Żaden plik C# ani React src nie zmienił się po rozpoczęciu pełnych właściwych zestawów. Wynik Playwright pochodzi z pełnego przebiegu rozpoczętego po tych doprecyzowaniach.

Wszystkie **595/595** wcześniejszych artefaktów oraz sześć historycznych dokumentów etapu 6 mają niezmienione hashe. Stan dziewięciu zastanych baz testowych został zachowany, w tym zasobów o nieustalonym pochodzeniu. Inwentarz master/sys.databases służy wyłącznie identyfikacji zasobów; nie otwierano bazy roboczej ani innych baz biznesowych. Testy .NET tworzą i usuwają własne izolowane xKsef_Tests_GUID przez istniejący ownership-verified fixture. Osobna baza przeglądarkowa **xKsef_Tests_ca7c7e9f79124480b4b08ebb1042d6b0**, API PID 24152 i prywatny keyring TEMP zostały usunięte po kontroli tożsamości. W portach testowych 4173/7183 nie pozostawiono listenerów. [Zasoby przed](../artifacts/stage6a-reaudit-fixes/resources-before.json), [po](../artifacts/stage6a-reaudit-fixes/resources-final.json), [izolacja API i SQL](../artifacts/stage6a-reaudit-fixes/api-isolation.json), [sprzątanie](../artifacts/stage6a-reaudit-fixes/cleanup.json).

Nie wykonano operacji bazy roboczej, nowych/zmienionych migracji, commita/push, zmian poświadczeń, algorytmów finansowych, WPF ani 6B–6E. Nie zmieniono formalnego baseline **5760/5760**. OPT1-AUD-R01 i pozostałe historyczne ustalenia spoza zakresu zachowują dotychczasowy status.

## Dowody i końcowy manifest

- [Zbiorczy wynik i pełny inwentarz nazw](../artifacts/stage6a-reaudit-fixes/final-results.json), [skrypt rozliczenia](../artifacts/stage6a-reaudit-fixes/summarize.cjs).
- [Pełny .NET TRX](../artifacts/stage6a-reaudit-fixes/test-results/regression.trx), [log](../artifacts/stage6a-reaudit-fixes/dotnet-regression.log), [GUS offline TRX](../artifacts/stage6a-reaudit-fixes/test-results/gus-offline.trx), [celowane 52/52](../artifacts/stage6a-reaudit-fixes/test-results/targeted-2.trx).
- [Pełny React JSON](../artifacts/stage6a-reaudit-fixes/react-regression.json), [pełny standardowy Playwright JSON](../artifacts/stage6a-reaudit-fixes/playwright-final.json).
- [Rzeczywiste produkty 13/13](../artifacts/stage6a-reaudit-fixes/real-products.json), [rzeczywisty VAT 4/4](../artifacts/stage6a-reaudit-fixes/real-vat-final.json), [pierwszy nieudany VAT](../artifacts/stage6a-reaudit-fixes/real-vat.json).
- [Build i kontrole .NET — polecenia/exit codes/czasy](../artifacts/stage6a-reaudit-fixes/dotnet-checks.json), [build rozwiązania](../artifacts/stage6a-reaudit-fixes/solution-build.log), [EF](../artifacts/stage6a-reaudit-fixes/ef-model.log), [24 migracje](../artifacts/stage6a-reaudit-fixes/migrations-isolated.txt).
- [TypeScript/Vite](../artifacts/stage6a-reaudit-fixes/web-build.log), [React i diagnostyka](../artifacts/stage6a-reaudit-fixes/react-regression.log), [licencje](../artifacts/stage6a-reaudit-fixes/licenses.log), [diff --check](../artifacts/stage6a-reaudit-fixes/diff-check.log).
- [Zamrożony kod](../artifacts/stage6a-reaudit-fixes/frozen-code.json), [końcowa zgodność kodu, wyników, dokumentów i zasobów](../artifacts/stage6a-reaudit-fixes/final-verification.json), [skrypt końcowej kontroli](../artifacts/stage6a-reaudit-fixes/verify-final.cjs).

**S6A-REAUD-R01 oraz S6A-REAUD-R02: poprawione implementacyjnie, oczekują na niezależną weryfikację.** Dalszy niezależny reaudyt i ewentualny odbiór wymagają osobnego zlecenia właściciela. Zadanie kończy się zapisaniem raportu i końcowego manifestu, bez rozpoczęcia następnego pakietu.
