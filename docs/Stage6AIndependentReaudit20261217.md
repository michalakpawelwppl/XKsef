# Niezależny reaudyt pakietu 6A po poprawkach R01–R06 — 2026-12-17

## Rekomendacja

**6A wymaga dalszych poprawek przed formalnym odbiorem.** S6A-AUD-R01 i S6A-AUD-R03 są **częściowo rozwiązane**. S6A-AUD-R02, R04, R05 i R06 uznaję za **zamknięte w zakresie oceny technicznej tego reaudytu**. Nie oznacza to formalnego odbioru pakietu przez właściciela.

Pozostałe nieprawidłowości otrzymują osobne identyfikatory: **S6A-REAUD-R01 Medium** — brak zamrożenia próby po HTTP 5xx mimo możliwego COMMIT; **S6A-REAUD-R02 Low** — błędne rozstrzygnięcie zakresu aliasów DML. Łącznie **0 Critical, 0 High, 1 Medium, 1 Low**. Są to nowe kontrprzykłady do napraw pierwotnych R01/R03; nie przedstawiam ich jako dwóch dodatkowych, niezależnych od nich problemów.

Potwierdzono kompletność regresji wykonawcy **5931/5931**, przyrost **+107** względem 5824, zgodność **48/48 hashy zamrożonego kodu** i poprawność nowych budżetów SQL **8/24/36**. Zielona regresja nie obejmowała wykrytych kontrprzykładów. Formalny baseline pozostaje **5760/5760**; 6A/etap 6 pozostają nieodebrane, 6B–6E nierozpoczęte. Nie rozpoczęto napraw.

## 1. Stan wejściowy, zakres i metoda

Gałąź `master`; HEAD i lokalne `origin/master`: **`e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`**. Staging pusty. Na wejściu **19 zmienionych plików śledzonych +38 nieśledzonych =57**, zgodnie ze zleceniem. Nie wykonywano fetch, commita ani push. Nie sprawdzano stanu serwera Git; `origin/master` oznacza tu lokalną referencję.

Zabezpieczono status, SHA-256 wszystkich 57 plików, porównanie z `frozen-code.json` i wejściowym manifestem napraw oraz hashe **322 plików zachowanych artefaktów**, z pominięciem katalogów bin/obj/node_modules. Wszystkie **48/48** hashy zamrożonego kodu są zgodne. Rozliczenie manifestu wejścia napraw i końcowego drzewa potwierdza **23 pliki objęte pakietem naprawczym**: 12 zmienionych względem jego manifestu i 11 ścieżek, które dopiero weszły do listy zmian. Te ostatnie obejmują również wcześniej istniejące, czyste pliki `ApiError.ts` i `BrowserAuthenticationFixture.cs`; nie są jedenastoma nowo utworzonymi plikami.

Podstawa oceny: AGENTS.md, XKSEF_CONTEXT, analiza i zaakceptowany plan etapu 6, raport implementacji 6A, pierwotny niezależny audyt i raport napraw; odpowiednie kontrakty 3D/3E/3F/OPT1 w SalesInvoiceImplementationPlan, C1_AUTHORIZATION_MAINTENANCE oraz odbiór, konfiguracja VAT i reaudyt etapu 5. Pierwszeństwo zachowują aktualne decyzje właściciela, A1–A6 i PLAN-R01–R05. Nie przywracano interpretacji prawa, nie rozwijano WPF ani integracji 6B.

Przejrzano implementację, rzeczywiste użycia wspólnego ApiClient/interceptora, kontrakty błędów, transakcje, trwałe testy i surowe wyniki. Oprócz ponowienia testów wykonawcy przygotowano **własny pomocnik C# z rzeczywistym TestServer/SQL** oraz **własne scenariusze przeglądarkowe**. Pomocnik korzysta przez refleksję z istniejącego fixture uwierzytelniania; produkcyjne kontrolery, serwisy, filtry cookie/CSRF/tenanta i SQL pozostają rzeczywiste. Bariery oraz awarie wstrzykiwane są wyłącznie interceptorami testowymi. Nie modyfikowano implementacji ani istniejących testów produktu.

Wszystkie zapisy SQL wykonano na syntetycznych, jawnie tworzonych `xKsef_Tests_<GUID>` na LocalDB. Odczyty `master/sys.databases` służyły identyfikacji zasobów. **Bazy roboczej nie otwierano.** API przeglądarkowe działało na loopback z osobnym keyringiem i syntetycznym JWT, bez warmup KSeF. Konfiguracja rzeczywistych prób sprawdzała ścieżkę/PID listenera i jego sesje SQL względem zadeklarowanej bazy testowej.

Dowody wejścia: [input.json](../artifacts/stage6a-reaudit/input.json), [skrypt przechwycenia](../artifacts/stage6a-reaudit/capture.cjs). Nowe wyniki są wyłącznie w **`artifacts/stage6a-reaudit/`**; dawnych prób nie uruchamiano z ich historycznymi ścieżkami zapisu.

## 2. Rozliczenie ustaleń pierwotnego audytu

| Ustalenie | Status reaudytu | Uzasadnienie |
|---|---|---|
| S6A-AUD-R01 | **Częściowo rozwiązane** | Transport, ucięte/niezgodne 2xx i identyczny retry naprawione; ogólny HTTP 5xx nadal pozostawia formularz edytowalny mimo możliwego COMMIT. S6A-REAUD-R01 |
| S6A-AUD-R02 | **Zamknięte** | Rzeczywiste 1205/1222 dla edycji/statusu przechodzą przez HTTP jako 409; DTO/ceny/RowVersion niezmienione, ponowienie skuteczne |
| S6A-AUD-R03 | **Częściowo rozwiązane** | Długie aliasy i wymienione proste kształty chronione; pierwszy alias z podzapytania SET może nadal przesłonić rzeczywisty cel. S6A-REAUD-R02 |
| S6A-AUD-R04 | **Zamknięte** | Wspólna ranga przed paginacją i zgodne sortowanie obu odczytów; granice pageSize=1, powtarzalny GTIN i literalne znaki potwierdzone |
| S6A-AUD-R05 | **Zamknięte** | Focus po Escape/Zamknij, create/edit/copy/uprawnienia, odmontowany opener, kontekst i oczekujące zapisy sprawdzone |
| S6A-AUD-R06 | **Zamknięte** | Stałe rzeczywiste rundy SQL, gwarancje transakcyjne i uporządkowanie zachowane; długie oczekiwanie, anulowanie, timeout i zwolnienie częściowych blokad potwierdzone |

### R01 — ocena przyczyny, poprawki i pozostałego zakresu

W pierwotnym błędzie formularz rozpoznawał wyłącznie status 0. Poprawka zasadnie oddziela `mutationOutcomeUnknown` od samego statusu: preflight CSRF jest przed zakresem mutacji; utrata jej transportu oraz nieczytelne/nieoczekiwane 2xx otrzymują flagę. ProductClient dodaje ją do błędu kontraktu sukcesu. Create/copy zachowują głęboką kopię wejścia, GUID i wersję źródła, blokują pola/reload i pozwalają jawnie ponowić identyczne żądanie.

Potwierdzenia: odzyskane 27 nowych testów klientów i sześć rzeczywistych scenariuszy wykonawcy, świeże **959/959 React**, **23/23** trwałe Playwright napraw, bezpiecznie skopiowane **B01–B06 6/6**, własne U03/U04 i próby kontekstu. B01 po poprawce faktycznie wyłącza pole nazwy. B02 ponawia identyczny GUID i payload. Własny U03 najpierw unieważnia token potwierdzoną odmową CSRF, a następnie wykazuje, że awaria jego pobrania nie wysyła kolejnej mutacji i pozostawia formularz edytowalny. U04 potwierdza zablokowanie ponownego pobrania źródła zamrożonej kopii oraz brak samoczynnego retry.

ApiClient nie zawiera pętli ponawiającej mutacje. Po potwierdzonym błędzie CSRF usuwa token i pobiera następny dopiero przy jawnym żądaniu. Anulowanie/stary snapshot są sprawdzane przed klasyfikacją błędu; spóźniona odpowiedź nie zasila nowej sesji/firmy. Podczas trwającej mutacji Escape/Zamknij są zablokowane; zmiana kontekstu odmontowuje dialog i anuluje jego żądanie. Samo anulowanie transportu nie jest dowodem rollbacku SQL.

**Ograniczenie poprawki:** gałąź `!response.ok` tworzy ApiError bez flagi dla każdego statusu. Testy wykonawcy nazywają 500/502/503 „potwierdzonym odrzuceniem”, lecz sam status ani ogólne ProblemDetails tego nie gwarantują. Własne próby po rzeczywistym COMMIT wykazały pozostały przypadek opisany poniżej. Dlatego R01 nie jest zamknięte.

### R02 — ocena i niezależna weryfikacja

Lokalne przejście po `InnerException` w ProductsController rozpoznaje wyłącznie SqlException 1205/1222. Poprawnie obejmuje opakowania EF, pozostawia aktywne `RequestAborted` poza tym mapowaniem oraz nie zmienia globalnej strategii wykonania/retry. Nie ma nowego automatycznego ponowienia.

Ponowiono wszystkie cztery trwałe warianty HTTP z rzeczywistymi numerami obserwowanymi w SaveChangesFailed. Dodatkowo własne **I06 — cztery scenariusze** używają osobnej bariery i dwóch sesji SQL: zatrzymują SaveChanges przed UPDATE, zakładają rzeczywistą blokadę wiersza, obserwują oczekiwanie w DMV, a dla 1205 domykają cykl applock/wiersz przy przeciwnych DEADLOCK_PRIORITY. Dla 1222 ustawiono w testowej komendzie 2200 ms LOCK_TIMEOUT. Nie konstruowano SqlException ani triggera.

W każdym wariancie HTTP **409/ConcurrencyConflict**, pełne DTO oraz RowVersion przed/po identyczne, następne identyczne żądanie po zwolnieniu blokady **200**. Nieznany błąd zapisu nadal daje ogólne 500 bez ujawnienia treści i bez mutacji danych — trwały test również świeżo przeszedł. R06 uzupełnia dynamiczne sprawdzenie propagacji anulowania i wycofania transakcji; nie wymuszano osobnego wyścigu dokładnie równoczesnego anulowania i wyboru ofiary deadlocku.

Dowody: [świeże 51 .NET](../artifacts/stage6a-reaudit/test-results/targeted.trx), [własne I06](../artifacts/stage6a-reaudit/sql3/independent.json), [źródło pomocnika](../artifacts/stage6a-reaudit/probe/Program.cs). **Status: zamknięte w sprawdzonych ścieżkach**, bez deklaracji wyeliminowania wszystkich możliwych deadlocków.

### R03 — ocena przyczyny i granic poprawki

Usunięto zależność od długości aliasu; pomijane są komentarze/literały, rozpatrywane FROM/JOIN i granica `;`. Zabezpieczono bezpośrednio wskazane chronione nazwy przed reinterpretacją przez zagnieżdżony SELECT. Trwałe **28/28** przechodzi także świeżo: aliasy, kwalifikacja schematem, UPDATE/DELETE FROM, joiny, partie poleceń, wcześniejsze tabele autoryzacji i prawidłowe niezwiązane zapisy czytające chronioną tabelę. Dawne P08 jest pokryte naprawionym wariantem długiego aliasu.

Pozostał brak rozróżnienia zakresów aliasów: dla celu będącego aliasem algorytm bierze pierwsze tekstowe dopasowanie, również z podzapytania SET. Własne I03 zmieniło cenę 12.12345678 → 99 bez zmiany RowVersion, a I07 zmieniło rolę w **UserTenants Admin → User** bez wymaganej bramki. Dodatkowo ten sam mechanizm odrzuca poprawny kształt niezwiązanego UPDATE, gdy alias TaxEntities nazywa się Products. Szczegóły w S6A-REAUD-R02.

Zakres to ochrona przed przypadkowym użyciem statycznego raw/zbiorczego DML wewnątrz aplikacji. Nie badano dowolnego dynamicznego SQL i nie wymagamy pełnego parsera T-SQL. Nie wykazano zdalnej ścieżki ataku; kontroler nie przyjmuje SQL. **OPT1-AUD-R01 dotyczy innego interceptora odczytów i pozostaje otwarte.** R03 jest częściowo rozwiązane.

### R04 — ocena i testy

`ProductRepository.Sort` ustala rangę 0 dla dokładnego Code/GTIN, 1 dla prefiksu nazwy/kodu/GTIN, 2 dla pozostałego Contains. Ranga rośnie niezależnie od kierunku sortowania; dopiero potem stosowane są wybrane name/code/kind, kierunek oraz SQL Id jako remis. Ta sama funkcja działa przy wyborze ID i ponownym odczycie agregatów. Rangowanie tłumaczy się na SQL przed OFFSET/TOP.

Sześć trwałych wariantów SQL świeżo potwierdziło wszystkie sortowania/kierunki, powtarzalne dokładne GTIN, remisy, obcego tenanta, całą stronę oraz każdą granicę pageSize=1. Własne rzeczywiste **V02** użyło terminu zawierającego jednocześnie `_`, `[` i `%`, dokładnego kodu/GTIN, prefiksu i dopasowania wewnętrznego. Pełna lista i cztery osobne strony po jednym wyniku miały ten sam poprawny porządek; znaki potraktowano literalnie.

Nie zmieniono kolacji indeksu Code ani globalnej kolacji bazy; zapytania nadal filtrują TenantId. Przegląd kodu i zachowane wcześniejsze próby Unicode/case/accent potwierdzają zachowanie dotychczasowych zasad; nie wymuszano w tej sesji nowej macierzy wszystkich kolacji SQL Server. **Status: zamknięte.** Dowód: [V02 i rzeczywiste V01](../artifacts/stage6a-reaudit/real3.json), [TRX](../artifacts/stage6a-reaudit/test-results/targeted.trx).

### R05 — focus, kontekst i operacje oczekujące

Hook `useProductDialog` zapisuje opener i snapshot tenanta/sesji; cleanup dla aktualnego kontekstu zamyka natywny dialog i przywraca focus, jeśli opener nadal istnieje. Po zmianie kontekstu nie wywołuje starego close/focus. Hook jest użyty przez formularz produktu i panel uprawnień.

Świeże trwałe **23/23** obejmują Escape i przycisk Zamknij dla create/edit/copy/uprawnień, odłączony opener, zmianę firmy, wygaśnięcie sesji, opóźnioną odpowiedź i blokowanie zamknięcia w trakcie zapisu. Własne U02 dla wszystkich czterech dialogów potwierdziły powrót fokusu także po użyciu Shift+Tab/Tab i anulowaniu niezapisanych danych. B03 przechodzi. U04 sprawdziło Escape po przejściu do zamrożonego retry kopii, bez dodatkowego zapisu.

Własne U05 zostały dodatkowo wykonane z **faktycznie zatrzymaną mutacją**: PUT edycji, POST kopii i PUT uprawnienia. Potwierdzono stan busy, blokadę zamknięcia/Escape, usunięcie dialogu po wygaśnięciu sesji i odrzucenie późnej odpowiedzi. Wyniki: edycja/kopia **2/2** w pending2 oraz uprawnienia **1/1** po poprawie selektora pomocnika. Początkowe próby samego otwartego dialogu nie zastępują tych trzech sprawdzeń.

Dowody: [23 trwałe](../artifacts/stage6a-reaudit/product-browser.json), [własne anulowanie/CSRF/retry](../artifacts/stage6a-reaudit/browser3.json), [oczekujące edit/copy](../artifacts/stage6a-reaudit/pending2.json), [oczekujące uprawnienia](../artifacts/stage6a-reaudit/pending-permissions.json), [B01–B06](../artifacts/stage6a-reaudit/old-browser2.json). **Status: zamknięte.** Nie jest to naprawa dawnych problemów WPF.

## 3. Pozostałe nieprawidłowości

### S6A-REAUD-R01 — Medium: ogólne HTTP 5xx nie potwierdza odrzucenia create/copy

**Lokalizacje:** `xKsef.Web/src/platform/api/ApiClient.ts:119,139`, `src/features/products/ProductsPage.tsx:36`; `xKesf.Application/Products/ProductService.cs:15`, `xKsef.Infrastructure/Products/ProductRepository.cs:112`.

**Wymaganie:** plan §7.4 i pierwotne R01 — zachować ten sam GUID i zamrożony payload po utracie wiarygodnego wyniku tworzenia. Nie wystarczy poprawnie rozpoznać tylko uszkodzonego sukcesu 2xx.

**Reprodukcja rzeczywistego HTTP 500 — I01, osobno create i copy:**

1. Rzeczywisty POST przechodzi cookie/CSRF/filtr tenanta, ProductService i ProductRepository.
2. Repozytorium wykonuje SaveChanges, ponowną autoryzację i **rzeczywisty COMMIT**. Testowy DbTransactionInterceptor odnotowuje TransactionCommitted dla tego konkretnego kontekstu.
3. ProductService wykonuje swoją końcową, dodatkową kontrolę praw już po powrocie z repozytorium. Dopiero jej zapytanie do UserTenants zastąpiono testowym SQL `THROW 51071`. To wstrzyknięta awaria SQL po COMMIT, bez zmiany kodu produktu.
4. Rzeczywisty pipeline zwraca **500**, ogólne ProblemDetails z traceId. Niezależny odczyt potwierdza istnienie produktu i pełną cenę. Identyczny POST po wyłączeniu awarii daje **200, Replayed=true**.

Dowód: [I01 create/copy](../artifacts/stage6a-reaudit/sql2/independent.json), [create](../artifacts/stage6a-reaudit/sql2/postcommit-create.json), [copy](../artifacts/stage6a-reaudit/sql2/postcommit-copy.json). Nie jest to twierdzenie o awarii naturalnie występującej w tej sesji; fault injection wykazuje rzeczywistą ścieżkę odpowiedzi po zatwierdzonym zapisie. Ogólny kontrakt 500 nie odróżnia jej od awarii przed zapisem.

**Reprodukcja UI — V01, sześć wariantów create/copy × 500/502/503:** Playwright przepuszcza POST do rzeczywistego API, potwierdza jego 201, a następnie przekazuje ogólny 5xx. GET potwierdza COMMIT. Pole nazwy pozostaje aktywne, brak „Ponów zapis”. Po wpisaniu innej nazwy formularz wysyła **ten sam GUID ze zmienionym payloadem**; rzeczywisty backend odpowiada **409 OperationPayloadConflict**. Wszystkie sześć końcowych prób dochodzi do tej samej asercji produktu, bez błędów pomocnika.

Dowody: [zdekodowane dowody V01](../artifacts/stage6a-reaudit/real-proofs.json), [maszynowy wynik 1 pass/6 failures](../artifacts/stage6a-reaudit/real3.json), trace i screenshoty w `real-results3/`; dodatkowo sześć U01 z mockowanym transportem w [browser2.json](../artifacts/stage6a-reaudit/browser2.json).

**Ocena 500/502/503:** rzeczywisty post-COMMIT 500 został wykazany bez zastępowania odpowiedzi HTTP. Dla 502/503 sprawdzono kontrolowaną utratę wiarygodnej odpowiedzi na granicy transportu po rzeczywistym zapisie; nie twierdzimy, że sam obecny kontroler naturalnie emituje oba te statusy po COMMIT. Z kolei konkretne 503 `ReferenceCatalogNotPublished` w obecnej ścieżce jest generowane przed zapisem i może być rozpoznanym odrzuceniem. Nie zalecamy klasyfikacji wszystkich 5xx jednakowo. Brakuje uzasadnienia traktowania **dowolnego** ogólnego 500/502/503 jako dowodu braku skutku.

**Skutek:** utrata pierwotnej próby w UI i brak poprawnego wznowienia po edycji; po zamknięciu i nowym create bez indeksu możliwy kolejny produkt. W próbach potwierdzono pierwszy COMMIT i konflikt zmienionego payloadu; nie deklarujemy utworzenia dwóch produktów w jednym scenariuszu. Backendowa idempotencja działa.

**Zalecenie:** rozróżniać wiarygodnie potwierdzone odrzucenia od ogólnego nieustalonego wyniku mutacji, na podstawie rzeczywistego kontraktu i etapu wykonania. Zachować pierwotne dane create/copy i jawne identyczne ponowienie, również dla wykazanej ścieżki post-COMMIT 500. Dodać trwały test tego przypadku oraz poprawić testowe założenie, że sam status 5xx oznacza odrzucenie. Zachować brak automatycznego retry i dotychczasową autoryzację. Nie jest wymagane usuwanie kontroli praw ani zmiana architektury.

### S6A-REAUD-R02 — Low: rozstrzyganie aliasu z niewłaściwego zakresu SQL

**Lokalizacja:** `xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs:24–36`.

**Wymaganie:** ochrona agregatu/ceny i wcześniej chronionych encji dla obsługiwanych statycznych kształtów DML; rozpoznanie rzeczywistego celu, bez zależności od długości aliasu i bez nieuzasadnionego odrzucania niezwiązanego zapisu.

**Rzeczywista reprodukcja I03**, zwykły AppDbContext, bez chronionej transakcji:

```sql
UPDATE catalogPrice
SET Amount=(SELECT TOP(1) CONVERT(decimal(22,8),99)
            FROM TaxEntities AS catalogPrice)
FROM ProductPrices AS catalogPrice
WHERE catalogPrice.TenantId=@tenant
  AND catalogPrice.ProductId=@product
  AND catalogPrice.Currency=N'PLN';
```

Pierwsze tekstowe FROM/JOIN wiążące `catalogPrice` wskazuje TaxEntities w podzapytaniu. Interceptor przestaje uważać cel za chroniony. SQL Server poprawnie wiąże zewnętrzny cel z ProductPrices. Cena zmienia się z **12.12345678 na 99.00000000**, a **RowVersion produktu pozostaje identyczna**.

Własne **I07** powtarza ten sam wzorzec dla wcześniej chronionego UserTenants: zewnętrzne `UPDATE membershipTarget`, scalar SELECT stałej `N'User'` z TaxEntities o lokalnie takim samym aliasie. Rzeczywista rola **Admin → User**, bez bramki X. Przywrócono ją wyłącznie przez istniejący helper utrzymaniowy na własnej bazie, pod właściwym protokołem. Oddzielny kontrprzykład `UPDATE Products SET Name=Products.Name FROM TaxEntities AS Products WHERE 1=0` jest odrzucany z powodu nazwy aliasu, mimo że jego docelową tabelą jest TaxEntities.

Dowody: [I03](../artifacts/stage6a-reaudit/sql2/independent.json), [I07](../artifacts/stage6a-reaudit/sql4/independent.json), [źródło](../artifacts/stage6a-reaudit/probe/Program.cs). Przykłady są statycznym SQL, bez EXEC, konstruowania zapytań dynamicznych lub żądania pełnego parsera języka.

**Skutek i klasa:** nadal możliwe przypadkowe obejście ochrony ceny/wersji i wcześniejszej ochrony autoryzacji przez kod aplikacyjny oraz fałszywa odmowa dla niepowiązanego celu. To luka wewnętrznego guardu, którego dokumentowanym zadaniem nie jest ochrona przed dowolnym kodem posiadającym dostęp do natywnego SQL. Obecne endpointy nie przyjmują SQL, a bieżące repozytorium nie używa pokazanej komendy. **Low**, bez dowodu zdalnej eskalacji lub nowej regresji wcześniej akceptowanych endpointów. Nie zakładamy, że wariant był wcześniej bezpieczny — wcześniejszy guard również miał ograniczenia aliasów.

**Zalecenie:** rozstrzygać cel i powiązania aliasów w odpowiednim zewnętrznym zakresie obsługiwanego DML. Przetestować scalar subquery przed FROM, aliasy przesłaniające nazwę i odwrotny przypadek niepowiązanej tabeli z aliasem równym nazwie chronionej. Dla niewspieranego kształtu jasno określić zachowanie ograniczonego guardu; nie wykonywać niechronionego zapisu na podstawie aliasu znalezionego w innym zakresie. Nie rozszerzać tej naprawy na pełny parser ani automatyczne zamknięcie OPT1-AUD-R01.

## 4. R06 — protokół odczytu, wydajność i timeout

### Protokół i współbieżność

Przejście z osobnych RPC do jednego batcha zachowuje zasoby **per produkt**, tryb **Shared**, właściciela **Transaction**, parametryzowane zasoby i uporządkowanie `Distinct().OrderBy(Guid.ToString("N"), Ordinal)`. JSON zachowuje tę kolejność; tabela ordinali i WHILE pobierają identyfikatory kolejno. Limit 100 jest weryfikowany przed batchowaniem. Dane/ceny są pobierane dopiero po uzyskaniu całej paczki.

Bramka autoryzacji jest pozyskana i zweryfikowana na rzeczywistym połączeniu/transakcji. Nie dodano globalnego zasobu ani X całego tenanta, cache praw, zmiany izolacji lub pominięcia ponownej autoryzacji. Lista/szczegóły kończą transakcję dopiero po odczycie i kontroli praw. Write/copy zachowują kolejność autoryzacja → publikacja → uporządkowane produkty Exclusive; odczyt listy nie potrzebuje publikacji. Nie przestawiono istniejących poziomów faktur, nagłówków, serii i liczników.

Świeżo ponowione 18 testów ProductReadProtocolTests obejmuje zgodny korzeń/ceny/RowVersion dla listy i szczegółów, niezależny zapis produktu spoza strony, oczekiwanie cofnięcia prawa/członkostwa/aktywności tenanta aż do faktycznego COMMIT oraz odmowę następnego odczytu, awarię odczytu, częściowe pozyskanie i anulowanie. Bariery i DMV sprawdzają rzeczywistą konkurencję; nie zastępuje jej samo opóźnienie czasowe.

Własne **I04**: druga blokada niedostępna, pierwsza już Shared; po około **10115 ms** kontrolowany ProductVersionConflict, brak bieżącej transakcji i **0 APPLICATION locks** obserwowanych na zachowanym otwartym połączeniu czytającego. Własne **I05**: pięć produktów, cztery blokujące sesje; trzy kolejne oczekiwania po 8,1 s, następnie dalsze 7 s i anulowanie. Po **31,439 s** obserwowano sześć APPLICATION locks (autoryzacja, uzyskane produkty i oczekiwanie); po anulowaniu **35,6 ms**, OperationCanceledException, brak transakcji, **0** pozostałych APPLICATION locks. Nie utożsamiamy wszystkich sześciu rekordów DMV z uzyskanymi Shared; wynik obejmował też oczekujące żądanie.

Dowody: [I04/I05](../artifacts/stage6a-reaudit/sql2/independent.json), [trwała macierz](../artifacts/stage6a-reaudit/test-results/targeted.trx). Cała lista nie jest nowym globalnym snapshotem COUNT i członkostwa strony; gwarancja badana tutaj dotyczy spójnych agregatów pod blokadami wybranych ID, zgodnie z dotychczasowym protokołem.

### Niezależnie powtórzone pomiary

Nowa baza **100000 produktów z ceną PLN oraz drugi tenant 100 produktów**. Ten sam przejrzany pomocnik pomiarowy skopiowano do katalogu reaudytu i zwiększono próbki z 3 do **5 na wariant**. Osobno wykonano repozytorium ze stubem, repozytorium z rzeczywistym TenantPermissionService i ProductService. Łącznie **90 pomiarów**, bez wliczania ich do liczby testów regresji.

SqlConnection.StatisticsEnabled; połączenie otwarte przed resetem statystyk; `RetrieveStatistics()` po zakończeniu ListAsync, czyli po COMMIT. To obejmuje natywne APPLOCK_MODE/sp_getapplock i BEGIN/COMMIT, a nie tylko komendy EF. Sprawdzano liczbę rekordów i tenantowe total. Nie mierzono osobno otwierania połączenia ani middleware HTTP.

| Zakres | Tenant | Rundy dla 1 / 50 / 100 | Mediana ms dla 1 / 50 / 100 |
|---|---|---:|---:|
| Repozytorium, stub | 100000 | **8 / 8 / 8** | 9,48 / 12,32 / 18,47 |
| Repozytorium, rzeczywiste prawa | 100000 | **24 / 24 / 24** | 16,28 / 18,42 / 20,41 |
| ProductService, rzeczywiste prawa | 100000 | **36 / 36 / 36** | 41,25 / 24,74 / 26,96 |
| Repozytorium, stub | 100 | **8 / 8 / 8** | 5,24 / 11,11 / 13,32 |
| Repozytorium, rzeczywiste prawa | 100 | **24 / 24 / 24** | 7,96 / 10,87 / 13,04 |
| ProductService, rzeczywiste prawa | 100 | **36 / 36 / 36** | 14,51 / 20,38 / 21,02 |

Każda z pięciu próbek grupy miała tę samą oczekiwaną liczbę rund. Trwały test wymusza **≤8 / ≤24**, równość dla 1/50/100 i obu tenantów. Budżet **36** ProductService jest tu i u wykonawcy zmierzony; nie ma osobnego trwałego testu jego budżetu. Nie utożsamiamy go z kosztem pełnego HTTP, który zawiera również sesję, CSRF przy mutacjach, filtr tenantowy i serializację.

Dowody: [zestawienie](../artifacts/stage6a-reaudit/performance/summary.json), [60 próbek repozytorium](../artifacts/stage6a-reaudit/performance/audit.json), [30 ProductService](../artifacts/stage6a-reaudit/performance/application.json), [pomocnik](../artifacts/stage6a-reaudit/perf/Program.cs).

Zachowane wyniki wykonawcy przed/po mają kompletne 36-elementowe zestawy, wspólną nazwę bazy i tę samą metodę statystyk. Ich liczby przed **8/106/206** i **24/122/222** odpowiadają także przeglądowi dawnego kodu oraz pierwotnemu audytowi. Nie odtwarzano starej implementacji przez podmienianie bieżących plików. Historycznego benchmarku „przed” nie wykonano więc ponownie; jego wiarygodność opiera się na zachowanych danych, źródłach i zgodności z dawnym protokołem.

Wzrost niektórych median strony 1 u wykonawcy (np. 68,553 → 169,765 ms ze stubem dużego tenanta) jest rzeczywiście w danych i nie wolno go pomijać. Trzy próbki, pierwsze uruchomienia EF/JIT i LocalDB nie dowodzą trwałej regresji czasu. Nowy pomiar strony 1 ze stubem ma medianę 9,48 ms przy tych samych ośmiu rundach; również on nie wyznacza SLA. Nie ma podstaw żądać poprawy każdego pojedynczego odczytu kosztem gwarancji blokad. Potwierdzone osiągnięcie to usunięcie liniowego kosztu **rund komunikacji**. Brak benchmarku zdalnego SQL/realistycznego RTT i pełnego obciążenia nadal jest ograniczeniem.

### CommandTimeout 30 + 10 × liczba ID

Wartość komendy wynosi **40–1030 s** dla niepustej paczki 1–100 ID; sam batch nadal ma **10000 ms na pojedynczy sp_getapplock** i przerywa przy pierwszym ujemnym wyniku. Nie oznacza to oczekiwania 1030 s na jedną blokadę. W skrajnym harmonogramie wiele kolejnych, skutecznych oczekiwań może zsumować się do około 1000 s. Poprzednia pętla również dopuszczała dziesięć sekund osobno dla każdego produktu; narzucenie 30 s łącznie zmieniałoby ten kontrakt.

Ponowiony trwały test czterech oczekiwań po osiem sekund przekracza domyślne 30 s i kończy się sukcesem, bez zmiany danych. Własny I05 sprawdza skuteczne anulowanie po ponad 30 s oraz zwolnienie częściowych blokad. I04 potwierdza oddzielny timeout pojedynczego zasobu i rollback. Nie wykonano siedemnastominutowego maksymalnego oczekiwania ani testu wyczerpania puli połączeń; nie uznano ich za odbyte.

Dłuższy dopuszczalny czas zajmuje żądanie, połączenie z puli, sesję i transakcję SQL oraz już uzyskane applocki; S autoryzacji opóźnia skuteczną rewokację. Async nie usuwa tego kosztu, choć nie wymaga zablokowanego wątku przez cały czas. Nie jest to nowa gwarancja przepustowości. Wykazane zachowanie odpowiada wcześniejszej semantyce wielu oczekiwań, a sprawne anulowanie ogranicza koszt po rezygnacji klienta. **Nie potwierdzono naruszenia wymagania wynikającego z samej wartości timeoutu.** Ewentualny łączny deadline byłby osobną świadomą zmianą kontraktu; nie narzucamy go w tym reaudytcie.

## 5. Regresja, inwentarz +107 i wpływ na wcześniejsze etapy

| Zestaw | 6A przed naprawami | Potwierdzony wynik wykonawcy | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4575 | **4626/4626** | +51 |
| GUS offline | 13 | **13/13** | 0 |
| React | 932 | **959/959** | +27 |
| Standardowy Playwright | 299 | **322/322** | +23 |
| Rzeczywiste React–API–SQL | 5 | **11/11** | +6 |
| **Razem** | **5824** | **5931/5931** | **+107** |

Odczytano pełne UnitTestResult/Counters TRX, rekordy assertionResults Vitest, statusy i próby Playwright oraz błędy runnera. Wyniki końcowe są kompletne, bez failed/skipped/flaky i niedokończonych prób. Zgodność 48 hashy obejmuje zmieniony kod i testy; pozostałe śledzone źródła są identyfikowane przez niezmieniony HEAD i zabezpieczony pełny status. Dlatego wykorzystano odzyskane kompletne wyniki bez powtarzania kosztownego całego .NET/Playwright. Niezależna weryfikacja nie opiera się jednak wyłącznie na tych wynikach.

Inwentarz nowych przypadków:

| Pliki/grupy | Liczba |
|---|---:|
| ProductDmlGuardTests | 28 |
| ProductSqlConflictTests: cztery 1205/1222 + jeden nieznany błąd | 5 |
| ProductReadProtocolTests: budżet 1, ranking 6, spójność 2, rewokacje 6, anulowanie 1, awaria 1, długie oczekiwanie 1 | 18 |
| ApiMutationOutcome / ProductMutationOutcome | 16 +11 |
| products-audit-fixes.spec.ts | 23 |
| products-retry-real.spec.ts | 6 |
| **Razem** | **107** |

Porównanie wcześniejszych i końcowych rekordów nie wykazało usuniętych przypadków. Nie deduplikowano parametryzacji po samym skróconym displayName: xUnit skraca długie argumenty SQL, a istniejący theory rachunków bankowych współdzieli testId dla wielu danych. Wszystkie **4626 executionId są odrębne**. Trzy istniejące kolizje tekstowych nazw Vitest dotyczą różnych wektorów testowych; świeży wynik także zawiera 959 wykonań. Żaden z tych szczegółów nie jest dopisanym zaliczeniem ani dodatkowym testem poza powyższymi licznikami.

Dowody: [pełne rozliczenie i nazwy](../artifacts/stage6a-reaudit/regression-recovery.json), [podsumowanie](../artifacts/stage6a-reaudit/recovery-summary-final.json), [skrypt odczytu](../artifacts/stage6a-reaudit/recovery.cjs). Raport wykonawcy nie jest jedyną podstawą tych liczb.

Świeżo wykonane powtórzenia i własne próby, **niedoliczane do baseline**:

| Grupa | Wynik i znaczenie |
|---|---|
| Trwałe nowe backendowe | **51/51**, rzeczywisty SQL/HTTP, bez pominięć |
| Cały React | **959/959**, także wcześniejsi konsumenci ApiClient |
| Trwałe Playwright napraw | **23/23** |
| Bezpieczna kopia dawnych B01–B06 | **6/6** |
| Własne HTTP/SQL I06 | **4/4** kontrolowane konflikty/rollback/retry |
| Własne I04/I05 | **2/2** timeout/anulowanie i cleanup |
| Własne I01 create/copy, I03, I07 | Cztery zakończone reprodukcje: post-COMMIT 500 i luki aliasów. `PASS` pomocnika oznacza uzyskanie opisanego dowodu, nie brak usterki produktu |
| Własne U02–U05 | **9 pozytywnych scenariuszy** po rozdzieleniu właściwych końcowych wykonań; pending edit/copy 2/2 i permissions 1/1 |
| Własne U01 | **6 failures produktu** — edytowalność po ogólnym 5xx |
| Własne V01/V02 rzeczywiste | **1 pass /6 failures produktu**, bez skipped/flaky w końcowym real3; sześć V01 potwierdza S6A-REAUD-R01 |
| Pomiary SQL | 90 próbek, odrębne od testów |

Zmiana współdzielonego ApiClient pozostawia dotychczasowe statusy, komunikaty, walidację, onUnauthorized/onTenantForbidden i brak retry; dodaje opcjonalną flagę, domyślnie false. Świeże wszystkie testy React i zachowane zgodne rzeczywiste cztery scenariusze VAT/faktur nie wykazały regresji wcześniejszych przepływów. Nie powtarzano tych czterech rzeczywistych scenariuszy drugi raz — użyto kompletnych zgodnych wyników końcowych wykonawcy.

Zmiana wspólnego AuthorizationWriteInterceptor nie osłabiła sprawdzonych zwykłych zapisów EF; regresja C1/OPT1 i wcześniejszych etapów w pełnym .NET pozostaje zielona. Pokazano natomiast nadal niepełną ochronę szczególnych raw DML, także UserTenants. Nie jest to dowód, że wcześniejsze endpointy utraciły swoje gwarancje; wymaga poprawki guardu i nie pozwala zamknąć R03 ogólną deklaracją. Nie zmieniono finansów, hashy operacji, historii/snapshotów, referencji VAT ani mechanizmów poświadczeń. Historyczne formalne odbiory nie są automatycznie cofane ani rozszerzane.

WPF zachowano poza obowiązkową regresją dokładnie według namespace. 4B-B pozostaje Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte w swoich dotychczasowych warunkach.

## 6. EF, kompilacje, diagnostyka i licencje

- **Build rozwiązania:** sukces, potwierdzony kod wyjścia **0**, 0 błędów. Końcowy przebieg: 12 ostrzeżeń; wcześniejszy 16 obejmował także ponownie kompilowane istniejące ostrzeżenia CA1416. Są też zastane NU1510/NU1902/NU1903. Nie aktualizowano pakietów ani nie deklarujemy bezpieczeństwa wszystkich zależności. [Log](../artifacts/stage6a-reaudit/solution-build-verified.log), [exit code](../artifacts/stage6a-reaudit/build-exit.json).
- **TypeScript i Vite:** poprawne; zastane ostrzeżenie rozmiaru chunku. [Log](../artifacts/stage6a-reaudit/web-build.log).
- **EF:** has-pending-model-changes — brak zmian modelu względem migracji. Stosowano istniejące migracje wyłącznie przy tworzeniu własnych baz testowych. Historyczne pliki migracji i snapshot mają niezmienione hashe względem wejścia. Nie powtarzano dawnego Up/Down/Up, ponieważ nie zmieniły się jego źródła ani dowody. [Log EF](../artifacts/stage6a-reaudit/ef-model.log).
- **Diagnostyka:** 3 pliki, **0 findings**. **Licencje:** 93 zależności lockfile /16 runtime, bez zmiany zależności. [Diagnostyka](../artifacts/stage6a-reaudit/diagnostics.log), [licencje](../artifacts/stage6a-reaudit/licenses.log).
- **git diff --check:** kod 0; wyłącznie informacyjne ostrzeżenia przyszłej normalizacji LF/CRLF. Kontrolę końcową zapisuje final-verification. Nie zmieniano notices w celu dopasowania wyniku.

Przykładowe polecenia: `dotnet test ... --no-build --no-restore --filter <nowe klasy i warianty HTTP> --results-directory artifacts/stage6a-reaudit/test-results`; `node xKsef.Web/node_modules/@playwright/test/cli.js test --config artifacts/stage6a-reaudit/<config>`; `dotnet .../Probe.dll <nowy-katalog> [filtr-I06/I07]`. Zachowano pomocniki, konfiguracje, logi i wyniki umożliwiające odtworzenie prób na nowej izolowanej bazie; nie należy uruchamiać ich na bazie roboczej.

## 7. Zachowane dowody i pochodzenie obrazu

`screenshot-provenance.json` wykonawcy wskazuje stałą ścieżkę zapisu w B01. Źródło dawnego testu rzeczywiście zawiera tę ścieżkę. Aktualny `artifacts/audit6a/body-loss.png` ma SHA-256 **F4C82E6769607FB9997D4BE8FD1680432DC8A055B301DBD73DAAB68C1CF5C76C**, identyczny z zachowanym `resume/browser-results-2/.../test-failed-1.png`. Osobne `body-loss-after-fix.png` ma **DFA02329633F8EB5C499AE52EBA803134DA3660EEB0949ED1A7E39F0B626890E** — również zgodny z deklaracją.

Obejrzano pierwotny screenshot awarii; widać aktywne pole i dawny błąd odpowiedzi. Odczytano error-context z `Expected: disabled / Received: enabled`, JSON poprzednich prób i `committed-body-loss.json` z potwierdzonym GET po COMMIT. Otworzono archiwum trace wyłącznie do odczytu, sprawdzono wpisy i zapisy asercji. Te powiązane dowody wystarczają do niezależnego rozliczenia **pierwotnego** R01; nowe próby potwierdzają działanie poprawki dla uciętego 2xx i ujawniają inny pozostały wariant.

**Zastępczy PNG nie jest odzyskanym pierwotnym plikiem pomocniczym bajt w bajt.** Jego utraconych bajtów ani pełnej historii operacji filesystem nie da się odtworzyć z obecnego drzewa. Okoliczności opisane przez wykonawcę są spójne ze stałą ścieżką testu, zachowanymi obrazami i hashami; nie przedstawiam tego jako niezależnego zapisu każdej dawnej operacji.

Wszystkie nowe wywołania dawnych prób korzystały z kopii po sprawdzeniu i zmianie ścieżki screenshotu na katalog reaudytu. Zabezpieczone **322/322 historyczne artefakty** mają niezmienione hashe od początku tej sesji. Dowody: [proweniencja i hashe](../artifacts/stage6a-reaudit/regression-recovery.json), [odczyt trace](../artifacts/stage6a-reaudit/historical-trace-inspection.json), [kontrola końcowa](../artifacts/stage6a-reaudit/final-verification.json).

## 8. Przebiegi techniczne i jawne ograniczenia

Nie zaliczano następujących prób technicznych jako pozytywnych wyników produktu:

- Początkowy Node capture otrzymał sandbox `spawnSync git EPERM`; powtórzenie z dostępem do lokalnych procesów przeszło. LocalDB/przeglądarki uruchamiano z wymaganym dostępem, nadal wyłącznie na własnych bazach. Nie było odrzucenia automatycznej oceny uprawnień.
- Pierwszy własny C# probe podał przez refleksję złą liczbę argumentów metody z parametrem opcjonalnym; poprawiono pomocnik, bazę fixture usunięto. Końcowe sql2/sql3/sql4 mają kompletne wyniki.
- Pierwszy config przeglądarki wymagał deklaracji ESM w odrębnym katalogu. Początkowa asercja własnego Shift+Tab błędnie zakładała focus zawsze na potomku dialogu, pomijając natywny przystanek przeglądarki; nie uznano tego za nowe ustalenie. Sprawdzono później powrót po Tab i wymagane Escape/focus. Pierwszy test CSRF nie uwzględniał tokenu już pobranego przez odtwarzanie sesji; końcowy U03 jawnie go unieważnia przed awarią preflight.
- Pierwsza kopia B01–B06 została odczytana domyślnym kodowaniem PowerShell, co uszkodziło polskie napisy w selektorach (1/6). Kopię odtworzono z UTF-8; końcowe **6/6**. Oryginał nie został zmieniony.
- Pierwszy real V01 nie obsługiwał odpowiedzi 409 w handlerze pomocnika po celowej zmianie payloadu. Restart workerów ponawiał beforeAll i osiągnął rzeczywisty limit rejestracji 429; real2 zatrzymał się na tym samym limicie. Nie osłabiano limitera. Zrestartowano wyłącznie własne API i współdzielono jedną syntetyczną sesję między workerami; końcowy **real3: 1/7**, z sześcioma czystymi failures właściwej asercji produktu i bez pominięć. Próba zatrzymania poprzedniego runnera nie znalazła go, bo już się zakończył; nie zatrzymano nieznanego procesu.
- Jeden własny runner nie wystartował z powodu zajętego portu preview przez drugi własny zestaw. Po jego zakończeniu ponowiono próbę. W pending2 selektor dokładnej etykiety użytkownika nie pasował; edycja/kopia przeszły, permissions nie doszło do mutacji. Odrębne końcowe permissions **1/1** używa właściwego selecta i faktycznie oczekującego PUT.
- Pierwsze wywołanie build zostało przez powłokę zgłoszone z niezgodnym statusem mimo komunikatu sukcesu i 0 błędów. Ponowienie zapisujące bezpośrednio `$LASTEXITCODE` potwierdza **0**.

Logi pośrednie pozostają w nowym katalogu. Nie zmieniono istniejących asercji produktu dla uzyskania zielonego wyniku. Testy własne skorygowano tam, gdzie błędny był pomocnik; negatywne asercje potwierdzonych usterek pozostawiono negatywne.

Nie wykonywano live KSeF/GUS, ponownej całej regresji .NET/standardowego Playwright, nowego pełnego audytu wcześniejszych etapów, wdrożenia/backup-restore bazy roboczej ani testu produkcyjnej przepustowości. RCSI/MARS wcześniejszych protokołów pozostają rozliczone w zgodnej odzyskanej regresji; nie powtarzano całej macierzy dla każdej nowej próby. Nie badano wszystkich możliwych harmonogramów, dowolnego SQL i siedemnastominutowego maksimum oczekiwania. Niezweryfikowane obszary nie są uznane za spełnione na podstawie samego raportu wykonawcy.

## 9. Stan końcowy i zasoby

Jedyny nowy plik poza ignorowanymi artefaktami: **`docs/Stage6AIndependentReaudit20261217.md`**. Końcowo **19 zmienionych śledzonych +39 nieśledzonych =58**. HEAD, lokalne origin/master i staging niezmienione. Wszystkie **57/57 zastanych plików** i **48/48 zamrożonych źródeł** zachowano bajtowo. Nie zmieniano AGENTS, kontekstu, dawnych raportów, testów produktu, migracji ani implementacji.

Zweryfikowano deklarację sprzątania wykonawcy: pięć wskazanych przez niego baz nie występuje w odczytanym inwentarzu. Dwie wcześniejsze bazy audytowe `xKsef_Tests_342e0d6bccdb44969036e57dd686ad60` i `xKsef_Tests_ff8c324bdd934cb1a069fb11b83321d8` nadal istnieją. Pierwszy zapis inwentarza metadanych w tej sesji oraz stan końcowy zawierają te same **9 zastanych baz testowych**; pozostałych siedmiu nie przypisano arbitralnie do właściciela procesu i nie usuwano. Nie odzyskano pochodzenia nieprzypisanej bazy z przerwanego runnera wykonawcy.

Własne cztery bazy fixture C# zostały usunięte przez ich dispose; końcowa kontrola potwierdziła ich nieobecność. Usunięto dwie własne pozostające bazy: przeglądarkową `xKsef_Tests_85efcb4142cb432397d96fda535514ce` i pomiarową `xKsef_Tests_a485849270ac4df0ae5ebdcee7d011e0`. Łącznie **6/6 imiennie zapisanych własnych baz potwierdzono jako nieistniejące**. Zatrzymano własne API (pierwszy PID 10092 przy kontrolowanym restarcie, końcowy 23168 podczas cleanup), zwolniono preview i usunięto oba własne keyringi po kontroli bezwzględnych ścieżek TEMP. Nie usuwano niczego na podstawie samego prefiksu lub czasu utworzenia.

Dowody: [cleanup](../artifacts/stage6a-reaudit/cleanup.json), [pierwszy inwentarz baz](../artifacts/stage6a-reaudit/resources-databases.txt), [końcowy](../artifacts/stage6a-reaudit/resources-final-databases.txt), [stan i hashe po pracy](../artifacts/stage6a-reaudit/final-verification.json). Wszystkie nowe pomocniki i dowody zachowano do przeglądu.

**Następny krok należy do właściciela: decyzja o poprawkach S6A-REAUD-R01/R02, następnie ich odrębna niezależna weryfikacja. Nie rekomenduję obecnie formalnego odbioru 6A.** Ten reaudyt nie rozpoczyna napraw, odbioru ani 6B–6E.
