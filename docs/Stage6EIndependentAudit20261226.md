# Etap 6E — niezależny audyt E7 całego etapu 6, 2026-12-26

**E7 zakończony. Rekomendacja warunkowo pozytywna: 6E i cały etap 6 można przyjąć po jawnej decyzji właściciela o pozostawieniu opisanych Low i ograniczeń. Świeża obowiązkowa regresja audytora: 6472/6472, +0 do formalnego baseline. Nowe ustalenia: 0 Critical, 0 High, 0 Medium, 2 Low.**

**REM-O01 / S6D-REAUD-R01 pozostaje otwarte Low i według tego audytu nie powinno blokować formalnej akceptacji 6E ani całego etapu 6.** Potwierdzono utratę gestu szczegółów, duplikacji i usuwania oraz rozszerzono dowód o Spację i utratę fokusu. Nie wykazano niezamierzonej mutacji ani utraty zatwierdzonych danych. Zgoda na pozostawienie problemu przy odbiorze 6D nie zastępuje decyzji dla całego etapu.

Nie dokonano formalnej akceptacji, zmiany baseline, napraw, commita ani push. **6A–6D pozostają zamknięte; 6E i cały etap 6 pozostają nieodebrane. E8/E9 oraz etap 7 nie zostały rozpoczęte.**

## 1. Upoważnienie, zakres i metodyka

Podstawą jest osobne zlecenie właściciela realizacji wyłącznie E7, [zaakceptowany plan 6E](Stage6EImplementationPreparation.md), [plan etapu 6](Stage6ProductCatalogImplementationPlan.md), [odbiór 6D](Stage6DAcceptance20261226.md), A1–A6 i PLAN-R01–R05. Punktem odniesienia pozostają commit `00647bad23de62d96ed0078e4e3b38c92b908b86`, baseline 6472/6472 i [raport wykonawcy E0–E6](Stage6EImplementation20261226.md).

Dowody audytu znajdują się w [artifacts/stage6e-audit-20261226](../artifacts/stage6e-audit-20261226/README.md), dalej **R**. Ścieżki surowych wyników poniżej dotyczą R. Zlecenie zachowano w `authorization-request.txt`.

Audyt obejmował odczyt implementacji, asercji i zaakceptowanych kontraktów, weryfikację manifestów i raportów, nowy build i pełną regresję, własne przypadki UI/API/SQL, eksperymenty zdarzeń i fokusu, powtórzenie pomiarów katalogu oraz ograniczone obciążenie równoległe. Własne oczekiwania obejmowały m.in. mieszane wersje sześciu grup snapshotu, zachowanie danych po odmowie, obcy kontekst, dokładne bajty UTF-8 i niezależne wyniki SQL.

Jest to odrębna sesja audytowa po E0–E6. Ograniczenia niezależności: wspólne narzędzia, zależności i istniejące fixture; helpery Performance/Compatibility ponowiono po przeglądzie ich źródeł. Ich ponowienie nie jest niezależną implementacją oracle. Uzupełniają je własne scenariusze i analiza surowych danych. Nie powtarzano wszystkich dawnych dodatkowych prób wszystkich podetapów ani nie rekonstruowano dawnych niepowodzeń brakującymi plikami.

## 2. Stan wejściowy i identyfikacja kandydata

Na wejściu: gałąź `master`, HEAD i lokalny `origin/master` zgodne z `00647ba`, staging pusty. Nie wykonywano nowego odczytu serwera origin, fetch, merge ani reset. Zastano sześć zmienionych dokumentów: `AGENTS.md`, `docs/OpenFindings.md`, `docs/Stage6Acceptance.md`, `docs/Stage6ProductCatalogAnalysis.md`, `docs/Stage6ProductCatalogImplementationPlan.md`, `docs/XKSEF_CONTEXT.md`; ponadto dwa nieśledzone dokumenty przygotowania i wykonania 6E. Są to zastane zmiany wykonawcy, zachowane przez audyt.

Utworzono nową kopię 1279 źródeł. Jej wejście jest bajtowo zgodne z końcowym manifestem wykonawcy **1279/1279**. Aplikacja i istniejące testy odpowiadają kandydatowi 6D; 6E nie wprowadziło ich zmian. Build wykonano od nowa, bez przejmowania binariów. Instalację `node_modules` współdzielono przez jawną junction. Archiwum zawiera zamrożone źródła, sześć kluczowych DLL i wynikowy frontend.

Środowisko: Windows, SDK 11.0.101, target .NET 10, runtime 10.0.16, Node 22.15.0, istniejący SQL Server LocalDB. Hosty rzeczywiste miały nowe syntetyczne bazy, własne PID i keyringi, zablokowany outbound i kontrolę rzeczywistego procesu oraz wyłącznych sesji SQL. Etykieta `stage6c-implementation` w ich proof pochodzi z ponownie użytego, niezmienionego guarda; własność wynika również z nowej ścieżki, GUID i czasu utworzenia. Bez operacji na danych bazy roboczej/produkcyjnej i bez live KSeF/GUS.

Dowody: `entry.json`, `entry-sources.json`, `entry-documentation.diff`, `independent-contract-review.json`, logi buildów i `final-source-comparison.json`. Końcowa kontrola: **1279/1279** źródeł bez zmian zarówno w oryginale, jak i kopii audytowej.

## 3. Ocena E0–E6 i integralności dossier

| Pakiet | Ocena niezależna | Podstawa i ograniczenie |
|---|---|---|
| E0 | Wykonany, z zachowaną luką pierwszego helpera LocalDB | Stan wejścia, zamrożone źródła i własność kolejnych zasobów potwierdzone. Nie odtworzono brakującego GUID ani surowego błędu pierwszej próby |
| E1 | Zakres sprawdzony; nowe Low S6E-AUD-R01 | Wszystkie 26 wymagań oraz A1–A6/PLAN-R01–R05 przejrzane względem kodu i asercji. Indeks 61 kontraktów zawiera błędne trafienia; nie jest samodzielnym dowodem kompletności |
| E2 | Współdziałanie potwierdzone z jawnymi Low | X01–X13, pełna regresja i własny przekrój mieszanych wersji. REM i 500/413 pozostają niezgodnościami, nie zaliczeniami |
| E3 | Potwierdzony w zakresie syntetycznych starych danych | Świeżo ponowione upgrade/Down/restore, 44 tabele i 371 wierszy; bez dawnych binariów aplikacji |
| E4 | Pomiary wiarygodne w podanym zakresie; nowe Low S6E-AUD-R02 | 91/546/9 potwierdzone i ponowione. Dodatkowe równoległe zapisy wykazały rzeczywiste konflikty SQL i oczekiwanie writera |
| E5 | Potwierdzony | Niezależny odczyt surowych wyników wykonawcy i własna świeża regresja 6472/6472, zgodne multizbiory, bez skips/retries/flaky |
| E6 | Dossier odtwarzalne z opisanymi zastrzeżeniami | Bieżące i historyczne archiwa zgodne; pierwsza awaria helpera ma niepełny dowód. Własne zasoby E7 posprzątane |

Brak nowych rejestracji w formalnej regresji jest **uzasadniony dla E0–E6**: istnieją testy inwariantów, transakcji, kanonizacji, historii i UI; nowe prace dostarczyły przekrojów i pomiarów, a nie zmiany aplikacji wymagającej nowej ochrony red/green. Nie wykazano luki funkcjonalnej wynikającej z niedublowania 6A–6D. Trwałe testy nowo potwierdzonego zakresu REM są zasadne wraz z osobno zleconą poprawką; obecnych niezgodności nie należy włączać jako testów oczekujących błędu i ogłaszać zaliczeniem.

Weryfikacja historyczna objęła również 6A/6B, a nie tylko najnowsze 6D. Zgodne są m.in. 56 artefaktów końcowego przeglądu 6A, 3258 wpisów zachowanych dowodów, 2579 artefaktów poprawek 6A, 2192 zamrożone źródła/dowody/binaria reaudytu 6B i 9985 archiwalnych wpisów pakietu poprawek 6B. SHA manifestów 6B odpowiadają wartościom w formalnym odbiorze. Pozostałe 23 różnice tego historycznego zestawienia dotyczą aktywnych wyjść `bin/dist` w głównym checkout, których przebudowę jawnie przewidziano już w historycznym manifeście; nie są zmianą archiwum.

Manifesty 6C: **150/150, 592/592, 194/194, 158/158**. Manifesty 6D: **421/421, 3764/3764, 426/426, 435/435**. E0–E6: **2137/2137**, bez nieujętych plików poza samym manifestem; dodatkowy historyczny manifest **688/688**. Wpisy manifestów nakładają się i nie są dodatkowymi testami. Szczegóły: `manifest-verification.json`, `historical-ab-verification.json`, `independent-evidence-analysis.json`.

## 4. Weryfikacja wymagań i przekrojów

Pełne powiązania implementacji i istotnych asercji zawiera [niezależny przegląd źródeł](../artifacts/stage6e-audit-20261226/IndependentSourceReview.md). Poniższe wyniki dotyczą zweryfikowanego zakresu, nie wszystkich możliwych harmonogramów.

| ID | Wynik niezależnej weryfikacji |
|---|---|
| D01 | Potwierdzone: opcjonalny znormalizowany kod, tożsamość po ID, powtarzalne nazwy/GTIN |
| D02 | Potwierdzone: dane, enumy, skale cen, zero odrębne od braku |
| D03 | Potwierdzone: domyślności i jawne pochodzenie, None przerywa dziedziczenie |
| A01 | Potwierdzone: trzy niezależne prawa, prawa faktury i zachowany zapis bez nowego odczytu produktu |
| A02 | Potwierdzone: wspólny formularz, niezależne create/copy/fromLine i niemutujący wartości LinkCreated |
| A03 | Potwierdzone: wspólny resolver i jawne rozstrzygnięcie niedostępnego VAT |
| A04 | Potwierdzone: zaufane źródła, historyczne referencje i odmowy spoofingu |
| A05 | Potwierdzone: pełne Select, również null, z zachowaniem ilości/rabatu/daty/metody VAT |
| S01 | Potwierdzone: tenantowe predykaty/FK i kontrola przygotowanych metadanych |
| S02 | Potwierdzone: rzeczywisty unikalny indeks kodu także dla nieaktywnych i w konkurencji |
| S03 | Potwierdzone: RowVersion korzenia, atomowość cen i kontrolowane konflikty |
| S04 | Potwierdzone: ochrona autoryzacji do faktycznego COMMIT |
| S05 | Potwierdzona obsługa konfliktów/rollback; dodatkowe Low ryzyka dostępności pod obciążeniem R02 |
| S06 | Potwierdzone: replay po COMMIT, niezmienny fingerprint, brak drugiego create |
| M01 | Potwierdzone: migracje, brak backfill, ochronne Down i zgodność modelu w zakresie §7 |
| H01 | Potwierdzone: literalne stare wersje i replay, rozróżnienie nowych intencji |
| H02 | Potwierdzone: zamrożona historia/approval i round-trip bez rekonstrukcji z bieżącego produktu |
| H03 | Potwierdzone: częściowy Refresh i pełne zachowanie niewybranych grup |
| P01 | Zabezpieczenia i granice zachowane; jawna odziedziczona niezgodność 500/413 |
| P02 | Potwierdzone: ograniczone strony/porcje, ranking, parametry i brak wykazanego N+1 katalogu |
| R01 | Potwierdzone: formularz produktu, uprawnienia, konflikt i niezależny retry |
| R02 | Potwierdzone: reducer, ostatni edytor, raw i dokładne atomowe +1 |
| R03 | Potwierdzone: kontekst sesji/dokumentu/revision/waluty i spóźnione odpowiedzi |
| R04 | Selekcja/kopie/limity potwierdzone; obsługa gestów przycisków ma jawny wyjątek REM-O01 |
| R05 | Potwierdzone: świadoma waluta, Price/basis, brak/zero/nieaktywność i zachowanie innych grup |
| F01 | Potwierdzone: sales-v4/B2 i istniejące wspólne wektory czterech metod VAT; bez zmiany formuł |

A1–A6 i PLAN-R01–R05 zachowano. Odczytany protokół pozyskuje autoryzację, dokument/nagłówek i wymagane zasoby serii/liczników, następnie ustawienia, publikację i uporządkowane produkty przed DML. Nie znaleziono nowego globalnego Exclusive tenanta dla operacji biznesowej. Istniejące deterministyczne bariery sprawdzają rzeczywiste COMMIT/DMV, MARS/RCSI, rollback/cancel i niezależny produkt; nie opierają dowodu blokowania na samym sleep.

| Przekrój | Weryfikacja |
|---|---|
| X01 | Rzeczywiste create/search/Select do pustego i wypełnionego wiersza, mapowanie i SQL |
| X02 | Zmiana/dezaktywacja katalogu i odebranie Read nie odświeżają zachowanej faktury |
| X03 | FromLine, rzeczywisty COMMIT i utrata odpowiedzi, niezależny produkt oraz retry Link |
| X04 | Własny zapis: stary snapshot → ręczna edycja → kopia → Name Refresh → kopia kopii → EUR→PLN → usunięcie pierwowzoru |
| X05 | Porównanie S/L/K i maski; w X04 Name/Price mają nową wersję, pozostałe cztery grupy dokładnie dawną |
| X06 | Porcje 200/201, cancel, późne odpowiedzi i zachowanie całego wyboru w istniejących testach |
| X07 | Dokładne granice ilości oraz 9999/10000/10001 bez częściowego +1/Select |
| X08 | Brak/zero/Net/Gross, manual/inactive/no Read; waluta i reset pól potwierdzone również SQL |
| X09 | Zmiana samych wersji/preferencji/publikacji i brak wcześniejszego rekordu powodują kontrolowany konflikt |
| X10 | Własny obcy produkt i kontekst innego tenanta odrzucone; skuteczna rewokacja po resolve daje 403 bez zmiany obrazu SQL |
| X11 | Konflikty wersji/kodów, rollback, retry, niezależne produkty; dodatkowe równoległe duże zapisy w §8 |
| X12 | Wersje/history/replay i nowy round-trip; upgrade/restore w §7 |
| X13 | Zamknięte poprawki chronione regresją; znany brak aktywacji REM odrębnie zbadany w §6 |

S6C-AUD-R01 oraz S6D-AUD-R01/R02 nie zostały ponownie otwarte. Ich poprawki i ochrona regresyjna zachowują granicę ilości, ostatnią nazwę edytora i niewybrane snapshoty. REM nie jest utożsamiany z utratą nazwy.

## 5. Pełna regresja i dodatkowe próby

| Rozłączny zestaw obowiązkowy | Baseline | Świeży wynik audytora | Dowód |
|---|---:|---:|---|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4786 | **4786/4786** | `dotnet/regression.trx` |
| GUS offline SafetyTests | 13 | **13/13** | `gus/offline.trx` |
| React | 1223 | **1223/1223** | `react.json` |
| Standardowy Playwright | 383 | **383/383** | `playwright-standard.json` |
| Rzeczywiste React–API–SQL | 67 | **67/67** | `real-vat/products/sources/stage6c/stage6d.json`: 4+13+5+17+28 |
| **Razem** | **6472** | **6472/6472**, **+0** | `official-results-summary.json`, `official-cases.json` |

Końcowe obowiązkowe zestawy mają **0 błędów, pominięć i flaky**; wszystkie wykonania Playwright mają pojedynczą próbę, retries=0. Standardowy zestaw to jeden pełny przebieg, workers=1, około 14 min. .NET trwał około 25 min. Nie wyłączono projektu Windows ani wspólnych testów; quota SQL 13 pozostaje wewnątrz 4786, a odrębne GUS offline 13 nie jest drugim liczeniem quota. Nie uruchomiono live ManualTests.

Multizbiór przypadków, z nazwami, plikami i wielokrotnością, odpowiada formalnemu 6D: `case-multiset-differences.json` jest pusty. Niezależny parser surowych raportów wykonawcy również uzyskał 6472/6472 i zero różnic (`executor-*`). Nie zastąpiono świeżej regresji samym odczytem jego agregatu. Build rozwiązania/helperów, TypeScript/Vite, diagnostyka sekretów i licenses:check przeszły. Zachowano 11 ostrzeżeń rozwiązania. NuGetAudit=false oznacza brak nowego audytu podatności zależności.

**Dodatkowe próby są oddzielne od baseline:**

| Wykonanie | Rejestracje | Zaliczone | Pozostałe wyniki |
|---|---:|---:|---|
| Pierwszy własny REM UI | 24 | 12 | 10 normatywnych niezgodności REM, 2 błędy filtra własnego helpera |
| Osobne uzupełnienie dwóch przerwanych przypadków | 2 | 0 | 2 normatywne niezgodności REM; brakujące kompletne obserwacje zapisane |
| Kontrole Spacji bez nakładania preview | 6 | 6 | 0 |
| Własny rzeczywisty przekrój/tenanty/rewokacja/body | 4 | 3 | 1 niezgodny przypadek obejmujący cztery odziedziczone odpowiedzi 500 zamiast 413 |
| Pierwszy profil współbieżności | 1 | 1 | Obsługiwane 409 i ograniczenie pierwszego filtra DMV jawnie zapisane |
| Osobny profil z poprawną obserwacją blokad | 1 | 1 | Obsługiwane 409, rzeczywisty writer i brak pozostałych blokad produktów |
| Naturalne rzeczywiste gesty z zapisami SQL | 6 | 6 | 60 operacji wewnątrz sześciu przypadków |
| **Łącznie** | **44 wykonania** | **29** | **13 normatywnych niezgodności znanych Low + 2 błędy własnego helpera** |

To 41 różnych rejestracji, z trzema osobnymi powtórzeniami, bez automatycznych retries. Nie jest to zielona dodatkowa regresja 44/44. Pętli, profili pomiarowych i poleceń diagnostycznych nie dodano jako testów. Szczegóły: `extra-results-summary.json`, surowe JSON, trace i screenshoty pierwszych niepowodzeń. Poprawiano wyłącznie własne uruchomienie/filtry, zachowując istniejące testy i normatywne oczekiwania.

## 6. Niezależna ocena REM-O01 / S6D-REAUD-R01

**Mechanizm przyczynowy potwierdzony.** `useCalculation.ts` publikuje wynik preview po opóźnieniu 400 ms. Zmiana `results` jest zależnością definicji kolumn `LineGrid.tsx`; powstaje nowa funkcja renderera operacji, a AG Grid wymienia przyciski. W kontrolowanych zdarzeniach stary element zostaje odłączony między down/up, zdarzenie up trafia w nowy element, a zamierzony handler click nie jest wywołany. Nie jest to dziesięciosekundowe przetwarzanie operacji backendowej.

Osiemdziesiąt kompletnych obserwacji myszy daje **40/40 strat przy nakładaniu prawidłowego preview i 0/40 bez nakładania**: szczegóły 20, duplikowanie 10, usuwanie 10 strat. Dla wszystkich 40 strat zarejestrowano odłączenie elementu. Ponowne kliknięcie odzyskało efekt 40/40; kontrola całych wierszy/sąsiadów potwierdziła właściwą akcję i brak niezamierzonych zapisów API. Pierwsze 70 obserwacji pochodzi z pierwszego uruchomienia, dziesięć z jawnego uzupełnienia po błędzie helpera; pierwotnych błędów nie usunięto.

Klawiatura: **Spacja 6/6 utrat przy dostarczeniu preview w trakcie gestu, 6/6 poprawnych aktywacji w osobnej kontroli bez nakładania**. Utracony fokus wskazywał BODY. Enter uruchomił oczekiwany efekt 6/6; dla mutacji preview bywał następnie anulowany po zmianie revision. Ten wynik potwierdza testowany sposób aktywacji, a nie wszystkie możliwe sekwencje klawiatury.

Własne naturalne serie rzeczywiste obejmowały trzy akcje × CPU1/CPU4 × dziesięć operacji: **60/60 pierwszych aktywacji i 60/60 poprawnych końcowych zapisów z kontrolą SQL**. Użyto czasów przytrzymania myszy 0/10/40/120 ms, bez bramkowania odpowiedzi preview. CPU4 oznacza ustawienie CDP 4× throttling, nie cztery rdzenie ani obciążenie serwera SQL.

Próba kontrolowana 150 ms dowodzi wykonalności i przyczyny wyścigu, **nie jego częstości produkcyjnej**. Wyniki naturalne, również wcześniejsze 60/60 wykonawcy, nie zamykają problemu i nie unieważniają historycznych naturalnych odtworzeń. Nie rekonstruowano dokładnego dawnego renderu. W badanych harmonogramach nie zaobserwowano podwójnego usunięcia/duplikacji, zmiany innego wiersza, utraty nazwy ani błędu finansowego. Możliwy praktyczny skutek to niezauważone niewykonanie zamiaru przed późniejszym zapisem, dlatego problem nie jest kosmetyczny; aktualny dowód nie pokazuje nieodwracalnej utraty danych lub samoczynnej mutacji.

**Klasyfikacja Low jest utrzymana niezależną oceną**, ze względu na widoczny, odzyskiwalny brak akcji i brak wykazanej korupcji. Nieblokowanie dla 6E/całego etapu wymaga jawnego objęcia rozszerzonego wpływu decyzją właściciela. Zalecana osobna poprawka stabilności renderera musi zachować aktualne callbacki, prawa, fokus, wirtualizację i trzy akcje; samo wydłużenie oczekiwania lub usunięcie zależności nie dowodzi naprawy. W E7 nie wykonano poprawki.

Dowody: `rem-independent*`, `rem-completion*`, `keyboard-controls*`, `extra-natural*`, `independent-evidence-analysis.json`, `harness-versions/rem-ui-first.ts` i zamrożone źródła.

## 7. Migracje i zgodność historyczna

Ponowiony bogaty helper E3 utworzył nową syntetyczną bazę i obrazy Draft/Approved/Issued, historię, approval, replay, liczniki i rezerwacje. Przejścia 25→23→24→25→23→25→24→25 zachowały obraz **44 dawnych tabel / 371 wierszy** po wszystkich porównywanych starych kolumnach. Model nie ma pending changes; obowiązkowe testy ponownie sprawdziły ochronne Down 51160/51161 przed DDL. Źródła migracji historycznych są niezmienione.

Trzy dawne kody LEGACY-0/1/2 zachowano. Produkt o pasującym kodzie istniał przed migracją 25; po niej nadal **0 automatycznych źródeł**. COPY_ONLY, VERIFYONLY i rzeczywisty restore własnego backupu zachowały porównywane dane. Obie bazy usunięto i ich nieistnienie sprawdzono niezależnie.

Ograniczenie: fixture powstał z kompatybilnych syntetycznych danych aktualnych helperów i kontrolowanego Down; **nie uruchamiano binariów starej aplikacji na starym schemacie**. Stan Issued nie był nową transmisją do KSeF. Zgodność literalnych starych JSON, wersji/hash/replay i nowych zapisów uzupełnia pełna regresja. Dowody: `compatibility/*`, źródła `audit-compat-src`, TRX.

Pierwsza nieudana próba helpera wykonawcy pozostaje luką dowodową: `compatibility-first.log` ma **0 B**, a plik 290 B opisuje błąd bez GUID i kompletnego surowego stosu. Kolejność DROP→zapis cleanup w kodzie nie jest dowodem wykonania konkretnego DROP. Późniejsze sukcesy tego nie odtwarzają. Własny odczyt metadanych na wejściu E7 wykazał jedenaście zastanych testowych baz z create_date najpóźniej 2026-12-22, bez testowej bazy utworzonej 2026-12-26. To osobny dowód ograniczający podejrzenie aktualnego osierocenia, a nie rekonstrukcja pierwszego przebiegu. Nie usuwano żadnej nieznanej bazy.

## 8. Wydajność, skalowalność i obciążenie

### Katalog i wiarygodność pomiaru

Niezależna analiza surowych danych potwierdziła **91 profili, 546 próbek i dziewięć rzeczywistych planów SQL** wykonawcy. Ponowienie na nowej bazie uzyskało również 91/546/9: tenant 100000 produktów i dziesięciu po 100, po jednej pierwszej i pięciu ciepłych próbkach profilu. Dziewięć planów zawiera dane runtime; w tych planach nie znaleziono ostrzeżeń spill. Nie oznacza to kontroli wszystkich planów produkcyjnych.

**1/50/100 oznacza PageSize przy Page=1**, nie numery trzech stron. Potwierdzono 8/8/8 rund repozytorium ze stubem i **24/24/24 z rzeczywistą autoryzacją**. Rundy obejmują protokół transakcji i applock, a nie tylko komendy EF. Własne ciepłe mediany repozytorium dla dużego tenanta: **12,12 / 14,86 / 19,86 ms**; zakresy pięciu próbek: **11,62–72,26 / 14,55–16,55 / 18,91–21,04 ms**. Pierwsze próbki: **470,43 / 51,00 / 48,48 ms**. Zachowano odstającą próbkę i nie nazwano pierwszego wywołania zimnym cache OS/SQL.

Głębokie strony 500/1000 po 100 oraz dokładny kod/GTIN, prefiks i literalny LIKE sprawdzono z oczekiwaną zawartością. Stała liczba rund nie usuwa wzrostu kosztu OFFSET ani skanowania/sortowania wewnątrz SQL. Serwisowe 36 rund pozostaje obserwacją, nie nowym budżetem HTTP.

### Duży Draft i granice interpretacji

Źródła, surowe metryki i kontrole SQL uzasadniają podane przez wykonawcę wartości dla 10000 różnych produktów: **2,944 s resolve + atomowe apply**, **31,459 s widocznego zapisu**, **17,649 s pełnej waluty od wyboru do potwierdzenia SQL**. To różne stopery i fixture. Zapis 31,459 s obejmuje obsługę kliknięcia/klienta, transport, odpowiedź i powrót na listę; nie jest pomiarem 31,459 s transakcji SQL. Faza wyboru 200 stron pickera trwała osobno około 193,9 s. Pomiary Refresh istniejących profili 6D wybierają grupę Name dla wszystkich linii; nie są jednoczesnym pomiarem wszystkich pięciu grup UI.

Natywny profil SQL 10000 różnych produktów wykonawcy ma 517 rund, 100 porcji blokad, pięć odczytów produktów i pięć cen, jeden load katalogu referencyjnego, maksymalnie 2001 parametrów i zapis 9,298 s. Dla jednego produktu/10000 linii było 311 rund. To kontrolowane porcjowanie i DML, bez wykazanego katalogowego zapytania per linia. Około 3,33 GB sumy alokacji, próbka JS heap i peak procesu mają różne znaczenie; żaden pojedynczy wskaźnik nie dowodzi szczytu konkretnej operacji.

Własna pełna regresja rzeczywista ponowiła osiem profili 6D po dwa razy, z kontrolą wszystkich linii i SQL. Część tych funkcjonalnych profilów nakładała się z dodatkowymi próbami UI; ich czasów nie użyto do deklarowania izolowanej procentowej regresji. Osobne końcowe pomiary katalogu i par zapisów wykonano po pozostałych zestawach. Graf 10000 węzłów/40000 kroków przekraczający body jest jawnie odrzucany przez klienta; brak obcięcia grafu nie oznacza obietnicy zapisu wszystkich maksymalnych długości pól przy 10000 liniach.

### Własne ograniczone obciążenie

| Profil | Wynik pierwszej pary | Osobne powtórzenie z poprawną obserwacją DMV |
|---|---|---|
| Dwie różne faktury, te same 1000 produktów | 409 po 7,555 s; 201 po 8,382 s | 201 po 5,855 s; 409 po 4,414 s |
| Dwie różne faktury, te same 10000 produktów | 201 po 47,190 s; 409 po 30,734 s | 201 po 51,141 s; 409 po 50,273 s |
| Edycja produktu przy dwóch pełnych zestawach Shared | Nie uruchomiona w pierwszej wersji diagnostyki | **409 ProductVersionConflict po 10,316 s** |

Z ośmiu prób zapisu cztery zakończyły się pełnym 201, cztery kontrolowanym 409. Pierwszy duży profil wykazał timeout komendy; pozostałe odrzucone profile wykazują zakleszczenia SQL. Wygrywające dokumenty mają wszystkie 1000/10000 poprawnych linii i różnych ProductId; dla przegrywających nie ma pozycji w SQL. Poprawne DMV potwierdziło dwie pełne kolekcje po 10000 blokad Shared oraz zero pozostałych blokad aplikacyjnych produktów po zakończeniu. Pierwszy błędny filtr DMV dawał puste próbki i nie jest dowodem braku blokad; jego źródło i wyniki zachowano osobno.

To **rzeczywisty koszt dostępności i ponowień**, ujęty w S6E-AUD-R02, mimo poprawnej obsługi konfliktu. Nie wykazano nieobsłużonego 500, utraty integralności ani obejścia wersji/praw. S05 dopuszcza kontrolowany timeout/deadlock; nie ustanawiam nowego obowiązku równoległych 201 ani arbitralnej granicy sekund. Ochrona produktu może trwać dłużej niż dziesięciosekundowe oczekiwanie writera. Brakuje grafu cyklu SQL i pomiaru docelowego hostingu, więc nie przypisuje się przyczyny konkretnemu indeksowi lub zasobowi.

LocalDB/localhost, build Debug i pojedyncza stacja nie reprezentują zdalnej sieci, limitów proxy ani trwałej przepustowości produkcyjnej. Nie zmierzono globalnego p95/p99, pełnego szczytu każdej operacji ani częstotliwości zakleszczeń w eksploatacji. Źródła i pomiary uzasadniają ocenę aktualnych ścieżek; nie są SLA. Nie podwyższano timeoutów ani limitów. Zalecane dalsze profilowanie powinno wynikać z docelowego obciążenia i grafów SQL.

## 9. Ustalenia i ich klasyfikacja

### S6E-AUD-R01 — Low, otwarte: błędne trafienia indeksu dowodów E1

**Oczekiwano:** odniesień do rzeczywistych definicji pakietów/kontraktów. **Stwierdzono:** B2 i B6 w `substage-contract-index.json` wskazują wiersz HEAD ze SHA commita zamiast definicji w liniach 248/252 przygotowania 6B. Dwanaście innych wpisów wskazuje wzmianki zamiast dostępnych definicji; osiem jest grupowym odniesieniem do zaakceptowanych PLAN6C/PLAN6D. Z 61 wpisów 39 ma bezpośrednią definicję.

**Przyczyna:** wyszukiwanie identyfikatora bez lewego ogranicznika, bez wymagania pierwszej kolumny i bez rozróżnienia wielkości liter; priorytet dowolnej tabeli przed nagłówkiem. Fragmenty SHA stają się trafieniami B2/B6. **Wpływ:** osłabiona wiarygodność automatycznej deklaracji kompletności dossier, bez wykazanej brakującej funkcjonalności. W audycie przeczytano właściwe definicje i sprawdzono ich implementację/testy.

**Dowody:** `independent-contract-review.json`, `Review-E1.mjs`, historyczny `Index-Contracts.ps1`. **Rekomendacja:** w osobnym pakiecie kotwiczyć ID w definicji i walidować znaczenie trafienia; oddzielić definicję, wzmiankę i decyzję grupową. Nie poprawiano indeksu wykonawcy. **Nie blokuje technicznej rekomendacji po niezależnym sprawdzeniu zakresów; wymaga decyzji właściciela.**

### S6E-AUD-R02 — Low, otwarte: konflikty SQL i długie oczekiwanie pod równoległym obciążeniem

**Oczekiwano:** spójnego zapisu albo kontrolowanego konfliktu, pełnych danych i zwolnienia zasobów zgodnie z S05/P5. **Stwierdzono:** powtarzalne 201/409 w czterech parach oraz timeout writera produktu przy pełnych kolekcjach Shared; dokładne wyniki w §8. Wymagania integralności i mapowania konfliktu zachowano, ale pomiar ujawnił realne ograniczenie dostępności, którego wyniki jednoosobowe nie pokazują.

**Bezpośrednia przyczyna odmów:** SQL deadlock lub timeout komendy; `SalesInvoiceOperationExecutor` obsługuje SQL 1205/1222/-2 jako ConcurrencyConflict. Writer ma istniejący dziesięciosekundowy applock. Dokładny cykl zakleszczenia pozostaje nieustalony bez grafu SQL. **Wpływ:** konieczność jawnego ponowienia pracy i opóźnienie przy wspólnych dużych zestawach produktów; nie wykazano korupcji ani niezamierzonej mutacji.

**Dowody:** `extra-load*`, `extra-load-verified*`, `host-load*/api.stdout.log`, próbki DMV, SQL i źródła obu wersji helpera. **Rekomendacja:** zachować ryzyko w decyzji odbiorowej; osobna diagnostyka grafów SQL i powtarzalnej docelowej konkurencji przed wyborem optymalizacji. Bez automatycznej zmiany limitów, retry, deadline lub globalnego Exclusive tenanta. **Low, nieblokujące technicznej rekomendacji przy jawnym pozostawieniu ryzyka przez właściciela; bez naprawy.**

| Odziedziczone ustalenie | Niezależny aktualny status |
|---|---|
| REM-O01 / S6D-REAUD-R01 | Otwarte Low; wpływ na trzy akcje i Spację potwierdzony. Nie blokuje według E7, wymaga decyzji dla całego etapu; §6 |
| S6B-AUD-R03 | Otwarte Low; cztery B+1 zwracają 500 zamiast 413, bez częściowego zapisu. Brak przesłanki eskalacji klasy |
| OPT1-AUD-R01 | Otwarte Low; rozpoznawanie kształtu SQL nie jest pełnym parserem. Przejrzano używane tagi/predykaty i nowe projekcje źródeł; nie wykazano obejścia izolacji/autoryzacji. Warunki ponownej analizy przy zmianie EF/zapytań zachowane |
| 4C-REAUD-R01 | Otwarte Low; mylący lokalny kod dla historycznego błędnego rabatu globalnego/503 pozostaje. Finanse i blokada approve zachowane; wznowienie z 4B-B |

4B-B pozostaje Deferred. WPF pozostaje wycofany z rozwoju i obowiązkowej regresji, z zachowanymi problemami schowka/fokusu. Żadnego odziedziczonego ustalenia nie zamknięto automatycznie.

## 10. Niepowodzenia własnego uruchomienia, ograniczenia i cleanup

Zachowano również błędy narzędzi audytu: pierwszy odczyt metadanych LocalDB w sandboxie odmówił połączenia; ponowiony dozwolony odczyt przed regresją się powiódł. Pierwsza lista nowych testów nie załadowała import.meta bez lokalnego package.json typu module; wykonano zero przypadków. Pierwszy parser historycznych manifestów zakładał tablicę zamiast kontenera files; poprawiono wyłącznie parser.

Pierwszy REM miał dwa błędy własnego odwołania do drugiej linii w niezwiązanym, wcześniejszym żądaniu preview. Zachowano źródło i trace, a osobne uzupełnienie zastosowało bezpieczny filtr bez zmiany oczekiwania aktywacji. W komentarzu roboczym podano 40/40 przed uzgodnieniem 70 zapisanych obserwacji; skorygowano to jawnie, a końcowe 40/40 wynika dopiero z 80 kompletnych zapisów. Pierwszy filtr DMV nie uwzględniał formatu pełnego opisu zasobu; osobny profil potwierdził rzeczywiste blokady. Dodatkowy probe opisu applock uruchomiony już po udokumentowanym usunięciu jego własnej bazy nie połączył się; nie utworzył zasobów i nie stanowi dowodu runtime. Wszystkie te wyniki pozostają w archiwum.

Finalizacja metadanych początkowo napotkała sandboxowe EPERM przy uruchomieniu Git jako procesu potomnego Node. Te same odczyty i kontrolę whitespace wykonano przez PowerShell, bez zmiany źródeł lub wyników testów; pierwotny błąd zapisano w `finalizer-first-error.json`.

Poza wskazanymi ograniczeniami: nie badano częstości produkcyjnej REM, innych silników przeglądarki/dotyku, wszystkich harmonogramów SQL, dawnego binarium aplikacji, pełnych limitów hostingu, produkcyjnego obciążenia i wszystkich szczytów pamięci. Istniejące ostrzeżenia zależności nie są naprawione ani objęte nowym pełnym audytem podatności.

**Cleanup własnych zasobów E7 zakończony:** dziewięć hostów/keyringów nie istnieje; dwanaście zidentyfikowanych baz helperów/hostów sprawdzono jako nieistniejące. Metadane wejścia/wyjścia pozwalają odróżnić zastane bazy. Porty 4173/7183 bez listenerów. Po weryfikacji źródeł zarchiwizowano dowody i usunięto wyłącznie własną kopię `candidate`; junction odłączono bez rekursywnego usuwania współdzielonych zależności. Oryginalne `node_modules` i historyczne archiwa zachowano. Brak GUID pierwszej historycznej próby wykonawcy nie jest dopisany do udokumentowanej liczby sprzątniętych baz.

Zmiana w repozytorium wykonana przez audyt: **niniejszy nowy raport**. Własne próby, skrypty, źródła helperów, manifesty i wyniki są pod R, poza baseline. Zastanych dokumentów, aplikacji, istniejących testów, schematu, migracji i zależności nie zmieniono. Dowody końcowe: `cleanup-final.json`, `final-source-comparison.json`, `final-ports.json`, manifest E7 i kontrola Git/whitespace.

## 11. Rekomendacja i punkt zatrzymania

K1–K11 mają potwierdzenie w zweryfikowanym zakresie, z jawnymi Low oraz ograniczeniami opisanymi powyżej. K12 otrzymuje niezależną **warunkowo pozytywną rekomendację**. K13 ma zgodne archiwa i sprawdzony cleanup E7, przy zachowanej luce historycznego pierwszego helpera. K14/formalna decyzja i E9 pozostają poza tym zleceniem.

**Rekomenduję formalną akceptację 6E i całego etapu 6 wyłącznie wraz z jawnym przyjęciem przez właściciela pozostawienia czterech odziedziczonych Low, nowych S6E-AUD-R01/R02 oraz opisanych ograniczeń.** REM-O01 nie powinno stanowić blokera według wykazanego wpływu, ale pozostaje nienaprawione. Nie ma niezamkniętego nowego Medium/High/Critical ani niezgodnej obowiązkowej regresji. Jeżeli właściciel wymaga usunięcia któregoś ryzyka przed odbiorem, potrzebne jest odrębne zlecenie i późniejsza niezależna weryfikacja.

Formalny baseline pozostaje **6472/6472**. Nie dokonano odbioru ani napraw. **Praca zatrzymana po E7; oczekiwanie na decyzję właściciela.**
