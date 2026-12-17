# Niezależny audyt pakietu 6A — 2026-12-16

## Rekomendacja

**6A wymaga poprawek przed formalnym odbiorem.** Potwierdzono **0 Critical, 0 High, 2 Medium i 4 Low**. Dwa ustalenia Medium dotyczą obsługi niepewnego wyniku tworzenia w React oraz mapowania rzeczywistego deadlocku zapisu. Pozostałe dotyczą ochrony wewnętrznych zapisów, kolejności wyszukiwania, fokusu i liczby komunikacji z SQL.

Zielona regresja **5824/5824** została potwierdzona na podstawie odzyskanych wyników dla zgodnych hashy implementacji oraz ponowionych pięciu rzeczywistych scenariuszy React–API–SQL. Nie obejmuje ona nowych prób audytowych wykazujących usterki. Formalny baseline właściciela pozostaje **5760/5760**. Niniejszy raport nie stanowi akceptacji 6A ani etapu 6.

Kod implementacyjny, istniejące testy produktu i historyczne dokumenty pozostały niezmienione. Nie rozpoczęto napraw ani 6B–6E, nie migrowano bazy roboczej, nie wykonano commita/push. Zatrzymano własne procesy pomocnicze i usunięto wyłącznie zasoby utworzone podczas wznowienia; artefakty i dwie zidentyfikowane bazy poprzedniego audytu zachowano.

## 1. Stan początkowy i źródła

- Gałąź `master`; HEAD i lokalne `origin/master`: **`e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`**. Odczyt `git ls-remote origin refs/heads/master` podczas tego audytu potwierdził ten sam stan gałęzi na serwerze. Nie wykonywano fetch ani zmiany referencji.
- Na wejściu **45 plików: 17 zmienionych śledzonych i 28 nieśledzonych**; staging pusty. W tym 41 plików manifestu implementacji i cztery dodatkowe pliki audytu: dwie konfiguracje `playwright.audit6a*.config.ts` oraz `tests/audit6a/probes.spec.ts` i `tests/audit6a-real/probes.spec.ts`.
- Wszystkie **41/41 SHA-256** z `artifacts/audit6a/input-manifest.json` zgadzały się z plikami na wejściu i po pracy. Zgodne są również **34/34** pliki z końcowego manifestu implementacji `artifacts/stage6a/frozen-source.json`. Zmiana `third-party-notices.txt` pozostaje zastanym oznaczeniem Git związanym z końcami linii, bez dodatkowej zmiany podczas audytu.
- Poprzedni audyt pozostawił katalog `artifacts/audit6a/`, pomocniczy projekt C#, JSON/TRX/logi, ślady Playwright oraz nazwy dwóch baz. Nie było kompletnego raportu w `docs`. Nie korzystano z historii rozmowy poprzedniej sesji.
- Zidentyfikowane pozostawione bazy: `xKsef_Tests_342e0d6bccdb44969036e57dd686ad60` i `xKsef_Tests_ff8c324bdd934cb1a069fb11b83321d8`. Ich istnienie potwierdzono odczytem `sys.databases`; nie były bazami roboczymi. Na portach 7183/4173 przed uruchomieniem własnego środowiska nie było listenerów. Zastany `api.pid` nie był podstawą do zatrzymywania procesu.

Podstawa oceny: AGENTS.md, [kontekst](XKSEF_CONTEXT.md), [analiza](Stage6ProductCatalogAnalysis.md), [zaakceptowany plan](Stage6ProductCatalogImplementationPlan.md), [raport implementacji](Stage6AImplementation20261215.md), odpowiednie wymagania kartoteki w SalesInvoiceFunctionalSpecification/SalesInvoiceImplementationPlan oraz Stage5Acceptance, VatConfigurationStage5, Stage5ReauditFixes i Stage5FinalReaudit. Starsze statusy sprzeczne z aktualizacjami właściciela potraktowano jako historię.

Dowody wejścia: [status](../artifacts/audit6a/resume/input-status.txt), [kontrola hashy i liczników](../artifacts/audit6a/resume/verification-before-report.json). Oceniono także pliki nieśledzone; samo `git diff` nie obejmuje większości implementacji 6A.

## 2. Metodyka i odtworzenie poprzedniego audytu

Przegląd objął model produktu/cen, DTO i normalizację, Application, repozytorium i wszystkie jego ścieżki, EF/model/nową migrację, guard/interceptor, transakcje/blokady, uprawnienia, kontroler i wspólnego klienta HTTP, React i panel uprawnień, nawigację oraz nowe i zmienione testy. Sprawdzono rzeczywiste użycie zmienionych elementów i granice zmian względem HEAD.

Odzyskane wyniki przyjęto po porównaniu źródeł z manifestami i odczycie wyników maszynowych, a nie na podstawie samego podsumowania implementacji. Nowe próby wykonano wyłącznie lokalnie, na syntetycznych danych w jawnie nazwanych bazach `xKsef_Tests_<GUID>`. API pracowało na loopback z wyłączonym warmup KSeF, osobnym DPAPI key ringiem i syntetycznym kluczem JWT. Konfiguracje rzeczywistych testów sprawdzały PID/ścieżkę listenera i jego wyłączne połączenie z deklarowaną bazą testową.

### Odzyskane wyniki

| Dowód poprzedniego audytu | Ocena i wykorzystanie |
|---|---|
| `audit6a-regression.trx`: 4562 zaliczone, 13 pominiętych | Nie uznano tego pojedynczego przebiegu za 4575 zaliczonych |
| `audit6a-gus-sql.trx`: 13/13 | Nazwy przypadków są dokładnie nazwami 13 pominiętych wcześniej GusQuotaSqlServerTests; porównanie zbiorów nie wykazało różnic. Unia daje 4575/4575, bez nierozstrzygniętego pominięcia |
| GUS offline `audit6a-gus.trx` | 13/13, osobny zestaw, odrębny od powyższych 13 testów SQL |
| React `react.json`, Playwright `playwright.json` | 932/932 i 299/299; Playwright: 0 skipped/unexpected/flaky |
| Build .NET, TypeScript/Vite, EF, licencje i diagnostyka | Zachowane logi potwierdzają powodzenie; EF: brak różnic modelu, licencje: 93 lockfile/16 runtime, diagnostyka: 0 findings |
| Pierwszy i ponowny pomocniczy C# probe: po 15/17 | P08 wskazywał rzeczywistą lukę raw DML; P11 wymagał naprawy samego testu. Pozostałe wyniki wykorzystano jako wskazówki i ponowiono zestaw |
| Browser probes 4/6, real probes 1/4 | Zachowane ślady wskazywały body loss, fokus i kolejność wyszukiwania. Poprzednia próba deadlocku zatrzymała się na błędnej konfiguracji SET pomocnika SQL; nie dowodziła błędu produktu |
| `deadlock-recheck.json` | Pusty plik, brak wyniku możliwego do uznania za dowód |

[Rozliczenie TRX i dokładne porównanie pominięć](../artifacts/audit6a/resume/regression-recovery.json). Zestaw .NET nie zawiera przypadków namespace `xKsef.Tests.Wpf.`. Zachowane WPF i jego nierozwiązane problemy pozostają poza obowiązkową regresją, zgodnie z decyzją właściciela.

### Czynności powtórzone i nowe

- Ponowiono pomocnicze 17 prób SQL, ponieważ dwa negatywne wyniki trzeba było rozdzielić na usterkę produktu i błąd testu. P11 poprawiono wyłącznie w kopii testu: EF opakowuje wstrzyknięty wyjątek w DbUpdateException. Końcowo P11 sprawdza niezmienność nazwy, wersji i wszystkich cen po wycofaniu komendy; przechodzi.
- Ponowiono sześć prób UI, ponieważ wymagane było potwierdzenie zachowanych ustaleń na bieżącym środowisku. Ponownie 4/6; te same dwie nieprawidłowości.
- Ponowiono rzeczywiste próby typów/CSRF/cache/literalnego wyszukiwania, priorytetu indeksu i utraconego body po potwierdzonym COMMIT. Pierwsza konfiguracja wznowienia nie podawała BrowserFrontend:Path; jej 1 failure/3 skipped odrzucono jako wynik technicznego uruchomienia. Po uzupełnieniu konfiguracji trzy istotne próby dały 1 pass/2 failures produktu.
- Próbę deadlocku opartą na triggerze odrzucono: trigger jest niezgodny z używanym przez EF `OUTPUT INSERTED`, więc nie tworzył żądanego deadlocku. Następnie przygotowano deterministyczną próbę z barierą DbCommandInterceptor przed rzeczywistym SaveChanges oraz dwiema sesjami SQL; wynik opisuje R02. Nie zmieniano modelu ani implementacji w celu przeprowadzenia próby.
- Wykonano dodatkowe E01–E03: whitespace Unicode i limity po trim, case/accent SQL, zwolnienie kodu, równoległe aktualizacje kodu, maksymalna cena 22/8 i ograniczenia bazy bez prechecku.
- Uzupełniono test migracji o trzy rzeczywiste agregaty w stanach Draft/Approved/Issued oraz porównanie liczników i SHA-256 44 dawnych tabel. Oddzielnie sprawdzono odmowę Down przy samych nadpisaniach uprawnień.
- Wykonano pomiar 100000 produktów z ceną PLN oraz 100 produktów drugiego tenanta, paginacji, głębokiej strony i wyszukiwania; odczytano również plany/IO reprezentatywnego dokładnego kodu.
- Ponowiono standardowe rzeczywiste scenariusze katalogu (1/1) i wcześniejszych faktur/VAT (4/4). Pełnych odzyskanych zestawów .NET/React/mock Playwright nie powtarzano bez zmiany ich źródeł.

## 3. Potwierdzone nieprawidłowości

| ID | Klasa | Problem |
|---|---|---|
| S6A-AUD-R01 | **Medium** | Nieczytelna odpowiedź po skutecznym create nie zamraża pierwotnej próby |
| S6A-AUD-R02 | **Medium** | Rzeczywisty deadlock SaveChanges wychodzi z kontrolera jako nieobsłużony wyjątek |
| S6A-AUD-R03 | **Low** | Dłuższy alias raw UPDATE omija ochronę produktu/ceny i wersji agregatu |
| S6A-AUD-R04 | **Low** | Dokładny indeks nie ma wymaganego pierwszeństwa przed prefiksem |
| S6A-AUD-R05 | **Low** | Escape zamyka formularz bez przywrócenia fokusu do przycisku otwierającego |
| S6A-AUD-R06 | **Low** | Odczyt strony 50 produktów wymaga 106 rund komunikacji z SQL |

### S6A-AUD-R01 — Medium: utracona treść odpowiedzi pozostawia edytowalną próbę create

**Lokalizacja:** `xKsef.Web/src/features/products/ProductsPage.tsx:35`, `:38`, `:45`; `ProductClient.ts:29`; `src/platform/api/ApiClient.ts:108`.

**Wymaganie:** plan §7.4/S06 — po utracie odpowiedzi ponowić identyczny GUID i zamrożony payload. Sposób utraty treści po COMMIT nie zmienia tego wymagania.

**Reprodukcja:**

1. Utworzyć produkt bez indeksu przez formularz.
2. Przepuścić POST do rzeczywistego API i potwierdzić jego 201; pomocnik Playwright używa `route.fetch()`.
3. Przekazać klientowi status 201 z uciętym JSON `{"current":`.
4. Niezależny GET potwierdza, że produkt został zapisany. UI pokazuje błąd, lecz pole nazwy pozostaje aktywne i nie pojawia się „Ponów zapis”.

`ApiClient.#decode` zgłasza w tej sytuacji ApiError **502**, a `ProductDialog.save` ustawia `pending` wyłącznie dla **status === 0**. Ta sama luka dotyczy błędnego kontraktu sukcesu odrzuconego przez ProductClient. Zwykła utrata transportu przed odczytem odpowiedzi działa poprawnie — B02 zamraża payload i ponawia ten sam GUID.

**Dowody:** odzyskane B01/A04 i ich trace/screenshot; ponowione [B01](../artifacts/audit6a/resume/browser-probes-2.json), [rzeczywiste A04](../artifacts/audit6a/resume/real-probes-2.json), [potwierdzony zapis](../artifacts/audit6a/resume/committed-body-loss.json). Oczekiwanie disabled zakończyło się `Received: enabled`.

**Skutek:** po zmianie formularza retry tego samego ID daje OperationPayloadConflict z pierwotnym fingerprintem. Klient nie umożliwia wtedy prawidłowego wznowienia pierwotnej próby. Zamknięcie i rozpoczęcie nowego create może skutkować drugim produktem bez kodu. Sam backendowy mechanizm idempotencji nie jest przełamany; problem leży w utracie pierwotnego żądania po stronie UI. Nie twierdzimy, że zapisano dwa produkty w tej konkretnej próbie — potwierdzono pierwszy COMMIT i błędny stan formularza.

**Zalecenie:** rozróżnić potwierdzone odrzucenie od nieustalonego wyniku po wysłaniu mutacji, także przy nieczytelnym lub niezgodnym kontrakcie sukcesu. Zachować pierwotne ID/payload i umożliwić ich identyczne ponowienie lub kontrolowany odczyt. Nie włączać ogólnego automatycznego retry mutacji. Dodać testy uciętego body, nieprawidłowego typu odpowiedzi i poprawnego replay po rzeczywistym COMMIT.

### S6A-AUD-R02 — Medium: opakowany deadlock nie jest mapowany na kontrolowany konflikt

**Lokalizacja:** `xKsef.Api/Controllers/ProductsController.cs:25–32`; `xKsef.Infrastructure/Products/ProductRepository.cs:108–113`, `:120`; konfiguracja wykonania SQL w `DependencyInjection.cs`.

**Wymaganie:** plan §7.3 — kontrolowane mapowanie deadlock/timeout i pełny rollback.

**Reprodukcja P16:**

1. Rzeczywisty ProductRepository uruchomiony przez ProductService i ProductsController odczytuje produkt pod blokadą produktu Exclusive; bariera zatrzymuje polecenie SaveChanges przed SQL UPDATE.
2. Druga sesja z `DEADLOCK_PRIORITY HIGH` wykonuje niezatwierdzony `UPDATE Products SET Name=Name` tego samego wiersza.
3. Zwolnić barierę. DMV potwierdza, że piszący czeka na blokadę wiersza.
4. Druga sesja żąda Exclusive na tym samym `xKsef:product:<tenant>:<id>`. Powstaje rzeczywisty cykl i SQL wybiera piszącego jako ofiarę 1205.

Końcowy łańcuch wyjątków ma postać:

```text
InvalidOperationException
  DbUpdateException
    SqlException Number=1205
```

Kontroler przechwytuje bezpośredni SqlException 1205/1222 i DbUpdateConcurrencyException, lecz nie powyższe opakowania. `Update` kończy się wyjątkiem zamiast IActionResult 409. Pozostałe handlery nie zapewniają mapowania produktów na 409, zatem zwykły pipeline zakończy taką sytuację ogólnym 500. **Wznowiona próba mierzy rzeczywisty SQL i wykonanie kontrolera, nie pełne żądanie HTTP dla tego deadlocku**; wniosek o 500 wynika dodatkowo z przeglądu pipeline. Nie użyto wyniku nieudanej próby triggerowej jako dowodu 1205.

**Dowody:** [P16 i wynik zestawu](../artifacts/audit6a/resume/deadlock-final.log), [dokładny łańcuch i numer 1205](../artifacts/audit6a/resume/deadlock-final/deadlock-controller.json), źródło `resume-probe/Program.cs`. Sprawdzono, że nazwa i RowVersion po rollbacku są identyczne jak przed próbą. Atomowość nie została naruszona.

**Skutek:** rozpoznawalny konflikt współbieżności jest przedstawiany jako awaria serwera, bez uzgodnionego sposobu wznowienia. Nie wykazano utraty lub częściowego zapisu danych.

**Zalecenie:** lokalnie rozpoznawać znane numery SQL w rzeczywistym łańcuchu wyjątków EF i zwracać uzgodniony kod konfliktu po rollbacku. Nie klasyfikować wszystkich InvalidOperationException/DbUpdateException jako konfliktów. Dodać rzeczywisty test 1205 w SaveChanges i odrębny 1222; zachować obsługę anulowania i nie dodawać niekontrolowanego retry.

### S6A-AUD-R03 — Low: raw DML z dłuższym aliasem omija interceptor

**Lokalizacja:** `xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs:22–35`; dodana ochrona Products/ProductPrices w linii 35.

**Wymaganie:** plan §3/§7.2 — ochrona zapisów agregatu i ceny; raport implementacji deklaruje odrzucanie raw/ExecuteUpdate/Delete omijających protokół.

**Reprodukcja P08:** przez zwykły AppDbContext, bez chronionej transakcji i bez śledzonego korzenia:

```sql
UPDATE catalogPrice SET Amount=99
FROM ProductPrices AS catalogPrice
WHERE catalogPrice.TenantId=@tenant
  AND catalogPrice.ProductId=@product
  AND catalogPrice.Currency=N'PLN';
```

Interceptor traktuje `catalogPrice` jako tabelę docelową. Źródło FROM zastępuje target tylko, gdy alias ma najwyżej dwa znaki. Polecenie przechodzi; ponowny odczyt pokazuje cenę 99 i **niezmienioną RowVersion korzenia**.

**Dowody:** poprzednie P08 oraz dwa ponowienia, m.in. [wyniki końcowego probe](../artifacts/audit6a/resume/deadlock-final/sql-probes.json). Dla porównania tracked SaveChanges samej ceny i fizyczne usunięcie produktu zostały poprawnie odrzucone; standardowy ExecuteDelete również ma istniejący pozytywny test ochrony.

**Skutek i klasa:** obecny kontroler nie przyjmuje surowego SQL, a bieżący ProductRepository nie korzysta z tej ścieżki. Jest to **wewnętrzna luka ochrony przed błędem programistycznym**, bez wykazanego zdalnego obejścia praw lub dostępu między tenantami. Stąd Low. Jej użycie w przyszłym kodzie umożliwiłoby zmianę ceny poza wersją/autoryzacją agregatu.

**Zalecenie:** uszczelnić rozpoznawanie docelowych tabel i aliasów dla obsługiwanych kształtów DML; nie opierać decyzji na długości aliasu. Przetestować długie aliasy, schemat, UPDATE/DELETE FROM i joiny. Nie deklarować ogólnej poprawności parsera SQL ani zamknięcia wcześniejszego OPT1-AUD-R01 na podstawie tej poprawki.

### S6A-AUD-R04 — Low: brak pierwszeństwa dokładnego indeksu

**Lokalizacja:** `xKsef.Infrastructure/Products/ProductRepository.cs:35–44`.

**Wymaganie:** plan §6 i P02 — dokładny indeks/GTIN przed prefiksem, następnie pozostałe dopasowania, przy stabilnym stronicowaniu.

**Reprodukcja A02:** utworzyć `A prefix` z kodem `audit-search-extra` i `Z exact` z kodem `audit-search`. GET `/api/products?q=audit-search` zwraca najpierw produkt prefiksowy. Przy `pageSize=1` dokładny indeks może znaleźć się poza pierwszą stroną. Repozytorium stosuje wyłącznie StartsWith oraz wybrane sortowanie; nie oblicza rangi dokładnego trafienia.

**Dowody:** [odzyskana kolejność](../artifacts/audit6a/search-order.json), [ponowione rzeczywiste A02](../artifacts/audit6a/resume/search-order.json), odpowiednie JSON/trace w `resume/real-results-2/`. Nie jest to błąd izolacji, literalnego LIKE ani unikalności; te próby przechodzą.

**Skutek:** wynik wyszukiwania nie spełnia zaakceptowanej kolejności; użytkownik musi przeglądać dalsze pozycje mimo znajomości dokładnego indeksu. Przy powtarzalnych nazwach zwiększa to ryzyko wybrania niewłaściwego produktu.

**Zalecenie:** dodać rangę dokładnego kodu/GTIN przed sortowaniem i paginacją, z takim samym porządkiem podczas ponownego odczytu strony. Zachować tenant, kolację, stabilne Id i literalne traktowanie znaków wyszukiwania. Dodać testy dokładny kod/GTIN kontra prefiks oraz granicy strony.

### S6A-AUD-R05 — Low: utrata fokusu po Escape

**Lokalizacja:** `xKsef.Web/src/features/products/ProductsPage.tsx:33`, `:38`, `:45` oraz funkcje `close` przekazywane w komponencie strony.

**Wymaganie:** plan §9/R01 — anulowanie i focus, istniejący standard obsługi klawiatury.

**Reprodukcja B03:** otworzyć „Dodaj produkt”, wpisać nazwę i nacisnąć Escape. Początkowy focus na nazwie działa i dialog zostaje usunięty, lecz focus nie wraca na „Dodaj produkt”. Kod zapobiega domyślnemu cancel i odmontowuje dialog, bez jawnego odtworzenia fokusu.

**Dowody:** dwukrotny B03, [ponowiony wynik](../artifacts/audit6a/resume/browser-probes-2.json) i trace/screenshot w `resume/browser-results-2/`; `toBeFocused` otrzymuje `inactive`. Nie jest to historyczny problem WPF.

**Skutek:** użytkownik klawiatury traci punkt kontynuacji po anulowaniu formularza. Dane katalogu nie są modyfikowane przez samą obsługę Escape.

**Zalecenie:** przy zamknięciu przywracać focus do istniejącego, właściwego przycisku/wiersza otwierającego, po sprawdzeniu kontekstu. Sprawdzić również przycisk Zamknij, kopię i dialog uprawnień; nie przenosić fokusu do poprzedniego tenanta.

### S6A-AUD-R06 — Low: liczba rund SQL rośnie z liczbą produktów strony

**Lokalizacja:** `xKsef.Infrastructure/Products/ProductRepository.cs:38–44`; `ProductWriteGuard.cs:12–15`; `TenantAuthorizationTransactions.cs:126–132`, `:223–230`.

**Wymaganie:** plan P02 i pomiary §13 — ograniczone odczyty, ocena liczby zapytań i unikanie N+1. Samo paczkowe Include nie rozlicza kosztu blokad.

**Dowód:** `SqlConnection.StatisticsEnabled`, reset statystyk po otwarciu połączenia, odczyt przez rzeczywisty ProductRepository na 100000 produktów i 100000 cen. Strona 50 produktów: **106 ServerRoundtrips**; wynik jednego produktu: **8**. Ścieżka ma trzy zapytania danych, osobne sprawdzenie blokady autoryzacji i sp_getapplock dla każdego ID oraz obsługę transakcji. Pomiary używały stubu zgody uprawnień, więc nie doliczają kosztu rzeczywistych odczytów praw. Nie ma N+1 do ładowania cen, ale pozostaje liniowa liczba komunikacji w protokole odczytu.

**Skutek i klasa:** w tym LocalDB ciepła strona zajęła 18,5 ms; **nie wykazano przekroczenia SLA ani bieżącego timeoutu**. Koszt komunikacji jest jednak potwierdzony i rośnie wraz z rozmiarem strony, co ogranicza skalowanie przy zewnętrznym SQL i wielu tenantach. Low jest oceną kosztu technicznego, nie deklaracją awarii produkcyjnej.

**Zalecenie:** rozważyć paczkowe uzyskanie uporządkowanych blokad strony i ograniczenie powtarzanych weryfikacji w tej samej transakcji, zachowując obecną ochronę autoryzacji, spójność cen/wersji i brak zmiany kolejności zasobów. Dodać budżet liczby rund dla strony 1/50/100 i pomiar przy realistycznym opóźnieniu SQL. Nie usuwać Shared locks w celu uzyskania lepszego wyniku.

[Pomiary](../artifacts/audit6a/resume/extended-final/performance.json), [źródło próby](../artifacts/audit6a/extended-probe/Program.cs).

## 4. Ocena pozostałych obszarów i zgodności z planem

| Obszar | Wynik w sprawdzonym zakresie |
|---|---|
| A1 | Code opcjonalny, trim przed limitem, null/pusty, zmiana i zwolnienie kodu; UNIQUE per tenant z jawną CI_AS_SC obejmuje nieaktywne. Potwierdzono wyścig create oraz update, Unicode Å/å, odrębność é/e i bezpośrednie ograniczenie SQL. Nazwa/GTIN powtarzalne, zera zachowane |
| A2 | Pełna macierz Admin/User × 3³ nadpisań × trzy prawa: 162 sprawdzone komórki. Read warunkuje mutacje; Write i status niezależne. Rzeczywisty katalog i options działają przy Deny SalesInvoices.Read; panel Inherit/Allow/Deny przechodzi rzeczywisty scenariusz |
| A3 w 6A | Jeden formularz create/edit/copy, nowy GUID, pusty kod i aktywna kopia także nieaktywnego źródła. Edytowalny prefill, kontrola wersji źródła i jawne ponowne wczytanie; retry zakończonej kopii nie zależy od późniejszych zmian źródła |
| A4–A6 | Integracja pozycji faktur należy do 6B/6C. 6A nie dodaje domyślnej ilości produktu, metadanych linii, selektora ani automatycznego mapowania. Ich brak nie jest niekompletnością 6A |
| PLAN-R02 | Prześledzono istniejącą hierarchię autoryzacja → dokument/seria/licznik → zapis oraz rzeczywisty SqlReferenceCatalog. Zapis katalogu: autoryzacja Shared → publikacja Shared → uporządkowane ID produktów Exclusive → zapis/ponowna autoryzacja/COMMIT. Aktywność pomija publikację. Odczyt strony/szczegółów używa Shared produktu. Publikator nie bierze blokad produktu; nowy kod nie przestawia poziomów faktur |
| PLAN-R01/R03/R04/R05 | Obowiązki integracyjne 6B zapisane w planie, bez rozpoczęcia implementacji. W 6A nie ma CreateSource faktury. Kopia produktu wymaga praw produktu. Nie przypisano 6A pomiarów dużego Draft wymaganych w 6B |
| Dane i ceny | Jedna cena na walutę, exact decimal 22/8, zero różne od braku, Net/Gross, odrzucenie ujemnej i dziewiątego miejsca; maksymalna kwota przechodzi SQL bez utraty precyzji. Brak rabatu/ilości/metody VAT w produkcie. Dane dodatkowe w ProductData JSON i indeksowane kolumny zgodne dzięki guardowi |
| Referencje | Źródła VAT/podstaw i waluty tworzy backend. Nieznane nowe ID odrzucane, historyczna podstawa i waluta zachowane po publikacji usuwającej wpis oraz przy kopii. Nie ma kwalifikatora prawnego, wnioskowania z Annex15/klasyfikacji ani wymagania prawa faktur dla katalogu |
| Tenant i autoryzacja | Jawny tenant w zapytaniach, DTO nie przyjmuje TenantId/aktora/aktywności w zwykłym zapisie, composite FK cen odrzuca obcego rodzica. Rzeczywiste testy praw/obcego GET, CSRF, NoStore i ścisłych typów przechodzą. Bariera przed faktycznym COMMIT + DMV potwierdza oczekiwanie cofnięcia praw/członkostwa/aktywności tenanta na wspólną blokadę |
| RowVersion i atomowość | Cena zmienia wersję korzenia; stara wersja statusu jest odrzucana. Chronione odczyty nie mieszają korzenia i cen; istniejący test reader/writer przechodzi w odzyskanej regresji. Wstrzyknięta awaria po wykonaniu SQL i anulowanie blokady nie zostawiają części cen. R03 ogranicza deklarację całkowitego pokrycia raw DML |
| Równoległość i retry | Różne produkty nie współdzielą Exclusive całego tenanta. Dwa create tego samego GUID dają jeden zapis/replay. Pierwotny fingerprint/CreatedBy są zachowane; inny payload/inicjator konfliktuje, replay wymaga bieżących praw i zwraca Current po edycji/dezaktywacji. R01 dotyczy klienta; R02 mapowania wyjątków |
| API i React | List/get/options/post/put/status działają, DELETE nie jest dostępny. Limity q/page/pageSize/body, literalne `%_[`, brakujące/nieprawidłowe typy i enumy odrzucane. React zachowuje lokalną edycję po 409 i focus kodu po kolizji; stare odpowiedzi tenanta nie zasilają nowego kontekstu. Zidentyfikowane wyjątki: R01/R04/R05 |
| Granice i regresje | Brak zmian kalkulatora sales-v4, B2, historycznych hashy/snapshotów faktur, poświadczeń i WPF. Nie dodano integracji 6B. Dostosowania czterech wcześniejszych testów są zgodne z nowymi prawami i migracją, bez usuwania dawnych asercji. Brak usuniętych testów implementacji |

Wyniki odnoszą się do opisanych scenariuszy i przeglądu kodu, nie do wszystkich możliwych harmonogramów transakcji ani dowolnego SQL.

## 5. Migracja i integralność historycznych danych

Nowa migracja `20261215190830_AddTenantProductCatalog` tworzy wyłącznie Products/ProductPrices z odpowiednimi indeksami, kluczami i CHECK. Bieżący ModelSnapshot/Designer są zgodne; poprzednie 23 migracje nie są zmienione. Przechowywanie dodatkowych danych produktu w JSON jest jawnie opisanym sposobem implementacji; nie dodano relacji produktów do faktur ani backfillu po dawnym ProductCode.

Niezależna próba M01 startowała na **23 migracjach**. Przed Up utworzono trzy agregaty Draft/Approved/Issued, trzy dawne linie z ProductCode, dwie poprawnie wygenerowane approval snapshots, sześć zdarzeń historii, trzy obrazy historii, serię i jej historię, licznik, finalną rezerwację oraz publikację 14 VAT/7 podstaw/307 walut. Hashowano uporządkowany JSON wszystkich kolumn dawnych tabel, w tym RowVersion. Po Up/Down/Up liczniki i SHA-256 **44/44 dawnych tabel** są identyczne. Wyłączono wyłącznie historię migracji i dwie nowe tabele produktu.

- [Przed](../artifacts/audit6a/resume/extended-final/migration-before.json), [po](../artifacts/audit6a/resume/extended-final/migration-after.json), [log M01/M02](../artifacts/audit6a/resume/extended-run-final.log).
- M02: sama obecność Products.Write override, przy pustych tabelach produktów, zatrzymuje Down SQL 51160. Pozostaje 24 wpisów historii, nadpisanie prawa i zgodny model. Istniejący test odmowy przy produkcie/cenie przeszedł w odzyskanej regresji.
- E03: bez prechecku SQL odrzuca obcy composite FK, ujemną cenę, niepoprawny PriceBasis i duplikat kodu. Bezpośrednie SQL w tych próbach było wyłącznie kontrolowaną obsługą syntetycznej bazy, nie nową ścieżką aplikacji.

Nie wykonywano operacji na bazie roboczej. Wdrożenie i backup/restore rzeczywistej bazy pozostają osobnym zleceniem; sprawdzenie Up/Down/Up nie zastępuje takiej procedury.

## 6. Wydajność

Próba: 100000 produktów jednego tenanta, każdy z ceną PLN, oraz 100 produktów drugiego. Pomiar pojedynczego wywołania repozytorium, z otwartym połączeniem przed resetem statystyk; bez prawdziwych zapytań serwisu praw. „Pierwszy” nie oznacza wymuszonego zimnego cache SQL — nie wykonywano globalnego DBCC ani zmiany ustawień serwera.

| Zapytanie | Trafienia / zwrócone | Czas ms | Rundy SQL |
|---|---:|---:|---:|
| Pierwsza strona, pierwszy pomiar | 100000 / 50 | 156,8 | 106 |
| Pierwsza strona, ciepły pomiar | 100000 / 50 | 18,5 | 106 |
| Strona 2000 | 100000 / 50 | 62,8 | 106 |
| Dokładny kod | 1 / 1 | 153,2 | 8 |
| GTIN | 1 / 1 | 63,3 | 8 |
| Prefiks nazwy | 1000 / 50 | 81,3 | 106 |
| Mały drugi tenant | 100 / 50 | 10,8 | 106 |

Wynik 50 produktów z ceną ma około 21,5 KB; nie odczytano całej kartoteki do klienta. Zapytania danych są paczkowe i nie pobierają cen N+1. Koszt rund blokowania opisuje R06. Reprezentatywne parametryzowane COUNT i wybór ID dla dokładnego kodu wykorzystują Index Seek/Clustered Index Seek i po 12 logical reads, bez pełnego skanu tabeli Products w tej próbie. Była to osobna próba kształtu wyszukiwania odpowiadającego kodowi repozytorium, nie rejestracja wszystkich planów całego żądania API.

Dowody: [metryki](../artifacts/audit6a/resume/extended-final/performance.json), [SQL pomiaru planu](../artifacts/audit6a/resume/search-plan.sql), [plan i IO](../artifacts/audit6a/resume/search-plan-output.txt). Nie gwarantujemy SLA dla 10000 tenantów, maksymalnego cennika każdego produktu, równoległego obciążenia ani sieciowego SQL.

## 7. Wyniki testów i polecenia

| Zestaw regresji | Wynik uznany w audycie | Źródło |
|---|---:|---|
| .NET bez WPF | **4575/4575** | Odzyskane 4562 + dokładnie 13 uzupełnionych SQL; 0 nierozstrzygniętych pominięć |
| GUS offline | **13/13** | Odzyskany TRX manual/offline |
| React | **932/932** | Odzyskany JSON |
| Standardowy Playwright | **299/299** | Odzyskany JSON; 0 retry/flaky/skipped |
| Rzeczywiste React–API–SQL | **5/5** | Ponowione 1 katalog + 4 faktury/VAT; 0 retry/flaky/skipped |
| **Razem regresja, bez dublowania** | **5824/5824** | +64 względem formalnego 5760; wynik nie zamyka ustaleń audytu |

Wzrost implementacyjny nadal wynosi 36 .NET +24 React +3 standardowe Playwright +1 rzeczywisty. Nowe próby audytowe nie zwiększają baseline ani liczby przypadków implementacji.

| Dodatkowe próby audytowe | Wynik | Znaczenie |
|---|---:|---|
| P01–P16, w tym trzy odmiany P14 | **16/18** | P08 i P16 wykazują R03/R02; P11 po korekcie testu przechodzi |
| E01–E03 | **3/3** | Unicode, wyścig aktualizacji, granica ceny i rzeczywiste ograniczenia SQL |
| M01/M02 i P17 pomiarowy | **3/3** | Zachowanie danych/odmowa Down/ograniczona strona; R06 wynika z zapisanych metryk |
| Browser B01–B06 | **4/6** | B01 i B03 wykazują R01/R05 |
| Rzeczywiste A01/A02/A04 | **1/3** | A02 i A04 wykazują R04/R01; technicznej próby triggerowej A03 nie zaliczono jako testu produktu |

Najważniejsze dowody wykonania:

- [TRX .NET](../xKsef.Tests/TestResults/audit6a-regression.trx), [uzupełnienie SQL](../xKsef.Tests/TestResults/audit6a-gus-sql.trx), [GUS offline](../xKsef.GusBir.ManualTests/TestResults/audit6a-gus.trx), [React](../artifacts/audit6a/react.json), [Playwright 299](../artifacts/audit6a/playwright.json).
- [Rzeczywisty katalog 1/1](../artifacts/audit6a/resume/standard-products.json), [faktury/VAT 4/4](../artifacts/audit6a/resume/standard-vat.json).
- [SQL końcowy P01–P16](../artifacts/audit6a/resume/deadlock-final/sql-probes.json), [E01–E03](../artifacts/audit6a/resume/edges/sql-probes.json), [browser](../artifacts/audit6a/resume/browser-probes-2.json), [raw real probes i nieudana próba triggerowa](../artifacts/audit6a/resume/real-probes-2.json).
- Odzyskane polecenia: `dotnet test ... --no-build --no-restore --filter "FullyQualifiedName!~xKsef.Tests.Wpf."`; osobne wykonanie GusQuotaSqlServerTests na Windows; GUS offline z filtrem GusBirLoginOnlySafetyTests; `dotnet build XKsef.slnx --no-restore -m:1`; `dotnet ef migrations has-pending-model-changes ... --no-build`; `npx vitest run --reporter=json`; `npm run build`, `security:diagnostics`, `licenses:check`; standardowy Playwright. Ich logi pozostają w `artifacts/audit6a/`.
- Nowe wykonania: `dotnet <resume-probe>/bin/Debug/net10.0/Probe.dll <katalog-wyników>`; wariant końcowych edge cases dodaje argument `E`; `dotnet <extended-probe>/bin/Debug/net10.0/Probe.dll <katalog-wyników>`. Źródła i csproj zachowane w `artifacts/audit6a/resume-probe/` i `extended-probe/`.
- Playwright uruchamiano także bezpośrednio przez `node node_modules/@playwright/test/cli.js test`, z konfiguracjami audit6a, audit6a-resume, products i vat, reporterem JSON i odrębnymi outputDir. Archiwum dwóch nowych plików: [konfiguracja](../artifacts/audit6a/resume/playwright.audit6a-resume.config.ts), [spec](../artifacts/audit6a/resume/probes.spec.ts). Do odtworzenia umieścić je odpowiednio w `xKsef.Web/playwright.audit6a-resume.config.ts` i `xKsef.Web/tests/audit6a-resume/probes.spec.ts`; konfiguracja wymaga jawnego XKSEF_STAGE5_DATABASE i zweryfikowanego izolowanego listenera. Nie uruchamiać specu real na domyślnych ustawieniach bazy roboczej.

## 8. Ograniczenia i niepowodzenia techniczne

- Poprzednie wyniki odzyskano z lokalnych plików i zgodnych hashy źródeł. Nie rekonstruowano rozmowy ani wszystkich komend poprzedniego procesu; brakujące dowody ponowiono lub jawnie odrzucono. Nie wykonano drugi raz pełnej regresji po wznowieniu, ponieważ kod nie zmienił się.
- Pierwszy build nowego probe nie miał assets.json. Próba restore w sandboxie nie dostarczyła wyniku; poprawne restore/build i dostęp LocalDB wymagały wykonania z dostępem do lokalnych usług. Pierwsza diagnostyka LocalDB w sandboxie zwróciła błąd połączenia/poświadczeń, a Get-NetTCPConnection access denied; odczyty z wymaganym dostępem przeszły. Nie było odrzucenia automatycznej oceny uprawnień.
- Jeden build projektu pomocniczego próbował skopiować uruchomiony apphost API i zakończył się błędem blokady pliku. Zastosowano `BuildProjectReferences=false` przy odwołaniu do wcześniej zbudowanych, niezmienionych projektów. Nie modyfikowano API, żeby umożliwić test.
- Pierwszy wznowiony launcher API nie hostował dist; poprawiono wyłącznie BrowserFrontend:Path pomocnika. Jeden start mock Playwright pozostawił pusty JSON; nie uznano go za przebieg zakończony. Ponowienie bezpośrednio przez Node dostarczyło kompletny raport 4/6 i ślady obu błędów.
- Dwie techniczne iteracje nowego fixture migracyjnego ujawniły brak wymaganego licznika rezerwacji i brak obsługi pustego wyniku FOR JSON w pomocniku hashującym. Poprawiono tylko pomocniki. Końcowe M01/M02/P17 przeszły; nie maskowano tych niepowodzeń zmianami produktu.
- Próby deadlocku nie mogą być utożsamiane: poprzedni sqlcmd miał niewłaściwe opcje SET, nowy trigger blokował mechanizm OUTPUT, dopiero deterministyczna próba dwóch sesji i bariery potwierdziła 1205. Pełny HTTP dla tego końcowego deadlocku oraz osobny przypadek 1222 pozostają poza potwierdzonym dynamicznie zakresem.
- Logi build zachowują zastane ostrzeżenia NU1510/NU1902; restore pomocników także NU1903 dla zastanych zależności transytywnych. Wersje pakietów nie zostały zmienione w 6A/audycie. Vite zachowuje ostrzeżenie rozmiaru chunku. Nie są to nowe ustalenia funkcjonalne 6A ani deklaracja bezpieczeństwa wszystkich zależności.
- Brak live KSeF/GUS, zmian danych rzeczywistych, testu wdrożenia roboczego/restore backupu i gwarancji wydajności produkcyjnej. Pomiary dotyczą opisanego syntetycznego rozkładu z jedną ceną, nie maksimum cennika ani pełnej konkurencji 10000 tenantów. Duży Draft i intencje źródłowe należą do 6B, a ich końcowa regresja do 6E.
- WPF nie rozwijano i nie testowano ponownie; jego problemów nie uznano za rozwiązane. 4B-B pozostaje Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte w dotychczasowym zakresie.

## 9. Stan końcowy i artefakty

Jedyny nowy trwały plik dokumentacji: **`docs/Stage6AIndependentAudit20261216.md`**. Wszystkie 41 plików zastanej implementacji mają niezmienione hashe. Cztery zastane pliki tymczasowych testów/configów w `xKsef.Web` zachowano. Dwa nowe pliki Playwright wznowienia przeniesiono po wykonaniu do ignorowanego `artifacts/audit6a/resume/`; ich kopie nie pozostają w drzewie produktu. Pozostałe nowe pomocniki i wyniki również są ignorowanymi artefaktami, a nie zmianami implementacji.

Końcowo: **46 plików w statusie Git: 17 zastanych zmienionych śledzonych i 29 nieśledzonych**, czyli przyrost jednego raportu względem wejścia. Staging pusty, HEAD bez zmiany. `git diff --check` poprawny. [Końcowa weryfikacja](../artifacts/audit6a/resume/final-verification.json).

Zachowano wszystkie zastane pliki `artifacts/audit6a/` i dwa zidentyfikowane stare testowe DB. Zastany `keys-path.txt` również zachowano; wskazany przez niego dawny katalog kluczy nie istnieje przy końcowej kontroli i nie był usuwany w tej sesji. Nie przypisywano autorstwa nieznanym innym bazom ani nie usuwano ich. Nowe źródła testów, skrypty startu/sprzątania, wyniki, plany, hashe i trace pozostają w `artifacts/audit6a/resume/`, `resume-probe/` i `extended-probe/`. Ślady zawierają wyłącznie syntetyczne sesje; nie są dodawane do Git ani publikowane.

Po zapisaniu dowodów zatrzymano własne API/preview, usunięto siedem baz utworzonych podczas wznowienia oraz dwa nowe tymczasowe katalogi kluczy. Nazwy baz i wyniki operacji są w [manifeście](../artifacts/audit6a/resume/owned-databases.json), [raporcie sprzątania](../artifacts/audit6a/resume/cleanup.json) i [końcowej kontroli SQL/portów/kluczy](../artifacts/audit6a/resume/cleanup-verified.json). Zachowane dwa stare DB nie były używane do nowych prób. Baza robocza, procesy i zmiany użytkownika pozostały nietknięte.

## 10. Dalsze postępowanie

Rekomendacja dla właściciela: **zlecić pakiet poprawek R01–R06 i niezależny reaudyt, pozostawiając 6A bez formalnego odbioru**. R01/R02 wymagają usunięcia przed odbiorem; cztery Low mogą zostać poprawione w tym samym pakiecie albo otrzymać jawną decyzję właściciela z warunkami dalszej oceny. Nie są automatycznie zaakceptowane przez ten raport.

Reaudyt powinien odtworzyć uciętą odpowiedź po COMMIT, rzeczywisty deadlock w SaveChanges i kontrolowany wynik API, długie aliasy DML, dokładne trafienia przez granicę strony, powrót fokusu oraz liczbę rund przy zachowaniu spójności odczytu. Dołączyć odpowiednią regresję zmienionego zakresu, a przed odbiorem rozliczyć pełne obowiązkowe zestawy. Nie naprawiać historycznych danych przez przepisywanie snapshotów i nie rozszerzać pakietu na 6B. Audyt zakończono na raporcie; dalsza implementacja oczekuje decyzji właściciela.
