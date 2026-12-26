# Rejestr otwartych ustaleń — stan 2026-12-26

Rejestr aktualizuje stan po [formalnym odbiorze 6D](Stage6DAcceptance20261226.md). Nie zastępuje historycznych raportów ani ich dowodów. Wszystkie cztery poniższe ustalenia pozostają **otwarte, Low i nieblokujące** w zaakceptowanym zakresie. S6D-AUD-R01 i S6D-AUD-R02 zostały formalnie zamknięte 2026-12-26 i nie są otwartymi ustaleniami.

| Identyfikator | Klasa i status | Opis | Warunek dalszej obsługi / źródło |
|---|---|---|---|
| **S6D-REAUD-R01** — obserwacja **REM-O01** | **Low, otwarte, nieblokujące odbioru 6D**; właściciel przyjął pozostawienie 2026-12-26 | Utrata pojedynczej aktywacji „Szczegóły” wskutek wymiany przycisku pomiędzy zdarzeniami wskaźnika. Nazwa i dane pozycji pozostają zachowane; ponowne kliknięcie otwiera panel. Problem nie został naprawiony | Szczegółowy zapis poniżej; [niezależny reaudyt §5](Stage6DIndependentReaudit20261223.md#5-rem-o01-i-nowe-s6d-reaud-r01-low). Naprawa wymaga osobnego zlecenia; dodatnie ponowienie nie zamyka ustalenia |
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

## Zachowane odroczenia i ograniczenia

- **4B-B pozostaje Deferred**; odbiór 6D nie rozpoczyna projektowania ani implementacji rabatów globalnych i nie zmienia warunku wznowienia 4C-REAUD-R01.
- Przyszła ocena wydajności i współbieżności BigInteger oraz wcześniejsze ograniczenia pomiarów R05 pozostają otwarte w dotychczasowym zakresie, bez SLA.
- WPF pozostaje definitywnie poza rozwojem i obowiązkową regresją, z zachowanym kodem/testami i nierozwiązanymi problemami schowka oraz fokusu. Wycofanie zakresu nie oznacza naprawy.
- **6E pozostaje nierozpoczęte**, a cały etap 6 nieodebrany. Ten rejestr nie zleca napraw ani prac kolejnego etapu.
