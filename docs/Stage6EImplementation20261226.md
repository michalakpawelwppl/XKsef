# Etap 6E — raport wykonawczy E0–E6, 2026-12-26

**Wykonano zakres wykonawcy E0–E6. 6E i cały etap 6 pozostają nieodebrane; formalny baseline nadal 6472/6472. Rekomendacja: przekazać materiał do osobno zleconego niezależnego audytu, z jawnym otwartym REM-O01 i pozostałymi Low.** E7–E9 nie rozpoczęto. Nie wykonano commita ani push.

## 1. Upoważnienie, kandydat i status pakietów

Podstawą jest formalny odbiór [6D](Stage6DAcceptance20261226.md), commit `00647bad23de62d96ed0078e4e3b38c92b908b86`, formalny baseline **6472/6472** oraz zaakceptowany przez właściciela [plan wykonawczy](Stage6EImplementationPreparation.md). Właściciel osobno zlecił realizację wyłącznie E0–E6. Zachowano A1–A6, PLAN-R01–R05, brak interpretacji prawa, dotychczasowe UX, finanse i limity. Naprawy znanych Low wymagają odrębnego zlecenia zgodnie z planem.

| Pakiet | Wynik wykonawcy | Dowód / ograniczenie |
|---|---|---|
| E0 — wejście | Zakończony | HEAD i remote zgodne, 1278 plików wejścia; nowa kopia i wyniki, zabezpieczona historia; ograniczenie początkowej inwentaryzacji LocalDB opisane w §9 |
| E1 — kompletność | Zakończony | 37 głównych wymagań, 61 wpisów kontraktów podetapów, 13 scenariuszy przekrojowych; powiązania z rzeczywistymi wykonaniami i przegląd źródeł |
| E2 — współdziałanie | Zakończony z jawnymi znanymi niezgodnościami | X01–X13; nowy cykl X04 i próby body; REM-O01 badany osobno, bez przedstawiania jego niezgodności jako zaliczenia |
| E3 — kompatybilność | Zakończony | 44 dawne tabele / 371 wierszy, upgrade/Down/restore, trzy historyczne stany dokumentów, brak backfill także przy dopasowanym kodzie |
| E4 — pomiary | Zakończony z ograniczeniami lokalnego benchmarku | P1–P5; katalog 100000 i dziesięciu małych tenantów, duże operacje do 10000 linii, SQL, transport, pamięć i granice grafów; §5 |
| E5 — regresja | Zakończony | **6472/6472**, +0 do baseline, 0 błędów/pominięć/flaky; pojedynczy pełny standardowy Playwright, retries=0; identyczny multizbiór przypadków |
| E6 — dossier wykonawcy i cleanup | Zakończony | Niniejszy raport, źródła i binaria kandydata, manifesty, historia wszystkich niepowodzeń oraz sprawdzenie usunięcia własnych zasobów |

Wypełniono wykonawczą część K1–K11 i K13 w granicach opisanych dowodów. **K12 i K14 pozostają niewykonane**: wymagają odrębnego niezależnego audytu, ewentualnych poprawek/reaudytu i późniejszej decyzji właściciela. Nie jest to dossier formalnego odbioru E9 ani pozytywny wynik niezależnego audytu.

## 2. Stan wejściowy i odtwarzalność

Katalog bieżących dowodów: [artifacts/stage6e-execution-20261226-current](../artifacts/stage6e-execution-20261226-current/README.md), dalej **R**. Wszystkie podane niżej pliki względne dotyczą R. `entry.json`, `environment-and-copy.json`, `authorization.json` i `entry-source-manifest.json` utrwalają zakres, HEAD, origin, working tree oraz źródła. Wejście zawierało 1277 śledzonych plików i zaakceptowany nieśledzony plan 6E; nie było zmian kodu/testów. SHA256 planu wejściowego: `84F4D98631CC542FD08A43ED5F9CA265E9CF76D113AC48E2EE784071481BC207`.

Zastane starsze materiały `artifacts/stage6e-execution-20261226` oraz `artifacts/s6e-run/checkout` zachowano. Nie zastępują świeżych wyników tej realizacji. Nowy kandydat `artifacts/s6e-current/checkout` był zgodny bajtowo z 1278 plikami wejścia. Przejęto wyłącznie cache buildu i przejrzane helpery; świeże buildy, różne hashe DLL oraz nowe raporty potwierdza `build-cache-provenance.json`. Nie zmieniano instalacji zależności; node_modules w kopii był kontrolowaną junction do istniejącej instalacji Web.

Środowisko: Windows, SDK **11.0.101**, target **net10.0**, dostępny runtime .NET **10.0.16**, Node **22.15.0**, npm **10.9.2**, istniejący SQL Server LocalDB. Wersje i warunki zapisano w plikach środowiska. Kontrole portów i własności poprzedzały uruchomienia hostów. Każdy rzeczywisty zestaw miał własną syntetyczną bazę `xKsef_Tests_<GUID>`, host i keyring; guard sprawdzał PID, ścieżkę wykonywalną i faktyczne sesje SQL przed mutacją. Outbound HTTP pozostawał zablokowany. Bez bazy roboczej/produkcyjnej i live KSeF/GUS.

## 3. Współdziałanie, integralność i pokrycie

`source-review.md`, `requirement-executed-evidence.json`, `substage-contract-index.json` oraz `cross-scenario-executed-evidence.json` łączą wymagania z bieżącymi wynikami i zaakceptowanymi dokumentami. Wszystkie 37 głównych wierszy i X01–X13 mają powiązane aktualne wykonania; 61 wpisów indeksuje B1–B6, C0–C6/C-F/PLAN6C oraz D0–D7/D-F/PLAN6D. Indeks dokumentów i selektory nazw są pomocą nawigacyjną; ocenę zakresu oparto również na asercjach i przeglądzie ścieżek. Nakładające się powiązania nie zwiększają liczby testów.

Ponownie wykorzystano istniejące testy katalogu, niezależnych praw, Select/LinkCreated/Refresh, RowVersion, replay, blokad do rzeczywistego COMMIT, rollback/cancel, odmów zmiany kontekstu i literalnych wektorów finansowych. Pełny TRX obejmuje 11 wariantów ochrony rzeczywistego COMMIT/niezależnych produktów, 4 rollback/cancel, 6 ochrony odczytu do COMMIT i 6 zmian kontekstu mimo identycznych wartości. Nie oznacza to pełnego iloczynu wszystkich harmonogramów ani pomiaru produkcyjnych deadlocków.

Nie wykazano brakującej trwałej ochrony pojedynczego inwariantu uzasadniającej ponowne implementowanie 6A–6D. Uzupełniono lukę przekrojową własnym wykonywalnym scenariuszem **X04**: niezapisany Select → ręczna zmiana → kopia → częściowy Refresh nazwy kopii → kopia kopii → EUR → PLN → usunięcie pierwowzoru → zapis/GET/SQL. Sprawdzono całe grupy snapshotów, pochodzenie i zachowanie niewybranych danych. Drugi dodatkowy przypadek charakteryzuje granice body. Oba przeszły w `cross-extra-verified.json` **2/2**. Ich źródła i surowe wyniki zachowano poza baseline; nie dopisano kopii dawnych testów do obowiązkowych rejestracji.

Zamknięte S6C-AUD-R01, S6D-AUD-R01 i S6D-AUD-R02 pozostają chronione istniejącą regresją. Nie stwierdzono ponownej utraty zatwierdzonej nazwy ani niewybranych grup w końcowych próbach. `calculator-source-diff.txt` potwierdza niezmienione formuły: różnica React od końca etapu 5 jest wydzieleniem identycznej granicy ilości do stałej, a nie zmianą algorytmu. Domain, exact i wspólne wektory nie otrzymały zmian wykonawczych 6E. Finansowe `sales-v4/B2`, cztery metody VAT i trzy warianty rabatu zachowano.

## 4. Migracje i zgodność danych

`compatibility-final` oraz uzupełniający `compatibility-rich-fields` zawierają źródła helperów, obrazy tabel, wyniki, backup i dowody cleanup. Syntetyczny fixture obejmował Draft/Approved/Issued, historię, replay, rezerwacje numerów, wersje i snapshoty zatwierdzenia. Porównano **44 dawne tabele i 371 wierszy** po wszystkich starych kolumnach. Przejścia 25→23→24→25→23→25, a w bogatszym wariancie dodatkowo 25→24→25, zachowały ich obrazy. Końcowo **25 migracji**, model zgodny, bez pending model changes. Historyczne migracje pozostają niezmienione.

Bogatszy wariant zawiera trzy niepuste dawne ProductCode (`LEGACY-0/1/2`) oraz produkt o pasującym kodzie istniejący już w schemacie 24. Po migracji 25: **3 zachowane kody, 1 dopasowany produkt, 0 automatycznych źródeł** (`legacy-code-no-backfill.json`). Brak wiązania po kodzie/nazwie został sprawdzony danymi, nie samym odczytem migracji.

Backup COPY_ONLY i odtworzenie wyłącznie własnej syntetycznej bazy potwierdziły zgodność porównywanych kolumn; backup bogatszego wariantu ma **9097216 B**. Bazy źródłowe i odtworzone usunięto. Ochronne odmowy Down **51160/51161**, przed utratą danych i DDL, ponownie przeszły w obowiązkowych ProductMigrationTests/ProductSourceSqlTests. Istniejące testy API/SQL i literalne wektory potwierdzają dawne JSON, snapshoty, replay i nowe round-trip.

Fixture starego schematu powstał z kompatybilnych syntetycznych danych obecnych helperów i kontrolowanego Down; **nie uruchamiano binariów starej aplikacji na starym schemacie**. Stan Issued jest fixture Domain, nie nowym wystawieniem ani transmisją KSeF. Nie wykonano operacji na bazie roboczej.

## 5. Pomiary PLAN-R05

Pełne próbki i warunki: `measurement-summary.json`, `catalog-metrics.json`, `catalog-performance-final`, `stage6b-measurements`, `stage6d-measurements` oraz źródła helperów. To lokalne pomiary funkcjonalne, **bez SLA**. Pierwsza próbka nie oznacza zimnego cache OS/SQL. Pomiary ciężkie wykonywano osobno; fazę wyboru stron oddzielono od resolve/apply i zapisu. Pamięć próbki procesu/JS, suma alokacji i szczyt procesu mają osobne znaczenie.

### P1 — kartoteka i SQL

**91 profili, 546 próbek**, jeden tenant 100000 produktów i dziesięć tenantów po 100; po pierwszej próbce pięć powtórzeń warm. **9 rzeczywistych planów SQL**. Odczyty stron 1/50/100: **8/8/8 rund repozytorium z testową autoryzacją** i **24/24/24 z rzeczywistą autoryzacją**; serwis **36** pozostaje obserwacją tej warstwy, nie nowym budżetem HTTP. Warm mediany dużego tenanta dla stron 1/50/100: repozytorium rzeczywiste **11,97/14,51/18,88 ms**, serwis **11,38/15,54/16,62 ms**. Dokładne code/GTIN, prefiks, literalny `%`, kolejność i granice stron sprawdzono niezależnie.

Strony 500 i 1000 po 100 produktów: mediany **36,33 / 58,45 ms**, po **24 rundy**, dokładna oczekiwana kolejność danych. Wzrost kosztu głębokiego OFFSET jest jawny; stała liczba rund nie oznacza stałej latencji.

### P2 — duży zapis i granice porcji

Świeże osiem profili .NET: 1/100/1000/10000 linii, jeden albo różne produkty. Dla 10000 różnych produktów: **517 rund SQL**, **100 partii blokad**, **1 ładowanie katalogu**, maksymalnie **2001 parametrów**, zapis **9297,97 ms**. To koszt partii i zapisu linii, a nie jedno zapytanie katalogu na każdą linię. Dla jednego produktu 10000 linii: **311 rund**, jedna partia blokad, zapis **8712,76 ms**. Granice utrzymania blokad obejmują większość zapisu (górne oszacowanie **9274,67 ms** dla różnych produktów); nie jest to gwarancja obsługi współbieżnego ruchu.

Największe w tych profilach: request **6890779 B**, odpowiedź **29915115 B**, suma alokacji zapisu **3327849632 B**. To suma alokacji, nie szczyt żywej pamięci. Osobna serializacja React Select 10000 linii **6862073 B** nie jest dowodem serwerowego przyjęcia syntetycznego digestu.

SQL compare na 100000 produktów: **12 prób** (1/200/201/1000, trzy powtórzenia), odpowiednio **1/1/2/5 porcji**, **20/20/40/100 poleceń EF**, **40/42/82/210 rzeczywistych rund SQL**. Porcja maksymalnie 200; żadnego obcięcia do pierwszych 200. Czas mierzy rzeczywisty serwis/SQL, bez HTTP; bytes sent/received nie są utożsamiane z rozmiarem DTO.

### P3 — rzeczywisty Select oraz Refresh i waluta

Dodatkowy rzeczywisty multiselect na 100000 produktach przeszedł **5/5 profili wewnątrz jednego przypadku pomiarowego** (`large-select-final-verified.json`, 1/1). Wykorzystano wyłącznie istniejący picker i widoczne kontrolki, bez wstrzyknięcia stanu React. Zapis SQL sprawdza każdą linię, liczbę różnych ProductId, nazwę, ilość, cenę i snapshot.

| Końcowe linie | Strony pickera | Zaznaczanie stron [s] | Resolve + atomowe apply [s] | Zapis [s] |
|---:|---:|---:|---:|---:|
| 1 | 0 | — | — | — |
| 100 | 2 | 2,103 | 0,193 | 0,457 |
| 202 | 5 | 4,993 | 0,297 | 0,464 |
| 1000 | 20 | 19,784 | 0,434 | 1,687 |
| 10000 | 200 | 193,905 | 2,944 | 31,459 |

Pierwsza linia jest osobnym poprawnym Select; brak stopera jej operacji nie jest zerowym czasem. Profil 202 zawiera **201 nowych produktów**: dwie porcje bulk ponad granicę 200, obok początkowej pojedynczej operacji. Profil 10000 zawiera 9999 nowych produktów i 200 stron; nie ma funkcji zaznaczenia całego katalogu. Zaznaczanie stron obejmuje automatyzację i pobieranie stron, nie sam czas resolve. Dla tej dużej ścieżki zapis trwał 31,459 s; to jedno jawne spostrzeżenie w innym fixture niż wcześniejsze 6D, bez ukrywania różnicy i bez ustanawiania SLA.

Dla wszystkich **10000 różnych produktów** pełna waluta PLN→EUR: lookup **4,146 s**, lokalne apply z obsługą kliknięcia/renderu **4,970 s**, zapis **8,210 s**, cały zmierzony od wyboru waluty do niezależnego potwierdzenia SQL **17,649 s**. Wszystkie 10000 linii mają cenę 3 Gross i snapshot EUR. Łącznie **101 wywołań resolve**: 51 dla początkowego i bulk Select oraz 50 dla waluty, wszystkie HTTP 200. Maksimum żądania zapisu **6245308 B**, resolve **99152 B**, najwyżej **27 renderowanych wierszy**. Próbka heap po apply **54862772 B**, szczyt working set własnego API całego dodatkowego zestawu **832524288 B**; żadne nie jest pomiarem szczytu pamięci konkretnej operacji. Każdy z pięciu dodatkowych profili wykonano raz; szersze powtórzenia zapewniają oddzielne istniejące profile 6D poniżej.

Pełne istniejące profile przeglądarkowe 6D: **8 profili × 2 powtórzenia = 16 obserwacji**, 1/100/1000/10000 linii, jeden/różne produkty. Maksima: compare **2761,22 ms**, pełny Refresh **5386,91 ms**, zapis **10073,57 ms**, waluta **5550,47 ms**; najwyżej **27 renderowanych wierszy**, request zapisu **6245313 B**, resolve **99152 B**. Zakres poszczególnych stoperów jest opisany w źródłach; nie sumuje się ich w rzekomą jedną operację ani nie utożsamia z nowym dodatkowym profilem pełnej waluty do SQL.

### P4 — grafy, limity i duże body

Grafy źródeł 2/32/256/1000/10000, po trzy powtórzenia: **15 próbek**. Pełny osiągalny graf jest zachowywany. Dla 10000 węzłów/40000 kroków żądanie zapisu **12981230 B**, resolve **12981138 B**: jawna odmowa klienta przed HTTP, **0 połączeń**, bez obcięcia grafu. Profile syntetyczne poniżej limitu mierzą transport/apply, nie dowodzą serwerowego przyjęcia spreparowanego digestu; prawidłowe receptury sprawdzają oddzielne API/SQL.

`extra-verified/body-boundaries.json`: dokładnie 8000000 B zapisu, 4000000 B resolve/compare i 256000 B produktu są przyjmowane; próby +1 B są odrzucane. **Cztery odpowiedzi wynoszą 500 zamiast normatywnego 413**: odziedziczone S6B-AUD-R03, bez uznania za zgodne HTTP. Syntetyczny produkt zawiera polski UTF-8, wielkości liczone w bajtach. Maksimum 10000 pozycji i wszystkie limity pozostają bez zmian.

### P5 — współbieżność i ograniczenia

Wykonano dotychczasowe deterministyczne bariery SQL, prawa do COMMIT, konkurencję cen/statusu/kodu, kontekstów i niezależnych produktów oraz rollback/cancel po części pracy. Nie dodano produkcyjnego testu obciążenia. Brak pomiaru długotrwałej przepustowości, globalnego p95/p99, izolacji szczytu pamięci każdej operacji ani częstotliwości produkcyjnych konfliktów. Aktualne wyniki potwierdzają sprawdzane granice i brak zaobserwowanego N+1 katalogu; nie są dowodem wszystkich harmonogramów.

## 6. REM-O01 / S6D-REAUD-R01

**Problem odtworzony i nadal nienaprawiony.** Kontrolowane UI: **12 normatywnych przypadków — 6 zaliczonych, 6 niezgodnych**, retries=0. Obejmują **80 gestów**: 40 dla szczegółów oraz po 20 dla duplikowania i usuwania, CPU1/CPU4. Przy dostarczeniu prawidłowej odpowiedzi preview w trakcie gestu utracono **40/40 pierwszych aktywacji**; po dostarczeniu preview przed gestem utracono **0/40**. Osobno: szczegóły 20/20 utraconych przy nakładaniu, duplikacja 10/10, usuwanie 10/10. Passive events i MutationObserver rejestrują odłączenie starego przycisku, nowy cel pointerup/mouseup i brak click na docelowej akcji. Kontrolowana przerwa 150 ms ustala warunek, więc **40/40 nie jest częstością produkcyjną**.

Każdą utratę zapisano przed diagnostycznym ponownym kliknięciem; **40/40 odzyskano**. Wszystkie 80 końcowych efektów zweryfikowano, bez niezamierzonych zapisów API. Najnowsza nazwa była zachowana; przy usuwaniu pozostawał nietargetowany wiersz, przy duplikacji prawidłowo powstawała oczekiwana kopia. Nie zaobserwowano samoczynnego usunięcia, podwójnego zapisu ani błędu finansowego. Dowód wpływu obejmuje teraz również **duplikowanie/usuwanie**, a nie wyłącznie szczegóły; audytor powinien ocenić ten rozszerzony, empirycznie zbadany zakres.

Naturalne rzeczywiste React–API–SQL: **trzy pełne serie po 20 operacji — CPU1, CPU4, CPU4; 60/60 pierwszych aktywacji i 60/60 zapisów z kontrolą SQL**, bez utraty kliknięcia. Pierwsza przerwana próba CPU1 jest zachowana oddzielnie (§9), nie jest wliczana do tych 60. Brak odtworzenia naturalnego w tych trzech seriach nie unieważnia historycznych odtworzeń ani nowych 40 kontrolowanych strat. Dokładne przypadki, zdarzenia, screenshoty i wyniki: `rem-summary.json`, `rem-controlled-final.json`, `rem-controlled-final/`, `rem-natural-rem.json`, `rem-natural-cpu1-verified.json`, `extra-rem/` i `extra-cpu1-verified/`. Szczegółowa analiza przyczyny i granic: `rem-cause-review.md`.

Źródłowy łańcuch przyczynowy: `useCalculation.ts` po 400 ms publikuje poprawny wynik preview przez setResult; `LineGrid.tsx` przelicza definicje kolumn zależne od results/state i tworzy nową funkcję cellRenderer akcji. AG Grid może wymienić poddrzewo przycisku pomiędzy down/up. Wtedy nie ma click i akcja nie następuje. Historyczny timeout był oczekiwaniem na nieotwarty panel, nie dziesięciosekundowym przetwarzaniem zapisu. R01 kolejności edytora i R02 snapshotów nie stabilizują tożsamości renderera.

Technicznie możliwa poprawka: stabilny komponent renderera z aktualnymi callbackami/prawami i prawidłowym odświeżaniem parametrów. Nie wymaga zmiany decyzji biznesowych, finansów ani usunięcia preview. **Nie wykonano poprawki**: zaakceptowany plan wymaga osobnego zlecenia napraw znanych Low. Samo usunięcie zależności useMemo grozi nieaktualnymi wartościami i prawami; wydłużenie timeoutu lub oczekiwanie na preview przed każdym kliknięciem nie naprawia utraty zdarzenia. Zakres osobnej poprawki powinien obejmować kontrolowane i naturalne gesty CPU1/CPU4, fokus/klawiaturę, wirtualizację, wszystkie zbadane akcje, zachowanie danych i praw, pełną regresję oraz niezależną weryfikację.

**Status pozostaje otwarty Low**, bez automatycznego zamknięcia ani zmiany klasy. Akceptacja nieblokowania 6D nie jest zgodą na pominięcie problemu przy odbiorze całego etapu 6. Nie ustalono częstości produkcyjnej ani dokładnego historycznego renderu; nowe kontrolowane próby nie rekonstruują dawnego harmonogramu.

## 7. Pełna obowiązkowa regresja i buildy

| Rozłączny zestaw | Baseline | Wykonano / zaliczono | Różnica | Surowy dowód w R |
|---|---:|---:|---:|---|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4786 | **4786/4786** | 0 | `dotnet/regression.trx` |
| GUS offline SafetyTests | 13 | **13/13** | 0 | `gus/offline.trx` |
| React | 1223 | **1223/1223** | 0 | `react-final.json` |
| Standardowy Playwright | 383 | **383/383** | 0 | `playwright-standard-full.json` |
| Rzeczywiste React–API–SQL | 67 | **67/67** | 0 | `real-vat.json` 4, `real-products.json` 13, `real-sources.json` 5, `real-stage6c.json` 17, `real-stage6d.json` 28 |
| **Razem** | **6472** | **6472/6472** | **+0** | `executed-official-cases.json`, `official-results-summary.json` |

Końcowe obowiązkowe zestawy: **0 błędów, pominięć i flaky**. Standardowy Playwright to jeden pełny przebieg, workers=1, retries=0, 383 pojedyncze wykonania; rzeczywiste zestawy również bez automatycznych retry. .NET trwał około 23 min 4 s; standardowy Playwright około 13,3 min. 13 quota SQL jest wewnątrz 4786 dzięki GusQuota.Sql.runsettings; osobne GUS offline 13 nie jest drugim liczeniem quota. Nie wyłączono projektu Windows ani testów współdzielonych. Nie uruchomiono live ManualTests.

`case-multiset-differences.json` jest pustą tablicą: dokładnie ten sam multizbiór nazw/liczności co zaakceptowane 6D, bez usuniętych, zastąpionych lub zdublowanych przypadków. **0 nowych obowiązkowych rejestracji, 0 zmodyfikowanych i 0 usuniętych istniejących testów.** Nowe wykonywalne próby dowodowe są w R, poza baseline. Wcześniejsze audytowe 81/81 i 22/25 z 6D pozostają historyczne i nie są doliczane.

Build rozwiązania, helperów, React/TypeScript, diagnostyka sekretów i licenses:check przeszły. Build rozwiązania zgłosił **11 odziedziczonych ostrzeżeń** (NU1510, CS8765, CS8602, CA1416, xUnit2031); zachowano log. Użyto NuGetAudit=false jak w istniejącym przebiegu, więc nie jest to nowy audyt podatności zależności. Nie zmieniono zależności. Statyczny HTML `official-results.html` agreguje TRX/JSON; nie jest natywnym raportem kroków HTML Playwright. Surowe JSON, trace i zrzuty niepowodzeń pozostają dostępne.

## 8. Pozostałe odziedziczone ustalenia

| Ustalenie | Stan po E0–E6 | Dalsza obsługa |
|---|---|---|
| S6D-REAUD-R01 / REM-O01 | Otwarte Low; przyczyna i odtwarzalność zbadane, bez poprawki | Osobne zlecenie naprawy albo jawna decyzja dla całego etapu po ocenie niezależnego audytora |
| S6B-AUD-R03 | Otwarte Low; ponownie potwierdzone 500/413 na czterech granicach | Osobna decyzja o poprawce; limity i odmowa nadmiarowego body zachowane |
| OPT1-AUD-R01 | Otwarte Low; marker/interceptor i objęte zapytania bez zmian w 6E | Zachowany warunek ponownej analizy przy zmianie EF Core lub zapytań; zielone testy nie zamykają ograniczeń rozpoznawania kształtu SQL |
| 4C-REAUD-R01 | Otwarte Low; finanse i blokada approve zachowane | Wznowienie przy osobno zleconym 4B-B, które pozostaje Deferred |

WPF pozostaje wycofany z rozwoju i obowiązkowej regresji; problemy schowka/fokusu nie są naprawione. Nie rozszerzono etapu o kursy, raty, autosave/lease, rabaty globalne lub nowy proces wystawiania. [OpenFindings](OpenFindings.md) zachowuje identyfikatory, źródła i warunki dalszej obsługi. Nie otwarto ponownie formalnie zamkniętych ustaleń 6A–6D.

## 9. Niepowodzenia pośrednie, odstępstwa i granice dowodu

Wszystkie logi, exit codes, częściowe JSON i źródła wcześniejszych wersji zachowano (`execution-issues.md`, `harness-versions`, `extra-execution-attempts.json`). Pełny rejestr dodatkowych wywołań obejmuje 21 wykonanych rejestracji: 12 zaliczonych, 6 niezgodnych REM oraz 3 nieudane próby własnego harnessu (pierwszy naturalny CPU1 i dwa multiselect). Osobno zachowano starty z 0 wykonanych przypadków. Te liczby nie są nowymi rejestracjami baseline. Nieudane próby dodatkowe nie są ukrywane ani zastępowane sumą zielonych podzbiorów:

1. Pierwszy helper zgodności miał nieutworzony katalog output; zapis proof i cleanup zawiódł. Finally wykonuje DROP przed zapisem cleanup. GUID tej pierwszej bazy nie został zapisany: to rzeczywiste ograniczenie dowodu. Późniejszy odczyt metadanych LocalDB oraz poprawne pełne wykonania są oddzielnymi dowodami, nie odtworzonym proof pierwszego wywołania. Nie usuwano nieznanych baz. Wstępny zbiorczy odczyt metadanych LocalDB był już podczas .NET, więc nie jest idealnym globalnym obrazem sprzed wszystkich prób.
2. Pierwsze Cross/large Select nie wystartowały przez bare import z katalogu artifacts; controlled REM nie wystartował przez cwd serwera, następnie przez połączenie dwóch konfiguracji webServer. Poprawiono wyłącznie własne importy i konfigurację, bez zmian aplikacji/zależności. Jedna próba Node zatrzymała się przed przypadkami na sandbox spawn EPERM; ponowiono w dozwolonym szerszym środowisku.
3. Pierwszy naturalny CPU1 odczytał innerText bez czekania na commit renderu; zrzut/error-context już pokazują właściwą nazwę. Oddzielny przebieg użył standardowego oczekiwania na tę samą oczekiwaną nazwę, bez czekania na preview; ukończył 20 operacji. Oryginał i jego trace zachowano. To nie jest dowód utraty nazwy ani wymazanie nieudanej próby.
4. Dodatkowy multiselect 202 najpierw zaznaczył 249 zamiast planowanych 201 nowych produktów; kolejne wywołanie próbowało użyć checkboxa poza zwirtualizowanym DOM. Poprawiono arytmetykę i użycie widocznych kontrolek, zachowując oczekiwane liczby i niezależne pełne asercje SQL. Bez wstrzyknięcia stanu React. Wszystkie wcześniejsze wyniki pozostały osobno.
5. Duże dodatkowe Select i badanie REM uzupełniano po pełnej regresji, ponieważ ujawniły powyższe błędy własnych helperów. Źródła aplikacji i wszystkich istniejących testów pozostały bajtowo identyczne; nie było podstaw do ponownego 6472 tylko po zmianie helpera poza zestawem. Jest to odstępstwo kolejności E4/E5, nie inne wydanie aplikacji.
6. Pierwsza kontrola pochodnych metadanych pomyliła PowerShell array.Count z polem count każdego profilu; zapisano wynik `execution-gates-first.json`, poprawiono jawny wybór pól, bez ponawiania poprawnych pomiarów. Parser-only kontrola nowego skryptu dokumentacji wymagała UTF-8 BOM dla Windows PowerShell 5; poprawiono przed jego wykonaniem. Pierwsza komenda indeksowania miała błąd składni, po czym użyto jawnego Index-Contracts.ps1. Get-PSDrive pokazał błędne 0 wolnych bajtów, a CIM odmówił dostępu; użyto działającego DriveInfo. Warunki dyskowe zapisano, bez usuwania cudzych danych. Część historycznych metryk ma inne fixture/stopery; nie wyznaczono procentowej regresji latencji z nieporównywalnych prób.

Znane normatywne niezgodności REM oraz HTTP 500/413 są jawnie oddzielone od zielonej obowiązkowej regresji. Nie podwyższano timeoutów aplikacji, limitów ani nie osłabiano istniejących asercji. Przerwa 150 ms w kontrolowanym geście jest warunkiem eksperymentu, nie obejściem użytkowym. Nie ma gwarancji kompletności wszystkich wariantów produkcyjnych ani audytu niezależnego w tej sesji.

## 10. Zmiany, zachowanie dowodów i cleanup

**Brak zmian kodu produkcyjnego, istniejących testów, schematu, migracji, zależności i formalnego baseline.** Nowe źródła pomiarowe i dodatkowych prób, konfiguracje, skrypty wykonania, raporty i obrazy danych są w R. Nie są podawane jako nowe trwałe rejestracje baseline. Zamrożone 1278 źródeł oraz pięć kluczowych binariów pozostają w `frozen-source` / `frozen-binaries`; manifesty umożliwiają identyfikację badanego stanu również po usunięciu kopii operacyjnej.

Dokumenty zmienione/nowe w katalogu roboczym:

- `AGENTS.md` — aktualny status wykonawcy i punkt zatrzymania.
- `docs/XKSEF_CONTEXT.md` — status realizacji, ograniczenia i raport.
- `docs/Stage6Acceptance.md` — 6E wykonane E0–E6, bez akceptacji.
- `docs/Stage6ProductCatalogImplementationPlan.md` — aktualizacja punktu realizacji.
- `docs/Stage6ProductCatalogAnalysis.md` — aktualizacja statusu, zachowana analiza.
- `docs/OpenFindings.md` — nowe dowody, wszystkie cztery ustalenia nadal otwarte.
- `docs/Stage6EImplementationPreparation.md` — zapis akceptacji planu i wykonania E0–E6, zachowana treść planu.
- `docs/Stage6EImplementation20261226.md` — niniejszy raport.

Cleanup zakończony: **13 własnych hostów/keyringów nie istnieje**, **18 nazw baz z zachowanymi proof zweryfikowano jako nieistniejące**; porty 7183/4173 bez listenerów po runtime. Brak GUID pierwszej nieudanej próby helpera pozostaje ograniczeniem opisanym w §9; nie jest dopisany do udokumentowanej liczby baz. Zarchiwizowano 1278 źródeł i pięć kluczowych binariów. Usunięto wyłącznie dokładnie zweryfikowaną własną kopię `artifacts/s6e-current/checkout`, po odłączeniu junction; oryginalne node_modules, starszą kopię i historyczne dowody zachowano. Własne backupy syntetyczne pozostają dowodami, nie aktywnymi bazami. Szczegóły: `cleanup-final.json`, `ports-after-runtime.json`, proof/cleanup poszczególnych zestawów i `archive-runtime.log`. Końcowo około **15.49 GiB** wolnego miejsca.

`preservation-verification.json` potwierdza niezmienione historyczne manifesty dowodów 6D: implementacja **3764/3764**, audyt **421/421**, poprawki **435/435**, reaudyt **426/426**, a także **688/688** wpisów własnego wejściowego manifestu historycznych plików. Zmiany wejściowych źródeł ograniczają się do jawnie wskazanej dokumentacji; aplikacja i istniejące testy bez zmian. Historyczne raporty odbioru 6A–6D nie są przepisywane. `evidence-manifest.json` obejmuje wszystkie bieżące dowody poza samym sobą; `final-source-manifest.json` identyfikuje końcowe pliki repozytorium. Stan Git oraz wynik kontroli whitespace zapisano osobno; staging pusty, HEAD/origin bez zmian.

## 11. Gotowość do następnego zlecenia

Materiał E0–E6 nadaje się do **osobno zleconego niezależnego audytu całego etapu 6**. Audytor powinien sprawdzić pełny zakres 6A–6D/6E, własne dowody REM i czterech otwartych Low, rozdzielone metryki dużych operacji oraz ograniczenia cleanup pierwszego helpera. Rekomendacja przekazania do audytu nie oznacza rekomendacji formalnego odbioru bez oceny tych ustaleń.

Do decyzji właściciela pozostają: osobne zlecenie E7 oraz dalszy los REM-O01 i innych Low po niezależnej ocenie — osobna poprawka/reaudyt lub jawna akceptacja ryzyka dla całego etapu. Nie wystąpiła potrzeba zmiany zaakceptowanych decyzji biznesowych, UX lub architektury. **Praca zatrzymana po E6; E7, E8 i E9 niewykonane. Oczekiwanie na osobne zlecenie niezależnego audytu.**
