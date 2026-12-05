# xKsef — kontekst techniczny projektu

> **Formalne zamknięcie 4B-C — 2026-12-05:** właściciel formalnie zaakceptował i zamknął kompletny pakiet wraz z niezależnym audytem bez błędów blokujących. Obowiązuje `sales-v4`. Nowy formalny baseline: **5223/5223** (.NET 4646, GUS offline 13, React 400, Playwright 164), **+283** względem 4940, zero błędów i pominięć. **4BC-AUD-R01 informacyjne, rozstrzygnięte i zamknięte; 4BC-AUD-R02 Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** 4B-B pozostaje **Deferred**. **Następny punkt wznowienia: analiza 4C — kalkulator i formularz faktury sprzedaży w React; nierozpoczęta.** Wcześniejsze zapisy o oczekiwaniu na audyt/odbiór i baseline 4940 opisują historię. Szczegóły odbioru na końcu dokumentu.

> **Historyczny stan implementacji 4B-C przed odbiorem — 2026-12-05:** plan i decyzje 4B-C.1/4B-C.2 zaakceptowane przez właściciela 2026-12-04; implementacja `sales-v4` obejmuje waluty dwumiejscowe, odrębny VAT PLN, konwersję cen z rabatami i zachowanie historii. Pakiet przeszedł pełną regresję **5223/5223** i jest gotowy do niezależnego audytu, **nie jest formalnie zaakceptowany**. Baseline formalny nadal **4940/4940**, 4B-B **Deferred**, 4C nierozpoczęty. Starszy punkt wznowienia poniżej opisuje stan przed zleceniem implementacji. Szczegóły realizacji i testów: końcowy rozdział planu „4B-C — implementacja”.

> **Stan po odłożeniu 4B-B — 2026-12-04 (historyczny):** decyzją właściciela rabaty globalne oraz 4B-B są **ODŁOŻONE (Deferred)**. 4B-A pozostaje formalnie zamknięty, baseline **4940/4940**, B2 i sales-v3-4ba bez zmian. Następny punkt wznowienia: **4B-C, nierozpoczęty**. Formularz React w 4C nie udostępnia rabatów globalnych. Szczegóły i archiwum analizy 4B-B na końcu dokumentu.

> **Formalne zamknięcie 4B-A — 2026-12-04:** właściciel formalnie zaakceptował i zamknął pakiet, wraz z poprawkami AUD-R01/AUD-R02 i rozstrzygniętymi ograniczeniami nieblokującymi. REAUD-M01 zamknięte po pełnej regresji **4940/4940**, bez błędów i pominięć. Nowy formalny baseline: **4940**. Obowiązuje B2 i sales-v3-4ba. Historyczny punkt wznowienia po odbiorze: 4B-B; aktualnie pakiet odłożony po etapie matematycznym, a następny jest 4B-C. Wcześniejsze statusy oczekiwania na odbiór oraz baseline 4778 opisują historię.

> **Aktualizacja wymagań 4A:** obowiązuje nadrzędna decyzja B2 opisana na końcu dokumentu: wspólna metoda VAT dokumentu, bez alokacji różnic na pozycje. 4A formalnie zaakceptowany i zamknięty 2026-12-04. Historyczny baseline odbioru 4A: 4778/4778; bieżący formalny baseline 4940/4940 i punkt wznowienia podano powyżej. Szczegóły odbioru na końcu dokumentu.

> **Historyczne formalne zamknięcie etapu 3 i 3F — 2026-12-03.** Właściciel zaakceptował cały etap 3, kompletność wymagań §6 oraz wszystkie pakiety 3A–3F i OPT1. Baseline: **4739/4739** (.NET 4162/4162, GUS offline 13/13, React 400/400, Playwright 164/164), zero błędów i pominięć. Historyczne baseline, daty i odbiory zachowano; niezależne audytowe 64/64 nie zwiększa baseline. Szczegóły: §16 planu. Dawne zapisy o nierozpoczętym lub nieodebranym etapie 3/3F opisują historię, nie stan aktualny.
>
> **Historyczny punkt wznowienia po zamknięciu etapu 3: etap 4 — pełny kalkulator i walidacja.** Pierwsze zadanie: rozliczenie istniejącego kalkulatora i walidatorów względem wymagań etapu 4 oraz przygotowanie referencyjnych przypadków obliczeniowych, szczególnie mieszanych metod VAT i dokładnej alokacji rabatu. Zadania nie rozpoczęto.
>
> Odbiór kodu nie oznacza wdrożenia: migracje 3D/3E na roboczej bazie pozostają niewykonane. Otwarte, nieblokujące OPT1-AUD-R01 (Low) wymaga ponownej analizy najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. Zaakceptowane ograniczenia C1/OPT1, R03 i obserwacja schowka WPF pozostają w mocy.
## Historia wcześniejszych odbiorów


> **Formalne zamknięcie OPT1 — 2026-12-03.** Właściciel zaakceptował pakiet oraz OPT1.1–OPT1.8 i T01–T08. R05 zamknięte w granicach zaakceptowanych scenariuszy; OPT1-A01 rozwiązane i zamknięte. Obowiązujący baseline: **4739/4739** (.NET 4162, GUS offline 13, React 400, Playwright 164), zero błędów/pominięć, +184 względem historycznego C1 4555. Niezależne 64/64 testy audytowe nie zwiększają baseline. Audyt: 0 Critical/High/Medium, 1 Low, bez poprawek blokujących.
>
> **Otwarte OPT1-AUD-R01 (Low):** lokalne uszczelnienie markera i kontroli dodatkowych dostępów do tabeli w interceptorze oraz testy kształtów SQL; ponowna analiza najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. Bez implementacji poprawki w OPT1. Zachowano wszystkie ograniczenia diagnostyki i niepotwierdzoną obserwację schowka WPF. Szczegóły odbioru i punkt wznowienia: §15.8 planu.
>
> **Historyczny punkt wznowienia po OPT1, przed odbiorem etapu 3:** końcowe rozliczenie i formalny odbiór całego etapu 3 / 3F według §6 planu, na osobne zlecenie; etap 4 (pełny kalkulator i walidacja) dopiero po odbiorze etapu 3. Kolejnego pakietu nie rozpoczęto. Optymalizacje infrastrukturalne wynikają z potwierdzonych problemów lub konkretnych wymagań, bez nieuzasadnionej rozbudowy architektury. Poniższe wcześniejsze statusy OPT1 są historyczne.


> **OPT1 — zaimplementowany i zweryfikowany, 2026-12-03.** Na zlecenie właściciela zrealizowano zaakceptowane OPT1.1–OPT1.8 i T01–T08: świeży batch SQL RowVersion/Id/Ordinal, warunkowy staging niezależny dla obu kolekcji, istniejące indeksy UPDATE, ukierunkowane odczyty Lines/Participants/TaxSummaries i guard bezpośrednich kolizji SaveChanges. Offsety/limity 10000 i 100, walidacja obu kolekcji przed DML, istniejące A01/A02 i C1 zachowane. Dodano 184 przypadki .NET; cztery istniejące testy otrzymały barierę niezależną od usuniętego zbędnego stagingu. Końcowo **.NET 4162/4162 (1034 Integration, 3128 pozostałych), GUS offline 13/13, React 400/400, Playwright 164/164 — 4739/4739, 0 błędów/pominięć**. Nowa macierz 176/176, po 44 na MARS/RCSI, dotychczasowe 112/112 zachowane; wszystko wliczone w wyniki. Końcowy TRX: `%TEMP%/xksef-opt1-tests/regression-final.trx`, 19 min 16 s. Raport i manifest 6 M/6 N w [§15 planu](SalesInvoiceImplementationPlan.md#15-opt1--implementacja-rozwiązania-3f-c1-r05-03122026).
>
> OPT1 **nie jest formalnie zaakceptowany**. Formalne zamknięcie C1 i jego baseline **4555/4555** pozostają w mocy. Poniższe „R05 nienaprawione / pakiet nierozpoczęty” opisuje stan sprzed zlecenia OPT1. R05 oraz OPT1-A01 otrzymały rozwiązanie implementacyjne, wymagające niezależnego przeglądu; nie deklarujemy braku wszystkich blokad/deadlocków. RCSI ON jest rekomendacją operacyjną, bez zmiany ustawień bazy. Nie wykonano migracji, commita/push ani pracy na roboczej bazie, nie rozpoczęto następnego pakietu. Punkt wejściowy: master `9bdd3461186f21573694067a6682c3bc834a15a0`.
>
> **Gotowy do niezależnego audytu.** Brak nowego potwierdzonego Critical/High/Medium. Jawna obserwacja Low testów/środowiska: pojedynczy pusty odczyt systemowego schowka WPF w pośrednim przebiegu (4161/4162), bez potwierdzonej przyczyny; cztery testy kopiowania przeszły osobno i w końcowej pełnej regresji, bez zmian WPF/asercji. Wcześniejszy przebieg 4142/4146 ujawnił starą barierę zależną od bezwarunkowego stagingu; poprawiono samą synchronizację testów, zachowując asercje ochrony. Wszystkie nieudane eksperymenty, ograniczenia profili/hintów i pomiary SQL opisuje §15. Kod/testy zamrożone przed końcowymi przebiegami; potem zmieniono wyłącznie dokumentację. Formalny odbiór i ewentualny commit pozostają po niezależnym przeglądzie.

> **Formalne zamknięcie 3F-C1 — 2026-12-03.** Właściciel zaakceptował i zamknął pakiet, C1.1–C1.6, A01/A02 oraz R01–R04. Poniższe wcześniejsze zapisy o oczekiwaniu na odbiór i niezamkniętym pakiecie pozostają historią sprzed tej decyzji.
>
> Nowy formalny baseline: **4555/4555** (.NET 3978, GUS offline 13, React 400, Playwright 164), 0 błędów/pominięć; macierz MARS/RCSI 112/112 jest zawarta w tych wynikach. Przyrost +234 względem historycznego formalnego 4321 i +92 względem implementacji C1 4463. Diagnostyka R05 potwierdziła TRX i logi, bez kolejnej pełnej regresji i bez doliczania pomiarów.
>
> Pierwotny niezależny audyt: 0 Critical/High/Medium, 2 Low, obsłużone w R01/R02. R03/R04 to dodatkowe zadania testowe. Właściciel zaakceptował ograniczenie R03: brak deterministycznego anulowania dokładnie wewnątrz natywnego APPLOCK_MODE; pozostałe scenariusze przeszły, mapowanie wyjątków w tym oknie potwierdzono analizą kodu. Ograniczenie nie blokuje odbioru; nie planujemy teraz dodatkowej instrumentacji wyłącznie w tym celu.
>
> **R05 pozostaje nienaprawione — wariant B zaakceptowany.** To osobne ustalenie Medium dotyczące współbieżności/wydajności, niezależne od klasyfikacji pierwotnego audytu. Nie blokuje zamknięcia C1. Następny, jeszcze nierozpoczęty zakres: **„Osobny pakiet optymalizacji współbieżności persystencji faktur sprzedaży – rozwiązanie ustalenia 3F-C1-R05”**. Bezpośrednio po zamknięciu C1 ma nastąpić analiza i akceptacja projektu technicznego tego pakietu, następnie realizacja z osobnym commitem. Nie rozpoczynamy innych funkcjonalności przed jego rozstrzygnięciem. Kierunki analizy nie są zaakceptowanym rozwiązaniem implementacyjnym.


**Aktualizacja po niezależnym audycie 3F-C1 (03.12.2026):** audyt pozytywny, 0 Critical/High/Medium, 2 Low (R01/R02). Właściciel zaakceptował wariant B tych ustaleń oraz dodatkowych zadań testowych R03/R04. **3F-C1 – poprawki i uzupełnienia po niezależnym audycie zaimplementowane i zweryfikowane; oczekuje na formalny odbiór właściciela.** GetAsync użytkowników utrzymuje S przez aktualną autoryzację i materializację listy, bez X/U; writerzy i LastAdmin pozostają bez zmian. Dodano 92 unikalne przypadki SQL: R01 16, R02 12, R03 24, R04 40, po 23 w każdej rzeczywistej konfiguracji MARS/RCSI. Testy UseTransaction obejmują wspólną ochronę/hierarchię, odrzucanie obcych transakcji/tenantów/zasobów, rzeczywisty COMMIT, lokalny i fatalny rollback oraz nowe transakcje na tym samym połączeniu.

**Końcowa regresja po R01–R04:** .NET **3978/3978** (850 Integration, 3128 pozostałe), GUS offline **13/13**, React **400/400**, Playwright **164/164** — **4555/4555**, 0 błędów/pominięć. +92 względem baseline implementacji C1 4463 i +234 względem formalnie zaakceptowanego 4321. Powtórzenia nie zwiększają liczby unikalnych testów. Dotychczasowa macierz 20/20 i wszystkie 99 NumberingC1 ponownie przeszły. Build rozwiązania: 0 błędów, 2 istniejące NU1510; typecheck/Vite poprawne; model EF zgodny z migracjami. Końcowy TRX: `%TEMP%/xksef-c1-review-tests/regression-verified.trx`, 9 min 26 s. Szczegóły, status każdego scenariusza, przebiegi pośrednie i pełny manifest: [§14.6–14.7 planu](SalesInvoiceImplementationPlan.md#146-realizacja-decyzji-po-niezależnym-audycie-r01r04--03122026).

**Granice dowodów:** R03 rozróżnia anulowanie przed wywołaniem, w zdarzeniu SqlClient przed wysłaniem oraz po rzeczywistym wykonaniu natywnej weryfikacji. Nie wymuszono deterministycznego anulowania dokładnie wewnątrz APPLOCK_MODE; mapowanie wyjątków w tym oknie potwierdzono analizą kodu, bez sztucznych opóźnień i zmian architektury. W R02 zaobserwowano KEY/U podczas stagingu ordinali pozycji małej tabeli; niezależność sprawdzono na obsługiwanych pustych Draftach, a konflikt tego samego dokumentu z rzeczywistą pozycją. Nie deklarujemy bezwarunkowej równoległości wszystkich fizycznych planów SQL. Pozostałe granice C1.1–C1.6 i A02 zachowano. Stan końcowy: master, HEAD/lokalny origin/master bez zmian, 49 M/10 N, pusty staging, brak usunięć/commita/push. Nie używano roboczej bazy ani rzeczywistych KSeF/GUS. Punkt wznowienia: formalny przegląd i decyzja odbiorowa właściciela; pakiet niezaakceptowany formalnie i niezamknięty, kolejnych nie rozpoczęto.

**Aktualny stan 3F (03.12.2026):** 3F-A i 3F-B formalnie zaakceptowane przez właściciela. C1.1–C1.6 są zaakceptowanymi decyzjami architektonicznymi. **3F-C1 zaimplementowany i zweryfikowany, oczekuje na przegląd i formalną akceptację implementacji.** HEAD wejściowy i końcowy `568b834fe29572d1840060ead216ea396f3df06a`, master, zgodny z lokalnym origin/master; bez commita/push. Poniższe zapisy o nierozpoczętym 3F dokumentują wcześniejszy etap. Bieżący raport i manifest: [§14 planu](SalesInvoiceImplementationPlan.md#14-pakiet-3f-c1--bramka-autoryzacji-i-zachowanie-atomowości-numeracji); protokół: [C1_AUTHORIZATION_MAINTENANCE.md](C1_AUTHORIZATION_MAINTENANCE.md).

3F-C1 dodaje transakcyjny applock autoryzacji per tenant (S dla biznesu/replay, X dla writerów autoryzacji), przed dotychczasową hierarchią dokumentu/serii/licznika. Ochrona trwa do rzeczywistego COMMIT rodzica. Dowolny rodzic jest odrzucany; kontrolowany rodzic deklaruje zasoby przez TenantAuthorizationTransactions, bez mieszania biznesu i zmian praw oraz bez konwersji S→X. Weryfikujemy realne APPLOCK_MODE i wspólne połączenie. Polityka odczytywana jest spójnie pod krótkim S, bez blokady przez długie odczyty biznesowe/HTTP/PDF. Zachowano checkpointy i fizyczne unieważnienie połączenia A02; nieudane wejście do bramki także odłącza graf anulowanej edycji. Natywne weryfikacje blokad mapują anulowanie SqlClient na OperationCanceledException.

Historyczna końcowa weryfikacja C1 przed R01–R04: **.NET 3886/3886 (758 Integration, 3128 pozostałe), GUS offline 13/13, React 400/400, Playwright 164/164 — łącznie 4463/4463**, bez błędów/pominięć końcowych zestawów i bez sumowania powtórzeń. Względem historycznego baseline 4321/4321: +142 .NET (99 wejściowych roboczych C1 i 43 nowe w tym zadaniu). Macierz MARS ON/OFF × RCSI ON/OFF: 20/20, po 5 na konfigurację, w nowej klasie SQL 38/38. Build rozwiązania poprawny; TypeScript/Vite i model EF bez różnic; git diff --check bez błędów whitespace. Pojedynczy odczyt polityki: 4 komendy SQL z natywnymi applockami, 7,41 ms w LocalDB, bez BEGIN/COMMIT; nie jest to benchmark skali docelowej. Wyniki pośrednich niepowodzeń, ostrzeżenia i granice pomiarów opisuje §14. Nie dodano migracji, nie zmieniono hashy, schematu numeracji, kontraktów HTTP, poświadczeń ani produkcyjnego UI. Nie otwierano roboczej bazy i nie wywoływano rzeczywistych KSeF/GUS. Granica gwarancji nadal wymaga protokołu X u wszystkich writerów/utrzymania; dowolne DML omijające protokół nie jest objęte ochroną. D2 i wymuszanie protokołu w bazie pozostają odłożone.

Formalne zamknięcie pakietu 3E: **2026-12-01 — zakończony i ostatecznie zaakceptowany przez użytkownika**, wraz ze wszystkimi poprawkami 3E-A01–3E-A05. Baza prac: master, acf02b148160fc505a820da964b0d54b99a0edda; przed zamknięciem lokalny HEAD, origin/master i zdalny master zgodne. Specyfikacja 2.2 bez zmian. Kolejny punkt wznowienia: **pakiet 3F, jeszcze nierozpoczęty**, po osobnym zleceniu. Odbiór 3E nie stanowi zgody na migrację lub uruchomienie aplikacji na roboczej bazie 3C. Kontrola i zakres jednego commita zamykającego: §13 planu.

Poprawki po audycie 3E: historyczny stan wejściowy 44 zmodyfikowane / 21 nowych / 0 staged zachowano. Wszystkie A01–A05 zakończono, zweryfikowano i objęto ostatecznym odbiorem 2026-12-01. Rozwiązania, niezależne wektory hash, pomiary SQL, wyniki i manifest plików opisuje [§12 planu](SalesInvoiceImplementationPlan.md#12-poprawki-po-audycie-3e--realizacja-zaakceptowanych-wariantów-b). Starsze wyniki w §11 planu opisują wcześniejszą weryfikację, przed poprawkami.

- **A01:** wspólny `SalesInvoicePersistenceScope` obejmuje Add/Save/Delete/Unapprove oraz pośrednio zatwierdzenie i przeliczenie. W istniejącej transakcji tworzy lokalny savepoint przed SQL i kontrolą praw po SQL. Rollback używa tokenu niezależnego od anulowanego żądania; odłącza tylko graf nieudanej faktury, historię i obrazy. Poprawne wcześniejsze SQL i niezwiązane śledzone zasoby pozostają po udanym lokalnym rollbacku. Niezapisane zmiany innych zasobów przed operacją są odrzucane bez ich utraty, aby SaveChanges nie zapisał cudzej jednostki pracy. SQL Server przy MARS korzysta z jawnych savepointów, zgodnie z istniejącym koordynatorem; brak automatycznych savepointów EF nie oznacza zakazu jawnego SAVE TRANSACTION. Nie utrzymujemy otwartego readera między poleceniami repozytorium. Nieobsługiwany checkpoint innego providera jest odrzucany przed DML, a błąd jawnego checkpointu SQL wymusza porzucenie całej transakcji. Nie gwarantujemy dowolnych równoczesnych batchy MARS. Nieudany rollback albo niebezpieczny XACT_STATE kończy się przerwaniem całej transakcji, zamknięciem/dispose fizycznego połączenia i kontekstu; późniejszy COMMIT przez EF lub wcześniej przechwycony uchwyt SQL jest niemożliwy. Wtedy wcześniejsza praca całej transakcji również przepada. Savepointy koordynatora i operacji składowych pozostają rozdzielone; zachowano ponowne kontrole praw i kolejność operation key → dokument → nagłówek → dane podrzędne.
- **A02:** wspólny filtr tenantowy zwraca dla błędnego/brakującego X-Tenant-Id HTTP 400 `application/problem+json`, `code=InvalidTenantHeader`, `traceId`. Konflikt serii jest jawnie mapowany na 409 z dotychczasowym kodem, domyślnie ConcurrencyConflict. Członkostwo i izolacja pozostają kontrolowane; testy klientów WPF i React potwierdzają zgodność bez zmian produkcyjnego UI.
- **A03:** tenantowy `IsActiveAsync` serii to pojedyncze AnyAsync, bez historii/defaultów. Usunięto redundantne sprawdzenie Read bezpośrednio przed świeżym zestawem praw przy DTO oraz scalono odczyt praw listy. Nie dodano cache i nie usunięto punktów bezpieczeństwa. Rzeczywiste liczby poleceń EF przed→po: lista 13→11, szczegóły 27→22, allowedActions/DTO wcześniej wczytanej faktury 11→6, aktywność serii 4→1. Licznik obejmuje obsługę sesji HTTP tam, gdzie dotyczy, nie obejmuje natywnych applocków ani BEGIN/COMMIT; nie jest to benchmark przepustowości. Indeksy/OFFSET bez zmian, dalsze pomiary na reprezentatywnych danych pozostają odłożone.
- **A04:** pięć literalnych wektorów v2 dla obu operacji połączonych odtworzono niezależnie w Node crypto; v1 i algorytm v2 bez zmian. Test pobiera faktycznie wygenerowane OpenAPI i porównuje schematy z serializacją. Naprawiono wykryty błąd eksportu opcjonalnego Guid w ApproveSalesInvoiceRequest, zachowując dwuargumentowy konstruktor i walidację OperationId. Asercje po Task.Delay(150) zastąpiono ograniczoną czasowo obserwacją realnych blokad SQL DMV. Dodano scenariusz współbieżnej dezaktywacji serii i walidacji z kontrolą danych końcowych/tenantów. To nie jest dowód braku wszystkich możliwych deadlocków.
- **A05:** aktualne założenia skali podano w §4; historycznych wyników nie przepisano. Poprawki audytowe nie dodają migracji, indeksów ani zmian schematu. Istniejąca migracja 3E i snapshot modelu pozostały bez zmian względem początku tych poprawek.

Końcowa weryfikacja poprawek: .NET 3744/3744 (621 Integration, 3123 pozostałe; 3 min 29 s), GUS offline safety 13/13, React 400/400, Playwright 164/164; 0 błędów i pominięć w końcowych zestawach. Dodano 35 przypadków .NET i 2 React. Build całego rozwiązania poprawny (0 błędów, 4 znane ostrzeżenia, 1 min 25,42 s), TypeScript/Vite poprawne, EF bez różnic modelu, git diff --check czysty. Pierwszy pełny przebieg wykrył regresję odmowy MARS (3743/3744); zachowano istniejący test, poprawiono obsługę jawnych checkpointów i ponowiono pełny zestaw. Dalsza diagnostyka pośrednia i ograniczenia są w §12.6 planu. Poprawki: 20 istniejących plików zmienionych i 7 nowych; cały 3E przed commitem zamykającym: 50 M/28 nowych, 0 staged, brak usunięć. Użytkownik ostatecznie zaakceptował całość 2026-12-01. Łącznie 4321 zaliczonych przypadków (3744 + 13 + 400 + 164), bez celowanych powtórzeń. Nie ponawiano testów przy formalnym zamknięciu, ponieważ od ostatniej pozytywnej regresji zmieniono wyłącznie dokumentację. Nie oznacza to gotowości uruchomienia na roboczej bazie 3C.

**Robocza baza ma migracje 3C zastosowane przez operatora, według jego potwierdzenia.** Ostatnia: 20261129194904_AddSalesInvoiceBusinessHistory. Operator wykonał backup z CHECKSUM i weryfikacją, odtworzenie do osobnej bazy, preflight obu baz, próbę migracji i kontrolę integralności/liczby rekordów/numeracji, następnie migrację roboczą i sprawdzenie API/React; usunął pomocniczą bazę migracyjną. W 3D nie odpytywano ani nie zmieniano tej bazy. Nowy kod 3D/3E wymaga dodatkowych migracji AddSalesInvoiceOperations i AddSalesInvoicePermissionsAndCommands, których na bazie roboczej NIE wykonano; kontrola startu API odmówi uruchomienia nowej wersji przed ich kontrolowanym zastosowaniem.

Sam opis implementacji lub obecność testów nie potwierdza działania produkcyjnego ani zgodności podatkowej. Wyniki konkretnych przebiegów poprawek po audycie podano w §12.6 planu; nie należy przypisywać im szerszego zakresu.

## 1. Cel i źródła prawdy

xKsef jest wielodostępową aplikacją .NET 10 do integracji z KSeF. Istnieją klienci WPF i React, API, odczyt/import faktur, kartoteka kontrahentów i backend projektów standardowych faktur sprzedaży.

- Kod, kontrakty, konfiguracje EF i migracje opisują obecną implementację.
- [SalesInvoiceFunctionalSpecification.md](SalesInvoiceFunctionalSpecification.md), wersja 2.2 z 29.11.2026, zachowuje wymagania v2.0 i 24 decyzje etapu 2 (§26); dodaje 71 zaakceptowanych decyzji etapu 3 (§27, podetapy 3.1–3.9). Opisy stanu 3A/3B we wstępie specyfikacji pochodzą z chwili zapisu decyzji; bieżący stan realizacji określają kontekst i plan, bez zmiany wymagań. W zmienionych kwestiach pierwszeństwo mają decyzje etapu 3, następnie etapu 2, a w pozostałym zakresie sekcje 20–24 przed starszymi zapisami. Są to wymagania docelowe, nie opis wykonanej implementacji.
- [SalesInvoiceImplementationPlan.md](SalesInvoiceImplementationPlan.md) określa zaakceptowaną kolejność 17 etapów; nie zmienia wymagań.
- Starsze analizy i [SALES_INVOICE_STAGE1.md](SALES_INVOICE_STAGE1.md) są materiałami historycznymi. Ich opisy braków i wyniki testów wymagają odniesienia do daty i HEAD.
- FA(3), przepisy i zasady KSeF wymagają niezależnej weryfikacji przed odpowiednimi etapami. Specyfikacja funkcjonalna nie potwierdza zgodności prawnej.

## 2. Architektura i technologie

| Komponent | Istniejąca odpowiedzialność |
|---|---|
| `xKsef.Domain` | Modele domenowe, agregat sprzedaży, kalkulator, walidatory, serie i rezerwacje numerów |
| `xKesf.Application` | Przypadki użycia, interfejsy repozytoriów, zatwierdzanie, snapshoty i numeracja; zachować rzeczywistą pisownię katalogu |
| `xKsef.Contracts` | Wspólne kontrakty API i dokładne wartości dziesiętne |
| `xKsef.Infrastructure` | EF Core 10, SQL Server, Identity, repozytoria, KSeF, GUS i PDF |
| `xKsef.Api` | ASP.NET Core API, JWT, sesje cookie, CSRF, autoryzacja tenantów i hosting frontendu |
| `xKsef.CredentialService` | Osobna usługa ASP.NET Core i baza poświadczeń oraz sesji KSeF |
| `xKsef.Web` | React 19, TypeScript, Vite, React Router 7, AG Grid Community 36.3.0 |
| `xKsef.Wpf` | WPF, MVVM, CommunityToolkit.Mvvm, istniejące przeglądanie/import i obsługa poświadczeń |
| `xKsef.Tests` | xUnit, testy domenowe, aplikacyjne, modelowe i integracyjne, także SQL Server |
| `tools/ksef-pdf-generator` | Node.js i generator wizualizacji XML, w tym FA(3) |

Rozwiązanie zawiera też `xKsef.DevelopmentTools` i `xKsef.GusBir.ManualTests`. Frontend ma testy Vitest i Playwright. KSeF.Client jest przypięty do 2.8.1 w Infrastructure i CredentialService.

Zachować istniejący podział Domain → Application → Infrastructure/API. Encje domenowe nie są modelem serializacji XML. Klienci korzystają z API, a API z przypadków użycia i integracji. Operacje poświadczeń przechodzą przez CredentialService. Zależności projektów i rejestracje sprawdzać w `.csproj`, `xKsef.slnx` i `DependencyInjection.cs`.

## 3. React i WPF

`xKsef.Web/src/app/App.tsx` zawiera logowanie/rejestrację i chronione trasy `/app/invoices/sales`, `/app/invoices/purchase`, `/app/contractors`. `/prototype/invoices` jest prototypem listy z danymi syntetycznymi, nie formularzem wystawiania.

Istnieją `AppShell`, `SessionProvider`, `BrowserSessionStore`, `BrowserSessionSync`, `ApiClient` i `RequestContext`. Kontekst żądań rozróżnia sesję i tenant, anuluje stare żądania i odrzuca nieaktualne odpowiedzi. `InvoicePreviewManager` zarządza oknami podglądu i zamyka je przy zmianie kontekstu.

Wspólny `shared/table/DataTable.tsx` obsługuje AG Grid Community, polską lokalizację, stabilne ID, zaznaczanie, sortowanie i filtrowanie list. Ma `editable: false`; nie jest gotową tabelą pozycji. Brak wspólnego magazynu preferencji tabel w DB per użytkownik–tenant. `shared/formatting/money.ts` używa bigint w groszach; nie zastępuje arytmetyki cen do 8 i ilości do 6 miejsc.

Frontend ma listy faktur, filtry, podsumowania, podgląd oraz kartotekę kontrahentów. Nie ma formularza tworzenia/edycji SalesInvoice, autosave, lease, kopiowania ani procesu wystawiania.

WPF pozostaje klientem MVVM z `MainViewModel`, `TenantContext`, klientami API, `BearerTokenHandler` i `TenantHeaderHandler`. Zachować istniejące przeglądanie, import na żądanie i podgląd podczas rozwoju sprzedaży w React. Nie dodawać logiki aplikacyjnej do code-behind.

## 4. Uwierzytelnianie i izolacja tenantów

- ASP.NET Core Identity; WPF korzysta z JWT, przeglądarka z serwerowych sesji cookie.
- `BrowserAuthentication` konfiguruje walidację JWT, cookie HttpOnly/Secure, trwały magazyn sesji i ochronę kluczy Data Protection. `BrowserCsrfFilter` egzekwuje CSRF dla operacji cookie.
- `TenantAuthorizationFilter` sprawdza X-Tenant-Id, a `TenantAccessService` bieżące członkostwo i aktywność tenanta w bazie.
- `TenantPermissionService` rozszerzono o bieżące role i tenantowe nadpisania Inherit/Allow/Deny. Administrator zachowuje zarządzanie uprawnieniami; jego prawa biznesowe podlegają ograniczeniom. Odczyt jest warunkiem operacji na dokumentach. Katalog obejmuje również prawa przyszłych procesów, bez udawania ich implementacji.
- Ten sam NIP może występować w wielu tenantach. Unikalność numerów KSeF i numerów własnych sprzedaży jest ograniczona tenantem.
- Repozytoria filtrują po TenantId; dzieci agregatu sprzedaży mają złożone FK z tenantem. Brak globalnego filtra EF obejmującego wszystkie encje: każda nowa ścieżka musi jawnie zachować izolację.
- SourceContractorId w JSON sprawdza tenantowy odczyt Application, nie samodzielny FK SQL.
- Role aplikacyjne nie zastępują uprawnień KSeF. Przyszły worker musi ponownie sprawdzić zatwierdzającego i tenant bez zależności od sesji HTTP.

Zaakceptowane założenia projektowe: około 10 000 tenantów, około 10 000 użytkowników i 100–10 000 faktur rocznie na tenant. Teoretyczna górna skala przy jednoczesnym osiągnięciu tych wartości to 100 mln faktur rocznie w całym systemie; nie jest to zmierzona ani gwarantowana przepustowość. Indeksy, plany wykonania i głębokie stronicowanie wymagają przyszłych pomiarów na reprezentatywnych danych.

## 5. Kontrahenci i GUS

Istnieją Contractor, ContractorsData, adresy, aktywność, NIP/REGON/KRS/VAT UE/inny numer i walidatory identyfikatorów. `ContractorService` i `ContractorRepository` obsługują tworzenie, odczyt i aktualizację w tenancie. Lista pobiera pełną kartotekę; wyszukiwanie React odbywa się lokalnie.

`ContractorsController` udostępnia kartotekę i wyszukiwanie GUS po jednym identyfikatorze NIP, REGON albo KRS. `GusBirClient` obsługuje SOAP, sesję i jej odnowienie, diagnostykę oraz limitowanie z `GusRateLimiter`/`SqlGusQuotaStore`. React ma `ContractorDialog`, `ContractorTable`, dialogi GUS i mapowanie wyników.

Brak selektora nabywcy w formularzu sprzedaży, warunków płatności i domyślnych sekcji kontrahenta. `SalesInvoiceService.PrepareAsync` sprawdza tenant kontrahenta, lecz nie wymusza jego aktywności.

## 6. Dwa modele faktur

### Faktury importowane

`Domain/Invoices/StoredInvoice` i tabela `invoices` przechowują dokumenty pobrane z KSeF: TenantId, numery, daty, kierunek, kwoty, dane stron i oryginalne XmlBytes. Istnieją odczyt, import, wykrywanie duplikatów, weryfikacja hashy paczek i podgląd XML/PDF. Jest to model odrębny od edytowalnej sprzedaży.

### Backend sprzedaży

`Domain/SalesInvoices/SalesInvoice` obejmuje pozycje, snapshoty stron, uczestników, kwalifikacje FA(3), daty sprzedaży, podsumowania podatkowe, kursy i szczegóły płatności/rozliczenia. `SalesInvoiceValidator` dopuszcza tylko zwykłe faktury VAT, mimo enumów przyszłych typów.

`SalesInvoicesController` udostępnia tworzenie, GET, aktualizację, listę Draft, recalculate, validate-issuance, approve i unapprove. `SalesInvoiceService` przygotowuje dane, kontroluje powiązania, przelicza i zatwierdza. W 3E dodano usuwanie Draft, operacje połączone zapisu z zatwierdzeniem, historię/snapshoty/porównanie oraz lekkie statusy dokumentu i operacji. Nadal brak kopiowania, podglądu PDF Draft i wystawiania.

Obecna implementacja: niekompletne projekty mogą nie mieć nabywcy, dat lub danych finansowych. Wyniki są wtedy nullable, z CalculationComplete=false, bez fikcyjnego zera. Niepoprawny rabat jest jednak odrzucany podczas zapisu. Docelowo decyzje 2.5–2.6 wymagają zachowania błędów biznesowych, częściowych wyników poprawnych pozycji i braku końcowych sum nieobliczalnej faktury; to nie jest jeszcze wdrożone.

`SalesInvoicePartySnapshot` zachowuje dane dokumentu niezależnie od kartoteki i SourceContractorId. Brak porównania różnic i ręcznego odświeżania. TaxEntity ma tylko NIP i nazwę. API kontroluje NIP sprzedawcy, ale przyjmuje jego inne dane od klienta; nie realizuje wymaganej nieedytowalności sprzedawcy.

Zatwierdzenie zapisuje niezależny snapshot wejścia, obliczeń, wersji reguł, użytkownika i kontekstu. `SalesInvoiceApprovalSnapshotWriter/Reader`, strict capture i `ApprovedSalesInvoiceComparison.Matches` chronią zgodność zatwierdzonego stanu. Unapprove zachowuje wcześniejsze zatwierdzenia i ich niezmienne snapshoty; CurrentApprovalId wskazuje aktywne zatwierdzenie albo null w Draft. Ponowne zatwierdzenie dopisuje wpis. AppDbContext odrzuca modyfikowanie i usuwanie istniejących zatwierdzeń. W 3C dodano odrębną historię biznesową oraz wersjonowane snapshoty, bez przepisywania starszych zatwierdzeń. Metadane nowych snapshotów dodatkowo zapisują IsKsefRequired; brak tej opcjonalnej informacji w dawnym JSON pozostaje brakiem informacji, bez przepisywania historii.

## 7. EF Core, współbieżność i numeracja

`Persistance/Configuration/SalesInvoiceConfiguration.cs` mapuje relacyjny rdzeń i wersjonowane typowane JSON. Pisownia katalogu Persistance jest istniejącą konwencją. Agregat ma RowVersion i Revision; dzieci klucze tenantowe i relacje, pozycje unikalną kolejność w dokumencie. Repozytorium zapisuje agregat transakcyjnie, także tymczasowe przesunięcia kolejności. Odczyt split-query ponownie sprawdza wersję nagłówka.

Migracje sprzedaży obejmują wcześniejszą historię do AddSalesInvoiceSettlement oraz nowe 20261129194143_AlignSalesInvoiceState i 20261129194904_AddSalesInvoiceBusinessHistory. Historycznych migracji nie zmieniono. Dawny SimplifySalesInvoiceApprovalSnapshots nadal przerywa migrację przy istniejących zatwierdzeniach; 3C nie obchodzi tego zabezpieczenia. Instrukcja aktualizacji z bezpośrednio poprzedniej wersji i ograniczenia rollbacku znajdują się w §9 planu. Nie sprawdzano historii migracji roboczej bazy.

Serie obejmują format, prefiks, reset, numer początkowy, aktywność, domyślność per typ i historię konfiguracji. Liczniki są współdzielone przez typy wskazujące tę samą serię. `InvoiceNumberingService` wiąże rezerwację OperationId z zatwierdzoną wersją, ma stany Active/Blocked/Released/Finalized i wymaga wiarygodnego wyniku do rozstrzygnięcia. Timeout nie zwalnia numeru. SQL zabezpiecza unikalność rezerwacji indeksami; w 3D zastąpiono blokadę całego tenanta blokadą właściwego licznika.

Ograniczenia:

- DI używa `UnavailableInvoiceIssuanceOutcomeSource`; brak rzeczywistego trwałego wyniku wysyłki.
- Pakiet 3B zastąpił wspólny SalesInvoiceStatus niezależnymi DocumentStatus, nullable KsefStatus/InvoiceIssueMode i IsKsefRequired, z prywatnymi setterami i jawnymi wartościami enumów. W migracji 3C zastosowano jawne mapowanie tylko jednoznacznych starych Draft/Approved; pozostałe przypadki zatrzymuje preflight, bez rzutowania starych wartości enumów. Centralna SalesInvoiceState i metody agregatu w pliku SalesInvoiceTransitions.cs kontrolują przejścia.
- BeginOnline wiąże operację i tymczasową rezerwację z tenantem, fakturą i aktywnym zatwierdzeniem. MarkUncertain utrzymuje blokady; ConfirmOutcome odróżnia potwierdzony wynik od niepewności i chroni przed spóźnionymi zdarzeniami. Serwis numeracji zapisuje wynik faktury i rezerwacji w istniejącej transakcji repozytorium.
- IssueLocally finalizuje numer bez KSeF dla dozwolonego trybu. Rezerwacja zachowuje LocalIssueMode i nie może zostać zwolniona po finalizacji. To metoda domenowa, bez wdrożonego procesu wystawiania, XML i kolejki. BeginLaterSubmission zachowuje finalny numer, a dla OutsideKsef tryb do akceptacji; OriginalIssueMode zachowuje pierwotny tryb.
- Cofnięcie zatwierdzenia pomija zwolnione rezerwacje, ale nadal blokuje aktywne, zablokowane i finalne. RowVersion pozostaje wymagany; w 3D numeracja i cofnięcie zatwierdzenia uzgadniają dostęp do nagłówka dokumentu, a numeracja dodatkowo blokuje właściwy licznik, zamiast całego tenanta.
- Mapowania 3B obejmują nowe pola stanu/operacji, tenantowe FK bieżącego zatwierdzenia i rezerwacji, historię wielu zatwierdzeń, macierz CHECK i rozdział numerów. Migracje 3C oraz bieżący snapshot EF są już z nimi zgodne. Nowe ograniczenia pozwalają finalizować numer bez numeru KSeF w dozwolonym trybie; historyczne pliki pozostają niezmienione.
- Tenant.DefaultIsKsefRequired ma domyślnie true dla nowych tenantów. SalesInvoiceService kopiuje ustawienie aktywnego tenanta przy tworzeniu dokumentu; późniejsza zmiana ustawienia nie zmienia dokumentu. Domena dopuszcza zmianę IsKsefRequired w Draft. Interfejs zarządzania ustawieniami i docelowe uprawnienia pozostają późniejszym zakresem.
- Brak lease edycji, trwałej kolejki wystawiania i pełnej obsługi nieznanego wyniku. Pobieranie historii numerów wymaga późniejszych pomiarów wydajności; alokacja niezależnych liczników nie korzysta już z globalnej blokady tenanta.

## 8. Obliczenia i rozbieżności ze specyfikacją v2.2

`SalesInvoiceCalculator` i `FinancialMath` używają decimal, dokładnych operacji wspartych BigInteger, kontroli utraty precyzji, AwayFromZero i największych reszt. ExactDecimal i snapshoty zachowują liczby jako dokładne teksty dziesiętne. SQL: ilość decimal(22,6), cena decimal(22,8), kwoty decimal(18,2), kurs decimal(28,12).

| Obszar | Stan kodu / rozbieżność |
|---|---|
| Metoda VAT | Globalne PerLineNet/PerLineGross/ByNetTotals/ByGrossTotals; specyfikacja wymaga metody per pozycja i sumowania handlowego VAT pozycji |
| Cena | Netto/brutto per pozycja istnieje; brak operacji zmiany typu ceny zachowującej wartość ekonomiczną |
| Rabaty | Procent i kwota całej pozycji oraz globalny netto/brutto istnieją; brak kwoty na jednostkę |
| Alokacja | Remisy według GUID, zamiast kolejności pozycji; testy utrwalają niezależność od przestawienia pozycji |
| Precyzja | Procent dopuszcza 6 zamiast 4 miejsc; kwoty zawsze 2, bez minor units waluty |
| Draft | Niepoprawny/nadmierny rabat blokuje zapis zamiast pozostania błędem biznesowym projektu |
| Ilość | Zero jest dopuszczone; dodatnia ilość przy wystawieniu wymaga dostosowania |
| VAT PLN | Przeliczenie zagranicznego VAT; §21 wymaga osobnego algorytmu od przeliczonych podstaw grup |
| Kursy | Najwyżej jeden kurs dokumentu, snapshot i historia; brak kursów pozycji, NBP/ECB i wspólnego cache |
| Płatności | Deklaracje, wpłaty, opisowe terminy i rachunki własne/faktora; brak harmonogramu kwot rat, automatycznego salda i kartoteki rachunków |
| Rozliczenie | Obciążenia/odliczenia zmieniają należność, nie VAT; obecnie dopuszczają ujemne kwoty, sprzecznie ze specyfikacją |

Centralne słowniki VAT, zwolnień i walut, produkty/ceny, druga waluta umowna oraz hierarchie domyślności pozostają do implementacji. Enum Source=Nbp/Ecb nie oznacza integracji z dostawcą kursów. Walidacja rachunków według struktury FA(3) nie sprawdza sumy kontrolnej IBAN/NRB.

InvoiceParticipantData ma jedną rolę bez pochodzenia/scalania. Są kwalifikacje i audyt decyzji ręcznych, brak pełnego silnika sugestii. `SalesInvoiceSnapshotDisclosure` ujmuje Notes w projekcji ujawnianej: przed generatorem rozdzielić treści publiczne i wewnętrzne. Brak eksportera sprzedaży nie dowodzi bieżącego wycieku.

## 9. CredentialService i KSeF

Źródłowe tokeny/certyfikaty i sesje access/refresh są trwale zapisane w osobnej bazie. AES-256-GCM, osobny DEK i AAD wiążą sekret z kontekstem. DEK chroni DPAPI CurrentUser. Token źródłowy jest związany z użytkownikiem, tenantem i NIP; certyfikat należy do użytkownika, a sesja dodatkowo do tenanta, poświadczenia i NIP. Hasło PEM nie jest przechowywane; PKCS#12 jest szyfrowany i ładowany z kluczem efemerycznie.

API → CredentialService używa mTLS i kontroli zgodności TEST/PROD. Certyfikaty mTLS pochodzą z magazynu CurrentUser. `KsefSessionService.EnsureAuthenticatedAsync` korzysta z sesji, próbuje refresh albo ponowne uwierzytelnienie źródłem. `KsefTokenProvider` pobiera preferowane poświadczenie użytkownika w tenancie z bazy; nie wymaga sesji przeglądarkowej jako parametru.

Istnieje uwierzytelnianie tokenem i certyfikatem/XAdES oraz odczyt/import z KSeF. Brak kompletnego wystawiania SalesInvoice. Lokalna dokumentacja KSeF.Client 2.8.1 udostępnia sesje online, wysyłanie, statusy sesji/faktur, UPO, flagę offline, linki weryfikacyjne/QR i sprawdzenie uprawnienia załączników. Możliwości biblioteki nie oznaczają wdrożenia obiegu.

Automatyczna praca bez sesji aplikacji ma podstawy w trwałych poświadczeniach, lecz nie jest potwierdzoną funkcją. Przed automatyzacją sprawdzić restart i brak logowania interaktywnego: konto usługi, profil DPAPI, certyfikaty/klucze mTLS, odnowienie tokenów, cofnięcie uprawnień i wiele instancji. Blokada uwierzytelniania jest lokalna dla procesu. Nie obiecywać pracy bez zalogowania przed weryfikacją; nie zmieniać ochrony poświadczeń lub architektury bez osobnej zgody.

## 10. XML, PDF i materiały FA(3)

Aktywny IInvoicePdfGenerator to NodeInvoicePdfGenerator. InvoicePdfController pobiera StoredInvoice po tenancie i numerze KSeF i renderuje XmlBytes. Skrypt generate-pdf.cjs wymaga numeru KSeF. Istnieją też parser, szablony XSLT i alternatywne generatory wizualizacji.

Brak generatora XML sprzedaży z agregatu, uruchomieniowej walidacji jego eksportu oficjalnym XSD i podglądu niezapisanego/niekompletnego Draft. Tolerancję PDF na braki i oznaczenie projektu trzeba sprawdzić eksperymentem bez zapisu faktury, numeracji i wysyłki.

[Manifest źródeł FA(3)](analysis/fa3-sources/README.md) opisuje schemat.xsd (wzór 13775, 1-0E), trzy schematy zależne, broszurę, podręczniki II/III, przykłady XML i snapshot reguł weryfikacji. To materiały analityczne, nie aktywna walidacja eksportu. Repozytorium zawiera wcześniejszy raport 26/26 poprawnych przykładów; nie powtórzono kontroli podczas aktualizacji dokumentacji.

[FA3_ELEMENT_MAPPING.md](analysis/FA3_ELEMENT_MAPPING.md) i audyty rachunków, płatności, rozliczenia oraz [warunków transakcji](analysis/FA3_TRANSACTION_TERMS_4B6E_AUDIT.md) pomagają planować mapowanie. Audyt transportu jest historyczny i nadal opisuje braki niezmienionego kodu. Nie zastępuje aktualnej specyfikacji: §21 przewiduje raty w walucie umownej, więc rekomendacja audytu wykluczająca wpływ kursu umownego na płatności nie jest obowiązującym wymaganiem. Mapowanie pary walutowej do FA(3) pozostaje do sprawdzenia. Decyzja 2.11 określa selektywne wersjonowanie snapshotów; starszy audyt nie może go zakazać. Pliku audytu nie zmieniono.

## 11. Aktualny etap i testy

Etapy 1 i 2 zakończone; 3A–3C zaakceptowane i zakomitowane (3C: 8f75ffb). Operator potwierdził kontrolowaną migrację roboczej bazy do 3C. 3D zaakceptowany w acf02b1; 3E zaimplementowany i zweryfikowany w zakresie opisanym poniżej; do przeglądu, 3F nierozpoczęty. Etap 3 pozostaje w toku. Migracja 3D nie została wykonana na roboczej bazie.

Kolejność wskazuje plan 17 etapów. Pierwszeństwo mają faktury standardowe; VAT marża to etap 16, korekty/zaliczki/rozliczeniowe etap 17. Techniczna naprawa offline z etapu 15 nie jest fakturą korygującą etapu 17.

Istnieją testy obliczeń, EF, projektów, walidacji wystawienia, snapshotów, zatwierdzeń, numeracji, transakcji, tenantów, sesji, kontrahentów/GUS i poświadczeń. Frontend ma testy jednostkowe i E2E list, kartotek i sesji. Brak testów pełnego nieistniejącego obiegu nowej specyfikacji. Testy SQL tworzą/modyfikują izolowane bazy, PDF/E2E mogą zapisywać artefakty, a uruchomienie hostów może wykonywać warmup KSeF.

Wcześniej ustalony wynik bazowy przed implementacją (nie nowy przebieg tej aktualizacji):

| Grupa | Zaliczone |
|---|---:|
| Główne testy .NET | 1927 |
| Bezpieczeństwo GUS offline | 13 |
| React | 398 |
| Playwright E2E | 164 |
| Łącznie | 2502 |

W przebiegu bazowym 0 niepowodzeń i 0 pominięć runnera; 7 live wyłączono z zakresu (2 rzeczywiste GUS i 5 E2E korzystających z roboczej bazy). Kompilacje .NET i React/TypeScript przeszły z opisanymi wcześniej ostrzeżeniami. Baza dotyczy kodu 760aa4a, nie dowodzi zgodności z nowymi decyzjami. W pakiecie dokumentacyjnym 3A nie uruchamiano testów, kompilacji ani usług. Wyniki 3B podano osobno poniżej; nie zastępują historycznego wyniku bazowego.

### Projektowanie etapu 3 i kolejność pakietów

Szczegóły określają [specyfikacja 2.2 — §27](SalesInvoiceFunctionalSpecification.md#27-zaakceptowane-decyzje-projektowe-etapu-3), wcześniejsze [24 decyzje etapu 2](SalesInvoiceFunctionalSpecification.md#26-zaakceptowane-decyzje-techniczne-etapu-2) oraz [plan pakietów i mapa decyzji](SalesInvoiceImplementationPlan.md#6-pakiety-realizacyjne-etapu-3). Nie uzgadniać ponownie zaakceptowanych wariantów; nie przedstawiać ich jako wdrożonych.

| Pakiet | Zakres | Stan |
|---|---|---|
| 3A | Dokumentacja: specyfikacja 2.2, plan i kontekst | Zakończony; commit f8eb161 |
| 3B | Model domenowy, statusy, przejścia, podstawowe kontrakty, testy i zaakceptowane minimalne zmiany persystencji | Zakończony; commit b5ac97e |
| 3C | Persystencja, historia, snapshoty, migracje i testy | Zakończony; commit 8f75ffb; migracja robocza potwierdzona przez operatora |
| 3D | Idempotencja, współbieżność, atomowość i testy | Zaakceptowany, commit acf02b1; migracja robocza niewykonana |
| 3E | Uprawnienia, serwisy aplikacyjne, API i testy | Zaimplementowany i zweryfikowany; do przeglądu, bez odbioru |
| 3F | Pełna regresja, zgodność, bezpieczeństwo i odbiór etapu | Nierozpoczęty |

W 3B zaimplementowano fundamenty niezależnych statusów i IsKsefRequired, kontrolowane przejścia agregatu, blokady edycji i szczególne reguły stanów OutsideKsef/offline. Nie wdrożono procesów wystawiania, anulowania i napraw XML. Cofnięcie zatwierdzenia zachowuje historię; ponowienie bez edycji po potwierdzonym odrzuceniu dopuszcza wyłącznie wskazane wyjątki techniczne (3.1.12). Błędy merytoryczne i nierozpoznane wymagają powrotu do Draft. Wynik nieznany wymaga uzgodnienia trwałej operacji, nie nowej wysyłki ani zwolnienia numeru. ActionRequired zawiera wiele ustrukturyzowanych przyczyn; jego wznowienie ma określone ograniczenia. Akceptacja KSeF jest końcowa, pobranie UPO jest osobnym procesem.

Projekt rozdziela agregat biznesowy, czysty kalkulator, wspólną walidację, wersjonowane snapshoty i historię operacji. Kontrakty obejmują pełne GET/PUT, RowVersion, ExactDecimal, ProblemDetails i allowedActions. Role z nadpisaniami Inherit/Allow/Deny realizują niezależne uprawnienia operacyjne; read jest warunkiem korzystania z pozostałych praw dokumentowych. Operacje mają trwałe tenantowe OperationId, znormalizowany hash danych i kontrolowany replay. Nowe migracje zachowują historię; ewentualne usuwanie wyłącznie zweryfikowanych testowych danych odbywa się przez migrację EF Core po wymaganych zabezpieczeniach, bez odrębnego skryptu SQL. Pełne API, allowedActions, ProblemDetails, docelowe role/nadpisania, rejestr idempotencji i mechanizmy migracji nie zostały wdrożone w 3B; kontrakty dostosowano minimalnie do niezależnych statusów. W 3E enumy sprzedaży otrzymały tekstową reprezentację JSON i odpowiadające schematy OpenAPI; wartości SQL i historyczny JSON pozostają niezmienione. CLR istniejących DTO zachowuje numeryczne pola z lokalnymi konwerterami kontraktowymi. Wspólna walidacja i kalkulator v2 pozostają etapem 4.

Etap 3 obejmuje tylko potrzebne fundamenty, bez nieużywanych modeli i atrap przyszłych procesów. Kalkulator pozostaje w etapie 4, kartoteki w 5–6, formularz i autosave/lease w 7–10, XML/XSD/PDF w 11, wystawianie/kolejka/offline w 12–15. Projektowane listy serwerowe, zaznaczenie między stronami, trwałe zestawy i operacje zbiorcze realizować z odpowiednimi późniejszymi funkcjami; nie dopisywać ich UI w 3A ani automatycznie do etapu 3. Po każdym pakiecie weryfikacja, właściwe testy (bez testów aplikacji w 3A), raport i commit po akceptacji; niewielkie konieczne przesunięcia zakresu najpierw przedstawić z uzasadnieniem.

### Nadal otwarte bramki

Zakończenie projektowania nie stanowi dowodu wykonalności ani zgodności prawnej. Macierz statusów i docelowe kontrakty są uzgodnione, lecz wymagają implementacji i testów. Nadal otwarte pozostają:

- Prawna dopuszczalność edycji/anulowania OutsideKsef i późniejszej wysyłki, w tym moment zmiany IsKsefRequired; szczegółowe granice korekty technicznej offline, terminy/QR i reguły trybów.
- Obsługa niepewnych wyników: weryfikacja API KSeF/SDK i mechanizmów uzgadniania; brak zgody na automatyczne ponowienie przy wyniku nieznanym.
- Dopuszczalność i dokładność algorytmów VAT, wykonalność alokacji globalnego rabatu przy mieszanych metodach, decimal.js, precyzja kursów/XML i ograniczenia FA(3), mapowanie UU_ID.
- Automatyczne wystawianie bez zalogowanego użytkownika, dostępność CredentialService, DPAPI CurrentUser i certyfikatów po restarcie, bezpieczeństwo i model uruchamiania usług oraz konfiguracja powiadomień. Nie zmieniać ochrony poświadczeń ani architektury bez osobnej zgody.
- Generowanie roboczych i historycznych PDF; przyszłe migracje roboczej bazy z kopią i weryfikacją liczników. Polityka 3C zachowuje dane i przerywa migrację przy niejednoznaczności; nie usuwa nawet prawdopodobnych danych testowych.
- Docelowy magazyn załączników, bezpieczeństwo, limity, retencja i dostęp; szczegóły ról podmiotów/MPP, kalendarze, przyczyna ręcznego kursu, domyślne sekcje kopiowania i przyszłe rozrachunki; dalsza analiza marży oraz kolejnych typów.

Pozostałe nierozstrzygnięte kwestie specyfikacji i historycznych analiz zachowują ważność. Samo wymienienie bramki lub akceptacja kierunku nie zamyka jej.

### Historyczny wynik 3B i przejście do 3C

Końcowa weryfikacja 3B: Domain/Application 2018 zaliczonych, 0 nieudanych, 0 pominiętych (694 ms runnera w końcowym przebiegu); metadane EF/konwertery/SQL bez połączenia 11/0/0 (1 s); zależne testy KsefCredentialPreferenceTests i KsefTokenContextTests 45/0/0 (1 s), wyłącznie prywatny SQLite Mode=Memory oraz mocki transportu i ochrony klucza. Łącznie 2074 zaliczone. Nie używano roboczej bazy CredentialService ani rzeczywistych poświadczeń. Kompilacja całego rozwiązania zakończona powodzeniem (2 min 8,18 s); 5 ostrzeżeń w niezmienionych obszarach (NU1510 dwukrotnie, CS8765, CS8602, xUnit2031). Szczegóły poleceń i odroczeń zapisano w planie implementacji. Testy jednostkowe Domain/Application używają jawnych danych i mocków; wybrane testy EF badają model, konwertery i SQL bez otwierania połączenia. Testy migracyjne w katalogu Infrastructure nie są automatycznie testami bez bazy — odroczono je wraz z integracjami SQL do 3C. W discovery ustalono 101 powiązanych przypadków sprzedaży/numeracji/migracji; nie wykonano ich i nie zaliczono do pominięć runnera. Nie uruchamiano KSeF/GUS, aplikacji, frontendu ani pełnej regresji 3F.

Zadania persystencji wskazane po 3B wykonano w 3C: nowe migracje, jawne mapowanie danych, bieżący snapshot EF, kontrola braku różnic modelu, historia i izolowane testy. Szczegóły i wyniki aktualnego przebiegu podano poniżej; wcześniejszy raport 3B pozostaje historycznym zapisem, nie aktualnym stanem schematu.

Domenowa edycja OutsideKsef wymaga faktów o zgodzie tenanta/użytkownika, uprawnieniu, akceptacji ostrzeżeń i pełnej walidacji; brak endpointu tej operacji. Zmiana daty zachowująca numer wymaga jawnego potwierdzenia niezmienności numeracji; zmiana serii lub daty wymagająca nowego numeru jest odrzucana przez zwykłą edycję. Przyszły atomowy proces poprzednik–następca pozostaje w etapie 12. Rozstrzygnięcie prawne momentu zmiany IsKsefRequired przy późniejszej wysyłce OutsideKsef pozostaje otwarte; 3B nie zmienia go automatycznie.

### Historyczny wynik prac 3C i polityka migracji

Przygotowano dwie nowe migracje: 20261129194143_AlignSalesInvoiceState i 20261129194904_AddSalesInvoiceBusinessHistory. Model i bieżący snapshot EF są zgodne; historycznych migracji nie zmieniono. Istniejący tenant otrzymuje DefaultIsKsefRequired=true. Jednoznaczny stary Draft bez zatwierdzeń/numerów/rezerwacji otrzymuje Draft/null/null, a Approved z jednym zgodnym zatwierdzeniem, bez rozpoczętego wystawiania, Approved/Pending/null. Oba otrzymują IsKsefRequired=true jako zaakceptowaną politykę migracji, nie ocenę prawną. CurrentApprovalId wskazuje zachowane zatwierdzenie. Każda niejednoznaczność lub przeciwna informacja przerywa migrację przed DDL/backfillem; diagnostyka obejmuje wyłącznie TenantId, InvoiceId, stary status i przyczynę. Nie zgaduje się trybu, nie usuwa dokumentów (także testowych), nie zwalnia numerów ani nie resetuje liczników. Historyczne JSON pozostają bez przeliczeń i przepisywania.

Historia ma osobne zdarzenia i niezmienne snapshoty JSON v1 z dokładnymi tekstami decimal. Zdarzenia przechowują historycznych aktorów/inicjatorów, UTC, revision, OperationId i before/after. Zwykły zapis Draft nie generuje pełnego snapshotu. Tożsamość SalesInvoiceIdentities przeżywa usunięcie projektu; historia i dawne zatwierdzenia pozostają zachowane dzięki osobnym historycznym i nullable aktywnym powiązaniom. SaveChanges dopisuje fakty atomowo z dokumentem; istniejące transakcje numeracji obejmują także historię. Brak łańcucha kryptograficznego i triggerów. Reader pobiera listę bez JSON; obrazy na żądanie. Porównanie wiąże pozycje po GUID i wykrywa zmianę kolejności/dodanie/usunięcie/edycję bez przeliczania historii. AcceptedWarnings pozostaje nullable, bo model nie ma jeszcze docelowego utrwalania akceptacji. Nie jest to kontrakt eksportu XML/PDF.

API sprawdza missing/unknown migracje przed seeding/warmup i odmawia startu przy niezgodności lub błędzie odczytu; bez automatycznej migracji i rollbacku. To nie jest detektor wszystkich ręcznych zmian SQL. XML/UPO/GZip pozostają w etapie 11 zgodnie z mapą decyzji planu i warunkowym zakresem §9 zlecenia 3C; mechanizmu importowanych XML nie zmieniono.

Końcowe testy 3C: 2044 jednostkowych/modelowych, wszystkie 101 odroczonych z 3B oraz 26 nowych SQL — łącznie 2171 zaliczonych, 0 nieudanych, 0 pominiętych. SQL na zweryfikowanych izolowanych bazach LocalDB, mocki usług zewnętrznych; bez roboczych baz i KSeF/GUS. Końcowa kompilacja rozwiązania przeszła (56,61 s, 0 błędów, 2 ostrzeżenia NU1510); wcześniejsza raportowała także 3 pozostałe istniejące ostrzeżenia. Pełna regresja, React i Playwright pozostają w 3F. Szczegóły testów, lista przyczyn preflight, ograniczenia Down oraz instrukcja przyszłej migracji/backup/restore są w [§9 planu](SalesInvoiceImplementationPlan.md#9-realizacja-3c-persystencja-historia-i-bezpieczna-migracja).

**W samym zadaniu implementacyjnym 3C nie wykonano migracji ani backupu roboczej bazy.** Operator później potwierdził ich kontrolowane wykonanie oraz działanie API/React; aktualny stan opisano we wstępie. Bezpieczny Down jest ograniczony do danych reprezentowalnych w poprzednim modelu i braku nowej historii; w innych przypadkach wymagany kontrolowany restore. 3C został następnie zaakceptowany i zakomitowany; cały etap 3 pozostaje w toku.

### Pakiet 3D — fundamenty i poprawki audytu P1–P3

Dodano trwały SalesInvoiceOperations z PK TenantId + OperationId, typem, inicjatorem/historyczną nazwą, statusami InProgress/Succeeded/Failed, czasami UTC, wersją normalizacji sales-invoice/v1, SHA-256 i zwięzłym wynikiem/referencjami. Rejestr nie przechowuje pełnych requestów/response'ów ani sekretów i nie ma automatycznej retencji. ResultInvoiceId wskazuje trwałą tenantową tożsamość, więc usunięcie Draft zachowuje wynik. SaveChanges chroni tożsamość, hash i zakończone wyniki; SQL dodatkowo chroni klucze, FK i CHECK.

Normalizacja sortuje właściwości JSON, zachowuje kolejność tablic/pozycji i znaczący tekst oraz null, kanonizuje decimal/BigInteger bez double i korzysta z jawnej, zamrożonej projekcji pól v1 bez domenowego Normalize() ani konwerterów JSON modelu. Zachowuje surowy ModelVersion; Participants=null i inne niekompletne struktury są hashowalne bez ukrywania błędów walidacji. Hash obejmuje rodzaj operacji, dokument, oczekiwany RowVersion i parametry biznesowe. Brak zmiany globalnego JSON. Koordynator używa transakcyjnych blokad SQL tenant–OperationId i dokumentu, a istniejące repozytoria dołączają do lokalnej transakcji. Efekty, historia i wynik są atomowe; znana odmowa cofa efekty do savepointu i utrwala bezpieczny Failed, nieoczekiwany błąd cofa całość. Replay nie wykonuje zakończonej operacji: zwraca pierwotny wynik i bieżący dokument lub null po usunięciu. Nowy klucz nie przywraca zachowanej tożsamości usuniętego Draft. Bieżące prawa sprawdzane przed odczytem i ponownie podczas replay. Nie wolno wykonywać HTTP w lokalnym delegate koordynatora.

ISalesInvoiceOperations integruje istniejące tworzenie/zatwierdzanie/cofanie w warstwie Application. Numeracja korzysta z tego samego rejestru i tego samego OperationId rezerwacji; pozostaje InProgress do wiarygodnego rozstrzygnięcia. Alokacja blokuje licznik tenant–seria–okres, nie cały tenant; Blocked zatrzymuje tylko ten licznik. Odczyt serii utrzymuje współdzieloną blokadę, a mutacja wyłączną przed kontrolą liczników. Wcześniejszych rezerwacji nie przepisuje się do rejestru z wymyślonym hashem: ponowne użycie ich klucza wymaga uzgodnienia, numery/liczniki pozostają zachowane.

**Poniższy opis dotyczył granicy zakończonego 3D.** W 3E podłączono HTTP do istniejącego rejestru, dodano granularne uprawnienia, OperationId i rozdzielenie original/current; aktualny zakres opisuje uzupełnienie 3E poniżej. Zachowano obecne kontrole członkostwa i TenantPermissionService. Nie wdrożono przyszłych procesów kopiowania, anulowania, wystawiania, prób AttemptId, kolejki, rekoncyliacji, lease ani React. Szczegóły modelu, blokad, ograniczeń i instrukcja przyszłego wdrożenia są w [§10 planu](SalesInvoiceImplementationPlan.md#10-realizacja-3d-rejestr-operacji-idempotencja-i-współbieżność).

Nowa migracja 20261130064905_AddSalesInvoiceOperations nie została wykonana na roboczej bazie. Operator potwierdził wcześniejsze wdrożenie 3C; nie oznacza to zastosowania 3D. Nowy kod wymaga kontrolowanej migracji. Down odmawia przy niepustym rejestrze (51034); próba dalszego Down 3C z historią jest blokowana (51033). Poprawiono tylko migrację 3D/Designer/aktualny snapshot, uzupełniając CHECK ResultKsefStatus oraz ResultIssueMode: null lub 0–5. Testy migracji zachowują wszystkie cztery stany rezerwacji, numery, wersje, historię i liczniki.

Po audycie P1 wspólny SalesInvoiceWriteLocks i SaveChanges obejmują również stare ścieżki zapisu/usunięcia: klucz operacji (gdy dotyczy) → dokument → nagłówek U → seria S (gdy potrzebna) → licznik → rezerwacje/dzieci → historia/wynik przed COMMIT. Zapis Draft blokuje nagłówek przed stagingiem ordinali. Administracja serii: istniejący tenant U dla namespace/defaultów → seria X → odczyt liczników, bez blokad dokumentów. Niezależne dokumenty/liczniki nadal pracują równolegle. Testy obejmują prawdziwy SQL 1205, timeout 1222 nagłówka, timeouty applock i anulowanie; anulowany SqlException z sp_getapplock jest przekładany na OperationCanceledException. Pełna hierarchia i reguły rozwoju są w §10.7 planu.

Po P2/P3 v1 jest zamrożoną jawną projekcją wszystkich aktualnych parametrów; nie korzysta z bieżących konwerterów ani Normalize. Replay najpierw odczytuje zapisaną HashVersion, wybiera jej implementację; nieznana wersja daje UnsupportedHashVersion bez skutków. Nowa wersja wymaga osobnej implementacji z zachowaniem v1, bez fikcyjnej v2. Pięć literalnych wektorów SHA-256 i testy graniczne chronią kontrakt. Błędny ModelVersion=0 i Participants=null nie zlewają się z poprawionym żądaniem: zmieniony payload z tym samym kluczem daje konflikt, a nie replay odmowy.

Końcowy wynik poprawek 3D: 2083 jednostkowych/modelowych (2072 Domain/Application + 11 EF) i 166 SQL (101 wcześniejszych + 26 z 3C + 39 z 3D) — 2249 zaliczonych, 0 nieudanych, 0 pominiętych, +44 względem 2205 przed audytem. Czasy TRX: 6,47 s i 125,92 s. Build całego rozwiązania po zmianach: 0 błędów, 5 istniejących ostrzeżeń (2×NU1510, CS8765, CS8602, xUnit2031), 75,94 s. EF potwierdził brak różnic modelu/snapshotu. Testy realnego zabicia procesu przed/po COMMIT, odrębne symulacje utraty potwierdzenia COMMIT, savepoint/MARS, zwykłe zapisy konkurencyjne i migracje przeszły. To nie dowodzi awarii sieci/SQL Server dokładnie podczas COMMIT ani produkcyjnej wydajności. Lokalna operacja nie pozostawia osobno zatwierdzonego InProgress; online może pozostać InProgress bezterminowo do przyszłej rekoncyliacji i nie zwalnia numeru na podstawie wieku. 3D został następnie zaakceptowany w acf02b1; aktualny zakres 3E opisano poniżej. Szczegółowe wyniki, pośrednie diagnozy i ograniczenia: §10.7 planu.

## 12. Zasady dalszej pracy

- Przestrzegać AGENTS.md, zachować architekturę, nazewnictwo i konwencje.
- W ramach zleconego etapu samodzielnie analizować, implementować i weryfikować standardowe operacje; nie pytać ponownie o kolejne kroki już zleconego zadania. Nowy zakres, architektura lub ochrona poświadczeń wymagają osobnego uzgodnienia.
- Pracować małymi, niezależnie testowalnymi etapami. Otwarte decyzje rozstrzygać przed właściwym etapem; nie zmieniać wymagań rekomendacjami ze starszych analiz.
- Zachować MVVM WPF, brak logiki aplikacyjnej w code-behind i unikać niepotrzebnego zawijania C#/XAML.
- Nie usuwać metod, klas i właściwości bez sprawdzenia użycia. Nie zmieniać autoryzacji/bezpieczeństwa przy zwykłej refaktoryzacji UI.
- Egzekwować TenantId i uprawnienia backendu; zachować snapshoty, dokładność decimal i kontrolę wersji.
- Nie umieszczać sekretów, tokenów, kluczy prywatnych i haseł w dokumentacji, logach, kolejce ani odpowiedziach publicznego API. Kontrolowany transfer tokena między usługami jest częścią integracji.
- Nie zmieniać szyfrowania i przechowywania poświadczeń bez osobnej zgody. DPAPI CurrentUser nie jest potwierdzonym rozwiązaniem wieloserwerowym.
- Nie wykonywać automatycznie commitów ani push. Zachować nieśledzone pliki użytkownika.
- Po zmianach przedstawić pliki, wyniki odpowiednich kontroli/testów i ograniczenia. W zadaniu dokumentacyjnym nie uruchamiać usług ani testów zmieniających dane, jeżeli nie obejmuje ich zakres zlecenia.

### Pakiet 3E — stan implementacji 01.12.2026

Rozszerzono istniejący TenantPermissionService i mechanizmy tenantów, bez równoległego systemu autoryzacji. TenantPermissionOverrides przechowuje UserId/TenantId/Permission, Inherit=0/Allow=1/Deny=2, UpdatedBy/UpdatedAt oraz RowVersion. FK do UserTenants usuwa nadpisania razem z członkostwem. Brak rekordu oznacza Inherit. Domyślny User ma read/editDraft/deleteDraft; Admin dziedziczy prawa biznesowe i może je ograniczyć. Read jest warunkiem praw dokumentowych; zarządzanie seriami jest niezależnym uprawnieniem kartoteki, bez wymagania read dokumentów. Tenant.PermissionsManage wynika wyłącznie z roli Admin i nie jest nadpisywany przez prawa biznesowe. Administrator może przywrócić własne prawo — to nie jest zabezpieczenie przed administratorem.

Serwisy aplikacyjne jawnie przyjmują wykonawcę także przy odczytach, listach i walidacji. Zapisy ponawiają kontrolę praw po pozyskaniu blokady oraz przed COMMIT. Po odmowie/rollbacku repozytorium czyści niezapisany stan, aby następna komenda w tym samym scope nie korzystała z cofniętego obrazu. Kontrolery pobierają aktora z uwierzytelnionej tożsamości i tenant z dotychczasowego filtra; DTO nie ustala tych wartości.

HTTP tworzenia, approve, unapprove i save-and-approve używa koordynatora 3D. Create otrzymuje InvoiceId, OperationId i Data; approve/unapprove — OperationId, Base64 Version i Revision. Odpowiedź operacji rozdziela Original i Current oraz Replayed/InProgress. 201 dotyczy pierwszego utworzenia, 200 ukończenia/replay, 202 trwającej operacji bez udawania wystawienia. Konflikt klucza/wersji/statusu daje 409; odczyt zasobu obcego tenanta 404, brak prawa 403. Zarejestrowana niepoprawna próba tworzenia daje 400, niedopuszczalne zatwierdzanie 422. Trwały wynik jest zwięzły: szczegółowe issues pierwszej walidacji nie są archiwizowane jako pełna odpowiedź.

Nowe CreateAndApprove=4 i UpdateAndApprove=5 nie reinterpretują wartości 0–3. Realny algorytm sales-invoice/v2 hashuje ich jawne parametry, wykorzystując zamrożoną projekcję v1 danych. Poprzedni v1 i jego pięć wektorów są zachowane; replay wybiera zapisaną wersję. Operacja połączona wymaga editDraft i approve oraz wycofuje zapis przy odmowie zatwierdzenia. Żaden endpoint nie wystawia ani nie wysyła faktury. Nowe GUID pozycji/uczestników od klienta są zachowywane, istniejące obce identyfikatory odrzucane, a kolizje PK nie pozwalają nadpisać dokumentu innego tenanta.

allowedActions wynika ze wspólnych warunków domeny, walidacji i serii, aktywnych rezerwacji oraz bieżących praw. Wykonanie zawsze sprawdza je ponownie. Lista udostępnia prawo create, dokument operacje bieżącego zakresu; przyszłe issue/cancel/editOutsideKsef/marginSettlement są oznaczone ProcessNotImplemented. Odczyt historii i jej pełnych obrazów biznesowych wymaga read; porównanie snapshotów korzysta z istniejącego mechanizmu 3C, bez przeliczania. Statusy dokumentu i operacji mają osobne projekcje bez wczytywania kolekcji faktury. Nie udostępniono diagnostyki technicznej ani sekretów.

Nowa migracja 20261201063612_AddSalesInvoicePermissionsAndCommands dodaje magazyn nadpisań i rozszerza CHECK rodzajów operacji. Nie zmieniono migracji 3C/3D ani ich Designerów. Down odmawia usunięcia nadpisań lub pozostawienia operacji nieobsługiwanych przez 3D (51035). Robocza baza nadal celowo ma 3C: nie otwierano jej i nie wykonywano na niej migracji 3D/3E. Nowej wersji nie należy uruchamiać na tym schemacie; dotychczasowa kontrola startu odmówi uruchomienia.

Pełna lista endpointów, zakres migracji, zmiany testów i wyniki weryfikacji znajdują się w §11 planu implementacji. UI, batch/zamrożone zaznaczenia, XML/PDF, wystawianie, kolejka, rekoncyliacja KSeF i lease pozostają w przypisanych późniejszych etapach. Kalkulator i jego znane rozbieżności pozostają etapem 4.

Historyczna weryfikacja 3E przed poprawkami audytowymi: .NET 3709/3709 (w tym 48 nowych: 31 unit/model i 17 SQL), offline GUS safety 13/13, React 398/398, Playwright 164/164; 0 błędów i 0 pominięć runnerów w końcowych przebiegach. Kompilacja całego rozwiązania, TypeScript/Vite, zgodność modelu EF ze snapshotem i git diff --check przeszły. Nie uruchomiono 2 live GUS ani 5 Playwright live. Pełny odczyt agregatu korzysta z transakcyjnej blokady Shared tenant–InvoiceId; w transakcji nadrzędnej pobiera od razu Exclusive, bez upgrade S→X. Czytelnicy tego samego dokumentu pozostają równolegli. Aktualna hierarchia i szczegóły regresji są w §11 planu. Po poprawkach i końcowej regresji użytkownik ostatecznie zaakceptował 3E 2026-12-01; bieżące wyniki podano na początku kontekstu i w §12.6 planu. Następny pakiet 3F nie został rozpoczęty.

## Decyzje etapu 4A — 2026-12-03 (nadrzędne)

Właściciel zaakceptował podział etapu 4 na pakiety 4A–4C. **B2 zastępuje wcześniejszy wybór metody VAT per pozycja:** metoda jest wspólna dla dokumentu, cztery dotychczasowe wartości enumów pozostają bez zmian, PriceBasis pozostaje per pozycja. W metodach sumacyjnych VAT grupy wynika z sumy podstaw według stawki. Nie alokujemy różnic VAT/netto/brutto na pozycje; każda pozycja i podsumowanie zachowują własną zależność netto+VAT=brutto. Różnice sum pozycji i podsumowania są prawidłowe, nie wymagają akceptacji i nie oznaczają niekompletnych obliczeń. Kwota do zapłaty wynika z podsumowania dokumentu. Starsze zapisy o metodzie per pozycja i alokowaniu różnic są historyczne i ustępują B2.

4A: kontrakty, rabat na jednostkę, reprezentacja niekompletności i wyników przed globalnym rabatem, techniczna walidacja Draft, model EF/migracja i testy. 4B: docelowy kalkulator, dokładna alokacja i jej niewykonalność, VAT PLN, pełne wyniki częściowe i konwersja typu ceny. 4C: kalkulator React, wspólne wektory i końcowa integracja/odbiór. Dopuszczalne minimalne zmiany kalkulatora w 4A służą bezpiecznej obsłudze kontraktów; niewspierane obliczenia nie mogą prowadzić do zatwierdzenia. Istniejących obliczeń nie oznaczamy nową wersją docelowego algorytmu.

Draft zachowuje biznesowo błędną ilość/cenę i rabaty w technicznych zakresach; skale: ilość 6, cena/rabat jednostkowy 8, procent 4, kwota rabatu całej pozycji/globalnego 2. Błędne identyfikatory, relacje tenantowe, przekroczenie technicznego zakresu i precyzji nadal blokują zapis. Bez cichego zaokrąglania wejścia.

Właściciel dopuszcza utratę obecnych danych testowych, ale preferujemy prostą migrację zachowującą dane. Nie usuwamy historii migracji. Nadal chronimy historyczne zatwierdzenia, snapshoty i wersje obliczeń. Nie wykonujemy migracji ani usuwania/odtwarzania roboczej bazy; zaległe 3D/3E również poza tym zadaniem. 4A zaimplementowano i zweryfikowano, bez formalnego odbioru.

## Implementacja 4A — kontrakty, Draft i granica algorytmu

Zachowano globalną metodę VAT (0–3) i PriceBasis pozycji. Dodano `DiscountKind.UnitAmount=2` (tylko pozycja), `CalculationIssues` i `ResultsBeforeGlobalDiscount`. Nullable kwoty istniejących kontraktów rozróżniają brak wyniku od zera; nie utworzono drugiego modelu tych samych wyników. ExactDecimal i hashe operacji pozostają bez zmian. Szczegóły zakresów: §28.1 specyfikacji; implementacja, testy i manifest: §17 planu.

Technicznie poprawny Draft może zachować ujemną ilość/cenę/rabat, procent >100, nadmierny rabat kwotowy i brak ceny. Skale ilości/ceny/procentu to 6/8/4, kwoty rabatu 2, rabatu na jednostkę 8. Naruszenia zakresu/precyzji/enumów/ID/relacji nadal są odrzucane przed zapisem. Niekompletne obliczenia nie pozwalają zatwierdzić dokumentu. Wyniki przed rabatem globalnym mają jawny znacznik i końcowe sumy null; pełna częściowa obsługa każdej poprawnej pozycji pozostaje zależnością od 4B.

Minimalna zmiana kalkulatora B2 usuwa alokację różnic VAT i podstaw na pozycje, wylicza grupy sumacyjne niezależnie i ustala sumy dokumentu z podsumowań. `sales-v3-4a` identyfikuje te rzeczywiste zmiany, nie pełny algorytm 4B. Wersje i kwoty dawnych rekordów nie są przepisywane. Walidator snapshotów zachowuje kontrakt `sales-v3` i odrębnie rozpoznaje nową wersję B2; odczyt historii nadal nie uruchamia kalkulatora. Dopuszczalne różnice B2 nie blokują akceptacji.

**Do 4B:** rabat na jednostkę, każdy dodatni rabat globalny oraz waluta obca są jawnie niekompletne (`*Pending4B`), więc nie można zatwierdzić rozbieżnych wyników starego algorytmu. Zachowano wejście, a przy samym problemie globalnego rabatu i poprawnej podstawie PLN również oznaczone wyniki sprzed rabatu. Brak pełnego algorytmu alokacji/niewykonalności, nowego VAT PLN i konwersji typu ceny jest rozliczoną granicą pakietu, nie deklaracją ich ukończenia.

Migracja `20261203202341_AddSalesInvoiceDraftCalculationState` dodaje JSON błędów (default []) i znacznik wyników sprzed rabatu (false), usuwa wyłącznie CHECK Quantity/UnitPrice >= 0. Nie zmienia typów decimal, kluczy, tenantowych FK, indeksów i tabel historii. Down odmawia przy ujemnych wejściach (51091), przed usunięciem kolumn. Izolowane testy sprawdzają Up/Down/Up, ochronę zatwierdzenia/JSON/wersji, model i brak częściowego DDL po odmowie. Robocza baza nie była otwierana; migracje 3D/3E i 4A nadal nie są na niej wykonane.

Baseline formalny pozostaje **4739/4739**. Dodano 39 unikalnych przypadków .NET; nie usuwano testów ani nie dodawano skipów. Build .NET i TypeScript/Vite poprawne; React 400/400, GUS offline 13/13 i Playwright 164/164. Końcowa pełna regresja .NET **4201/4201** (1051 Integration, 3150 pozostałych), 0 błędów/pominięć; razem **4778/4778**, +39 względem baseline 4739. Formalny baseline nie jest zmieniany przed odbiorem 4A. Końcowy TRX: `%TEMP%/xksef-4a-tests/regression-verified.trx` (16,62 min). Pierwszy pełny przebieg 4192/4201 ujawnił 9 niezgodności przygotowania starszych schematów/ostatniego ID migracji; poprawiono wyłącznie fixture i oczekiwanie ID, zachowując asercje ochrony. Celowane migracje 11/11 oraz końcowa pełna regresja przeszły. Następny krok to niezależny audyt 4A i decyzja odbiorowa właściciela, **bez formalnej akceptacji 4A w tej sesji**. 4B/4C nierozpoczęte. Bez commita/push, roboczej bazy, dodatkowych optymalizacji lub zmian mechanizmów C1/OPT1. OPT1-AUD-R01 i wcześniejsze ograniczenia pozostają w mocy.

## Formalne zamknięcie pakietu 4A — 2026-12-04

Właściciel formalnie zaakceptował i zamknął 4A na podstawie raportu implementacji i pozytywnego niezależnego audytu. Ten wpis zastępuje wcześniejsze statusy oczekiwania na audyt/odbiór; wcześniejsze wyniki i decyzje pozostają historią. Decyzja B2, model i migracje pozostają bez zmian.

Nowy obowiązujący baseline: **4778/4778** — .NET **4201/4201**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć. Przyrost **39 unikalnych przypadków** względem historycznego baseline **4739**. Audyt: Critical 0, High 0, Medium 0, Low 0 nowych; brak ustaleń blokujących. Niezależnie uruchomiono 138/138 istniejących testów, wykonano 107 asercji diagnostycznych oraz 14/14 wektorów finansowych B2; potwierdzono niezmienność 1052 plików. Powtórzeń, asercji i historycznych testów audytowych nie doliczamy do baseline.

Zachowano przejściowy sales-v3-4a i historyczną interpretację sales-v3 bez przeliczania snapshotów. Pending4B dla rabatu jednostkowego, dodatniego globalnego i waluty obcej blokuje zatwierdzanie niewspieranych obliczeń. Zachowano ograniczenie Down migracji 20261203202341_AddSalesInvoiceDraftCalculationState (ujemna ilość/cena: SQL 51091); rollback schematu nie jest uniwersalnym rollbackiem aplikacji. Audyt obejmował kod, diff, dokumentację, artefakty i izolowane LocalDB; nie był pełnym audytem podatkowym/FA(3), testem live KSeF/GUS ani benchmarkiem produkcyjnym. OPT1-AUD-R01 pozostaje otwarte, nieblokujące Low, z obowiązkiem analizy najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. Gwarancje i ograniczenia etapu 3/C1/OPT1 pozostają bez zmian.

**Odbiór kodu nie oznacza wdrożenia.** Migracje 3D/3E oraz 4A nadal nie zostały wykonane na roboczej bazie. Nie wykonywano na niej żadnych operacji.

**Dokładny punkt wznowienia: pakiet 4B — algorytmy kalkulatora i przypadki referencyjne.** Zakres: pełna B2 przy jednej metodzie VAT dokumentu i niezależnym PriceBasis pozycji; trzy rodzaje rabatów pozycyjnych; rabaty globalne, dokładna alokacja i rozpoznawanie matematycznej niewykonalności, remisy według kolejności pozycji; pełne wyniki częściowe i obsługa błędnego rabatu globalnego; docelowy VAT PLN, precyzja i zaokrąglenia; konwersja typu ceny z zachowaniem wartości ekonomicznej; docelowe wersjonowanie oraz niezależnie wyprowadzone przypadki referencyjne i wspólne wektory JSON. Obowiązuje aktualna specyfikacja i B2, bez powrotu do metody VAT per pozycja. Projektowania ani implementacji 4B/4C nie rozpoczęto.

Zamknięcie obejmuje tylko aktualizację trzech istniejących dokumentów odbiorowych po audycie. Implementacja, testy, konfiguracje i migracje nie są dodatkowo zmieniane; regresji nie powtarzano. Manifest zaakceptowanego pakietu: 28 M / 5 N, 33 pliki. Commit: `Implement sales invoice calculation contracts and draft validation`; zwykły push origin/master, bez force push.

## Implementacja 4B-A — 2026-12-04

4B-A zaimplementowano i zweryfikowano, bez formalnego odbioru. Zaakceptowany podział: 4B-A — podstawowe obliczenia B2, rabaty pozycyjne, częściowe wyniki i wektory; 4B-B — globalne rabaty, dokładna alokacja, remisy według kolejności i niewykonalność; 4B-C — waluty/VAT PLN, konwersja typu ceny, docelowe wersjonowanie i integracja. B2 nadal oznacza jedną metodę VAT dokumentu i niezależny PriceBasis pozycji. 4B-B/4B-C/4C nierozpoczęte.

Stan początkowy: master, HEAD/lokalny origin/master/rzeczywisty master zgodne: 54ef89dd550f41a3658db6b3b15ff72a8e5f7f33; czysty katalog i staging, etap 3 i 4A formalnie zamknięte. Formalny baseline 4778 = 4201 .NET + 13 GUS offline + 400 React + 164 Playwright pozostaje punktem odniesienia do odbioru 4B-A.

Rabat procentowy obliczamy od dokładnego iloczynu ilości i ceny; UnitAmount=2 oznacza ilość razy rabat jednostkowy, Amount=1 kwotę całej pozycji. Rabaty odejmujemy przed VAT w podstawie ceny wejściowej. Zaokrąglenie podstawy do 2 miejsc AwayFromZero następuje dopiero po odpowiedniej konwersji; podstawy sumacyjne są dokładną sumą ułamków BigInteger. VAT wynika z zaokrąglonej właściwej podstawy, pozostała kwota z tożsamości netto+VAT=brutto. Nie alokujemy różnic VAT na pozycje; sumy i należność z podsumowań.

Poprawne pozycje zachowują wyniki przy błędach innych pozycji; błędne mają nullable wyniki, końcowe sumy są null, grup częściowych nie prezentujemy jako kompletnych. Zakres/utrata dokładności iloczynu lub odejmowania daje ArithmeticRange bez utraty wejścia i bez zatwierdzenia. Po korekcie błędy znikają, po zepsuciu danych stare wyniki są usuwane. Rabat 100% z reprezentowalnymi wynikami może dać kompletne zero; walidator biznesowy emituje nieblokujące ZeroInvoiceAmount. Brak wymaganego Value obiektu rabatu jest błędem struktury istniejącego nienullowalnego kontraktu (JsonRequired), a nie domyślnym zerem; nie dodano nullable modelu rabatu ani migracji.

Wersja przejściowa sales-v3-4ba obejmuje faktyczne nowe obliczenia. Snapshoty sales-v3-4a i sales-v3 zachowują interpretację, bez przepisywania lub automatycznego przeliczania. Pending4B rabatu jednostkowego usunięto; dodatni rabat globalny i waluta obca nadal są niekompletne. Zachowano oznaczone wyniki sprzed rabatu globalnego, także dla poprawnych pozycji w częściowym Draft. Pełna alokacja, niewykonalność, VAT PLN, konwersja typu ceny i docelowa wersja należą do 4B-B/4B-C; React do 4C.

Wektory: docs/analysis/sales-invoice-4ba-vectors.json, wersja formatu 1, finanse jako stringi dziesiętne, enumy liczbowe bez zmiany tożsamości. 28 literalnych wektorów zawiera R1–R5, R10, R12–R15 i B2; oczekiwania pochodzą ze zlecenia i jawnej arytmetyki, nie z kalkulatora. R12: 1.25 * 100.12345678 = 125.154320975; netto125.15; VAT Round2(125.15 * 23/100)=28.78; brutto153.93. R5: 3 * 10=30; 10% lub 3 * 1 daje podstawę27 i VAT6.21; kwota całej pozycji1 daje29 i VAT6.67. R2: Round2(.03/1.23)=.02; VAT od .02 to .00. R3: Round2(.03 * 23/123)=.01. Nie stwierdzono sprzeczności z B2.

Pełna regresja: .NET 4255/4255 (1055 Integration i 3200 pozostałych), GUS offline 13/13, React 400/400, Playwright 164/164 — 4832/4832, zero błędów i pominięć. Przyrost 54 unikalnych przypadków wobec 4778: 50 domenowych (w tym 28 JSON) i 4 SQL/API. Dwa wcześniejsze przypadki błędnego UnitAmount otrzymały wartość przekraczającą cenę, ponieważ poprawny UnitAmount jest teraz obsługiwany; asercji odmowy nie osłabiono. Nie usunięto testów. Celowane 2006/2006 oraz 4/4 parametryzacje stawek przeszły. Poza repozytorium wykonano 4 pozytywne próby zatwierdzenia/snapshotu UnitAmount (16 asercji); nie doliczono ich ani powtórzeń do baseline. Build rozwiązania i typecheck/Vite poprawne; istniejące ostrzeżenia NU1510 i xUnit2031 pozostają.

Artefakty: %TEMP%/xksef-4ba-tests/regression-verified.trx (20,65 min), gus.trx; logi %TEMP%/xksef-4ba-*.log. Hashe kodu/testów podczas pełnej regresji: %TEMP%/xksef-4ba-hashes-final.json. Pierwszą regresję przerwano w celu uzupełnienia dokładnej arytmetyki. Pozostawiony testhost blokował kopiowanie DLL; zakończono własny proces i poprawnie ponowiono build i testy. Do wyniku zaliczono końcowy pełny przebieg. Po nim poprawiono wyłącznie kodowanie dwóch komunikatów i dokumentacji, bez zmian algorytmów; po korekcie komunikatów ponowiono testy celowane. Wektory i oczekiwania nie zmieniły się.

Nie zmieniono schematu SQL, konfiguracji, C1/OPT1, numeracji, uprawnień, hashy operacji i historii. Roboczej bazy nie otwierano ani nie migrowano (3D/3E/4A nadal niewykonane). OPT1-AUD-R01 otwarte, nieblokujące Low. Bez commita/push. Następny krok: niezależny audyt 4B-A i odbiór właściciela. Ograniczenia: kontrolowany ArithmeticRange dla niereprezentowalnych dokładnych pośrednich wyników decimal; brak Value odrzucany strukturalnie; nie deklarujemy pełnych wyników częściowych obcych walut. Brak nowej nierozstrzygniętej decyzji biznesowej/architektonicznej. Nie jest to benchmark produkcyjny ani pełny audyt podatkowy.


## Poprawki po audycie 4B-A — 2026-12-04

Niezależny audyt nie zaakceptował 4B-A: 660 prób, 615 zgodnych, 45 rozbieżnych (44 nieuzasadnione ArithmeticRange — AUD-R02 Medium; 1 przedwczesne zaokrąglenie — AUD-R01 High). Zachowane kompletne artefakty wykorzystano do ponownej kontroli. Przyczyną było wymaganie decimal dla dokładnych wartości pośrednich oraz przybliżanie ułamka przed zaokrągleniem pieniędzy. Historyczny opis ograniczenia pośrednich decimal powyżej nie określa już aktualnego algorytmu.

Lokalne ułamki BigInteger zachowują dokładność mnożenia, trzech rodzajów rabatu, odejmowania, konwersji podstawy i sumowania. Podstawa pozycji/grupy oraz VAT nadal podlegają wymaganym Round2 AwayFromZero. Decimal powstaje dla zaokrąglonych kwot i dokładnego wymaganego LineDiscount, bez użycia tego decimal w dalszym obliczaniu podstawy. Zachowano kontrolę rzeczywistych przekroczeń wymaganych wyników, wyniki częściowe, null niekompletnych sum i blokadę zatwierdzenia.

Ponowiono 660/660 prób bez zmiany matematyki modelu, 0 rozbieżności, naprawiono implementacyjnie wszystkie 45 wcześniejszych przypadków. JSON: 118/118 (90 nowych). Dodano 16 przypadków rzeczywistego przekroczenia zakresu i 2 testy API/SQL/approve/replay/snapshot dla obu ustaleń. Jeden wcześniejszy test błędnej odmowy zmieniono na poprawne dokładne oczekiwania; niczego nie usunięto. Przyrost: 108 względem niezaakceptowanego 4832, 162 względem formalnego 4778; powtórzeń i prób audytowych nie doliczamy. Pełna końcowa regresja: 4940/4940 — .NET 4363/4363 (1057 Integration, 3306 pozostałych; 17,12 min), GUS offline 13/13, React 400/400, Playwright 164/164, 0 błędów i pominięć. Build rozwiązania i TypeScript/Vite poprawne. Końcowe hashe kodu/testów/wektorów zgodne; porównanie 1055 plików z audytem wykazało dokładnie 9 oczekiwanych zmian. Manifest 12 M / 3 N, staging pusty, brak usunięć. Poprawki gotowe do niezależnego audytu.

Artefakty poprawek: %TEMP%/xksef-4ba-fixes-tests/ (before-reference-report.json, reference-report.json, resolved-findings.json, vectors-report.json, targeted-verified.trx, regression-final.trx, final-verification-summary.json, frozen-hashes.json), logi %TEMP%/xksef-4ba-fixes-*.log. Szczegółowy raport algorytmu, scenariuszy, manifestu i testów: końcowy rozdział SalesInvoiceImplementationPlan.md.

JsonRequired dla Value rabatu pozostaje: Draft z wybranym rodzajem rabatu i pustą wartością nie ma obecnie reprezentacji. To kwestia do ponownej oceny przy formularzu React w 4C, a nie definitywnie zaakceptowane ograniczenie funkcjonalne.

AUD-R01/AUD-R02 oczekują niezależnej weryfikacji poprawek; nie są formalnie zamknięte, 4B-A nie jest formalnie zaakceptowany. Baseline formalny 4778, sales-v3-4ba, interpretacja historycznych snapshotów i gwarancje etapów 3/4A/C1/OPT1 bez zmian. OPT1-AUD-R01 otwarte nieblokujące. Bez zmian schematu, migracji, roboczej bazy, commita/push i rozpoczynania 4B-B/4B-C/4C.

## Formalne zamknięcie pakietu 4B-A — 2026-12-04

Właściciel projektu formalnie zaakceptował i zamknął **4B-A dnia 2026-12-04**, wraz z poprawkami AUD-R01 i AUD-R02 oraz wszystkimi rozstrzygniętymi ograniczeniami nieblokującymi. **AUD-R01 (High) i AUD-R02 (Medium) są zamknięte** po pozytywnym niezależnym audycie. Ten wpis zastępuje wcześniejsze statusy oczekiwania na audyt/odbiór; wcześniejsze daty, wyniki i decyzje pozostają historią.

Nowy formalny baseline: **4940/4940** — **.NET 4363/4363** (1057 Integration, 3306 pozostałych), **GUS offline 13/13**, **React 400/400**, **Playwright 164/164**; zero błędów i pominięć. Przyrost względem poprzedniego formalnego baseline **4778** wynosi **162 przypadki**. Dodatkowe porównania audytowe, kontrole API/SQL, celowane powtórzenie sześciu testów oraz ponowne pełne przebiegi nie zwiększają baseline.

Niezależna weryfikacja finansowa: **6217 pozytywnych porównań matematycznych**, bez rozbieżności, oraz **268 pozytywnych kontroli API/SQL**, w tym persystencja, zatwierdzenie, replay, snapshoty, RowVersion i rollback. Usunięcie obu ustaleń potwierdzono; odtworzono wszystkie 660 historycznych scenariuszy i potwierdzono poprawę wszystkich 45 wcześniejszych rozbieżności. Nie powtarzano tych dodatkowych analiz podczas domknięcia samej bramki regresyjnej.

**REAUD-M01 zamknięte.** W poprzednim ponownym audycie 4357/4363 testów .NET przeszło, a sześć przypadków WPF nie mogło odczytać systemowego schowka (CLIPBRD_E_CANT_OPEN); nie wykazano związku z implementacją finansową. W końcowej weryfikacji potwierdzono dostępność schowka przez WPF i niezależne OleGetClipboard w STA (HRESULT 0x00000000), celowane powtórzenie dokładnie tych sześciu przypadków **6/6**, a następnie pełną regresję **4940/4940**, z ponownym zaliczeniem wszystkich sześciu. Czas końcowego .NET: 17,21 min. Nie zmieniano kodu, testów, asercji, konfiguracji systemowej ani procesów użytkownika w celu uzyskania tego wyniku.

**REAUD-L01 rozstrzygnięte, nieblokujące:** świadomie zachowano oba wektory ze względu na ich odrębne znaczenie dokumentacyjne. Plik zawiera **118 wektorów obejmujących 117 unikalnych wejść**; liczba zarejestrowanych przypadków testowych nie oznacza liczby różnych scenariuszy matematycznych.

Pomiary dla **10 000 poprawnych pozycji**: **244–358 ms** oraz **171–178 MiB łącznych alokacji na obliczenie**. Łączne alokacje oznaczają sumę przydzielonej pamięci w trakcie próby, a nie jej jednoczesne zajęcie ani szczyt użycia. Są to lokalne pomiary Debug, nie gwarancja przepustowości ani SLA produkcyjnego. Alokacje BigInteger **nie blokują odbioru**; ich ponowna ocena pozostaje zadaniem przyszłych testów wydajnościowych i współbieżności.

Zachowano otwarte zagadnienia:

- **OPT1-AUD-R01:** otwarte, nieblokujące Low; ponowna analiza najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań.
- **JsonRequired / Value rabatu:** Draft z wybranym rodzajem rabatu i pustą wartością nie ma obecnie reprezentacji. Ponowna ocena przy projektowaniu formularza React w **4C**; nie uznaje się tego za definitywnie zaakceptowane ograniczenie funkcjonalne.
- **Wydajność BigInteger:** ponowna ocena alokacji i czasu podczas przyszłych testów wydajnościowych i współbieżności, bez dodatkowych optymalizacji w zamykanym pakiecie.

Zachowano sales-v3-4ba, historyczne interpretacje sales-v3/sales-v3-4a i niezmienność snapshotów. B2, skale i zakresy wejść, ExactDecimal, model SQL, izolacja tenantów, autoryzacja, idempotencja, atomowość, RowVersion, rollback, ochrona do COMMIT, numeracja i mechanizmy C1/OPT1 pozostają bez zmian. Dodatni rabat globalny oraz waluta obca nadal mają granice Pending4B; nie uznano odłożonych funkcji za zrealizowane. Odbiór kodu nie oznacza wdrożenia ani migracji roboczej bazy; roboczej bazy nie otwierano i nie zmieniano.

**Dokładny punkt wznowienia: pakiet 4B-B, nierozpoczęty.** Jego analizy, projektowania i implementacji nie rozpoczęto. 4B-C i 4C również pozostają nierozpoczęte. Rozpoczęcie dalszej pracy wymaga osobnego zlecenia.

## Odłożenie rabatów globalnych i pakietu 4B-B — decyzja właściciela 2026-12-04

**Status 4B-B: ODŁOŻONY (Deferred)** po zatrzymaniu na etapie matematycznym, przed integracją produkcyjną. Pakiet nie jest zaimplementowany, formalnie zaakceptowany ani anulowany. Nie kontynuujemy alokacji, badania wykonalności ani wyznaczania najbliższych osiągalnych rabatów. Ten wpis jest nadrzędny wobec wcześniejszych planów realizacji 4B-B i punktów wznowienia wskazujących ten pakiet.

W aktualnie realizowanej wersji użytkownik może stosować rabaty pozycyjne: procentowy, kwotowy na pozycję i kwotowy na jednostkę, zgodnie z zaakceptowanym 4B-A. Nie udostępniamy stosowania rabatów globalnych. Zachowujemy cztery metody VAT dokumentu, niezależny PriceBasis, dokładną arytmetykę i B2. Dotychczasowe wymagania rabatów globalnych są materiałem przyszłościowym, a nie warunkiem odbioru aktualnej wersji.

Pozostają encje i właściwości, DTO, kolumny SQL, persystencja, pola wynikowe, wersje algorytmów i historyczne snapshoty przygotowane dla rabatów globalnych. Nie wykonujemy migracji ani usuwania danych. Dodatni rabat globalny przekazany bezpośrednio przez API pozostaje zachowany w Draft, otrzymuje GlobalDiscountPending4B (albo istniejący kod błędu niepoprawnego rabatu), CalculationComplete=false i końcowe sumy null. Wyniki sprzed rabatu są jawnie oznaczone ResultsBeforeGlobalDiscount; nie oznaczają zastosowania rabatu. Zatwierdzenie musi być odrzucone. Nie ignorujemy żądania, nie zerujemy go automatycznie i nie przepisujemy historii. Istniejący kod Pending4B pozostaje technicznym identyfikatorem blokady; nie stanowi obietnicy realizacji w najbliższym pakiecie. Nie ma potrzeby zmiany kodu produkcyjnego.

**Archiwum 4B-B do ewentualnego ponownego rozpatrzenia:**

- 4B-B.1: zaakceptowano rabat ekonomiczny, procent od wartości dokumentu po rabatach pozycyjnych, wyzerowanie netto/VAT/brutto przy 100%, B2, największe reszty i remisy według kolejności; rozdzielenie alokacji nominalnej od efektu ekonomicznego.
- 4B-B.2: zaakceptowano jawną propozycję rabatu kwotowego także dla żądania procentowego, obie jednakowo bliskie propozycje, brak automatycznej zmiany żądania, zapis Draft, blokadę zatwierdzenia oraz kontrolę aktualności i wersji przy zastosowaniu propozycji.
- 4B-B.3: zachowujemy odniesienie wskazane przez właściciela. Odrębna treść tej decyzji nie występuje w bieżącym repozytorium ani dostępnych zleceniach; nie odtwarzano jej z domysłów. Zachowany raport matematyczny obejmuje problem jednostki/precyzji alokacji i roli największych reszt.

Zachowujemy kontrprzykłady z raportu matematycznego: dla PerLineGross, ceny brutto 0.03 i VAT 23% groszowe odjęcia od dokładnej podstawy netto 1/41 nie pozwalają wyzerować pozycji przy 100%; dla PerLineNet i cen brutto 0.01/0.04/0.04 zwiększenie nominalnego rabatu 0.03 do 0.04 zmniejsza efekt ekonomiczny 0.05 do 0.04. Nie są to defekty zaakceptowanego 4B-A. Artefakt: %TEMP%/xksef-4bb-mathematical-review-fc274c77/exact-counterexamples.json. Analizy i decyzje 4B-B.1–4B-B.3 stanowią archiwum, mogą zostać ponownie ocenione i nie są niezmiennymi wymaganiami przyszłej implementacji. Archiwalne warianty z raportu: A — dokładne proporcjonalne pomniejszenia podstaw i największe reszty dla raportowanych kwot; B — największe reszty sterujące rzeczywistymi odjęciami z dopuszczeniem alokacji podgroszowych oraz potrzebą ustalenia ich dziedziny i reprezentacji. Żaden wariant nie został wdrożony ani wybrany w tym zadaniu. Nie prowadzimy dalszych prac nad tym problemem w obecnym zakresie.

**Następny punkt wznowienia: pakiet 4B-C, nierozpoczęty.** Obejmuje waluty/VAT PLN, konwersję typu ceny, docelowe wersjonowanie oraz integrację pozostałego kalkulatora. Może być realizowany niezależnie od 4B-B: operuje na pozycjach po rabatach pozycyjnych, przy braku dodatniego rabatu globalnego; zachowuje blokadę nieobsługiwanych żądań globalnych. Usunięcie VatPlnPending4B w przyszłym 4B-C nie może usuwać GlobalDiscountPending4B. Nie wymaga solvera, propozycji ani alokatora rabatu globalnego. Analizy szczegółowej i implementacji 4B-C jeszcze nie rozpoczęto.

**4C i dalszy formularz React:** bez możliwości wprowadzania lub stosowania rabatu globalnego, bez jego propozycji i akceptacji. Zachować odczyt danych historycznych; istniejącego Draft z dodatnim rabatem globalnym nie wolno po cichu wyczyścić ani zatwierdzić. Sposób prezentacji blokady oraz ewentualnego jawnego usunięcia nieobsługiwanego żądania zostanie dopracowany w 4C; nie dodajemy edytora rabatu globalnego. Ukończenie 4B-B nie jest zależnością ani kryterium odbioru 4B-C, 4C ani podstawowego formularza; pozostają ich rzeczywiste zależności od kontraktów, pozostałych obliczeń i bezpieczeństwa. Testy alokacji/niewykonalności globalnej są odłożone, testy odrzucania nieobsługiwanych żądań pozostają obowiązkowe.

4B-A pozostaje formalnie zamknięty. Baseline **4940/4940** jest niezmieniony. OPT1-AUD-R01 pozostaje otwarte i nieblokujące. JsonRequired dla pustej wartości rabatu podlega ponownej ocenie w 4C; nie jest to definitywnie zaakceptowane ograniczenie funkcjonalne. Ponowna ocena alokacji pamięci i wydajności BigInteger pozostaje do przyszłych testów wydajnościowych i współbieżności.

## 4B-C — implementacja i punkt wznowienia (2026-12-05)

Właściciel 2026-12-04 zaakceptował cały plan i warianty A: konwersja ceny zachowująca wartości ekonomiczne albo jawna odmowa bez mutacji, oraz wyłącznie waluty dwumiejscowe bez rozszerzenia SQL. Implementacja sales-v4: odrębne grupowe VAT PLN z dokładnego netto po rabatach, Rate/QuotedUnits, zaokrąglenie podstawy grupy przed VAT; brak alokacji na pozycje, cztery metody VAT i PriceBasis zachowane. PLN i 118 wektorów (117 unikalnych wejść) 4B-A pozostają niezmienione.

Konwersja POST /api/sales-invoices/convert-price jest czystym podglądem danych wejściowych, wymaga członkostwa tenanta i SalesInvoicesEditDraft, sprawdza prawo przed i po obliczeniach. Nie zapisuje faktury, historii ani operacji. Brak reprezentacji jednej próby nie oznacza odmowy: przeszukiwany jest pełny przedział cen, warianty rabatu i dokładna reprezentowalność LineDiscount. Późniejsze zastosowanie wyniku odbywa się przez istniejący zapis Draft z RowVersion.

Brak kursu/zakres VAT PLN nie usuwa poprawnych kwot handlowych. Zagraniczny VAT PLN pozycji jest null; podatek PLN jest wynikiem grupy. SQL bez zmian: grupy bez kompletnego VAT PLN nie są utrwalane ani zwracane jako kompletne, po uzupełnieniu kursu są odtwarzane. Snapshoty historyczne zachowują swoje wersje i nie są przeliczane na odczycie.

Oficjalne XSD FA(3) pobrano z CRD, zweryfikowano również broszurę MF z 2026-03-04 i listę ISO SIX. Kwoty 18/2, ceny 22/8; wejściowy kurs zachowuje 12 miejsc, bez cichej redukcji do eksportowego TIlosci (22/6). Eksporter XML i pełna walidacja jego ograniczeń pozostają osobnym etapem. Szczegóły źródeł, sumy kontrolnej i wyników w końcowym rozdziale planu.

Formalny baseline nadal 4940/4940, pakiet 4B-C bez formalnego odbioru. 4B-B Deferred; dodatnie rabaty globalne zachowują blokadę i dane Draft. Otwarte OPT1-AUD-R01, ponowna ocena pustego rabatu JsonRequired w 4C i przyszła ocena wydajności/współbieżności BigInteger pozostają bez rozszerzenia zakresu. Punkt wznowienia: niezależny audyt 4B-C; nie rozpoczynać 4C.

Końcowa weryfikacja 4B-C: **5223/5223** (.NET 4646, GUS offline 13, React 400, Playwright 164), 0 błędów/pominięć. Celowane 274/274 i 22/22; niezależne wektory i próby bez rozbieżności. 1044 pliki manifestu SHA-256 niezmienione w pełnej regresji. Stan końcowy 19 M / 6 N, staging pusty, HEAD/lokalny i zdalny master nadal a0b58d984c30f64b217a97dea978e7a85d8c2057. Bez commita/push i roboczej bazy. **Gotowy do niezależnego audytu, nie jest formalnie zaakceptowany; baseline nadal 4940/4940.**

## Formalny odbiór 4B-C — 2026-12-05

Właściciel formalnie zaakceptował i zamknął cały 4B-C wraz z niezależnym audytem bez błędów blokujących. Obowiązuje sales-v4. Nowy formalny baseline **5223/5223**: .NET **4646/4646**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć; **+283** względem 4940. Niezależne **100 160 asercji kontrolnych** nie zwiększa baseline. Wyniki audytu: 6000 przypadków finansowych, 3600 ocen wykonalności, 960 przypadków dużych LineDiscount, 512 pełnych przeglądów małych przestrzeni, 112 granicznych kombinacji, 118/118 wektorów 4B-A (117 unikalnych wejść), kontrole walut, HTTP, snapshotów i modelu EF bez rozbieżności względem rozstrzygniętych wymagań. Szczegółowy trwały zapis odbioru i manifest 25 plików: końcowy rozdział planu implementacji.

**4BC-AUD-R01: informacyjne, rozstrzygnięte i zamknięte.** Konwersja chroni kwoty po rabacie i obecną regułę 8 miejsc rabatu jednostkowego; właściciel nie wymaga osobnego zachowania porównywalnej ceny przed rabatem i kwoty rabatu całej pozycji. Obecna implementacja pozostaje bez zmian.

**4BC-AUD-R02: Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** W 4C należy ocenić dostępność częściowych handlowych podsumowań VAT przy braku kursu. Obecnie TaxSummaries agregatu/DTO zawiera tylko grupy z kompletnym VAT PLN, a poprawne handlowe sumy nagłówka i pozycje pozostają dostępne. **Frontend nie może odtwarzać podsumowań B2 przez sumowanie zaokrąglonych pozycji.**

Zachowane pomiary konwersji 10 000 pozycji: lokalny rozgrzany Debug 609–615 ms, około 403 MiB **łącznych alokacji**; zimny proces 1166 ms, 416,64 MiB łącznych alokacji i około 64,44 MiB **szczytowego working set procesu** (około 19,96 MiB sterty po próbie). Alokacje nie są jednoczesnym zajęciem pamięci. To nie jest produkcyjne SLA ani test współbieżności.

4B-B pozostaje **Deferred**; nie projektujemy rabatów globalnych. Otwarte pozostają **OPT1-AUD-R01**, **JsonRequired do oceny w 4C**, **4BC-AUD-R02 do oceny w 4C** i **przyszłe testy wydajności oraz współbieżności BigInteger**. Przy zamknięciu potwierdzono zgodność 1061 plików z audytem; zmieniono tylko trzy dokumenty formalnego odbioru, bez powtarzania regresji, zmian zaakceptowanego kodu/testów i migracji SQL.

**Następny punkt wznowienia: analiza pakietu 4C — kalkulator i formularz faktury sprzedaży w React. Analiza i implementacja 4C pozostają nierozpoczęte.**
