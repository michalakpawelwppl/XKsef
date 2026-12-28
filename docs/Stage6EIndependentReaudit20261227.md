# Etap 6E — niezależny reaudyt E9 po E8

**Zlecenie: 2026-12-27. Wykonania i finalizacja: 2026-12-27–28 UTC. Nazwa pliku zachowana zgodnie ze zleceniem.**

**Rekomendacja warunkowo pozytywna. Końcowa obowiązkowa regresja audytora: 6507/6507, +35 do formalnego baseline 6472/6472, bez jego zmiany.** Pierwszy pełny standardowy Playwright miał **402/409**; osobny kompletny przebieg na niezmienionym kandydacie uzyskał **409/409**, retries=0. Pierwszych niepowodzeń nie usunięto ani nie zaliczono wstecz.

**S6E-AUD-R01, naprawa renderera REM-O01 / S6D-REAUD-R01 i poprawka poziomego paska E8-UI-O02 mają pozytywne niezależne potwierdzenie; rekomenduję ich zamknięcie przez właściciela. S6E-AUD-R02 pozostaje otwarte Low. Nowe ustalenie S6E-REAUD-R01: Low, otwarte, dotyczące powtarzalności czasowej przygotowania/teardown UI.** Nie wykryto nowego Critical, High ani Medium. Nie wykazano nowej utraty danych, obejścia izolacji tenantów lub uprawnień.

Formalna akceptacja 6E i zamknięcie całego etapu 6 wymagają decyzji właściciela, obejmującej pozostawienie R02, nowego Low, trzech odziedziczonych Low i ograniczeń tego raportu. **Audyt nie przyjmuje ryzyka za właściciela, nie dokonuje odbioru, nie aktualizuje baseline i nie zamyka formalnie ustaleń.**

## 1. Stan wejściowy i granice niezależności

Zweryfikowano gałąź `master`, HEAD i lokalny `origin/master`: **`00647bad23de62d96ed0078e4e3b38c92b908b86`**. Ostatni formalny odbiór to 6D; 6A–6D pozostają zamknięte, 6E i cały etap 6 nieodebrane. Nie wykonywano fetch ani sprawdzenia aktualnego stanu serwera origin. Staging był pusty i nie był modyfikowany.

Zastano dziesięć zmienionych śledzonych plików oraz dwanaście nieśledzonych plików E0–E8. Obejmują sześć dokumentów statusowych, cztery istniejące pliki implementacji, nowy komponent LineActions, cztery nowe pliki testów, narzędzie indeksu z testami i dokumentację 6E. Są to zastane zmiany wykonawcy. Nie traktowano ich jako zatwierdzonego commita ani jako formalnego odbioru.

Podstawy: [plan 6E](Stage6EImplementationPreparation.md), [E7](Stage6EIndependentAudit20261226.md), [E8](Stage6ERemediation20261227.md), [plan etapu 6](Stage6ProductCatalogImplementationPlan.md), dokumenty E0–E6 i odbiory 6A–6D, A1–A6 oraz PLAN-R01–R05. Zlecenie zachowano w `authorization-request.txt`.

Dowody własne: [artifacts/stage6e-reaudit-20261227](../artifacts/stage6e-reaudit-20261227/README.md), dalej **R**. Ścieżki bez prefiksu w tym raporcie odnoszą się do R. To lokalne ignorowane artefakty; nie ma ich w czystym klonie Git.

Utworzono nową kopię **1289 plików**, bajtowo zgodną **1289/1289** z manifestem przekazania E8. Buildy wykonano od nowa, bez przejmowania DLL wykonawcy. Współdzielono istniejące node_modules przez jawną junction. Zabezpieczono **6946** zastanych plików historii E0–E8. Końcowa kontrola wykazała **1289/1289 niezmienionych źródeł wejścia i 6946/6946 niezmienionych plików historycznych**.

Jest to odrębna sesja audytowa po implementacji. Niezależność obejmuje analizę przyczyn, surowych danych, źródeł i asercji, świeże buildy/regresję oraz własne próby. Nie oznacza osobnego środowiska sprzętowego, niezależnej instalacji zależności ani ponownego napisania całego oracle finansowego. Helpery hosta/SQL i część prób E7/E8 wykorzystano po przeglądzie. Ich historyczne nazwy zawierające `independent` nie stanowią dowodu autorstwa audytora E9. Własne scenariusze i oczekiwania uzupełniają te ponowienia.

Środowisko: Windows, Debug, .NET target 10, Node **22.15.0**, npm **10.9.2**, LocalDB **15.0.4382.1**. Próby obciążenia przeglądarkowego działały przy RCSI off; trwałe osiem wariantów SQL obejmuje RCSI i MARS on/off. CPU1/CPU4 oznacza CDP throttling renderera 1×/4×, nie liczbę rdzeni ani obciążenie SQL. Każdy rzeczywisty host miał nową syntetyczną bazę, własny PID i keyring, blokadę outbound oraz kontrolę rzeczywistego procesu i wyłącznych sesji SQL. Etykieta `stage6c-implementation` w proof pochodzi z niezmienionego guarda, nie z użycia historycznej bazy.

## 2. Indeks dowodów — S6E-AUD-R01

Niezależna kontrola objęła [nowy indeks](Stage6EEvidenceIndex20261227.json), rzeczywiste definicje w dokumentach, oryginalny indeks, obie poprawione macierze E8 i surowe raporty E0–E6. Nie oparto wyniku na agregatach wykonawcy.

| Kontrola | Wynik |
|---|---:|
| Inwentarz kontraktów | 61/61, bez duplikatów/braków |
| Dokładne definicje | 53 |
| Indywidualne doprecyzowania właściciela PLAN6C/PLAN6D | 8 |
| Skorygowane lokalizacje wobec starego indeksu | 22 |
| Macierz wymagań | 37 wierszy / 6321 asocjacji |
| Macierz przekrojów | 13 wierszy / 4849 asocjacji |
| Niezgodności tekstu, lokatorów, źródeł, wyników i liczników | **0** |

B2/B6 wskazują właściwe definicje, a nie fragment SHA. D0–D7 wskazują nagłówki pakietów; C-F01/F02/F06/F10 właściwe wiersze. Osiem doprecyzowań ma indywidualny marker i znaczenie w jawnej grupie decyzji, bez udawania samodzielnej definicji tabelarycznej.

Lokatory rozstrzygają konkretne wykonania: executionId TRX, ID Playwright lub dokładny JSON Pointer React. Sprawdzono nazwy, statusy, dostępne czasy i pliki runnera, źródła nawigacyjne oraz brak dwukrotnego użycia rekordu w pojedynczym wierszu. Historyczne ścieżki checkout w surowych raportach zachowano jako autentyczne metadane; aktualne `sourceDocument` prowadzi do istniejącego źródła. Asocjacje nakładają się i nie zwiększają liczby testów. Ich zgodność techniczną uzupełnia przegląd odpowiednich asercji i ograniczeń, nie sam selektor nazwy.

Manifesty odczytano ponownie: E0–E6 **2137/2137**, E7 **1839/1839**, E8 **2540/2540**. Stary indeks, niepowodzenia, timeouty, prototypy i historyczne surowe wyniki pozostają zachowane. Cztery testy narzędzia indeksu przeszły **4/4**, poza regresją aplikacji.

Dowody: `independent-evidence-verification.json`, `raw-original-trx.json`, `e8-handoff-comparison.json`, `index-tests.log`, `final-preservation.json`. **Rekomendacja: zamknąć S6E-AUD-R01.** Nie usuwa to odrębnych historycznych ograniczeń dossier, m.in. niepełnego dowodu pierwszego helpera E0.

## 3. Niezależna ocena obu mechanizmów SQL

Przejrzano GetAsync, mapowanie Parties, interceptor, protokół autoryzacji/blokad, executor operacji, ProductWriteGuard i kontrolery. Odczyt XML potwierdził **dwa grafy S/X na PK_SalesInvoiceParties** i **odrębny graf S/IX stron SalesInvoiceLines**. Fizyczne zawinięcia transportu sqlcmd usunięto wyłącznie we własnym parserze przed dekodowaniem JSON; oryginalne pliki nie zostały zmienione.

| Mechanizm | Przyczyna potwierdzona grafem | Ocena poprawki |
|---|---|---|
| Parties | Dwie transakcje posiadają X na własnych wierszach; późniejszy split JOIN czyta klucze drugiej transakcji | Osobny parametryzowany odczyt przez istniejący prefiks indeksu TenantId/SalesInvoiceId usuwa ten dostęp do cudzych niezatwierdzonych wierszy |
| Lines | Odczyt z FORCESEEK nadal żądał S na stronie danych z IX drugiego zapisu | ROWLOCK zmienia początkową granulację odczytu; obejmuje także Parties, Participants i TaxSummaries. Usuwa żądanie strony S w odtworzonej ścieżce, bez zastępowania naprawy retry |

Parties ma pojedynczy konwertowany JSON Data, nie pominięte owned tabele. Zachowano pełną materializację agregatu, predykaty tenanta/dokumentu, tę samą transakcję i końcową kontrolę RowVersion. Osobny odczyt zastępuje zapytanie split; nie dodaje odczytu na pozycję. Gałąź innych providerów zachowuje Include Parties. SQL używa parametrów GUID i stałej nazwy indeksu.

Protokół nadal pozyskuje: autoryzację → operację → dokument/nagłówek → wymagane serie/liczniki → ustawienia/publikację → uporządkowane produkty → DML/historię/wynik → ponowną autoryzację → COMMIT. Własny odczyt używa S dokumentu, a ambient transaction mogąca zapisywać — X od początku. Nie dodano globalnego X tenanta dla operacji biznesowych, zmiany izolacji, NOLOCK, wcześniejszego COMMIT, nowych retry ani nowych deadline. Administracyjny X autoryzacji pozostaje odrębną istniejącą ścieżką.

FORCESEEK ogranicza plan i uzależnia od wskazanego istniejącego indeksu. ROWLOCK nie wyłącza eskalacji i może blokować klucze indeksu zamiast fizycznych wierszy. Dlatego pozytywny wynik dotyczy usunięcia odtworzonych mechanizmów w sprawdzonych planach, nie matematycznej gwarancji braku każdego deadlocka. Koszt blokad, materializacji, logu i ochrony różnych produktów nadal rośnie z rozmiarem dokumentu. [Semantyka hintów Microsoft](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver17), [eskalacja blokad](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/performance/resolve-blocking-problems-caused-lock-escalation).

Trwałe osiem wariantów odczytu niepowiązanego dokumentu przeszło świeżo w pełnej regresji. Historyczne red **4 pass / 4 fail** przy RCSI off i green **8/8** są zgodne z mechanizmem; czterech pass RCSI on przed poprawką nie podawano jako reprodukcji błędu. Odrzucony prosty prototyp drugiego cyklu przechodził przed poprawką i słusznie nie jest jego dowodem red. Właściwy kontrprzykład stanowi rzeczywisty graf S/IX i POST, a trwałą ochronę — duży test równoległy.

Dowody: `historical-deadlock-review.json`, `IndependentSourceReview.md`, źródła zastanego E8, `regression/dotnet/regression.trx`, `regression/real-stage6d.json`, `extra-load/party-plans.json`. Cached plan Parties potwierdza indeksowany dostęp; nie przedstawia liczników runtime.

## 4. S6E-AUD-R02 — ocena oddzielna

### A. Writer i HTTP 409

**Kontrolowany 409 jest w zbadanym przypadku poprawną odmową techniczną, a nie dowodem zmiany wersji produktu ani nowym błędem API.** S05 dopuszcza kontrolowany konflikt lock/deadlock zgodnie z istniejącymi kodami. Konflikt bieżącego stanu zasobu, po którym klient może świadomie ponowić żądanie, mieści się w semantyce [HTTP 409](https://www.rfc-editor.org/rfc/rfc9110.html#name-409-conflict).

ProductWriteGuard uzyskuje Exclusive przed odczytem i DML produktu. Zwrot -1 z sp_getapplock po 10000 ms jest przekładany na ProductVersionConflict; transakcja jest zwalniana. To inna ścieżka niż SQL 1205/1222 lub -2 w executorze faktury, klasyfikowane jako ConcurrencyConflict. Sam status 409 nie rozróżnia tych przyczyn. [Kody i własność blokad sp_getapplock](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql?view=sql-server-ver17).

Własna końcowa kontrola: rzeczywisty niezakończony Shared jednego produktu, **29 próbek oczekiwania APPLICATION/X z LCK_M_X**, **409/ProductVersionConflict po 10,357 s**, identyczne SQL Data/Name/RowVersion/UpdatedAt po odmowie. Po zwolnieniu blokady ten sam payload i stara, nadal aktualna wersja dały **200**. Ponowienie po tym sukcesie ze starą wersją dało **409**; odczyt zachował nową wersję i dokładną cenę 10. Obcy tenant otrzymał **404**. Cały końcowy przypadek **1/1**.

W osobnej trzyrundowej próbie writer uruchomiono po zaobserwowaniu **obu pełnych zestawów Shared dla 10000 produktów**. Trzy odpowiedzi: **409**, czasy klienta **10,210 / 10,546 / 10,376 s**. Wszystkie chronione faktury i replay były poprawne. To potwierdza rzeczywistą ochronę źródeł do COMMIT i przejściową niedostępność writera, bez dowodu deadlocka lub częściowej mutacji produktu.

ProductDialog zachowuje formularz po 409, umożliwia wczytanie bieżącego produktu i świadome ponowienie, bez automatycznego overwrite. Nazwa ProductVersionConflict pozostaje diagnostycznie szersza od samej zmiany RowVersion; jest to istniejące zachowanie opisane w E8. Przy utracie odpowiedzi po możliwym COMMIT należy rozstrzygnąć wynik; nie wolno utożsamiać braku odpowiedzi z rollback. Dla faktur istniejący OperationId/payload i rejestr wyniku zapewniają drogę uzgodnienia/replay; ich regresja również przeszła.

Dowody: `extra-writer-completion/writer-conflict.json`, `extra-load/concurrent-save.json`, asercje i kod ProductWriteGuard/ProductRepository/ProductClient/ProductDialog. Pierwszy własny przypadek pozostał failed przez błędne literalne porównanie `10` z `10.00000000`; jego pozytywnych kroków nie uznano za pass całego przypadku. Uzupełnienie porównuje dokładne wartości bez Number i kontroluje pozostałe pola oraz SQL.

### B. Historyczny timeout E8

Uzyskano **nowe niezależne dane systemowe**, których nie dostarczała sama dodatnia seria wykonawcy:

| Zdarzenie UTC 2026-12-27 | Dowód |
|---|---|
| 10:28:04,174 — początek przypadku | surowy wynik E8 |
| 10:33:05,206 — ostatni checkpoint, szósty profil w concurrent saves, brak wyników dwóch POST | zachowany JSON i metadane pliku |
| 10:33:24,570 — Kernel-Power 506, przejście do connected standby, przyczyna Lid | System Event Log, pełny XML |
| 11:03:54,595 — Kernel-Power 507, następnie 506, przejście stanów z powodu budżetu baterii | System Event Log |
| około 11:03:57 — zapis failed/timeout po 35,9 min czasu ściennego | surowy reporter i metadane |

Deadline 900000 ms przypadał wewnątrz tego okresu wstrzymania. Zdarzenia OS wyjaśniają ponad trzydziestominutową przerwę i obsłużenie przekroczenia limitu dopiero przy zmianie stanu systemu. **Nie ma podstaw, aby cały ten czas przypisywać przetwarzaniu SQL lub naprawionym cyklom.** Nie twierdzę jednak, że znam wyłączną przyczynę każdego opóźnienia przed wstrzymaniem. Nie zachowano wtedy oczekiwań nieukończonej pary, jej wyników HTTP ani końcowego obrazu jej operacji; baza została wcześniej usunięta. Danych tych nie rekonstruowano. Wynik tych dwóch historycznych operacji pozostaje nierozstrzygnięty, nie jest dowodem rollback ani poprawnego COMMIT.

Analiza źródeł i świeża regresja nie wykazały regresji atomowości, autoryzacji lub idempotencji. Nowa trzyrundowa próba E8 ukończyła się **1/1**, bez zmiany limitu, równoległości lub asercji. Brak powtórzenia samodzielnie nie zamyka obserwacji; istotne nowe uzasadnienie stanowią rzeczywiste zdarzenia OS, grafy, kod i bieżące wyniki.

Dowody: `power-e8-timeout.json`, `e8-timeout-file-timestamps.json`, `historical-timeout-analysis.json`, `e8-final-log-summary.json`, oryginalne E8 `sql-rowlock-stability`. Daty plików są dowodem wspierającym; nie zastępują danych OS i reportera.

### C. Niezależne serie równoległe i ich ograniczenia

| Wykonanie E9 | Początkowe POST | Końcowe sprawdzenie SQL/replay | Wynik całego przypadku |
|---|---:|---|---|
| Trwały przypadek w real-stage6d | 2×10000, oba 201 | wszystkie linie i replay, wersje bez zmian | pass w 29/29 |
| `extra-load`, katalog 100000, trzy rundy 1000/10000, po dwa zapisy równocześnie | **12/12 — 201** | **66000/66000 poprawnych pozycji**, 12/12 replay; brak końcowych transakcji i applocków produktów | **1/1 pass**, 6,7 min |
| `extra-load-independent`, dwa katalogi po 100000, trzy rundy jednego/dwóch tenantów; maksymalnie cztery równoczesne POST | **36/36 — 201**, odpowiedzi zawierają 198000 linii | **11 kompletnych profili: 32 dokumenty / 158000 pozycji SQL i replay**. Ostatni profil ma cztery 201, lecz nieukończoną końcową weryfikację | **timedOut**, nie pass |

Własna większa seria osiągnęła globalny limit **900000 ms** w fazie `verify` ostatniego profilu; czas przypadku wyniósł **902121 ms**. Nie zwiększono go i nie powtórzono próby z mniejszą współbieżnością. Poszczególne ostatnie cztery POST zakończyły się 201 po około **38,2–40,1 s**, przed globalnym deadline. Jest to limit sumy przygotowania, zapisów i weryfikacji wielu profili, bez dowodu piętnastominutowego zablokowania pojedynczego POST. Nie zaliczono nieukończonych kontroli ostatnich czterech dokumentów ani ich replay.

W kompletnej trzyrundowej próbie E8 ring buffer XE: **eventCount=0, droppedCount=0, truncated=0**. Większa własna próba: **0 xml_deadlock_report i 29 lock_escalation**, droppedCount=0, truncated=0. Sesja była globalna dla instancji; bez zachowanej mapy obiektów usuniętej bazy nie przypisuję poszczególnych eskalacji konkretnym zapytaniom aplikacji. Sam ROWLOCK nie jest zakazem eskalacji.

Pierwsze wersje własnego zewnętrznego obserwatora miały błąd opcji sqlcmd i konflikt współdzielenia pliku logu z czytelnikiem. Zachowano błędy i częściowe próbki. Wewnętrzne checkpointy są odrębnym źródłem, a końcowy obserwator zapisuje niezmienne pliki próbek. W powtórzeniu E8 działał przez pełną serię, także po starcie writera. Nie deklaruję nieprzerwanej zewnętrznej obserwacji całej większej próby.

Pomiary obejmują seed SQL, resolver, rzeczywiste POST, SQL i replay; nie są 100000 operacjami tworzenia produktu przez API. Obserwacja wnosi narzut i może pokazywać inne zapytania diagnostyczne. Maksymalna współbieżność czterech żądań nie dowodzi obsługi 10000 równoczesnych użytkowników. Próbki WorkingSet nie są szczytowym managed heap, a lokalne czasy nie są SLA ani porównaniem procentowym z E8.

**Osobna rekomendacja R02: pozostawić otwarte Low.** Dwa odtworzone mechanizmy mają pozytywną ocenę poprawki; 409 writera jest uzasadnioną, atomową odmową. Pozostają luka historycznego wyniku dwóch operacji, nieukończone końcowe kontrole większej serii oraz ograniczenia dowodu przy eskalacji i docelowym obciążeniu. Nie są one dowodem nowej korupcji lub automatycznie nieprawidłowego 409. Nie blokują technicznej rekomendacji przy jawnej decyzji właściciela o pozostawieniu tych ryzyk.

## 5. REM-O01, fokus i ostatnia pozycja

Przegląd kodu potwierdza mechanizm stabilizacji: stały typ LineActions zastępuje odtwarzaną funkcję renderera; bieżący kontekst zawiera aktualne callbacki, prawa i stan. Handler znajduje aktualny wiersz po ID. Nie zamrożono starej nazwy ani uprawnień, nie usunięto preview i nie dodano aktywacji na down/up obok natywnego click. Disabled/busy/limit są aktualizowane, a mutacje sprawdzają najnowszy stan.

Zweryfikowane surowe red E8: **40/40 strat myszy przy overlap**, **0/43 strat w kontrolach**, 83 zapisane obserwacje z trzema jawnymi powtórzeniami; **6/6 strat Spacji**. Zachowano timeout beforeunload i pozostałe błędy helperów. Zgodne green zawiera 80 pointer + 12 keyboard bez strat pierwszej aktywacji. Nie potraktowano odzyskującego kliknięcia jako zaliczenia: końcowa asercja trwałego testu wymaga zera strat pierwszego gestu.

W E9:

- końcowy pełny standardowy Playwright wykonał wszystkie 24 trwałe przypadki gestów i dwa duże przypadki; pierwszy gest, Space/Enter, fokus szczegółów, ARIA, Tab/Shift+Tab i dane są sprawdzane przez właściwe asercje;
- rzeczywiste naturalne próby trzech akcji przy CPU1/CPU4: **60/60 pierwszych aktywacji, 60/60 poprawnych końcowych zapisów z kontrolą SQL**, bez bramkowania preview;
- własne końcowe **8/8**: 40/10000 linii, viewport 1600×1000 i 800×600, CPU1/CPU4, dwa jednocześnie rozwinięte końce dokumentu, powrót po wirtualizacji, edycja pola szczegółów i nazwy, resize, wielokrotne otwieranie/zamykanie, natywne akcje, Tab i zachowanie wszystkich ID/nazw w zapisie;
- ograniczony DOM i dostępność środka ostatniego przycisku sprawdzono hit-testem oraz rzeczywistą aktywacją. Nie użyto force-click, ukrycia paska lub zmiany współrzędnych kliknięcia na odsłonięty skrawek.

Pierwsze własne serie miały **3/8** i **4/8**. Ślady rozdzielają dwie pomyłki przygotowania: sticky footer nad celem oraz przewijanie window zamiast rzeczywistego `.workspace`. W drugim przebiegu cztery cele miały środek y=621,3 przy wysokości viewportu 600 i null z elementFromPoint. Końcowy helper przewija właściwy kontener nad stopką, zachowując ścisły hit-test. Obydwa pierwsze wyniki, screenshoty, trace i wersje źródeł są zachowane; aplikacji ani istniejących testów nie zmieniono.

Zasłanianie przez poziomy pasek miało odrębną przyczynę niż wymiana renderera i stopka helpera. Ograniczony CSS umieszcza overlay scrollbar w normalnym układzie. Historyczne identyczne red/green CPU1/CPU4 **0/2 → 2/2** są zgodne z tą przyczyną. Świeże trwałe przypadki i własne hit-testy na ostatniej pozycji potwierdzają naprawę w sprawdzonym środowisku.

Dokładnego renderu pierwszego historycznego timeoutu 6D i częstości produkcyjnej nie odtworzono. Historyczne ślady oraz kontrolowane preview potwierdzają mechanizm utraty gestu; nowe niepowodzenia przygotowania przed gestem nie są automatycznie tym samym błędem. Nie badano dotyku i innych silników przeglądarki. Utrzymanie fokusu szczegółów i zakończenie Spacji na tym samym przycisku nie oznaczają pozostawienia fokusu na elemencie po jego prawidłowym usunięciu.

**Rekomenduję zamknięcie REM-O01 / S6D-REAUD-R01 oraz E8-UI-O02 w sprawdzonym zakresie.** Nowe Low z §8 pozostaje osobną obserwacją czasową, nie deklaracją powrotu mechanizmu wymiany przycisku.

## 6. Pełna obowiązkowa regresja i jakość +35

| Rozłączny zestaw | Formalny baseline | Surowe E8 | Pierwsze E9 | Końcowe E9 |
|---|---:|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4786 | 4794/4794 | 4794/4794 | **4794/4794** |
| GUS offline SafetyTests | 13 | 13/13 | 13/13 | **13/13** |
| React | 1223 | 1223/1223 | 1223/1223 | **1223/1223** |
| Standardowy Playwright | 383 | 409/409 | **402/409** | **409/409** |
| Rzeczywiste React–API–SQL | 67 | 68/68 | 68/68 | **68/68** |
| **Razem** | **6472** | **6507/6507** | **6500/6507** | **6507/6507** |

Rzeczywiste konfiguracje: **4 VAT + 13 produkty + 5 źródła + 17 6C + 29 6D**. Końcowe zestawy mają 0 pominięć, błędów globalnych i runnerowych flaky; po jednym wyniku przypadku, retries=0. Standard końcowy to **jeden pełny przebieg 409**, 20,9 min, bez składania wyników pojedynczych testów. .NET trwał około 40 min. Są to czasy konkretnych runnerów, nie SLA.

Pierwszy standard trwał 11,7 h czasu ściennego. System Log potwierdza standby 2026-12-27 19:02:55, następnie hibernację i wznowienie 2026-12-28 około 06:07:24 UTC. Dwa długie timeouty pokrywają te przerwy. Pozostałych pięciu opóźnień nie uznano za wyjaśnione samym snem. Wszystkie siedem pierwszych wyników i ślady zachowano. Tymczasowy execution-state helper ograniczał później automatyczne usypianie hosta, bez zmiany planu zasilania, zachowania pokrywy, timeoutów aplikacji/testów lub równoległości.

Powtórzono wyłącznie cały niezgodny zestaw standardowy. Pozostałe kompletne zestawy zachowują własne świeże wyniki na tym samym niezmienionym kandydacie. Nie było zmiany źródeł wymagającej ponownego builda lub ponawiania poprawnych zestawów.

Własny odczyt surowych raportów wykonawcy potwierdził 6507/6507. Porównanie multizbiorów nazw/plików/rejestracji: **+35, 0 usuniętych lub przemianowanych** wobec 6472, zarówno dla E8, jak i E9. Nie zmieniono żadnego z **264 istniejących plików testów**. WPF zachowano w repozytorium i wyłączono dokładnie zgodnie z decyzją właściciela; nie wyłączono całego projektu ani współdzielonych testów.

| Nowa trwała ochrona | Rejestracje | Ocena jakości |
|---|---:|---|
| SQL Parties | 8 | Rzeczywista niezakończona blokada innego dokumentu, MARS×RCSI×tenant; kontrola treści, RowVersion i rollback. Właściwy negatywny kontrprzykład |
| Pointer trzech akcji | 12 | 80 obserwacji w pętlach, preview przed/w trakcie gestu, CPU1/4; wymaganie pierwszej aktywacji i właściwych danych. Pętle nie są dodatkowymi rejestracjami |
| Enter/Spacja | 12 | Natywny gest przez dostarczenie preview, tożsamość przycisku na Spacji i fokus szczegółów |
| Duży dokument | 2 | 10000 linii, DOM, first/last, ponowna materializacja, ARIA, fokus, Tab i disabled duplicate |
| Rzeczywiste równoległe zapisy | 1 | Dwa początkowe 201 bez retry, pełne SQL, 200/replayed z niezmienioną wersją; nie akceptuje 409 jako naprawy deadlocku |
| **Razem** | **35** | Uzasadnione naprawionymi przyczynami, bez zastępowania starego pokrycia |

Ograniczenia jakości: obserwacja React Fiber jest kruchym szczegółem helpera; minimalny deterministyczny test drugiego cyklu SQL nie został skutecznie uzyskany i nie udaje się, że odrzucony prototyp nim jest. Duża próba ma węższy profil niż wszystkie możliwe plany SQL. Merytoryczne oczekiwania są właściwe, lecz pierwsze opóźnienia precondition pokazują ograniczenia powtarzalności środowiska (§8).

Build całego rozwiązania: **0 błędów, 11 odziedziczonych ostrzeżeń**; trzy wymagane helpery zbudowane. TypeScript/Vite, guard diagnostyk i licenses:check przeszły. Guard obejmuje trzy pliki; kontrola licencji 93 wpisy lockfile/16 runtime. Zgodność modelu i migracji sprawdzają wykonane testy HasPendingModelChanges, upgrade/Down i odczytu historii; 51 plików migracji/modelu, 29 kontraktów, 18 definicji zależności, 50 Domain i 58 WPF pozostaje bez zmian. Nie wykonywano nowego pełnego audytu podatności; ostrzeżenia i limit chunka zachowano.

Dowody: `regression/`, `standard-complete-2/`, `e9-final-results-summary.json`, `e9-final-raw-cases.json`, `independent-case-comparison.json`, `independent-source-scope.json`, logi buildów i kontroli.

## 7. Przekroje 6A–6D i dodatkowe wykonania

| Obszar | Niezależna podstawa i wynik |
|---|---|
| A1/A2, izolacja, prawa i unikalność | Aktualna pełna regresja API/SQL, osiem wariantów Parties, własne negatywne tenanty i rewokacja; brak wykazanego pogorszenia |
| A3/A4/A5/A6 | Bieżące formularze i resolver, precyzyjne granice ilości, null/0 i ostatni edytor, niezależne create/Link; realne 6C/6D i naturalne gesty/SQL |
| PLAN-R01/R02 | Wersje wszystkich źródeł, świeże fakty/autoryzacja do COMMIT, MARS/RCSI, cancel/rollback i kolejność; dwie ścieżki SQL przejrzane, bez nowego globalnego X |
| PLAN-R03/R04 | Własny mieszany cykl częściowego Refresh, kopii kopii, dwóch walut i usunięcia oryginału; SQL pochodzenia i wersji grup. Aktualny replay/create po utracie odpowiedzi i prawa z pełnej regresji |
| PLAN-R05, duże dokumenty | Świeże realne 6C/6D: katalog 100000, pełne profile do 10000, same/różne produkty, Refresh/waluta i transport; dodatkowe równoległe obciążenie z jawnym nieukończeniem ostatniej weryfikacji |
| Kompatybilność i finanse | Aktualne testy migracji, starych wersji/replay i wspólnych wektorów; brak zmian algorytmów/modelu. Nie ponowiono wszystkich historycznych dodatkowych prób ani dawnych binariów |

Nie zmieniono decyzji A1–A6 i PLAN-R01–R05, limitów 10000 linii i body, receptur/snapshotów ani zasady, że aplikacja nie interpretuje prawa podatkowego. S6C-AUD-R01 i S6D-AUD-R01/R02 pozostają formalnie zamknięte.

| Dodatkowy katalog w R | Pass | Fail | Rozliczenie |
|---|---:|---:|---|
| extra-ui | 3 | 5 | Własne przygotowanie widoku nad stopką; trace i źródło zachowane |
| extra-load-independent | 0 | 2 | Błędne porównanie tekstu ceny; osobno globalny timeout większej serii |
| extra-load | 1 | 0 | Trzy pełne rundy, writer po obu pełnych Shared, SQL/replay |
| extra-natural | 6 | 0 | 60 gestów i końcowych zapisów SQL |
| extra-cross | 3 | 0 | Mieszane snapshoty, cofnięte prawa i obcy kontekst |
| extra-body | 0 | 1 | Wszystkie osiem odpowiedzi zachowane; cztery B+1 to 500 zamiast normatywnego 413 |
| extra-ui-corrected | 4 | 4 | Własny helper przewijał window zamiast workspace; cele poza viewportem |
| extra-writer-completion | 1 | 0 | Dokładne wartości ceny, SQL, konflikt i retry, obcy tenant |
| extra-ui-workspace | 8 | 0 | Pełne osiem wariantów z właściwym przewinięciem, niezmienione oczekiwania |
| **Razem wykonania audytowe** | **26** | **12** | **38 rejestracji, 0 skip i automatycznych retries; nie jest to 38/38** |

Cztery testy narzędzia indeksu pozostają osobno. Profili, pętli, powtórzeń, replay i liczby linii nie dodano do formalnego licznika. Wszystkie wersje własnych helperów i błędy narzędzi rozlicza `ToolAttempts.md`; obejmuje także błędy parserów, kodowania, opcji sqlcmd, dzielenia pliku obserwatora i pierwszego załadowania assembly kompresji. Ten ostatni błąd nie utworzył archiwum i nie usunął kandydata; poprawna archiwizacja została zweryfikowana przed sprzątaniem.

## 8. Nowe ustalenie i status wszystkich otwartych pozycji

### S6E-REAUD-R01 — Low, otwarte: powtarzalność czasowa przygotowania/teardown UI

**Oczekiwanie:** kompletne wykonanie istniejących przypadków w ich niezmienionych deadline, z powtarzalnym dojściem do badanej operacji. **Obserwacja:** poza dwoma długimi timeoutami skorelowanymi z OS pozostało pięć niepowodzeń pierwszego standardowego przebiegu:

- lista 100000 faktur — timeout podczas pracy z wyszukiwaniem;
- trzy przypadki REM CPU4 — brak gotowej nazwy Target lub nagłówka nowej faktury w oknie 5 s; przed badanym gestem;
- przypadek 6C operacji źródłowych podczas save — przekroczenie czasu teardown kontekstu.

Screenshoty pokazują m.in. gotowy później Target. Nie zachowano pełnych danych obciążenia/CPU sprzed tych zdarzeń; odczyt Kernel-Processor-Power nie dostarczył potwierdzenia throttlingu. **Nie ustalono jednoznacznej przyczyny tych pięciu opóźnień.** Nie przypisano ich automatycznie infrastrukturze ani mechanizmowi REM. Ponowny pełny 409/409 i próby naturalne potwierdzają bieżące działanie, lecz nie dowodzą usunięcia nieustalonej przyczyny.

Wpływ dotyczy niezawodności dowodu i możliwości wydłużenia przygotowania UI w tym środowisku. Nie wykazano w tych śladach nowego błędu finansów, izolacji lub korupcji. Klasa **Low**, bez przesłanki do Medium/High/Critical; nie blokuje technicznej rekomendacji po pełnej poprawnej regresji, **pod warunkiem jawnej decyzji właściciela o pozostawieniu ryzyka**. Nie rekomenduję zamknięcia samego na podstawie ponowienia ani podnoszenia timeoutów dla zielonego wyniku.

Dowody i odtwarzanie: źródła z audytowanego archiwum, `Run-Web.ps1`/niezmieniony standardowy config, `standard-first-failures.json`, `failed-trace-analysis.json`, komplet siedmiu trace, `power-own-standard.json`, `processor-throttle-events.json`, osobny `Run-StandardComplete2.ps1`. Ustalenie jest zapisane w tym raporcie; zastanego OpenFindings.md nie przepisano.

| Pozycja | Ocena po E9 / rekomendacja | Stan formalny |
|---|---|---|
| S6E-AUD-R01 | Pozytywnie zweryfikowane; zamknąć | Decyzja właściciela oczekiwana |
| S6E-AUD-R02 | Dwa mechanizmy poprawione; 409 uzasadnione; ryzyka/luki §4 zachowane | **Low, otwarte** |
| REM-O01 / S6D-REAUD-R01 | Pozytywnie zweryfikowana naprawa mechanizmu; zamknąć | Bez samodzielnego formalnego zamknięcia |
| E8-UI-O02 | Pozytywnie zweryfikowane; zamknąć | Decyzja właściciela oczekiwana |
| S6E-REAUD-R01 | Nowe Low powtarzalności; nie zamykać dodatnim powtórzeniem | **Low, otwarte** |
| S6B-AUD-R03 | 8000000/256000/4000000/4000000 B przyjęte; cztery +1 B dały 500; brak rekordów odmów zapisu/produktu | Low, otwarte, bez wykazanego pogorszenia; nie naprawiono |
| OPT1-AUD-R01 | Przegląd aktualnych markerów/predykatów i nowego odczytu; brak wykazanego obejścia. ROWLOCK nie jest parserem SQL | Low, otwarte; powrót przy zmianie EF/zapytań zachowany |
| 4C-REAUD-R01 | Znany mylący kod historycznego rabatu/503 nie jest naprawiony; finanse i approve z regresji zachowane | Low, otwarte; wznowienie z 4B-B |

**4B-B pozostaje Deferred. WPF pozostaje wycofane z rozwoju i obowiązkowej regresji, z nienaprawionymi historycznymi problemami schowka/fokusu.** Nie przeprowadzono ponownie wszystkich szesnastu historycznych różnic diagnostycznych 4C ani wszystkich dawnych dodatkowych prób 6A–6D. Ich ograniczeń nie zastąpiono silniejszą deklaracją.

## 9. Repozytorium, zasoby i przekazanie dowodów

Nie zmieniono kodu implementacyjnego, istniejących testów/asercji, kontraktów, modelu, migracji, zależności, finansów, limitów lub WPF. Zmiana audytu w nieignorowanym zakresie to **niniejszy nowy raport**. Własne dodatkowe testy, narzędzia, logi i wersje są w R. Nie wykonywano commita, push, fetch, formalnego odbioru, aktualizacji baseline ani kolejnego etapu. Nie wykonywano operacji danych bazy roboczej/produkcyjnej lub live KSeF/GUS.

Własnych hostów rzeczywistych było **11**: 0 aktywnych hostów, 0 pozostałych baz/keyringów, 0 własnych obserwatorów i sesji XE, 0 listenerów na 4173/7183 po testach. Metadane potwierdzają **11 zastanych / 11 końcowych baz testowych**, 0 nowych/usuniętych i niezmienione daty utworzenia. Nie czytano ich danych biznesowych. PIDs sprawdzano wraz ze ścieżką i czasem startu; sam ponownie użyty numer nie dowodzi pozostawienia własnego procesu.

Audytowany kandydat ma archiwum `audited-candidate.zip`: **1325/1325 zweryfikowanych wpisów**, obejmujących 1289 źródeł, 10 kluczowych plików binarnych i frontend. Dopiero po kontroli SHA odłączono własną junction i usunięto własną kopię roboczą z jawnie sprawdzonej ścieżki. Wspólne node_modules zachowano. Historycznych archiwów nie nadpisano.

Dowody końcowe: `final-resources.json`, `archive-cleanup.json`, `audited-candidate-archive.json`, `final-preservation.json`, końcowe refs/status Git i kontrola whitespace. Manifest E9 obejmuje także nieudane wykonania i hash tego raportu; wyłącza jawnie własny manifest i plik jego SHA. Raport i ignorowane dowody należy przekazać razem.

Tymczasowy execution-state helper został zwolniony; `awake-cleanup.json` potwierdza brak własnego procesu i zwolnienie żądania, bez zmiany globalnego planu zasilania. Po jego uruchomieniu nie odnotowano dalszego standby/hibernacji w badanym oknie (`power-after-awake.json`). Końcowy manifest i plik SHA identyfikują komplet przekazania. Nie pozostawiono dalszego wykonywania testów ani automatyzacji.

## 10. Jednoznaczna rekomendacja dla właściciela

**Rekomenduję formalną akceptację 6E i zamknięcie całego etapu 6 warunkowo: po jawnej decyzji właściciela o pozostawieniu otwartego S6E-AUD-R02, nowego S6E-REAUD-R01, odziedziczonych S6B-AUD-R03 / OPT1-AUD-R01 / 4C-REAUD-R01 oraz opisanych ograniczeń.** S6E-AUD-R01, REM-O01 i E8-UI-O02 rekomenduję zamknąć na podstawie niezależnego potwierdzenia, bez usuwania historii.

Nie ma nowego Critical/High/Medium ani niezgodnego końcowego obowiązkowego zestawu. Istnieje jeden nowy Low oraz jawne niezaliczone próby dodatkowe; nie przedstawiam ich jako zielonej regresji. Jeżeli właściciel wymaga wyjaśnienia pozostałych opóźnień lub pełnego zakończenia większego profilu przed odbiorem, potrzebne jest osobne zlecenie i późniejsza weryfikacja. Audyt nie rozszerza automatycznie zgody na ryzyko udzielonej przy 6D.

**Formalny baseline pozostaje 6472/6472. 6A–6D pozostają zamknięte. 6E i cały etap 6 pozostają nieodebrane do decyzji właściciela. Punkt zatrzymania: przekazanie E9, bez dalszej implementacji i bez rozpoczęcia kolejnego etapu.**
