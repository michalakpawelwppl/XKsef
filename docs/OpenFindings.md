# Rejestr ustaleń — formalny odbiór 7A, 2027-01-01

Właściciel formalnie zamknął 7A i ustanowił baseline **6747/6747 (+240)**. [Raport i przyjęte ograniczenia](Stage7AAcceptance20270101.md). Cały etap 7 nadal nieodebrany; 7B–7J nierozpoczęte.

| Ustalenie | Aktualny status i decyzja |
|---|---|
| **S7A-REAUD-R01** | **Low, otwarte; ryzyko świadomie zaakceptowane 2027-01-01.** HTTP/1.0 z wadliwym chunk-size daje sanitowane 500 zamiast 400. Odmowa przed zapisem, SQL bez zmian, limit 32000 B i autoryzacja zachowane w zbadanym zakresie. Nie wykazano istotnego zagrożenia bezpieczeństwa, integralności, izolacji tenantów, dostępności lub stabilności. Właściciel przyjmuje brak weryfikacji produkcyjnego proxy/IIS i dużego obciążenia. Bez formalnego zamknięcia usterki; retest przy zmianie runtime/hostingu i osobnym wznowieniu |
| **S6E-AUD-R02** | **Low, otwarte**; wcześniejsze warunki i akceptacja ryzyka zachowane: ograniczenia współbieżności, kontrolowane odmowy, historyczne luki wyników operacji i czterech dokumentów/replay. Bez nowej kampanii E9/XE/OS |
| **S6E-REAUD-R01** | **Low, otwarte**; dawne opóźnienia UI/teardown i zasilania niewyjaśnione. Dodatni 434/434 i diagnoza innego testu REM3 nie zamykają ustalenia |
| **S6B-AUD-R03** | **Low, otwarte**; starsze trasy nadal 500 zamiast 413 przy +1 B, brak kontrolowanych mutacji. Lokalny adapter profilu nie naprawia tych tras |
| **OPT1-AUD-R01** | **Low, otwarte**; kontrola SQL nie jest pełnym parserem. Ponowna analiza przy aktualizacji EF lub objętych zapytań |
| **4C-REAUD-R01** | **Low, otwarte**; diagnostyka historycznego rabatu/503, powrót przy wznowieniu 4B-B |

**REM3-O01:** zachowana osobna, nieblokująca obserwacja odziedziczonego testu czasowego. Mechanizm odtworzony na starej i bieżącej bibliotece; brak nowych mutacji lub regresji ingressu. Dokładna historyczna telemetria planowania nie istnieje. Test/asercje/limity niezmienione; dodatnie powtórzenie nie jest podstawą diagnozy.

**Formalnie zamknięte 2027-01-01:** S7A-AUD-R01 (historycznie Medium), S7A-AUD-R02/R03/R04/R05 (Low) oraz S7A-REAUD-R02 (Low), po niezależnym potwierdzeniu i decyzji właściciela. Historycznych raportów i severity nie redagowano. Otwarte Low: sześć; REM3 osobno. **4B-B Deferred; WPF poza rozwojem i obowiązkową regresją.**

## Historia rejestru sprzed odbioru 7A — zachowana bez zmian

# Rejestr otwartych ustaleń — stan po formalnym odbiorze planu 7.0, 2026-12-29

**Decyzja właściciela 2026-12-29:** plan etapu 7 i pakiet 7.0 zaakceptowane; S7-PLAN-AUD-R01 (Medium), R02 (Medium) i R03 (Low) formalnie zamknięte wyłącznie dokumentacyjnie po pozytywnym reaudycie (0 nowych ustaleń). [Odbiór i integralność dokumentów](Stage7PlanAcceptance20261229.md). **Pięć odziedziczonych Low poniżej nadal otwartych, bez zmiany severity lub warunków wznowienia; 4B-B Deferred, WPF poza zakresem. Baseline 6507/6507 bez zmian (+0); cały etap 7 nieodebrany, 7A nierozpoczęte i wymaga osobnego polecenia.** Historycznych raportów nie redagowano.

## Historia rejestru sprzed odbioru planu 7.0 — zachowana bez zmian

# Rejestr otwartych ustaleń — stan po formalnym odbiorze etapu 6, 2026-12-28

Właściciel świadomie przyjął warunkowo pozytywny [reaudyt E9](Stage6EIndependentReaudit20261227.md), pięć pozostających otwartych Low i jego ograniczenia. **6E i cały etap 6 formalnie zamknięte 2026-12-28; nowy baseline 6507/6507 (+35 do 6D, +747 do etapu 5)**. [Formalna decyzja, pełne rozliczenie i warunki](Stage6EAcceptance20261228.md). Akceptacja ryzyka nie jest zamknięciem, naprawą ani obniżeniem klasyfikacji poniższych **pięciu otwartych Low**.

| Identyfikator | Klasa i status | Zachowane ryzyko / dowód E9 | Warunek wznowienia |
|---|---|---|---|
| **S6E-AUD-R02** | **Low, otwarte, nieblokujące; ryzyko zaakceptowane 2026-12-28** | Dwa odtworzone cykle SQL poprawione i pozytywnie zweryfikowane; 409 writera pod Shared uzasadniony i atomowy. Nierozstrzygnięte wyniki dwóch historycznych operacji przy timeout/standby; większa próba E9: 36/36 początkowych 201, lecz końcowe kontrole tylko 32 dokumentów/158000 pozycji SQL i replay, ostatnie cztery niezweryfikowane; całość timedOut. XE: 0 deadlocków, 29 eskalacji z ograniczoną atrybucją; ROWLOCK nie wyłącza eskalacji | Osobno zlecone przekrojowe testy wydajności i współbieżności w środowisku zbliżonym do produkcyjnego, z pełną korelacją OS/HTTP/SQL/operacji, kontrolą wszystkich dokumentów/replay, planów i eskalacji. Bez gwarancji braku wszystkich deadlocków |
| **S6E-REAUD-R01** | **Low, otwarte, nieblokujące; ryzyko zaakceptowane 2026-12-28** | Pięć niewyjaśnionych opóźnień pierwszego standardu Playwright: lista 100000 faktur, trzy przygotowania REM CPU4 przed gestem i teardown 6C. Dwa dalsze timeouty skorelowane ze standby/hibernacją hosta. Pierwsze 402/409 zachowane wraz z siedmioma trace; późniejsze pełne 409/409 nie usuwa nieustalonej przyczyny | Osobne badanie powtarzalności przygotowania/teardown UI, szczególnie przy zmianach React/AG Grid/helperów/środowiska; niezmienione deadline, pełne standardowe przebiegi i korelacja trace/CPU/obciążenia/zasilania. Bez zamykania samym retry |
| **S6B-AUD-R03** | **Low, otwarte, nieblokujące; ryzyko ponownie zaakceptowane** | HTTP **500 zamiast normatywnego 413** przy przekroczeniu body. E9: dokładne 8000000/256000/4000000/4000000 B przyjęte, wszystkie cztery +1 B dały 500; brak skutków SQL sprawdzonych odmów. Próba normatywna nadal failed | Osobne zlecenie naprawy obsługi limitu body z kontrolą dokładnych bajtów UTF-8 i atomowości, bez zmiany limitów; [odbiór 6B](Stage6BAcceptance20261220.md) |
| **OPT1-AUD-R01** | **Low, otwarte, nieblokujące; warunki bez zmian** | Marker i kontrola kształtu/dodatkowych dostępów SQL nadal nie są pełnym parserem. E8 zmieniło fizyczny hint blokowania; nie jest to naprawa parsera. Nie wykazano obejścia izolacji | Ponowna analiza **najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań SQL**; kontrola tagów/predykatów/dodatkowych dostępów i negatywnych kształtów. Dotychczasowy [odbiór OPT1 i §15.8 planu](SalesInvoiceImplementationPlan.md) zachowany |
| **4C-REAUD-R01** | **Low, otwarte, nieblokujące; warunki bez zmian** | Mylący lokalny GlobalDiscountPending4B zamiast InvalidDiscount przy historycznym niepoprawnym rabacie/HTTP 503. Kwoty i blokada approve zachowane; nie powtórzono wszystkich 16 dawnych różnic diagnostycznych | Powrót **przy wznowieniu 4B-B**, które pozostaje **Deferred**; bez automatycznego planowania/implementacji rabatów globalnych. [Formalny odbiór 4C w planie](SalesInvoiceImplementationPlan.md) |

## Formalne zamknięcia 2026-12-28

| Identyfikator | Formalna decyzja i podstawa |
|---|---|
| **S6E-AUD-R01** | **Zamknięte**, indeks 61/61, 53 definicje + 8 indywidualnych doprecyzowań, 0 niezgodności macierzy/lokatorów; naprawa E8 i niezależna weryfikacja E9. Oryginał zachowany |
| **REM-O01 / S6D-REAUD-R01** | **Zamknięte**, naprawiony mechanizm wymiany przycisku; natywne akcje pointer/Enter/Spacja, aktualne dane/prawa, fokus, wirtualizacja i rzeczywiste zapisy SQL pozytywnie zweryfikowane. Zamknięcie po red/green i niezależnym sprawdzeniu przyczyny, a nie samym powtórzeniu. Historyczna zgoda na otwarte REM przy odbiorze 6D nie została przepisana |
| **E8-UI-O02** | **Zamknięte**, ostatnia pozycja dostępna nad poziomym paskiem; red/green oraz niezależny hit-test, gesty/fokus i duże dokumenty, bez force-click |

Poprzednie formalne zamknięcia 6A/6B/6C oraz S6C-AUD-R01 i S6D-AUD-R01/R02 pozostają w mocy. Wszystkie pierwotne ustalenia, nieudane/przerwane próby i dowody zachowano poniżej oraz w raportach E0–E9. Dodatkowe E9 **26/38**, pierwsze Playwright **402/409** i cztery testy indeksu są poza nowym baseline; nie stanowią 38/38. Brak SLA/gwarancji docelowej skali, luka pierwszego helpera E0 i brak wykonanej zewnętrznej kopii artefaktów pozostają jawnymi ograniczeniami.

**4B-B Deferred. WPF definitywnie poza rozwojem i obowiązkową regresją**, historyczne problemy schowka/fokusu nienaprawione. Po formalnym odbiorze prace zatrzymane do decyzji właściciela, bez rozpoczęcia lub przygotowania planu kolejnego etapu i bez naprawiania powyższych Low.

## Historia rejestru sprzed odbioru 6E — zachowana bez zmiany pierwotnych ustaleń

# Rejestr otwartych ustaleń — stan po E8, 2026-12-27

E8 wykonano na osobne zlecenie właściciela. To aktualizacja wykonawcy po [poprawkach E8](Stage6ERemediation20261227.md), bez niezależnego reaudytu i formalnego zamknięcia ustaleń. Formalny baseline nadal **6472/6472**; świeża regresja wykonawcza **6507/6507 (+35)** nie jest jego aktualizacją. 6A–6D pozostają zamknięte; 6E i cały etap 6 nieodebrane, E9 nierozpoczęte. Historyczny zapis poniżej zachowano.

| Identyfikator | Klasa i bieżący status | Ustalenie po E8 / warunek dalszej obsługi |
|---|---|---|
| S6E-AUD-R01 | Low, poprawione wykonawczo; bez formalnego zamknięcia | Nowy indeks 61 kontraktów: 53 definicje i osiem indywidualnych doprecyzowań właściciela, 0 błędów uzgodnienia źródeł i wyników. Oryginał zachowany. Wymaga niezależnego potwierdzenia |
| S6E-AUD-R02 | **Low, otwarte**; dwa mechanizmy poprawione wykonawczo | Grafy S/X stron faktury i S/IX stron danych pozycji uzasadniają indeksowany odczyt/ROWLOCK. Dwie pełne serie po trzy rundy: 24/24 początkowych 201 i poprawne SQL/replay, XE bez cykli. Nadal 409 writera po około 10 s ochrony Shared oraz wcześniejszy nierozstrzygnięty timeout trzeciej pary. Dodatni przebieg nie zamyka ryzyka; niezależny reaudyt i decyzja właściciela |
| S6D-REAUD-R01 / REM-O01 | Low, poprawione wykonawczo; bez formalnego zamknięcia | Stały renderer z aktualnymi callbackami/prawami zachowuje przycisk podczas preview. Dowody red/green myszy/Spacji/fokusu, naturalne 60/60 i 10000 linii. Zgoda na nieblokowanie 6D pozostaje historyczna; zamknięcie wymaga niezależnego potwierdzenia i decyzji |
| E8-UI-O02 | Nowa obserwacja wykonawcy, roboczo Low; poprawiona wykonawczo | Poziomy pasek zasłaniał przyciski ostatniej zwirtualizowanej pozycji niezależnie od preview. Ograniczony CSS rezerwuje miejsce; identyczne red 0/2 i green 2/2 oraz powtórzone gesty ostatniej pozycji. Do niezależnej oceny razem z REM |
| S6B-AUD-R03 | Low, otwarte, poza poprawkami E8 | Niezgodność 500 zamiast 413 nadal występuje. Limity i obsługa błędów bez zmian; negatywnego wyniku nie zalicza się jako zgodności |
| OPT1-AUD-R01 | Low, otwarte, poza poprawkami E8 | Parser markerów/kształtu nie jest uszczelniony. E8 zmienia wyłącznie hint fizycznego blokowania trzech istniejących zapytań; tagi, kontrola wystąpień i predykaty zachowane. Warunek powrotu przy zmianie EF/zapytań nadal obowiązuje |
| 4C-REAUD-R01 | Low, otwarte, poza poprawkami E8 | Mylący lokalny kod błędu historycznego rabatu/503 pozostaje. Kalkulator i reguły finansowe bez zmian; pełna regresja zachowana. Powrót z 4B-B, które nadal jest Deferred |

S6D-AUD-R01/R02 i S6C-AUD-R01 pozostają formalnie zamknięte. WPF pozostaje wycofane z rozwoju i obowiązkowej regresji z nierozwiązanymi problemami. Nie ustanowiono SLA ani gwarancji 10000 równoczesnych użytkowników; ograniczenia ROWLOCK, eskalacji i pomiarów LocalDB opisuje raport E8. Wszystkie historyczne próby, w tym nieudane i przerwane, zachowano; dodatkowych wykonań nie doliczono do regresji.

## Historyczny zapis sprzed E8 — zastąpiony powyższą aktualizacją tylko w zakresie bieżącego statusu

# Rejestr otwartych ustaleń — stan 2026-12-26

Rejestr aktualizuje stan po [formalnym odbiorze 6D](Stage6DAcceptance20261226.md) i wykonaniu [6E E0–E6](Stage6EImplementation20261226.md), bez niezależnego audytu ani formalnego odbioru 6E. Nie zastępuje historycznych raportów ani ich dowodów. Wszystkie cztery poniższe ustalenia pozostają **otwarte, Low i nieblokujące** w zaakceptowanym zakresie. S6D-AUD-R01 i S6D-AUD-R02 zostały formalnie zamknięte 2026-12-26 i nie są otwartymi ustaleniami.

| Identyfikator | Klasa i status | Opis | Warunek dalszej obsługi / źródło |
|---|---|---|---|
| **S6D-REAUD-R01** — obserwacja **REM-O01** | **Low, otwarte, nieblokujące odbioru 6D**; właściciel przyjął pozostawienie 2026-12-26 | Utrata pojedynczej aktywacji „Szczegóły” wskutek wymiany przycisku pomiędzy zdarzeniami wskaźnika; E0–E6 potwierdziło kontrolowany wpływ także na duplikowanie/usuwanie. Nazwa i dane pozycji pozostają zachowane; ponowne kliknięcie otwiera panel. Problem nie został naprawiony | Szczegółowy zapis poniżej; [niezależny reaudyt §5](Stage6DIndependentReaudit20261223.md#5-rem-o01-i-nowe-s6d-reaud-r01-low). Naprawa wymaga osobnego zlecenia; dodatnie ponowienie nie zamyka ustalenia |
| **S6B-AUD-R03** | **Low, otwarte, nieblokujące**, poza zakresem poprawek 6B i odbioru 6D | HTTP 500 zamiast 413 po przekroczeniu dopuszczalnego rozmiaru body żądania | Bez zmiany obsługi błędów i limitów. [Decyzja właściciela i odbiór 6B](Stage6BAcceptance20261220.md), [zachowanie przy odbiorze 6C](Stage6CAcceptance20261222.md) |
| **OPT1-AUD-R01** | **Low, otwarte, nieblokujące** | Dalsze uszczelnienie markera i kontroli dodatkowych dostępów do chronionych tabel w interceptorze; ograniczenia diagnostyki kształtu SQL pozostają | Ponowna analiza najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. [Plan sprzedaży — odbiór OPT1 i §15.8](SalesInvoiceImplementationPlan.md), [kontekst](XKSEF_CONTEXT.md) |
| **4C-REAUD-R01** | **Low, otwarte, nieblokujące**, odłożone do wznowienia 4B-B | Dla historycznego niepoprawnego rabatu globalnego lokalny kalkulator React może zwrócić GlobalDiscountPending4B zamiast backendowego InvalidDiscount. Przy HTTP 503 lokalny mylący kod pozostaje; wyniki finansowe i blokada zatwierdzenia pozostają poprawne | Powrót przy wznowieniu odłożonego 4B-B; bez implementacji rabatów globalnych w 6D. [Formalny odbiór 4C i opis 16 rozbieżności diagnostycznych](SalesInvoiceImplementationPlan.md) |

## S6D-REAUD-R01 / REM-O01 — opis i zachowane dowody

Źródło: [pakiet poprawek 2026-12-23, obserwacja REM-O01](Stage6DRemediation20261223.md) oraz [niezależny reaudyt 2026-12-23](Stage6DIndependentReaudit20261223.md). Klasyfikacja **Low** i identyfikator **S6D-REAUD-R01** pochodzą z reaudytu. Decyzja właściciela z **2026-12-26** akceptuje pozostawienie problemu otwartego i nieblokującego; nie jest decyzją o jego naprawie lub zamknięciu.

W historycznej serii poprawek CPU4 czternasta sekwencja (indeks 13) przekroczyła 10 s oczekiwania na przycisk „Zapisz jako produkt”, ponieważ panel szczegółów nie był otwarty. Zatwierdzona nazwa `Nowa lokalna pozycja` pozostała poprawna. Pozytywne ponowienie 9/9 nie stanowiło naprawy.

W niezależnym reaudycie pasywne rejestrowanie zdarzeń odtworzyło problem w dwóch naturalnych seriach CPU4, przy indeksach 3 i 15: pointerdown trafiał w stary przycisk, a pointerup/mouseup w nowy, bez zdarzenia click. Oba panele otworzyły się po ponownym pojedynczym kliknięciu. Seria CPU1 przeszła 20/20. Dwa testy naturalne i jeden kontrolowany test UI stanowią trzy niezgodne wykonania w **22/25 nowych prób**, a nie trzy odrębne ustalenia.

Kontrolowane dostarczenie prawidłowej odpowiedzi preview pomiędzy naciśnięciem i puszczeniem myszy potwierdziło wymianę elementu i utratę aktywacji także na referencji sprzed poprawek. Wynik obliczeń powoduje ponowne utworzenie definicji kolumn i rendererów przycisków. Nie wykazano utraty danych, błędnego zapisu ani błędu finansowego. Dokładne przypisanie konkretnego historycznego renderu do jednej odpowiedzi preview pozostaje hipotezą: brak profilera React w tamtym zdarzeniu. Nie zmierzono częstości produkcyjnej ani zmiany częstości wskutek poprawek.

Zachowane dowody:

- [Historyczny trace REM-O01](../artifacts/stage6d-remediation/additional-real-results/audit-real-AUD-N02-real-sa-e374e-e-CPU-4-20-full-repetitions/trace.zip) i [log pierwszej serii](../artifacts/stage6d-remediation/additional-real.log).
- [Naturalna seria CPU4 nr 1](../artifacts/stage6d-reaudit/natural-rem-1-cpu4.json), [nr 2](../artifacts/stage6d-reaudit/natural-rem-2-cpu4.json) i [CPU1](../artifacts/stage6d-reaudit/natural-rem-3-cpu1.json).
- [Trace naturalnego odtworzenia](../artifacts/stage6d-reaudit/independent-real-results/independent-real-RE-REM-na-da242-s-1-CPU4-twenty-repetitions/trace.zip).
- [Zdarzenia kontrolowanej próby](../artifacts/stage6d-reaudit/pointer-preview.json), [wynik UI](../artifacts/stage6d-reaudit/independent-ui-final.json) i [kontrola sprzed poprawek](../artifacts/stage6d-reaudit/pointer-before.json).
- [Wynik nowych rzeczywistych prób](../artifacts/stage6d-reaudit/independent-real.json), [uzgodnienie wyników](../artifacts/stage6d-reaudit/results-summary.json) i [manifest dowodów](../artifacts/stage6d-reaudit/evidence-manifest.json).

Ryzyko dotyczy interakcji użytkownika i stabilności automatyzacji. Nie rozszerza się dowodu na nieprzetestowane akcje innych przycisków. Przy osobno zleconej naprawie lub zmianie rendererów/React/AG Grid należy sprawdzić naturalne gesty i kontrolowany preview przy CPU1/CPU4, zachowanie danych oraz rzeczywiste zdarzenie click. Sam brak timeoutu w kolejnych próbach nie zamyka ustalenia.

## Uzupełnienie wykonawcy 6E E0–E6 — 2026-12-26

To nowe dowody wykonawcy, **bez zamykania, automatycznej zmiany klasy lub niezależnego audytu ustaleń**. Formalne zamknięcia S6D-AUD-R01/R02 pozostają w mocy. Akceptacja nieblokowania REM-O01 przy odbiorze 6D nie rozstrzyga odbioru całego etapu 6.

- **S6D-REAUD-R01 / REM-O01:** 12 kontrolowanych normatywnych przypadków: **6 pass / 6 fail**, retries=0, 80 gestów CPU1/CPU4. Przy dostarczeniu prawidłowego preview między down/up: **40/40 utrat** (szczegóły 20, duplikowanie 10, usuwanie 10); bez nakładania **0/40 strat**. Zdarzenia i MutationObserver potwierdzają odłączenie przycisku oraz brak click na akcji. Ponowne kliknięcie odzyskało efekt 40/40; wszystkie 80 końcowych efektów zweryfikowano, bez niezamierzonych zapisów API i bez utraty najnowszej nazwy/nietargetowanych danych. Dowód wpływu jest teraz rozszerzony na osobno zbadane duplikowanie i usuwanie, bez wnioskowania o niebadanych przyciskach. Naturalne trzy pełne serie CPU1/CPU4/CPU4: **60/60 pierwszych aktywacji, 60/60 zapisów z SQL**. Pierwszą przerwaną próbę CPU1 (odczyt tekstu przed renderem) zachowano oddzielnie. Brak naturalnego odtworzenia w tych seriach nie zamyka ustalenia. 40/40 z wymuszonego harmonogramu nie jest częstością produkcyjną.
- Przyczyna: wynik preview powoduje nowe definicje kolumn i funkcję cellRenderer akcji w LineGrid; AG Grid może wymienić przycisk podczas gestu. Stabilny renderer z aktualnymi callbackami/prawami jest technicznie możliwą osobno zleconą poprawką. Nie wykonano naprawy, nie zmieniono timeoutów ani nie usunięto zależności od bieżącego stanu. Dokładne historyczne przypisanie renderu i częstość produkcyjna nadal niezmierzone.
- **S6B-AUD-R03:** świeże dokładne granice zapisu 8000000 B, produktu 256000 B (UTF-8), resolve i compare po 4000000 B przechodzą; +1 B jest odrzucane jako **500 zamiast normatywnego 413** we wszystkich czterech próbach. Wynik charakteryzacyjny nie jest zgodnością HTTP. Limity bez zmian.
- **OPT1-AUD-R01 i 4C-REAUD-R01:** nadal otwarte Low, bez poprawki i bez zmiany warunków wznowienia. Objęte zapytania/EF i algorytmy finansowe nie zmieniły się w 6E. 4B-B nadal Deferred.

Źródła: [raport wykonawczy §6–§9](Stage6EImplementation20261226.md#6-rem-o01--s6d-reaud-r01), [rozliczenie prób REM i granic HTTP](../artifacts/stage6e-execution-20261226-current/rem-summary.json), [kontrolowane wyniki normatywne](../artifacts/stage6e-execution-20261226-current/rem-controlled-final.json), [analiza przyczyny](../artifacts/stage6e-execution-20261226-current/rem-cause-review.md). Wszystkie nowe próby są poza formalnym baseline 6472; niezależny audyt powinien ocenić zakres wpływu i dalszą klasyfikację. Osobna decyzja właściciela o naprawie albo pozostawieniu ryzyka dla całego etapu nadal wymagana.

## Zachowane odroczenia i ograniczenia

- **4B-B pozostaje Deferred**; odbiór 6D nie rozpoczyna projektowania ani implementacji rabatów globalnych i nie zmienia warunku wznowienia 4C-REAUD-R01.
- Przyszła ocena wydajności i współbieżności BigInteger oraz wcześniejsze ograniczenia pomiarów R05 pozostają otwarte w dotychczasowym zakresie, bez SLA.
- WPF pozostaje definitywnie poza rozwojem i obowiązkową regresją, z zachowanym kodem/testami i nierozwiązanymi problemami schowka oraz fokusu. Wycofanie zakresu nie oznacza naprawy.
- **6E E0–E6 wykonane, bez formalnej akceptacji; E7–E9 nierozpoczęte**, a cały etap 6 nieodebrany. Oczekiwanie na osobne zlecenie niezależnego audytu. Ten rejestr nie zleca napraw ani prac kolejnego etapu.
