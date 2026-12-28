> **Formalny odbiór 6E i zamknięcie etapu 6 — decyzja właściciela 2026-12-28:** **6A–6E oraz cały etap 6 zaakceptowane i zamknięte** po przyjęciu warunkowo pozytywnego niezależnego reaudytu E9, ryzyk i ograniczeń. **Nowy formalny baseline 6507/6507: +35 do 6472/6472 (6D), +747 do 5760/5760 (etap 5)**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4794, GUS offline 13, React 1223, standardowy Playwright 409 (jeden pełny przebieg, retries=0), rzeczywiste React–API–SQL 68. **S6E-AUD-R01, REM-O01 / S6D-REAUD-R01 i E8-UI-O02 formalnie zamknięte.** Pięć **otwartych Low**, z jawną akceptacją ryzyka bez zmiany klasyfikacji: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**. Pierwsze Playwright **402/409**, dodatkowe E9 **26/38**, cztery testy indeksu i historyczne próby zachowane poza baseline; późniejsze 409/409 nie zamyka niewyjaśnionych opóźnień. Dwa odtworzone cykle SQL poprawione, kontrolowany 409 writera uzasadniony i atomowy; luki wyniku dwóch historycznych operacji oraz końcowej kontroli czterech dokumentów/replay pozostają. Przed odbiorem zgodność źródeł **1289/1289**, historii **6946/6946**, archiwum **1325/1325** i czterech manifestów potwierdzona; bez ponawiania regresji i edycji kodu/testów. Dowody lokalne zachowane; **zewnętrznej kopii nie wykonano**, surowych artefaktów nie ma w czystym klonie. **4B-B Deferred; WPF wycofane z rozwoju i obowiązkowej regresji**, problemy zachowane. Jeden commit i zwykły push jawnie zlecone przez właściciela. Bez operacji bazy roboczej/live KSeF/GUS. **Punkt zatrzymania: po publikacji oczekiwanie na decyzję właściciela, bez analizy ani planu kolejnego etapu.** [Raport odbioru](Stage6EAcceptance20261228.md), [aktualny rejestr ustaleń](OpenFindings.md). **Wszystkie wcześniejsze sprzeczne statusy poniżej są historią zastąpioną tą decyzją wyłącznie w zakresie bieżącego statusu.**

> **Status wykonawcy E8 — 2026-12-27:** na osobne zlecenie właściciela poprawiono indeks S6E-AUD-R01, dwa potwierdzone mechanizmy deadlocku S6E-AUD-R02 oraz renderer REM-O01 / S6D-REAUD-R01; dodatkowo usunięto zasłanianie ostatniej pozycji poziomym paskiem (E8-UI-O02). Końcowa świeża regresja **6507/6507**, **+35 względem formalnego baseline 6472/6472, który pozostaje bez zmian** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4794, GUS offline 13, React 1223, standardowy Playwright 409 — jeden pełny przebieg, retries=0, rzeczywiste React–API–SQL 68). Dodatkowe próby poza liczeniem: naturalne 60/60 pierwszych aktywacji i zapisów SQL; dwie pełne serie po trzy rundy: 24/24 równoległych zapisów, 132000 poprawnych pozycji i 24/24 replay, XE bez deadlocków. **S6E-AUD-R02 pozostaje otwarte Low**: writer produktu nadal kontrolowanie odmawia 409 przy pełnych Shared; jeden wcześniejszy timeout długiej serii nierozstrzygnięty, zachowany mimo dodatniego powtórzenia. Pozostałe poprawki wykonawcze wymagają niezależnego potwierdzenia, bez formalnego zamknięcia ustaleń. S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 nadal otwarte poza poprawkami; 4B-B Deferred i problemy WPF zachowane. **6A–6D zamknięte; 6E i cały etap 6 nieodebrane; E9 nierozpoczęte. Punkt zatrzymania: osobno zlecony niezależny reaudyt E8 i decyzja właściciela.** Bez zmiany kontraktów, schematu, migracji, zależności i istniejących testów; bez operacji bazy roboczej/live KSeF/GUS, commita/push. [Raport E8, dowody i ograniczenia](Stage6ERemediation20261227.md), [ustalenia](OpenFindings.md). Wcześniejsze statusy E0–E7 są historią zastąpioną tym zleceniem w zakresie E8.

> **Status wykonawcy 6E E0–E6 — 2026-12-26:** właściciel formalnie zaakceptował plan i zlecił wyłącznie E0–E6. Pakiety wykonane; pełna świeża regresja **6472/6472**, **+0 do formalnego baseline 6472/6472**, który pozostaje bez zmian (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1223, standardowy Playwright 383 — jeden pełny przebieg, retries=0, rzeczywiste React–API–SQL 67). Zgodność migracji/starych danych, przekroje 6A–6D i pomiary do 100000 produktów/10000 linii wykonane, ograniczenia jawne. **REM-O01 / S6D-REAUD-R01 nadal otwarte Low, bez poprawki**: kontrolowane 40/40 strat przy nakładaniu preview, 0/40 bez nakładania; wpływ potwierdzony również dla duplikowania/usuwania. Naturalne pełne serie CPU1/CPU4/CPU4: 60/60 aktywacji i zapisów; dodatni wynik nie zamyka problemu. S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 nadal otwarte, bez automatycznego zamknięcia; 4B-B Deferred, problemy WPF i ograniczenia dowodowe zachowane. Brak zmian aplikacji, istniejących testów, schematu, migracji i zależności; nowe próby dowodowe poza baseline. Własne zasoby posprzątane, historyczne dowody zachowane. **6A–6D pozostają zamknięte; 6E i cały etap 6 nieodebrane. E7–E9 nierozpoczęte. Punkt zatrzymania: osobno zlecony niezależny audyt całego etapu 6.** Bez niezależnego audytu własnej pracy, formalnej akceptacji, operacji bazy roboczej/live KSeF/GUS, commita/push. [Raport wykonawczy, wyniki i ograniczenia](Stage6EImplementation20261226.md), [otwarte ustalenia](OpenFindings.md). Wcześniejsze zapisy o nierozpoczęciu 6E są historią zastąpioną tym zleceniem i wykonaniem.

> **Formalny odbiór 6D — decyzja właściciela 2026-12-26:** 6D (D0–D7, D-F01–D-F20, PLAN6D-R01–R04 i dwanaście kryteriów w zweryfikowanym zakresie) **zaakceptowane i zamknięte** na podstawie niezależnego reaudytu. **S6D-AUD-R01 i S6D-AUD-R02 formalnie zamknięte. Nowy formalny baseline 6472/6472: +177 do 6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1223, standardowy Playwright 383 — jeden pełny przebieg, retries=0, rzeczywiste React–API–SQL 67). Powtórzone pierwotne próby audytu **81/81** oraz nowe **22/25** pozostają oddzielnie, poza baseline. Trzy niezgodne wykonania nowych prób dotyczą **S6D-REAUD-R01 / REM-O01: Low, otwarte, nieblokujące**, jawnie zaakceptowanego przez właściciela; problem utraty kliknięcia szczegółów nie jest naprawiony. S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące; 4B-B Deferred, problemy WPF i ograniczenia dowodowe/pomiarowe zachowane. **6A–6D zamknięte; cały etap 6 nieodebrany; 6E nierozpoczęte, oczekiwanie na osobne zlecenie bez jego analizy/przygotowania/implementacji.** Przed odbiorem zgodność źródeł reaudytu 1275/1275 i manifestów dowodów potwierdzona; bez zmiany kodu/testów, ponawiania regresji, operacji bazy roboczej i live KSeF/GUS. Jeden commit i zwykły push jawnie zlecone przez właściciela. [Raport odbioru](Stage6DAcceptance20261226.md), [rejestr otwartych ustaleń](OpenFindings.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-22 — implementacja 6D:** zaakceptowane D0–D7, D-F01–D-F20 oraz PLAN6D-R01–R04 zaimplementowane i zweryfikowane. **6D oczekuje na osobno zlecony niezależny audyt i decyzję właściciela; bez formalnego odbioru.** Końcowa regresja **6416/6416**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1181, standardowy Playwright 375 (jeden pełny przebieg, retries=0), rzeczywiste React–API–SQL 61; 0 błędów/pominięć/flaky w zestawach końcowych. **+121 względem formalnego baseline 6295/6295, który pozostaje bez zmian**; dodatkowe 72 przypadki reaudytu 6C i powtórzenia poza liczeniem. Addytywny odczyt compare, świadomy częściowy Refresh i zmiana waluty z cenami; zachowane A1–A6, PLAN-R01–R05, kopie/receptury, S6C-AUD-R01, finanse i limity. M01–M03 obejmują pełne operacje do 10000 linii/100000 produktów z jawnymi ograniczeniami lokalnych pomiarów, bez SLA. 6A/6B/6C pozostają zamknięte; **6E nierozpoczęte, cały etap 6 nieodebrany**. S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. WPF poza rozwojem i obowiązkową regresją, jego problemy nienaprawione. Brak zmian modelu/migracji/zależności, operacji bazy roboczej/produkcyjnej i live KSeF/GUS; własne izolowane zasoby posprzątane. Bez commita/push i niezależnego audytu w sesji implementacyjnej. **Punkt wznowienia: osobno zlecony niezależny audyt 6D.** [Raport, macierze, pomiary, ograniczenia i manifesty](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md). Wcześniejsze statusy poniżej opisują historię sprzed implementacji 6D.

> **Formalny odbiór 6C — decyzja właściciela 2026-12-22.** Właściciel przyjął pozytywny niezależny reaudyt i z datą **2026-12-22 formalnie zaakceptował i zamknął 6C (C0–C6, C-F01–C-F12, PLAN6C-R01–R04, dziesięć kryteriów) oraz S6C-AUD-R01**. Nowy formalny baseline **6295/6295**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362 (jeden pełny przebieg), rzeczywiste React–API–SQL 39; 0 błędów/pominięć/flaky w końcowych zestawach, **+156 do 6139, +24 do 6271**. Dodatkowe 72 przypadki reaudytu i historyczne próby poza baseline. Manifesty przed odbiorem zgodne: źródła 1254/1254, audyt 150/150, poprawka 158/158, reaudyt 194/194; kod bez zmian po reaudycie. **6A/6B/6C zamknięte; cały etap 6 nieodebrany. Punkt wznowienia: 6D — przygotowanie szczegółowego planu odświeżania danych produktów na fakturze i obsługi zmiany waluty; 6D/6E nierozpoczęte, oczekiwanie na osobne zlecenie.** S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. A1–A6, PLAN-R01–R05, ograniczenia dowodowe/pomiarowe i ostrzeżenia zachowane; WPF poza rozwojem, problemy nienaprawione. Odbiór bez ponawiania regresji i operacji bazy roboczej/live KSeF/GUS; właściciel jawnie zlecił jeden commit i zwykły push. [Rejestr odbioru i ograniczenia](Stage6CAcceptance20261222.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy — poprawka S6C-AUD-R01: 2026-12-21.** Właściciel przyjął wynik niezależnego audytu 6C (6271/6271, dodatkowe 25/27, jedno blokujące Medium) i zlecił wyłącznie R01. Poprawka S6C-AUD-R01 zaimplementowana i zweryfikowana wykonawczo: **6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362, rzeczywiste React–API–SQL 39), 0 błędów/pominięć/flaky; **+24 do 6271/6271, +156 do formalnego baseline 6139/6139**. Dokładny zakres wyniku +1 jest sprawdzany przed resolve i zastosowaniem w reducerze; odmowa zachowuje cały Draft, dialog, zaznaczenie i rozstrzygnięcia. **R01 nie jest formalnie zamknięte, 6C i cały etap 6 nieodebrane; wymagany osobno zlecony niezależny reaudyt i decyzja właściciela.** Formalny baseline **6139/6139 pozostaje bez zmian**; próby audytowe nie zostały automatycznie doliczone. 6A/6B zamknięte, S6B-AUD-R03 otwarte Low poza zakresem bez naprawy, 4B-B Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. A1–A6, PLAN-R01–R05 i PLAN6C-R01–R04 zachowane; bez zmian backendu, HTTP, modelu, migracji, zależności, algorytmów finansowych i limitów. 6D/6E nierozpoczęte; bez rozwoju WPF, operacji bazy roboczej/produkcyjnej, live KSeF/GUS, commita/push i reaudytu we własnej sesji implementacyjnej. [Raport poprawki i dowody](../artifacts/stage6c-remediation/Stage6CRemediation20261221.md), [historyczny audyt](../artifacts/stage6c-audit/Stage6CIndependentAudit20261221.md). Wcześniejsze statusy poniżej są historią.

> **Status wykonawcy 2026-12-21 — implementacja 6C:** zaakceptowane przez właściciela C0–C6 oraz PLAN6C-R01–R04 wykonane i zweryfikowane. **6C zaimplementowany, oczekuje na osobno zlecony niezależny audyt i decyzję właściciela; bez formalnego odbioru.** Końcowa obowiązkowa regresja **6271/6271** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1092, standardowy Playwright 358, rzeczywiste React–API–SQL 37), 0 błędów/pominięć/flaky; **+132 do formalnego baseline 6139/6139, który pozostaje bez zmian** (React +90, Playwright +27, realne +15). Nowe kontrolki React/AG Grid i persystencja SQL zweryfikowane; pomiary kartoteki 100 tys. i dokumentów do 10000 pozycji z jawnymi ograniczeniami. 6A/6B pozostają formalnie zamknięte, S6B-AUD-R01/R02 zamknięte; **S6B-AUD-R03 otwarte Low, nieblokujące, poza zakresem, bez naprawy**. A1–A6, PLAN-R01–R05, backend/kontrakty/model/migracje/zależności/algorytmy i limity zachowane. Wyłącznie własne syntetyczne bazy, własny host/baza/keyring posprzątane; bez operacji bazy roboczej/produkcyjnej, rozwoju WPF, commita/push i niezależnego audytu w sesji implementacyjnej. **6D/6E nierozpoczęte; punkt wznowienia: decyzja właściciela o niezależnym audycie 6C.** Cały etap 6 nieodebrany; 4B-B Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. [Raport, macierze, ograniczenia i manifesty](../artifacts/stage6c-implementation/Stage6CImplementation20261221.md). Po raporcie praca zatrzymana. Wcześniejsze statusy poniżej są historią.

> **Formalny odbiór 6B — decyzja właściciela 2026-12-20:** pakiet B1–B6 i dziewięć kryteriów zakończenia zaakceptowane; **6B formalnie zamknięty**, S6B-AUD-R01/R02 formalnie zamknięte po pozytywnym ponownym audycie, 0 nowych ustaleń. Nowy formalny baseline **6139/6139** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22), **+145 do 5994/5994**; dodatkowe **27/27** scenariuszy audytowych poza baseline. Pierwotna implementacja i pierwszy audyt 6106/6106; poprawki i reaudyt 6139/6139. Manifest poprawek 11227/11227, reaudytu 3411/3411 zgodne przed odbiorem; kod bez zmian po audycie. **S6B-AUD-R03 pozostaje otwarte Low, nieblokujące, poza zakresem 6B (500/413), bez naprawy.** 6A pozostaje zamknięte, cały etap 6 nieodebrany. **Punkt wznowienia: 6C, nierozpoczęty; oczekiwanie na osobne zlecenie, bez analizy/przygotowania/implementacji 6C–6E.** A1–A6, PLAN-R01–R05 i rzeczywiste ograniczenia audytów zachowane; WPF poza rozwojem i obowiązkową regresją. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. Odbiór bez ponawiania regresji/audytu i bez operacji bazy roboczej; jeden końcowy commit i zwykły push jawnie zlecone przez właściciela. [Rejestr odbioru i ograniczenia](Stage6BAcceptance20261220.md). Wcześniejsze statusy poniżej są historią, zastąpioną tą decyzją.

> **Formalny odbiór 6A — decyzja właściciela 2026-12-17:** pakiet 6A, S6A-AUD-R01–R06 i S6A-REAUD-R01/R02 zaakceptowane i zamknięte na podstawie końcowej niezależnej weryfikacji i jej manifestu. Nowy formalny baseline **5994/5994** (.NET bez WPF 4650, GUS offline 13, React 983, standardowy Playwright 331, rzeczywiste React–API–SQL 17), **+234** względem 5760/5760; 1128 dodatkowych niezależnych wykonań bez doliczania. A1–A6, PLAN-R01–R05 i jawne ograniczenia zachowane. Cały etap 6 nieodebrany; 6B–6E nierozpoczęte. **Punkt wznowienia: 6B — powiązania produktów z pozycjami faktur, resolver i snapshoty. Status: nierozpoczęty.** 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące; WPF definitywnie poza rozwojem i obowiązkową regresją, problemy zachowane. Bez operacji bazy roboczej i ponawiania regresji/audytu. [Rejestr odbioru i ograniczenia](Stage6AAcceptance20261217.md). Poniższe wcześniejsze statusy są historią, zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-17 — pakiet naprawczy 6A:** na zlecenie właściciela zaimplementowano S6A-AUD-R01–R06. Pełna świeża regresja **5931/5931** (.NET bez WPF 4626, GUS offline 13, React 959, standardowy Playwright 322, rzeczywiste API/SQL 11), 0 błędów/pominięć; **+107** względem 5824/5824. SQL dla stron 1/50/100: 8/8/8 rund protokołu i 24/24/24 z rzeczywistą autoryzacją repozytorium. Gotowe do osobno zleconego niezależnego reaudytu. Ustalenia nie są formalnie zamknięte, 6A/etap 6 pozostają nieodebrane; 6B–6E nierozpoczęte. Formalny baseline etapu 5 nadal **5760/5760**. Wyłącznie izolowane bazy testowe; bez operacji bazy roboczej, nowych migracji, commita/push. Raport: [Stage6AAuditFixes20261217.md](Stage6AAuditFixes20261217.md). Poniższe wcześniejsze aktualizacje zachowano jako historię.

> **Historyczny status 2026-12-15:** plan 6A–6E formalnie zaakceptowany z PLAN-R01–R05. 6A zaimplementowany i zweryfikowany: 5824/5824 (+64). Następny krok: niezależny audyt 6A. Bez odbioru 6A/etapu 6 i bez rozpoczęcia 6B. Wcześniejsze zapisy propozycji poniżej opisują historię przygotowania planu.

# Etap 6 — szczegółowy plan implementacji katalogu produktów i usług

Data: **2026-12-15**. Status: **plan 6A–6E formalnie zaakceptowany 2026-12-15 z PLAN-R01–R05; wyłącznie 6A zaimplementowany i zweryfikowany; gotowy do niezależnego audytu**. Decyzje A1–A6 są zaakceptowane w zleceniu przygotowania planu; akceptacja planu nie stanowi formalnego odbioru 6A ani etapu 6. Pierwotne zadanie planistyczne zostało następnie rozszerzone osobnym zleceniem implementacji wyłącznie 6A.

## 1. Stan odniesienia i pierwszeństwo ustaleń

Gałąź `master`, HEAD **`e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`**. Na wejściu `git status --short`: tylko `?? docs/Stage6ProductCatalogAnalysis.md`; brak zmian śledzonych i stagingu. Nie pobierano zmian z sieci, więc stan zdalnego serwera nie jest potwierdzony. HEAD nie zmieniono.

Etap 5 formalnie odebrany. Baseline **5760/5760**: .NET bez WPF 4539, GUS offline 13, React 908, Playwright 296 oraz 4 rzeczywiste API/SQL. 23 zastosowane migracje i opublikowany `central-technical-2026-12-13`, sequence 2, 14 VAT / 7 podstaw / 307 walut to stan udokumentowany odbiorem, bez ponownego sprawdzania bazy w tej sesji.

Źródła: AGENTS.md, [kontekst](XKSEF_CONTEXT.md), [aktualizowana analiza](Stage6ProductCatalogAnalysis.md), [specyfikacja sprzedaży](SalesInvoiceFunctionalSpecification.md) (§3–5, §20, 3.2.5/3.2.6, techniczna część §28), [plan sprzedaży](SalesInvoiceImplementationPlan.md) (etap 6), [odbiór etapu 5](Stage5Acceptance20261213.md) oraz kod wskazany w §3. Aktualne A1–A6 mają pierwszeństwo przed dawnymi rekomendacjami. Nie zmieniamy historycznych dokumentów odbioru.

WPF definitywnie wycofany z rozwoju. Prośba o zakres obu klientów oznacza dla WPF **brak implementacji, dostosowań i nowych testów WPF**. Zachować jego kod/testy i historyczne nierozwiązane problemy. Wyłączenie regresji dotyczy dokładnie namespace `xKsef.Tests.Wpf.` (249 dotychczasowych przypadków), nie projektu testowego/Windows ani współdzielonych testów.

Aplikacja nie interpretuje prawa podatkowego. Użytkownik wybiera VAT. Kontrole dotyczą struktury, precyzji, możliwości kalkulatora, obsługiwanego FA(3), konfiguracji użytkowej i autoryzacji. Nie powstaje kwalifikator podatkowy ani ostrzeżenia prawne.

## 2. Kontrakt funkcjonalny A1–A6

| Decyzja | Wymagana realizacja | Dowód odbiorowy |
|---|---|---|
| A1 | Code opcjonalny; trim skrajnych białych znaków; pusty → null; unikalny niepusty per tenant bez rozróżniania wielkości liter, także u nieaktywnych. Zmiana/usunięcie kodu dozwolone. Nazwy/GTIN powtarzalne. Id obowiązkowy i niezmienny. Bez generatora kodów | Testy normalizacji, SQL unikalności i równoległych zapisów, zmiana/null/zwolnienie kodu, odrębne tenanty |
| A2 | Products.Read, Products.Write, Products.ChangeActiveStatus; Inherit/Allow/Deny. Admin domyślnie wszystkie, User tylko Read; administrator nadaje/odbiera. Wybór na fakturze dodatkowo wymaga jej edycji | Macierz praw API/serwis/UI oraz cofnięcie praw/członkostwa podczas operacji |
| A3 | Jeden formularz nowego produktu/kopii/z pozycji. Kopia bez kodu, nowy Id, aktywna. Prefill z wiersza edytowalny. Zapis produktu niezależny od Draft. Sukces z faktury powiązuje Id, bez nadpisania danych wiersza | Kopia nieaktywnego, zmieniony prefill, anulowany/usunięty Draft, zachowanie wszystkich wartości wiersza po zapisie produktu |
| A4 | Ręczny pusty wiersz ma null; nowy katalogowy 1. Istniejący zachowuje ilość, a null zmienia się na 1. Duplikat zachowuje ilość. Produkt nie ma domyślnej ilości | null/0/ujemna/ułamkowa ilość, nowy wiersz i duplikat; brak pola ilości produktu w DTO/SQL/UI |
| A5 | Wybór w pustym i wypełnionym wierszu nadpisuje wszystkie odpowiadające pola katalogowe, także null; bez porównania, selekcji pól, ostrzeżeń i potwierdzeń. Cena wraz z Net/Gross. Rabat, data, metoda VAT bez zmian; ilość według A4. Dalsza edycja ręczna i autonomia obu stron | Jedna macierz pól, test pełnego i pustego wiersza, brak dialogu nadpisania, późniejsze zmiany katalogu nie zmieniają żadnej faktury |
| A6 | Nazwa produktu → Description pozycji. Opis produktu zostaje w katalogu. Nazwa na fakturze edytowalna | Odrębne nazwa/opis, brak opisu w danych pozycji i projekcji eksportowej |

Dwa wcześniejsze wymagania pozostają w swoim zakresie: wybór reakcji na dodawany ponownie produkt oraz osobne jawne odświeżanie już powiązanej pozycji. Nie są dodatkowymi pytaniami przy wyborze produktu w konkretnym wierszu A5. Otwarcie Draft może jedynie sygnalizować różnice. Żadna zmiana katalogu, GET, publikacja katalogu centralnego ani zwykły zapis faktury nie uruchamia aktualizacji pozycji.

## 3. Architektura i rzeczywiste punkty integracji

Zachować Domain → Application service → repository/EF → API; React korzysta z istniejącego ApiClient/RequestContext. Bez mikroserwisu, nowego mediatora, event sourcing, temporal tables, globalnej przebudowy CRUD i nowych bibliotek. Produkt stanowi jeden agregat z kolekcją cen.

| Obecny obszar/pliki | Planowana odpowiedzialność |
|---|---|
| `XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs`, `SalesInvoice.cs` | Nullable SourceProductId/ProductSourceSnapshot, bezstratne ToDraft/ToInput, lokalne wartości niezależne od źródła |
| Nowe `XKsef.Domain/Products/` | Product, ProductPrice, typ produktu, reguły danych i aktywności, wersjonowany snapshot źródła; bez I/O i interpretacji prawa |
| Nowe `xKesf.Application/Products/` | IProductService/IProductRepository, komendy i zapytania; walidacja, aktor, prawa, listy i stabilne tworzenie |
| `xKesf.Application/Tenants/ITenantPermissionService.cs`, `TenantPermissionPolicy.cs` | Trzy nowe nazwy praw, User.Read, niezależna gałąź produktów i warunek Products.Read dla pozostałych praw produktu |
| `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs`, `XKsef.Domain/ReferenceData/VatPreferences.cs` | Rozszerzenie istniejącego resolvera o produkt i zachowanie historycznych źródeł; autoryzacja zależna od wywołanej funkcji |
| `xKesf.Application/SalesInvoices/SalesInvoiceService.cs`, Operations, Snapshots, History | Intencje przypisania/linkowania/refresh, snapshot i nowy hash/projekcja; brak odświeżania historii |
| `xKsef.Infrastructure/Persistance/AppDbContext.cs`, konfiguracje i repozytoria | Produkty/ceny, RowVersion korzenia, ochrona zapisów i usunięć, composite FK, odczyty paczkowe, metadane linii |
| `TenantAuthorizationTransactions`, `SqlTransactionLocks`, `SalesInvoicePersistenceScope`, `SalesInvoiceWriteLocks` | Ponowne użycie chronionych transakcji i kolejności blokad; dołączenie produktów bez zmiany istniejącej kolejności faktur/serii |
| `xKsef.Contracts/`, kontrolery i SalesInvoiceContractMapper | DTO produktu i metadane/intencje pozycji; ExactDecimal, ścisła walidacja, ProblemDetails, aktualne prawa |
| `xKsef.Web/src/features/salesInvoices/{types,formState,LineGrid,LineDetails,SalesInvoiceForm}` | Selektor i intencje, atomowe mapowanie A5, A3 bez nadpisania, revision/raw, klawiatura i szczegóły |
| Nowe `xKsef.Web/src/features/products/`, moduł strony; `src/app/App.tsx`, `AppShell.tsx` | Katalog `/app/products`, wspólny formularz, paczkowy wybór i nawigacja Kartoteki |
| Istniejący panel uprawnień użytkowników i platforma sesji | Prezentacja trzech praw, odświeżenie efektywnych możliwości; bez nowego systemu ról |

Istotne ustalenia z kodu:

- `TenantPermissionPolicy.Allows` obecnie wiąże niemal wszystkie prawa biznesowe z SalesInvoices.Read. Produkty potrzebują jawnego wyjątku grupowego, analogicznie do niezależnego prawa serii, z własnym warunkiem Products.Read. Nie zmieniać warunków istniejących praw faktur.
- `VatSettingsService.Authorize` wymaga obecnie SalesInvoices.Read, a zapis ustawień firmy Tenant.PermissionsManage. Katalog produktów nie może używać tej publicznej funkcji jako wymogu odczytu faktur. Wyodrębnić wewnątrz istniejącej implementacji współdzielone ładowanie danych i czyste rozstrzyganie; publiczne operacje ustawień zachowują swoje prawa. Serwis produktu autoryzuje produkt, serwis faktury fakturę i nowy wybór produktu.
- `AppDbContext.SaveChangesAsync` rozpoznaje zapisy faktur/serii i autoryzacji; nowe Product/ProductPrice nie zostaną automatycznie objęte jego ochroną. Dodać ich obsługę i guard chronionej transakcji/tenanta, także dla zmiany samej ceny, oraz zakaz usuwania Product. Nie uznawać samego użycia DbSet za ochronę do COMMIT.
- Repozytorium kontrahentów pobiera pełną listę i nie posiada kontraktu RowVersion. Użyć wzorca dialogu i obsługi błędów, nie tych ograniczeń.
- Hash operacji ma rzeczywiste wersje v1/v2/v3. Snapshot zatwierdzenia rozróżnia m.in. `fa3-model-v1/v2`, a historia biznesowa format 1. Nowych danych nie dopisywać do zamrożonych projekcji bez rozdzielenia wersji.

## 4. Model produktu i ograniczenia danych

| Pole | Proponowany typ/limit | Reguła |
|---|---|---|
| Id, TenantId | Guid niepuste | Id nadawane raz, nigdy zmieniane; tenant z kontekstu |
| Name | nvarchar(512) | Wymagana niepusta po normalizacji; mapuje się na nazwę pozycji |
| Kind | enum Product/Service | Ścisła walidacja wartości; nie określa VAT/procedur |
| Code | nvarchar(50), nullable | A1; zachować zapis wielkości liter do wyświetlania, porównanie SQL case insensitive |
| Unit | nvarchar(256), nullable | Opcjonalny tekst, bez słownika jednostek i domyślnej ilości |
| Description | nvarchar(4000), nullable | Tylko katalog, bez automatycznego eksportu |
| Gtin | nvarchar(20), nullable | Tekst, zera wiodące zachowane; bez unikalności i zewnętrznej weryfikacji |
| Pkwiu, Cn, Pkob | nvarchar(50), nullable | Istniejące limity pozycji; jawne dane użytkownika |
| Gtu | nvarchar(6), nullable | Dotychczasowy kontrakt techniczny |
| Procedure | Istniejący nullable enum | Ścisłe wartości; bez wnioskowania podatkowego |
| Annex15 | Istniejący enum QualificationValue: Unknown/No/Yes, SQL int | Bez audytu/potwierdzenia z innej faktury; przy przeniesieniu adapter do QualificationDecisionData z rzeczywistym pochodzeniem UserProposed albo Unresolved, bez DeterministicRule |
| DefaultTaxCode | nvarchar(16), nullable | null = dziedzicz; konkretny znany kod katalogu technicznego; może być obecnie wyłączony preferencją firmy |
| ExemptionMode | Inherit/None/Explicit | Wspólny istniejący model; None zatrzymuje dziedziczenie |
| ExemptionBasis / ReferenceId / Reference | Istniejący rodzaj/tekst do 256 i rzeczywisty ReferenceValueSnapshot | Rodzaj i treść łącznie; katalog albo tekst własny; źródło zapisuje serwer |
| VatReference | Nullable istniejący ReferenceValueSnapshot | Zachowane rzeczywiste źródło wybranego kodu; bez udawania aktualnej publikacji |
| IsActive | bool | Create zawsze true; osobna operacja aktywności |
| Prices | 0..N ProductPrice | Jedna cena na walutę, bez konwersji |
| CreatedBy/At, UpdatedBy/At | nvarchar(450), datetimeoffset UTC | Audyt z serwera, niezależny od historii faktur |
| RowVersion | rowversion (8 bajtów) | Wersja całego agregatu; zmiana ceny wymusza UPDATE korzenia |
| CreationHashVersion, CreationPayloadHash | nvarchar(32), binary(32) | Niezmienny fingerprint pierwszego tworzenia, wyłącznie do ochrony retry |

ProductPrice: TenantId, ProductId, Currency char/nvarchar(3) zgodne z obecnym kodem ISO, Amount decimal(22,8), PriceBasis Net/Gross, opcjonalny zapisany CurrencyReference. Ilość, rabat i metoda VAT nie są polami produktu/ceny. Amount wymagane i nieujemne; brak ceny oznacza brak rekordu. Cena zero jest rzeczywistą ceną zero. Usunięcie wpisu ceny dozwolone jako edycja kolekcji; produkt nie jest fizycznie usuwany.

Nowa cena wymaga waluty obsługiwanej przez bieżące przecięcie katalogu technicznego, FA(3) i sales-v4, obecnie waluty dwumiejscowe. Istniejąca cena/snapshot po wycofaniu waluty pozostaje czytelna i zachowana przy niezwiązanej edycji; nowy nieobsługiwany wybór nie przechodzi. Nie kopiować tej kontroli jako nowej listy walut w module produktów.

Indeks normalizować przez zgodne z .NET Trim usunięcie skrajnych białych znaków i zamianę pustego na null, przed sprawdzeniem limitu. SQL kolumna Code otrzymuje jawną kolację `Latin1_General_100_CI_AS_SC` i filtrowany UNIQUE `(TenantId, Code) WHERE Code IS NOT NULL`; bez filtra aktywności. Nie używać porównania zależnego od domyślnej kolacji bazy ani ToLower w zapytaniu. Akcentów nie usuwać. Backendowy precheck korzysta z tej samej kolumny/kolacji, a ostateczna ochrona to indeks SQL. Kontrakt trim testować również tabulatorem/NBSP/innymi skrajnymi białymi znakami; nie rozszerzać normalizacji o usuwanie spacji wewnętrznych lub łączenie wariantów Unicode bez wymagania.

CHECK dla niepustej przechowywanej nazwy/kodu, enumów, Amount >= 0 i stanów podstawy; długości/precyzje w kolumnach. Nie obiecywać, że SQL TRIM domyślnie realizuje wszystkie .NET whitespace: pełna normalizacja jest obowiązkiem backendu; bezpośrednia unikalność case insensitive działa niezależnie od prechecku. Testy realnego SQL potwierdzają kolację, Unicode i wyścig. Nie wprowadzamy dostępu użytkownika do bezpośredniego zapisu SQL.

## 5. Tabele, relacje, indeksy i migracje

| Tabela | Klucze, relacje i indeksy |
|---|---|
| Products | PK Id, alternatywny UNIQUE `(TenantId, Id)`, FK TenantId → Tenants z Restrict; filtrowany UNIQUE kodu; indeksy `(TenantId, IsActive, Name, Id)`, `(TenantId, Gtin, Id)` i `(TenantId, Name, Id)` dobrane do zapytań; bez unikalności Name/Gtin |
| ProductPrices | PK `(TenantId, ProductId, Currency)`; composite FK `(TenantId, ProductId)` → Products `(TenantId, Id)` z Restrict; precyzja 22/8, CHECK basis/kwoty. Bez odrębnej aktualizacji poza agregatem |
| SalesInvoiceLines | Addytywne nullable SourceProductId uniqueidentifier, ProductSourceSnapshot nvarchar(max). Composite FK `(TenantId, SourceProductId)` → Products `(TenantId, Id)` z Restrict, bez kaskad. Indeks `(TenantId, SourceProductId)` filtrowany IS NOT NULL |

Snapshot JSON ma CHECK ISJSON, gdy nie jest null; sparowanie SourceProductId/snapshot oraz zgodność wewnętrznego ID/formatu sprawdza backend/guard. Nie tworzyć relacji do historycznych tabel snapshotów JSON. Edycja Name/Code/aktywności/ceny nigdy nie aktualizuje SalesInvoiceLines.

Dwie proponowane nowe migracje, bez zmieniania istniejących 23:

1. **6A AddTenantProductCatalog** — Products/ProductPrices, ograniczenia i indeksy. Pusta kartoteka dla istniejących tenantów; bez seedowania produktów i nadpisań praw. Domyślne uprawnienia wynikają z polityki, nie z dopisania Allow wszystkim.
2. **6B AddSalesInvoiceProductSources** — nullable pola i relacja linii. Bez UPDATE starych wierszy, wyszukiwania po ProductCode, domyślnego ProductId i przebudowy historycznych JSON.

Przy generowaniu sprawdzić SQL/Designer/bieżący ModelSnapshot, brak niepowiązanych DDL oraz zgodność modelu. Test Up/Down/Up na czystej izolowanej bazie i upgrade bazy z zestawem 23 migracji, Draft/Approved/Issued oraz historią, numeracją, referencjami. Porównać liczniki i SHA-256 niezmienianych danych/JSON przed/po; wynik starych pól i wersji ma być identyczny. Dopuszczalna zmiana fizycznego układu schematu nie jest backfillem danych.

Down 6B odmawia, gdy którakolwiek linia ma nowe metadane albo historyczne zatwierdzenie/obraz/operacja korzysta z nowego formatu; nie usuwa ich, żeby umożliwić rollback. Down 6A odmawia przy produktach/cenach lub nowych nadpisaniach uprawnień produktów, po uprzednim cofnięciu 6B. Kontrole przed DDL; odmowa bez częściowego schematu. Przy danych niezgodnych ze starszym kodem kontrolowany restore jest właściwą ścieżką. Nie traktować Down jako uniwersalnego rollbacku aplikacji.

Wdrożenie robocze nie jest częścią zadania 6A ani samej zgody na plan: osobne zlecenie, zweryfikowany backup/restore, zatrzymanie zapisujących klientów, kontrola danych i migracji przed/po, smoke React/API, bez automatycznej migracji przy starcie. Obecny mechanizm odmowy startu API przy niezgodnej historii pozostaje. Na etapie planowania nie generowano ani nie wykonywano migracji i nie otwierano bazy. W później zleconym 6A migrację przygotowano i zweryfikowano wyłącznie na izolowanych bazach testowych, zgodnie z raportem pakietu.

## 6. Serwisy, walidacja i kontrakty HTTP

Proponowane IProductService: list/get/create/update/changeActiveStatus; repozytorium przyjmuje TenantId jawnie przy każdej operacji. Kontroler z istniejącymi Authorize, TenantAuthorizationFilter, NoStore i wspólnym ProblemDetails. DTO nie przyjmuje TenantId, aktora, audytu, arbitralnego snapshotu źródła ani aktywności w zwykłym zapisie.

| Endpoint | Wejście/wyjście | Wymagane prawa |
|---|---|---|
| GET `/api/products` | q, active=active/inactive/all, kind, currency, sort/direction, page/pageSize; items/total/page i bieżące możliwości | Products.Read |
| GET `/api/products/{id}` | Szczegóły, Prices, zapisane referencje, Version Base64 i możliwości | Products.Read |
| GET `/api/products/form-options` | Typy/techniczne katalogi potrzebne formularzowi, bez praw i danych faktur | Products.Read |
| POST `/api/products` | ProductId + dane, ceny; 201 przy pierwszym zapisie, 200 przy zgodnym retry, Replayed i Current | Products.Read + Write |
| PUT `/api/products/{id}` | Pełne dane edytowalne/ceny + Version; Id wyłącznie z trasy; bez IsActive | Products.Read + Write |
| PUT `/api/products/{id}/active-status` | IsActive + Version, zwrot nowej wersji; brak innych pól | Products.Read + ChangeActiveStatus |
| POST `/api/sales-invoices/product-selections/resolve` | Paczka LineId/ProductId/ExpectedProductVersion + waluta i kontekst Draft, tryb Select lub LinkCreated; wynik kanonicznych źródeł i propozycji | Products.Read + SalesInvoices.EditDraft, a dla LinkCreated także Products.Write |
| POST `/api/sales-invoices/product-sources/compare` | Id faktury/Version lub lokalne referencje do podglądu; paczka ID, wynik różnic i aktywności bez zapisu | Products.Read + prawa faktury (odczyt dla porównania, edycja dla późniejszego refresh) |

Jawne odświeżenie używa resolve z osobną intencją Refresh i whitelist grup pól; nie dodajemy kolejnego endpointu trwale zapisującego fakturę. Existing create/PUT/save-and-approve pozostają jedynymi właściwymi zapisami Draft. Nie powstaje Product.DELETE, oddzielny endpoint kopii ani oddzielny endpoint tworzenia z faktury: ten sam POST i formularz. Dla A3 wymaganie prawa edycji sprawdzane w kontekstowej operacji powiązania; zwykły POST katalogu nie przyjmuje InvoiceId jako nowej relacji produktu do faktury.

Wstępne limity techniczne do implementacji: q do 200 znaków, page >= 1, pageSize domyślnie 50 i maksymalnie 100, podpowiedzi do 20, paczka do 200 unikalnych produktów/żądań. Ceny ograniczone unikalnymi znanymi walutami i limitem body, bez zaszycia liczby 307 jako stałego limitu cennika. Dłuższe faktury porównywać w porcjach, bez limitu 200 pozycji na fakturę; istniejące maksimum 10000 pozostaje. Użyć aktualnych limitów body tam, gdzie obowiązują, i sprawdzić reprezentację dużego Draft po dodaniu snapshotów; nie kopiować pełnego cennika/opisu do każdej linii.

Wyszukiwanie: dokładny indeks/GTIN przed prefiksem, następnie nazwa/kod/GTIN; wszystkie w tenantowej projekcji. Znaki `%`, `_`, `[` traktować jako tekst. Whitelist sortowania i Id jako tie-breaker. Nazwy mogą się powtarzać, więc pokazywać indeks/GTIN i jednostkę. Offset/paginacja wystarczają na start, pomiary przed dodatkową infrastrukturą. Licznik total dotyczy serwerowego filtra; lokalna selekcja nie udaje trwałego zaznaczenia całego katalogu. Zaznaczenie dialogu w obrębie otwartej sesji po ID; reset przy zmianie tenanta.

ExactDecimal w kontrakcie i stringi dziesiętne w React; bez JS Number dla cen/ilości/kwot. Enumy zgodnie z istniejącym tekstowym HTTP/numerycznym CLR, walidacja rzeczywistego typu JSON i Enum.IsDefined; nie przyjmować stringu jako liczbowego enumu ani nowych nieznanych wartości. Walidacja struktury/list/duplikatów waluty, null, długości, zakresu i skali przed mutacją. Nie obcinać tekstu ani zaokrąglać cicho. Źródła i wersje referencji tworzy serwer; payload nie może sam nadać pochodzenia Product/Catalog.

Błędy: 400 błędna struktura/typ/precyzja/nieznane ID referencji, 401 sesja, 403 prawo, 404 obcy lub nieistniejący zasób, 409 CodeAlreadyExists/ProductVersionConflict/ProductInactive/OperationPayloadConflict albo zmiana źródła przed nowym przypisaniem. Zachować istniejące 422 walidacji operacji zatwierdzenia; brak ceny może być zapisany w Draft, lecz nie czyni kompletnych obliczeń. Konflikt kodu ma ścieżkę `code` także po SQL 2601/2627; mapować według nazwy ograniczenia, nie każdy duplicate jako kod produktu. Nie ujawniać SQL, obcego tenanta ani danych osoby z nim powiązanej.

## 7. Izolacja, autoryzacja, transakcje i idempotencja

### 7.1. Macierz praw

Rozszerzyć istniejący TenantPermissions.Business i politykę, prezentację efektywnych praw oraz administrację nadpisaniami. Nie tworzyć ról ProductsAdmin ani Products.Manage.

| Operacja | Efektywny warunek |
|---|---|
| Lista/szczegóły/podpowiedzi katalogu | Products.Read |
| Dodaj/edytuj/kopiuj | Products.Read ∧ Products.Write |
| Dezaktywuj/reaktywuj | Products.Read ∧ Products.ChangeActiveStatus; Write nie jest wymagane |
| Wybierz na fakturze / Refresh | Products.Read ∧ SalesInvoices.EditDraft i dotychczasowe warunki edycji dokumentu |
| Dodaj z faktury i powiąż | Products.Read ∧ Products.Write ∧ SalesInvoices.EditDraft |
| Odczytaj historyczne dane pozycji / zapisz zwykłą edycję zachowanego powiązania | Dotychczasowe prawa faktury; bez pobierania aktualnego katalogu i bez wymagania Products.Read |
| Zmień nadpisania uprawnień | Istniejące Tenant.PermissionsManage, wyłącznie Admin |

Admin dziedziczy wszystkie trzy nowe prawa, User tylko Read; Deny obowiązuje również Admin dla praw biznesowych. Read jest warunkiem operacji produktu; Allow Write nie obchodzi Deny Read. Produkty działają, gdy SalesInvoices.Read jest Deny. Wybór na fakturze respektuje obecny warunek SalesInvoices.Read dla SalesInvoices.EditDraft. Dotychczasowa możliwość administratora przywrócenia własnych praw pozostaje.

Bieżące możliwości zwraca backend i UI je stosuje; każda operacja ponownie autoryzuje. Cofnięcie Products.Read usuwa wgląd w aktualny katalog, ale nie snapshot już dostępnej faktury. Nigdy nie używać client-side ukrycia przycisku jako jedynej ochrony. Sprawdzać prawa przy replay i ponownie przed COMMIT.

### 7.2. Tenant i zapis

Każdy SELECT/UPDATE/DELETE wpisu ceny ma TenantId, ProductId i odpowiednią wersję. Composite FK broni SQL przed powiązaniem z obcym produktem. Nie ma globalnego cache wyników produktu bez klucza tenanta; na początek wystarczają odczyty requestowe. Żadne DTO nie ustala użytkownika/tenanta.

ProductRepository rozpoczyna chronioną transakcję `TenantAuthorizationTransactions.BeginBusinessAsync` dla tenanta, bez dokumentów przy samym katalogu. Zapis faktury dołącza do już chronionej transakcji zamiast rozpoczynać zagnieżdżoną. Trzymać wspólną blokadę autoryzacji do końca, z istniejącą wyłączną blokadą przy administracji prawami. Sprawdzenie uprawnień po uzyskaniu blokady i przed COMMIT jest obowiązkowe. Bez mieszania zmiany praw i danych produktów/faktur w jednej komendzie.

Dodać do AppDbContext/guardów rozpoznanie produktów i cen, niezmienność TenantId/Id i fingerprintu, zakaz Deleted dla Product oraz wymóg uczestnictwa zapisu w chronionym protokole. Zmiana samej ceny aktualizuje UpdatedAt/By i wymusza UPDATE Products z Original RowVersion. Nie pozwolić wykonać bezpośredniego SaveChanges ceny z pominięciem wersji korzenia. Po rollbacku wyczyścić niezapisany stan według obecnego wzorca; kolejna komenda nie może użyć cofniętego obrazu.

### 7.3. Kolejność blokad i wyścigi

Nie przestawiać obecnej kolejności operacji faktur/serii/liczników. Zachować: autoryzacja tenanta → OperationId, gdy dotyczy → zasoby dokumentu/nagłówek/seria/liczniki zgodnie z obecnym protokołem → ustawienia VAT → opublikowany katalog → produkty uporządkowane po Id. Zagnieżdżenie katalogu/ustawień potwierdzić względem rzeczywistej kolejności `VatSettingsService.Lock/Load` i `SqlReferenceCatalog` w implementacji; wszystkie nowe ścieżki stosują tę samą kolejność. Zapis produktu nigdy nie bierze później blokady faktury, a odczyt compare nigdy nie przechodzi z shared na exclusive.

Dla nowych przypisań i refresh utrzymać zgodny odczyt źródeł do COMMIT (shared applock per tenant/ProductId albo zgodna blokada SQL). Mutacje produktu biorą odpowiadającą blokadę exclusive przed odczytem i zmianą; dla wielu produktów uporządkowana lista ID. Ochrona centralnej publikacji i preferencji korzysta z istniejących blokad. Nie trzymać wyłącznej blokady całego tenanta do edycji pojedynczego produktu. Nie wykonywać HTTP/live KSeF/GUS w delegate transakcji.

Resolve w osobnym HTTP nie utrzymuje transakcji do czasu decyzji użytkownika. Przy właściwym zapisie faktury serwer ponownie weryfikuje nową intencję i ExpectedProductVersion. Wyścig edycja/dezaktywacja/zmiana preferencji daje 409, bez niejawnego zastąpienia danymi nowszego produktu. Zwykła edycja już zapisanej pozycji używa starego snapshotu, nie nowej wersji produktu. Nie blokować jej dlatego, że produkt został zmieniony albo dezaktywowany.

Timeout/deadlock/anulowanie mapować według obecnego protokołu, rollback całej komendy, bez części cen/wpisów historii. Testy obejmują równoległą zmianę dwóch różnych produktów, by wykazać brak zbędnej serializacji.

### 7.4. Retry produktu i zgodność rejestru faktur

Istniejący rejestr SalesInvoiceOperations ma typy operacji i FK do tożsamości faktury. Nie dopisywać tam produktu z fikcyjną fakturą i nie budować nowego ogólnego rejestru.

Produkt tworzyć z klientowskim stabilnym GUID oraz niezmiennym SHA-256 kanonicznych danych początkowych, wersja `product-create/v1`. Kanonizacja obejmuje wszystkie dane tworzenia po uzgodnionej normalizacji, ceny uporządkowane po walucie, dokładne decimal i typy; nie zawiera audytu/RowVersion ani później rozwiązanych serwerowo snapshotów. Zachować inicjatora w CreatedBy. Retry tego samego ID, inicjatora i fingerprintu daje 200 z Replayed=true i wyraźnie Current, nigdy nie udaje pierwotnego niezmiennego stanu. Inny payload/inicjator to 409; obcy tenant nie ujawnia stanu. Pierwszy zapis z cenami i fingerprintem jest atomowy; konkurencję chroni PK i blokada ID. Późniejsze edycje nie zmieniają fingerprintu. To lokalne rozszerzenie prostego create, bez pełnego nowego workflow operacji.

Po utracie odpowiedzi klient ponawia ten sam ID i zamrożony payload. Nie generuje kolejnego produktu bez indeksu. Po niepewnym PUT najpierw GET; nie ponawia z automatycznie podmienioną wersją. Formularz zachowuje lokalną edycję, pokazuje konflikt i pozwala świadomie wczytać aktualny rekord. Operacja aktywności jest ustawieniem stanu, nie przełącznikiem toggle; chroni ją RowVersion.

Tworzenie faktury, approve/unapprove i save-and-approve nadal używają istniejących OperationId i Original/Current. Zwykły zapis PUT nadal RowVersion; resolve/compare nie zapisuje rejestru. Wprowadzić `sales-invoice/v4` tylko dla rzeczywistych nowych pól/intencji, z zamrożoną projekcją poprzednich danych i nową jawną projekcją produktów. Przy replay wybierać zapisaną wersję przed rozstrzyganiem aktualnych produktów. v1/v2/v3 oraz literalne wektory pozostają identyczne. Nowe pola podane ze starą wersją nie mogą zostać pominięte w hashu i odtworzyć innej operacji. Różny ProductId, tryb LinkCreated/Select/Refresh, wersja źródła, maska refresh lub snapshot muszą zmieniać nowy hash.

## 8. Integracja z pozycjami faktury i snapshot źródła

### 8.1. Trzy odrębne intencje

1. **Select** — A5: świadomy wybór produktu do wskazanego wiersza lub utworzenie nowego. Przenosi aktualne wartości katalogowe; cena i PriceBasis atomowo. Nie ma dialogu różnic ani checkboxów.
2. **LinkCreated** — A3: po niezależnym zapisaniu produktu z pozycji dodaje SourceProductId i kanoniczny snapshot, bez zmiany żadnej wartości pozycji. Nie zmienia ilości null na 1. Nie używa mapowania Select.
3. **Refresh** — wcześniejsze 3.2.6/§20: osobna akcja edycji już powiązanej pozycji, wybrane grupy pól, domyślnie żadna. Aktualizuje tylko te grupy oraz ich podstawy porównania. Nigdy nie uruchamia się przez otwarcie lub zapis.

Intencja w żądaniu to dane wejściowe do walidacji, nie dowód pochodzenia. Utrwalony snapshot buduje backend z produktu/preferencji pod odpowiednią wersją albo zachowuje poprzedni snapshot dla braku nowej intencji. Nie zapisywać arbitralnego ProductSourceSnapshot przekazanego przez klienta jako autorytatywnego. Nie wymuszać ponownego Select tylko dlatego, że użytkownik później ręcznie zmienił nazwę/cenę.

Kontrakt SourceSelection obejmuje Kind, ProductId, ExpectedProductVersion, a tylko dla Refresh whitelist grup; kopia linii podaje osobno OriginalLineId z tej samej faktury. LinkCreated weryfikuje utworzenie produktu przez bieżącego użytkownika i identyfikator/fingerprint operacji create, obok praw i wersji. Nie pozwala przez podanie samej nazwy trybu zastąpić Select dowolnym linkowaniem bez kontroli. Intencje są elementem żądania i hashu; nie stają się ponawialnymi komendami w GET zapisanej faktury.

Dla jeszcze niezapisanego Draft/nowej linii klient przechowuje SourceSelection z ProductId/ExpectedVersion i trybem. Pierwszy zapis kanonizuje podstawę porównania z tej wersji, kontroluje aktywność/prawa i zachowuje aktualne ręczne wartości wiersza, które mogły zmienić się od Select. Ręczne wartości są legalne; ich różnica wobec źródła nie oznacza sfałszowania. Sfałszowanie źródła oznacza podmianę serwerowych metadanych/baseline. Nowy zapis nie może przyjąć niezweryfikowanej historycznej wersji tylko na podstawie przesłanego JSON.

Po zapisie intencja jest skonsumowana, a GET zwraca kanoniczne powiązanie/snapshot, bez ponawiania operacji. Dla zapisanego Draft bez nowej intencji serwer zachowuje źródło z poprzedniego obrazu, weryfikuje zgodność dostarczonych metadanych lub je odrzuca przy podmianie. Nie odświeża ich z katalogu. Reassign tego samego produktu też jest jawnym Select i wymaga aktualnego źródła. Nie dodajemy automatycznego odpinania powiązania po edycji.

### 8.2. Jedna macierz mapowania A5

| Pole katalogu / stan | Efekt Select w istniejącej pozycji |
|---|---|
| Name | Nadpisz Description, bez opisu produktu |
| Code, Unit, Gtin, Pkwiu, Cn, Pkob, Gtu, Procedure | Nadpisz także null; nie pozostawiaj starej klasyfikacji/kodu innego produktu |
| VAT konkretny dostępny | Zastosuj produkt i rzeczywiste źródło Product; wcześniejszy VAT jest zastępowany |
| VAT null (dziedzicz) | Rozstrzygnij użytkownik–firma → firma → system; nie zachowuj starego VAT tylko dlatego, że był touched |
| VAT produktu niedostępny w konfiguracji firmy | Wymagany ręczny wybór; nie wybieraj po cichu innej stawki. Pozostałe dane produktu można zastosować, VAT oznaczyć jako brak wymagającego wyboru; zachować możliwość technicznie dopuszczalnego Draft według obecnego modelu |
| Podstawa Inherit/None/Explicit | Wspólny resolver, w kontekście zw; None zatrzymuje dziedziczenie; nie przenoś starej podstawy niepowiązanego produktu |
| Cena w walucie faktury | Nadpisz UnitPrice i PriceBasis jako parę; bez convert-price, ponieważ to nowa cena, a nie konwersja istniejącej |
| Brak ceny w tej walucie | UnitPrice=null; PriceBasis pozostaje dotychczasowy (dla nowej pozycji bieżący domyślny Net). Nie podstawiaj zera ani ceny z PLN |
| Annex15 | Przenieś jawną informację; nie kopiuj potwierdzenia/audytu z innej faktury; zastosuj istniejące techniczne unieważnienie potwierdzeń |
| Ilość | Dotychczasowa, jeśli nie null; null → 1. Nowy katalogowy wiersz 1 |
| Rabat, indywidualna data sprzedaży, VatMethod dokumentu i inne pola bez odpowiednika | Bez zmian; nie zmieniaj kwotowego rabatu przez sam Select |
| SourceProductId i snapshot źródła | Nowe źródło/baseline Select, niezależne od późniejszych ręcznych wartości |

Nie zmieniać kalkulatora ani finansowych reguł konwersji dla innych działań. Wybór nowej ceny może spowodować, że zachowany rabat stanie się zbyt wysoki — pokazuje to obecny kalkulator/walidator, bez cichej korekty rabatu. Odpowiednie pary VAT/TaxTreatment/ExemptionBasis aktualizować spójnie przez istniejące adaptery. Żadne pole kartoteki nie ustanawia metody VAT dokumentu.

Dla niedostępnego VAT nie wprowadzać do zapisywanego DTO nowego nieznanego kodu ani sentinela TaxCode. W React stan braku rozstrzygnięcia jest jawny i blokuje wysłanie nowego wyboru do chwili wskazania kodu, o ile istniejący techniczny kontrakt nie reprezentuje jego braku. To brak technicznie reprezentowalnego wyboru, nie ocena podatkowa; nie rozszerzać etapu o przebudowę nullowalności VAT faktur.

### 8.3. Zawartość i częściowa aktualizacja snapshotu

`ProductSourceSnapshot` format 1 zawiera ProductId, wersję formatu i grupy: nazwa, indeks/jednostka/identyfikatory/klasyfikacje, VAT wraz z pochodzeniem, podstawa i jej tryb/źródło, Annex15, cena z walutą i PriceBasis. Każda niezależnie odświeżana grupa zachowuje swój SourceRowVersion, a cena własny kod waluty i informację o braku wpisu. Nie kopiować opisu, wszystkich cen i pełnych katalogów do linii. Nie używać jednej globalnej wersji jako dowodu, że wszystkie pola zostały odświeżone po częściowym Refresh.

Grupy atomowe: cena+PriceBasis+waluta; VAT+TaxTreatment i zależny stan podstawy; rodzaj+tekst+źródło podstawy. Nie dopuścić wyboru połowy pary. Zmiana VAT zw→inny usuwa podstawę jak obecnie, także gdy wynika z Refresh; UI przedstawia jedną zależną grupę zamiast pozornie niezależnych checkboxów sprzecznych pól.

Porównanie trzech stanów: zapisana podstawa źródłowa ↔ obecny produkt oraz zapisana podstawa ↔ lokalne wartości. Zmiana samego RowVersion/opisu/innej waluty nie jest zmianą danych danej pozycji. Wykrywać rzeczywiste różnice, nie tylko token wersji. Stan nieaktywny osobno. Po Refresh nazwy następne porównanie nie zgłasza jej ponownie, ale nadal zgłasza nieodświeżoną cenę.

Dla LinkCreated snapshot przedstawia rzeczywisty zapisany produkt, a pozycja zachowuje własne wartości. Różnice wynikające z edycji formularza produktu są poprawnym stanem początkowym, bez nadpisania faktury i bez udawania identyczności.

### 8.4. Użycie wielokrotne, duplikowanie i cykl życia

Nowa pozycja z dialogu ma nowy LineId i ilość 1. Dodanie produktu, którego SourceProductId już występuje, udostępnia wcześniejsze trzy działania: zwiększ ilość konkretnej pozycji o 1, dodaj nową albo anuluj. Przy wielu pasujących wskazać wiersz. Zwiększenie nie uruchamia Select/Refresh i zachowuje źródło/cenę/VAT/rabat; null → 1, inne wartości +1 w dokładnej skali 6 z kontrolą zakresu. Bez automatycznego scalenia. Bezpośredni wybór w konkretnym istniejącym wierszu A5 nie otwiera tej decyzji.

Duplikat pozycji: nowy LineId, kopia ilości/wartości i snapshotu; bez odświeżenia. Podczas pierwszego zapisu kopii zapisanej linii backend może skopiować kanoniczne źródło z jawnie wskazanego oryginalnego LineId tej samej faktury. Nie uznawać samego klientowskiego snapshotu za zaufany i nie wymagać nowej aktywności produktu dla wiernej kopii. Kopia jeszcze niezapisanej pozycji powiela jej zweryfikowaną przy zapisie intencję. Obcy/nieistniejący oryginał odrzucany. Pełne kopiowanie dokumentu pozostaje później.

Produkt nieaktywny widoczny w katalogu przez filtr i szczegółach, edytowalny zgodnie z Write, reaktywowany osobnym prawem. Nie jest nowym wyborem Select. Zachowany Draft i zatwierdzone/historyczne faktury działają na swoich danych bez blokady przez dezaktywację. Nie proponować aktualizacji z nieaktywnego produktu jako obejścia zakazu nowego użycia; istniejące dane pozostają edytowalne ręcznie, ponowny Select po reaktywacji.

## 9. React: katalog, wspólny formularz i integracja

Katalog w istniejącym menu Kartoteki → Produkty i usługi, `/app/products`. Serwerowy pasek q/typ/aktywność/waluta/sortowanie/strona, lista na obecnym AG Grid Community, cena tylko w wybranej walucie z Net/Gross lub brak. Zachować dostępność, klawiaturę, istniejące układy i wzorzec ContractorDialog. Bez przebudowy globalnej tabeli i nowego frameworka.

Jeden ProductDialog/FormModel obsługuje create/edit/copy/fromLine. Lokalny model niezależny od obiektu pozycji (`structuredClone`/jawne mapowanie); anulowanie nie mutuje faktury. W kopii przenieść dane/ceny, pominąć Id/audyt/fingerprint/RowVersion/kod, aktywność true. Historyczne referencje kopiować z jawnym źródłem serwerowego produktu i wersją lub rozstrzygać jako nowy wybór; nie wysyłać historycznego JSON jako samodzielnego dowodu. To samo dotyczy prefill z faktury: aktualna treść i znane pochodzenie pozostają rozróżnione, bez fikcyjnej aktualizacji źródła.

POST produktu może otrzymać opcjonalny CreateSource: produkt źródłowy/ExpectedVersion dla kopii albo InvoiceId/LineId/ExpectedInvoiceVersion dla zapisanego wiersza. Serwer sprawdza tenant, prawa i wersję przed przeniesieniem historycznych referencji; CreateSource jest tylko wskazaniem do weryfikacji, nie trwałą relacją produktu do faktury. Dla niezapisanej pozycji jej treść jest wejściem ręcznym; pochodzenie można zachować wyłącznie po dopasowaniu do zaufanego źródła na serwerze (np. zachowanych preferencji), w przeciwnym razie treść własna ze źródłem jawnym/ręcznym, bez fabrykowania wersji katalogu. Zmienione w dialogu pole nie dziedziczy pochodzenia innej wartości. CreateSource oraz intencje wyboru referencji wchodzą do fingerprintu create; wszystkie odczyty źródeł paczkowe.

FromLine: nazwa z line.Description, indeks i pozostałe odpowiadające pola, bieżąca cena wyłącznie w walucie dokumentu z PriceBasis, bez ilości/rabatu/metody VAT/opisu faktury jako opisu produktu. Brak ceny daje pusty cennik. Typ towar/usługa wymaga pola w formularzu; proponowany startowy wybór Product jest edytowalnym domyślnym UI, nie klasyfikacją nazwy. Podstawa i VAT z faktycznej wartości pozycji; źródło nowego rekordu nadaje serwer, bez skopiowania potwierdzeń Annex15. Użytkownik może zmienić każdą edytowalną wartość przed zapisem.

Przyciski dodania/edycji/kopii według Write, aktywność według ChangeActiveStatus. Aktywności nie zmienia zwykły formularz PUT. Błędy przy polach, focus pierwszego błędu, konflikt kodu także po wyścigu. 409 wersji zachowuje wszystkie lokalne zmiany/ceny; możliwość odczytu aktualnego produktu i świadomego ponowienia, bez automatycznego merge/overwrite. Anulowanie dialogu produktu z faktury pozostawia wiersz bez zmian.

Selektor w komórce nazwy i przycisk Wybierz produkty: debounce, AbortController, ograniczone podpowiedzi, pełna identyfikacja przy powtarzalnej nazwie/GTIN. Enter wybiera wskazany produkt; Escape zamyka, Tab zachowuje edycję; sam tekst pozostaje ręcznym wpisem. Wielokrotny wybór tworzy nowe pozycje, wyjątek powtórzeń opisany w §8.4. Nie wymieniać AG Grid, stabilnych GUID, wirtualizacji i siedmiu pól szczegółów pozycji.

Przed Select/LinkCreated/Refresh i zmianą waluty `stopEditing` z synchronizacją ostatniej komórki; operacja reducerem na jednym stanie. Nie wykonywać serii niezależnych setState dla ceny i PriceBasis. Kontrolować kontekst tenant/user/session, bieżący LineId, revision, request ID oraz walutę; anulowanie i spóźniona odpowiedź nie nadpisują nowszej edycji. Nie czyścić całego raw/invalid po zmianie jednej pozycji: zachować ilość/rabat i błędy innych wierszy, usunąć tylko raw nadpisanych pól. `touchedFields` nie blokuje A5; po nowym wyborze źródło jest katalogowe, a późniejsze ręczne edycje znów jawne. Zastosowanie zwiększa revision i dirty, nie savedRevision.

A3: sukces POST tworzy produkt, potem LinkCreated dla tego samego wiersza/kontekstu. Nie uruchamia Select ani zapisu Draft. Jeżeli wiersz usunięto, kontekst zmieniono albo przyszła nowsza operacja przypisania, pozostawić produkt zapisany, ale nie podpiąć do innego wiersza. Krótka informacja o zapisaniu produktu i niezastosowanym powiązaniu; nie powtarzać POST z nowym ID. LinkCreated bez zmiany wartości może zostać zastosowany do nadal istniejącego wiersza po zwykłej lokalnej edycji dopiero po sprawdzeniu jego tożsamości/intencji; domyślnie chronić revision i nie nadpisywać nowszego powiązania.

Na ponownym otwarciu Draft porównanie źródeł jest odrębnym żądaniem i nie wpływa na dirty/revision. 403/brak Read katalogu usuwa panel aktualnych produktów, pozostawia dane faktury. Utrata praw faktury/sesji korzysta z istniejącej ochrony sesji. Zachować ochronę wyjścia i zmiany tenanta, a nie dodawać autosave/lease.

## 10. Jawne odświeżanie i zmiana waluty

Dla Draft z prawami produktu/edycji pokazać informację, które pola źródła się zmieniły oraz czy produkt jest nieaktywny. Akcja Odśwież dane z katalogu jest osobna od selektora A5. Domyślnie żadna grupa nie jest zaznaczona; pojedynczo/zbiorczo użytkownik wybiera dopuszczalne grupy. Select nie korzysta z tego panelu. Porównanie i wyświetlenie różnic nigdy nie są warunkiem zapisu lub zatwierdzenia zachowanych danych.

Refresh pobiera bieżące aktywne produkty paczkowo, stosuje wyłącznie wybrane grupy atomowo w lokalnym Draft, aktualizuje odpowiadające baseline i oznacza dirty. Pozostałe lokalne wartości, wersje źródeł i ilość/rabat/data/metoda VAT pozostają. Niedostępny VAT/brak ceny według §8.2. Przed zapisem ponowna walidacja wersji/praw/konfiguracji; przy konflikcie zachować edycję, nie odświeżać reszty grup automatycznie.

Zmiana waluty pozostaje świadomą akcją z istniejącym dialogiem. Rozszerzenie:

1. Zakończyć edycję; zamrozić bieżącą revision i proponowany kod waluty. Pobrać w porcjach ceny dla powiązanych aktywnych produktów w nowej walucie, z wersjami; ręczne/nieaktywne/nieodnalezione wiersze mają brak propozycji.
2. Pokazać propozycje oraz pozycje wymagające ręcznej ceny, bez przeliczania innych walut. Propozycja dla powiązanego wiersza zastępuje cenę dopiero w jawnym zatwierdzeniu zmiany waluty. Nie oznacza odświeżenia nazwy/VAT/klasyfikacji.
3. Potwierdzenie atomowo zmienia walutę, stosuje dostępne pary cena/PriceBasis, pozostałe UnitPrice=null. Aktualizuje jedynie cenową grupę baseline tam, gdzie użytkownik przyjął propozycję; brak przyjętej propozycji nie udaje odświeżenia źródła. Ręczne ceny wymagają uzupełnienia w nowej walucie. Zachować obecne czyszczenie kursu i oznaczenie kwotowych rabatów jako brakujących; rabat procentowy pozostaje. Ilości/daty/metoda VAT bez zmian.
4. Anulowanie lub przestarzała revision/tenant/session nie zmienia niczego. Wyścig źródła przy późniejszym zapisie nie powoduje cichej zmiany ceny. Ręcznie podana cena po zmianie waluty pozostaje legalna bez nowego pobierania produktu.

Dialog waluty to wcześniejsze uzgodnione zachowanie, nie potwierdzenie nadpisania przy Select A5. Nowy brak ceny nie oznacza zera. Automatyczne kursy i pełna obsługa płatności pozostają w późniejszym etapie.

## 11. Obliczenia, historie i wersje formatów

Kalkulator .NET/React nadal `sales-v4`. Brak zmiany B2, metod VAT, skal (ilość 6, cena/jednostkowy rabat 8, procent 4, kwotowy rabat 2, kurs 12), zaokrągleń, wyników częściowych i mechanizmu convert-price. Dane produktu to wejście tego samego kalkulatora. Brak ceny/konflikt źródła nie tworzy nowej matematyki. Metadane ProductId/baseline nie są parametrem podatkowym.

Przeprowadzić nowe pola przez pełny łańcuch: kontrakty i mappery → input/draft/normalize → agregat/linie/ToDraft → persistence i odczyty → read DTO → capture/freeze zatwierdzenia → historia i porównanie → hash/replay → React parse/serialize/duplikat. Przegląd użyć obowiązkowy przed zmianą istniejącej właściwości. Test round-trip musi wykazać brak utraty powiązania nawet przy niezwiązanej zmianie notatki/ilości.

Proponowane nowe wersje:

| Format | Postępowanie |
|---|---|
| ProductSourceSnapshot | Własny format 1 od pierwszej implementacji; nullable brak w starych liniach, grupowe wersje źródła |
| Hash operacji faktury | `sales-invoice/v4` dla nowych metadanych/intencji; v1/v2/v3 identyczne bajtowo i wybierane po zapisanej wersji |
| Projekcja zatwierdzenia | Nowa `fa3-model-v3` dla pozycji z metadanymi produktu, bez zmiany znaczenia `fa3-model-v1/v2`; internal-only dla powiązania/baseline, bez opisu katalogowego |
| Historia biznesowa | Format 2 dla obrazów z nowymi metadanymi, reader rozpoznaje 1 i 2; brak nowych pól nadal serializowany kompatybilnie, null pomijany. Nie przepisywać obrazów formatu 1 |
| ModelVersion faktury/FA(3), CalculatorVersion, RulesVersion | Bez podbijania tylko z powodu kartoteki; jeśli implementacja wykryje rzeczywistą zmianę kontraktu, jawnie opisać ją przed integracją, bez zmiany starych interpretacji |

Reader zatwierdzeń i porównanie ApprovedSalesInvoiceComparison nie mogą pobierać aktualnego produktu ani uruchamiać kalkulatora. Dla starej projekcji porównanie ignoruje nieobecne nowe metadane zgodnie z jej zamrożonym kontraktem, ale nadal wykrywa rzeczywiste zmiany starych pól; dla nowej obejmuje powiązanie i baseline. Nie dopisywać bieżącej wersji źródła do starych zatwierdzeń. Historyczne null pozostaje nieznane, nie pustym snapshotem utworzonym dziś.

Approve/Unapprove zachowują dane dokumentu i istniejącą historię/replay. Zmiana katalogu po zatwierdzeniu nie narusza ApprovedSalesInvoiceComparison i nie blokuje dalszych obsługiwanych operacji. Nowy snapshot zatwierdzenia zawiera faktyczne wartości faktury, także ręczne różnice wobec produktu, a nie aktualną kartotekę. Nie generujemy XML/PDF w etapie 6; wewnętrzne metadane źródła nie są eksportowanym polem FA(3).

## 12. Pakiety, zależności i kryteria odbioru

Kolejność **6A → 6B → 6C → 6D → 6E**. Akceptacja planu i zlecenie implementacji wyłącznie 6A zostały udzielone 2026-12-15. Po jego realizacji i weryfikacji zatrzymać prace przed niezależnym audytem; pozostałych pakietów nie rozpoczynać. Pakiety nie są zmianą architektury ani formalnymi odbiorami etapu; każdy ma pełny zakres walidacji odpowiedni do swoich skutków.

| Pakiet | Zakres i zależności | Warunek ukończenia pakietu |
|---|---|---|
| **6A — zarządzanie katalogiem** | Domain produkt/ceny, migracja tabel, trzy prawa i ich panel, chronione repozytorium i RowVersion, POST/PUT/status/list/get/form-options, retry create, React lista i wspólny formularz create/edit/copy. Współdzielone odczytanie technicznych referencji bez prawa faktur. Zależność: zamknięty etap 5 | Użytkownik rzeczywiście tworzy/edytuje/kopiuje/dezaktywuje/reaktywuje produkt i ceny; A1/A2 oraz katalogowa część A3. SQL potwierdza unikalność/tenant/wyścigi/atomowość i prawa. Katalog działa z Deny SalesInvoices.Read. Brak zmian danych faktur. Testy celowane i build przechodzą; migracja tylko izolowana |
| **6B — bezpieczne powiązania i historia** | Nullable pola linii/migracja, kanoniczny snapshot, intencje Select/LinkCreated/Refresh i kopia linii, wspólny resolver produktu, kontrakty kontekstowe, źródła/preferencje pod blokadami, nowy hash/projekcja/historia, aktualizacja mapperów/ToDraft/capture/guard. Zależność: 6A | API/SQL dowodzi mapowania A5 i LinkCreated bez zmiany danych, autoryzacji przed COMMIT, bezstratnego round-trip, autonomii historii i nieaktywnego produktu, identycznych starych hashy i replay. Resolve bez zapisu; zwykły PUT nie wymaga odczytu produktu. Wszystkie nowe ścieżki mają testy negatywne. Bez prowizorycznego selektora UI |
| **6C — użycie na fakturze w React** | Podpowiedzi i wielokrotny wybór, A4/A5/A6, duplikaty, wspólny formularz z pozycji (A3), atomowe reducer actions/raw/revision, błędy/prawa, obsługa snapshotu po zapisie i duplikacie. Zależność: 6A+6B | Pełny przepływ React→API→izolowane SQL: wybór w pustej/wypełnionej pozycji bez potwierdzeń, manualne pozycje i edycja, produkt z faktury bez zmiany wiersza, zachowane ceny/VAT/rabat/ilości według macierzy. Klawiatura i szczegóły działają, odpowiedzi starego kontekstu są pomijane, retry nie duplikuje produktu |
| **6D — źródła i waluta** | Paczkowe compare i osobny jawny refresh pojedynczy/zbiorczy, grupowe baseline, sygnalizacja dezaktywacji, propozycje cen w istniejącym dialogu waluty. Zależność: 6B+6C | GET/otwarcie/zapis nie zmienia faktury; częściowy refresh aktualizuje tylko grupy i właściwą podstawę porównania. Cena/brak ceny w nowej walucie bez konwersji, kurs/rabat zgodnie z obecnym zachowaniem, anulowanie atomowe. Test nieaktywności, konfliktów i braków uprawnień, realne E2E |
| **6E — regresja i przygotowanie odbioru** | Pełne obowiązkowe zestawy, pomiary SQL/dużego Draft, migracje i kompatybilność wersji, raport manifestu, niezależny audyt i poprawki/reaudyt według ustaleń. Zależność: 6A–6D | Wyniki i dowody bez ukrytych pominięć, brak nowych błędów w wymaganym zakresie, rozliczenie baseline i wszystkich zmian testów, brak ustaleń blokujących; gotowość do formalnej decyzji właściciela, bez automatycznego oznaczenia odbioru |

Wewnątrz 6A kolejno: model/normalizacja i testy → prawa oraz współdzielone referencje → izolowana migracja/repozytorium/SQL → API → React → zintegrowane próby. Wewnątrz 6B najpierw kontrakt źródła i wersje, potem persystencja/resolver/guard i kontekstowe API, na końcu pełne testy zgodności. Nie wdrażać UI z niechronioną tymczasową persystencją.

Dokumentacja każdego pakietu: manifest plików, faktycznie wykonane polecenia i wyniki, ograniczenia/niepowodzenia pośrednie, migracje zastosowane wyłącznie testowo albo roboczo, jawny status bez formalnego odbioru. Odbiór praktyczny 6A/6C może nastąpić przed 6E, ale nie zmienia sam z siebie formalnego baseline całego projektu. Niezależny audyt zlecany oddzielnie; ten plan nie deklaruje, że już został wykonany.

Nie podajemy zobowiązującej daty ani liczby nowych przypadków. Dawne 22–35 osobodni analizy było orientacją dla wcześniejszego podziału, nie estymatą zaakceptowanego szczegółowego harmonogramu. Kolejność i bramki są podstawą planowania.

## 13. Szczegółowa macierz testów

Nowe testy mają wykazywać zachowanie/inwariant, nie tylko powtarzać kod. Wykorzystać istniejące xUnit, fixture izolowanego SQL, testy kontraktów, Vitest i Playwright; bez nowego frameworka. Oczekiwania A1–A6 jawne, a finansowe wyniki ze wspólnych istniejących wektorów i niezależnej arytmetyki, nie z nowej implementacji jako jedynego oracle.

| ID / warstwa | Przypadki i oczekiwania | Pakiet |
|---|---|---|
| **D01 Domain: kod i identyfikacja** | null/pusty/spacje/tab/NBSP → null lub trim; limit po trim; zmiana/usunięcie kodu; niezmienny Id/TenantId. Nazwy i GTIN mogą się powtarzać, GTIN z zerami | 6A |
| **D02 Domain: dane/ceny** | Wymagana nazwa, enumy, długości, 0..N cen, powtórzona waluta odrzucona, cena 0 poprawna, ujemna odrzucona, granica 22/8 i dziewiąte miejsce odrzucone. Jedna cena Net albo Gross, brak ceny różny od zera; brak ilości/metody VAT/rabatu produktu | 6A |
| **D03 Domain: domyślności** | Produkt VAT/null, Inherit/None/Explicit, para rodzaj/tekst; żadnego wnioskowania z Kind/PKWiU/Annex15. Zachowanie starych źródeł przy niezwiązanej zmianie | 6A/6B |
| **A01 Application: prawa** | Admin/User × każde z trzech praw × Inherit/Allow/Deny; Deny Read blokuje mutacje, Allow status nie daje Write i odwrotnie. Products.Read działa z Deny SalesInvoices.Read. Select/LinkCreated wymagają edycji faktury. Odczyt/zapis zachowanego snapshotu faktury działa bez Products.Read | 6A–6C |
| **A02 Application: A3 i kopia** | Kopia nieaktywnego: nowy Id, null kod, aktywna, niezależne ceny; zmiana prefill nie mutuje wiersza. LinkCreated zachowuje każde pole wiersza, także null ilości, cenę/rabat/VAT. Usunięcie/anulowanie Draft nie usuwa produktu | 6A/6C |
| **A03 Resolver** | Pełny łańcuch jawny→produkt→user–firma→firma→system; Select zastępuje dawne touched wartości. Konkretny wyłączony VAT bez fallbacku; null produktu dziedziczy. None zatrzymuje podstawę; zw→inny usuwa ją, powrót stosuje aktualne domyślne. Brak preferencji wymaga wyboru | 6B |
| **A04 Pochodzenie** | Nowe nieznane ID odrzucone; stare ID zmienione/usunięte zachowuje dawny rodzaj/tekst/źródło przy niezwiązanej edycji. Kopia/prefill historycznych danych nie staje się fikcyjnym bieżącym katalogiem. Spoof Product/Catalog/reference JSON odrzucony; stary brak źródła pozostaje nieznany | 6A/6B |
| **A05 Mapowanie A4–A6** | Pusty/wypełniony wiersz; wszystkie pola katalogowe i null; nazwa bez opisu; cena+Net/Gross; brak ceny usuwa dawną cenę. Ilość null→1, 0/ujemna/ułamek zachowane; ręczny nowy null, duplikat zachowuje. Rabat/data/metoda VAT bez zmian | 6B/6C |
| **S01 SQL: tenant i ograniczenia** | Te same kody w różnych tenantach; obce Id ceny/produktu/LineId i composite FK; brak kaskady na faktury; zakaz Product.Delete i niezmienność tożsamości/fingerprintu. Bezpośrednie kolizje PK nie nadpisują innego produktu | 6A/6B |
| **S02 SQL: unikalność A1** | Różna wielkość liter, skrajne whitespace, Unicode, aktywny/nieaktywny, null, powtarzalne Name/Gtin; zmiana/null zwalnia kod. Dwa równoległe create/update na ten sam indeks: dokładnie jeden sukces, drugi kontrolowane pole code; brak częściowego cennika | 6A |
| **S03 SQL: wersje i atomowość** | Dwa edytory, edycja ceny kontra status, zmiana samej ceny zmienia RowVersion korzenia, stara wersja 409 przed częściowym zapisem dzieci. Awaria/anulowanie po zapisie części cen cofa wszystko; bez utraty formularza klienta | 6A |
| **S04 SQL: ochrona autoryzacji** | Bariera kontrolująca cofnięcie praw/członkostwa/aktywności tenanta między odczytem i COMMIT. Transakcje kończą się zgodnie z kolejnością blokad, bez zatwierdzenia po skutecznym cofnięciu. Ominięcie serwisu przez bezpośredni SaveChanges ProductPrice nie omija protokołu | 6A/6B |
| **S05 SQL: świeżość i deadlock** | Edit/deactivate produktu, publikacja katalogu i ustawienia VAT kontra nowy Select/Refresh/LinkCreated. Albo spójna wersja, albo 409 bez efektów. Zachowana linia nie konfliktuje z samą edycją katalogu. Dwa różne produkty pracują równolegle; wiele produktów blokowane w kolejności; timeout/deadlock/cancel zgodnie z istniejącymi kodami | 6B/6D |
| **S06 SQL: retry** | Utrata odpowiedzi po COMMIT create, ten sam GUID/payload i dwa równoczesne retry; jeden produkt także bez kodu. Retry po późniejszej edycji zachowuje bieżący stan, fingerprint pierwotny; inny payload/inicjator konflikt; obcy tenant bez wycieku | 6A |
| **M01 Migracje** | Up/Down/Up, upgrade z 23 migracji, identyczne stare dane/JSON/wersje/liczniki, brak backfill po ProductCode; odmowa Down z danymi/nowym formatem/prawami przed DDL; zgodny model EF/snapshot/historia. Brak operacji roboczej bazy | 6A/6B/6E |
| **H01 Hash/replay** | Literalne wektory v1/v2/v3 bez zmian; różne intencje/ID/snapshot/wersje/maski mają różny v4 hash. Replay po zmianie/dezaktywacji produktu zwraca oryginalny wynik bez ponownego wyboru, zachowuje Original/Current. Nieznana wersja i nowe pola ze starym formatem odrzucone bez efektów; restart/utrata odpowiedzi | 6B |
| **H02 Snapshot/historia** | Stare i nowe obrazy zatwierdzenia i historii, ToDraft/input/DTO/SQL round-trip; nieobecne pola null/pominięte. Get/compare/approve/unapprove nie pobierają aktualnego produktu do rekonstrukcji. Ręczne wartości różne od baseline pozostają; zmiana katalogu nie zmienia porównania Approved | 6B/6E |
| **H03 Częściowy refresh** | Nazwa lokalna i zmieniona nazwa źródła rozróżnione; refresh tylko nazwy aktualizuje jej baseline, cena nadal stara i nadal wykrywana. Atomowe cena+basis i VAT+podstawa. Zmiana samego opisu/innej waluty/RowVersion nie udaje różnicy pozycji | 6D |
| **P01 API/bezpieczeństwo** | 401/403/404/409 i istniejące 422, CSRF, generacja sesji, NoStore, brak TenantId/aktora/IsActive w zwykłym PUT. Błędne typy JSON/enumy/Base64/ID/listy/null/przekroczone skale/duplikaty; brak SQL/sekretów w ProblemDetails/logach | 6A/6B |
| **P02 Zapytania** | Paginacja/filter/sort total po stronie SQL, stabilne Id, dokładny indeks/GTIN i prefiks, literalne LIKE i limit q/stron/paczek, nazwy powtarzalne. Brak odczytu całej firmy i N+1, obce ID paczki nie ujawniają danych. Anulowanie zatrzymuje zapytania | 6A/6D |
| **R01 React: formularz produktu** | Jedna implementacja create/edit/copy/fromLine, czyszczenie kodu/aktywność kopii, ceny Net/Gross, brak ceny/0, walidacja pola code z SQL, uprawnienia przycisków, 409 zachowuje edycję, anulowanie i focus | 6A/6C |
| **R02 React: reducer i siatka** | Atomowe A5, A3 nie zmienia wiersza, dirty/revision/savedRevision, raw tylko nadpisanych pól, zachowany niepoprawny tekst ilości/rabatu/innych wierszy. Aktywny edytor i ostatnia wartość. Wybór bez porównania/potwierdzenia; ręczne wpisanie nazwy nie wybiera produktu | 6C |
| **R03 React: wyścigi** | Debounce, anulowanie, odpowiedzi odwrotną kolejnością, tenant/session/user switch, zmieniona waluta/LineId/revision, usunięty wiersz podczas A3. Zapisany produkt zostaje, ale nie jest podpinany do innego wiersza. Brak niezamierzonego POST/PUT Draft | 6C/6D |
| **R04 React: klawiatura i duplikaty** | Enter/Escape/Tab, powrót fokusu, dwuklik, wybór wielu, trzy reakcje na powtórzony produkt i konkretny wiersz, nowe GUID, maksimum 10000, siedem pól szczegółów i wirtualizacja bez regresji | 6C |
| **R05 Waluta i nieaktywne** | Ceny dostępne/brak/0/inna podstawa, ręczne i nieaktywne wiersze, anulowanie bez zmian, reset kursu i rabatu kwotowego, procent zachowany. Niedostępny VAT bez fallbacku. Brak Read wyłącza aktualny katalog, nie kasuje snapshotu | 6C/6D |
| **F01 Finanse** | Istniejące wspólne wektory .NET/React dla czterech metod VAT, cen Net/Gross, rabatów pozycyjnych, różnych walut i niekompletnego Draft. Wyniki przed/po dodaniu samych metadanych identyczne, brak zmiany sales-v4/B2; dodatni globalny rabat nadal nieobsługiwany | 6B–6E |

### Rzeczywiste scenariusze Playwright → API → izolowany SQL

1. Admin tworzy produkt z cenami PLN Net/EUR Gross; User z Read znajduje go po indeksie/GTIN i wybiera na fakturze. Zapis/GET zgadza się z SQL, cena i podstawa właściwe dla waluty, opis wyłącznie katalogowy.
2. Wypełniony ręcznie wiersz wybiera inny produkt: pełne nadpisanie pól katalogowych bez dialogu; rabat/ilość/data/metoda VAT zachowane. Brak ceny czyści dawną cenę i pokazuje stan niekompletności.
3. Dodanie z faktury z edycją nazwy/ceny produktu w dialogu: produkt zapisany, wiersz bez zmian wartości, powiązany nowym ID. Anulowanie/usunięcie Draft nie usuwa produktu. Wariant utraty odpowiedzi nie tworzy duplikatu.
4. Zmiana/dezaktywacja produktu po zapisie Draft; ponowne otwarcie wskazuje różnice, nie aktualizuje danych i nie blokuje ich zwykłego zapisu. Jawny refresh tylko nazwy aktywnego produktu, kolejne compare nadal wskazuje starą cenę. Zatwierdzony snapshot bez refresh.
5. Admin nadaje Write bez statusu i odwrotnie, odbiera Read; rzeczywiste API odmawia właściwych operacji. Sam katalog działa bez odczytu faktur; wybór na fakturze nie obchodzi braku edycji. Drugi tenant nie odczytuje ani nie wiąże produktu pierwszego.
6. Dwa okna produktu: kolizja kodu i RowVersion. Formularz przegrywający zachowuje dane; cennik nie jest częściowy. Utrata sesji/zmiana firmy podczas zapytania nie przenosi wyników.
7. Ponowne dodanie produktu, wybór konkretnej istniejącej pozycji, zwiększenie ilości bez zmiany jej ceny; duplikat zachowuje ilość i baseline. Bezpośredni Select w wybranym wierszu nie otwiera dialogu duplikatów.
8. Zmiana waluty z cenami obecnymi/brakującymi i pozycją ręczną: propozycje bez konwersji, anulowanie atomowe, zatwierdzenie zgodne z §10, późniejszy konflikt źródła bez nadpisania nowszej edycji.

Testy mockowane istniejącej konfiguracji Playwright zachować i rozszerzyć o UX; scenariusze rzeczywiste muszą potwierdzić proces API i wyłączne połączenie do jawnie zadeklarowanej syntetycznej bazy na wzór `playwright.vat.config.ts`. Nie używać bazy roboczej, rzeczywistych poświadczeń ani live KSeF/GUS. Fixture mają deterministyczne dane i sprzątanie wyłącznie własnych procesów/baz. Zabezpieczyć trace/screenshot już pierwszego niepowodzenia, zgodnie z ograniczeniem końcowego reaudytu etapu 5; nie maskować go samym udanym retry. Trace tylko dla syntetycznych sesji, bez sekretów w raporcie.

### Regresja końcowa i pomiary

Pełna .NET obejmuje Domain/Application/Infrastructure/API/SQL/bezpieczeństwo, także współdzielone testy używane historycznie przez WPF. Wykluczenie tylko `FullyQualifiedName!~xKsef.Tests.Wpf.`; GUS offline 13 jako oddzielnie rozliczany zestaw zgodnie z dotychczasowym raportem. Uruchomić React/Vitest, Playwright mockowane i rzeczywiste API/SQL, build .NET, TypeScript/Vite, zgodność modelu i historii migracji oraz `git diff --check`. Zachować istniejące kontrole licencji i diagnostyki sekretów frontendu; nie rozszerzać zależności.

Nie wpisywać teraz oczekiwanej liczby nowych testów ani deklaracji 5760 jako nowego wyniku. Raport końcowy rozlicza nowe, zmienione, przemianowane i usunięte przypadki względem formalnego baseline. Zmienione oczekiwania istniejących testów uzasadnić A1–A6, bez osłabiania ochrony. Nie liczyć ponownych przebiegów, asercji i audytowych powtórzeń jako nowych przypadków. 249 WPF pozostaje zachowane i wyłączone, bez uznawania jego problemów za naprawione.

Pomiary: 100 tys. produktów dużego tenanta, wiele mniejszych tenantów, zimny/ciepły odczyt, dokładny indeks/GTIN/prefiks, filtrowanie i paginacja; liczba zapytań i plany SQL. Faktura do 10000 linii z powtarzalnymi/różnymi produktami: rozmiar request/response, JSON snapshotów, pamięć, paczkowe compare/resolve, SQL parametry i czas transakcji. Wykluczyć N+1 i brak kontroli limitu body. Obecny limit 4 MB nie jest automatycznie zgodny z najdłuższym możliwym 10000-liniowym dokumentem; nie dodawać pełnego cennika do linii. Jeżeli metadane powodują potwierdzoną regresję względem reprezentowalnego dziś dokumentu, zoptymalizować kontrakt albo przedstawić konkretną zmianę limitu z pomiarem. Bez deklaracji SLA i infrastruktury bez dowodu potrzeby.

## 14. Kryteria całego etapu 6

Etap jest gotowy do formalnego przeglądu, jeżeli:

- A1–A6 przechodzą w rzeczywistym przepływie React/API/SQL; pełna ręczna faktura pozostaje możliwa.
- Dwa tenanty i wszystkie nadpisania praw są izolowane, również w wyścigach, retry i operacjach z faktury; prawa katalogu niezależne od dostępu do faktur.
- Kody są unikalne w bazie także w konkurencji i przy nieaktywnych produktach. Ceny i status respektują RowVersion całego produktu.
- Select, LinkCreated i Refresh mają rozłączne zachowania. Odczyt i zmiana katalogu nie aktualizują żadnego dokumentu, także Draft.
- Powiązania i rzeczywiste pochodzenie przechodzą round-trip i nowe snapshoty; stare JSON, hashe, replay, algorytmy i dane finansowe zachowują interpretację i wyniki.
- Migracje addytywne mają sprawdzony upgrade oraz bezpieczną odmowę Down; brak backfill/modyfikacji starych migracji i danych roboczych bez osobnego zlecenia.
- Wyszukiwanie i porównania są serwerowo ograniczone, paczkowe i bez N+1; pomiary i granice opisane.
- Pełna wymagana regresja i build przechodzą, bez nowych niezaakceptowanych błędów/pominięć. Raport nie ukrywa niepowodzeń pośrednich, ograniczeń ani WPF.
- Niezależny audyt/reaudyt nie pozostawia ustaleń blokujących. Odbiór funkcjonalny/UX, formalny odbiór etapu i ewentualne wdrożenie są jawnie rozróżnione.

Spełnienie technicznych kryteriów nie oznacza automatycznej akceptacji właściciela ani zmiany formalnego baseline. Nie zamykamy przy okazji 4B-B, OPT1-AUD-R01 lub 4C-REAUD-R01.

## 15. Ryzyka i działania ograniczające

| Ryzyko | Ograniczenie i dowód |
|---|---|
| Pomylenie A3 i A5 powoduje nadpisanie pozycji po dodaniu produktu | Osobne intencje i reducer actions; test wszystkich wartości wiersza przed/po A3 |
| Stary snapshot zastąpiony aktualnym produktem przy zapisie/GET | Brak nowej intencji oznacza zachowanie poprzedniego źródła; test Draft/Approved po zmianie/dezaktywacji i bez Products.Read |
| Nowe przypisanie opiera się na przestarzałej/sfałszowanej wersji | Kanonizacja na serwerze, wersja oczekiwana i blokada do COMMIT; negatywne testy źródeł i wyścigów |
| Products.Read zależne od SalesInvoices.Read lub omijanie CSRF/tenantów | Jawne rozszerzenie polityki i współdzielonego resolvera, obecne filtry/platforma, macierz praw i test cofnięcia uprawnień |
| Zmiana ceny nie zmienia wersji korzenia | Guard kolekcji cen i wymuszony UPDATE Products, test równoległego PUT/statusu i bezpośredniego SaveChanges |
| Dwa produkty bez indeksu po utracie odpowiedzi | Stabilny GUID i niezmienny fingerprint create, retry pierwotnego payloadu, test po COMMIT i późniejszej edycji |
| Kolizje kodu przy różnych kolacjach/Unicode | Jawna kolacja SQL, wspólny precheck, UNIQUE także dla nieaktywnych, testy realnego SQL i równoległych zapisów |
| Częściowy refresh fałszywie oznacza całość jako bieżącą | Grupowe baseline i wersje, pary atomowe, test kolejnego compare po odświeżeniu jednej grupy |
| Fałszywe źródło historycznej podstawy | Ponowne użycie zasad poprawek etapu 5: zachowanie dawnej treści/źródła, nowe nieznane ID odrzucane; test kopii i prefill |
| Stare replay/snapshoty zmienione przez nowe właściwości | Nowe wersje projekcji, zamrożone stare hashe i literalne fixture; brak I/O przy historii |
| Spóźniona odpowiedź lub aktywny edytor nadpisuje nowsze dane | StopEditing, revision/request/context/LineId, atomowy reducer i testy odwrotnej kolejności odpowiedzi |
| Cena w innej walucie lub sama podmiana Net/Gross zmienia sens kwoty | Para cena+basis z dokładnej waluty, bez konwersji; atomowy dialog waluty i testy rabatu/ceny brakującej |
| Rozmiar snapshotów/10000 linii i długie blokady | Minimalna projekcja źródła, deduplikacja odczytów, porcje, pomiary body/SQL i czasu, bez obietnicy SLA |
| Rozszerzenie zapytań objętych OPT1 | Ponowna ocena OPT1-AUD-R01 w konkretnym zmienionym zakresie i test kształtu SQL; nie deklarować automatycznego zamknięcia Low |
| Niejawne rozszerzenie zakresu o WPF/prawo/magazyn/etap 7–9 | Wyraźne granice §1/§16 i manifest zmian każdego pakietu |

## 16. Akceptacja planu i granice dalszych prac

Nie zidentyfikowano nowej nierozstrzygniętej decyzji biznesowej, która wymagałaby otwarcia A1–A6. Nazwy klas/DTO, limity techniczne, układ indeksów, nowy format snapshotu i kolejność prac są propozycją wykonawczą w istniejącej architekturze, do oceny w przeglądzie planu, nie osobnymi pytaniami biznesowymi.

Właściciel zaakceptował **cały plan 6A–6E** z PLAN-R01–R05, w tym rozdzielenie Select A5 i wcześniejszego osobnego jawnego odświeżania 3.2.6/§20. Nie ma porównania/selekcji pól/potwierdzenia podczas samego Select. Zachowanie wcześniejszego refresh wynika z polecenia zachowania niesprzecznych uzgodnień; nie jest nową automatyczną synchronizacją. WPF ma zakres zerowy zgodnie z definitywnym zakończeniem rozwoju.

Zastosowanie migracji do bazy roboczej wymaga osobnego zlecenia konkretnego wdrożenia i wykonania procedury backup/weryfikacji. Zlecenie 6A obejmuje przygotowanie migracji i weryfikację wyłącznie na izolowanych bazach testowych. Niezależny audyt oraz formalny odbiór następują osobno, bez domniemania zgody z akceptacji A1–A6.

Poza zakresem: magazyn/stany/rezerwacje, zakupy/dostawcy, warianty, poziomy cenników/promocje/ceny kontrahentów, import/synchronizacja z zewnątrz, przeliczniki opakowań, nowa wyszukiwarka/usługa/cache infrastrukturalny, interpretacja prawa i klasyfikator, WPF, rabaty globalne (4B-B Deferred), automatyczne kursy, raty, pełne kopiowanie dokumentów, autosave/lease, pozostałe sekcje formularza, XML/PDF i wystawianie. Nie zmieniamy szyfrowania/przechowywania poświadczeń ani architektury. OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte w dotychczasowym zakresie.

## 17. Wynik sesji planistycznej i pierwszy pakiet

Zmodyfikowane dokumenty:

- [Stage6ProductCatalogAnalysis.md](Stage6ProductCatalogAnalysis.md) — aktualny rejestr A1–A6 i usunięcie sprzecznych rekomendacji, doprecyzowanie WPF i stanu planowania.
- [Stage6ProductCatalogImplementationPlan.md](Stage6ProductCatalogImplementationPlan.md) — niniejszy model/kontrakty/bezpieczeństwo/integracja/pakiety/testy/odbiór/ryzyka.

W historycznej sesji planistycznej, przed osobnym zleceniem 6A, nie zmieniono kodu aplikacji ani testów, nie utworzono migracji, nie modyfikowano bazy, nie uruchamiano usług/regresji, nie wykonano commita/push. Wyniki późniejszej implementacji i regresji opisuje [raport 6A](Stage6AImplementation20261215.md). Formalny baseline pozostaje 5760/5760 z odbioru etapu 5.

Pierwszy pakiet wskazany w planie i zlecony przez właściciela: **6A — kompletny katalog produktów i usług w backendzie i React**, z unikalnością indeksu, cenami, trzema prawami, wersjonowaniem, bezpiecznym retry i wspólnym formularzem dodawania/edycji/kopii. Nie zaczynać od samego selektora faktury.

**Aktualny punkt wznowienia: niezależny audyt 6A. Implementacja i weryfikacja 6A zakończone; raport Stage6AImplementation20261215.md, 5824/5824 (+64 względem 5760/5760). Plan został zaakceptowany; 6A i etap 6 nie są formalnie odebrane. Nie rozpoczynać 6B.**

## Akceptacja planu i uwagi przeglądu — 2026-12-15

Właściciel formalnie zaakceptował plan 6A–6E z PLAN-R01–R05 i zlecił wyłącznie implementację 6A. A1–A6 pozostają zaakceptowane. Akceptacja planu nie jest odbiorem 6A ani etapu 6. 6B–6D nie rozpoczynać; po 6A i pełnej obowiązkowej regresji kolejnym krokiem jest niezależny audyt. Bez migracji bazy roboczej, commita i push.

| Uwaga | Ustalenie wiążące |
|---|---|
| PLAN-R01 Medium — 6B | Resolve wiąże wszystkie istotne źródła VAT/podstawy: produkt, publikację i ustawienia firmy/użytkownika, także brak rekordu. Właściwy zapis porównuje cały kontekst oraz kanoniczny wynik. Zmiana daje konflikt, nigdy ciche zastąpienie rozstrzygnięcia. ExpectedProductVersion sam nie wystarcza |
| PLAN-R02 Medium — 6A/6B | Weryfikacja rzeczywistej kolejności TenantAuthorizationTransactions, VatSettingsService i SqlReferenceCatalog przed chronionym zapisem. Nie przestawiać poziomów 1–7 ani gwarancji 3F. Udokumentować ścieżkę i testy cofnięcia praw/wyścigów |
| PLAN-R03 Medium — 6B | Zaprojektować składanie Select/LinkCreated/Refresh/zmiany waluty/kopii/ręcznej edycji jednej pozycji przed zapisem. Kanonizacja grup zachowuje faktyczne źródła i wartości, bez zasady ostatnia intencja zastępuje całość |
| PLAN-R04 Low — 6B | CreateSource z faktury wymaga jej rzeczywistych praw odczytu i odpowiednich praw edycji operacji kontekstowej, tenant i wersja sprawdzane na backendzie. Retry ukończonego create nie tworzy ponownie na podstawie zmienionego źródła; ponownie kontroluje bieżące prawa do źródła, bez ujawniania niedostępnej faktury. W 6A CreateSource z faktury nie jest udostępniane; kopiowanie wyłącznie produktu z Products.Read/Write |
| PLAN-R05 Low — 6B/6E | Pierwsze pomiary rozmiaru kontraktu/snapshotów i dużego Draft w 6B, przed integracją React; końcowe pomiary i regresja nadal w 6E |

Szczegóły R01/R03/R04/R05 pozostają zadaniami 6B; zapisanie wymagań nie oznacza rozpoczęcia integracji z fakturą.
