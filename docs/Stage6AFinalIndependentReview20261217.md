# Końcowa niezależna weryfikacja 6A — 2026-12-17

**Rekomenduję 6A do formalnego odbioru przez właściciela. S6A-REAUD-R01 i S6A-REAUD-R02 zamknięte w zakresie niezależnej oceny technicznej.** Pierwotne S6A-AUD-R01–R06 są technicznie rozliczone; nie stwierdzono nowych ustaleń wymagających naprawy. Potwierdzono regresję wykonawcy **5994/5994**, przyrost **+63** względem 5931 oraz zachowanie wcześniejszych dowodów.

Raport jest rekomendacją, **nie formalnym odbiorem**. 6A i etap 6 pozostają formalnie nieodebrane do decyzji właściciela. Baseline pozostaje **5760/5760**; 6B–6E nierozpoczęte. Nie rozpoczęto napraw ani wdrożenia do bazy roboczej.

## 1. Stan wejścia i metoda

Wejście zgodne ze zleceniem: `master`, HEAD i lokalne `origin/master` **`e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`**, pusty staging, **19 zmienionych plików śledzonych i 42 nieśledzone**. Nie wykonywano fetch ani kontaktu z serwerem Git. Zapisano status, diff oraz SHA-256 **1195 zastanych plików drzewa** i **3258 wcześniejszych plików w artifacts/**, bez bin/obj/node_modules. [Manifest wejścia](../artifacts/stage6a-final-review/input-manifest.json).

Podstawą oceny są AGENTS.md, XKSEF_CONTEXT, zaakceptowane [analiza](Stage6ProductCatalogAnalysis.md) i [plan](Stage6ProductCatalogImplementationPlan.md), raporty implementacji, audytu, pierwszych napraw, [niezależnego reaudytu](Stage6AIndependentReaudit20261217.md) i [drugiego pakietu](Stage6AReauditFixes20261217.md), a także kontrakt C1_AUTHORIZATION_MAINTENANCE. A1–A6 i PLAN-R01–R05 pozostają bez zmian. Badano kod i rzeczywiste kontrakty wykonania, surowe wyniki, manifesty i hashe; niezależnie uruchomiono istniejące testy. Nie dodano ani nie zmieniono testów produktu.

Wszystkie nowe pomocniki i wyniki znajdują się w `artifacts/stage6a-final-review/`. Nie wykonywano historycznych skryptów, które zapisują swoje dawne manifesty lub wyniki.

## 2. S6A-REAUD-R01 — zamknięte technicznie

Zmiana w ApiClient/ProductClient odpowiada planowi §7.4: status błędu nie jest samodzielnym dowodem wycofania zapisu. Wysłana mutacja z ogólnym 500/502/503, nieczytelnym błędem lub nieznanym kontraktem pozostaje nieustalona. ProductClient uznaje odrzucenie dopiero po dopasowaniu HTTP status oraz pól status/title/code do jawnych kontraktów produktu. Rozpoznaje też walidację ApiController przed akcją i konkretny 503 `ReferenceCatalogNotPublished` z właściwym tytułem. Rozbieżny status, tytuł lub kod nie potwierdza odrzucenia. Nieznane 400/409 pozostają konserwatywnie nieustalone.

Sprawdzono fazy po stronie serwera. ProductException z rozpoznanych zbiorów powstaje podczas walidacji lub w transakcji przed jej skutecznym COMMIT; katalog referencyjny jest odczytywany przed DML. Po powrocie z repozytorium ProductService wykonuje dodatkową autoryzację. Z tego powodu odmowa `Products.Write` nie trafiła do rozpoznanych odrzuceń. Ogólny błąd końcowej autoryzacji może wystąpić po COMMIT. Poprawka nie usuwa tej kontroli i nie zmienia idempotencji backendu.

Zachowany ProductDialog przechowuje głęboką kopię pierwotnego żądania, ten sam GUID oraz CopySourceId/CopySourceVersion. Po nieustalonym wyniku create/copy blokuje pola i odświeżanie źródła. Jawne ponowienie wysyła ten sam payload; późniejszy rozpoznany konflikt nie zwalnia już zamrożonej próby. Jeżeli nie ma wcześniejszej nieustalonej próby, potwierdzone odrzucenie pozostawia dane do poprawy. Nie ma automatycznego retry, generowania nowego ID po utracie odpowiedzi ani podmiany wersji edycji.

Niezależnie powtórzono:

- Dwa backendowe warianty `ProductCreateOrCopyCanReturnRealHttp500AfterCommitAndReplayIdentically`: rzeczywisty TransactionCommitted, następnie wstrzyknięta awaria SQL przy końcowej kontroli praw, rzeczywiste HTTP 500, odczyt zapisanego DTO/cen, identyczny replay i pojedynczy nowy produkt.
- Całe **983/983 React**, w tym 23 ApiMutationOutcome, 11 ProductMutationOutcome i 17 ProductRejectionContract. Obejmują preflight, GET, błędny sukces, transport, znane/nieznane odmowy, anulowanie i stary kontekst.
- **35/35 standardowych Playwright**: 32 przypadki napraw i trzy wcześniejsze przypadki katalogu. Sprawdzają zamrożenie, identyczny retry, rozpoznane odrzucenia, utrzymanie zamrożenia po późniejszym konflikcie i blokadę reload kopii.
- **13/13 rzeczywistych testów produktów**, w tym sześć create/copy × 500/502/503. POST dociera do API, odpowiedź 201 potwierdza zapis, niezależny GET sprawdza jego skutek; UI zamraża próbę, retry jest identyczny, backend zwraca Replayed=true, licznik zwiększa się dokładnie o jeden.

CSRF nadal jest pobierany przed zakresem wysyłanej mutacji. Błąd pobrania tokenu nie oznacza wysłania POST. Potwierdzona odmowa CSRF czyści token, bez samoczynnego ponowienia; następny token jest pobierany przy kolejnym jawnym żądaniu. Sprawdzenie anulowania i generacji kontekstu poprzedza klasyfikację odpowiedzi. Zmiana firmy/sesji odmontowuje dialog i nie dopuszcza spóźnionej odpowiedzi do nowego kontekstu. Zachowano onUnauthorized/onTenantForbidden i blokadę Escape/Zamknij podczas zapisu. Anulowania transportu nie uznaje się za dowód rollbacku SQL.

**Ocena: przyczyna S6A-REAUD-R01 usunięta; pierwotne S6A-AUD-R01 można zamknąć technicznie.** Nie wymaga to uznania każdego 5xx za nieustalone wbrew znanemu kontraktowi konkretnej operacji.

## 3. S6A-REAUD-R02 — zamknięte technicznie

AuthorizationWriteInterceptor maskuje literały i komentarze z zachowaniem pozycji, wyznacza głębokości nawiasów i szuka FROM/JOIN dla niekwalifikowanego celu UPDATE/DELETE na tym samym poziomie co mutacja, do granicy średnika. Wiązanie z podzapytania SET nie zastępuje zewnętrznego celu. Zewnętrzny alias jest rozpatrywany również wtedy, gdy nazywa się Products/Tenants lub inną chronioną nazwą; cel kwalifikowany schematem pozostaje nazwą tabeli. Rozwiązanie usuwa oba kontrprzykłady poprzedniego reaudytu: pominięcie ochrony właściwego celu i nieuzasadnione odrzucenie niezwiązanego zapisu.

Świeże **48/48 ProductDmlGuardTests** obejmują poprzednie 28 przypadków i 20 nowych: 12 wariantów zakresów, sześć niepowiązanych aliasów oraz dwa usunięcia użytkownika. Sześć przypadków aliasów wykonuje zarówno UPDATE, jak i DELETE; są to nadal sześć przypadków testowych, nie dwanaście dodatkowych zaliczeń.

Dwa świeże `ScopedRawDmlCannotChangeProductPricesOrMemberships` używają rzeczywistych danych i SQL. Odrzucenie poprzedniego kształtu z przesłoniętym aliasem zachowuje całe DTO produktu, ceny, RowVersion i rolę członkostwa. To dowód skutku ochrony, uzupełniający testy poleceń z WHERE 1=0. Świeże testy wcześniejszej polityki i serwisu praw, kontraktu transakcji oraz rzeczywiste tworzenie tenantów, zapis preferencji i faktur nie wykazały nieuzasadnionych blokad poprawnych ścieżek.

Zachowano wymóg śledzonego chronionego SaveChanges dla produktów/cen i danych autoryzacyjnych oraz osobny protokół utrzymaniowy usunięcia AspNetUsers. Nie zmieniono ProductWriteGuard, hierarchii blokad, RowVersion korzenia, ochrony tożsamości/fingerprintu ani reguł autoryzacji. Migracje i natywne operacje utrzymaniowe mają dotychczasowe odrębne odpowiedzialności.

**Ocena: S6A-REAUD-R02 i pierwotne S6A-AUD-R03 zamknięte technicznie w udokumentowanym zakresie statycznych celów i aliasów DML.** Nie jest to pełny parser T-SQL ani granica ochrony przed dowolnym kodem z natywnym dostępem SQL. Nie rozszerzano oceny na CTE/derived target, dowolny dynamiczny SQL ani pełną składnię identyfikatorów. OPT1-AUD-R01 nie jest zamykane tą poprawką.

## 4. Końcowe rozliczenie pierwotnych ustaleń

| Ustalenie | Końcowy status techniczny | Podstawa |
|---|---|---|
| S6A-AUD-R01 | **Zamknięte** | Dotychczasowa obsługa utraty transportu/2xx uzupełniona poprawną klasyfikacją wyniku, zamrożeniem i identycznym retry; S6A-REAUD-R01 zweryfikowane |
| S6A-AUD-R02 | **Zamknięte — status zachowany** | Wcześniejszy niezależny dowód 1205/1222, HTTP 409 i rollback; zgodne źródła i kompletna regresja po drugim pakiecie |
| S6A-AUD-R03 | **Zamknięte** | Rozpoznawanie chronionych celów w obsługiwanym zakresie, bez pomylenia zagnieżdżonych aliasów; S6A-REAUD-R02 zweryfikowane |
| S6A-AUD-R04 | **Zamknięte — status zachowany** | Ranking przed paginacją, wcześniejszy niezależny dowód i zgodna pełna regresja; brak zmiany tej implementacji |
| S6A-AUD-R05 | **Zamknięte — status zachowany** | Dotychczasowe dowody oraz ponowione przypadki focus/busy/tenant/session w 35 Playwright |
| S6A-AUD-R06 | **Zamknięte — status zachowany** | Poprzedni niezależny dowód spójności, rewokacji, anulowania i rund 8/24/36; niezmienione źródła i kompletna regresja |

Nie znaleziono konkretnych podstaw do ponownego otwierania R02/R04/R05/R06. Nie powtarzano ich pełnych pomiarów ani wszystkich dawnych harmonogramów konkurencji. Status techniczny nie zastępuje decyzji odbiorowej właściciela.

## 5. Niezależne rozliczenie regresji

Surowe TRX odczytano parserem XML PowerShell, osobno od agregatora wykonawcy. Wyniki Vitest i Playwright odczytano niezależnym skryptem; sprawdzono rekordy przypadków, statusy, próby, błędy runnera i zgodność liczników. Nie uruchamiano ponownie całego zestawu 5994.

| Zestaw | Poprzednio | Potwierdzona pełna regresja wykonawcy | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4626 | **4650/4650** | +24 |
| GUS offline | 13 | **13/13** | 0 |
| React | 959 | **983/983** | +24 |
| Standardowy Playwright | 322 | **331/331** | +9 |
| Rzeczywiste React–API–SQL | 11 | **17/17** | +6 |
| **Razem** | **5931** | **5994/5994** | **+63** |

W końcowych zestawach **0 failed/skipped/flaky**, każdy przypadek Playwright ma jedną udaną próbę, retry=0; brak błędów runnera, sharda i powtórzeń repeatEach. Wszystkie **4650 executionId .NET są odrębne**. 13 GUS offline pochodzi z odrębnego projektu i nie jest ponownym policzeniem 13 GusQuotaSqlServerTests w pełnym .NET; zachowano właściwy runsettings opt-in.

Aktualne discovery standardowego Playwright wskazuje dokładnie **331** zgodnych przypadków, bez brakujących/nadmiarowych pozycji. Discovery .NET wskazuje **4873 definicje**, w tym **249 WPF** i **4624 bez WPF**, zgodnie z definicjami pełnego TRX. Jedno istniejące theory rachunków bankowych ma 27 wykonań pod wspólnym testId: różnica 26 wyjaśnia **4650 wykonań wobec 4624 definicji**. Zbiory metod są zgodne. Skrócone nazwy argumentów SQL i kolizje tekstowych nazw parametrów nie były deduplikowane do utraty rzeczywistych przypadków.

Nowe 63 przypadki rozliczono różnicą wielozbiorów nazw/plików:

| Grupa | Nowe przypadki |
|---|---:|
| ProductDmlGuardTests | 20 |
| ProductMutationOutcomeTests | 4 |
| ApiMutationOutcome | 7 |
| ProductRejectionContract | 17 |
| Standardowy Playwright | 9 |
| Rzeczywisty Playwright produktów | 6 |
| **Razem** | **63** |

Zachowano **13 istniejących zmienionych/przemianowanych przypadków**: 12 przejść nazw (9 React, 3 Playwright) i jeden dodatkowy przypadek z samą korektą fixture bez zmiany nazwy. Rozliczenie według rodzaju zmiany: **5 zmian asercji**, **3 zmiany samych fixture**, **5 zmian samej nazwy**. Zmiany asercji dotyczą wyłącznie uznania ogólnych 500/502/503 za nieustalone: trzy ApiMutationOutcome, jeden ProductMutationOutcome/502 i jeden Playwright/502. Pięć istniejących 4xx w transporcie zachowuje oczekiwania. Fixture 400/409 oraz konfliktu create/update w `copy clears index and edit conflict retains local input` otrzymały rzeczywiste status/title; zachowano asercje edytowalności i lokalnych danych. Przejścia nazw są jawnie powiązane, **0 usuniętych przypadków**. Zmiany odpowiadają kontraktom i naprawianemu błędowi; nie są podstawą dodatkowego zaliczenia jako nowe testy.

Dowody: [niezależne pełne rozliczenie i inwentarz](../artifacts/stage6a-final-review/regression-independent.json), [odczyt XML](../artifacts/stage6a-final-review/trx-independent.json), [skrypt rozliczenia](../artifacts/stage6a-final-review/regression.cjs).

## 6. Świeże kontrole i wpływ na wcześniejsze etapy

| Niezależnie wykonany zakres | Wynik |
|---|---:|
| .NET: DML 48, rzeczywiste post-COMMIT/ochrona danych 4, ProductService 3, polityka praw 26, serwis praw 8, kontrakt autoryzacji 4 | **93/93** |
| Cały React, również wcześniejsi konsumenci ApiClient | **983/983** |
| Standardowe Playwright produktów i napraw | **35/35** |
| Rzeczywiste produkty React–API–SQL | **13/13** |
| Rzeczywiste wcześniejsze VAT/faktury React–API–SQL | **4/4** |

To **1128 wykonań istniejących przypadków**, będących powtórzeniem części pełnej regresji; nie dodano ich do 5994 ani baseline. Surowe [TRX](../artifacts/stage6a-final-review/test-results/targeted.trx), [React](../artifacts/stage6a-final-review/react.json), [Playwright](../artifacts/stage6a-final-review/playwright.json), [produkty rzeczywiste](../artifacts/stage6a-final-review/real-products.json), [VAT/faktury rzeczywiste](../artifacts/stage6a-final-review/real-vat.json).

ApiClient nadal zwraca dotychczasowy status, komunikat, walidację, Retry-After i details oraz stosuje dotychczasowe callbacki. Poza produktami nie ma konsumenta zmieniającego przepływ na podstawie mutationOutcomeUnknown ani przekazującego nowy predykat. Zmienione metadane nie wprowadzają u wcześniejszych konsumentów retry. Pełny świeży React oraz rzeczywiste cztery scenariusze VAT/faktur potwierdzają zachowanie konfiguracji, prywatnych preferencji, domyślności i historycznych stawek/podstaw. Brak dowodu regresji wcześniej zaakceptowanych etapów.

Wspólny interceptor zachowuje zakres aplikacyjnej ochrony autoryzacji, poprawne śledzone zapisy i protokół utrzymaniowy. Poprawka nie zmienia finansów, algorytmów, hashy operacji, historii/snapshotów faktur, katalogu VAT ani ochrony poświadczeń. WPF zachowano poza obowiązkową regresją, bez naprawy jego problemów. 4B-B pozostaje Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące na wcześniejszych warunkach.

Kontrole wykonawcy build rozwiązania, TypeScript/Vite, EF model i licencji są zgodne z zabezpieczonym kodem i zachowanymi logami. Build rozwiązania: exit 0, 0 błędów, 13 istniejących ostrzeżeń pakietów; EF: brak zmian modelu od ostatniej migracji. Nie powtarzano pełnego build/EF/licencji. Świeża diagnostyka React: **3 pliki, 0 findings**. Końcowe `git diff --check` zapisano w manifeście; ostrzeżenia LF/CRLF nie oznaczają błędu kontroli.

## 7. Integralność pakietu i dowodów

Niezależne porównanie z wejściem wykonawcy potwierdza dokładnie **14 plików**: trzy produkcyjne (ApiClient, ProductClient, AuthorizationWriteInterceptor), osiem testowych i trzy dokumentacyjne. To 11 zmienionych zastanych oraz trzy dodane ścieżki, nie cała implementacja 6A. Nie zmieniono migracji ani snapshotu modelu w tym drugim pakiecie.

Zgodne są **1097/1097 hashy zamrożonego kodu/konfiguracji**, **2579/2579 artefaktów wskazanych w końcowym manifeście wykonawcy**, **595/595 wcześniejszych artefaktów** i sześć historycznych dokumentów etapu 6. Zgadza się hash final-results, raportu napraw i jego wejściowego manifestu. Dwa wcześniejsze manifesty zamrożenia różnią się od końcowego jedynie dwoma plikami Playwright (fixture konfliktów i jawna asercja 502); nie różnią się źródła C#/React src. Pełny końcowy Playwright jest późniejszym kompletnym przebiegiem dla doprecyzowanych testów. [Niezależna kontrola integralności](../artifacts/stage6a-final-review/integrity.json).

Końcowy manifest tej weryfikacji dodatkowo porównuje z jej wejściem wszystkie **1195 zastanych plików drzewa** i **3258 historycznych artefaktów**. Jedyny nowy plik poza ignorowanymi artefaktami to niniejszy raport: końcowo **19 zmienionych śledzonych i 43 nieśledzone**. Nie edytowano AGENTS, kontekstu, dawnych raportów, implementacji, istniejących testów ani kontraktów. HEAD, lokalne origin/master i staging pozostają bez zmian.

## 8. Izolacja, przebiegi techniczne i ograniczenia

Testy .NET korzystały z istniejącego fixture, który tworzy własną losową bazę, sprawdza LocalDB i jej tożsamość oraz usuwa ją po testach. Dla przeglądarki utworzono wyłącznie **`xKsef_Tests_0f54549708a642e19f87ddd5a67ee4e5`**, zastosowano **24 istniejące migracje** i użyto syntetycznych użytkowników/tenantów. Sprawdzono PID, czas startu, bezwzględną ścieżkę własnego API oraz jego sesje SQL wskazujące wyłącznie tę bazę. Nie otwierano bazy roboczej; odczyt master służył identyfikacji zasobów.

Własne API PID **43232**, baza przeglądarkowa i prywatny keyring TEMP zostały usunięte po kontroli tożsamości i ścieżki. Końcowo brak listenerów 4173/7183. Pozostawiono te same **9 zastanych baz testowych**, zgodnych również z końcem poprzedniego pakietu; nie usuwano nieprzypisanych zasobów. [Izolacja](../artifacts/stage6a-final-review/api-isolation.json), [cleanup](../artifacts/stage6a-final-review/cleanup.json), [inwentarz końcowy](../artifacts/stage6a-final-review/resources-final.json).

Przebiegi techniczne niezaliczane jako błędy produktu ani pozytywne testy:

- Python nie był dostępny; pomocniki wykonano w Node/PowerShell. Pierwszy odczyt Git z Node otrzymał sandbox EPERM; lokalny odczyt z wymaganym dostępem przeszedł. Nie otrzymano odmowy automatycznej oceny uprawnień.
- Pierwsza kontrola API zatrzymała testy przed żądaniami: Start-Process zwrócił null w Path. Zachowano zapis startowy, a przed wykonaniem sprawdzono rzeczywistą ścieżkę względem znanego pliku, PID i dokładny czas startu. Końcowy odczyt sesji SQL potwierdza izolację.
- Pierwsze discovery Playwright uruchomiono ze złego cwd dla istniejącego względnego odczytu wektorów finansowych. Zachowano błąd ENOENT; discovery z cwd xKsef.Web zakończyło się kodem 0 i listą 331 przypadków, bez wykonywania tych testów.
- PowerShell zgłosił dla standardowego Playwright zewnętrzny status 1 po ostrzeżeniu stderr NO_COLOR/FORCE_COLOR. Końcowy JSON zawiera kompletne 35 udanych pojedynczych prób, 0 błędów runnera, log „35 passed” i `.last-run.json` status passed. Nie przedstawia się tego jako odrębnie odzyskanego natywnego exit code. Rzeczywiste produkty/VAT mają jawnie zapisane exit code 0.
- Parser pomocniczy początkowo nie odczytał historycznego JSON UTF-16LE. Po dodaniu rozpoznania BOM rozliczył pełne wyniki; nie zmieniono pliku historycznego.

Zachowane wyniki pośrednie wykonawcy nie są wliczane do 5994. W szczególności web-checks zawiera błąd wcześniejszej konfiguracji Playwright, a real-checks nieudany pierwszy VAT z 429; właściwe końcowe pliki to playwright-final.json i real-vat-final.json. Zweryfikowano ich kompletność niezależnie od tych wcześniejszych podsumowań.

Nie powtarzano pełnych 4650 .NET, 331 standardowych Playwright ani GUS offline, pełnego audytu wcześniejszych etapów, benchmarków i całej macierzy konkurencji/RCSI/MARS. Ich wykorzystanie opiera się na zgodnych źródłach, manifestach i kompletnych surowych wynikach oraz poprzednim niezależnym reaudycie. Manifesty nie są kryptograficznym poświadczeniem procesu historycznego; identyfikują zachowane pliki. Dawnych nieśledzonych źródeł nie odtwarzano w całości bajt po bajcie do wykonania textual diff; rozliczenie istniejących przypadków łączy surowe nazwy, zachowane wcześniejsze oceny i aktualne asercje/kontrakty.

Backendowy post-COMMIT 500 wykorzystuje fault injection po obserwowanym COMMIT, bez zastępowania odpowiedzi HTTP. UI dla 500/502/503 zastępuje odpowiedź transportu po prawdziwym zapisie; nie dowodzi naturalnego generowania przez kontroler 502/503 po COMMIT. Nie jest to test wszystkich możliwych błędów bramy. Nie wykonywano live KSeF/GUS, operacji bazy roboczej ani testów produkcyjnej przepustowości. Istniejące ostrzeżenia zależności pozostają opisane w poprzednich raportach; nie wykonano nowego audytu zależności ani ich aktualizacji.

## 9. Stan końcowy i rekomendacja dla właściciela

**S6A-REAUD-R01: zamknięte technicznie. S6A-REAUD-R02: zamknięte technicznie. Nowe pozostałe ustalenia w zakresie tej weryfikacji: 0 Critical, 0 High, 0 Medium, 0 Low.** Historycznych ustaleń spoza 6A nie przeklasyfikowano.

**6A jest gotowe do formalnego odbioru przez właściciela w zaakceptowanym zakresie 6A, z jawnymi ograniczeniami opisanymi wyżej.** Nie jest to odbiór całego etapu 6 ani zgoda na rozpoczęcie 6B–6E, wdrożenie migracji do bazy roboczej lub zmianę baseline.

Raport i [końcowy manifest weryfikacyjny](../artifacts/stage6a-final-review/final-verification.json) stanowią wynik zadania. Manifest obejmuje hash raportu, dowody testów, zgodność zastanego drzewa i historii oraz stan repozytorium/zasobów. Nie wykonano commita/push. Praca kończy się na przekazaniu tych dokumentów i oczekiwaniu na decyzję właściciela.
