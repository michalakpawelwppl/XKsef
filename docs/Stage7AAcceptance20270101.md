# Formalny odbiór i zamknięcie etapu 7A — 2027-01-01

**Decyzją właściciela z 2027-01-01 cały pakiet 7A (7A0–7A7: profil sprzedawcy) jest formalnie zaakceptowany i zamknięty. Nowy formalny baseline: 6747/6747, +240 do 6507/6507.** Podstawą są implementacja, trzy rundy remediation, trzy niezależne reaudity oraz jawna decyzja właściciela o przyjęciu pozostałego ryzyka. Jest to rejestr decyzji właściciela, bez kolejnego audytu lub samodzielnej akceptacji ryzyka przez wykonawcę.

**Formalnie zamknięte: S7A-AUD-R01–R05 i S7A-REAUD-R02. S7A-REAUD-R01 pozostaje otwarte Low, z ryzykiem świadomie zaakceptowanym. REM3-O01 pozostaje udokumentowaną, nieblokującą obserwacją testową.** Pięć odziedziczonych Low zachowuje dotychczasowe warunki. 7.0 i 7A zamknięte; **cały etap 7 nadal nieodebrany, 7B–7J nierozpoczęte**.

## 1. Kandydat i integralność

Odbieranym kandydatem jest HEAD **f237f7030f897c4f74f7b14de630ea918037d3da** wraz ze zmianami katalogu roboczego i plikami nieśledzonymi zamrożonymi w trzecim reaudycie. Sam czysty checkout tej referencji nie zawiera implementacji 7A. Przed zmianami dokumentacji HEAD, lokalny master oraz rzeczywisty origin/master odczytany przez `git ls-remote` wskazywały tę samą referencję; staging był pusty.

Kontrola odbiorowa potwierdziła:

- **1347/1347 plików kandydata** zgodnych z wejściem trzeciego reaudytu, bez zmian implementacji, istniejących testów lub konfiguracji produktu;
- **16811/16811 unikalnych chronionych obiektów** wcześniejszych dowodów i zakończonego trzeciego reaudytu, bez rozbieżności;
- zgodność raportu trzeciego reaudytu z jego pieczęcią, w tym SHA-256 `E0C29FFC5DA27E513747AB4F1ED063D2CD15031D8009DE70FC492A9E890FA215`;
- zachowanie archiwum kandydata, SHA-256 `AFBB9CB92EC7D311A41A5C4463B381054D2565329547F5D2C27949991DEDDB54`, oraz manifestów źródeł, wyników, bibliotek i cleanup;
- zakres wejściowy **80 plików: 33 zmienione śledzone i 47 nowych**, bez nieoczekiwanych dodatków. Obejmuje zaakceptowaną implementację, testy, narzędzia pomiarowe/fixture oraz dokumentację 7A.

Nie ponawiano regresji, buildów, audytu lub reaudytu. W tej sesji zmieniono tylko AGENTS.md, kontekst projektu, rejestr ustaleń oraz dodano raport odbioru i zwięzłe potwierdzenie integralności. Zaakceptowany kod i testy włączono do publikowanego zakresu bez redakcji. Osiem dokumentów przyjętych w 7.0 i wcześniejsze migracje pozostały niezmienione.

Dowody lokalne: `artifacts/stage7a-acceptance-20270101/entry-verification.json` i końcowa kontrola zakresu. Śledzone [potwierdzenie integralności](Stage7AAcceptanceEvidence20270101.json) zawiera sumy kluczowych dowodów i dokładne liczenie. Surowe dowody nadal są lokalne i ignorowane przez Git; czysty klon ich nie zawiera. Zewnętrznej kopii nie wykonano.

## 2. Historia przyjętego wykonania

| Etap | Przyjęty wynik |
|---|---|
| [Plan i odbiór 7.0](Stage7PlanAcceptance20261229.md) | 18 decyzji zaakceptowanych, kontrakty zamknięte dokumentacyjnie; baseline historyczny 6507 |
| [Implementacja 7A](Stage7AImplementation20261231.md) | 7A0–7A7 wykonane, 6656/6656; model, prawo, transakcje, API, React, provider, migracja syntetyczna i dossier |
| [Pierwotny audyt](Stage7AIndependentAudit20261231.md) | 6656/6656; pięć ustaleń, historycznie jeden Medium i cztery Low; dodatkowe próby wykazały niezgodności |
| [Pierwsza remediation](Stage7ARemediation20261231.md) | R01–R05 poprawione, końcowe 6706/6706; red/green, ograniczenie payloadu i framingu, kontrolowane konflikty, komunikaty, historia i fokus |
| [Pierwszy reaudyt](Stage7AReaudit20261231.md) | 6706/6706; pięć poprawek potwierdzonych, dwa nowe Low: malformed chunked i brak runbooka |
| [Druga remediation](Stage7AReauditRemediation20261231.md) | 6715/6715; lokalne mapowanie BadHttp 400, trwałe testy i runbook M7-A |
| [Drugi reaudyt](Stage7ASecondReaudit20270101.md) | 6715/6715; runbook potwierdzony, R01 częściowe: parserowe IOException nadal 500 |
| [Trzecia remediation](Stage7ASecondReauditRemediation20270101.md) | 6747/6747; +32 trwałe przypadki, rozpoznanie pochodzenia parserowego IOException i zachowanie 408/431; ujawniona REM3-O01 |
| [Trzeci niezależny reaudyt](Stage7AThirdReaudit20270101.md) | 6747/6747; 13/13 powtórzonych asercji, własne 18/20, osobna 1/1 charakterystyka. Pozostały Low HTTP/1.0; REM3 rozstrzygnięte jako odziedziczona kruchość testu |
| Decyzja właściciela 2027-01-01 | Świadome przyjęcie pozostałego Low i ograniczeń; formalny odbiór całego 7A |

Zachowano wszystkie historyczne failed, przerwane wykonania, red, powtórzenia i błędy narzędzi. W szczególności nie przepisano pierwszych .NET 4891/4894, pośrednich 4914/4915 z REM3, HTTP43/46 z 408/431→500 ani dodatkowego audytu 18/20 na sukces. Pełne rozliczenie jest w niezmienionych raportach i raw. Zielona regresja nie zamyka nierozstrzygniętych historycznych przyczyn ani pozostałego Low.

## 3. Nowy formalny baseline

| Zestaw | Poprzedni formalny baseline | Nowy formalny baseline | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` |4794|**4917/4917**|+123|
| GUS offline |13|**13/13**|0|
| React |1223|**1269/1269**|+46|
| Standardowy Playwright |409|**434/434**|+25|
| Rzeczywiste React–API–SQL |68|**114/114**|+46|
| **Razem** |**6507/6507**|**6747/6747**|**+240**|

Rzeczywiste konfiguracje: **VAT 4, produkty 13, sources 5, 6C 17, 6D 29, 7A 46**. Razem 114. Standardowy Playwright: jeden pełny przebieg, workers=1, retries=0, 21,78 min. .NET: jeden pełny przebieg 4917 z SQL quota i prawidłowym układem katalogów dla probe procesów. GUS to wyłącznie testy bezpieczeństwa offline. Końcowe zestawy: **0 failed/skipped/flaky/aborted**, bez sklejania podzbiorów powtórek.

Multizbiory nazw zachowują wszystkie przypadki z 6507, 6656, 6706, 6715 i 6747. Zmiana formalnego baseline następuje dopiero niniejszą decyzją. Dodatkowe próby audytowe, charakterystyki błędów i instrumentowane wywołania testu REM3 pozostają poza baseline. W szczególności 34 dodatkowe rejestracje trzeciego reaudytu =32 passed+2 failed; dodatnie asercje starego długu i diagnostycznych 500 nie są zgodnościami normatywnymi.

## 4. Formalne zamknięcia i przyjęte ryzyko

| Identyfikator | Decyzja właściciela |
|---|---|
| **S7A-AUD-R01**, historycznie Medium | **Formalnie zamknięte.** Poprawne profile 22176 B oraz granice 31999/32000/32001 CL/chunked, skończony framing i kolejność przed CSRF potwierdzone |
| **S7A-AUD-R02**, Low | **Formalnie zamknięte.** Kontrolowany 409 przy auth lock, atomowość i oddzielenie rzeczywistych awarii zachowane |
| **S7A-AUD-R03**, Low | **Formalnie zamknięte.** Konflikt blokady odróżniony od wersji, dane zachowane, retry jawny |
| **S7A-AUD-R04**, Low | **Formalnie zamknięte.** Missing w historii bez podmiany Party i wymuszania rebind |
| **S7A-AUD-R05**, Low | **Formalnie zamknięte.** Powiązania błędów i fokus zweryfikowane |
| **S7A-REAUD-R02**, Low | **Formalnie zamknięte.** Aktualny [runbook M7-A](Stage7AM7AOperatorRunbook.md), niezależny rehearsal i restore potwierdzone w drugim reaudycie |
| **S7A-REAUD-R01**, Low | **Otwarte, ryzyko świadomie zaakceptowane 2027-01-01.** Sanitowane 500 zamiast 400 dla wadliwego HTTP/1.0 z przepełnionym rozmiarem chunku. Ustalenie nie zostało naprawione ani zamknięte |

Właściciel akceptuje konkretną pozostałą niezgodność, po dodatkowym wyjaśnieniu audytora: w zbadanym zakresie nie wykazano istotnego zagrożenia dla bezpieczeństwa, integralności danych, izolacji tenantów, dostępności lub stabilności. Błąd jest odrzucany przed operacją biznesową; porównywane SQL pozostaje identyczne, odpowiedź jest sanitowana, autoryzacja i 32000 B zachowane. Skutek to myląca diagnoza awarii/unknown. Nie jest to gwarancja dla dowolnego obciążenia lub hostingu.

Właściciel jawnie przyjmuje **brak weryfikacji produkcyjnego proxy/IIS i dużego obciążenia**, pozostałe ograniczenia raportu reaudytu oraz zależność adaptera od rozpoznawalnych metadanych Kestrel. Zmiana runtime/hostingu wymaga ponownego rozpatrzenia tego warunku. Odmowy przed pipeline'em aplikacji i brak odpowiedzi po zerwaniu transportu nie są obietnicą JSON ani rollbacku po COMMIT. Przy jednoczesnym nadmiarze i wadliwym framingu 400 może wyprzedzić 413.

**REM3-O01 zachowane jako nieblokująca obserwacja testowa.** Odtworzono mechanizm na bibliotece sprzed R3 i bieżącej: opóźnienie czwartej kontynuacji testu przekracza 10 s jednej blokady, mimo poprawnego 70 s całej komendy. Dwie kontrole dodatnie i dwie kontrolowane reprodukcje, identyczne dane i niezmieniony kod wykluczają regresję ingressu w tej ścieżce. Dokładna historyczna telemetria planowania nie istnieje; nie przypisuje się jej pozornej pewności. Nie poprawiano testu, jego 8 s opóźnień, limitów lub asercji. Obserwacja nie wyjaśnia dawnych timeoutów UI i nie zamyka innych Low.

## 5. Odziedziczone ustalenia i granice odbioru

Pozostają **otwarte Low**, z dotychczasowymi warunkami i historią akceptacji:

- **S6E-AUD-R02:** ograniczenia współbieżności, kontrolowane odmowy, historyczne luki wyników operacji i końcowych kontroli; bez nowej pełnej kampanii E9/XE/OS.
- **S6E-REAUD-R01:** niewyjaśnione historyczne opóźnienia UI/teardown i zasilania; dodatni standard nie stanowi naprawy przyczyny.
- **S6B-AUD-R03:** starsze trasy nadal 500 zamiast 413 po przekroczeniu body; dodatnia charakterystyka nie oznacza zgodności.
- **OPT1-AUD-R01:** guard SQL nie jest pełnym parserem; powrót przy aktualizacji EF lub objętych zapytań.
- **4C-REAUD-R01:** diagnostyka historycznego rabatu/503; powrót przy wznowieniu 4B-B.

Łącznie otwartych ustaleń Low: **sześć** (pięć odziedziczonych i S7A-REAUD-R01). REM3 pozostaje osobną obserwacją. **4B-B Deferred; WPF poza rozwojem i obowiązkową regresją, problemy zachowane.** [Rejestr ustaleń](OpenFindings.md).

Odbiór obejmuje profil/provider/prawa i wykonany zakres 7A0–7A7. Pełne przyjmowanie/odświeżanie Seller, provenance i U06 pozostają do 7C/7I; nie uznano samego readonly UI za kompletną ochronę źródła. Zachowano izolację tenantów, istniejącą strategię realizacji, kontrakty 7.0, modele finansowe i zasadę braku interpretacji prawa podatkowego przez aplikację.

Dowody pochodzą z Windows/Chromium, LocalDB i.NET 10.0.16, SDK 11.0.101, Node 22.15.0. Nie dowodzą HTTP/3, wielowęzłowej produkcji, pełnego RSS lub SLA. Zastane ostrzeżenia kompilatora/NuGet są zachowane; bez nowego audytu zależności. Nie uzyskano autosave/receipt po utracie całej przeglądarki. Dane właściciela i live KSeF/GUS nie uczestniczyły w odbiorze.

## 6. Publikacja i punkt zatrzymania

Właściciel jawnie zlecił staging zaakceptowanego zakresu 7A, jeden commit **`Complete and formally accept Stage 7A seller profile`** i zwykły push do **origin/master, bez force**. Zakres obejmuje 80 zaakceptowanych plików wejścia oraz cztery pliki dokumentacji odbiorowej/statusu: docs/XKSEF_CONTEXT.md, docs/OpenFindings.md, niniejszy raport i Stage7AAcceptanceEvidence20270101.json; aktualizacja AGENTS.md mieści się w już istniejącej pozycji zakresu. Łącznie 84 pliki. Artefakty, logi, keyringi, sekrety i lokalne konfiguracje środowiska nie należą do stagingu. Dokładny spis i końcowa kontrola są w dossier odbioru; identyfikator publikującego commita i wynik odczytu serwera są przekazywane w komunikacie końcowym oraz lokalnym potwierdzeniu publikacji, bez kolejnego commita tylko dla własnego hasha.

Nie wykonano nowych zmian implementacyjnych, audytu, testów/regresji, buildów, migracji bazy właściciela lub uruchomienia jego aplikacji. Kontrole sum, zakresu Git i publikacji są weryfikacją odbiorową istniejących dowodów. Zachowano wcześniejszy cleanup 11 hostów i czterech baz REM3 oraz 11 historycznych baz, bez nowych operacji SQL w tej sesji.

**7A formalnie zamknięte; baseline 6747/6747. Cały etap 7 nieodebrany; 7B–7J nierozpoczęte. Po publikacji oczekiwanie na osobne polecenie aktualizacji lokalnej bazy i uruchomienia aplikacji, bez rozpoczynania tych operacji lub kolejnych pakietów.**
