# Etap 6E — pakiet poprawek E8, 2026-12-27

**E8 zakończony wykonawczo. Pełna końcowa regresja 6507/6507 (+35); formalny baseline 6472/6472 pozostaje bez zmian.** Indeks S6E-AUD-R01 oraz mechanizmy REM i dwóch cykli SQL poprawiono wykonawczo. **S6E-AUD-R02 pozostaje otwarte Low**, z kontrolowanym 409 writera i wcześniejszym nierozstrzygniętym timeoutem serii. Pakiet przekazuje się do osobno zleconego niezależnego reaudytu i decyzji właściciela, bez formalnego odbioru 6E/etapu 6, commita lub push.

## 1. Zweryfikowany stan wejściowy

Podstawa: zlecenie właściciela z 2026-12-27, pełny [audyt E7](Stage6EIndependentAudit20261226.md), [plan 6E](Stage6EImplementationPreparation.md), [raport E0–E6](Stage6EImplementation20261226.md), [plan etapu 6](Stage6ProductCatalogImplementationPlan.md) oraz decyzje A1–A6 i PLAN-R01–R05. Zachowano zasadę braku interpretacji prawa, zamknięcie 6A–6D, wycofanie WPF i odroczenie 4B-B.

HEAD i lokalny origin/master: `00647bad23de62d96ed0078e4e3b38c92b908b86`, gałąź master, staging pusty. Nie wykonywano fetch ani odczytu zdalnego serwera. Ostatni formalny odbiór to 6D z baseline 6472: .NET 4786, GUS offline 13, React 1223, standardowy Playwright 383 i rzeczywiste React–API–SQL 67. 6E i cały etap 6 pozostają nieodebrane. Zastano sześć zmienionych dokumentów i trzy nieśledzone dokumenty E0–E7; kod aplikacji i testów odpowiadał zaakceptowanemu 6D. Historyczne stwierdzenia „E7 nierozpoczęte” zastępuje dostarczony raport E7 i bieżące zlecenie E8.

Dowody E8: [artifacts/stage6e-remediation-20261227](../artifacts/stage6e-remediation-20261227/), dalej **R**. Zabezpieczono 1280 plików wejścia wraz z kopiami oraz 3977 hashy plików dowodowych E0–E7. `entry-status.txt`, `entry-refs.txt`, `entry.diff`, `entry-sources.json`, `entry-source/` i `history-entry.json` identyfikują zastany stan. To lokalne ignorowane artefakty; czysty klon Git ich nie zawiera.

Wszystkie nowe próby E8 stanowią weryfikację wykonawcy. Część ponownie użytych helperów/załączników E7 zachowuje historyczne słowo `independent` w nazwie; nie oznacza ono niezależności bieżących wykonań. Niezmieniony guard syntetycznej bazy ma historyczną etykietę `stage6c-implementation`; własność E8 potwierdzają nowy katalog, GUID, czas, PID oraz kontrola rzeczywistych sesji SQL i blokady outbound.

## 2. E8.1 — indeks dowodów, S6E-AUD-R01

Przyczyną był wybór pierwszego trafienia identyfikatora przez niewrażliwy na wielkość liter wzorzec bez lewego ogranicznika, z priorytetem dowolnej tabeli nad definicją. B2/B6 trafiały w SHA commita; dwanaście wpisów w pośrednie wzmianki. Osiem doprecyzowań PLAN6C/PLAN6D miało jedynie odsyłacz do grupowego odbioru.

Nowy [indeks 61 kontraktów](Stage6EEvidenceIndex20261227.json) zastępuje błędne wskazania do celów nawigacji. Historyczny indeks i helper pozostają bajtowo niezmienione. `tools/stage6-evidence-index.mjs` wymaga jednej dokładnej definicji w pierwszej komórce lub właściwym nagłówku D0–D7; brak i wieloznaczność przerywają generowanie. Osiem decyzji właściciela jest jawnie oznaczonych `owner-refinement`, z grupą, indywidualnym markerem i treścią. Nie są podawane jako samodzielne wiersze definicji. Wynik: **53 definicje + 8 indywidualnych doprecyzowań**, 22 poprawione lokalizacje, bez brakujących lub zdublowanych ID.

Cztery trwałe testy narzędzia obejmują SHA, wzmianki, wielkość liter, dłuższe ID, nagłówki, brak/wieloznaczność i rzeczywisty inwentarz. Po odmowie sandboxowego spawn przez `node --test` ten sam moduł `node:test` uruchomiono bez procesu potomnego: **4/4** (`index-tests-direct.log`); pierwszy błąd runnera zachowano. Są to kontrole narzędzia poza liczebnością obowiązkowej regresji aplikacji.

Ponowny odczyt surowych TRX/JSON bez korzystania z historycznych agregatów uzyskał 6472 rejestracje. Z nimi uzgodniono raporty, ID wykonań, nazwy, statusy i liczniki wszystkich powiązań **37 wymagań / 6321 asocjacji** oraz **13 przekrojów / 4849 asocjacji**. Zweryfikowano ścieżki źródeł i zgodność tekstu każdego nowego odsyłacza: **0 rozbieżności**. Powiązania nakładają się, nie zwiększają liczby testów i nie zastępują semantycznego przeglądu asercji z E7. To kontrola wykonawcy E8, bez niezależnego reaudytu. Dowody: `original-raw-cases.json`, `index-validation.json`, poprawione kopie obu macierzy w R oraz źródła walidatorów.

Identyczne nazwy teorii i testów nie są traktowane jako unikalne ID. Skorygowane asocjacje mają `rawLocator`: executionId TRX, ID Playwright albo rzeczywisty JSON Pointer React w konkretnym raporcie. Dla React sprawdzono również plik i czas z surowego rekordu oraz pozycję wszystkich 1223 wyników; w obrębie pojedynczego wymagania ten sam wynik nie może być przypisany dwukrotnie. Wszystkie odsyłacze uzgodniono bez potrzeby awaryjnego wyboru spośród kilku równych rekordów: **0 rozstrzygnięć przez samą kolejność**. Lokatory wskazują istniejące rekordy i nie są fikcyjnymi historycznymi ID. Wcześniejsze wersje własnego odczytu i walidacji zachowano z prefiksem `before-exact-locators-`; historyczne źródła pozostają niezmienione.

Historyczne pola runnera `file` zachowują oryginalną ścieżkę uruchomienia, także gdy dawny checkout jest już w archiwum. Nowe `sourceDocument` kieruje do zweryfikowanego pliku źródłowego projektu, a `sourcePointer` do rekordu rzeczywistego raportu. Nie przedstawia się nieistniejącej dawnej ścieżki roboczej jako aktualnego pliku; dane źródłowe runnera pozostają autentyczne.

## 3. E8.2 — konflikty SQL, S6E-AUD-R02

Odtworzenie wykonało ponownie dwa równoczesne rzeczywiste POST odrębnych faktur, dla tych samych 1000 i 10000 produktów z syntetycznego katalogu 100000. Tymczasowa własna sesja Extended Events dostarczyła grafy cyklu, których brakowało w E7. Przyczyna potwierdzona grafami: oba zapisy posiadają X na własnych wierszach `SalesInvoiceParties`, a późniejszy split SELECT kolekcji stron próbuje czytać klucze drugiej transakcji. Powstaje cykl S/X na `PK_SalesInvoiceParties`. To nie jest cykl applock produktów ani dowód złej kolejności globalnych blokad.

`SalesInvoiceRepository.GetAsync` materializuje teraz strony osobnym parametryzowanym zapytaniem przez istniejący indeks `IX_SalesInvoiceParties_TenantId_SalesInvoiceId_Role`, z predykatami TenantId/SalesInvoiceId i FORCESEEK dla ich prefiksu. Pozostają ta sama transakcja, blokada dokumentu, ponowna kontrola wersji nagłówka i materializacja pełnego agregatu. JSON stron nie ma table-split owned values. Gałąź innych providerów zachowuje Include stron. Liczba kolekcji i odczytów nie rośnie o zapytanie na pozycję. Bez migracji, indeksu, nowego kontraktu HTTP, zmiany izolacji, deadline, retry lub globalnej serializacji tenanta.

Pierwsza próba po ograniczeniu samego odczytu stron (`sql-green-stability`) przeszła parę 1000, lecz nie parę 10000: **409/201**. Nowy graf wykazał **odrębny cykl S/IX na stronach danych SalesInvoiceLines**. Istniejący FORCESEEK nadal dopuszczał współdzielone blokady stron danych po własnym INSERT. Dlatego cztery odczyty kolekcji (strony, linie, uczestnicy i podsumowania VAT) otrzymały ROWLOCK; trzy dotychczasowe hinty uzupełnia ten sam interceptor. Nie zmieniono jego markerów, parsera, kontroli liczby wystąpień tabel ani chronionych predykatów. **OPT1-AUD-R01 pozostaje otwarte**: ta zmiana fizycznego sposobu blokowania nie uszczelnia odziedziczonego rozpoznawania kształtu SQL.

Pierwsza pełna para po obu poprawkach (`sql-rowlock-green-1`): **201/201 dla 1000 i 201/201 dla 10000**. Wszystkie cztery agregaty i ponowienia idempotentne były poprawne; brak pozostałych transakcji i applocków produktów. Runner miał jednak błąd składni w końcowym odczycie planu (`Plan` jako alias), więc cała rejestracja pozostaje **failed**, bez zaliczenia na podstawie wcześniejszych kroków. Zachowano źródło przed korektą aliasu i wszystkie wyniki; seria powtarzalna używa poprawnego aliasu QueryPlan.

ROWLOCK określa żądaną granulację początkowych blokad; **nie wyłącza eskalacji**, nie dowodzi braku wszystkich możliwych zakleszczeń i zwiększa liczbę drobnych blokad dużego odczytu. Ograniczenia potwierdza [dokumentacja eskalacji Microsoft](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/resolve-blocking-problems-caused-lock-escalation). Docelowy koszt i polityka instancji SQL wymagają pomiaru na docelowym środowisku.

Trwały test reprodukcji blokuje rzeczywisty wiersz strony dokumentu A w niezakończonej transakcji i wymaga odczytu całego dokumentu B przed zwolnieniem A. Osiem wariantów to MARS on/off × RCSI on/off × ten sam/inny tenant. **Red: 4 pass / 4 fail** (cztery blokady przy RCSI off); **green: 8/8**. Każda próba sprawdza rollback danych A, treść/linie/RowVersion B i własność syntetycznej bazy. Nie wydłużono timeoutu aplikacji. `party-red/party-red.trx`, `party-green/party-green.trx`, źródło `Stage6EPartyReadConcurrencyTests.cs`.

Trwały rzeczywisty test `tests/stage6d/concurrent-save.spec.ts` używa 10000 różnych produktów, rzeczywistych odpowiedzi resolvera i dwóch równoczesnych POST. Wymaga obu początkowych 201, pełnych danych SQL i idempotentnego 200/replayed z niezmienioną wersją; nie ponawia nieudanego zapisu. Chroni wąski odtworzony profil, bez zmiany ogólnego S05 lub ustanawiania SLA dla dowolnej pary operacji. Jego pojedynczą rejestrację rozliczono w końcowej regresji. Testy pomiarowe z katalogiem 100000 pozostają dodatkowymi wykonaniami.

Odrzucony prototyp jednostkowej reprodukcji drugiego cyklu zachowano wyłącznie w R. Nie zwiększa trwałego zestawu ani wyniku regresji:

| Wykonanie prototypu | Wynik | Znaczenie |
|---|---:|---|
| `lines-red` | 2/2 pass przed poprawką | Prosty odczyt przy cudzych blokadach wierszy nie odtworzył cyklu |
| `lines-red-own-write` | 0/2 | Błędne przygotowanie SQL: INDEX w niedozwolonym miejscu klauzuli UPDATE |
| `lines-red-fixed-width` | 0/2 | Ten sam błąd składni przygotowania, nie błąd aplikacji |
| `lines-red-declared` | 2/2 pass przed poprawką | Poprawny UPDATE alias FROM z hintami nadal nie odtwarza rzeczywistego przypadku ze snapshotami |

Usunięto jedynie własny nowy plik prototypu, po sprawdzeniu braku użyć; jego końcowe i wcześniejsze źródła, TRX i logi pozostają. Potwierdzeniem red drugiego mechanizmu jest rzeczywisty POST z grafem S/IX, a nie te nieodtwarzające próby.

Pierwsze odtworzenie par ukończyło HTTP/SQL, ale finalizacja własnego helpera miała błąd cytowania XQuery w Windows sqlcmd. Zachowano źródło problematycznego finalizatora w generatorze `prepare-probes.mjs`, wyniki i błąd; grafy pozyskano osobnym poprawnym odczytem w trakcie działania własnej sesji (`sql-red-1/deadlocks-partial-verified.json`). Nie jest to osobny niezmienny snapshot całego pierwszego wygenerowanego helpera. Następnie usunięto dokładnie zidentyfikowaną własną sesję XE; zapisano metadane i cleanup. Nowa wersja helpera odczytuje target bez problematycznej komendy XQuery i gwarantuje DROP także po błędzie odczytu. Nie przedstawia się nieudanego runnera jako zielonego przypadku.

Pełna seria na końcowej implementacji `sql-rowlock-stability-diagnosed`: **trzy rundy 1000/10000, 12/12 początkowych 201, 12/12 idempotentnych 200/replayed, 66000/66000 poprawnych pozycji SQL**. Każda runda uruchamia dwa zapisy równocześnie; baza i katalog 100000 pozostają te same przez całą serię. Każdy agregat ma wymaganą liczbę różnych produktów, cenę 10, ilość 1 i snapshot PLN. Brak resztkowych transakcji użytkownika i applocków produktów. Własny ring buffer XE: **eventCount=0, droppedCount=0, truncated=0**. Zachowany plan zapytania z cache (`party-plans.json`) ma seek przez wskazany indeks stron oraz lookup PK; nie zawiera liczników runtime (`party-plan-observations.json`). Trwały test rzeczywisty przeszedł dodatkowo **1/1**, z dwoma 201 i poprawnymi replay (`sql-durable-green-1`); nie zwiększa to liczby testów w pełnej regresji.

Po pełnej regresji wykonano drugą kompletną serię `sql-continuous-stability`, również **12/12 początkowych 201, 12/12 replay i 66000/66000 poprawnych pozycji**, bez resztkowych transakcji/applocków. Obserwator działał także po uruchomieniu writera, aż do zakończenia zapisów; zachowuje kolejne próbki zapytań zamiast tylko ostatniej. XE ponownie **0 zdarzeń / 0 utraconych / brak obcięcia**. Uchwycono rzeczywisty **LCK_M_X na xp_userlock** writera, zgodny z ochroną produktu. Wszystkie trzy writer-y zakończyły się kontrolowanym 409. Łącznie obie pełne serie to **24 początkowe dokumenty, 24 poprawne replay i 132000 poprawnych pozycji w dwóch własnych bazach**, bez doliczania do regresji.

Czasy dużych początkowych zapisów w pierwszej pełnej serii: **18,345–24,122 s**; przy ciągłym obserwatorze: **31,211–34,652 s**, czas odpowiedzi writera w kliencie **10,808–11,187 s**. Inna intensywność obserwacji i rozgrzania nie pozwala interpretować różnicy jako procentowej zmiany wydajności aplikacji. Timeout sp_getapplock pozostaje 10000 ms; timeoutu komendy SQL nie zmieniono. Czas klienta obejmuje transport, przetwarzanie i narzut obserwatora. Szczegóły wszystkich profili: `sql-results-summary.json` oraz surowe `concurrent-save.json`.

Wcześniejsza seria `sql-rowlock-stability` pozostaje **failed**: ukończyła pięć profili (10 poprawnych zapisów, w tym dwie pary 10000), lecz trzecia para 10000 nie dostarczyła wyniku przed limitem całego testu 900000 ms. Reporter zapisał 35,9 min i Failed to fetch przy zamykaniu kontekstu. XE nie zarejestrowała deadlocku; API nie zapisało wyjątku SQL. Nie utrwalono wtedy stanu oczekiwań nieukończonej pary, więc **przyczyna timeoutu pozostaje nierozstrzygnięta**. Nie stwierdza się, że był wyłącznie skutkiem środowiska lub że nieukończone transakcje miały poprawny wynik. Następne serie ukończyły się w 4,3 i 6,4 min bez zmiany limitu, współbieżności lub asercji. Pierwszy obserwator próbkował tylko do uruchomienia writera, drugi również później. Próba odczytu zdarzeń zasilania Windows nie dostarczyła danych wyjaśniających przerwę. Pozytywne powtórzenia nie usuwają tej obserwacji i jej dowodów.

Oczekiwanie edycji produktu po dwóch pełnych kolekcjach Shared należy rozpatrywać oddzielnie: spójność źródeł wymaga utrzymania tych blokad do faktycznego COMMIT. We wszystkich trzech końcowych rundach 10000 writer rozpoczął się dopiero po zaobserwowaniu **obu pełnych zestawów Shared** i zakończył kontrolowanym **409/ProductVersionConflict po około 10 s**. To odmowa uzyskania Exclusive przez `ProductWriteGuard`, nie dowód zmienionej wersji produktu. Istniejąca klasyfikacja łączy konflikt uzyskania blokady i wersji; jej publicznej semantyki nie zmieniono. Ofiary SQL 1205/1222 i timeout -2 są w istniejącym executorze faktury klasyfikowane jako 409/ConcurrencyConflict z rollback, bez ujawniania SQL; sam kod 409 nie oznacza poprawnej dostępności ani naprawy cyklu.

Dwa potwierdzone mechanizmy deadlocku są poprawione wykonawczo. **S6E-AUD-R02 pozostaje otwarte do niezależnego reaudytu i decyzji**, z jawnym ryzykiem oczekiwania writera oraz nierozstrzygniętym timeoutem długiej serii. Zmiana gwarancji ochrony źródeł lub globalnych deadline wymagałaby osobnej decyzji; nie została wdrożona. Nie zwiększono timeoutów, nie dodano retry, nie ograniczono równoległości i nie zmieniono dopuszczalnych wyników testów, aby uzyskać zielony wynik.

### Znaczenie przy 10000 tenantów i 10000 użytkowników

Liczba zarejestrowanych tenantów/użytkowników nie określa równoległości aktywnych zapisów. Zmierzone dwie operacje na jednej stacji nie dowodzą obsługi 10000 jednoczesnych sesji ani docelowej przepustowości. Stary skan współdzielonej tabeli stron mógł niepotrzebnie napotykać także wiersze innych tenantów; liczba danych i równoległych transakcji zwiększa znaczenie tego mechanizmu. Indeksowany zakres tenanta/dokumentu usuwa potwierdzony dostęp do cudzych wierszy w tej ścieżce bez zwężenia biznesowej równoległości.

Pozostają rzeczywiste koszty: walidacja i kanonizacja dużych żądań, zapis/log SQL, pamięć, połączenia i blokady źródeł proporcjonalne do liczby różnych produktów. Ochrona tych samych produktów w tym samym tenancie świadomie ogranicza writerów katalogu do zakończenia chronionych zapisów faktur. Nie ustanowiono SLA, globalnych p95/p99 ani limitu równoległych użytkowników. Ocena hostingu wymaga reprezentatywnego rozkładu wielkości dokumentów, aktywnych użytkowników i tenantów, szczytów oraz długotrwałego obciążenia. LocalDB, Debug i localhost są ograniczeniem środowiska pomiarowego; nie wyjaśniają ani nie unieważniają potwierdzonego grafami błędu zapytania aplikacji.

Wybrana poprawka mieści się w zaakceptowanej architekturze. Inne możliwości pozostawiono do odrębnej decyzji: RCSI jako konfiguracja środowiska wymaga pomiaru kosztu wersjonowania i nie zastępuje poprawki sprawdzanej również przy RCSI off; skrócenie chronionej fazy poprzez wcześniejsze przygotowanie danych wymaga dowodu ponownej walidacji wszystkich źródeł i praw; zmiana gwarancji ochrony do COMMIT wymagałaby zmiany zaakceptowanych założeń. Nie wdrożono żadnej z tych zmian ani kolejkowania, automatycznych retry lub globalnej blokady tenanta. Semantykę i ograniczenia FORCESEEK sprawdzono w [dokumentacji Microsoft](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver17); grafy, testy i plany bieżącego kandydata pozostają właściwym dowodem tej poprawki.

## 4. E8.3 — REM-O01 / S6D-REAUD-R01

Dotychczasowe obserwacje timeoutu szczegółów, utraty myszy, Spacji i fokusu łączy wymiana natywnego przycisku w trakcie gestu. Publikacja preview zmienia `results`, a zależna od bieżącego stanu definicja kolumn tworzyła nową funkcję renderera akcji. AG Grid mógł odłączyć cel down przed up; nie powstawał click, a fokus przechodził na BODY. Późniejsze oczekiwanie na nieotwarty panel było objawem braku aktywacji. Historycznego harmonogramu pojedynczego timeoutu nie da się odtworzyć z mocniejszą pewnością niż pozwalają zachowane trace.

Nowy stały komponent `LineActions` zachowuje tożsamość DOM podczas aktualizacji preview, wierszy i kolumn. Odczytuje najnowszy stan, callbacki i prawa przez aktualizowany kontekst; nie zamraża zamknięć ani wartości edytora. Jawne odświeżenie parametrów uwzględnia busy, disabled, rozwinięcia i limit linii. Nie usunięto preview ani zależności obliczanych pól. Aktywacja pozostaje natywnym click, bez podwójnego uruchamiania na down/up. Poprawka obejmuje szczegóły, duplikowanie i usuwanie w rzeczywistej aplikacji.

Nowe trwałe próby Playwright kontrolują preview przed/w trakcie gestu, CPU1/CPU4, trzy akcje, Enter i Spację, pierwszą aktywację i zachowanie danych. Dodatkowe przypadki dużego dokumentu sprawdzają 10000 linii, ograniczony DOM, powrót po wirtualizacji, wielokrotne otwieranie/zamykanie, zwykłe kliknięcia i kolejność Tab/Shift+Tab, w tym pomijanie duplikowania prawidłowo wyłączonego przy limicie.

CPU1/CPU4 oznacza współczynnik CDP throttling renderera 1×/4×, a nie liczbę rdzeni ani obciążenie serwera SQL.

Własne red powtórzyło **40/40 strat myszy przy nakładaniu preview** i **6/6 strat Spacji**. Pierwsza seria miała 24 rejestracje: 11 pass, 12 normatywnych niezgodności REM i jeden timeout nawigacji przed gestem. Zapisano 78 pełnych obserwacji myszy; osobne uzupełnienie przerwanej kontroli przeszło 5/5. Razem są **83 pełne obserwacje: 40 strat przy nakładaniu i 0/43 bez nakładania**, z trzema jawnie powtórzonymi kontrolami. Nie przedstawia się tego jako jednego kompletu 80/80. Trace wykazał `beforeunload` przy świadomym opuszczaniu dirty Draft; nowy test jawnie akceptuje tę nawigację między syntetycznymi próbkami. Nie czeka na preview przed gestem badanego wariantu overlap.

Pierwsze wersje nowych helperów miały błędny selektor kontenera, dynamiczny selektor „Szczegóły” po zmianie nazwy na „Zamknij szczegóły”, oczekiwanie Tab na wyłączonym duplikowaniu i niepełne przygotowanie zewnętrznego viewportu ze sticky footer. Zachowano wszystkie źródła, trace i wyniki: smoke **2/4**, pierwszy pełny zestaw **20/26**, następny **23/26**, osobna poprawna kontrola fokusu **6/6**, pełny zestaw stabilnego renderera **26/26**. Dwa pośrednie pełne zestawy obejmowały zmiany wyłącznie nowych helperów i restarty workerów po błędach; nie są końcową regresją wspólnego stanu. Korekty ustalają właściwy wiersz, respektują limit 10000 i przygotowują widok jak istniejące testy dużego formularza. Nie osłabiono istniejących testów, asercji pierwszej aktywacji, danych lub praw.

### Niezależna przyczyna E8-UI-O02 — poziomy pasek nad ostatnim wierszem

Badanie myszy na ostatniej zwirtualizowanej pozycji wykazało drugi, niezależny mechanizm. AG Grid rozpoznaje natywne overlay scrollbars i pozycjonuje swój pasek absolutnie; integracja ustala jego szerokość/wysokość 16 px. Przy scrollTop=max ostatnie przyciski pozostawały częściowo pod paskiem. `elementFromPoint` na środku przycisku trafiał w `ag-body-horizontal-scroll-container`, także bez wymiany renderera. To nie jest brak click wywołany nowym preview.

Ograniczona reguła w `styles.css`, wyłącznie dla siatki pozycji, umieszcza taki poziomy pasek w normalnym układzie (`position: relative`). Zarezerwowano 16 px; w kontrolowanej geometrii viewport zmienił 518→502 px, a pasek znalazł się poniżej przycisku. Wysokość całej siatki, przewijanie poziome, wirtualizacja i limity pozostają obsługiwane. Nie wyłączono przechwytywania myszy, nie użyto force ani zmiany współrzędnych na niezasłonięty skrawek.

**Identyczna końcowa próba red/green CPU1/CPU4: 0/2 bez poprawki, 2/2 po niej** (`rem-scrollbar-red-final`, `rem-scrollbar-green-final`). Osobna geometria i kontrolowane preview na ostatniej linii: **2/2**, sześć poprawnych pierwszych gestów (`rem-scrollbar-geometry-1`). Ponowione zwykłe kliknięcie edytora i trzy kontrolowane gesty szczegółów na CPU1 i CPU4: **2/2**, sześć pierwszych aktywacji, niezmienione ID wszystkich 10000 linii i dane pierwszej/ostatniej pozycji, zero zapisów (`rem-large-pointer-final`). Pierwsze probe i nieprawidłowo przygotowane view zachowano osobno; przerwanie podczas przygotowania edytora nie jest zaliczoną aktywacją. Nowe ustalenie ma roboczą ocenę **Low**, jest poprawione wykonawczo i wymaga niezależnej weryfikacji razem z REM-O01.

Naturalna seria po obu poprawkach, na rzeczywistym React–API–SQL: **6/6 rejestracji, 60/60 pierwszych aktywacji i 60/60 poprawnych zapisów SQL** (`rem-natural-final`). Każda akcja (szczegóły, duplikowanie, usuwanie) ma po 10 sekwencji przy CPU1 i CPU4, bez sterowania terminem preview. Zróżnicowano czas przytrzymania myszy 0/10/40/120 ms, sprawdzono najnowszą nazwę, ID, sąsiednią pozycję i końcową zawartość SQL. Nie był potrzebny drugi gest odzyskania. Nie jest to pomiar częstości produkcyjnej.

Obserwacje utraty myszy, Spacji i fokusu podczas preview mają wspólny potwierdzony mechanizm renderera. Zasłanianie ostatniej pozycji ma osobną przyczynę układu. Błędy nawigacji/selektorów własnych helperów stanowią trzecią, odrębną kategorię dowodową. Nie ustalono częstości produkcyjnej ani dokładnego historycznego renderu pierwszego timeoutu 6D. Wszystkie ustalenia pozostają do niezależnego potwierdzenia, bez formalnego zamknięcia przez wykonawcę.

## 5. Pełna regresja, buildy i powtarzalność

Pierwszy pełny przebieg C# na `R/candidate`: **4794/4794** (+8), GUS offline **13/13**, bez skips; 33 min 21 s. Build rozwiązania: 0 błędów, 11 odziedziczonych ostrzeżeń. W tym czasie wykonywano też dodatkowe próby UI, więc czasów dużych profili nie używa się jako izolowanego porównania wydajności. Diagnostyka chwilowego oczekiwania runnera obejmuje własne metadata SQL i stosy zarządzane; nie wykazano trwałego zawieszenia, a największy zarejestrowany czas przypadku wyniósł 81,61 s. Próba lokalnego heap dump zakończyła się PARTIAL_COPY, plik ma 0 B i nie jest dowodem zawartości pamięci. Narzędzia diagnostyczne zainstalowano lokalnie w R i po zakończeniu usunięto; zachowano wersje, logi i wyniki, bez zmiany zależności aplikacji lub globalnej instalacji narzędzi.

Późniejsze poprawki CSS i SQL zmieniły końcowego kandydata. Dlatego powyższy przebieg pozostaje wcześniejszą weryfikacją. **Pełną końcową regresję wykonano od nowa na świeżym `verified-candidate`, 1289 zamrożonych plików, kolejno po zakończeniu pierwszej serii prób ukierunkowanych, bez nakładania zestawów i pomiarów.** Zależności Web współdzielono wyłącznie przez jawną junction. Uzupełnienia granic body i ciągłej obserwacji SQL wykonano oddzielnie po pełnej regresji.

| Rozłączny zestaw obowiązkowy | Formalny baseline | Końcowy wynik E8 | Przyrost | Surowy dowód w R/verified |
|---|---:|---:|---:|---|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4786 | **4794/4794** | +8 | `dotnet/regression.trx` |
| GUS offline SafetyTests | 13 | **13/13** | 0 | `gus/offline.trx` |
| React | 1223 | **1223/1223** | 0 | `react.json` |
| Standardowy Playwright | 383 | **409/409** | +26 | `playwright-standard.json` |
| Rzeczywiste React–API–SQL | 67 | **68/68** | +1 | `real-vat/products/sources/stage6c/stage6d.json`: 4+13+5+17+29 |
| **Razem** | **6472** | **6507/6507** | **+35** | `official-results-summary.json`, `official-cases.json` |

Końcowe obowiązkowe zestawy: **0 błędów, pominięć i flaky**. Standardowy Playwright to jeden pełny przebieg 409, retries=0; wszystkie pięć rzeczywistych konfiguracji również ma pojedyncze wykonania przypadków, retries=0 i zero błędów globalnych. WPF jest wyłączone zgodnie z decyzją właściciela, a nie zaliczone jako dodatkowy wynik. Przyrost 35 to wyłącznie osiem teorii SQL, 26 nowych przypadków standardowych i jeden rzeczywisty przypadek równoległy. Pętli, replay, pomiarów i dodatkowych wykonań nie doliczono; cztery testy narzędzia indeksu także pozostają poza tą sumą.

Porównano multizbiory nazw/plików/liczebności z surowym formalnym zakresem: **35 nowych rejestracji, 0 usuniętych lub przemianowanych** (`case-multiset-differences.json`). Zachowano wszystkie 6472 dotychczasowe przypadki. .NET trwał około 24 min 3 s, standardowy Playwright 21,0 min; to czasy tych konkretnych runnerów, nie SLA. Rzeczywiste 6D ponowiło osiem pełnych profili po dwa razy, łącznie z 10000 pozycjami jednego i różnych produktów oraz kontrolą wszystkich pozycji w SQL.

Build całego rozwiązania i trzech helperów: poprawny, .NET **0 błędów / 11 odziedziczonych ostrzeżeń**. TypeScript `tsc --noEmit` i produkcyjny Vite build: poprawne; ostrzeżenie rozmiaru chunka pozostawiono bez podnoszenia progu. `licenses:check`: poprawne (93 wpisy lockfile wraz z platformami opcjonalnymi, 16 zależności runtime). Guard diagnostyk: trzy objęte pliki, zero trafień. Nie jest to skan podatności pakietów; użyto dotychczasowego NuGetAudit=false, bez zmian zależności.

Porównanie źródeł obejmuje 51 plików migracji/modelu, 29 kontraktów publicznych, 264 istniejące pliki testów, 18 definicji zależności, 50 plików Domain i 58 WPF. Pozostają niezmienione; zmiana interceptora jest ograniczona do hintu i komentarza. Weryfikacja całych zamrożonych źródeł, kontroli whitespace i końcowy manifest to oddzielne dowody integralności. Pełna regresja chroni zaakceptowane 6A–6D, w tym uprawnienia, natywny COMMIT/rollback/cancel, historyczne wersje/replay, S6C-AUD-R01 i S6D-AUD-R01/R02, bez rozszerzenia odbioru.

## 6. Status ustaleń i granica zadania

| Ustalenie | Ocena wykonawcza E8 | Status formalny / pozostawione ryzyko |
|---|---|---|
| S6E-AUD-R01 | Poprawione: definicje, doprecyzowania, ścieżki i jednoznaczne odsyłacze do wykonań; kontrola 0 błędów | Low, wymaga niezależnego potwierdzenia; bez formalnego zamknięcia |
| S6E-AUD-R02 | Poprawione dwa potwierdzone cykle SQL; powtarzalne zapisy i replay zgodne | **Low, otwarte**: kontrolowany timeout writera i wcześniejszy niewyjaśniony timeout całej serii; brak deklaracji gotowości do 10000 równoczesnych maksymalnych zapisów |
| REM-O01 / S6D-REAUD-R01 | Poprawiony renderer, natywna Spacja, fokus i trzy akcje; kontrolowane red/green, naturalne 60/60 i 10000 linii | Low, wymaga niezależnego potwierdzenia; bez formalnego zamknięcia. Brak rekonstrukcji dokładnego pierwszego renderu 6D |
| E8-UI-O02 | Poprawione zasłanianie ostatniej pozycji poziomym paskiem; odrębna przyczyna | Roboczo Low, do niezależnej oceny razem z REM |
| S6B-AUD-R03 | Poza implementacją E8; niezgodność 500/413 nadal występuje | Low, otwarte, bez pogorszenia wykazanego nowym uzupełnieniem granic |
| OPT1-AUD-R01 | Poza poprawkami parsera; tagi, kontrola wystąpień i predykaty zachowane, tylko ROWLOCK i komentarz | Low, otwarte. Powrót przy zmianie EF/zapytań nadal wymagany; nowy hint nie jest uszczelnieniem parsera |
| 4C-REAUD-R01 | Kalkulator i reguły finansowe bez zmian; pełna dotychczasowa regresja zachowana | Low, otwarte. Mylący kod historycznego rabatu/503 nie jest naprawiony; powrót z 4B-B |

Powtórzenie niezmienionego helpera E7 dało **3/4**: trzy przekroje wersji, rewokacji praw i obcego kontekstu przeszły. Przypadek granic po raz kolejny zatrzymał się na **400** resolve, identycznie jak surowy wynik E7: po wcześniejszym zapisie używał tego samego LineId dla nowego dokumentu i był poprawnie odrzucany przez HasForeignIdsAsync. Zachowano oba historyczne wyniki i źródło przed korektą własnej kopii helpera.

Uzupełnienie `inherited-body-completion` używa nowego LineId i zachowuje wszystkie normatywne oczekiwania. **8000000 / 256000 / 4000000 / 4000000 B** dla zapisu, produktu, resolve i compare przyjęto zgodnie z oczekiwaniem; cztery przekroczenia o 1 B odrzucono jako **500 zamiast 413**. Brak SQL rekordów wskazanych odmów zapisu/produktu. Rejestracja pozostaje **0/1, normatywnie failed**, z ośmioma utrwalonymi odpowiedziami; nie jest zieloną próbą zgodności. Nie zmieniono limitów ani obsługi błędów.

Nie powtarzano oddzielnie wszystkich historycznych dodatkowych prób 6A–6D, całego zestawu szesnastu dawnych różnic diagnostycznych 4C ani binariów starej aplikacji. Brak zmian objętych algorytmów, pełna regresja i jawne odziedziczone ograniczenia są podstawą zakresu tej oceny. **S6C-AUD-R01 i S6D-AUD-R01/R02 pozostają formalnie zamknięte. 4B-B pozostaje Deferred; WPF wycofane z rozwoju i obowiązkowej regresji z nierozwiązanym schowkiem i fokusem.**

Ten pakiet obejmuje wyłącznie E8. Nie przeprowadzono niezależnego reaudytu własnych poprawek, formalnego odbioru 6E/etapu 6 ani aktualizacji formalnego baseline. E9 i kolejny etap nie zostały rozpoczęte. Bez commita/push i operacji bazy roboczej/produkcyjnej lub live KSeF/GUS.

## 7. Pliki pakietu

Zmiany aplikacji:

- `xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs` — indeksowany odczyt stron faktury.
- `xKsef.Infrastructure/Persistance/SalesInvoiceReadInterceptor.cs` — ROWLOCK trzech dotychczasowych odczytów, bez zmiany rozpoznawania kształtu SQL.
- `xKsef.Web/src/features/salesInvoices/LineGrid.tsx` — stabilny renderer i aktualizowany kontekst akcji.
- `xKsef.Web/src/features/salesInvoices/LineActions.tsx` — nowy stały komponent z bieżącymi callbackami i prawami.
- `xKsef.Web/src/app/styles.css` — miejsce na poziomy pasek siatki pozycji.

Nowa trwała ochrona regresyjna:

- `xKsef.Tests/Integration/Stage6EPartyReadConcurrencyTests.cs` — osiem wariantów SQL.
- `xKsef.Web/tests/e2e/line-actions-stability.spec.ts` — 24 rejestracje gestów myszy/klawiatury.
- `xKsef.Web/tests/e2e/line-actions-large.spec.ts` — dwie rejestracje 10000 linii i wirtualizacji.
- `xKsef.Web/tests/stage6d/concurrent-save.spec.ts` — jedna rejestracja rzeczywistych równoległych zapisów.

Indeks i dokumentacja:

- `tools/stage6-evidence-index.mjs`, `tools/stage6-evidence-index.test.mjs` — generator i cztery testy narzędzia poza liczebnością regresji aplikacji.
- `docs/Stage6EEvidenceIndex20261227.json` — poprawiony indeks kontraktów.
- `docs/Stage6ERemediation20261227.md` — niniejszy raport.
- Statusy: `AGENTS.md`, `docs/XKSEF_CONTEXT.md`, `docs/OpenFindings.md`, `docs/Stage6Acceptance.md`, `docs/Stage6ProductCatalogAnalysis.md`, `docs/Stage6ProductCatalogImplementationPlan.md`.

Trzy zastane dokumenty przygotowania, wykonania i audytu E7 pozostają niezmienione. Historycznych raportów odbioru 6A–6D nie zmodyfikowano. Własne pomocnicze skrypty, źródła odrzuconych prototypów, poprawione macierze, surowe wyniki i manifesty pozostają w ignorowanym R. Nie zmieniono ani nie usunięto żadnego istniejącego testu.

## 8. Rozliczenie niepowodzeń, przerwań i powtórzeń

Każdy wiersz to osobne dodatkowe wykonanie. Pętli, powtórzeń i pomiarów nie dodano do liczebności pełnej regresji. Różne wersje kandydata/helperów mają rozłączne katalogi i zachowane źródła.

| Katalog Playwright w R | Pass | Fail | Skip / flaky | Rozliczenie |
|---|---:|---:|---:|---|
| `sql-red-1` | 0 | 1 | 0 / 0 | Dwa cykle stron faktury; finalizacja helpera XQuery failed. HTTP/SQL i grafy zachowane. |
| `rem-red` | 11 | 13 | 0 / 0 | 12 normatywnych niezgodności REM i jeden timeout beforeunload przed gestem. |
| `rem-green-smoke` | 2 | 2 | 0 / 0 | Dwa błędne selektory nowego helpera dużego dokumentu. |
| `rem-red-control-completion` | 1 | 0 | 0 / 0 | Uzupełnienie pięciu obserwacji kontrolnych, trzy jawnie powtórzone. |
| `rem-green-full-1` | 20 | 6 | 0 / 0 | Sześć błędów nowych helperów: dynamiczny selektor i Tab na wyłączonym duplikowaniu. |
| `rem-green-full-2` | 23 | 3 | 0 / 0 | Przejściowy zestaw podczas korekty nowych helperów; nie jest jednorodną końcową regresją. |
| `rem-focus-corrected` | 6 | 0 | 0 / 0 | Poprawny selektor ID wiersza i kolejność Tab. |
| `rem-green-full-3` | 26 | 0 | 0 / 0 | Pełny target renderera przed późniejszą poprawką CSS. |
| `rem-large-pointer-diagnostic` | 0 | 2 | 0 / 0 | Potwierdzenie zasłaniania ostatniego wiersza przed CSS. |
| `rem-scrollbar-red` | 0 | 2 | 0 / 0 | Wczesna wersja próby geometrii, również niepełne przygotowanie zewnętrznego viewportu. |
| `rem-scrollbar-green` | 0 | 2 | 0 / 0 | Niepełne przygotowanie viewportu; nie jest końcowym green CSS. |
| `rem-scrollbar-geometry-1` | 2 | 0 | 0 / 0 | Geometria po CSS i sześć pierwszych kontrolowanych gestów. |
| `rem-scrollbar-green-verified` | 1 | 1 | 0 / 0 | Jedna próba nadal pod sticky footer; korekta wyłącznie nowego przygotowania widoku. |
| `rem-scrollbar-red-verified` | 0 | 2 | 0 / 0 | Pośrednia wersja przed ostatecznym przygotowaniem viewportu. |
| `rem-scrollbar-green-final` | 2 | 0 | 0 / 0 | Identyczny końcowy test z CSS: green CPU1/CPU4. |
| `rem-scrollbar-red-final` | 0 | 2 | 0 / 0 | Identyczny końcowy test bez CSS: normatywne red. |
| `rem-large-pointer-final` | 2 | 0 | 0 / 0 | Zwykły edytor myszy i sześć pierwszych aktywacji na ostatniej z 10000 linii. |
| `sql-green-stability` | 0 | 1 | 0 / 0 | Po poprawce samego odczytu stron pozostał cykl S/IX stron danych pozycji. |
| `sql-rowlock-green-1` | 0 | 1 | 0 / 0 | Obie pary zapisane; finalny helper planu ma błędny alias Plan. |
| `sql-rowlock-stability` | 0 | 1 | 0 / 0 | Pięć profili ukończonych; trzecia para 10000 nieukończona przed limitem testu. Przyczyna nierozstrzygnięta. |
| `sql-durable-green-1` | 1 | 0 | 0 / 0 | Nowy trwały rzeczywisty przypadek, oba początkowe 201 i poprawne replay/SQL. |
| `sql-rowlock-stability-diagnosed` | 1 | 0 | 0 / 0 | Trzy pełne rundy i 12 początkowych 201; obserwator kończył próbkowanie po uruchomieniu writera. |
| `rem-natural-final` | 6 | 0 | 0 / 0 | 60/60 pierwszych aktywacji i zapisów SQL, bez bramkowania preview. |
| `inherited-cross-final` | 3 | 1 | 0 / 0 | Trzy przekroje pass; helper granic powtarza historyczne E7 400 po ponownym użyciu zapisanego LineId. |
| `inherited-body-completion` | 0 | 1 | 0 / 0 | Nowe LineId helpera; zachowane normatywne oczekiwania 413 i rzeczywiste statusy. |
| `sql-continuous-stability` | 1 | 0 | 0 / 0 | Powtórne trzy rundy z próbkowaniem również po starcie writera; wynik wynika z surowego JSON. |
| `rem-large-pointer` | 0 | 1 ukończony | — / — | Pierwszy timeout przygotowania edytora nad paskiem; drugą próbę przerwano przed gestem. Nie jest ona skip ani flaky. Brak końcowego JSON; log, trace i częściowe zasoby zachowane. |

Pozostałe wykonania C# poza końcowym oficjalnym przebiegiem:

| Katalog / raport w R | Pass | Fail | Inne | Znaczenie |
|---|---:|---:|---:|---|
| `party-red/party-red.trx` | 4 | 4 | 0 | Trwała reprodukcja odczytu stron, red/green. |
| `party-green/party-green.trx` | 8 | 0 | 0 | Trwała reprodukcja odczytu stron, red/green. |
| `lines-red/lines-red.trx` | 2 | 0 | 0 | Odrzucony prototyp; powód i ograniczenie w §3. |
| `lines-red-own-write/lines-red.trx` | 0 | 2 | 0 | Odrzucony prototyp; powód i ograniczenie w §3. |
| `lines-red-fixed-width/lines-red.trx` | 0 | 2 | 0 | Odrzucony prototyp; powód i ograniczenie w §3. |
| `lines-red-declared/lines-red.trx` | 2 | 0 | 0 | Odrzucony prototyp; powód i ograniczenie w §3. |
| `final/dotnet/regression.trx` | 4794 | 0 | 0 | Pierwszy kandydat przed końcowym SQL/CSS; poza wynikiem końcowym. |
| `final/gus/offline.trx` | 13 | 0 | 0 | Pierwszy kandydat przed końcowym SQL/CSS; poza wynikiem końcowym. |

Przerwano również pierwszy runner Web oczekujący na zakończenie wcześniejszego .NET, przed uruchomieniem React/standardowego Playwright: zero wykonanych przypadków Web. Node --test odmówił sandboxowego spawn (EPERM); bez procesu potomnego te same cztery testy narzędzia przeszły. Błędy pomocniczych poleceń PowerShell/sqlcmd, nieprawidłowy INDEX prototypu, alias planu i nieudany dump PARTIAL_COPY nie są zaliczeniami aplikacji. Własne błędy przygotowania poprawiono z zachowaniem źródeł i wyników; nie zmieniono istniejących asercji. Brak rekonstrukcji brakujących historycznych danych lub zastępowania niepowodzenia samym dodatnim ponowieniem.

## 9. Repozytorium, integralność i zasoby

Gałąź master, HEAD i lokalny origin/master nadal `00647bad23de62d96ed0078e4e3b38c92b908b86`; staging pusty. Nie wykonano commita, push, fetch ani operacji na zdalnym origin. Katalog roboczy zawiera opisane zmiany E8 i zastane dokumenty, a nie formalny odbiór. `final-git-refs.json` i `final-git-status.txt` identyfikują stan.

Dwie własne kopie robocze zastąpiono archiwami dowodowymi po sprawdzeniu SHA każdego wpisu: **initial-candidate.zip 1293/1293**, **verified-candidate.zip 1321/1321**. Obejmują odpowiednio źródła i sześć kluczowych DLL oraz końcowy frontend tam, gdzie był zbudowany. Pierwsze archiwum poprzedza końcowy SQL/CSS; drugie jest testowanym kandydatem. Zawartość opisują oba pliki `*-archive.json`. Odłączono wyłącznie ich jawne junctions, sprawdzono dokładne ścieżki przed usunięciem katalogów; wspólne node_modules zachowano. Lokalne dotnet-stack/dotnet-dump 11.0.756701 odinstalowano z własnego R. Stosy, log PARTIAL_COPY i plik 0 B pozostają, bez nadawania mu wartości zrzutu pamięci.

Końcowy niezależny od receiptów odczyt metadanych wykonawcy: **11 zastanych baz testowych / 11 na końcu, 0 nowych, 0 usuniętych, czasy utworzenia zgodne**. Nie odczytywano ich danych biznesowych. **15 dowodów hostów, 0 aktywnych własnych hostów, 0 własnych pozostałych baz/keyringów, 0 z sześciu własnych sesji XE, 0 listenerów na używanych portach** (`final-resources.json`). PIDs sprawdzano wraz ze ścieżką i czasem startu; samo ponowne użycie numeru nie oznacza aktywnego własnego procesu. Globalnego LocalDB, innych baz i globalnych cache nie zatrzymywano ani nie czyszczono. Własne logi i wyniki pozostawiono jako dowody.

Końcowe sprawdzenie zachowania **3977/3977 historycznych plików** oraz **1280/1280 kopii wejściowych**, trzech dokumentów wejściowych i **1289 plików przekazania** opisują `preservation-and-handoff.json` i `handoff-sources.json`. Skompilowane źródła aplikacji/testów/narzędzia indeksu są bajtowo zgodne z zamrożonym kandydatem. Siedem późniejszych zmian dokumentacyjnych statusu/raportu zachowano osobno w `handoff-documents`. Końcowa kontrola whitespace nie wykazała błędów; nie zmieniono istniejących testów, kontraktów, migracji, schematu ani zależności.

`evidence-manifest.json` obejmuje wszystkie końcowe pliki R poza samym manifestem i jego plikiem SHA, z jawną listą wyłączeń. Nie miesza ich z historycznym manifestem ani z formalnym baseline. Archiwa i ignorowane dowody trzeba przekazać razem z raportem; czysty klon Git ich nie zawiera.

## 10. Rekomendacja przekazania

**Pakiet jest gotowy do osobno zleconego niezależnego reaudytu poprawek E8.** Należy potwierdzić indeks, oba mechanizmy SQL oraz renderer/Spację/fokus i oddzielną poprawkę układu ostatniej pozycji. Wykonawca **nie rekomenduje definitywnego zamknięcia S6E-AUD-R02 na podstawie tych danych**: dodatnie serie nie wyjaśniają wcześniejszego timeoutu, a writer nadal może otrzymać kontrolowany konflikt przy długiej ochronie źródeł. Ocena gotowości docelowego hostingu dla około 10000 tenantów/użytkowników wymaga reprezentatywnego obciążenia i osobnej decyzji; nie zastępuje jej LocalDB ani jeden pozytywny przebieg.

S6E-AUD-R01, REM-O01 i E8-UI-O02 wymagają niezależnego potwierdzenia przed formalnym zamknięciem. Decyzję o przyjęciu pozostałych Low i ewentualnym odbiorze podejmuje właściciel. **6A–6D pozostają zamknięte; 6E i cały etap 6 nieodebrane; formalny baseline 6472/6472 bez zmian. E9 i kolejny etap nierozpoczęte.** Po tym pakiecie praca zostaje zatrzymana w granicy E8.
