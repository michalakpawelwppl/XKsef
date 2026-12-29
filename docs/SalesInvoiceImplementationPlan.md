> **Formalny odbiór planu etapu 7 i zamknięcie 7.0 — decyzja właściciela 2026-12-29:** analiza, plan 7.0–7J i kontrakty techniczne zaakceptowane po pozytywnym niezależnym reaudycie. **18/18 decyzji D01–D10/U01–U07/GUS-01 potwierdzonych; 7.0 formalnie zamknięte; S7-PLAN-AUD-R01/R02/R03 formalnie zamknięte wyłącznie dokumentacyjnie**, z historyczną severity Medium/Medium/Low. Reaudyt: **0 nowych Critical/High/Medium/Low**. **Baseline 6507/6507 bez zmian (+0 do etapu 6)**, bez nowego wykonania testów. Pięć Low nadal otwartych: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**; 4B-B Deferred; WPF poza rozwojem i obowiązkową regresją. Integralność ośmiu dokumentów 8/8 potwierdzona, bez ich redakcji. **Cały etap 7 nieodebrany, implementacja nierozpoczęta; 7A wymaga odrębnego polecenia.** Właściciel zlecił jeden commit dokumentacji i zwykły push. Bez zmian kodu/testów/konfiguracji/migracji, buildów/regresji, operacji bazowych i live KSeF/GUS. Po publikacji oczekiwanie na właściciela, bez rozpoczynania 7A. [Formalny odbiór](Stage7PlanAcceptance20261229.md). Wcześniejsze sprzeczne statusy są historią wyłącznie w zakresie zastąpionym tą decyzją.

> **Formalny odbiór 6E i zamknięcie etapu 6 — decyzja właściciela 2026-12-28:** **6A–6E oraz cały etap 6 zaakceptowane i zamknięte** po przyjęciu warunkowo pozytywnego niezależnego reaudytu E9, ryzyk i ograniczeń. **Nowy formalny baseline 6507/6507: +35 do 6472/6472 (6D), +747 do 5760/5760 (etap 5)**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4794, GUS offline 13, React 1223, standardowy Playwright 409 (jeden pełny przebieg, retries=0), rzeczywiste React–API–SQL 68. **S6E-AUD-R01, REM-O01 / S6D-REAUD-R01 i E8-UI-O02 formalnie zamknięte.** Pięć **otwartych Low**, z jawną akceptacją ryzyka bez zmiany klasyfikacji: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**. Pierwsze Playwright **402/409**, dodatkowe E9 **26/38**, cztery testy indeksu i historyczne próby zachowane poza baseline; późniejsze 409/409 nie zamyka niewyjaśnionych opóźnień. Dwa odtworzone cykle SQL poprawione, kontrolowany 409 writera uzasadniony i atomowy; luki wyniku dwóch historycznych operacji oraz końcowej kontroli czterech dokumentów/replay pozostają. Przed odbiorem zgodność źródeł **1289/1289**, historii **6946/6946**, archiwum **1325/1325** i czterech manifestów potwierdzona; bez ponawiania regresji i edycji kodu/testów. Dowody lokalne zachowane; **zewnętrznej kopii nie wykonano**, surowych artefaktów nie ma w czystym klonie. **4B-B Deferred; WPF wycofane z rozwoju i obowiązkowej regresji**, problemy zachowane. Jeden commit i zwykły push jawnie zlecone przez właściciela. Bez operacji bazy roboczej/live KSeF/GUS. **Punkt zatrzymania: po publikacji oczekiwanie na decyzję właściciela, bez analizy ani planu kolejnego etapu.** [Raport odbioru](Stage6EAcceptance20261228.md), [aktualny rejestr ustaleń](OpenFindings.md). **Wszystkie wcześniejsze sprzeczne statusy poniżej są historią zastąpioną tą decyzją wyłącznie w zakresie bieżącego statusu.**

# xKsef — plan implementacji faktur sprzedaży

> Aktualny stan (2026-12-13): Etap 5 (5A–5D) formalnie zaakceptowany i zamknięty przez właściciela 2026-12-13, wraz ze wszystkimi poprawkami i reaudytami. Formalny baseline **5760/5760** bez WPF: .NET 4539, GUS offline 13, React 908, Playwright 296 + 4 API/SQL; 0 błędów i pominięć. 23 zastosowane migracje; katalog central-technical-2026-12-13, sequence 2, 14 VAT / 7 podstaw / 307 walut. Interpretacja prawa podatkowego ostatecznie wycofana; WPF definitywnie poza rozwojem i obowiązkową regresją, kod/testy zachowane, problemy nienaprawione. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące w dotychczasowym zakresie. Następny punkt wznowienia: osobno zlecona analiza etapu 6 „Kartoteka produktów i usług”, następnie plan/decyzje przed implementacją; ani analizy, ani implementacji etapu 6 nie rozpoczęto.

> **5A po realizacji L1–L3 — 2026-12-12:** właściciel formalnie zaakceptował L1 (wariant C), L2 i L3; wymagania w §29 specyfikacji. Pełny zakres weryfikacji od 2026-01-01 + ogłoszone zmiany przyszłe i istotne wcześniejsze przepisy, bez pełnej rekonstrukcji historii od 2004. Zachowano wszystkie 14 kodów, dane historyczne i wcześniejsze decyzje A1–B4. Uzupełniono macierz, dane, cztery wyniki interpretacji oraz dowody powiązane z wydaniem. [Bieżący raport i kryteria](ReferenceData5A.md). **5A zaimplementowany i zweryfikowany, gotowy do niezależnego audytu; nie jest formalnie odebrany.** 5B–5D nierozpoczęte. Baseline 5739/5745, wyjątek WPF i odłożone ustalenia bez zmian. Poniższe wcześniejsze statusy są historią.


> **Etap 5 — aktualizacja planistyczna 2026-12-12.** Właściciel zaakceptował A1–A3 i B1–B4 ([specyfikacja §28](SalesInvoiceFunctionalSpecification.md#stage5-owner-decisions)). Szczegółowy plan 5A–5D w [końcowym rozdziale](#stage5-detailed-plan) jest propozycją techniczną do akceptacji. Implementacji nie rozpoczęto, etapu 5 nie odebrano. Następny krok: akceptacja planu i osobne zlecenie 5A. Etap 4 zamknięty; baseline 5739/5745 i jego wyjątek WPF bez zmian. Historyczne punkty wznowienia poniżej nie opisują bieżącego zadania.

> **Formalny odbiór 4C i zamknięcie etapu 4 — 2026-12-12.** Właściciel zaakceptował 4C, późniejsze UX oraz rozwiązane 4C-AUD-R01–R04. Baseline odbiorowy **5739/5745**, 6 błędów schowka WPF objętych wyłącznie zaakceptowanym wyjątkiem, 0 pominięć; nie jest to całkowicie zielona regresja. 4C-REAUD-R01 otwarte Low do wznowienia 4B-B (Deferred); OPT1-AUD-R01 otwarte nieblokujące. Rozwój WPF tymczasowo wstrzymany, priorytet React i backend. Następny krok: analiza nierozpoczętego etapu 5 „Centralne słowniki VAT i walut”; bez rozpoczynania go w odbiorze. Pełne rozstrzygnięcia w końcowym rozdziale SalesInvoiceImplementationPlan.md. Wcześniejsze sprzeczne statusy poniżej są historią.

> **4C — zaimplementowany i zweryfikowany, 2026-12-05:** decyzja 4C.1 (wariant A) zrealizowana jako jeden pakiet kalkulatora React i ręcznego formularza podstawowego Draft przed etapami 5–6; uzupełnienia pozostają w etapie 7. Weryfikacja 5601/5601 (4657 .NET, 13 GUS offline, 743 React, 188 Playwright), bez błędów i pominięć. Gotowy do niezależnego audytu i odbioru wizualnego, bez formalnej akceptacji. Formalny baseline 5223/5223 bez zmian. 4B-B Deferred; etapy 5–7 nierozpoczęte. Szczegóły w końcowym rozdziale planu. Starsze wskazania nierozpoczętego 4C opisują historię.

> **Formalne zamknięcie 4B-C — 2026-12-05:** właściciel formalnie zaakceptował i zamknął kompletny pakiet wraz z niezależnym audytem bez błędów blokujących. Obowiązuje `sales-v4`. Nowy formalny baseline: **5223/5223** (.NET 4646, GUS offline 13, React 400, Playwright 164), **+283** względem 4940, zero błędów i pominięć. **4BC-AUD-R01 informacyjne, rozstrzygnięte i zamknięte; 4BC-AUD-R02 Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** 4B-B pozostaje **Deferred**. **Następny punkt wznowienia: analiza 4C — kalkulator i formularz faktury sprzedaży w React; nierozpoczęta.** Wcześniejsze zapisy o oczekiwaniu na audyt/odbiór i baseline 4940 opisują historię. Szczegóły odbioru na końcu dokumentu.

> **Historyczny stan implementacji 4B-C przed odbiorem — 2026-12-05:** plan oraz decyzje 4B-C.1/4B-C.2 zaakceptowane 2026-12-04. Implementacja `sales-v4` przeszła pełną regresję **5223/5223** i jest gotowa do niezależnego audytu, bez formalnego odbioru. Baseline nadal **4940/4940**, 4B-B **Deferred**, 4C nierozpoczęty. Raport realizacji na końcu dokumentu; wcześniejsze punkty wznowienia opisują historię.

> **Stan po odłożeniu 4B-B — 2026-12-04 (historyczny):** decyzją właściciela rabaty globalne oraz 4B-B są **ODŁOŻONE (Deferred)**. 4B-A pozostaje formalnie zamknięty, baseline **4940/4940**, B2 i sales-v3-4ba bez zmian. Następny punkt wznowienia: **4B-C, nierozpoczęty**. Formularz React w 4C nie udostępnia rabatów globalnych. Szczegóły i archiwum analizy 4B-B na końcu dokumentu.

> **Formalne zamknięcie 4B-A — 2026-12-04:** właściciel formalnie zaakceptował i zamknął pakiet, wraz z poprawkami AUD-R01/AUD-R02 i rozstrzygniętymi ograniczeniami nieblokującymi. REAUD-M01 zamknięte po pełnej regresji **4940/4940**, bez błędów i pominięć. Nowy formalny baseline: **4940**. Obowiązuje B2 i sales-v3-4ba. Historyczny punkt wznowienia po odbiorze: 4B-B; aktualnie pakiet odłożony po etapie matematycznym, a następny jest 4B-C. Wcześniejsze statusy oczekiwania na odbiór oraz baseline 4778 opisują historię.

> **Aktualizacja wymagań 4A:** obowiązuje nadrzędna decyzja B2 opisana na końcu dokumentu: wspólna metoda VAT dokumentu, bez alokacji różnic na pozycje. 4A formalnie zaakceptowany i zamknięty 2026-12-04. Historyczny baseline odbioru 4A: 4778/4778; bieżący formalny baseline 4940/4940 i punkt wznowienia podano powyżej. Szczegóły odbioru na końcu dokumentu.

> **Historyczne formalne zamknięcie etapu 3 i 3F — 2026-12-03.** Właściciel zaakceptował cały etap 3, kompletność wymagań §6 oraz wszystkie pakiety 3A–3F i OPT1. Baseline: **4739/4739** (.NET 4162/4162, GUS offline 13/13, React 400/400, Playwright 164/164), zero błędów i pominięć. Historyczne baseline, daty i odbiory zachowano; niezależne audytowe 64/64 nie zwiększa baseline. Szczegóły: §16 planu. Dawne zapisy o nierozpoczętym lub nieodebranym etapie 3/3F opisują historię, nie stan aktualny.
>
> **Historyczny punkt wznowienia po zamknięciu etapu 3: etap 4 — pełny kalkulator i walidacja.** Pierwsze zadanie: rozliczenie istniejącego kalkulatora i walidatorów względem wymagań etapu 4 oraz przygotowanie referencyjnych przypadków obliczeniowych, szczególnie mieszanych metod VAT i dokładnej alokacji rabatu. Zadania nie rozpoczęto.
>
> Odbiór kodu nie oznacza wdrożenia: migracje 3D/3E na roboczej bazie pozostają niewykonane. Otwarte, nieblokujące OPT1-AUD-R01 (Low) wymaga ponownej analizy najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. Zaakceptowane ograniczenia C1/OPT1, R03 i obserwacja schowka WPF pozostają w mocy.
## Historyczne wpisy odbiorowe i kontekst planu


> **Formalne zamknięcie 3F-C1 — 2026-12-03.** Właściciel zaakceptował i zamknął pakiet, C1.1–C1.6, A01/A02 oraz R01–R04. Poniższe wcześniejsze zapisy o oczekiwaniu na odbiór i niezamkniętym pakiecie pozostają historią sprzed tej decyzji.
>
> Nowy formalny baseline: **4555/4555** (.NET 3978, GUS offline 13, React 400, Playwright 164), 0 błędów/pominięć; macierz MARS/RCSI 112/112 jest zawarta w tych wynikach. Przyrost +234 względem historycznego formalnego 4321 i +92 względem implementacji C1 4463. Diagnostyka R05 potwierdziła TRX i logi, bez kolejnej pełnej regresji i bez doliczania pomiarów.
>
> Pierwotny niezależny audyt: 0 Critical/High/Medium, 2 Low, obsłużone w R01/R02. R03/R04 to dodatkowe zadania testowe. Właściciel zaakceptował ograniczenie R03: brak deterministycznego anulowania dokładnie wewnątrz natywnego APPLOCK_MODE; pozostałe scenariusze przeszły, mapowanie wyjątków w tym oknie potwierdzono analizą kodu. Ograniczenie nie blokuje odbioru; nie planujemy teraz dodatkowej instrumentacji wyłącznie w tym celu.
>
> **R05 pozostaje nienaprawione — wariant B zaakceptowany.** To osobne ustalenie Medium dotyczące współbieżności/wydajności, niezależne od klasyfikacji pierwotnego audytu. Nie blokuje zamknięcia C1. Następny, jeszcze nierozpoczęty zakres: **„Osobny pakiet optymalizacji współbieżności persystencji faktur sprzedaży – rozwiązanie ustalenia 3F-C1-R05”**. Bezpośrednio po zamknięciu C1 ma nastąpić analiza i akceptacja projektu technicznego tego pakietu, następnie realizacja z osobnym commitem. Nie rozpoczynamy innych funkcjonalności przed jego rozstrzygnięciem. Kierunki analizy nie są zaakceptowanym rozwiązaniem implementacyjnym.


**Historyczny stan 3F przed odbiorem C1 (03.12.2026):** 3F-A i 3F-B formalnie zaakceptowane przez właściciela. Decyzje C1.1–C1.6 są zaakceptowane; **3F-C1 zaimplementowany i zweryfikowany, oczekuje na przegląd i formalną akceptację implementacji**. HEAD wejściowy i końcowy `568b834fe29572d1840060ead216ea396f3df06a`, master, zgodny z lokalnym origin/master; bez commita/push. Historyczny baseline 4321/4321 pozostaje odrębny od końcowego wyniku C1: 4463/4463. Poniższe zapisy o nierozpoczętym 3F dokumentują wcześniejszy etap. Bieżący raport: §14; protokół: [C1_AUTHORIZATION_MAINTENANCE.md](C1_AUTHORIZATION_MAINTENANCE.md).

Formalne zamknięcie pakietu 3E: **2026-12-01 — zakończony i ostatecznie zaakceptowany przez użytkownika**, wraz ze wszystkimi poprawkami 3E-A01–3E-A05. Baza prac: master, acf02b148160fc505a820da964b0d54b99a0edda; przed zamknięciem lokalny HEAD, origin/master i zdalny master zgodne. Specyfikacja 2.2 bez zmian. Kolejny punkt wznowienia: **pakiet 3F, jeszcze nierozpoczęty**, po osobnym zleceniu. Odbiór 3E nie stanowi zgody na migrację lub uruchomienie aplikacji na roboczej bazie 3C. Szczegóły zamknięcia: §13.

## 1. Obowiązywanie planu

Źródłem wymagań jest [specyfikacja funkcjonalna wersja 2.2](SalesInvoiceFunctionalSpecification.md): zachowuje wymagania v2.0, 24 decyzje etapu 2 (§26) i dodaje 71 decyzji projektowych etapu 3 (§27). W zmienionych kwestiach pierwszeństwo mają decyzje etapu 3, następnie etapu 2, a w pozostałym zakresie sekcje 20–24 przed starszymi zapisami. Plan utrwala zaakceptowaną kolejność realizacji; nie zmienia wymagań, nie jest zgodą na zmianę architektury ani potwierdzeniem zgodności prawnej/FA(3).

Stan istniejącej implementacji opisuje [XKSEF_CONTEXT.md](XKSEF_CONTEXT.md). Zakończenie wcześniejszego backendowego etapu nie oznacza ukończenia odpowiedniego etapu v2.2. Standardowe faktury mają pierwszeństwo przed marżą, korektami, zaliczkami i rozliczeniowymi.

Statusy: **zakończony** — zakres odebrany; **następny** — do rozpoczęcia po zleceniu użytkownika; **w toku** — rozpoczęto prace w podanym zakresie; **planowany** — zakres v2.2 nieukończony, nawet jeśli istnieją fundamenty; **odroczony** — przewidziany po standardowych fakturach. Zakończenie wymaga kryteriów i wyników weryfikacji, nie samej obecności kodu.

Każdy etap dostarcza osobno weryfikowalny rezultat i testy odpowiednie do zmiany. Szczegółowe decyzje techniczne i prawne rozstrzyga się przed rozpoczęciem właściwego etapu. Otwarte kwestie blokują zależną część, nie upoważniają do zgadywania. Etap 2 zakończył zapis 24 zaakceptowanych decyzji (commit 7f37443). Projektowanie techniczne etapu 3 zakończono: 71 decyzji w podetapach 3.1–3.9. Historycznie, przed odbiorem 3F, etap 3 był w toku: 3A zakomitowany w f8eb161, 3B zakomitowany w b5ac97e, 3C zaakceptowany w 8f75ffb, 3D zaakceptowany i zakomitowany w acf02b1, 3E zakończony i ostatecznie zaakceptowany 2026-12-01 wraz z poprawkami A01–A05; następny 3F pozostaje nierozpoczęty. Nie uzgadniać ponownie wybranych wariantów; otwarte pozostają szczegóły techniczne i bramki prawne wskazane w specyfikacji.

## 2. Zaakceptowane etapy

### 1. Uporządkowanie repozytorium i dokumentacji

- **Zakres:** aktualizacja kontekstu, ten plan, przegląd specyfikacji i audytu transportu, kontrola aktualności i danych poufnych. Zachowanie istniejących plików i historii Git.
- **Zależności:** potwierdzenie gałęzi, HEAD i początkowego statusu.
- **Kryteria zakończenia / weryfikacja:** dokumentacja zgodna z kodem i aktualną specyfikacją, wszystkie 17 etapów, poprawne odsyłacze, przegląd sekretów i `git diff --check`; lista plików rekomendowanych do commita. Audyt zachowany jako materiał historyczny z pierwszeństwem specyfikacji. Dokumentacja etapu 1 zakomitowana; przesłanie do GitHub potwierdził użytkownik. W tym zadaniu brak commit/push.
- **Status:** zakończony — dokumentacja etapu 1 w commicie ac44532, bazowy przebieg 2502 testów zaliczony wcześniej.

### 2. Rozstrzygnięcie pozostałych decyzji technicznych

- **Zakres:** zapis zaakceptowanych decyzji o kalkulatorze/walidacji, modelu, identyfikatorach, snapshotach, uprawnieniach, ostrzeżeniach, poświadczeniach i procesach; przypisanie otwartych bramek do etapów. Wyjaśnienie pierwszeństwa specyfikacji 2.1 wobec starszych audytów.
- **Zależności:** etap 1, analiza kodu i lokalne materiały FA(3).
- **Kryteria zakończenia / weryfikacja:** wszystkie decyzje 2.1–2.24 zapisane w specyfikacji i przypisane etapom; 2.18 jednoznacznie wariant B. Otwarte kwestie przypisane etapom, bez udawania ich rozwiązania. Kontrola numeracji, odsyłaczy i diffu; aktualizacja wymagań wyłącznie według zaakceptowanych decyzji.
- **Status:** zakończony — wszystkie 24 decyzje utrwalone w specyfikacji 2.1 i przypisane etapom w commicie 7f37443; nadal obowiązują z uzupełnieniami wersji 2.2.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).

### 3. Dostosowanie modelu domenowego, statusów i kontraktów

- **Zakres:** niezależne DocumentStatus, nullable KsefStatus/InvoiceIssueMode i IsKsefRequired; wejścia pozycji dla metody VAT/rabatu jednostkowego, kontekst zatwierdzającego, snapshoty i rozdział danych publicznych/wewnętrznych. Przygotowanie numeracji dla numeru bez KSeF i przejść po odrzuceniu. Migracje według wariantu B (2.1), selektywna kompatybilność zachowywanych danych i snapshotów bez niejawnego przeliczania historii. Wykonanie procesów trybów w etapach 12–15.
- **Zależności:** etapy 1–2; analiza użyć enumów, DTO i zatwierdzeń.
- **Kryteria zakończenia / testy:** dozwolone/zabronione przejścia, round-trip API/SQL/snapshotów, zachowywane stare payloady według 2.1/2.11, tenanty i wersje. Brak obowiązku obsługi usuniętych danych testowych i uniwersalnego silnika wersji JSON. Nieczynne procesy nie są prezentowane jako dostępne; zachowana zgodność importu i odczytu.
- **Status:** zakończony — cały etap 3 wraz z 3F formalnie zaakceptowany 2026-12-03; wymagania §6 zrealizowane, pakiety 3A–3F i OPT1 odebrane. Baseline 4739/4739; historia odbiorów w §8–§16. Migracje 3D/3E nadal niewykonane na roboczej bazie 3C; formalny odbiór kodu nie oznacza wdrożenia.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Wdrożyć kombinacje/przejścia nullable KsefStatus i InvoiceIssueMode oraz IsKsefRequired według decyzji 3.1.1–3.1.15; nowy Draft ma oba nullable pola null. Fundamenty OperationId, pełnego GET/PUT i prostych DTO list. Walidacja GUID z React, własności i unikalności, bez zmiany ID w autosave. Niezależne uprawnienia z oceną TenantPermissionService, rolami i nadpisaniami Inherit/Allow/Deny według 3.4; bez wcześniejszych grup operacji i bez pełnego UI administracji. Wariant migracji B: nowe migracje i zachowanie historii; analiza zależności/kopia/potwierdzenie zakresu przed usunięciem wyłącznie testowych własnych faktur i dzieci. Ewentualne usunięcie przez migrację EF Core (3.7.8), bez odrębnego skryptu SQL; w 3A żadnych operacji danych. Zachować pozostałe dane/realne numery, analizować liczniki. Testować integralność, tenanty, retry/restart OperationId, inny payload i zakazane przejścia; procesy wysyłki nadal później.

### 4. Kalkulator faktur v2.0 i walidacja

- **Zakres:** jedna z czterech metod VAT wspólna dla dokumentu, niezależny typ ceny per pozycja (B2), trzy typy rabatu pozycji (rabat globalny odłożony poza aktualny zakres), dokładna arytmetyka i zmiany typu ceny. Sumacyjne podsumowania bez alokowania różnic na pozycje; kwota do zapłaty z podsumowania. Osobny VAT PLN od podstaw grup według §21, skale i reguły walut po weryfikacji ograniczeń. Rozdział integralności Draft i walidacji zatwierdzania/wystawiania; błędny rabat pozostaje w projekcie. Wersjonowanie algorytmu i wyników.
- **Zależności:** etap 3, wcześniejsze rozstrzygnięcia obliczeniowe. Czysty kalkulator testować na jawnych danych referencyjnych i kursach wejściowych; dostawcy słowników/kursów z etapów 5/8 nie blokują jego testów.
- **Kryteria zakończenia / testy:** przykłady referencyjne wszystkich czterech metod dokumentu, mieszane typy cen i stawki, kolejność pozycji, 100%/nadmierny rabat, granice decimal, waluty i VAT PLN, zero/null i Draft. Backend autorytatywny, bez ukrytych korekt; odczyt historii nie przelicza zatwierdzeń. Dopuszczalne różnice pozycji i podsumowania nie blokują zatwierdzenia (B2).
- **Status:** zakończony i formalnie zaakceptowany 2026-12-12 wraz z 4C, z udokumentowanymi wyjątkami. Baseline 5739/5745 (6 zaakceptowanych błędów WPF, 0 pominiętych). 4B-B Deferred; 4C-REAUD-R01 otwarte Low do jego wznowienia. Następna analiza: nierozpoczęty etap 5.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15).
- **Uzupełnienie odbioru i testów:** Zachować wersję algorytmu i FinancialMath; bez zgodności starego kalkulatora dla usuwanych testowych danych i bez przeliczania historii wystawionych. Testy: poprawne pozycje zachowują wyniki, nieobliczalne null i CalculationComplete=false, bez końcowej sumy. Błędny/nierozdzielalny rabat globalny zachować, pozycje oznaczyć jako przed nim; blokada zatwierdzania. Historyczne wymaganie najbliższej kwoty przy niewykonalności globalnej jest odłożone z 4B-B i nie blokuje pozostałych pakietów. Wspólne JSON .NET/React, klasyfikacja ostrzeżeń, atomowy zapis wejścia/wyników; bez zaufania do wyników klienta.

### 5. Centralne słowniki VAT i walut

- **Zakres:** techniczny VAT z kodami FA(3) i snapshotami; najwyżej jedna opcjonalna podstawa zwolnienia na pozycji (różne na różnych pozycjach), słownik i tekst własny; centralne Currencies z ISO 4217 i minor units, bez rozszerzenia sales-v4 poza waluty dwumiejscowe. Dostępność/kolejność VAT, domyślność, reset i panele ustawień według zaakceptowanych A1–A3/B1–B4. Bez własnych stawek i tenantowej dostępności/kolejności walut.
- **Zależności:** etapy 3–4; weryfikacja technicznych kodów i limitów eksportu.
- **Kryteria zakończenia / testy:** kompletność technicznych danych, reset i dozwolone nadpisania, niezmienność snapshotów, integracja kalkulatora z metadanymi waluty. Testy DB/API bez zapytań zewnętrznych przy każdej operacji.
- **Status:** formalnie zaakceptowany i zamknięty przez właściciela 2026-12-13: 5A–5D, poprawki i reaudyt końcowy. Baseline 5760/5760 bez WPF. Zakres interpretacji prawa ostatecznie wycofany. Szczegóły w końcowym rejestrze odbioru.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11).

### 6. Kartoteka produktów i usług

- **Zakres:** produkty/usługi per tenant, dezaktywacja bez fizycznego usuwania, klasyfikacje i Annex15, cena netto/brutto per waluta, domyślne parametry, ProductId i snapshot. Wyszukiwanie i selektor wielokrotny, porównanie zmian i ręczne odświeżanie wybranych pól. Bez magazynu i konwersji cen.
- **Zależności:** etapy 3–5.
- **Kryteria zakończenia / testy:** tenanty, jedna cena na walutę, dezaktywacja, dokładność, API/SQL/snapshoty i niezależność historii od kartoteki. Selektory gotowe do formularza; ponowny ProductId umożliwia wymagany wybór bez zmiany parametrów istniejącej pozycji.
- **Status:** planowany — brak kartoteki i ProductId.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18).

### 7. Podstawowy formularz faktury w React

- **Zakres:** osobna trasa, układ i paski operacji, daty/seria/waluta, sprzedawca, nabywca z kartoteki/GUS lub jednorazowy, snapshoty i różnice. Edytowalny AG Grid Community bez sortowania/filtrowania pozycji, szczegóły, Tab/dodawanie/duplikowanie, walidacja i podsumowania. Dokładna arytmetyka, ręczny zapis/odczyt Draft. Rozbudowane sekcje i wystawianie dochodzą później.
- **Zależności:** etapy 3–6 i istniejące sesje/API, z wyłączeniem odłożonego 4B-B. Formularz nie udostępnia rabatu globalnego. Obecny DataTable list nie jest gotowym edytorem.
- **Kryteria zakończenia / testy:** komponenty i E2E podstawowej faktury PLN, niekompletny projekt, zachowanie danych przy błędzie, identyfikatory/aktywność, sumy zgodne z backendem, odrzucanie starych odpowiedzi tenanta. Minimalna ochrona niezapisanych zmian; pełny obieg z autosave/lease w etapie 9.
- **Status:** planowany — istnieją listy i komponenty, brak formularza.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** React generuje GUID faktury przy otwarciu i pozycji przy dodaniu bez rekordu DB; kopie mają nowe ID. Kalkulator frontendowy z kontrolowaną arytmetyką dziesiętną, preferowane decimal.js po weryfikacji, bez number w finansach, z ExactDecimal. Testy wspólnych JSON i nadrzędności backendu, sygnalizacji rozbieżności, częściowych wyników, rabatu przed akceptacją, OperationId tworzenia i UI niezależnych uprawnień.

### 8. Kursy walutowe, rachunki i płatności

- **Zakres:** wspólny cache pełnych zestawów NBP/ECB, historia/deduplikacja, kurs dokumentu/pozycji, pochodzenie i zatwierdzanie dat tabel, precyzja ECB, ręczne odstępstwa i atomowa zmiana waluty. Kartoteka rachunków z IBAN, domyślnością per waluta i snapshotami; raty oddzielone od wpłat, saldo, warunki kontrahenta i hierarchie domyślności. Druga waluta/kurs umowny niezależne od podatkowego, także dla rat i prezentacji według §21.
- **Zależności:** etapy 4–7; przed implementacją weryfikacja art. 31a, źródeł, dat i terminów. Oczekiwanie automatycznego wystawienia na przyszły kurs podłączane w etapie 14.
- **Kryteria zakończenia / testy:** kontrolowani dostawcy NBP/ECB, brak publikacji odróżniony od awarii, kurs krzyżowy i snapshoty, anulowanie zmiany waluty bez mutacji, sumy rat i rewalidacja bez zmiany wpłat. API/DB i E2E; PDF obu walut w etapie 11.
- **Status:** planowany — istnieją pojedyncze snapshoty kursów i podstawowe dane płatności.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** Testy częściowych wyników przy braku kursu i wyjątku przyszłego kursu; ostrzeżenia według kodów/parametrów. Kurs umowny niezależny od podatkowego, bez przejmowania zakazu obsługi rat z historycznego audytu.

### 9. Autosave, współbieżność, preferencje i kopiowanie

- **Zakres:** autosave Draft po pierwszym ręcznym zapisie i debounce; lease między kartami/użytkownikami plus niezależna kontrola wersji. Usuwanie wyłącznie dozwolonego Draft i dzieci; preferencje DB użytkownik–tenant wspólne dla modułów, kopiowanie standardowe/zaawansowane i ochrona nawigacji/zmiany tenanta. Rozszerzanie kopiowania przy kolejnych sekcjach.
- **Zależności:** etapy 3, 7–8; decyzje o czasach lease i domyślnych sekcjach kopii.
- **Kryteria zakończenia / testy:** utrata/wygaśnięcie lease, dwie karty, konflikt wersji, błąd zapisu, uprawnienia usunięcia, odtworzenie preferencji i reset. Kopia bez numerów/statusów/wpłat/historii, ponowne ustalenie wymaganych danych, źródło niezmienne.
- **Status:** planowany — istnieje optimistic concurrency, brak pozostałego obiegu.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Autosave całego dokumentu z kontrolą wersji bez historii każdego zapisu. Kopia z nowymi GUID faktury/pozycji i trwałym OperationId; następne zapisy zachowują ID. Testy lease, powtórzenia kopii po restarcie, konfliktu payloadu OperationId i uprawnień.

### 10. Sekcje dodatkowe formularza

- **Zakres:** adnotacje i sugestie, wielorole podmiotów z pochodzeniem, przedstawiciel podatkowy, powiązane dokumenty, transakcja/transport, opisy/notatki wewnętrzne, dodatnie obciążenia/odliczenia. Pliki wewnętrzne/dla nabywcy i model/import załącznika strukturalnego z uprawnieniami. Rozszerzenie snapshotów, kopiowania i płatności. Samofakturowanie: przygotowanie modelu bez procesu.
- **Zależności:** etapy 3, 7–9; otwarte szczegóły ról, MPP, plików i ręcznego rozliczenia. Audyt transportu pomocniczy z pierwszeństwem aktualnej specyfikacji 2.2.
- **Kryteria zakończenia / testy:** pełna ścieżka Domain → DTO → zapis/odczyt → snapshot → UI; reguły ról, widoczności/tenantów, bezpieczeństwo plików, stabilne LineId, brak ujawniania notatek. Gotowe przypadki mapowania dla etapu 11; dane nie są jeszcze wysyłane.
- **Status:** planowany — istnieją fragmenty modelu, brak pełnego zakresu.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** JSON bez nieuzasadnionej relacjonalizacji. Oddzielne struktury wewnętrzne/dla nabywcy, nie sama flaga widoczności. Testy snapshotów, pełnego GET/PUT, osobnych plików, dostępu wewnętrznego i braku historii autosave.

### 11. Generator XML FA(3), walidacja XSD i podgląd PDF

- **Zakres:** osobny model i mapper XML z oficjalnego schematu, UTF-8/invariant/ISO, XSD bez sieci, niezależne reguły podatkowe i kontrola utraty danych. Niezmienny artefakt finalny/hash. Roboczy XML i backendowy PDF niezapisanego/niekompletnego Draft, oznaczenia projektu/niezapisanych zmian, bez KSeF/QR Draft; obie waluty. Sprawdzenie istniejącego generatora przed decyzją o rozszerzeniu.
- **Zależności:** etapy 3–10; mapowanie pól, limitów, UU_ID i precyzji. Podgląd nie może wymagać pozorowania finalnego dokumentu.
- **Kryteria zakończenia / testy:** oficjalne przykłady i obsługiwane gałęzie XSD, granice, kultury, zero/null, brak sekretów i danych wewnętrznych. Podgląd nie zapisuje, nie numeruje, nie wysyła; testy PDF z brakami i kontrolą treści/oznaczeń.
- **Status:** planowany — istnieje PDF importowanego XML i lokalne XSD.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** Dedykowane XML/PDF i jawna lista dozwolonych pól. Testy: nowe pole domeny nie eksportuje się automatycznie; brak danych wewnętrznych i przyszłych kosztów marży w eksporcie, brak przeliczenia/zmiany snapshotu przy odczycie. GUID pozycji mapować na ordinal XML; GUID faktury nie oznacza potwierdzonego UU_ID.

### 12. Wystawianie poza KSeF

- **Zakres:** OutsideKsef, numer bez KSeF, Issued i wynik wystawienia, odczyt dokumentów. Ustawienia/uprawnienia edycji, historia, anulowanie i atomowe zastąpienie przy zmianie serii/dat według specyfikacji. Tryb nie oznacza dowolnego zwolnienia z obowiązku KSeF.
- **Zależności:** etapy 3–11; obowiązkowa bramka prawna wystawienia, edycji/anulowania, także po przekazaniu nabywcy. Przygotować reguły późniejszej wysyłki dla etapu 13.
- **Kryteria zakończenia / testy:** numeracja/chronologia, współbieżność, uprawnienia, nieodwracalne anulowanie bez zwolnienia numeru, pojedyncze atomowe zastąpienie, rollback i zachowanie pierwotnych danych. E2E wyniku/PDF, bez wysyłki KSeF.
- **Status:** planowany — fundament finalizacji bez numeru KSeF istnieje od 3B/3C; brak docelowego procesu wystawienia.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Idempotencja i niezależne uprawnienia nie zastępują ustawień edycji tenant/użytkownik. Selektywna historia biznesowa i pełne snapshoty przed/po dozwolonej edycji OutsideKsef. Testy zastąpienia, nowego ID/OperationId, zachowania realnych numerów i liczników. Prawo nadal do weryfikacji.

### 13. Wystawianie online w KSeF

- **Zakres:** ręcznie uruchamiany proces niezależny od widoku, trwała intencja/próba/artefakt, rezerwacja/finalizacja po akceptacji, statusy i UPO. Uzgadnianie nieznanego wyniku przez sesję i tożsamość dokumentu, odrzucenie/ponowienie; wynik i polling własnego API. Późniejsza wysyłka OutsideKsef według §23 po bramce prawnej.
- **Zależności:** etapy 3–12, poświadczenia i API KSeF.Client 2.8.1. Trwałość procesu wymagana już tutaj; etap 14 rozszerza ją o automat i kolejkę wielu tenantów.
- **Kryteria zakończenia / testy:** symulowana akceptacja/odrzucenie/duplikat/timeout, restart w każdym punkcie, utrzymanie rezerwacji przy niepewności, brak sukcesu przed potwierdzeniem. Zamknięcie UI nie przerywa uzgadniania; limity i autoryzacja niezależne. Weryfikacja z kontrolowanym KSeF tylko w odpowiednio zleconym zakresie.
- **Status:** planowany — jest fundament numeracji i transport SDK, brak wysyłki.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Odrzucenie online z tymczasowym numerem: Approved/Rejected, zwolnienie rezerwacji, historia; „Popraw fakturę” → Draft i nowa rezerwacja, bez automatycznego retry treści. Nieznany wynik: Processing + trwała operacja, ewentualnie ActionRequired z blokadami; bez Unknown i ponownej wysyłki przed rozstrzygnięciem. Blokada licznika, nie tenanta; wspólny licznik współdzieli blokadę, niepewność blokuje jego dalsze numery, HTTP poza transakcją SQL. Testy restartu/wielu instancji, niezależnych liczników i OperationId.

### 14. Automatyczne wystawianie, kolejka i powiadomienia

- **Zakres:** przyszłe daty i wymagany dialog, harmonogram tenantowy, trwała kolejka DB i historia prób, lease workerów/wiele instancji, priorytety/FIFO/sprawiedliwość tenantów i ograniczenia serii. Retry/limity, koniec dnia i ActionRequired, oczekiwanie na kurs, widok kolejki, trwałe powiadomienia i opcjonalny e-mail. Użycie zatwierdzającego bez zastępowania innym użytkownikiem i bez sekretów w kolejce.
- **Zależności:** etapy 8, 11–13; zaakceptowane zasady odbiorców i ostrzeżeń (2.14–2.15, 2.21), do doprecyzowania szczegóły konfiguracji. Przed obietnicą pracy bez logowania sprawdzić konto/profil DPAPI CurrentUser, mTLS, odnowienie sesji i cofnięte uprawnienia po restarcie; bez zmiany ochrony poświadczeń bez zgody.
- **Kryteria zakończenia / testy:** restart, wiele workerów bez podwójnego wystawienia, właściwa strefa czasowa i granica dnia, brak kursu/poświadczeń, odebrane uprawnienia, retry/ręczne ponowienie. Zatwierdzanie przyszłego dokumentu bez nieopublikowanego kursu zgodnie z §21. Bez automatycznej zmiany daty; bez przejścia offline przed etapem 15 i opt-in.
- **Status:** planowany — brak kolejki i potwierdzonej pracy bez sesji użytkownika.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Zatwierdzenie wiąże użytkownika, nie źródło: aktualne ważne poświadczenie tego użytkownika dla tenanta, kontrola xKsef/KSeF i brak zastępowania inną osobą. Testy wymiany źródła bez reapproval, utraty praw, idempotencji workerów i ostrzeżeń informacyjnych vs wymagających akceptacji, chronologii i parametrów zaakceptowanych ostrzeżeń. Odbiorcy: zatwierdzający/dodatkowi tenantowi, po utracie dostępu administratorzy, deduplikacja bez nadania dostępu. Praca CredentialService bez logowania/po restarcie nadal niepotwierdzona.

### 15. Tryby offline i korekty techniczne

- **Zakres:** Offline24/OfflineMaintenance/OfflineFailure/TotalFailure; ogłoszone zdarzenia oddzielone od błędów komunikacji, terminy i obowiązkowe retry tam, gdzie wymagane. Numer nieodwracalny przy wystawieniu offline, pierwotny XML/hash i wersje napraw, QR/certyfikaty. Osobny projekt naprawy z ograniczeniami, autosave/lease, bez merytorycznej edycji/anulowania offline. Fallback online → offline tylko według specyfikacji i opt-in.
- **Zależności:** etapy 9, 11, 13–14; aktualna kontrola prawa/API dla zdarzeń, terminów, certyfikatów typu 1/2, QR i dopuszczalnych napraw.
- **Kryteria zakończenia / testy:** macierz tryb/status/termin, kolejne zdarzenia, kalendarz roboczy, restart/retry z tym samym numerem, niezmienność oryginału i porównanie wersji. QR przed/po akceptacji, brak KSeF QR w TotalFailure. Naprawa techniczna nie zastępuje faktury korygującej.
- **Status:** planowany — SDK daje wsparcie, brak obiegu w aplikacji.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Nie stosować odrzucenia online 2.13 do offline/nieodwracalnych numerów. Testy trwałych wyników, OperationId, blokad licznika i niezależnej historii wysyłki. Projekt naprawy z trwałymi ID pozycji, audytem i ochroną danych; granice zmian nadal wymagają kontroli prawa/API.

### 16. VAT marża

- **Zakres:** procedury §24 po standardowych fakturach, atomowa zmiana procedury, wewnętrzne koszty/uprawnienia, stany rozliczenia i historia bez zmiany wystawionego XML. Kopiowanie z uprawnieniami; bez księgowania/JPK/magazynu.
- **Zależności:** etapy standardowe 3–15; osobna analiza art. 119–120, kosztów, ujemnej marży, walut i obowiązku podatkowego.
- **Kryteria zakończenia / testy:** uzgodnione procedury bez mieszania, ochrona kosztów/podatku przed nabywcą, niepełne koszty i późniejsze rozliczenie, historia, kopiowanie, XML/PDF i regresja standardowych faktur.
- **Status:** odroczony — istnieją znaczniki kwalifikacji, kalkulator marży niezaimplementowany.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Odrębne uprawnienie rozliczania marży i dostępu wewnętrznego. Testy braku kosztów/podatku marży w XML/PDF nabywcy, GUID powiązanych kosztów, nowej tożsamości kopii i wyników historycznych.

### 17. Faktury korygujące, zaliczkowe i rozliczeniowe

- **Zakres:** odrębnie uzgodnione rozszerzenia modelu, obliczeń, formularzy, referencji, numeracji, XML/PDF i wystawiania. Korekty przed/po, wiele korekt, źródła zewnętrzne i rekonstrukcja; zaliczki/rozliczenie bez podwójnego uwzględnienia. Enumy/referencje nie oznaczają gotowości funkcji.
- **Zależności:** etapy 3–16 według zaakceptowanej kolejności; szczegółowe specyfikacje i bramki prawne przed podetapami. Nie mieszać korekty merytorycznej z naprawą techniczną etapu 15.
- **Kryteria zakończenia / testy:** osobne zestawy domenowe, API/SQL, XSD/PDF i E2E każdego typu, łańcuchy referencji/historyczne snapshoty, rozliczenia, tenanty i regresja zwykłej faktury/marży. Doprecyzować kryteria po ustaleniu zakresu; brak deklaracji kompletności na podstawie enumu.
- **Status:** odroczony.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Testy selektywnych wersji snapshotów, zachowania historycznych wyników i powiązań pozycji, jawnych projekcji eksportu oraz OperationId i niezależnych uprawnień.


## 3. Reguły odbioru i aktualizacji

- Zachować kolejność. Wcześniejszy eksperyment/kontrakt nie oznacza ukończenia późniejszego etapu.
- Nowe dane przechodzą pełną ścieżkę domeny, kontraktów, walidacji, zapisu/odczytu i snapshotu, gdzie dotyczy. Nie mogą ginąć w strict capture; odczyt historii nie uruchamia aktualnego kalkulatora ani odświeżania kartotek.
- Egzekwować tenanty, uprawnienia backendu, precyzję i wersje. Nie zmieniać kryptografii/architektury przy zwykłym rozszerzeniu formularza.
- Testy jednostkowe: jawne dane. Integracyjne: izolowane bazy i kontrolowane zależności. E2E: deterministyczne scenariusze. Awaria usługi nie uzasadnia zgadywania wyniku wysyłki.
- Wyniki przypisywać do etapu i rewizji; otwarte bramki i niewykonane testy wykazać w raporcie, bez zastępowania ich starszym audytem.
- Osobny commit etapu dopiero po akceptacji i wyraźnym zleceniu operacji Git. Plan nie upoważnia do automatycznych commitów/push.
- Historyczna aktualizacja z 30.11.2026 obejmowała implementację 3D; aktualny stan 3E określa §11. Pakiety 3A–3C zaakceptowane; migrację roboczą 3C i działanie API/React potwierdził operator. W 3D nie wykonywano operacji na roboczych bazach ani wywołań usług zewnętrznych; 3E–3F i etapy 4–17 nie zostały rozpoczęte.

## 4. Mapa decyzji etapu 2

Etap 2 obejmuje zapis wszystkich decyzji. Tabela wskazuje wdrożenie; fundament nie oznacza uruchomienia późniejszego procesu. Kolejność 17 etapów bez zmian.

| Decyzja | Zakres | Etapy wdrożenia |
|---|---|---|
| [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1) | Migracja danych testowych (B) | 3 |
| [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2) | Wersja kalkulatora (B) | 3, 4, 11, 16, 17 |
| [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3) | Niezależne statusy (A) | 3, 12, 13, 14, 15 |
| [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4) | Nieznany wynik (A) | 3, 13, 14, 15 |
| [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5) | Walidacja i częściowe wyniki (B) | 3, 4, 7, 8, 10, 14, 15 |
| [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6) | Błędny rabat globalny (B) | 4, 7 |
| [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7) | Dokładna alokacja (C) | 4, 7 |
| [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8) | Kalkulatory backend/frontend (C) | 4, 7 |
| [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9) | Utrwalanie wyników (B) | 3, 4, 7, 8, 11, 12, 13, 14, 15, 16, 17 |
| [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10) | Model mieszany SQL/JSON (C) | 3, 5, 6, 8, 9, 10, 11, 16, 17 |
| [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11) | Selektywne wersjonowanie JSON (C) | 3, 4, 5, 6, 8, 9, 10, 11, 15, 16, 17 |
| [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12) | Kontrakty API (C) | 3, 7, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13) | Odrzucenie online (B) | 3, 13 |
| [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14) | Nowe ostrzeżenia automatu (C) | 4, 8, 13, 14 |
| [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15) | Akceptacje ostrzeżeń (C) | 3, 4, 8, 13, 14 |
| [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16) | Historia biznesowa (C) | 3, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17) | GUID pozycji (C) | 3, 6, 7, 9, 10, 11, 15, 16, 17 |
| [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18) | Niezależne uprawnienia (B) | 3, 6, 7, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19) | Informacje wewnętrzne (B) | 3, 7, 8, 10, 11, 12, 13, 15, 16, 17 |
| [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20) | Aktualne poświadczenia zatwierdzającego (B) | 3, 14 |
| [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21) | Odbiorcy powiadomień (C) | 14 |
| [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22) | Blokada licznika (B) | 3, 12, 13, 14, 15 |
| [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23) | Trwałe OperationId (B) | 3, 7, 9, 12, 13, 14, 15, 16, 17 |
| [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24) | GUID faktury (B) | 3, 7, 9, 12, 16, 17 |

## 5. Pozostałe bramki i stan bazowy

Macierz statusów/przejść i docelowe kontrakty zostały uzgodnione w podetapach 3.1 i 3.3. W 3B zaimplementowano domenowe fundamenty macierzy i minimalne kontrakty; docelowe procesy, pełne API i weryfikacja po migracji pozostają przyszłe, bez ponownego uzgadniania zaakceptowanych decyzji. Polityka migracji 3C i kontrolowany proces operatora są opisane w §9; nie wdrożono automatycznego usuwania danych. Otwarte: dowód poprawności i wykonalności alokacji oraz przydatność decimal.js (4/7), precyzja kursów i XML (8/11), role/MPP i bezpieczeństwo/limity/retencja/dostęp do załączników (10/11), mapowanie FA(3)/UU_ID oraz możliwość generowania roboczych i historycznych PDF (11), prawna dopuszczalność edycji/anulowania OutsideKsef i późniejszej wysyłki, w tym moment zmiany IsKsefRequired (12/13), automatyczne wystawianie bez użytkownika, dostępność CredentialService/DPAPI CurrentUser i certyfikatów po restarcie, bezpieczeństwo/model uruchamiania usług i konfiguracja powiadomień (14), obsługa niepewnego wyniku oraz weryfikacja zachowania API KSeF/SDK (13–15), terminy/QR i szczegółowe granice napraw offline (15), analiza marży (16) i dalszych typów (17). Pozostałe kwestie z analiz, m.in. przyczyna ręcznego kursu, domyślne sekcje kopiowania, kalendarze i przyszłe rozrachunki, nadal otwarte. Akceptacja polityki nie jest dowodem wykonalności ani zgodności prawnej.

Historyczny punkt odniesienia: 1927 głównych testów .NET + 13 GUS offline + 398 React + 164 Playwright = 2502 zaliczone, 0 nieudanych; 7 live poza przebiegiem. To wcześniejszy przebieg, nie testy tej aktualizacji. Testy i osobny commit po każdym etapie implementacji nadal wymagane; w tym zadaniu brak upoważnienia do commit/push.

## 6. Pakiety realizacyjne etapu 3

Wspólna podstawa: [decyzja 3.9.1](SalesInvoiceFunctionalSpecification.md#decyzja-3-9-1). Podetapy 3.1–3.9 oznaczają obszary zakończonego projektowania; pakiety 3A–3F oznaczają kolejność wykonania. Nie są dodatkowymi etapami głównego planu.

| Pakiet | Zakres | Zależności | Kryteria zakończenia i weryfikacja | Status |
|---|---|---|---|---|
| 3A — dokumentacja | Specyfikacja 2.2, wszystkie 71 decyzji, plan i kontekst; usunięcie sprzecznych zapisów | Zakończone etapy 1–2 i zaakceptowane projektowanie etapu 3 | Kontrola kompletności i dokumentów; bez testów aplikacji | Zakończony; commit f8eb161 |
| 3B — model domenowy i statusy | Model, niezależne statusy i przejścia, kontrakty, testy; zaakceptowane mapowania EF, konieczne zmiany repozytoriów/numeracji i zachowanie zatwierdzeń | Odbiór 3A; zaakceptowane przesunięcie zakresu 3C → 3B | Parametryzowane testy macierzy, przejść i odmów bez mutacji, numeracji, historii zatwierdzeń, tenantów, terminalnych stanów i spóźnionych wyników; metadane EF bez połączenia; kompilacja rozwiązania. Bez migracji i rzeczywistego wystawiania | Zakończony; commit b5ac97e |
| 3C — persystencja, historia, snapshoty i migracje | Dwie nowe migracje i bieżący snapshot EF; jawna polityka danych z preflight, zachowanie historii zatwierdzeń, historia biznesowa, niezmienne snapshoty i kontrola startu | Odebrany 3B; zaakceptowana polityka migracji istniejących tenantów i jednoznacznych Draft/Approved | Izolowane migracje nowej i poprzedniej bazy, blokada niejednoznaczności bez częściowych zmian, round-trip, FK/CHECK, trwała historia, bezpieczny Down, 101 odroczonych testów i regresja zmienionych modułów | Zakończony; commit 8f75ffb; migracja 3C potwierdzona przez operatora |
| 3D — idempotencja i współbieżność | Trwały rejestr, znormalizowany SHA-256, replay, istniejący RowVersion i atomowość; blokady dokumentu/licznika oraz integracja operacji aplikacyjnych i numeracji | Odebrane 3B–3C; istniejące rezerwacje i historia | Izolowane testy rzeczywistej współbieżności, osobnego procesu, nowych instancji, payloadu, praw, rollbacku, numeracji i zachowania usuniętego projektu | Zakończony; zaakceptowany w acf02b1; migracja robocza niewykonana |
| 3E — uprawnienia, serwisy aplikacyjne i API | Role i niezależne uprawnienia z nadpisaniami; egzekwowanie, serwisy, kontrakty API i integracja z domeną w zakresie etapu 3 | Odebrane 3B–3D; aktualne mechanizmy tenantów/sesji | Testy API/SQL: tenanty, bieżące prawa, read jako warunek, operacje połączone i wyjątek natychmiastowego wystawiania, Base64 RowVersion, ExactDecimal, ProblemDetails, allowedActions oraz atomowość dostępnych operacji. Przyszłe endpointy i UI dopiero z właściwymi procesami | Zakończony i ostatecznie zaakceptowany 2026-12-01 wraz z 3E-A01–A05; §13 |
| 3F — pełna regresja i odbiór | Pełne testy, zgodność ze specyfikacją, bezpieczeństwo i tenanty, aktualizacja dokumentacji, przygotowanie odbioru | Odebrane 3B–3E | Pełna właściwa regresja .NET, API/SQL, migracji, React i Playwright według 3.8.2; izolowane środowiska, bez KSeF/GUS i roboczych baz; zero niepowodzeń, jawne wyłączenia/ostrzeżenia, raport i akceptacja etapu | Zakończony i formalnie zaakceptowany 2026-12-03 wraz z całym etapem 3; 3F-A, 3F-B, 3F-C1 i OPT1 odebrane; §16 |

Po każdym pakiecie: weryfikacja, odpowiednie testy (wyjątek: dokumentacyjny 3A), raport i commit dopiero po akceptacji użytkownika. Nie wykonywać automatycznie commita/push. Konieczne niewielkie przesunięcia między pakietami wynikające z zależności kodu należy najpierw przedstawić z uzasadnieniem. Implementacyjnego pakietu nie oznaczać jako zakończonego bez wykonania i odbioru prac.

Etap 3 buduje wyłącznie potrzebne obecnie fundamenty. Nie tworzyć nieużywanych encji, endpointów ani atrap przyszłych procesów. Pełny kalkulator/walidacja pozostają w etapie 4, słowniki/kartoteki w 5–6, UI w 7–10, XML/XSD/PDF w 11, wystawianie w 12–15, marża w 16 i dalsze typy w 17. Lease formularza pozostaje w 9; fundament RowVersion w 3D. Projekt list serwerowych, Infinite Row Model, selekcja między stronami, zamrożone zestawy i batch z 3.3.11–3.3.14 nie stanowią zlecenia implementacji ich UI ani zadań zbiorczych w etapie 3.

## 7. Mapa decyzji projektowych etapu 3

Wszystkie poniższe decyzje zapisano dokumentacyjnie w 3A. Tabela rozdziela fundamenty etapu 3 od wykonania późniejszych funkcji; obowiązuje pełna treść specyfikacji, nie sam skrót.

| Podetap i identyfikatory | Liczba | Fundamenty etapu 3 | Dalsza realizacja i weryfikacja |
|---|---:|---|---|
| [3.1 — statusy i przejścia](SalesInvoiceFunctionalSpecification.md#podetap-3-1), 3.1.1–3.1.15 | 15 | 3B: macierz, niezmienniki i mapowania SQL; 3C: migracje/historia; 3D: atomowość; 3E: dostępne operacje | 12–15: wystawianie, późniejsza wysyłka, ponowienia, ActionRequired i uzgadnianie wyniku; 11: PDF anulowania |
| [3.2 — agregat i reguły](SalesInvoiceFunctionalSpecification.md#podetap-3-2), 3.2.1–3.2.10 | 10 | 3B–3E: granice agregatu, snapshotów, tenantów, aktorów i czasu, niezbędne kontrakty walidacji | 4: czysty kalkulator i wspólna walidacja; 5–10: źródła kartotek, jawne odświeżanie i formularz; 12–15: procesy |
| [3.3 — API i DTO](SalesInvoiceFunctionalSpecification.md#podetap-3-3), 3.3.1–3.3.14 | 14 | 3B: podstawowe kontrakty; 3D: wersje/atomowość; 3E: dostępne API, błędy, prawa i serializacja | 7/9: formularz, autosave i listy serwerowe z weryfikacją Infinite Row Model; 12–15: endpointy wystawiania i monitorowania; 14: trwała selekcja i niezależne operacje batch |
| [3.4 — uprawnienia](SalesInvoiceFunctionalSpecification.md#podetap-3-4), 3.4.1–3.4.7 | 7 | 3C: potrzebna persystencja; 3E: role/overrides, bieżące prawa i testy tenantów | 7–10: reakcja UI na 403 i utrzymanie danych zgodnie z prawami; 12–17: właściwe uprawnienia procesów i diagnostyki |
| [3.5 — historia i artefakty](SalesInvoiceFunctionalSpecification.md#podetap-3-5), 3.5.1–3.5.5 | 5 | 3B–3C: wersjonowane niezmienne snapshoty i selektywna historia; brak przeliczania historycznego | 10: pliki; 11: oryginały XML, hash, UPO i PDF na żądanie; 12–15: historia wystawiania/napraw; retencja diagnostyki zgodnie ze specyfikacją |
| [3.6 — idempotencja](SalesInvoiceFunctionalSpecification.md#podetap-3-6), 3.6.1–3.6.7 | 7 | 3C–3E: TenantId/OperationId, trwałość, hash, kontrola wersji i replay z bieżącymi prawami | 7/9: inicjowanie operacji w UI i kopiowanie; 12–15: trwałe operacje/AttemptId, uzgadnianie nieznanego wyniku |
| [3.7 — SQL i migracje](SalesInvoiceFunctionalSpecification.md#podetap-3-7), 3.7.1–3.7.10 | 10 | 3B: niezbędne mapowania, FK, indeksy i CHECK; 3C–3D: migracje i dane, historia, start/rollback i kontrolowane usuwanie Draft | 10/11: docelowy magazyn plików, artefakty i Gzip XML/UPO bez zmiany bajtów; 12–15: niezmienniki numeracji procesów; pomiary wydajności |
| [3.8 — testy](SalesInvoiceFunctionalSpecification.md#podetap-3-8), 3.8.1–3.8.2 | 2 | Testy właściwe w 3B–3E, pełna regresja i odbiór w 3F; wyłącznie izolowane środowiska | Rozszerzanie testów wraz z procesami 4–17; historyczna baza nie dowodzi zgodności nowego modelu |
| [3.9 — pakiety i odbiór](SalesInvoiceFunctionalSpecification.md#podetap-3-9), 3.9.1 | 1 | 3A–3F według §6 tego planu; bez rozpoczęcia 3B w pakiecie 3A | Zachowanie 17 etapów, raport/testy i akceptacja każdego pakietu |
| **Łącznie** | **71** | **71 decyzji rozliczonych w zakresie fundamentów etapu 3; 3A–3F i OPT1 odebrane, etap 3 zamknięty 2026-12-03; przyszłe funkcje pozostają w przypisanych etapach** | **Standardowe faktury przed etapami 16–17** |

## 8. Historyczny raport 3B i zaakceptowane przesunięcie zakresu

Użytkownik zaakceptował przeniesienie z 3C do 3B niezbędnych mapowań EF (właściwości, relacje, indeksy i CHECK), zmian istniejących repozytoriów i numeracji oraz minimalnych zmian zatwierdzeń. Minimalne dostosowania DTO, kontraktów i serwisów zachowują spójność kompilacji. Nie jest to rozpoczęcie pozostałych prac 3C–3F ani zmiana wymagań specyfikacji 2.2.

Wykonano: niezależne enumy i prywatne settery, centralną macierz, tworzenie Draft, kopiowanie domyślnego obowiązku KSeF z aktywnego tenanta, zatwierdzenie/cofnięcie z zachowaniem wpisów, online start/wynik/niepewność, lokalne wystawienie domenowe, późniejszą rejestrację, ActionRequired z wieloma przyczynami i kontrolą wznowienia, kontrolowane ponowienia techniczne oraz blokady Accepted/Cancelled/offline. Pierwotny tryb i finalny numer nie giną przy późniejszej rejestracji. Zwykła edycja OutsideKsef wymaga jawnie zweryfikowanych warunków; zmiana wymagająca nowego numeru jest odrzucana i pozostaje przyszłą operacją poprzednik–następca etapu 12. To fundamenty domenowe, bez nowych endpointów wystawiania i bez symulowania usług KSeF.

Numeracja: przyczynę niepewności waliduje się przed zmianą faktury i rezerwacji (test braku częściowej mutacji przy błędnym wejściu). Rezerwacja wiąże bieżące zatwierdzenie i operację ze stanem Processing; wynik weryfikuje najpierw dowód, następnie zmienia fakturę i rezerwację w istniejącej transakcji. Brak dowodu/niepewność nie zwalnia numeru. Zwolniona rezerwacja nie blokuje cofnięcia zatwierdzenia; aktywna, zablokowana lub finalna nadal blokuje. Finalizacja lokalna bez numeru KSeF ma odrębny znacznik trybu i nie zwalnia finalnego numeru. Dotychczasowa blokada tenanta pozostała; docelowa blokada licznika i pełny rejestr idempotencji należą do dalszych pakietów.

Zatwierdzenia: kolekcja przechowuje historię, CurrentApprovalId wskazuje bieżące zatwierdzenie; usunięto unikalność jednego zatwierdzenia dokumentu, zachowano unikalność rewizji i tenantowe powiązania. Istniejących snapshotów nie przepisano. Metadane nowych snapshotów uzupełniono opcjonalnym IsKsefRequired, aby zachować obowiązek z chwili zatwierdzenia; dawna nieobecność tego pola nie jest reinterpretowana.

### Weryfikacja 3B

Końcowa weryfikacja 3B: Domain/Application 2018 zaliczonych, 0 nieudanych, 0 pominiętych (694 ms runnera w końcowym przebiegu); metadane EF/konwertery/SQL bez połączenia 11/0/0 (1 s); zależne testy KsefCredentialPreferenceTests i KsefTokenContextTests 45/0/0 (1 s), wyłącznie prywatny SQLite Mode=Memory oraz mocki transportu i ochrony klucza. Łącznie 2074 zaliczone. Nie używano roboczej bazy CredentialService ani rzeczywistych poświadczeń. Końcowa kompilacja całego rozwiązania powiodła się (2 min 8,18 s); 0 błędów, 5 ostrzeżeń w niezmienionych plikach: NU1510 w Infrastructure i CredentialService, CS8765 w KsefAuthenticationXmlValidator, CS8602 w KsefInvoiceXsltTransformer i xUnit2031 w GusBirLoginOnlySafetyTests. Bezpieczne grupy: wszystkie Domain i Application (dane/mocks, bez sieci i SQL), wybrane testy metadanych EF/konwerterów i generowania SQL z nieotwartym połączeniem. Testy SQL/integracyjne oraz migracyjne w Infrastructure odroczono do 3C — wymagają nowej migracji i zaktualizowanego historycznego snapshotu. Nie są raportowane jako zaliczone. Nie uruchamiano React/Playwright ani pełnej regresji 3F.

Zmiany istniejących testów wynikają ze zmiany wymagań: wspólny Status zastąpiono DocumentStatus; dawne Processing/Rejected nie są statusami dokumentu (test negatywny nadal obejmuje nieznane wartości enumu), finalizacja online daje Issued/Accepted, cofnięcie i ponowne zatwierdzenie zachowuje snapshoty, zwolniona rezerwacja pozwala cofnąć zatwierdzenie po pobraniu aktualnej wersji. Testy metadanych sprzedaży/numeracji jawnie oczekują różnicy modelu i snapshotu, ponieważ migracja jest zakazana w 3B; w 3C przywrócić kontrolę braku różnic po migracji. Dwa testowe implementatory ITenantService uzupełniono wyłącznie o odczyt nowego ustawienia, bez zmiany testowanej obsługi poświadczeń.

### Warunek uruchomienia i zadania 3C — stan na zakończenie 3B

**Historyczny warunek 3B: nie uruchamiać tej wersji na dotychczasowej bazie przed ukończeniem 3C.** Aktualny wynik 3C i nadal wymagana migracja roboczej bazy są opisane w §9. Historyczne migracje i snapshot EF pozostają niezmienione. Nie dodano migracji, nie wykonywano operacji na roboczych bazach ani resetu liczników.

3C musi przygotować nowe migracje: jawne przekształcenie starej kolumny Status w niezależne dane bez rzutowania liczb enumów; ustalenie IsKsefRequired i ustawienia istniejących tenantów; wskazanie aktywnych zatwierdzeń; nowe pola operacji/trybów/przyczyn; zmienione FK, indeksy historii i CHECK numeracji. Dane historyczne i snapshoty analizować przed backfillem, zachować realne numery/liczniki. Osobno wdrożyć docelową historię biznesową i snapshoty. Testować nową bazę oraz reprezentatywną poprzednią wersję, trwałość zatwierdzeń, round-trip i atomowość/wyścigi w izolowanym SQL Server. Żadne z tych zadań nie zostało wykonane w 3B.

### Polecenia kontrolne i odroczenia 3B

    dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application" --logger "console;verbosity=minimal"

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests" --logger "console;verbosity=minimal"

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "FullyQualifiedName~xKsef.Tests.Infrastructure.KsefCredentialPreferenceTests|FullyQualifiedName~xKsef.Tests.Infrastructure.KsefTokenContextTests" --logger "console;verbosity=minimal"

Discovery (bez wykonania testów): dotnet test z --no-build --no-restore --list-tests i filtrem poniżej wykazało 101 odroczonych przypadków. To nie są pominięcia runnera ani pozytywne wyniki. Inne grupy poza zakresem 3B również nie były uruchamiane.

    (FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)

Odroczenie obejmuje m.in. integracje zatwierdzania/cofania z historią, numerację/finalizację, tenanty, zapis/odczyt i współbieżność sprzedaży oraz dwa testy migracyjne SnapshotMigrationRejectsExistingApprovalDataWithoutDeletingOrConvertingIt i SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults. Fixtures używają izolowanego LocalDB, ale odtwarzają stary schemat migracjami, więc nie odpowiadają jeszcze mapowaniom 3B. Nie obchodzono tego przez EnsureCreated ani pomijanie ograniczeń. Brak migracji i brak aktualizacji snapshotu są świadomym zakresem 3B, nie gotowością wdrożeniową.

## 9. Realizacja 3C: persystencja, historia i bezpieczna migracja

Uzupełnienie z 30.11.2026: 3C zaakceptowany i zakomitowany w 8f75ffb. Operator potwierdził późniejsze wykonanie backupu z CHECKSUM i weryfikacją, odtworzenia do osobnej bazy, preflight obu baz, próby migracji, kontroli integralności/liczby rekordów/numeracji, zastosowania obu migracji do roboczej bazy oraz sprawdzenia API i React. Pomocnicza baza migracyjna została przez niego usunięta. Poniższy opis niewykonanych operacji odnosi się do historycznego zadania implementacyjnego 3C. W zadaniu 3D nie weryfikowano tej informacji połączeniem z roboczą bazą.

Stan: przygotowany do odbioru użytkownika, bez commita/push. Baza kodu: b5ac97e15800514787f02544c81343d5801e2f00, master. Specyfikacja 2.2 bez zmian. Pakiety 3D–3F nierozpoczęte, etap 3 nieukończony. Roboczych baz xKsef i CredentialService nie otwierano ani nie modyfikowano. Nie tworzono ich kopii. Migracje wykonano wyłącznie na zweryfikowanych, losowo nazwanych bazach LocalDB testów.

### 9.1. Nowe migracje i schemat

1. `20261129194143_AlignSalesInvoiceState`: jako pierwsza operacja kontrola wstępna starego schematu, następnie jawny backfill statusów, ustawień KSeF i CurrentApprovalId; nowe pola operacji, relacje tenantowe, indeksy i CHECK przygotowane w 3B. Finalny numer nie wymaga już bezwarunkowo numeru KSeF. ActionReasons inicjalizowane pustą tablicą JSON. Żadnych resetów liczników ani zwalniania rezerwacji.
2. `20261129194904_AddSalesInvoiceBusinessHistory`: SalesInvoiceIdentities jako trwała tożsamość dokumentu, SalesInvoiceBusinessEvents i SalesInvoiceHistorySnapshots; historyczne zatwierdzenia i rezerwacje powiązane z tożsamością. Zatwierdzenie ma dodatkowe nullable LiveTenantId/LiveSalesInvoiceId (SET NULL po usunięciu projektu), lecz zachowuje niezmienne historyczne TenantId/SalesInvoiceId. Backfill tworzy wyłącznie techniczne tożsamości i powiązania, bez fikcyjnych zdarzeń lub nowych snapshotów historycznych.

Aktualny AppDbContextModelSnapshot odzwierciedla model; stare migracje i ich pliki Designer pozostają nietknięte. Testy metadanych ponownie wymagają HasPendingModelChanges=false. Złożone FK tenantowe chronią także powiązania zdarzeń ze snapshotami. Lista historii jest stronicowaną projekcją bez JSON; snapshot pobierany na żądanie z dodatkową kontrolą tożsamości payloadu. Indeks listy: tenant, dokument, czas i ID; unikalność zdarzenia: tenant, dokument, revision, rodzaj. Zachowane indeksy numerów i rezerwacji oraz CHECK stanów, numerów, aktorów, JSON i tożsamości snapshotu. Brak triggerów, nowego rejestru idempotencji i nowego blokowania liczników.

### 9.2. Zaakceptowana polityka migracji danych

Jest to jawna polityka migracji zaakceptowana przez użytkownika, **nie potwierdzenie prawnego obowiązku KSeF**. Istniejący tenant otrzymuje DefaultIsKsefRequired=true. Dokument otrzymuje IsKsefRequired=true tylko w poniższych jednoznacznych przypadkach; informacja przeciwna powoduje przerwanie.

| Stary stan i dowody | DocumentStatus | KsefStatus | InvoiceIssueMode | CurrentApprovalId |
|---|---|---|---|---|
| Draft (0), bez zatwierdzeń, numerów i jakiejkolwiek rezerwacji | Draft | null | null | null |
| Approved (1), dokładnie jedno zatwierdzenie zgodne z Revision, brak numerów/rezerwacji i przeciwnej informacji o obowiązku KSeF | Approved | Pending | null | ID zachowanego zatwierdzenia |
| Pozostałe statusy, rozpoczęty/niejednoznaczny proces lub sprzeczne dane | **Przerwanie przed DDL/backfillem** | — | — | — |

Kontrola SalesInvoiceLegacyPreflightV1 identyfikuje TenantId, InvoiceId, LegacyStatus i kod przyczyny. Kody: UnsupportedLegacyStatus, NumberingRequiresReconciliation, IssuanceHistoryRequiresReconciliation, DraftHasApproval, ApprovedRequiresOneApproval, ApprovalRevisionMismatch, ContraryKsefRequirementEvidence. Dotyczy również zwolnionej rezerwacji: ślad wcześniejszej operacji wymaga uzgodnienia, a nie odgadnięcia trybu. Migracja zgłasza SQL 51031, liczbę problemów i do 8 rekordów; narzędzie odczytowe pokazuje pełną listę. Nie loguje JSON, numerów biznesowych, poświadczeń ani connection stringów.

Preflight jest pierwszą operacją Up, w transakcji migracji, z TABLOCKX/HOLDLOCK na starych SalesInvoices. Wymagane jest dodatkowo okno bez zapisujących instancji. Nie pomijać transakcji ani kontroli; wynik wcześniejszego raportu odczytowego nie zastępuje kontroli w migracji. Testy sprawdzają brak nowych kolumn/tabel, niezmienną historię migracji, stare statusy, JSON, numery, stan rezerwacji i licznik po odrzuceniu.

Nie usuwa się danych, także prawdopodobnych danych testowych. Nie wybiera się domyślnego trybu wystawienia, nie usuwa numerów KSeF, nie zwalnia numerów ani nie resetuje liczników. Historyczne JSON zatwierdzeń zachowują oryginalne bajty i wersje; żaden kalkulator ich nie przelicza. Użytkownicy, tenanty, kartoteki, importowane faktury, serie i poświadczenia nie są celem przekształcenia. Aktualizacja nagłówka może zmienić RowVersion: stare formularze/klienci muszą zostać zamknięte.

### 9.3. Historia i snapshoty

Agregat emituje fakty dla istniejących operacji: utworzenia, zatwierdzenia/cofnięcia, lokalnej finalizacji, potwierdzenia wystawienia, edycji OutsideKsef, anulowania i odpowiedniej zmiany trybu. Rodzaj korekty technicznej jest przewidziany w modelu, ale niewdrożony proces nie emituje zdarzeń. Zwykły zapis Draft nie tworzy pełnego snapshotu ani zdarzenia edycji. Nowe fakty są dopisywane przez AppDbContext w tym samym SaveChanges/transakcji co zmiana dokumentu i rezerwacji. Odrzucona operacja nie pozostawia udanego zdarzenia; test obejmuje także wyjątek po zapisie w istniejącej transakcji repozytorium.

Zdarzenie przechowuje czas UTC, revision, wykonawcę i jego historyczną nazwę, rozróżnienie system/użytkownik, inicjatora, nullable OperationId i powiązane obrazy before/after. Nazwa domyślnie pochodzi z UserName; przy braku konta jawny fallback do identyfikatora z flagą NameIsIdentifier. Brak FK do konta, więc historia pozostaje czytelna po jego usunięciu. System wymaga jawnego kontekstu backendowego, nie fikcyjnego konta. Trwała tożsamość dokumentu pozwala zachować historię i zatwierdzenia po fizycznym usunięciu Draft. Usunięcie innych stanów lub dokumentu z aktywną operacją jest blokowane; nie dodano endpointu usuwania.

Snapshot JSON v1 zawiera pełny istniejący SalesInvoiceDraft, stabilne GUID pozycji, zapisane wyniki/wersję kalkulatora, statusy, tryby, numery i kontekst operacji. Liczby dziesiętne są dokładnymi tekstami, bez konwersji przez double. AcceptedWarnings jest nullable: model nie wdrożył jeszcze utrwalania akceptacji ostrzeżeń, nie tworzymy pozornych danych. Odczyt jest ścisły (wersja, wymagane pola, nieznane pola, tożsamość i liczby); błędny JSON nie jest zastępowany domyślnym stanem. Zachowano osobny reader dawnych formatów zatwierdzeń. Snapshoty są niezmienne, nieskompresowane i mogą być współdzielone przy identycznym JSON. Brak łańcucha kryptograficznego. Niezmienność egzekwuje model i SaveChanges; nie jest to zabezpieczenie przed administratorem wykonującym surowy SQL.

SalesInvoiceSnapshotComparison porównuje obrazy przy odczycie, bez przeliczeń; pozycje wiąże po GUID i rozróżnia dodanie, usunięcie, przestawienie i edycję danych/wyników. Brak interfejsu React. Wewnętrzny snapshot nie jest kontraktem XML/PDF.

XML/UPO/GZip **nie zaimplementowano w 3C**: mapa decyzji §7 przypisuje konkretne magazyny artefaktów i kompresję do etapów 10/11, w szczególności XML/UPO do 11. Zachowano tę granicę zgodnie z §9 zlecenia 3C. Nie zmieniono przechowywania importowanych XML. Przyszłe testy mają potwierdzić odtworzenie identycznych bajtów i wymagane hashe.

### 9.4. Kontrola uruchamiania

API przed dev seeding i uruchomieniem hostowanych usług wywołuje VerifyDatabaseMigrationsAsync. Porównuje znane i zastosowane ID migracji; brakujące, nieznane lub nieczytelne dane historii przerywają start z diagnostyką, bez automatycznej migracji/rollbacku. Nie wykrywa to wszystkich ręcznych zmian schematu SQL. Migracje testowe wykonuje fixture, deweloperskie i produkcyjne — osobny kontrolowany proces operatora. Nie uruchamiano API przeciwko roboczej bazie.

### 9.5. Weryfikacja 3C

Końcowy przebieg: 2044 testów jednostkowych/modelowych (2033 Domain/Application, 11 metadanych EF), 101 wcześniej odroczonych przypadków i 26 nowych SQL; wszystkie zaliczone, zero niepowodzeń i pominięć runnera. Łącznie 2171. Czas końcowych przebiegów według TRX: unit/model 4,23 s; SQL (101 + 26 łącznie) 52,84 s. Filtr 101 przypadków z §8 pozostał bez zmian; nie zmniejszono zakresu. Nowe 26 obejmuje 15 testów migracyjnych/startowych i 11 testów historii/finalizacji. Wszystkie SQL wykonane na zweryfikowanych bazach LocalDB xKsef_Tests_<GUID>, z mockami transportu i danych. Sandbox nie umożliwiał startu LocalDB; wykonanie poza nim zachowało te same izolowane fixtures, bez użycia roboczej bazy.

Naprawiono wykryte w trakcie weryfikacji błędy składania SQL preflight i guardów Down. Istniejące testy dostosowano do rzeczywistego modelu: zgodny snapshot EF, odczyt dawnych kolumn bez nowych właściwości, najnowsze ID migracji, realne zatwierdzenie zamiast surowej zmiany statusu oraz wersja wiersza po rezerwacji. Sprzątanie fixture usuwa wyłącznie dane własnych tenantów w zweryfikowanej bazie testowej, w kolejności uwzględniającej zachowywaną historię; nie czyści finalnych numerów przez obejście CHECK. Nie osłabiono ograniczeń produkcyjnych ani nie oznaczono nieudanych przebiegów jako udanych.

Końcowa kompilacja całego xKsef.slnx: powodzenie, 0 błędów, 2 ostrzeżenia NU1510, 56,61 s. Wcześniejszy przebieg (2 min 45,52 s) raportował łącznie 5 dotychczasowych ostrzeżeń: dodatkowo CS8765, CS8602 i xUnit2031 w niezmienionych obszarach. Runner zgłasza także brak VSTEST_ARTIFACTS_DIRECTORY i użycie prywatnego katalogu tymczasowego; nie zmieniano pakietów. Frontendu, Playwright, live GUS/KSeF i pełnej regresji 3F nie uruchamiano. Nie traktować tych wyników jako potwierdzenia prawnego/FA(3), wydajności produkcyjnej ani gotowości całego etapu 3.

Polecenia (logi/TRX poza repozytorium, w katalogu tymczasowym użytkownika):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal
# SQL: filtr 101 przypadków z §8 połączony przez | z dwoma filtrami poniżej:
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests'
# Unit/model: wszystkie Domain i Application oraz metadane EF bez dwóch grup migracyjnych:
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application'
```

### 9.6. Instrukcja przyszłej migracji roboczej — NIE wykonana w tym zadaniu

1. Oddzielnie uzgodnić okno wdrożenia, uprawnienia operatora i cel. Zatrzymać API, workerów oraz inne procesy zapisujące. Zamknąć klientów z nieaktualnym RowVersion. Zweryfikować serwer, nazwę bazy i aktualną historię migracji; procedura zakłada wersję 20261128162009_AddSalesInvoiceSettlement. Przy starszej/nieznanej wersji zatrzymać się i przeanalizować wcześniejsze migracje, zwłaszcza ich istniejące guardy zatwierdzeń.
2. Operator wykonuje pełną kopię zapasową właściwej bazy i weryfikuje możliwość jej odtworzenia w oddzielnym środowisku. Zachować bezpiecznie raport bazowy liczby rekordów, migracji, numerów/liczników i oryginalnych snapshotów. To wymaganie przyszłej operacji; w tym zadaniu nie wykonano backupu roboczej bazy.
3. W odrębnej sesji operator ustawia XKSEF_MIGRATION_CONNECTION ze wskazaniem konkretnego serwera/bazy (preferowane uwierzytelnienie Windows). Nie umieszczać sekretów w repozytorium, logach ani historii poleceń. Narzędzie nie ładuje connection stringu aplikacji ani nie wybiera bazy domyślnie. Odczytowa kontrola sprawdza zgodność argumentów z connection stringiem i DB_NAME(); nie wykonuje migracji ani domyślnej ścieżki generatora certyfikatu DevelopmentTools:

```powershell
dotnet run --project xKsef.DevelopmentTools --no-build -- --sales-invoice-preflight '<serwer>' '<baza>'
```

Kod 0: bez wykrytych problemów; 1: lista identyfikatorów/statusów/przyczyn do ręcznego uzgodnienia; 2: niezgodny cel, schemat lub błąd połączenia/odczytu. Nie usuwać problematycznych dokumentów automatycznie. Pełny raport zawiera tylko identyfikatory i powody, lecz nadal powinien być dostępny jedynie operatorowi.

4. Na odtworzonej kopii powtórzyć preflight, przetestować aktualizację i porównać zachowanie danych. Wygenerować i przejrzeć skrypt migracji; nie usuwać guardów ani transakcji. Poniższe komendy są instrukcją przyszłego operatora, **nie zostały uruchomione na roboczej bazie**. Jawne --connection jest konieczne, ponieważ fabryka design-time Infrastructure ma zastępczy adres offline.invalid:

```powershell
dotnet ef migrations script 20261128162009_AddSalesInvoiceSettlement 20261129194904_AddSalesInvoiceBusinessHistory --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --output '<plik-do-przeglądu.sql>'
dotnet ef database update 20261129194904_AddSalesInvoiceBusinessHistory --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
```

Nie wykonywać ręcznego SQL czyszczącego dane. Up nie zawiera usuwania dokumentów lub resetów; zmienia schemat i uzupełnia jednoznaczne dane. Błąd 51031 przerywa przed zmianą schematu i danych. Nie uruchamiać ponownie bez zrozumienia przyczyny; nie odgadywać trybu ani obowiązku na podstawie samej nazwy danych testowych.

5. Po sukcesie sprawdzić dokładne ID migracji, brak missing/unknown, zgodność schematu i integralność relacji, porównać raport bazowy, niezmienność JSON, numerów i liczników. Dopiero wtedy uruchomić wersję API z odpowiadającym modelem; kontrola startu jest dodatkowym zabezpieczeniem. Zasady seeding deweloperskiego wymagają kontroli przed użyciem na środowisku roboczym.
6. W razie błędu nie uruchamiać automatycznego Down ani nie usuwać wpisów historii EF. Zweryfikować rollback transakcji i historię migracji; zachować diagnostykę bez sekretów. Migracje są osobnymi transakcyjnymi krokami: jeżeli pierwszy zakończył się sukcesem, a drugi nie, pierwszy może pozostać zastosowany. API nadal odmówi startu. Usunąć przyczynę w kontrolowanym procesie lub użyć zweryfikowanej kopii, zabezpieczając dane powstałe po backupie.

Down drugiej migracji odmawia przy istniejących zdarzeniach/snapshotach (51033), aby nie usuwać dowodów biznesowych. Down pierwszej odmawia danych, których stary schemat nie reprezentuje (51032), w tym nowych statusów/operacji, IsKsefRequired=false, odmiennego ustawienia tenanta lub wielokrotnych zatwierdzeń. Test pustej bazy potwierdza Up → Down do poprzedniej wersji → Up; nie dowodzi pełnej odwracalności bazy z nowymi danymi. Przy nieodwracalnych zmianach wymagane jest kontrolowane odtworzenie backupu z analizą danych po jego wykonaniu, a nie wymuszanie Down. Nie wdrożono automatycznego rollbacku.

### 9.7. Punkt rozpoczęcia 3D i pozostałe ograniczenia — zapis historyczny

Aktualizacja: zlecony następnie pakiet 3D opisuje §10; poniższy zapis określał granice na zakończenie 3C.

Po odbiorze 3C można osobno zlecić 3D: trwały rejestr operacji/idempotencji, normalizacja i hash payloadu, replay z bieżącymi prawami, scenariusze restartu/wielu instancji, pełna współbieżność. Nie dodano tych funkcji w 3C. Uprawnienia i kompletne API należą do 3E, pełna regresja do 3F. Retencja historii przy przyszłym usuwaniu całego tenanta, prawne reguły wystawiania oraz szczegóły przyszłych formatów/artefaktów wymagają weryfikacji przed odpowiednim procesem. Akceptacja polityki true w migracji nie zamyka bramek prawnych.

## 10. Realizacja 3D: rejestr operacji, idempotencja i współbieżność

Zapis historyczny prac 3D. Użytkownik następnie zaakceptował, zakomitował i wypchnął pakiet jako acf02b1. Aktualny stan 3E opisuje §11; poniższe stwierdzenia o oczekiwaniu na odbiór odnoszą się do chwili zakończenia tamtego zadania.

Baza prac: master, 8f75ffb00a996a0c6be3a1718e8673d178bcd001, początkowo czysty git status. 3A–3C zaakceptowane. Migracja 3C do roboczej bazy została potwierdzona przez operatora (szczegóły uzupełnienia §9); nie przeprowadzano jej ponownie. 3D po poprawkach audytu, oczekuje odbioru, 3E nie rozpoczęto. Bez commita/push, bez operacji na roboczych bazach xKsef i xKsefCredentials, bez odczytywania lub usuwania istniejących baz testowych, bez KSeF/GUS.

### 10.1. Zaimplementowany rejestr i normalizacja

SalesInvoiceOperation przechowuje TenantId + OperationId jako złożony PK, rodzaj Create/Approve/Unapprove/OnlineIssuance, techniczne InvoiceId, inicjatora i jego historyczną nazwę, status InProgress/Succeeded/Failed, czasy UTC, HashVersion, binary(32) SHA-256 oraz zwięzły wynik. Wynik obejmuje kod, referencję do trwałej tożsamości dokumentu/rezerwacji, revision, binary(8) wersję, statusy i numery właściwe dla operacji. Własny RowVersion chroni aktualizację rejestru. Bez pełnych requestów/response'ów, JWT, poświadczeń i automatycznej retencji. Zakończony wynik oraz tożsamość i hash są niezmienne; SaveChanges blokuje ich modyfikację i usuwanie wpisów.

InvoiceId oznacza także cel nieudanej próby utworzenia, zanim istnieje dokument. Nullable ResultInvoiceId jest zweryfikowanym FK (TenantId, InvoiceId) do SalesInvoiceIdentities, nie do usuwalnego projektu. Rezerwacja ma własny tenantowy FK; TenantId ma FK do Tenants. CHECK pilnują rodzaju, statusu/czasów i kompletności wyniku, a także zakresów ResultKsefStatus oraz ResultIssueMode (null lub 0–5). Indeksy odpowiadają odczytowi klucza, dokumentu i powiązań. Rejestr pozostaje po usunięciu Draft.

SalesInvoiceOperationHash stosuje kontrakt sales-invoice/v1 i SHA-256: rodzaj, GUID dokumentu, oczekiwany RowVersion oraz jawne parametry biznesowe. Wejściem są dane domenowe, nie arbitralny HTTP request. Normalizacja v1 korzysta z jawnej, zamrożonej projekcji SalesInvoiceOperationV1, bez domenowego Normalize(), automatycznego podnoszenia ModelVersion i serializacji bieżącego modelu. Waluta jest przycinana i zamieniana na wielkie litery zgodnie z walidacją; null pozostaje null. Zmieniony ModelVersion, błędne/null kolekcje i wartości domyślne nie są maskowane. Właściwości obiektów JSON sortowane ordinalnie, tablice pozostają w kolejności biznesowej. Liczby decimal i BigInteger są kanonizowane dokładnie, bez double, z usunięciem nieistotnej skali/wykładnika; tekst nie jest zgadywany jako liczba ani automatycznie przycinany. Null i różne dane pozostają rozróżnialne. Duplikaty nazw pól odrzucane. Globalna konfiguracja serializacji nie została zmieniona. Przyszła zmiana kontraktu hash wymaga nowej wersji i zachowania semantyki v1; obecny kod nie przepisuje dawnych hashy.

### 10.2. Wykonanie, replay i atomowość

ISalesInvoiceOperations/SalesInvoiceOperations integruje koordynator z istniejącymi przypadkami tworzenia, zatwierdzania i cofania zatwierdzenia. Używa istniejącego SalesInvoiceService i repozytorium; nie powiela walidatorów ani kalkulatora. Tworzenie przyjmuje ustalony GUID dokumentu w warstwie Application. Aktualizacja istniejącego Draft nadal korzysta z RowVersion, bez rejestru każdego zapisu. Rejestr jest też wymagany przez istniejący InvoiceNumberingService przy rezerwacji online; nie ma produkcyjnej ścieżki rezerwacji z pominięciem koordynatora.

SQL sp_getapplock z właścicielem Transaction serializuje parę tenant–OperationId. Przy aktywnej niezatwierdzonej transakcji po ograniczonym oczekiwaniu zwracana jest informacja InProgress, bez brudnego odczytu i bez ponownego wykonania. Pełne porównanie payloadu jest możliwe po zatwierdzeniu wpisu; w trakcie niezakończonej transakcji nie deklarujemy zgodności jego hashy. Po uzyskaniu klucza sprawdzany jest utrwalony hash/wersja/rodzaj/dokument: inny payload powoduje OperationKeyReused, ten sam zwraca oryginalny wynik i bieżący dokument. Replay nie wymaga zgodności dawnego RowVersion z bieżącym: nie wykonuje skutków; nowa operacja sprawdza aktualną wersję i reguły domeny. Nie przywraca usuniętego Draft, a nowy klucz nie pozwala ponownie wykorzystać jego zachowanej tożsamości.

Wspólna SalesInvoiceWriteLocks uzyskuje transakcyjny applock dokumentu, następnie UPDLOCK/ROWLOCK nagłówka przed jakimkolwiek DML dzieci. Dotyczy także zwykłego zapisu Draft (przed przesunięciem ordinali), cofnięcia, numeracji i bezpośredniego SaveChanges/usunięcia agregatu; SaveChanges obejmuje blokadami także zmienione dzieci. Przy braku zewnętrznej transakcji zapis agregatu otwiera własną. Brak HOLDLOCK na nieistniejącym nagłówku pozwala uniknąć blokady zakresu niezależnych nowych dokumentów. Hierarchię i dowody po audycie opisuje §10.7. RowVersion pozostaje ostateczną kontrolą, również wobec dotychczasowych ścieżek edycji. Istniejące repozytoria dołączają do transakcji koordynatora, jeśli jest aktywna; samodzielnie nadal tworzą i zatwierdzają własną. Dokument, dzieci, historia i wynik lokalnej operacji zatwierdzane są wspólnie. Zdarzenia historii istniejących operacji otrzymują OperationId z jawnego kontekstu backendowego.

Savepoint poprzedza lokalne skutki. Rozpoznana odmowa biznesowa cofa skutki do savepointu i utrwala wyłącznie bezpieczny kod Failed (np. InvoiceConflict/ValidationFailed/InvoiceUnavailable), bez pełnej odpowiedzi walidacyjnej. Zakończona odmowa jest replayowana; świadoma poprawiona operacja wymaga nowego klucza. Nieoczekiwany błąd lub konflikt techniczny cofa całą transakcję, więc retry tego samego klucza nie dubluje zatwierdzonych efektów. Połączenie przerwane po commit rozstrzyga się przez retry i odczyt rejestru. Brak blokad procesu jako gwarancji poprawności. Delegate koordynatora obejmuje wyłącznie lokalne dane: nie wolno wykonywać w nim HTTP KSeF/GUS ani innych zewnętrznych efektów.

### 10.3. Numeracja i operacje trwające

Rezerwacja zachowuje ten sam biznesowy OperationId w rejestrze i InvoiceNumberReservations. Zapis początku online i rezerwacji jest atomowy; operacja pozostaje InProgress. MarkUncertain zachowuje trwałą rezerwację i blokady. Potwierdzona finalizacja/zwolnienie uzupełnia wynik operacji w tej samej lokalnej transakcji co dokument i historia, po uzyskaniu aktualnego RowVersion. Numer KSeF nie jest zgadywany. Istniejące źródło wyniku jest wyłącznie lokalnym kontraktem; rzeczywiste wysyłanie i uzgadnianie wyniku są nadal w etapach 13–15.

Blokada alokacji ma klucz tenant–seria–okres, odpowiadający rzeczywistemu licznikowi (okres 0 dla braku resetu). Różne typy korzystające z tej samej serii dzielą licznik. Nierozstrzygnięta rezerwacja Blocked wstrzymuje dalszą alokację tego licznika, ale nie niezależnych liczników. Cofnięcie zatwierdzenia i operacje numeracji wspólnie blokują nagłówek dokumentu. Odczyt konfiguracji serii utrzymuje blokadę współdzieloną; zmiana administracyjna uzyskuje wyłączną przed sprawdzeniem HasCounters, aby pierwsza rezerwacja nie ścigała się ze zmianą resetu/dezaktywacją. Nie zmieniano formatu, resetów ani wartości istniejących liczników.

Dla rezerwacji sprzed rejestru 3D migracja nie wymyśla hashy, inicjatorów ani historii. Próba użycia takiego OperationId jako nowej operacji jest blokowana kodem LegacyReservationKeyRequiresReconciliation. Istniejąca rezerwacja/numer pozostają zachowane, a jej wiarygodne rozstrzygnięcie nadal działa. Uzgodnienie takich kluczy wymaga analizy konkretnych danych, nie automatycznego usuwania lub rekonstrukcji fikcyjnego requestu.

### 10.4. Prawa i granice 3E / dalszych etapów

Przed odczytem klucza oraz po oczekiwaniu na blokadę wykonywana jest aktualna autoryzacja. Replay ponownie sprawdza prawa przed zwróceniem danych. Fasada Application sprawdza aktywne członkostwo tenanta; zatwierdzanie, cofanie i numeracja korzystają z obecnego TenantPermissionService. Zakres tenantowy jest częścią wszystkich odczytów i blokad. Brak dostępu jest odrzucany przed lookupem operacji. Obecny model pozwala członkom czytać/tworzyć projekty; niezależne uprawnienia i nadpisania Inherit/Allow/Deny pozostają w 3E.

**Nie zmieniono istniejących DTO i tras HTTP.** Obecne endpointy tworzenia/zatwierdzania nadal nie przyjmują OperationId; nie przedstawiać ich jako już idempotentnych. Gotowe i przetestowane komendy Application wymagają podłączenia do docelowych kontraktów i odpowiedzi HTTP w 3E (409 konflikt, informacja o trwaniu, original/current, prawa). Nie dodano endpointów usuwania, kopiowania ani wystawiania. Kopiowanie, anulowanie, zmiana serii z dokumentem zastępczym, kolejka i automaty pozostają we właściwych późniejszych etapach. OperationId identyfikuje operację biznesową; AttemptId dla prób zewnętrznych nie został zastąpiony tym identyfikatorem ani przedwcześnie wdrożony.

Nie tworzono lease formularza, nowego systemu uprawnień, generatorów, rzeczywistego wystawiania, kolejki ani mechanizmu automatycznej rekoncyliacji niepewnego wyniku. Nie zapewniono produkcyjnych pomiarów wydajności ani kompletnej retencji po zamknięciu tenanta. Zakończenie 3D nie oznacza ukończenia etapu 3.

### 10.5. Migracja i wdrożenie

Nowa migracja: 20261130064905_AddSalesInvoiceOperations, z odpowiadającym Designer i aktualnym AppDbContextModelSnapshot. Historyczne migracje 3C i wcześniejsze pozostają bez zmian. Up dodaje pusty rejestr, FK/CHECK/indeksy, bez przekształcania istniejących numerów i bez fikcyjnych operacji. Down dozwolony wyłącznie dla pustego rejestru; przy danych przerywa błędem 51034, aby nie zniszczyć idempotencji i historii wyniku.

Migracja robocza 3D **nie została wykonana**. Według operatora obecna baza kończy się na 20261129194904_AddSalesInvoiceBusinessHistory. Nowy build wymaga nowej migracji; kontrola API odmówi startu do czasu kontrolowanego wdrożenia. Przyszły operator weryfikuje cel i historię, zatrzymuje piszące procesy, wykonuje i weryfikuje backup, testuje na odtworzonej kopii oraz przegląda skrypt. Polecenia wyłącznie jako instrukcja, nie wykonane na roboczej bazie:

```powershell
dotnet ef migrations script 20261129194904_AddSalesInvoiceBusinessHistory 20261130064905_AddSalesInvoiceOperations --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --output '<plik-do-przeglądu.sql>'
dotnet ef database update 20261130064905_AddSalesInvoiceOperations --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
```

Po wdrożeniu sprawdzić historię migracji, integralność FK/CHECK, zachowanie wcześniejszych danych/numerów/liczników oraz start odpowiadającej wersji API. Przy błędzie nie usuwać wpisów rejestru/historii EF; Down nie jest ogólnym rollbackiem bazy zawierającej operacje. Wymagany kontrolowany restore z zabezpieczeniem danych powstałych po backupie.

### 10.6. Weryfikacja i odbiór

Historyczny wynik pierwotnej implementacji, przed audytem P1–P3: 2048 Domain/Application (w tym 15 nowych testów hasha/modelu operacji) + 11 metadanych EF = 2059 jednostkowych/modelowych; SQL: 101 wcześniejszych przypadków z 3B + 26 z 3C + 19 nowych 3D (16 scenariuszy operacji/numeracji i 3 migracji/SQL) = 146. Łącznie 2205 zaliczonych, 0 nieudanych i 0 pominiętych runnera. Czas końcowych przebiegów TRX: unit/model 4,13 s, SQL 68,07 s. Zestaw 101 przypadków nie został zmniejszony. EF has-pending-model-changes potwierdził brak różnic. Końcowy build całego rozwiązania: 0 błędów, 2 dotychczasowe NU1510, 2,54 s (przyrostowy); poprzedni przebieg po przebudowie zmienionych plików również przeszedł. Testy obejmują realny SQL Server LocalDB, współbieżne zadania z niezależnymi DbContext/instancjami koordynatora, replay w nowym procesie systemowym po zatrzymaniu pierwotnego hosta API, utratę członkostwa/roli, usunięcie Draft, różne/same klucze, atomowość, MARS, numerację i migrację z 3C. Nowy xKsef.Tests.OperationReplayProbe jest wyłącznie wykonywalnym narzędziem testu procesu, budowanym przez ProjectReference z ReferenceOutputAssembly=false; nie rejestruje usług aplikacyjnych i nie ładuje konfiguracji roboczej. Akceptuje jedynie nazwę bazy xKsef_Tests_<GUID> na stałym LocalDB, sprawdza DB_NAME/IsLocalDB, nie wykonuje CREATE/DROP/migracji i nie korzysta z usług zewnętrznych.

Fixtures tworzą świeże bazy o losowych nazwach i weryfikują cel przed mutacją. Usuwają wyłącznie bazy utworzone w tym przebiegu; nie enumerują ani nie usuwają wcześniej istniejących baz testowych. Sprzątanie własnych tenantów w bazie fixture uwzględnia FK rejestru. Pakiety NuGet nie zostały zmienione; nowy projekt pomocniczy przywrócono z lokalnego cache z wyłączonym audytem sieciowym. Frontend/Playwright i pełna regresja pozostają w 3F. 3E można rozpocząć dopiero po odbiorze 3D i osobnym zleceniu.

W toku weryfikacji naprawiono deadlock równoległych zatwierdzeń i odczyt kompleksowej konfiguracji serii przez FromSql; blokadę serii pobiera teraz projekcja skalarna, a konfigurację zwykłe EF. Zachowano ukrywanie niedostępnego dokumentu przez KeyNotFoundException. Istniejący test numeracji używa teraz odrębnych kluczy dla celowo zmienionych błędnych żądań: terminalne odmowy są trwale replayowane, więc nie wolno nadawać ich kluczowi nowego znaczenia. Test 3C guardu Down działa na wersji schematu 3C (późniejsze migracje mają osobne kroki Down). Zaktualizowano asercję najnowszej migracji, fixture cleanup, testową jednostkę pracy z wstrzykiwaną awarią oraz fake repozytorium o nowe metody blokady/rozstrzygnięcia. Nie usunięto asercji bezpieczeństwa ani testów.

Ostrzeżenia obserwowane podczas wcześniejszych przebiegów: istniejące CS8765 i CS8602 w integracji/wizualizacji KSeF, CA1416 dla DPAPI w CredentialService i xUnit2031 w manualnych testach GUS. Nowe ostrzeżenia xUnit2031 w dodanych testach poprawiono. Dwa przejściowe MSB3026 wynikały z nałożenia kontroli EF na kopiowanie assembly podczas builda; kopie ponowiono, a finalny build po zakończeniu kontroli nie ma tych ostrzeżeń. Runner zgłasza brak VSTEST_ARTIFACTS_DIRECTORY i prywatny katalog tymczasowy; nie aktualizowano SDK/pakietów. Niepowodzenia pośrednich przebiegów zostały zdiagnozowane i poprawione; wyżej podano wyłącznie faktyczny końcowy wynik. git diff --check: powodzenie; nowe pliki bez trailing whitespace; przegląd dodanych linii/nowych plików nie wykrył literalnych sekretów ani kluczy prywatnych.

Wykonane polecenia końcowe (logi/TRX w prywatnym $env:TEMP/xksef-3d-tests, poza repozytorium):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application' --logger 'trx;LogFileName=3d-unit.trx' --results-directory "$env:TEMP/xksef-3d-tests"
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceOperationMigrationTests' --logger 'trx;LogFileName=3d-sql.trx' --results-directory "$env:TEMP/xksef-3d-tests"
```

### 10.7. Poprawki po audycie technicznym P1–P3 — 30.11.2026

Pierwotna implementacja uzyskała rekomendację C i nie została odebrana. Poniższy opis zastępuje wcześniejsze twierdzenia o gotowości, normalizacji domenowej i kompletności testów awarii. Zachowano specyfikację 2.2 oraz granice 3E; nie zmieniono roboczych baz. Poprawiono wyłącznie nową, jeszcze niewdrożoną migrację 3D, jej Designer i aktualny snapshot.

#### Hierarchia blokad P1 — aktualizacja 3F-C1

Zaakceptowane C1.1–C1.6 dodają pierwszy poziom: transakcyjny applock `xKsef:authorization:{TenantId:N}`, S dla biznesu/replay i X dla zmian autoryzacji. Aktualna hierarchia: **autoryzacja → OperationId → dokumenty → nagłówki U → serie S → liczniki → DML → historia/wynik → COMMIT/ROLLBACK**. Po bramce wymagane są świeże prawa, a po oczekiwaniu na niższe blokady i po SQL zachowano dotychczasowe kontrole. Współdzielona bramka pozostaje własnością rzeczywistej transakcji, również nadrzędnej.

Kontrolowany rodzic deklaruje zasoby przed pracą: wszystkie dokumenty przed wszystkimi nagłówkami, następnie serie i liczniki; GUID w kanonicznym N porównywane ordinalnie, okres liczbowo. Nie wolno dodawać nowego wcześniejszego poziomu po późniejszym. Nie przejmujemy niekontrolowanego rodzica, nie mieszamy transakcji biznesowej i zmieniającej prawa w żadnej kolejności ani nie konwertujemy S→X. Biznes obejmuje jednego tenanta. Administracja serii: **autoryzacja S → tenant U → serie X → konfiguracja**. Zmiana praw: **autoryzacja X → tenant U → członkostwa/nadpisania**. Replay: **autoryzacja S → OperationId → dokument → wynik**. Pełny protokół i granice gwarancji: [C1_AUTHORIZATION_MAINTENANCE.md](C1_AUTHORIZATION_MAINTENANCE.md). Poniższy opis P1 zachowuje względną kolejność dotychczasowych zasobów po nowej bramce.

Obowiązuje kolejność: (1) applock tenant–OperationId, jeżeli ścieżka rozpoczyna operację rejestrowaną; (2) applock tenant–InvoiceId; (3) UPDLOCK/ROWLOCK nagłówka; (4) współdzielona konfiguracja serii, jeśli potrzebna; (5) applock tenant–seria–okres licznika; (6) modyfikacje licznika/rezerwacji i agregatu/dzieci; (7) historia/snapshoty i wynik operacji przed wspólnym COMMIT. Nie wszystkie ścieżki potrzebują wszystkich poziomów. Blokada U nagłówka jest utrzymywana przed pierwszym zapisem dzieci; kolejność fizycznych INSERT/UPDATE/DELETE ustalana przez EF nie pozwala innemu piszącemu wejść pomiędzy te kroki. Zwykłe odczyty READ COMMITTED nie przechowują blokad S między poleceniami jako dodatkowego poziomu hierarchii. Ograniczenia FK/unikalności pozostają aktywne.

| Ścieżka | Kolejność i persystencja |
|---|---|
| Create | Opcjonalny klucz operacji → dokument → próba blokady nagłówka → tożsamość, agregat, dzieci, historia → wynik; brak HOLDLOCK zakresu pustego nagłówka, a tożsamość chronią applock i klucze SQL |
| Zwykły zapis Draft / przeliczenie | Dokument → nagłówek U → przesunięcie ordinali Participants → Lines → zapis agregatu; kontrola RowVersion i rollback obejmują także staging |
| Usunięcie Draft | SaveChanges rozpoczyna/dołącza transakcję → dokument → nagłówek U → odpięcie zachowywanych zatwierdzeń i usunięcie agregatu/dzieci; tożsamość i historia pozostają; stale RowVersion odrzuca usunięcie |
| Approve / Unapprove | Opcjonalny klucz operacji → dokument → nagłówek U → sprawdzenie wersji/rezerwacji → zatwierdzenie lub cofnięcie, snapshot i historia → wynik w tej samej transakcji |
| Reserve online | Klucz operacji → dokument/nagłówek → S/HOLDLOCK serii → licznik → odczyty rezerwacji, aktualizacja licznika i utworzenie rezerwacji → dokument/historia/rejestr |
| MarkUncertain / Resolve | Dokument/nagłówek → odczyt rezerwacji → licznik → dokument/rezerwacja/historia → uzupełnienie wyniku operacji; brak nowego applock OperationId po blokadzie dokumentu |
| Administracja serii | Istniejący tenant U dla przestrzeni nazw/defaultów → X/HOLDLOCK serii przed HasCounters → odczyt liczników → konfiguracja/historia/defaulty; nie pozyskuje dokumentu ani applock licznika |
| Replay | Applock klucza → odczyt wersji/hash/wyniku → aktualny odczyt dokumentu i uprawnień; bez wykonywania skutków i bez konwersji blokady rejestru na zapis |

SalesInvoiceWriteLocks jest wspólnym punktem wejścia. AppDbContext.SaveChanges obejmuje ochroną także bezpośrednie usunięcie oraz zmienione dzieci; przy własnej transakcji blokuje dokumenty w porządku TenantId/InvoiceId. Repozytoria blokują dokument przed wcześniejszym DML stagingu lub odczytami numeracji; ponowne pozyskanie posiadanej blokady jest transakcyjnie reentrantne. Aktualne operacje biznesowe dotyczą jednego dokumentu. Ewentualna przyszła operacja wielu dokumentów musi uzyskać wszystkie ich blokady w tym porządku przed przejściem do serii/licznika. Administracyjna blokada tenanta nie została rozszerzona na zapisy faktur ani numerowanie. Nie ma automatycznego retry po deadlocku.

SQL 1205, 1222 i timeout polecenia są w koordynatorze traktowane jako konflikt techniczny, nie trwała odmowa biznesowa. Transakcja jest wycofywana, a ten sam klucz może zostać ponowiony. Serwis numeracji analogicznie wyłącza ConcurrencyConflict z trwałych Failed. Timeout applock dokumentu zwraca InvoiceOperationInProgress, licznika — ConcurrencyConflict. SqlClient potrafi zgłosić anulowanie sp_getapplock jako SqlException; przy anulowanym tokenie helper przekłada je na OperationCanceledException. Docelowe mapowanie odpowiedzi HTTP pozostaje w 3E.

#### Normalizacja P2 i wersjonowanie P3

SalesInvoiceOperationV1 jawnie wymienia pola Draft i wszystkich zagnieżdżonych struktur, w tym płatności, rozliczeń, kwalifikacji, stron, uczestników, pozycji i kursów. Nie używa domenowego Normalize(), konstrukcji domyślnego modelu, atrybutów/konwerterów JSON ani automatycznej serializacji typu domenowego. Zmiana modelu nie dodaje pola do kontraktu v1. Rodzaje Approve/Unapprove mają jawne Revision; OnlineIssuance — ApprovalId oraz Retry(Cause, DateRevalidated, NumberConflictResolved). Wspólna otoczka zawiera wersję algorytmu, rodzaj, InvoiceId oraz oczekiwane osiem bajtów RowVersion w Base64. TenantId/OperationId określają klucz rejestru; inicjator jest metadanymi objętymi aktualną autoryzacją, nie polem payloadu.

ModelVersion zachowuje surową wartość: 0 nie staje się 2. Null, pusty tekst, pusta kolekcja, brak/domyślny GUID i kolejność elementów pozostają rozróżnione. Currency jest jedynym przycinanym/uppercased tekstem zgodnie z walidacją; null nie jest zastępowany pustym stringiem. Niekompletne struktury, także Participants=null, otrzymują hash bez wywołania Normalize; istniejąca walidacja Application może zapisać kontrolowaną odmowę Failed. Korekta danych z tym samym kluczem zwraca OperationKeyReused, a nie replay poprzedniej odmowy; identyczne błędne dane mogą być replayowane. Nie poluzowano walidacji biznesowej. Decimal/BigInteger zapisuje się dokładnie bez double; skala nie zmienia wartości numerycznej. Klucze obiektów są sortowane ordinalnie, tablice zachowują kolejność. Jawne JsonElement ma własną kanonizację i odrzuca powtórzone klucze; dowolne nowe obiekty CLR nie są automatycznie serializowane do v1.

Compute rozdziela implementacje po literalnej nazwie wersji. Nowy wpis używa aktualnej Version; replay najpierw odczytuje HashVersion wpisu i przekazuje ją do dispatchera. ComputeV1 używa własnego literalnego identyfikatora, nie przyszłej aktualnej wersji. Nieobsługiwana wersja daje UnsupportedHashVersion bez wykonania działania i zmiany wyniku. Dodanie kolejnej wersji wymaga osobnej projekcji/algorytmu i gałęzi dispatchera, zmiany aktualnej Version oraz zachowania całej implementacji i wektorów v1. Nie dodano fikcyjnej v2 ani migracji błędnych hashy: 3D nie było wdrożone.

SalesInvoiceOperationHashTests zawiera pięć literalnych SHA-256: Approve, Unapprove, OnlineIssuance oraz dwa Draft (w tym dokładny BigInteger większy od decimal i ceny/ilości o różnej precyzji). Oczekiwane skróty przygotowano niezależnie przez Node crypto na jawnie określonym, posortowanym JSON; test nie oblicza oczekiwań przez badaną implementację. Wektory, jawna projekcja i odrzucenie obiektu CLR z dodatkowym polem chronią kontrakt przed niezamierzonym rozszerzeniem/serializacją modelu. Nie testowano nieistniejącej produkcyjnej wersji v2; sprawdzono jawny wybór v1 i odmowę nieznanej wersji, również przy istniejącym wpisie SQL.

#### Testy awarii, współbieżności i migracji

SalesInvoiceOperationAuditTests wykorzystuje niezależne DbContext, kontrolowane zatrzymanie stagingu zwykłego Draft i konkurencyjne approve/delete/save. Sprawdza też, że zablokowany dokument nie zatrzymuje tworzenia i aktualizacji innych dokumentów tego samego tenanta. Testy numeracji zachowują równoległość niezależnych liczników, wyścig pierwszej alokacji z resetem serii i rezerwacji z cofnięciem zatwierdzenia. Dodatkowo wykonywane są prawdziwe timeouty applock dokumentu i licznika, anulowanie oczekiwania, SQL LOCK_TIMEOUT=300 (1222) na nagłówku oraz celowo wywołany rzeczywisty deadlock z SQL 1205. Ten ostatni wprowadza odwrócony raw SQL wyłącznie w teście: sprawdza obsługę błędu, nie usprawiedliwia odwróconej kolejności w aplikacji.

Rozszerzony OperationReplayProbe jest osobnym procesem systemowym. Test zabija go przez Process.Kill po zapisie dokumentu/historii wewnątrz niezatwierdzonej lokalnej transakcji, a potem ponawia ten sam klucz. Drugi wariant zabija proces po skutecznym COMMIT przed dostarczeniem odpowiedzi; retry czyta zapisany wynik. Po obu wariantach pozostają jeden dokument, jedno zdarzenie utworzenia i spójny zakończony rejestr. To rzeczywiste przerwanie procesu, bez graceful shutdown. Osobne interceptory symulują IOException przed COMMIT i po faktycznym COMMIT; oba warianty rozstrzyga retry. Nie są one dowodem rzeczywistego zerwania sieci w dokładnym momencie COMMIT ani awarii SQL Server/hosta. Istniejące testy savepointu i MARS pozostają zachowane.

Nowe CHECK dopuszczają ResultKsefStatus=null/0–5 i ResultIssueMode=null/0–5. Testy SQL odrzucają ujemne/nadmierne wartości, błędny Kind, Status, Revision, DocumentStatus, niespójne CompletedAt i ResultInvoiceId, duplikaty oraz obce FK; null pozostaje poprawne. Migracja 3C→3D zachowuje Active/Finalized/Released/Blocked, HoldsNumber, numery, RowVersion, historię i stan licznika (7→8 bez resetu). Down 3D działa przy pustym rejestrze i odmawia przy niepustym (51034). Po Down pustego 3D próba Down 3C z istniejącą historią kończy się 51033, zachowując historię i wersję 3C; poszczególne kroki migracji EF mają własne granice transakcji.

Lokalne komendy Create/Approve/Unapprove nie utrwalają odrębnego początku InProgress: rejestr i efekty commitują razem, awaria przed COMMIT wycofuje całość. Nie wprowadzono workera odzyskiwania lokalnych zadań. OnlineIssuance celowo pozostaje InProgress do wiarygodnego rozstrzygnięcia; domyślne źródło dowodu pozostaje niedostępne, więc może trwać bezterminowo. Wiek rezerwacji nie zwalnia numeru. Zewnętrzny KSeF i jego rekoncyliacja należą do etapów 13–15; HTTP/niezależne uprawnienia do 3E, pełna regresja/UI do 3F. Nie deklarujemy testu produkcyjnej wydajności, zgodności prawnej lub gotowości nowej aplikacji na bazie bez migracji 3D.

#### Końcowa weryfikacja poprawek

| Grupa | Zaliczone | Błędy | Pominięte | Czas TRX |
|---|---:|---:|---:|---:|
| Domain/Application | 2072 | 0 | 0 | łącznie z metadanymi poniżej |
| Metadane EF | 11 | 0 | 0 | unit/model razem: 6,47 s |
| SQL: dotychczasowe 3B/3C + całość 3D | 166 | 0 | 0 | 125,92 s |
| Łącznie | 2249 | 0 | 0 | +44 względem 2205 przed audytem |

Nowe przypadki po audycie: 24 unit/model i 20 SQL (w tym rozszerzenie migracyjnej teorii z 1 do 4 stanów). W SQL zachowano wszystkie wcześniejsze 101+26 przypadków. Końcowy build rozwiązania: 0 błędów, 75,94 s, 5 istniejących ostrzeżeń: 2×NU1510, CS8765, CS8602, xUnit2031. Kontrola model–snapshot: No changes have been made to the model since the last migration. git diff --check: powodzenie. Nowe pliki również sprawdzono pod kątem końcowych białych znaków i konfliktów. TRX w prywatnym katalogu tymczasowym poza repozytorium. Ostrzeżenie runnera o VSTEST_ARTIFACTS_DIRECTORY i zastąpieniu własnych plików wynikowych nie wymagało aktualizacji pakietów.

Pierwszy przebieg SQL poprawek: 158/164, 6 błędów nowych testów. Dwa wykryły SqlException podczas anulowania applock (naprawiono tłumaczenie anulowania). Jeden miał nieskuteczny interceptor diagnostyki deadlocka, zastąpiony sprawdzeniem zachowanego rzeczywistego SqlException 1205 jako przyczyny konfliktu. Trzy błędnie oczekiwały zdarzenia historii każdego zapisu Draft; domena takiego zdarzenia nie generuje. Nowe testy sprawdzają zamiast tego zachowanie jednego zdarzenia utworzenia, wzrost Revision, zapis treści i brak konkurencyjnych skutków. Żadnej dotychczasowej asercji bezpieczeństwa nie usunięto. Pośrednie błędy kompilacji podczas pisania testów/helpera poprawiono przed końcowym przebiegiem. Następnie cała grupa jednostkowa/modelowa i SQL została ponownie uruchomiona i przeszła.

Wykonane polecenia (te same filtry bazowe co pierwotny 3D, obejmujące także nowe przypadki):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application' --logger 'trx;LogFileName=3d-fixes-unit.trx' --results-directory "$env:TEMP/xksef-3d-tests"
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceOperationMigrationTests' --logger 'trx;LogFileName=3d-fixes-sql.trx' --results-directory "$env:TEMP/xksef-3d-tests"
```

Dodatkowo wykonano git diff --check, kontrolę HEAD/status/diff oraz statyczny przegląd bezpieczeństwa fixtures i nowych plików. Testy SQL tworzyły i usuwały tylko własne świeże, zweryfikowane bazy xKsef_Tests_<GUID>. Nie uruchamiano aplikacji na roboczej bazie, migracji roboczych, zewnętrznych integracji, frontendu/Playwright ani pakietu 3E. Brak commit/push. Rekomendacja techniczna: 3D gotowy do ponownego odbioru w określonym zakresie, z zachowanymi wyżej opisanymi ograniczeniami; decyzja odbioru należy do użytkownika.

Pliki zmienione w korekcie względem zastanego, nieodebranego 3D (22, w tym 3 dodatkowe nowe pliki):

- docs/XKSEF_CONTEXT.md
- docs/SalesInvoiceImplementationPlan.md
- xKesf.Application/InvoiceNumbering/InvoiceNumberingService.cs
- xKesf.Application/SalesInvoices/Operations/ISalesInvoiceOperationExecutor.cs
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationV1.cs (nowy)
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperations.cs
- xKsef.Infrastructure/Persistance/AppDbContext.cs
- xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs
- xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberingRepository.cs
- xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs
- xKsef.Infrastructure/Persistance/SalesInvoiceWriteLocks.cs (nowy)
- xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs
- xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs
- xKsef.Infrastructure/Migrations/20261130064905_AddSalesInvoiceOperations.cs
- xKsef.Infrastructure/Migrations/20261130064905_AddSalesInvoiceOperations.Designer.cs
- xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs
- xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationNumberingTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationAuditTests.cs (nowy)
- xKsef.Tests.OperationReplayProbe/Program.cs

## 11. Realizacja 3E — uprawnienia, serwisy aplikacyjne i HTTP

Baza: master, acf02b148160fc505a820da964b0d54b99a0edda, zgodna z odczytem origin/master; początkowy status czysty. 3D zaakceptowany przez użytkownika. Robocza baza celowo pozostaje na 3C; nie otwierano jej ani CredentialService, nie wykonywano migracji roboczych ani KSeF/GUS. Implementacja 3E wymaga nowej migracji. Opis §11 dokumentuje historyczny stan przed poprawkami audytowymi; wyniki końcowe są w §12.6, a ostateczny odbiór 2026-12-01 w §13. 3F nie rozpoczęto.

### 11.1. Kolejność i zrealizowany zakres

1. Analiza specyfikacji 2.2, mapy etapów, istniejących uprawnień, koordynatora i fixtures — wykonana przed implementacją.
2. Rozszerzenie istniejącego modelu uprawnień i jego koniecznej persystencji — zaimplementowane.
3. Egzekwowanie praw w serwisach, wspólne warunki domeny/walidacji, integracja istniejącego rejestru — zaimplementowane.
4. DTO/HTTP, operacje połączone, usuwanie, allowedActions, historia i lekkie statusy — zaimplementowane.
5. Nowe testy, regresja, zgodność modelu i przegląd bezpieczeństwa — wykonane; końcowe wyniki poniżej.

Nie przeniesiono do 3E procesów wystawiania. Batch, utrwalone zaznaczenia i wykluczenia pozostają w późniejszym etapie według §6–7 planu i 3.3.14 specyfikacji. Nie utworzono nieużywanego modelu zadania zbiorczego ani atrap endpointów issue/cancel/retry. Udostępniono podstawową listę SQL z deterministycznym sortowaniem i filtrami, bez przyszłych sum różnych walut i zaawansowanego zaznaczania/UI.

### 11.2. Uprawnienia i aktualność kontroli

TenantPermissionService korzysta z istniejącego ITenantAccessService i nowego readera nadpisań. Inherit=0, Allow=1, Deny=2; brak wiersza oznacza Inherit. Domyślne prawa User: SalesInvoices.Read, SalesInvoices.EditDraft, SalesInvoices.DeleteDraft. Pozostałe wymagają nadania. Admin dziedziczy katalog biznesowy, ale podlega Deny. Read jest warunkiem innych praw dokumentowych; zarządzanie seriami jest uprawnieniem kartoteki, bez wymagania read dokumentów. Katalog zawiera niezależne Approve, Unapprove, Issue, EditOutsideKsef, Cancel, MarginSettlement, Diagnostics i InvoiceNumberSeries.Manage. Zadeklarowanie prawa nie implementuje przyszłego procesu.

Tenant.PermissionsManage wynika z bieżącej roli Admin i nie podlega nadpisaniu biznesowemu ani blokadzie read. API nie pozwala dodać go jako override. Administrator zachowuje zarządzanie tenantem i może ponownie nadać sobie biznesowe prawo; nie przedstawiamy tego jako ochrony przed administratorem. Każdy odczyt polityki korzysta z aktualnego członkostwa/aktywności i danych SQL, nie z roli w JWT. Jednorazowe pobranie pełnego zestawu praw na potrzeby allowedActions nie tworzy trwałego cache.

Core serwisów przyjmuje jawny actorId także przy GET, liście i walidacji. Zapisy przekazują kontrolę praw do istniejącego repozytorium: po oczekiwaniu na wspólną blokadę dokumentu i ponownie przed COMMIT. Brak uprawnienia po SQL wycofuje transakcję; tracker jest czyszczony, aby ponowienie w tym samym scope korzystało z prawdziwego obrazu. Nie wprowadzono tenantowego mutexu dla zwykłych zapisów faktur. Administracja nadpisań współdzieli dotychczasową blokadę administracyjną tenanta z zarządzaniem członkami, reautoryzuje po oczekiwaniu i wymaga RowVersion przy zmianie istniejącego override. Nowy override wymaga braku Version. Wykonawca/czas są backendowe.

Core ISalesInvoiceService zawiera uwierzytelnione operacje składowe. Dla idempotentnego create/approve/unapprove i operacji połączonych wejściem HTTP i zalecanym wejściem procesów backendowych jest ISalesInvoiceOperations. Zwykły zapis/recalculate używa RowVersion; nie utrwala rejestru każdego autosave. Nie wymaga to sesji HTTP w serwisie aplikacyjnym.

### 11.3. Endpointy i kontrakty

| Metoda i trasa | Wymagania |
|---|---|
| GET /api/sales-invoices | Read; page/pageSize, status, currency, sort/descending; filtrowanie i paging SQL |
| GET /api/sales-invoices/{id} | Read; pełny dokument, obliczenia, walidacja, wersja, allowedActions |
| POST /api/sales-invoices | Read + EditDraft; InvoiceId, OperationId, Data |
| PUT /api/sales-invoices/{id} | Read + EditDraft; pełny Draft i Base64 Version |
| DELETE /api/sales-invoices/{id} | Read + DeleteDraft; body z Version; tylko dopuszczalny Draft |
| POST /api/sales-invoices/{id}/approve | Read + Approve; OperationId, Version, Revision |
| POST /api/sales-invoices/{id}/unapprove | Read + Unapprove; OperationId, Version, Revision; blokady rezerwacji pozostają |
| POST /api/sales-invoices/{id}/save-and-approve | Read + EditDraft + Approve; OperationId, Data, opcjonalne Version/Revision dla istniejącego dokumentu; bez Version tworzy dokument o podanym GUID |
| POST /api/sales-invoices/{id}/recalculate | Read + EditDraft; Version; dotychczasowy kalkulator, bez zmiany jego reguł |
| POST /api/sales-invoices/{id}/validate-issuance | Read; nie zmienia dokumentu i nie wystawia faktury |
| GET /api/sales-invoices/{id}/status | Read; lekka projekcja nagłówka i aktywnych przyczyn |
| GET /api/sales-invoices/{id}/operations/{operationId} | Read; tenantowe powiązanie z dokumentem, utrwalony wynik i lekki bieżący status |
| GET /api/sales-invoices/{id}/history | Read; skip/take, metadane zdarzeń bez payloadów snapshotów |
| GET /api/sales-invoices/{id}/history/snapshots/{snapshotId} | Read; pełny niezmienny obraz biznesowy w jawnym DTO |
| GET /api/sales-invoices/{id}/history/compare | Read; before/after jako GUID snapshotów tego samego dokumentu; różnice z mechanizmu 3C |
| GET /api/tenants/{tenantId}/users/{userId}/permissions | Bieżący Admin tenanta; wartości i efektywne prawa oraz wersje |
| PUT /api/tenants/{tenantId}/users/{userId}/permissions/{permission} | Bieżący Admin; Value=Inherit/Allow/Deny i Version istniejącego wiersza |

Zachowano wspólny SalesInvoiceDraftDto jako strukturę edytowalnych danych, oddzielając ją od requestu tworzenia i odpowiedzi operacji. Dane tenanta, wykonawcy, statusów, wyników, uprawnień, historii i numerów nie są sterowane DTO wejściowym. Nowe requesty odrzucają nieznane pola. Token/JWT nie trafia do hashy ani rejestru. GUID/ISO/Base64 i ExactDecimal zachowują dotychczasowe mechanizmy; lokalne konwertery nadają enumom sprzedaży nazwy tekstowe bez zmiany globalnego JSON pozostałych modułów. Dodatkowy transformer OpenAPI odzwierciedla te same enumy oraz finansowe stringi ExactDecimal; CLR starego DTO i numery SQL pozostają stabilne. Nie zmieniono interfejsu React/WPF.

GUID nowych pozycji i uczestników można podać już przy tworzeniu/dodawaniu: pozostają niezmienne przy zapisie i zmianie kolejności. Obce istniejące identyfikatory są odrzucane, a PK SQL zabezpiecza również wyścig lub kolizję między tenantami; nie dochodzi do aktualizacji cudzego wiersza. Zgodność obecnego GUID faktury z tenantem jest sprawdzana przy każdym odczycie/operacji.

### 11.4. Idempotencja, współbieżność i błędy

HTTP korzysta wyłącznie z koordynatora 3D i jego hierarchii blokad. CreateAndApprove=4 i UpdateAndApprove=5 rozszerzają katalog, nie zmieniają znaczenia 0–3. Nowy sales-invoice/v2 jest potrzebny dla jawnych parametrów złożonego zapisu: używa zamrożonej reprezentacji danych v1 i obejmuje rodzaj, oczekiwaną wersję oraz Revision. V1, jego projekcja i pięć literalnych wektorów pozostają dostępne; istniejący wpis wybiera implementację według HashVersion. To rzeczywista nowa wersja, nie fikcyjna historyczna implementacja błędnego algorytmu.

Odpowiedź operacji zawiera OperationId, Replayed, InProgress, Original i Current. First create: 201; ukończenie lub replay: 200; trwająca operacja: 202 i Location, bez udawania wystawienia. Original jest zwięzłym utrwalonym wynikiem z pierwotną wersją/statusami; Current jest aktualnym dokumentem albo null po usunięciu. Replay nie odtwarza usuniętego Draft i ponownie sprawdza aktualne prawa. Odczyt statusu operacji jest lekki i odrębny od pełnego GET dokumentu. Przy bardzo krótkiej lokalnej, jeszcze niezatwierdzonej operacji wpis nie musi być widoczny dla pollingu: bezpieczne ponowienie tego samego żądania rozstrzyga wynik; nie czytamy niezatwierdzonych danych.

Zapis i zatwierdzenie w save-and-approve należą do jednej transakcji/savepointu; odmowa zatwierdzenia nie zapisuje automatycznie Draft. Dla istniejącego dokumentu wymagane są stare Version i Revision; nie nadpisujemy nowszych danych i nie ponawiamy automatycznie konfliktu. Zapis i zatwierdzenie zachowują własne przyrosty rewizji, więc udane UpdateAndApprove zwiększa Revision o 2 względem żądania. Natychmiastowe wystawianie nie jest implementowane, więc nie dodano sztucznej ścieżki wymagającej/omijającej Approve; przyszły wyjątek 3.1.3 pozostaje obowiązującym wymaganiem.

400 oznacza wadliwy request lub niepoprawne dane tworzenia/zapisu, 401 brak uwierzytelnienia, 403 brak bieżącego prawa, 404 niedostępny zasób w tenantcie, 409 konflikt wersji/statusu/idempotencji, 422 niedopuszczalne zatwierdzanie. API zwraca ProblemDetails, stabilny code i traceId, odpowiednio errors/issues. Pierwsze szczegóły walidacji są przekazywane w pamięci, bez archiwizacji pełnych odpowiedzi w rejestrze. Replay zachowuje zapisany wynik/kod; nie odtwarza niearchiwizowanej listy szczegółów pierwszej walidacji. Błąd struktury/model binding przed rejestracją nie tworzy operacji. Niezarejestrowane/wycofane nieoczekiwane błędy można ponowić tym samym kluczem. Obsługa nieoczekiwanych błędów maskuje wyjątek, infrastrukturę i stack trace; zakres handlera/fabryki 400 ograniczono do modułu i nowych tras uprawnień. Istniejące mechanizmy 429/innych modułów nie zostały zastąpione.

### 11.5. allowedActions i historia

Stan edycji/cofnięcia jest współdzielony z agregatem; kwalifikacja zatwierdzenia korzysta z tych samych SalesInvoiceIssuanceRules co rzeczywista operacja i z tego samego obrazu danych. Uzupełnieniem są aktualne prawa i rezerwacje HoldsNumber. Każde wykonanie sprawdza wszystko ponownie, łącznie z wersją; wynik allowedActions jest informacją o przeczytanym stanie, nie rezerwacją operacji. SaveAndApprove wymaga praw i stanu Draft; nowe dane przechodzą walidację po przesłaniu. Przyszłe procesy mają stabilny powód ProcessNotImplemented, zamiast pozornej dostępności.

Historia pozostaje po usunięciu Draft. Snapshot DTO zawiera oryginalne dane, statusy, obliczenia/pozycje/grupy podatkowe, rozliczenie, kwalifikacje z audytem, numery/powiązania, ostrzeżenia i przyczyny. Nie przeliczamy, nie odświeżamy kartotek i nie wystawiamy tych DTO jako XML/PDF. Porównanie korzysta z istniejącego mechanizmu 3C i GUID pozycji. Nie ma endpointu modyfikacji historii. Szczegółowa diagnostyka techniczna i przyszłe artefakty pozostają późniejszym zakresem.

### 11.6. Migracja i bezpieczeństwo środowisk

20261201063612_AddSalesInvoicePermissionsAndCommands dodaje tylko TenantPermissionOverrides oraz rozszerza CK_SalesInvoiceOperations_Kind do 0–5. FK do UserTenants, PK UserId/TenantId/Permission, CHECK 0/1/2, RowVersion. PK jest nieklastrowany, aby zmieścić dopuszczone długości kluczy w limicie SQL Server. Dotychczasowe role dziedziczą prawa bez backfillu; nie przepisano dokumentów, operacji v1, historii, numerów ani liczników. Nowa migracja nie zmienia zaakceptowanych migracji 3C/3D i ich historycznych snapshotów. Down odmawia usunięcia nadpisań lub pozostawienia nowych rodzajów/hashy operacji nieobsługiwanych przez 3D (51035); wymagany kontrolowany restore zamiast kasowania danych.

Robocza baza nadal ma 3C według użytkownika. Nie używano jej do testów i nie stosowano 3D/3E. Kontrola startu API odmówi uruchomienia nowej aplikacji na takim schemacie. Przyszłe wdrożenie wymaga osobnego kontrolowanego procesu, backupu i próby na odtworzonej kopii; poniższy raport nie stanowi zgody na migrację roboczą.

SQL testów: wyłącznie świeże, losowe i zweryfikowane xKsef_Tests_<GUID>, usuwane tylko przez fixture, które je utworzyło. CredentialService testowany tylko przez istniejący prywatny SQLite/moki. TestHost nie wykonuje produkcyjnego Program/API warmup; transporty KSeF/GUS/CredentialService są kontrolowane. Nie uruchomiono live GUS ani Playwright live. Nie zmieniono pakietów, środowiskowych connection stringów, kryptografii, credential storage, UI ani specyfikacji 2.2.

### 11.7. Weryfikacja i odbiór

Końcowy pełny przebieg: 3709/3709, 0 niepowodzeń i 0 pominięć, 3 min 20 s. Obejmuje 593 przypadki Integration i 3116 pozostałych .NET (unit/model/infrastructure/WPF). W tym 48 nowych przypadków: 26 polityki/DTO/OpenAPI, 5 adaptera SQLite, 15 API/konkurencji i 2 migracji SQL. Wszystkie nowe przypadki przeszły. Dodatkowy celowany przebieg SQL 18/18 (17 nowych i istniejący wyścig edycji), 16 s. Nie sumować powtórzeń jako odrębnych testów.

| Grupa | Powodzenie | Niepowodzenie | Pominięte w końcowym runnerze | Czas |
|---|---:|---:|---:|---|
| Pełny xKsef.Tests, z bezpiecznymi SQL quota | 3709 | 0 | 0 | 3 min 20 s |
| GusBirLoginOnlySafetyTests, wyłącznie offline | 13 | 0 | 0 | 104 ms runner / 1,92 s polecenie |
| React/Vitest, 17 plików | 398 | 0 | 0 | 2,07 s runner |
| Playwright, lokalny preview i mockowane API | 164 | 0 | 0 | ok. 5 min 30 s |

Całe rozwiązanie: ostatni build 0 błędów, 4 istniejące ostrzeżenia, 6,87 s; wcześniejsza przebudowa wszystkich dotkniętych projektów 0 błędów, 5 ostrzeżeń, 63,54 s. Istniejące ostrzeżenia: NU1510 w Infrastructure/CredentialService, CS8765 KsefAuthenticationXmlValidator, CS8602 KsefInvoiceXsltTransformer, xUnit2031 w manualnym teście bezpieczeństwa GUS (przy jego przebudowie). Nie aktualizowano pakietów ani niezwiązanego kodu. TypeScript tsc --noEmit i Vite build: powodzenie, 9,60 s polecenie; istniejący warning chunka AG Grid >500 kB. Pozostałe ostrzeżenia środowiskowe: eksperymentalne strip-types Node oraz NO_COLOR/FORCE_COLOR. Diagnostic security scanner frontendu: 3 pliki, 0 wykryć.

Kontrola EF uruchomiona offline przez Infrastructure, bez API i bez połączenia do bazy: No changes have been made to the model since the last migration. git diff --check: exit 0. Dodatkowo 21 nowych plików: brak trailing whitespace i markerów konfliktów. Statyczny przegląd 65 zmienionych/nowych plików i skan typowych kluczy/tokenów: 0 dopasowań; dokumentacja nie zawiera sekretów ani rzeczywistych danych uwierzytelniających. Ostateczny status: 44 M, 21 ??, 0 staged; master/HEAD pozostają acf02b148160fc505a820da964b0d54b99a0edda. Bez commita i push.

Nie uruchomiono 2 rzeczywistych live GUS i 5 Playwright live korzystających z roboczego środowiska. To świadome wyłączenie zakresu, nie sukces ani pominięcie w liczniku uruchomionego runnera. SQL quota włączono wyłącznie przez istniejący GusQuota.Sql.runsettings: nowe własne bazy LocalDB, bez rzeczywistych wywołań GUS. Żaden przebieg nie korzystał z roboczych baz xKsef/CredentialService.

Pośrednie wyniki nie były zielone. Pierwszy pełny przebieg: 3562/3697, 122 błędy, 13 wyłączonych domyślnie SQL quota; przyczyny obejmowały brak JSON_VALUE w starej fixture SQLite, oczekiwania starego kontraktu/400 zamiast 422 i historyczne metadane. Poprawki fixture/kontraktów opisuje §11.8. Następne przebiegi ujawniły rzeczywisty deadlock odczytu split SELECT, wariant anulowania SqlClient oraz test wymagający wcześniejszego przeplatania SELECT z zapisem; wszystkie te przypadki naprawiono bez usuwania asercji integralności. Nowe testy operacji połączonej skorygowano do istniejącej reguły unieważniania kwalifikacji i dwóch przyrostów Revision. W części przebiegów istniejące testy WPF miały niestabilne błędy schowka/focus; nie modyfikowano ich ani kodu WPF, w ostatnim pełnym przebiegu wszystkie przeszły. Pierwsze npm test w sandboxie otrzymało EPERM przy uruchomieniu git przez scanner; ponowienie z uprawnieniami wykonania przeszło bez zmian kodu/pakietów. Końcowy wynik powyżej pochodzi z ponownej pełnej regresji po ostatniej zmianie helpera anulowania.

Główne wykonane polecenia (TRX/logi w prywatnym TEMP poza repozytorium):

~~~powershell
git branch --show-current
git rev-parse HEAD
git status --short
git diff
git ls-remote origin refs/heads/master
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
dotnet test xKsef.Tests/xKsef.Tests.csproj --settings xKsef.Tests/GusQuota.Sql.runsettings --no-build --no-restore --logger 'console;verbosity=minimal' --logger 'trx;LogFileName=3e-acceptance.trx' --results-directory "$env:TEMP/xksef-3e-tests"
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore --filter 'FullyQualifiedName~GusBirLoginOnlySafetyTests'
# W xKsef.Web:
npm test
npm run build
npm run test:e2e
# W katalogu głównym:
git diff --check
git status --short
~~~

Wykonano też celowane filtry polityki/metadanych, API/migracji, anulowania oraz 15 samodzielnych powtórzeń poprzedniego testu wyścigu do diagnostyki; nie zastępują one końcowego pełnego przebiegu. Pliki TRX zachowano poza repozytorium. W chwili tego historycznego przebiegu pakiet 3E był gotowy do przeglądu; późniejsze poprawki opisano w §12, a ostateczny odbiór w §13. 3F i dalszych procesów nie rozpoczęto. Nie należy uruchamiać nowej aplikacji na roboczym schemacie 3C; wdrożenie migracji 3D/3E wymaga osobnego kontrolowanego działania operatora.

### 11.8. Zmiany istniejących testów i ograniczenia

Istniejące asercje danych, wersji, rollbacku, izolacji tenantów, rezerwacji i liczby zapisów pozostają. Adapter żądań BrowserAuthenticationFixture opakowuje stare dane create w jawny request InvoiceId/OperationId/Data, a testowy reader odczytuje Current z odpowiedzi operacji. To zmiana kontraktu HTTP, nie ukrywanie niepoprawnego wyniku. Biznesowe odmowy zatwierdzania mają teraz 422 zamiast 400; wadliwe dane zwykłego create/update nadal 400. Test braku uprawnienia zatwierdzania oczekuje niezależnego Approve zamiast Issue. Mocki otrzymały nowe porty/signatury, a metadane testowe uwzględniają faktycznie istniejące migracje 3C/3D/3E.

Pełna regresja ujawniła starszą lukę SQLite: CHECK historii 3C używa JSON_VALUE i TRY_CONVERT, których adapter nie implementował. Dodano deterministyczne lokalne funkcje dla używanych ścieżek skalarnych i GUID oraz 5 przypadków ochrony CHECK; nie usuwano ograniczeń, FK ani testów. Fixture historycznej migracji VAT zasila dawną tabelę Tenants przez parametr SQL zamiast bieżącej encji z nowszą kolumną. Nie modyfikowano historycznej migracji.

Nowe testy: 26 przypadków polityki/DTO/OpenAPI, 15 przypadków API/współbieżności/utraty praw oraz 2 migracji SQL i 5 adaptera SQLite. Obejmują również atomowe create-and-approve i update-and-approve, rollback niepoprawnego zatwierdzenia, replay i stale version. Odmowa prawa przed blokadą i po SQL przed COMMIT ma osobne warianty; oba sprawdzają rollback wersji/danych/historii i poprawny retry w tym samym scope. Diagnostyczny observer wyjątku w fixture nie obsługuje ani nie zmienia odpowiedzi; test wyścigu nadal wymaga dokładnie jednego 200 i jednego 409.

Ograniczenia: implementacja API zmienia kontrakt tworzenia, zatwierdzania oraz reprezentację enumów zgodnie z zaakceptowanymi decyzjami; przyszły formularz musi używać nowych kontraktów. Pełne odpowiedzi/szczegóły pierwszej walidacji nie są archiwizowane. Polling lokalnej niezakończonej transakcji może nie widzieć jej wpisu. Prawa przyszłych procesów nie oznaczają ich implementacji. Brak wdrożenia na roboczą bazę, potwierdzenia podatkowego/FA(3) i realnego KSeF/GUS. Historyczny brak odbioru z §11 zastępuje ostateczna akceptacja z §13. 3F pozostaje nierozpoczęty.


Zapis Draft sprawdza teraz bieżący RowVersion pod już pozyskaną blokadą nagłówka, przed stagingiem ordynatów i zapisem kolekcji. To dodatkowa ochrona poprawnego 409 przed możliwym wcześniejszym błędem ograniczenia podrzędnego. Test opóźnionego zapisu sprawdza zachowanie danych zwycięzcy i brak nowej historii po konflikcie. Zwykłe autosave Draft nadal nie tworzy zdarzenia historii dla każdego zapisu (reguła 3C).

Nie zmieniono dotychczasowej konserwatywnej reguły kwalifikacji: zmiana danych wcześniej potwierdzonego projektu może unieważnić potwierdzenia. Save-and-approve nadal podlega temu walidatorowi i zwraca 422 z rollbackiem. Test pozytywnej aktualizacji uzupełnia niekompletny Draft i jawnie potwierdza jego kwalifikacje; nie omija istniejących zasad. Dalsza precyzja reguł kwalifikacji/kalkulatora pozostaje odpowiednim kolejnym etapem.

Uzupełnienie hierarchii odczytów po regresji 3E: observer testowy potwierdził SqlException 1205 opakowany przez SqlServerExecutionStrategy w GetAsync/PopulateSplitIncludeCollectionAsync. Był to cykl odczytu split SELECT z zapisem; sama kontrola wersji przed DML nie rozwiązywała tego przypadku. Nie zmieniono asercji 200/409 ani nie dodano retry.

Odczyt pełnego agregatu bez transakcji nadrzędnej rozpoczyna krótką transakcję READ COMMITTED i pobiera Shared applock tenant–InvoiceId przed dowolnym SELECT nagłówka/dzieci. Trzyma go do końca całego obrazu. Czytelnicy tego samego dokumentu mogą działać równolegle; piszący używa tego samego zasobu w trybie Exclusive przed nagłówkiem U. Nie ma globalnej blokady tenanta ani zmian RCSI/ustawień bazy. Odczyt wewnątrz istniejącej transakcji pobiera od razu Exclusive i nagłówek U, ponieważ ta transakcja może następnie zapisywać; nie występuje upgrade Shared→Exclusive. Transakcje koordynatora zachowują wcześniejszy poziom OperationId→InvoiceId. Lekki status/lista nie wczytują kolekcji i nie uzyskują tej dodatkowej blokady agregatu.

Testy SQL kontrolują zatrzymany odczyt, drugi równoległy odczyt, oczekujący zapis i kompletność zwróconego obrazu. Osobny test anuluje odczyt oczekujący na zapis i sprawdza poprawny kolejny odczyt po COMMIT. Historyczny opis §10 odzwierciedla wcześniejszy odbiór 3D; niniejsze uzupełnienie jest aktualną zasadą dla pełnych odczytów w 3E.

Test SalesInvoiceSplitReadRetriesWhenAWriterCommitsBetweenHeaderAndChildren z poprzedniej implementacji czekał na COMMIT piszącego przed zwolnieniem bramki odczytu. Nowa synchronizacja celowo uniemożliwia takie przeplatanie. Test przemianowano na SalesInvoiceSplitReadKeepsCompleteImageAndDelaysConcurrentWriter: sprawdza kompletny stary obraz, oczekiwanie piszącego, a po jego COMMIT zachowuje wszystkie wcześniejsze asercje końcowych cen/sum/revision. Nie osłabiono spójności odczytu ani sprawdzania końcowego zapisu. Nie zmieniono ochronnego guardu testu globalnego cleanup sesji.

SqlClient w rzeczywistym teście anulowania licznika zgłosił również InvalidOperationException podczas wysyłania RPC (ExecuteFlush), zamiast wcześniej obserwowanego SqlException. Wspólny helper tłumaczy oba warianty na OperationCanceledException wyłącznie przy rzeczywiście anulowanym tokenie. Zachowano oryginalną asercję anulowania, brak wpisu operacji/rezerwacji/licznika oraz retry tego samego klucza.

### 11.9. Pliki do przeglądu

44 pliki zmodyfikowane (M), 21 nowych (N, untracked); żadnych zmian staged. Wszystkie pozostawiono do przeglądu, bez commita/push. Pełny manifest:

```text
 M XKsef.Domain/SalesInvoices/Operations/SalesInvoiceOperation.cs
 M XKsef.Domain/SalesInvoices/SalesInvoice.cs
 M docs/SalesInvoiceImplementationPlan.md
 M docs/XKSEF_CONTEXT.md
 M xKesf.Application/SalesInvoices/History/ISalesInvoiceHistoryReader.cs
 M xKesf.Application/SalesInvoices/ISalesInvoiceRepository.cs
 M xKesf.Application/SalesInvoices/Operations/ISalesInvoiceOperationExecutor.cs
 M xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs
 M xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperations.cs
 M xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs
 M xKesf.Application/SalesInvoices/SalesInvoiceService.cs
 M xKesf.Application/Tenants/ITenantPermissionService.cs
 M xKsef.Api/Controllers/SalesInvoicesController.cs
 M xKsef.Api/ExceptionHandlers/SalesInvoiceExceptionHandler.cs
 M xKsef.Api/Program.cs
 M xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs
 M xKsef.Contracts/SalesInvoices/SalesInvoiceFa3Contracts.cs
 M xKsef.Infrastructure/DependencyInjection.cs
 M xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs
 M xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceHistoryReader.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs
 M xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs
 M xKsef.Infrastructure/Tenants/TenantPermissionService.cs
 M xKsef.Tests/Application/SalesInvoiceApprovalTests.cs
 M xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs
 M xKsef.Tests/Infrastructure/FourVatCalculationModelTests.cs
 M xKsef.Tests/Infrastructure/SqliteTestSchema.cs
 M xKsef.Tests/Infrastructure/SqliteTestSchemaTests.cs
 M xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs
 M xKsef.Tests/Infrastructure/TenantPermissionServiceTests.cs
 M xKsef.Tests/Integration/BrowserAuthenticationFixture.cs
 M xKsef.Tests/Integration/FourVatCalculationTests.cs
 M xKsef.Tests/Integration/InvoiceNumberSeriesTests.cs
 M xKsef.Tests/Integration/InvoiceNumberingTests.cs
 M xKsef.Tests/Integration/SalesInvoiceApprovalTests.cs
 M xKsef.Tests/Integration/SalesInvoiceBankAccountTests.cs
 M xKsef.Tests/Integration/SalesInvoiceFa3Tests.cs
 M xKsef.Tests/Integration/SalesInvoicePaymentTests.cs
 M xKsef.Tests/Integration/SalesInvoiceSettlementTests.cs
 M xKsef.Tests/Integration/SalesInvoiceSnapshotTests.cs
 M xKsef.Tests/Integration/SalesInvoiceTests.cs
 M xKsef.Tests/Integration/SalesInvoiceUnapprovalTests.cs
?? XKsef.Domain/Tenants/TenantPermissionOverride.cs
?? xKesf.Application/SalesInvoices/ISalesInvoiceReadRepository.cs
?? xKesf.Application/SalesInvoices/SalesInvoiceIssuanceRules.cs
?? xKesf.Application/SalesInvoices/SalesInvoiceReadService.cs
?? xKesf.Application/Tenants/ITenantPermissionAdministrationService.cs
?? xKesf.Application/Tenants/TenantPermissionPolicy.cs
?? xKsef.Api/Controllers/SalesInvoiceApiConfiguration.cs
?? xKsef.Api/Controllers/SalesInvoiceEnumSchemaTransformer.cs
?? xKsef.Api/Controllers/TenantPermissionsController.cs
?? xKsef.Contracts/SalesInvoices/SalesInvoiceOperationContracts.cs
?? xKsef.Contracts/SalesInvoices/SalesInvoiceWireEnums.cs
?? xKsef.Contracts/Tenants/TenantPermissionContracts.cs
?? xKsef.Infrastructure/Migrations/20261201063612_AddSalesInvoicePermissionsAndCommands.Designer.cs
?? xKsef.Infrastructure/Migrations/20261201063612_AddSalesInvoicePermissionsAndCommands.cs
?? xKsef.Infrastructure/Persistance/Configuration/TenantPermissionOverrideConfiguration.cs
?? xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceReadRepository.cs
?? xKsef.Infrastructure/Tenants/TenantPermissionAdministrationService.cs
?? xKsef.Infrastructure/Tenants/TenantPermissionOverrideReader.cs
?? xKsef.Tests/Application/TenantPermissionPolicyTests.cs
?? xKsef.Tests/Integration/SalesInvoice3EMigrationTests.cs
?? xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs
```

## 12. Poprawki po audycie 3E — realizacja zaakceptowanych wariantów B

Stan początkowy: master, acf02b148160fc505a820da964b0d54b99a0edda, 44 M / 21 nowych / 0 staged, bez usunięć. W chwili rozpoczęcia poprawek użytkownik zaakceptował sposób rozwiązania A01–A05, bez odbioru implementacji; ostatecznie zaakceptował całość 2026-12-01 (§13). Opis §11 i jego manifest/wyniki dokumentują stan przed tymi poprawkami. Wyniki końcowej weryfikacji poprawek podano w §12.6; 3F nie rozpoczęto. Robocza baza nadal celowo ma schemat 3C i nie jest używana przez narzędzia/testy.

### 12.1. A01 — lokalne savepointy i granica jednostki pracy

Znalezisko: przy dołączeniu do transakcji nadrzędnej odmowa autoryzacji po SQL nie cofała SQL, a samo Clear trackera nie zapobiegało COMMIT przez wywołującego. Zaakceptowany wariant B: lokalny savepoint dla każdej mutacji. Wspólny SalesInvoicePersistenceScope obejmuje Add/Save/Delete/Unapprove, a przez Save również Approve i Recalculate. Own transaction jest zatwierdzana przez helper; w transakcji nadrzędnej powstaje unikalny 32-znakowy savepoint. Kolejność zasobów pozostaje operation key (gdy dotyczy) → dokument → nagłówek U → zależne dane. SAVE TRANSACTION nie wprowadza dodatkowej blokady danych.

Wyjątek, w tym anulowanie, uruchamia sprzątanie z CancellationToken.None. Przy XACT_STATE()=1 następuje rollback do checkpointu i selektywne odłączenie grafu tej faktury wraz z własną historią/obrazami; inne śledzone zasoby pozostają. W razie braku możliwości bezpiecznego rollbacku następuje przerwanie całej transakcji, zamknięcie/dispose rzeczywistego połączenia i dispose kontekstu. Nie opieramy ochrony COMMIT tylko na fladze lub zalogowaniu wyjątku. Właściciel musi wtedy porzucić cały scope.

SaveChanges zapisuje cały kontekst, dlatego helper odmawia rozpoczęcia mutacji przy niezapisanych zmianach innych zasobów: pozostawia je w trackerze, ale nie dołącza do nieudanej faktury. Można je wcześniej zapisać w tej samej transakcji lub użyć oddzielnej jednostki pracy. Wcześniejsze poprawne SQL pozostaje po skutecznym rollbacku lokalnym. Dla SQL Server również przy MARS używane są jawne savepointy, tak jak w istniejącym koordynatorze: SupportsSavepoints=false dotyczy automatycznych checkpointów EF, a nie zakazu jawnego SAVE TRANSACTION. Kod repozytorium nie utrzymuje otwartego readera między poleceniami. Nieobsługiwany checkpoint innego providera jest odrzucany przed DML; błąd utworzenia/rollbacku jawnego checkpointu SQL powoduje porzucenie całej transakcji. Nie deklarujemy wsparcia dowolnych jednoczesnych aktywnych batchy MARS. Savepointy koordynatora 3D i operacji składowych mają odrębne nazwy, zachowując atomowość save-and-approve.

### 12.2. A02 — wspólny kontrakt błędów tenantowych

Znalezisko: tekstowe 400 dla złego nagłówka i 500 dla znanego konfliktu serii. Zaakceptowany wariant B obejmuje cały wspólny TenantAuthorizationFilter. Dla uwierzytelnionego żądania błędny/brakujący X-Tenant-Id zwraca application/problem+json, status=400, title, code=InvalidTenantHeader i traceId. Uwierzytelnianie (401), 403 i kontrola członkostwa pozostają bez zmian. SalesInvoiceExceptionHandler mapuje InvoiceNumberSeriesConflictException na 409, zachowując jego dotychczasowy code (domyślnie ConcurrencyConflict). Nie zmienia się kontrakt niezwiązanych błędów. React i WPF są weryfikowane pod kątem kompatybilności; nie zmienia się zachowania ani wyglądu UI.

Przegląd wszystkich użyć wspólnego filtra obejmuje SalesInvoices, Invoices, InvoicePdf, InvoiceImport, Contractors, InvoiceNumberSeries, KsefTest oraz oznaczone akcje KsefAuthentication. Testy HTTP błędnych nagłówków bezpośrednio obejmują cztery rodziny (sprzedaż, odczyt faktur, kontrahenci, serie); pozostałe przeanalizowano jako użytkowników tego samego filtra, bez rzeczywistych wywołań integracji. Istniejące metody WPF korzystają z EnsureSuccessStatusCode lub odczytu ProblemDetails z bezpiecznym fallbackiem; nowe testy kompatybilności używają transportu w pamięci, a pełna regresja obejmuje wcześniejsze testy klientów.

### 12.3. A03 — odczyty bez zbędnych kolekcji i bez cache praw

Znalezisko: pełna historia/defaulty serii dla samego IsActive oraz zbędne powtórzenie tych samych kontroli przy mapowaniu DTO. Zaakceptowany wariant B: IsActiveAsync jest pojedynczym tenantowym AnyAsync bez Include; wykorzystywany przez walidację, allowedActions i przygotowanie projektu. List/ToDto korzystają z jednego świeżego zestawu praw w danym punkcie decyzyjnym zamiast powtarzania sprawdzenia Read tuż przed pobraniem tego zestawu. Kontrole na wejściu/wyjściu core, po oczekiwaniu na blokadę, po SQL, przed COMMIT i przy replay pozostają. Nie ma cache między żądaniami. Nie zmieniono indeksów, schematu ani OFFSET; pozostają przyszłe pomiary planów wykonania na reprezentatywnej skali. Akcji per wiersz nie dodano.

Pomiar przed zmianą: lista 13, szczegóły 27, allowedActions/DTO 11, aktywność serii 4 polecenia EF SQL. Po zmianie odpowiednio: **11, 22, 6, 1**. Test `SalesInvoice3EQueryMeasurementsUseTheSameInvoiceAndControlledSqlContext` używa takiej samej kontrolowanej faktury z aktywną serią; pierwszy pomiar wykonano przed zmianą kodu Application. Nie jest to wcześniejszy szacunek statyczny 11 (który pomijał obsługę sesji). Lista i szczegóły są rzeczywistymi żądaniami HTTP z sesją; allowedActions/DTO mierzy mapowanie wcześniej odczytanego dokumentu, a nie cały GET. Interceptor liczy polecenia EF, nie liczy natywnych applocków ani BEGIN/COMMIT. To pomiar liczby poleceń dla tego scenariusza, nie benchmark czasu/przepustowości ani gwarantowany limit zapytań.

### 12.4. A04 — trwałość hashy, prawdziwe OpenAPI i rzeczywiste oczekiwania SQL

Zaakceptowany wariant B: literalne wektory v2, wygenerowany dokument OpenAPI, obserwacja rzeczywistych oczekiwań DMV i konkurencyjna zmiana serii. Algorytmy v1/v2 i dotychczasowe wektory v1 nie są zmieniane. Obserwator SQL testów wymaga nazwy własnej bazy xKsef_Tests_<GUID>, sprawdza realny WAIT/CONVERT na APPLICATION X albo konkretną sesję LCK_M_*, ma timeout 10 s i krótko odpytuje DMV. Upływ czasu sam nie pozwala zaliczyć testu. Zadania są zwalniane i kończone przed kontrolą stanu końcowego.

Test `SalesInvoice3EGeneratedOpenApiMatchesRealWireEnumsAndOperationContracts` pobiera `/openapi/v1.json` z testowego hosta skonfigurowanego z rzeczywistym generatorem i transformerem produkcyjnym. Sprawdza schematy, tekstowe wartości enumów, nullable, dokładne decimal, endpointy i rzeczywistą serializację DTO. Host nie uruchamia produkcyjnego Program ani migracji roboczej bazy. Test ujawnił błąd generatora .NET 10 przy opcjonalnym parametrze `Guid OperationId = default`: eksport próbował serializować null jako Guid. Usunięto domyślność parametru głównego konstruktora `ApproveSalesInvoiceRequest`, dodając jawny JsonConstructor oraz zachowując kompatybilny konstruktor dwuargumentowy z Guid.Empty. Dotychczasowa walidacja żądania nadal odrzuca brak poprawnego OperationId. Projekt testowy dopuszcza namespace interceptorów generatora OpenAPI; bez zmiany pakietów lub konfiguracji środowiska.

Test równoległej zmiany serii czeka na rzeczywistą blokadę odczytu konkretnej sesji SQL, zwalnia zapis konfiguracji i weryfikuje zakończenie obu zadań, `ActiveSeriesRequired`, niezmieniony Draft/wersję oraz izolację tenantów. Pozytywny wynik dotyczy tego scenariusza; nie dowodzi wyeliminowania wszystkich możliwych deadlocków.

#### Niezależne wektory v2

Test `FrozenV2MatchesIndependentCombinedCommandVectors` przechowuje pięć literalnych oczekiwanych SHA-256. Dane: InvoiceId `c8d7dc3f-60a1-4d26-a218-52fb72d0a0ed`; nowy Draft z liczbowymi zerami dla ModelVersion/Kind/VatMethod/GlobalDiscountBasis/PdfLanguage, Currency="PLN". Pola IssuePlace, SaleDateMode, SalePeriod, Participants, Fa3, NumberSeriesId, PlannedIssueDate, SaleDate, GlobalDiscount, Notes, Seller, Buyer, Lines, ExchangeRates i Details mają null; ostatni wariant zmienia tylko Participants na []. Kind=4 oznacza CreateAndApprove, Kind=5 SaveAndApprove. ExpectedVersion jest base64 wskazanych bajtów lub null.

| Kind | Revision | ExpectedVersion (hex) | Participants | SHA-256 v2 |
|---|---:|---|---|---|
| 4 | 0 | null | null | BC291B245C8A18C2E98223486F741917C1AB822491643CF3A4E94FED50DFAD38 |
| 5 | 42 | 0001020304050607 | null | D76450DDCEE55C783B97D1870C7B1F6305622421E5EA1D02DE3EDA62C35814DE |
| 5 | 43 | 0001020304050607 | null | E523911E5378248DCC3CD5F36156AA7A0CAB6E0BD96774D739B31812552004E9 |
| 5 | 42 | 0101020304050607 | null | CB0F41907BC28BB8DEB3A1EE96A479ADB4DF1455DFEBDAAEEA56B0BEFCC044E5 |
| 4 | 0 | null | [] | 021C845ACEC8F7542E392E086AA24B03CED5F81F3FB0F730C7CBC19E70D0987A |

Niezależna weryfikacja wykonana w Node.js, bez wywołania produkcyjnego hashera, według poniższego przepisu. Klucze sortowane porządkowo, brak spacji, kodowanie UTF-8; stałe liczby całkowite unikają różnic formatowania decimal. Wewnętrzny envelope zawsze ma Kind=0; rodzaj operacji połączonej i revision są w zewnętrznym preimage v2. Poniższy skrypt pozwala odtworzyć wszystkie pięć wartości:

```js
const crypto = require('node:crypto');
const canonical = v => v === null — 'null' : Array.isArray(v)
  — '[' + v.map(canonical).join(',') + ']'
  : typeof v === 'object'
    — '{' + Object.keys(v).sort().map(k => JSON.stringify(k) + ':' + canonical(v[k])).join(',') + '}'
    : JSON.stringify(v);
const sha = s => crypto.createHash('sha256').update(s, 'utf8').digest('hex').toUpperCase();
const draft = {ModelVersion:0,Kind:0,VatMethod:0,GlobalDiscountBasis:0,PdfLanguage:0,Currency:'PLN'};
for (const key of ['IssuePlace','SaleDateMode','SalePeriod','Participants','Fa3','NumberSeriesId',
  'PlannedIssueDate','SaleDate','GlobalDiscount','Notes','Seller','Buyer','Lines','ExchangeRates','Details']) draft[key] = null;
for (const [kind,revision,hex,empty] of [[4,0,null,false],[5,42,'0001020304050607',false],
  [5,43,'0001020304050607',false],[5,42,'0101020304050607',false],[4,0,null,true]]) {
  const parameters = {...draft, Participants: empty — [] : null};
  const inner = {Version:'sales-invoice/v1',Kind:0,InvoiceId:'c8d7dc3f-60a1-4d26-a218-52fb72d0a0ed',
    ExpectedVersion:hex === null — null : Buffer.from(hex,'hex').toString('base64'),Parameters:parameters};
  console.log(sha('sales-invoice/v2|' + kind + '|' + revision + '|' + sha(canonical(inner))));
}
```

### 12.5. A05 — zaakceptowane założenia skali

Około 10 000 tenantów, 10 000 użytkowników, 100–10 000 faktur rocznie na tenant. Teoretyczny wspólny górny zakres 100 mln rocznie nie jest pomiarem ani gwarancją przepustowości. Przeszukano dokumentację; jedyne aktualne twierdzenie o limicie 1200 zastąpiono w kontekście. Historyczne wyniki i teksty pozostają bez zmian. Nie dodano indeksów/migracji na podstawie tych założeń.

### 12.6. Weryfikacja poprawek i ograniczenia

Końcowa pełna regresja po dostosowaniu jawnych savepointów MARS: **3744/3744, 0 błędów, 0 pominięć, 3 min 29 s**. Obejmuje 621 przypadków Integration i 3123 pozostałe .NET, w tym bezpieczne opt-in SQL quota. Dodatkowy celowany przebieg jawnych checkpointów MARS/SQL doomed: 4/4, 0 błędów/pominięć, 5 s; nie sumować powtórzeń. GUS offline safety: 13/13 (132 ms), React/Vitest: 400/400 w 17 plikach (2,52 s runnera), TypeScript/Vite: poprawne (Vite 1,14 s, całe polecenie około 10 s), Playwright: 164/164 (5,9 min), bez błędów i pominięć. Względem początku poprawek dodano **35 przypadków .NET** (28 SQL, 5 hash v2, 2 WPF) i **2 React**. EF has-pending-model-changes: brak różnic po końcowym buildzie; działa przez fabrykę projektową bez połączenia z bazą. Końcowy build całego rozwiązania: **0 błędów, 4 znane ostrzeżenia (2 NU1510, CS8765, CS8602), 1 min 25,42 s**.

Końcowy git diff --check: kod 0, bez komunikatów. Osobno sprawdzono whitespace nowych plików: 0 ustaleń. Kontrola 78 plików całego 3E nie wykazała wzorców kluczy prywatnych, JWT, kluczy AWS/GitHub ani literalnych przypisań sekretów; diagnostyka frontendowa także bez ustaleń. To kontrola zawartości zmian, nie certyfikat bezpieczeństwa całego systemu. W chwili tej weryfikacji HEAD wskazywał acf02b148160fc505a820da964b0d54b99a0edda na master. Wszystkie A01–A05 zrealizowano i zweryfikowano w opisanym zakresie. Po tej regresji 3E było gotowe do końcowego przeglądu, bez commita/push. **Ostateczna akceptacja użytkownika: 2026-12-01 (§13)**. 3F nie rozpoczęto.

Polecenia (wyniki TRX/logi przechowywane poza repozytorium, w prywatnym katalogu TEMP/xksef-3e-fixes):

```text
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet test xKsef.Tests/xKsef.Tests.csproj --settings xKsef.Tests/GusQuota.Sql.runsettings --no-build --no-restore
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore --filter FullyQualifiedName~GusBirLoginOnlySafetyTests
npm test                         # w xKsef.Web
npm run build                    # tsc --noEmit && vite build
npm run test:e2e                  # lokalny preview, mockowane API
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
git diff --check
```

Diagnostyka pośrednia (nie są to końcowe wyniki): pierwszy test tworzenia błędnie przenosił Id pozycji z innego dokumentu; poprawiono dane testowe na nowe Id, bez poluzowania walidacji. Test WPF wymagał syntetycznego access tokena w kontekście żądania; transport pozostaje w pamięci. Nowy generator OpenAPI początkowo wymagał namespace interceptorów (CS9137); następnie wykrył rzeczywisty błąd domyślnego Guid opisany w §12.4. Resolver testowy uzupełniono o prawidłowe oneOf, obok anyOf. Test uszkodzonej transakcji odczytuje faktyczne XACT_STATE=-1 przez reader przed błędem batch-end 3998 i automatycznym rollbackiem SQL Server: ExecuteScalar drenował batch i nie oddawał wyniku, a GetInt32 wymagał zamiany na Convert.ToInt32, gdyż SQL zwraca Int16. Żadna z tych korekt obserwacji nie usuwa sprawdzenia niemożności COMMIT i końcowego stanu danych.

Pierwsza pełna regresja: 3743/3744, 1 błąd, 0 pominięć, 4 min 17 s. Ujawniła nową zbyt szeroką odmowę MARS w helperze, sprzeczną z istniejącą obsługą jawnych checkpointów SQL Server. Zachowano bez zmian istniejący test `SalesInvoiceOperationBusinessFailureAfterWriteUsesSavepointAndPersistsOnlyFailedOutcome` dla MARS=false/true i poprawiono helper. Nowy test MARS sprawdza realny rollback po SQL, COMMIT wcześniejszej pracy i brak dokumentu/historii. Nie zmieniano istniejących oczekiwań idempotencji.

Wcześniejsza pełniejsza przebudowa raportowała znane NU1510 (dwa projekty), CS8765 (XmlValidator), CS8602 (Xslt), xUnit2031 (test manual safety). Dodatkowe ostrzeżenia narzędzi: Node experimental strip-types, duży chunk AG Grid, NO_COLOR/FORCE_COLOR Playwright oraz fallback VSTEST_ARTIFACTS_DIRECTORY. Pakietów nie aktualizowano. Poprawiono mieszane końce linii repozytorium; nie zmienia to działania kodu.

Bezpieczeństwo: SQL wyłącznie w bazach xKsef_Tests_<GUID> na LocalDB, sprawdzane IsLocalDB/DB_NAME i własność fixture; SQLite izolowane. Fixtures odrzucają rzeczywisty CredentialService i operacje integracji KSeF; GUS mockowany. Zestaw quota testuje wyłącznie magazyn SQL, nie SOAP. Playwright używa osobnego preview 127.0.0.1:4173 bez reuseExistingServer. Świadomie nie uruchomiono live GUS/KSeF, test:live ani aplikacji na roboczej bazie, testów obciążeniowych skali docelowej i przyszłych procesów 3F+. Nie ma nowych migracji, zmian indeksów lub schematu wynikających z tych poprawek; istniejące pliki migracji 3E/snapshot pozostały identyczne względem początku zadania. Nie zmieniono specyfikacji, pakietów, roboczych connection stringów, szyfrowania ani przechowywania poświadczeń. Baza robocza pozostaje na 3C; tego kodu nie wolno na niej uruchamiać bez odrębnego kontrolowanego wdrożenia migracji 3D/3E.

### 12.7. Manifest: poprawki audytowe a cały pakiet 3E

Poprawki względem zastanego katalogu roboczego: **20 istniejących plików zmienionych, 7 nowych**. Różnicę ustalono z zapisanych SHA-256 plików na początku zadania; obejmuje także pliki już nieśledzone z pierwotnego 3E. Stan całego pakietu przed commitem zamykającym względem bazowego HEAD: **50 M, 28 nowych, 0 staged, brak usunięć**. Obejmuje zachowane 44 M/21 nowych pierwotnego 3E. Poniżej najpierw dokładny zakres bieżących poprawek, następnie pełny status całego 3E.

```text
MOD docs/SalesInvoiceImplementationPlan.md
MOD docs/XKSEF_CONTEXT.md
MOD xKesf.Application/InvoiceNumbering/IInvoiceNumberSeriesRepository.cs
MOD xKesf.Application/SalesInvoices/SalesInvoiceIssuanceRules.cs
MOD xKesf.Application/SalesInvoices/SalesInvoiceReadService.cs
MOD xKesf.Application/SalesInvoices/SalesInvoiceService.cs
MOD xKsef.Api/Authorization/TenantAuthorizationFilter.cs
MOD xKsef.Api/ExceptionHandlers/SalesInvoiceExceptionHandler.cs
MOD xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs
MOD xKsef.Infrastructure/Persistance/AppDbContext.cs
MOD xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberSeriesRepository.cs
MOD xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs
MOD xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs
NEW xKsef.Infrastructure/Persistance/SalesInvoicePersistenceScope.cs
NEW xKsef.Tests/Application/InvoiceApiProblemCompatibilityTests.cs
MOD xKsef.Tests/Application/SalesInvoiceApprovalTests.cs
MOD xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs
MOD xKsef.Tests/Integration/BrowserAuthenticationFixture.cs
NEW xKsef.Tests/Integration/SalesInvoice3EQueryTests.cs
MOD xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs
NEW xKsef.Tests/Integration/SalesInvoiceApiContractAuditTests.cs
NEW xKsef.Tests/Integration/SalesInvoiceSavepointTests.cs
NEW xKsef.Tests/Integration/SalesInvoiceSeriesConcurrencyTests.cs
MOD xKsef.Tests/Integration/SalesInvoiceTests.cs
NEW xKsef.Tests/Integration/SqlServerLockObserver.cs
MOD xKsef.Tests/xKsef.Tests.csproj
MOD xKsef.Web/src/platform/api/ApiClient.test.ts
```

```text
 M XKsef.Domain/SalesInvoices/Operations/SalesInvoiceOperation.cs
 M XKsef.Domain/SalesInvoices/SalesInvoice.cs
 M docs/SalesInvoiceImplementationPlan.md
 M docs/XKSEF_CONTEXT.md
 M xKesf.Application/InvoiceNumbering/IInvoiceNumberSeriesRepository.cs
 M xKesf.Application/SalesInvoices/History/ISalesInvoiceHistoryReader.cs
 M xKesf.Application/SalesInvoices/ISalesInvoiceRepository.cs
 M xKesf.Application/SalesInvoices/Operations/ISalesInvoiceOperationExecutor.cs
 M xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs
 M xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperations.cs
 M xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs
 M xKesf.Application/SalesInvoices/SalesInvoiceService.cs
 M xKesf.Application/Tenants/ITenantPermissionService.cs
 M xKsef.Api/Authorization/TenantAuthorizationFilter.cs
 M xKsef.Api/Controllers/SalesInvoicesController.cs
 M xKsef.Api/ExceptionHandlers/SalesInvoiceExceptionHandler.cs
 M xKsef.Api/Program.cs
 M xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs
 M xKsef.Contracts/SalesInvoices/SalesInvoiceFa3Contracts.cs
 M xKsef.Infrastructure/DependencyInjection.cs
 M xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs
 M xKsef.Infrastructure/Persistance/AppDbContext.cs
 M xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs
 M xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberSeriesRepository.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceHistoryReader.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs
 M xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs
 M xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs
 M xKsef.Infrastructure/Tenants/TenantPermissionService.cs
 M xKsef.Tests/Application/SalesInvoiceApprovalTests.cs
 M xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs
 M xKsef.Tests/Infrastructure/FourVatCalculationModelTests.cs
 M xKsef.Tests/Infrastructure/SqliteTestSchema.cs
 M xKsef.Tests/Infrastructure/SqliteTestSchemaTests.cs
 M xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs
 M xKsef.Tests/Infrastructure/TenantPermissionServiceTests.cs
 M xKsef.Tests/Integration/BrowserAuthenticationFixture.cs
 M xKsef.Tests/Integration/FourVatCalculationTests.cs
 M xKsef.Tests/Integration/InvoiceNumberSeriesTests.cs
 M xKsef.Tests/Integration/InvoiceNumberingTests.cs
 M xKsef.Tests/Integration/SalesInvoiceApprovalTests.cs
 M xKsef.Tests/Integration/SalesInvoiceBankAccountTests.cs
 M xKsef.Tests/Integration/SalesInvoiceFa3Tests.cs
 M xKsef.Tests/Integration/SalesInvoicePaymentTests.cs
 M xKsef.Tests/Integration/SalesInvoiceSettlementTests.cs
 M xKsef.Tests/Integration/SalesInvoiceSnapshotTests.cs
 M xKsef.Tests/Integration/SalesInvoiceTests.cs
 M xKsef.Tests/Integration/SalesInvoiceUnapprovalTests.cs
 M xKsef.Tests/xKsef.Tests.csproj
 M xKsef.Web/src/platform/api/ApiClient.test.ts
?? XKsef.Domain/Tenants/TenantPermissionOverride.cs
?? xKesf.Application/SalesInvoices/ISalesInvoiceReadRepository.cs
?? xKesf.Application/SalesInvoices/SalesInvoiceIssuanceRules.cs
?? xKesf.Application/SalesInvoices/SalesInvoiceReadService.cs
?? xKesf.Application/Tenants/ITenantPermissionAdministrationService.cs
?? xKesf.Application/Tenants/TenantPermissionPolicy.cs
?? xKsef.Api/Controllers/SalesInvoiceApiConfiguration.cs
?? xKsef.Api/Controllers/SalesInvoiceEnumSchemaTransformer.cs
?? xKsef.Api/Controllers/TenantPermissionsController.cs
?? xKsef.Contracts/SalesInvoices/SalesInvoiceOperationContracts.cs
?? xKsef.Contracts/SalesInvoices/SalesInvoiceWireEnums.cs
?? xKsef.Contracts/Tenants/TenantPermissionContracts.cs
?? xKsef.Infrastructure/Migrations/20261201063612_AddSalesInvoicePermissionsAndCommands.Designer.cs
?? xKsef.Infrastructure/Migrations/20261201063612_AddSalesInvoicePermissionsAndCommands.cs
?? xKsef.Infrastructure/Persistance/Configuration/TenantPermissionOverrideConfiguration.cs
?? xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceReadRepository.cs
?? xKsef.Infrastructure/Persistance/SalesInvoicePersistenceScope.cs
?? xKsef.Infrastructure/Tenants/TenantPermissionAdministrationService.cs
?? xKsef.Infrastructure/Tenants/TenantPermissionOverrideReader.cs
?? xKsef.Tests/Application/InvoiceApiProblemCompatibilityTests.cs
?? xKsef.Tests/Application/TenantPermissionPolicyTests.cs
?? xKsef.Tests/Integration/SalesInvoice3EMigrationTests.cs
?? xKsef.Tests/Integration/SalesInvoice3EQueryTests.cs
?? xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs
?? xKsef.Tests/Integration/SalesInvoiceApiContractAuditTests.cs
?? xKsef.Tests/Integration/SalesInvoiceSavepointTests.cs
?? xKsef.Tests/Integration/SalesInvoiceSeriesConcurrencyTests.cs
?? xKsef.Tests/Integration/SqlServerLockObserver.cs
```

## 13. Formalne zamknięcie pakietu 3E — 2026-12-01

**Status: zakończony i ostatecznie zaakceptowany przez użytkownika 2026-12-01**, łącznie z wszystkimi poprawkami po audycie 3E-A01–3E-A05. Odbiór obejmuje uprawnienia tenantowe, komendy i API pakietu 3E oraz zakończone poprawki bezpieczeństwa transakcji, błędów API, odczytów SQL, testów regresyjnych i dokumentacji skali. Historyczne stany oczekiwania na odbiór w §11–12 nie określają już aktualnego statusu. Specyfikacja 2.2 i zakres implementacji nie zostały zmienione podczas formalnego zamknięcia.

### 13.1. Końcowa podstawa odbioru

| Zestaw | Zaliczone | Nieudane | Pominięte w końcowym przebiegu |
|---|---:|---:|---:|
| .NET, w tym izolowane testy SQL | 3744 | 0 | 0 |
| GUS offline safety | 13 | 0 | 0 |
| React/Vitest | 400 | 0 | 0 |
| Playwright z lokalnym preview i mockami | 164 | 0 | 0 |
| **Łącznie, bez celowanych powtórzeń** | **4321** | **0** | **0** |

Kompilacja całego rozwiązania, TypeScript/Vite i kontrola zgodności modelu EF ze snapshotem zakończyły się powodzeniem. Czasy, znane ostrzeżenia i diagnostyka pośrednich niepowodzeń pozostają w §12.6. Przy zamknięciu nie ponawiano testów: sprawdzono zapis ostatniej pozytywnej regresji i brak późniejszych zmian plików implementacji/testów; zmieniono wyłącznie ten plan i kontekst projektu. Testów live KSeF/GUS, Playwright live ani testów obciążeniowych skali docelowej nie wykonano i nie zaliczono do podanej sumy.

### 13.2. Zachowane ograniczenia i punkt wznowienia

- Odłożone pozostają pomiary wydajności na reprezentatywnych danych, analiza planów SQL, dopasowanie indeksów i koszt głębokiego OFFSET; nie zmieniono indeksów ani strategii stronicowania w A03. Założenie do 100 mln faktur rocznie jest teoretyczne, bez pomiaru lub gwarancji przepustowości.
- Przy nieudanym bezpiecznym rollbacku helper porzuca całą transakcję/kontekst. Niezapisane zmiany innych zasobów należy zapisać przed mutacją faktury albo użyć osobnej jednostki pracy. Nie deklarujemy obsługi dowolnych jednoczesnych batchy MARS ani dowodu braku wszystkich możliwych deadlocków.
- Odbiór nie oznacza produkcyjnego wdrożenia, potwierdzenia podatkowego/FA(3), uruchomienia integracji zewnętrznych ani realizacji przyszłych procesów wystawiania, kolejki lub UI.
- **Robocza baza pozostaje na schemacie 3C**, ostatnia zastosowana migracja według operatora: 20261129194904_AddSalesInvoiceBusinessHistory. Migracje 3D AddSalesInvoiceOperations i 3E AddSalesInvoicePermissionsAndCommands pozostają niezastosowane. Nie otwierano ani nie modyfikowano tej bazy i roboczej bazy CredentialService, nie uruchamiano nowej aplikacji na tym schemacie. Przyszłe wdrożenie wymaga odrębnego kontrolowanego działania.
- **Kolejny punkt wznowienia: pakiet 3F, jeszcze nierozpoczęty.** Oczekiwanie na osobne polecenie użytkownika; formalne zamknięcie nie rozpoczyna kolejnego pakietu.

### 13.3. Zakres zamykającego commita i publikacji

Stan wejściowy zamknięcia potwierdzony: master, HEAD acf02b148160fc505a820da964b0d54b99a0edda, 50 zmodyfikowanych plików śledzonych i 28 nowych, 0 staged, brak usunięć. Lokalny origin/master i rzeczywisty zdalny refs/heads/master wskazywały ten sam bazowy commit. Wszystkie **78 ścieżek** porównano z pełnym manifestem §12.7; brak różnic. Statusy M/?? w tym manifeście dokumentują stan przed stagingiem, nie stan repozytorium po zamknięciu.

Jeden commit zamykający obejmuje wyłącznie te 78 plików: całą implementację 3E, poprawki audytowe i dokumentację odbioru. Komunikat: `Complete sales invoice package 3E with tenant permissions, commands and audit fixes`. Publikacja zgodnie ze zleceniem: standardowy push na origin/master, bez force; po push kontrola zgodności lokalnego HEAD, origin/master i rzeczywistego zdalnego master oraz czystości katalogu roboczego. Pełny hash i wynik publikacji podaje raport końcowy zadania, aby nie tworzyć samoodwołania hasha wewnątrz commita.

Kontrola przed stagingiem i commitem obejmuje kompletność manifestu, brak przypadkowych plików/artefaktów/lokalnych konfiguracji, przegląd dokumentacji i sekretów, git diff --check, a po stagingu git diff --cached --check i dokładny zakres 78 ścieżek. W formalnym zamknięciu brak zmian kodu, testów, pakietów, konfiguracji środowisk, migracji lub baz. Nie wykonywano rzeczywistych wywołań KSeF/GUS i nie ingerowano w CredentialService.

## 14. Pakiet 3F-C1 — bramka autoryzacji i zachowanie atomowości numeracji

Stan wejściowy 03.12.2026: master, HEAD i lokalny origin/master `568b834fe29572d1840060ead216ea396f3df06a`, 5 zmodyfikowanych i 1 nowy plik, bez stagingu. Zachowano wszystkie zmiany wejściowe numeracji/scope/testów. 3F-A i 3F-B są formalnie zaakceptowane według właściciela; dokumentacja wcześniejszych pakietów pozostaje zapisem historycznym. C1.1–C1.6 są zaakceptowanymi decyzjami architektonicznymi, nie odbiorem implementacji. 3F-C1 nie jest formalnie zaakceptowany. Nie wykonano commita/push ani migracji roboczej bazy.

### 14.1. Realizacja decyzji

| Decyzja | Realizacja |
|---|---|
| C1.1 | TenantAuthorizationTransactions i SqlTransactionLocks: kanoniczny tenantowy applock, Transaction, S/X, wspólne rzeczywiste połączenie; świeże prawa pod bramką przed skutkami. Własne komendy sprawdzają je także przed niższymi zasobami; rodzic pobiera deklarację zasobów przed wywołaniem serwisów |
| C1.2 | X czeka na wcześniejsze S; dopiero COMMIT publikuje zmianę praw. Nie ma przerywania wcześniejszych biznesowych transakcji ani bramki podczas HTTP/PDF/usług zewnętrznych |
| C1.3 | Kontrolowany BeginBusinessAsync z deklaracją, odmowa przejmowania dowolnego rodzica, READ COMMITTED, zakaz obu kolejności mieszania biznesu i zmian praw; sprawdzanie APPLOCK_MODE, fatalne porzucenie po utracie rzeczywistej blokady |
| C1.4 | Porządek transakcyjny z §10.7; komplet dokumentów przed nagłówkami, serie/liczniki deklarowane wcześniej; ordinalne GUID N i liczbowy okres. Rodzic biznesowy jednego tenanta, koordynator nadal bez rodzica. Zmiana defaultu serii pobiera obie serie deterministycznie |
| C1.5 | X w writerach członkostwa/nadpisań i guardach SaveChanges; odmowa przypadkowego zbiorczego/raw DML autoryzacyjnego; aplikacyjne usuwanie użytkownika z kaskadami zablokowane. Jawny protokół utrzymaniowy bez triggerów i obowiązkowych procedur |
| C1.6 | S w zapisach sprzedaży/numeracji, administracji serii i replay. Cały zestaw faktów polityki czytany pod krótkim S; odczyt danych biznesowych nie dziedziczy tej krótkiej transakcji. Powiązanie realnych readerów z tym samym kontekstem jest sprawdzane |

Pełna tabela writerów, przykład SQL, granice gwarancji i zasady utrzymania: [C1_AUTHORIZATION_MAINTENANCE.md](C1_AUTHORIZATION_MAINTENANCE.md). TaxEntity nie jest dodatkowym rodzicem kaskadowego usuwania tenantów: FK Tenant→TaxEntity ma Restrict. Role globalne Identity, preferencja poświadczenia i nazwa użytkownika nie są dodatkowymi faktami TenantPermissionPolicy. Audyt pozostałych modułów nie rozszerza gwarancji C1 na ich niezależne procesy biznesowe ani przyszłą komunikację KSeF.

### 14.2. A01 i A02

A01 obejmuje wszystkie istniejące zapisy dokumentów, procesy połączone, cztery komendy numeracji, serie i replay. Wcześniejsze wielokrotne kontrole pozostają; dodano ochronę przez rzeczywisty COMMIT. Nawet INSERT brakującego wcześniej Deny nie może zatwierdzić się między ostatnią kontrolą a COMMIT, jeśli writer respektuje X. Zakres applock nie zależy od planu SELECT ani indeksu nadpisań; nie jest blokadą zakresu fizycznych wierszy autoryzacji. Nie gwarantuje ochrony przed dowolnym DML omijającym protokół.

A02 zachowuje lokalne savepointy, niezależny token rollbacku, XACT_STATE, odłączenie grafu/liczników, zachowanie wcześniejszej poprawnej pracy rodzica i fizyczne unieważnienie transakcji/połączenia/kontekstu po nieudanym rollbacku. Utratę rzeczywistej bramki obsługuje ten sam mechanizm fatalnego przerwania. Rodzic pobiera zadeklarowane zasoby przed swoimi savepointami; powtórne wywołania weryfikują realne applocki. MARS ON nie oznacza obsługi równoległych poleceń na tym samym kontekście.

Nieudane wejście do bramki (np. anulowanie) odłącza także przygotowany graf edycji przed utworzeniem właściwego scope SQL. Dzięki temu późniejsze SaveChanges w tym samym kontekście nie zapisuje anulowanej edycji po odebraniu uprawnienia. Natywne sprawdzanie APPLOCK_MODE zachowuje ten sam kontrakt anulowania co sp_getapplock.

Testy dawniej wymuszające skuteczne cofnięcie praw podczas już chronionego SQL dostosowano do C1.2: writer praw oczekuje, wcześniejsza chroniona operacja może zakończyć się, a następna jest odrzucana. Testy A02 nadal wymuszają błędy po SQL i sprawdzają brak częściowych skutków. Test savepointu z odmową autoryzacji używa kontrolowanego wyjątku, a rzeczywistą konkurencyjną zmianę praw sprawdzają osobne testy S/X. Nie zmieniono hashy idempotencji, schematu numeracji, historii, snapshotów, poświadczeń ani migracji.

### 14.3. Weryfikacja i pomiary

Historyczny baseline: .NET 3744, GUS offline 13, React 400, Playwright 164, łącznie 4321. Nie sumować powtórzeń celowanych z pełnym przebiegiem.

Przebiegi pośrednie nie były w pełni zielone. Sandbox uniemożliwił start LocalDB i uruchomienie git ze skanera Node; bezpieczne ponowienie poza sandboxem zachowało izolowane bazy i brak usług zewnętrznych. Pierwszy smoke SQL: 20/20. Celowany zestaw: 156/157, wykryta brakująca obsługa formy `DELETE FROM [alias] FROM [table]` w interceptorze. Pierwsza pełna regresja: 3835/3875, 40 błędów; historyczny seed SQL, mieszane setupy i bariery ustawione po nowej blokadzie wymagały dostosowania. Bariera zmiany serii obserwuje teraz realny applock w DMV i zawsze kończy obie uruchomione operacje, aby awaria testu nie pozostawiała transakcji wpływających na cleanup kolejnych fixture. Poprawiono też przejściowy brak using SqlConnection w teście. Żadnego testu nie usunięto w celu uzyskania pozytywnego wyniku.

Celowana weryfikacja poprawek: 189 zaliczonych, 4 błędy historycznego schematu i 1 pominięty test SQL quota (brak opt-in runsettings w tym celowanym przebiegu). Blokadę namespace serii zmieniono na odczyt klucza tenanta zamiast hydratacji kolumny DefaultIsKsefRequired, której stary schemat jeszcze nie miał. Następna pełna regresja z opt-in quota: 3885/3885, bez błędów i pominięć, 4 min 56 s. Dodano następnie przypadek anulowania przed wejściem do scope: 1/1; potwierdza odłączenie grafu, aby późniejsze SaveChanges po cofnięciu prawa nie zapisało anulowanej edycji. Pełne ponowienie 3886 przypadków wykryło jeden rzeczywisty wariant błędu: natywny APPLOCK_MODE zwracał SqlException przy anulowanym tokenie. Dodano takie samo mapowanie na OperationCanceledException jak dla sp_getapplock; trzy celowane powtórzenia tego przypadku przeszły. Nie zaliczamy nieudanego przebiegu 3885/3886 do końcowego sukcesu ani nie sumujemy powtórzeń.

Testy SQL obejmują S1 po ostatniej kontroli/przed COMMIT, X pierwsze i COMMIT/rollback zmiany praw, rzeczywistego rodzica, savepoint i ponowne operacje, MARS ON/OFF × RCSI ON/OFF, niespójny obraz rola/nadpisania, wszystkie zależności polityki, kaskady, utratę realnej bramki, timeout/anulowanie S i X, izolację tenantów i zgodność S/S. Istniejące testy obejmują cztery komendy numeracji, zapisy dokumentów/operacje połączone, replay/InProgress, SQL deadlocki i błędy rollbacku. Testy schematów historycznych wykonują przygotowanie pod jawnym X przez natywne polecenie wyłącznie w bazach o potwierdzonej własności fixture; nie dodano produkcyjnego przełącznika omijającego guard.

Pomiar pojedynczego odczytu polityki przez SqlClient DiagnosticListener obejmuje również natywne komendy, których nie liczy interceptor EF: 4 komendy (applock, APPLOCK_MODE, role, nadpisania), bez BEGIN/COMMIT; historyczny kod odczytywał fakty w 2 komendach bez tej gwarancji. Czas pojedynczej próby LocalDB nie jest benchmarkiem przepustowości. Dodatkowe weryfikacje i blokady zwiększają koszt zapisu; S/S i niezależność tenantów sprawdzamy współbieżnościowo. Nie wykonano benchmarku 10 tys. tenantów/100 mln faktur rocznie. Czas zmiany praw zależy od najdłuższej wcześniejszej transakcji S danego tenanta.

Końcowy pełny przebieg na ostatniej wersji kodu, po poprawce anulowania APPLOCK_MODE: **3886/3886 .NET, 0 błędów, 0 pominięć, 6 min 54 s**. W tym 758 przypadków w przestrzeni Integration i 3128 pozostałych. Dodatkowe powtórzenia nie zwiększają licznika. Raport TRX: `%TEMP%/xksef-c1-tests/c1-regression-verified.trx`.

| Zestaw | Końcowy wynik | Baseline | Różnica |
|---|---:|---:|---:|
| .NET, pełny z opt-in SQL quota | 3886/3886 | 3744/3744 | +142 |
| GUS offline safety, bez SOAP | 13/13 | 13/13 | 0 |
| React/Vitest | 400/400 | 400/400 | 0 |
| Playwright, lokalny preview i mockowane API | 164/164 | 164/164 | 0 |
| Łącznie, bez sumowania powtórzeń | **4463/4463** | **4321/4321** | **+142** |

Przyrost .NET obejmuje 99 przypadków z zachowanego wejściowego pliku InvoiceNumberingTransactionBoundaryTests oraz 43 dodane w tym zadaniu (38 SQL i 5 jednostkowych). Wszystkie 99 C1 przeszły. Nowa klasa SQL ma 38/38; w jej macierzy MARS/RCSI jest 20/20: po 5 przypadków dla OFF/OFF, OFF/ON, ON/OFF i ON/ON. Obejmuje COMMIT i rollback zmiany autoryzacji, bramkę do rzeczywistego COMMIT, rodzica z savepointami oraz spójne fakty polityki. Pozostałe przypadki sprawdzają zależności polityki, kaskady, tryby, anulowanie, brak utrzymanej bramki po zwykłym odczycie, utratę realnej blokady, niedozwoloną hierarchię i odłączenie grafu po nieudanym wejściu.

Pomiar końcowy odczytu polityki: **4 rzeczywiste komendy SQL, 7,41 ms** w pojedynczej próbie LocalDB; BEGIN/COMMIT wyłączone. To pomiar mechanizmu, nie wynik obciążeniowy dla skali docelowej. React: 17 plików, 400 przypadków; TypeScript i Vite poprawne. Playwright: 164 przypadki, 5,2 min. GUS offline: 13 przypadków, 208 ms. Build całego rozwiązania po końcowej zmianie: 0 błędów, 4 istniejące ostrzeżenia (2×NU1510, CS8765, CS8602), 8,67 s. Wykonano również przebudowę bez przyrostowości: 0 błędów, 8 ostrzeżeń w niezmienionych obszarach, 2 min 16 s; dodatkowe CA1416 pochodzą z istniejącego CredentialService/DPAPI, xUnit2031 z manualnego testu safety. Nie modyfikowano tych mechanizmów ani pakietów.

EF has-pending-model-changes potwierdził brak różnic modelu/snapshotu. git diff --check: kod 0, bez błędów whitespace; Git zgłasza jedynie informacyjne ostrzeżenia normalizacji LF→CRLF. Osobna kontrola siedmiu nowych plików nie wykazała końcowych spacji/tabów. Nie uruchomiono live KSeF/GUS, test:live, aplikacji na bazie roboczej ani testów obciążeniowych skali docelowej. SQL korzystał wyłącznie z baz utworzonych i zweryfikowanych przez fixture LocalDB.

Wykonane polecenia końcowej weryfikacji (wyniki TRX w prywatnym katalogu tymczasowym poza repo):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet test xKsef.Tests/xKsef.Tests.csproj --settings xKsef.Tests/GusQuota.Sql.runsettings --no-build --no-restore -m:1 -nr:false
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore -m:1 -nr:false --filter FullyQualifiedName~GusBirLoginOnlySafetyTests
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
# w xKsef.Web:
npm test
npm run build
npm run test:e2e
# w katalogu repo:
git diff --check
```

### 14.4. Granice i decyzja odbiorowa

Nie ma nowej decyzji architektonicznej wymaganej do odblokowania implementacji. Odbiór implementacji należy do właściciela; akceptacja C1.1–C1.6 go nie zastępuje. D2, wymuszanie protokołu triggerami/procedurami, wielotenantowy biznes i przyszłe fazy KSeF pozostają odłożone zgodnie ze zleceniem. Nie deklarujemy ochrony przed dowolnym bezpośrednim DML bez protokołu, dowolnym rodzicem, równoległymi batchami MARS ani wszystkimi deadlockami SQL Server.

**Ocena końcowa: pakiet jest gotowy do przeglądu, zaimplementowany i zweryfikowany w uzgodnionym zakresie. Nie został formalnie zaakceptowany ani zamknięty.** Gałąź, HEAD i lokalny origin/master pozostały bez zmian; staging pusty. Nie odświeżano zdalnej referencji przez fetch, nie wykonywano commita/push i nie rozpoczynano kolejnych pakietów.

Macierz MARS/RCSI dotyczy wspólnej bramki, spójnego odczytu faktów i transakcji nadrzędnych; nie oznacza osobnego uruchomienia całych kilku tysięcy testów przy każdej z czterech konfiguracji. Nie mierzono przepustowości produkcyjnej ani skali 10 tys. tenantów. Robocza baza pozostała nieużywana, na znanym schemacie 3C; wdrożenie wcześniejszych migracji 3D/3E nadal wymaga osobnego procesu. Kontrakty HTTP, hashe, model EF, migracje, Domain, produkcyjny frontend/WPF i CredentialService nie zostały zmienione.

### 14.5. Manifest katalogu roboczego

Aktualny manifest po R01–R04 obejmuje 49 zmodyfikowanych i 10 nowych plików, bez stagingu i usunięć; przed R01–R04 było 49 M/7 N. Wlicza 5 zmodyfikowanych i 1 nowy plik zachowane z pierwotnego wejścia C1. M oznacza modyfikację względem HEAD, N plik nieśledzony. Zmiany licznych fixture wynikają z użycia protokołu także przy setupie/cleanupie i zachowania testów historycznego schematu; nie przebudowują tych modułów produkcyjnych.

- M `docs/SalesInvoiceImplementationPlan.md`
- M `docs/XKSEF_CONTEXT.md`
- M `xKesf.Application/InvoiceNumbering/IInvoiceNumberSeriesRepository.cs`
- M `xKesf.Application/InvoiceNumbering/InvoiceNumberSeriesService.cs`
- M `xKesf.Application/InvoiceNumbering/InvoiceNumberingService.cs`
- M `xKsef.Infrastructure/Persistance/AppDbContext.cs`
- M `xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberSeriesRepository.cs`
- M `xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberingRepository.cs`
- M `xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs`
- M `xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs`
- M `xKsef.Infrastructure/Persistance/SalesInvoicePersistenceScope.cs`
- M `xKsef.Infrastructure/Persistance/SalesInvoiceWriteLocks.cs`
- M `xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs`
- M `xKsef.Infrastructure/Tenants/TenantAccessService.cs`
- M `xKsef.Infrastructure/Tenants/TenantPermissionAdministrationService.cs`
- M `xKsef.Infrastructure/Tenants/TenantPermissionOverrideReader.cs`
- M `xKsef.Infrastructure/Tenants/TenantPermissionService.cs`
- M `xKsef.Infrastructure/Tenants/TenantUsersService.cs`
- M `xKsef.Tests/Application/InvoiceNumberingStateTests.cs`
- M `xKsef.Tests/Infrastructure/FourVatCalculationModelTests.cs`
- M `xKsef.Tests/Infrastructure/SalesInvoiceSettlementModelTests.cs`
- M `xKsef.Tests/Infrastructure/SalesInvoiceSnapshotModelTests.cs`
- M `xKsef.Tests/Infrastructure/TenantPermissionServiceTests.cs`
- M `xKsef.Tests/Integration/BrowserAuthenticationFixture.cs`
- M `xKsef.Tests/Integration/BrowserAuthenticationTests.cs`
- M `xKsef.Tests/Integration/BrowserInvoiceIsolationTests.cs`
- M `xKsef.Tests/Integration/BrowserSessionStoreTests.cs`
- M `xKsef.Tests/Integration/ContractorGusSecurityTests.cs`
- M `xKsef.Tests/Integration/ContractorSqlServerTests.cs`
- M `xKsef.Tests/Integration/InvoiceDocumentIsolationTests.cs`
- M `xKsef.Tests/Integration/InvoiceImportTransactionTests.cs`
- M `xKsef.Tests/Integration/InvoiceNumberSeriesTests.cs`
- M `xKsef.Tests/Integration/InvoiceNumberingTests.cs`
- M `xKsef.Tests/Integration/InvoiceReadTests.cs`
- M `xKsef.Tests/Integration/RegistrationSqlServerTests.cs`
- M `xKsef.Tests/Integration/SalesInvoice3EMigrationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceApprovalTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceBusinessHistoryTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceFa3Tests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceOperationNumberingTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceOperationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoicePersistenceMigrationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceSavepointTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceUnapprovalTests.cs`
- M `xKsef.Tests/Integration/SqlServerTestDatabase.cs`
- M `xKsef.Tests/Integration/TenantCreationTests.cs`
- M `xKsef.Tests/Integration/TenantUsersTests.cs`
- M `xKsef.Tests/Integration/UserCreationTests.cs`
- N `docs/C1_AUTHORIZATION_MAINTENANCE.md`
- N `xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs`
- N `xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs`
- N `xKsef.Tests/Infrastructure/TenantAuthorizationContractTests.cs`
- N `xKsef.Tests/Integration/InvoiceNumberingTransactionBoundaryTests.cs`
- N `xKsef.Tests/Integration/TenantAuthorizationTransactionTests.cs`
- N `xKsef.Tests/Integration/TestAuthorizationWrites.cs`
- N `xKsef.Tests/Integration/TenantAuthorizationAuditTests.cs`
- N `xKsef.Tests/Integration/TenantAuthorizationCancellationTests.cs`
- N `xKsef.Tests/Integration/TenantAuthorizationSharedTransactionTests.cs`

### 14.6. Realizacja decyzji po niezależnym audycie R01–R04 — 03.12.2026

Niezależny audyt zakończył się pozytywną rekomendacją odbioru: 0 Critical, 0 High, 0 Medium i 2 Low. Nie wykrył potwierdzonego obejścia A01 ani regresji A02 w obsługiwanych ścieżkach. R01 dotyczył zbędnego X odczytu użytkowników, R02 zbyt szerokiej nazwy testu pustych bramek. Właściciel zaakceptował wariant B obu ustaleń i dwóch dodatkowych zadań testowych R03/R04. R03 i R04 nie są dodatkowymi błędami audytu. Akceptacja wariantów nie jest formalnym odbiorem ani zamknięciem 3F-C1.

Stan wejściowy poprawek: master, HEAD i lokalny origin/master `568b834fe29572d1840060ead216ea396f3df06a`, 49 M/7 N, bez stagingu i usunięć. Zachowano wcześniejsze zmiany. Jedyna dodatkowa zmiana kodu produkcyjnego to `TenantUsersService.GetAsync`: ReadFactsAsync utrzymuje S przez odczyt aktualnego administratora aktywnego tenanta oraz materializację listy, bez X i jawnego U. Własny COMMIT poprzedza zwrócenie DTO/serializację HTTP. Zachowano politykę opartą na tenantowej roli Admin, kody wyniku, mapowanie deadlocku/konfliktu i propagację anulowania. Add/SetRole/Remove zachowują X i LastAdmin. Przegląd powiązanych odczytów nie wykazał kolejnego analogicznego X poza R01; nie rozszerzono zmian.

Zachowano wszystkie asercje dawnego testu pustych transakcji; nowa nazwa to `SharedAuthorizationGatesAreCompatibleAndTenantResourcesAreIndependent`. Nowe testy R02 używają rzeczywistych tenantów, dokumentów, niezależnych sesji SQL, produkcyjnego SalesInvoiceService.RecalculateAsync i bariery rzeczywistego COMMIT po DML. Test tego samego dokumentu obserwuje w DMV oczekiwanie S na zasób dokumentu; druga operacja jest poprawnie odrzucana ze starą RowVersion.

#### Pokrycie zaakceptowanych scenariuszy

Wszystkie poniższe wykonane przypadki są teoriami dla czterech rzeczywistych konfiguracji MARS/RCSI. Fixture sprawdza flagę MARS połączenia i `sys.databases.is_read_committed_snapshot_on` po wykonaniu ALTER na własnej, zweryfikowanej bazie LocalDB. Nie przełącza ustawień bazy roboczej. Współdzielone konteksty są używane sekwencyjnie.

| Scenariusz | Rzeczywista kontrola | Liczba nowych przypadków | Status celowany |
|---|---|---:|---|
| R01-T01 | Lista kończy się przy otwartym biznesie S przed COMMIT; poprawne dane | 4 | wykonany i zaliczony |
| R01-T02 | Produkcyjny SetRole rzeczywiście oczekuje na X, następnie wykonuje zmianę | 4 | wykonany i zaliczony |
| R01-T03 | Odczyt zatrzymany przy COMMIT posiada S; writer czeka, lista ma stary spójny obraz, baza nowy | 4 | wykonany i zaliczony |
| R01-T04 | Brak członkostwa i odebranie Admin: Forbidden bez Users; istniejące API testuje także obcych tenantów | 4 | wykonany i zaliczony |
| R02-T01 | Różne puste Drafty tego samego istniejącego tenanta; drugi zapis kończy się przed pierwszym COMMIT | 4 | wykonany i zaliczony |
| R02-T02 | Różne rzeczywiste tenanty i Drafty; drugi zapis kończy się przed pierwszym COMMIT | 4 | wykonany i zaliczony |
| R02-T03 | Ten sam dokument z pozycją: DMV wait, konflikt wersji, jeden wzrost revision, spójne ordinale/historia | 4 | wykonany i zaliczony |
| R03 przed wywołaniem | Anulowanie po DML przed VerifyAsync, zero obserwowanych natywnych weryfikacji | 8 | wykonany i zaliczony |
| R03 przed wysłaniem | SqlClient WriteCommandBefore, rzeczywisty niezmieniony ExecuteScalar, brak dowodu wykonania funkcji | 8 | wykonany i zaliczony |
| R03 po wyniku | SqlClient WriteCommandAfter dla rzeczywistego APPLOCK_MODE; anulowanie przed dalszymi skutkami | 8 | wykonany i zaliczony |
| R03 dokładnie podczas wykonania APPLOCK_MODE | Brak deterministycznego punktu zatrzymania wewnątrz szybkiego natywnego zapytania | 0 | niewykonany z powodu konkretnego ograniczenia |
| R04-T01 | Obca transakcja UseTransaction odrzucona przez Get jako uncontrolled przed zapisem; 4 testy zaliczone | 4 | potwierdzony przez wcześniejszy guard |
| R04-T02 | Dwa konteksty, to samo połączenie/native, dwie poprawne operacje; dispose wrappera nie kończy rodzica | 4 | wykonany i zaliczony |
| R04-T03 | Drugi tenant odrzucony przez Ensure, brak nowego zasobu i danych; 4 testy zaliczone | 4 | potwierdzony przez wcześniejszy guard |
| R04-T04 | Niezadeklarowany dokument odrzucony, zadeklarowany nadal działa | 4 | wykonany i zaliczony |
| R04-T05 | Wspólny stan dynamicznej fabryki używanej przez własne operacje: po liczniku nowa operation/document odrzucona, stary dokument reentrantny | 4 | wykonany i zaliczony |
| R04-T06 | Oba kierunki biznes/autoryzacja odrzucone; rzeczywiste Shared/Exclusive niekonwertowane | 4 | wykonany i zaliczony |
| R04-T07 | Po powrocie i dispose lokalnego scope drugi proces czeka na X aż do COMMIT rodzica | 4 | wykonany i zaliczony |
| R04-T08 | Błąd po SQL: lokalny rollback zachowuje wcześniejszy dokument; błąd obu rollbacków blokuje EF i native COMMIT | 8 | wykonany i zaliczony |
| R04-T09 | To samo otwarte połączenie, nowy native nie dziedziczy ochrony; nowa fabryka przywraca dozwolony zapis | 4 | wykonany i zaliczony |

R03 obejmuje osobno własny koordynator i kontrolowanego rodzica. W każdym wariancie sprawdza OperationCanceledException, odłączenie grafu, brak dokumentu/historii/rejestru po rollbacku, zachowanie wcześniejszego markera rodzica i XACT_STATE=1, możliwość uzyskania X po zakończeniu transakcji oraz retry z tym samym InvoiceId/OperationId. Własny koordynator nie utrwala Failed i po retry zapisuje Succeeded. R04-T08 dodatkowo potwierdza fatalne A02 ze współdzielonym natywnym uchwytem.

Deterministyczne przerwanie dokładnie wewnątrz APPLOCK_MODE pozostaje nieosiągnięte. Mapowanie SqlException/InvalidOperationException przy anulowanym tokenie w tym konkretnym oknie jest potwierdzone wyłącznie analizą kodu. DiagnosticListener przed wysłaniem nie jest dowodem anulowania w SQL Server; zdarzenie po wyniku nie jest dowodem anulowania podczas funkcji. Nie podmieniono zapytania, nie dodano WAITFOR ani sztucznego opóźnienia do produkcji. Ewentualna osobna instrumentacja transportu/SqlClient wymagałaby oceny zakresu; nie jest częścią wykonanej implementacji. Wykorzystano jawnie dopuszczony przez właściciela wariant pozostałych testów i precyzyjnego raportowania ograniczenia.

| Konfiguracja | R01 | R02 | R03 granice | R04 | Nowe razem | Dotychczasowa macierz |
|---|---:|---:|---:|---:|---:|---:|
| MARS OFF / RCSI OFF | 4 | 3 | 6 | 10 | 23 | 5 |
| MARS OFF / RCSI ON | 4 | 3 | 6 | 10 | 23 | 5 |
| MARS ON / RCSI OFF | 4 | 3 | 6 | 10 | 23 | 5 |
| MARS ON / RCSI ON | 4 | 3 | 6 | 10 | 23 | 5 |
| Razem | 16 | 12 | 24 | 40 | **92** | **20** |

#### Przebiegi celowane i problemy pośrednie

R01 + istniejące TenantUsersTests: 51/51; R02 + zachowany test bramki: 13/13; R03: 24/24; R04: 40/40. Raporty: `%TEMP%/xksef-c1-review-tests/r01.trx`, `r02-verified.trx`, `r03-observation-verified.trx`, `r04.trx`. Powtórzeń nie dolicza się do unikalnej regresji.

Pierwszy start SQL w sandboxie nie mógł uzyskać dostępu do LocalDB; zatrzymano go i użyto własnych baz fixture poza sandboxem. Poprawiono błąd kompilacji helpera (wymagany kalkulator walidatora), asercję ordinala (numeracja zaczyna się od 1) i typ asercji SQL XACT_STATE (smallint wymaga CONVERT(int,...)). Nie były to zmiany produkcji.

Pierwszy R02 zakończył się 1/13: 8 przypadków niezależności czekało na fizyczny zasób, 4 pozostałe miały błędną asercję ordinala. Dodatkowy przebieg diagnostyczny 0/4 ustalił przez DMV: `LCK_M_U`, zasób KEY, produkcyjny `UPDATE SalesInvoiceLines SET Ordinal=Ordinal+10000 ... WHERE TenantId=... AND SalesInvoiceId=...`. Mała tabela dwóch pozycji powodowała oczekiwanie planu stagingu również między różnymi dokumentami i przy RCSI. Dla niezależnych operacji wybrano obsługiwane puste Drafty bez tego zasobu; nie zmieniono SQL, indeksów, blokad ani hierarchii. Nie deklarujemy bezwarunkowej równoległości wszystkich zapisów z pozycjami ani usunięcia tego ograniczenia planów SQL. Test tego samego dokumentu zachowuje rzeczywistą pozycję i staging.

Pierwszy R03: 12/24; wszystkie niepowodzenia dotyczyły nieprawidłowego mapowania smallint w asercji testowej XACT_STATE. Po korekcie 24/24. Brak automatycznych retry maskujących błędy. R04 przeszedł za pierwszym wykonaniem 40/40. Poza R01 nie były potrzebne dodatkowe poprawki kodu produkcyjnego. C1.1–C1.6, A01/A02, izolacja tenantów, LastAdmin, numeracja, idempotencja, migracje i ochrona poświadczeń pozostają bez zmian architektonicznych.

Pierwsza pełna regresja po R01–R04: 3978/3978, 0 błędów/pominięć, 8 min 55 s (`regression-final.trx`). W końcowym przeglądzie uszczelniono jeszcze obserwator testowy R03: monitor jest aktywny także przed wywołaniem z już anulowanym tokenem i nadal rejestruje zakończenie wskazanej komendy po anulowaniu. Dzięki temu zerowe liczniki nie wynikają z wyłączenia obserwatora. Celowane ponowienie: 24/24, 1 min 8 s. Nie zmieniono produkcyjnego mapowania wyjątków. Zgodnie ze zleceniem po tej zmianie testu powtórzono pełny proces regresji; pierwszy zielony przebieg nie jest traktowany jako końcowy dla późniejszej wersji testu.

Pliki zmienione w samym zadaniu R01–R04: `TenantUsersService.cs`, `TenantAuthorizationTransactionTests.cs`, nowe `TenantAuthorizationAuditTests.cs`, `TenantAuthorizationCancellationTests.cs`, `TenantAuthorizationSharedTransactionTests.cs` oraz trzy dokumenty: ten plan, `XKSEF_CONTEXT.md`, `C1_AUTHORIZATION_MAINTENANCE.md`. Pozostałe pliki robocze zachowano. Pełny manifest 49 M/10 N jest w §14.5. Wynik końcowej regresji i punkt wznowienia poniżej.

### 14.7. Końcowa regresja R01–R04 i punkt wznowienia

Ostatni pełny przebieg, po uszczelnieniu obserwatora R03, zakończył się **3978/3978 .NET, 0 błędów i 0 pominięć, 9 min 26 s**. Raport `%TEMP%/xksef-c1-review-tests/regression-verified.trx` potwierdza 850 przypadków w Integration i 3128 pozostałych, 130 w klasie TenantAuthorizationTransactionTests, 99 NumberingC1 oraz wszystkie dotychczasowe 20 przypadków macierzy. Nowych 92 przeszło po 23 na każdą konfigurację MARS/RCSI; razem z wcześniejszą macierzą daje to 112/112 (po 28). Nie oznacza to czterokrotnego uruchomienia całych 3978 testów.

| Zestaw | Formalny baseline | C1 przed R01–R04 | Po R01–R04 |
|---|---:|---:|---:|
| .NET, pełny z opt-in SQL quota | 3744 | 3886 | **3978** |
| GUS offline safety, bez SOAP | 13 | 13 | **13** |
| React/Vitest | 400 | 400 | **400** |
| Playwright, lokalny preview/mockowane API | 164 | 164 | **164** |
| Łącznie | **4321** | **4463** | **4555** |

Wszystkie końcowe zestawy zakończyły się bez niepowodzeń i pominięć. Przyrost +92 względem implementacji C1 i +234 względem formalnego baseline; powtórzeń celowanych i pierwszej pełnej regresji nie dodano do licznika. GUS offline 13/13, 184 ms (`gus-offline-verified.trx`); React 400/400 w 17 plikach, 2,04 s (`react-final.log`); Playwright 164/164, 5,5 min (`playwright-verified.log` i lokalny raport HTML). Artefakty tekstowe/TRX znajdują się w `%TEMP%/xksef-c1-review-tests/`. Nie wykonywano live KSeF/GUS ani test:live.

Pełny końcowy build rozwiązania: **0 błędów, 2 istniejące NU1510, 3,74 s**. Wcześniejszy build pokazał również istniejące xUnit2031; przy przebudowie Infrastructure występowały istniejące CS8765/CS8602. Nie dodano nowych ostrzeżeń. TypeScript `tsc --noEmit` i Vite przeszły przez `npm run build`; pozostaje istniejące ostrzeżenie rozmiaru bundla. Node zgłasza istniejące ostrzeżenia środowiskowe ExperimentalWarning oraz FORCE_COLOR/NO_COLOR. Skaner diagnostyki: 0 ustaleń. EF `has-pending-model-changes`: brak różnic modelu/migracji. `git diff --check` i kontrola whitespace nowych plików poprawne; informacje LF→CRLF nie są błędami. Hashy 56 zmienionych/nowych plików kodu i testów nie zmieniono podczas końcowego przebiegu; później aktualizowano wyłącznie dokumentację.

Polecenia końcowe:

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet test xKsef.Tests/xKsef.Tests.csproj --settings xKsef.Tests/GusQuota.Sql.runsettings --no-build --no-restore -m:1 -nr:false --logger 'trx;LogFileName=regression-verified.trx' --results-directory "$env:TEMP/xksef-c1-review-tests"
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore -m:1 -nr:false --filter FullyQualifiedName~GusBirLoginOnlySafetyTests --logger 'trx;LogFileName=gus-offline-verified.trx' --results-directory "$env:TEMP/xksef-c1-review-tests"
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
# w xKsef.Web:
npm run build
npm test
npm run test:e2e
# w repozytorium:
git diff --check
```

A01/A02 i C1.1–C1.6 zachowano bez zmiany architektury; pełny zestaw obejmuje także istniejące LastAdmin, izolację tenantów, numerację i idempotencję. Nie zmieniono schematu, migracji, hashy idempotencji, poświadczeń, produkcyjnego UI ani granicy gwarancji. Znane ograniczenia R03 i fizycznego stagingu R02 pozostają jawne w §14.6. Nowa decyzja architektoniczna nie była konieczna; ewentualna instrumentacja anulowania wewnątrz funkcji byłaby osobnym zakresem.

Stan końcowy: master; HEAD i lokalny origin/master `568b834fe29572d1840060ead216ea396f3df06a`; **49 M/10 N, pusty staging, brak usunięć**. W tym zadaniu zmieniono 8 plików wymienionych w §14.6; cały manifest roboczy ma 59 plików (§14.5). Nie wykonano commita/push, nie uruchamiano aplikacji na roboczej bazie, nie pozostawiono zadań testowych ani transakcji własnych fixture po zakończeniu przebiegów.

**3F-C1 – poprawki i uzupełnienia po niezależnym audycie zaimplementowane i zweryfikowane; oczekuje na formalny odbiór właściciela.** Rekomendacja: gotowy do formalnego przeglądu/odbioru z jawnym ograniczeniem pokrycia R03. Pakiet nie jest formalnie zaakceptowany ani zamknięty. Punkt wznowienia: decyzja odbiorowa właściciela, bez automatycznego commita i bez rozpoczynania kolejnych pakietów.

### 14.8. Formalny odbiór i decyzja R05 — 03.12.2026

Pakiet 3F-C1 formalnie zaakceptowany i zamknięty przez właściciela, wraz z R01–R04 i zaakceptowanym ograniczeniem R03. Pełny manifest zakresu commita pozostaje w §14.5: 49 M/10 nowych, łącznie 59 plików. Przy zamknięciu zmieniono wyłącznie trzy istniejące dokumenty, bez nowych plików. Kod i testy zachowują wersję ostatniej zweryfikowanej regresji. Nie ponawiano testów z powodu samej aktualizacji dokumentacji.

R05: potwierdzone niepotrzebne blokowanie niezależnych dokumentów, także różnych tenantów, zależne od planu wykonania. Na małym zbiorze Clustered Index Scan na PK_SalesInvoiceLines napotyka klucz innego dokumentu: pierwsza sesja posiada X, druga żąda U (LCK_M_U). Przy RCSI OFF występowało również KEY/S podczas odczytu pozycji. RCSI nie eliminuje konfliktu UPDATE, MARS nie eliminuje zjawiska. Przy 302 pozycjach i aktualizacji statystyk optymalizator wybrał Index Seek na IX_SalesInvoiceLines_TenantId_SalesInvoiceId_Ordinal; badane zapisy przestały się wzajemnie blokować. Nie ma gwarancji wyboru seeka dla wszystkich danych/planów. LocalDB nie stanowi benchmarku produkcyjnego.

Staging istniał przed C1; brak potwierdzonej regresji C1, naruszenia A01/A02, izolacji tenantów, utraty aktualizacji lub poprawności danych. Potencjalne dodatkowe ryzyko deadlocków pozostaje bez odtworzonego cyklu. Wariant B oznacza osobny pakiet bezpośrednio po C1, osobną akceptację projektu technicznego i osobny commit optymalizacji. R05 nie jest naprawione; nie deklarujemy bezwarunkowej współbieżności wszystkich zapisów.

Przyszła analiza obejmie warunkowy staging pozycji i uczestników, ograniczenie zbędnego DML, dostęp do istniejących indeksów, odczyty pozycji/uczestników, wpływ planów/statystyk/RCSI i współbieżność rzeczywistych dokumentów z pozycjami. Musi zachować unikalność ordinali, izolację tenantów, A01/A02 i hierarchię blokad. Nie wybrano rozwiązania, nie zmieniono indeksów, schematu ani stagingu. Kolejność pozostałych pakietów pozostaje zachowana po tym pakiecie optymalizacyjnym, który obecnie jest nierozpoczęty.

Zamknięcie obejmuje jeden commit: `Complete 3F-C1 authorization transaction safety and audit follow-ups`, zwykły push origin/master i kontrolę zgodności HEAD, lokalnego origin/master oraz rzeczywistego zdalnego master. Historyczne wyniki i stan roboczy opisują wcześniejsze momenty; po skutecznym commicie/push oczekiwany jest czysty katalog i pusty staging.

## 15. OPT1 — implementacja rozwiązania 3F-C1-R05 (03.12.2026)

### 15.1. Punkt startowy i status

Wejście zweryfikowane przed zmianami: `master`, HEAD = lokalny `origin/master` = rzeczywisty zdalny `master` = `9bdd3461186f21573694067a6682c3bc834a15a0`, czysty katalog i pusty staging. Pakiet C1 jest formalnie zamknięty. Formalny baseline pozostaje **4555/4555** (.NET 3978 + GUS offline 13 + React 400 + Playwright 164), z macierzą 112/112 wliczoną w tę liczbę. Właściciel zlecił implementację zaakceptowanych OPT1.1–OPT1.8 i T01–T08. Historyczny §14.8 opisuje stan sprzed tego zlecenia. OPT1 nie jest formalnie zaakceptowany; nie wykonujemy commita/push ani kolejnego pakietu.

### 15.2. Realizacja decyzji

| Decyzja | Wykonanie |
|---|---|
| OPT1.1 B / T08 | Zmiany Infrastructure, testy i trzy istniejące dokumenty; bez migracji i rozszerzenia modułów |
| OPT1.2 B / T02 | Niezależny, warunkowy staging całej pierwotnej kolekcji Lines/Participants w istniejącym scope i checkpoincie A02 |
| OPT1.3 B / T01 | Czysty detektor O(n), trwałe Id; świeże mapy SQL i RowVersion w jednym batchu z trzema result setami, pod ochroną nagłówka |
| OPT1.4 B / T03 | Jeden parametryzowany UPDATE na kolidującą kolekcję; istniejący INDEX, TenantId i SalesInvoiceId; bez FORCESEEK na UPDATE i bez fallbacku |
| OPT1.5 B / T04 | Bezpośrednie, filtrowane odczyty trzech wskazanych kolekcji; ukierunkowany FORCESEEK po odtworzeniu problemów planów |
| OPT1.6 B | RCSI ON rekomendowane produkcyjnie, RCSI OFF obsługiwane i testowane; żadnej zmiany ustawień roboczej bazy |
| OPT1.7 C / T07 | Dotychczasowe konflikty wersji, anulowanie, mapowanie błędów technicznych i idempotencja; brak nowych retry |
| OPT1.8 B | Funkcjonalne testy SQL, macierz MARS/RCSI, rollback i współbieżność realnych dokumentów, profile i pełna regresja |
| T05 / OPT1-A01 | Limity i offsety 10000/100; obie kolekcje sprawdzane przed pierwszym UPDATE, obliczenia kontrolne w long |
| T06 | Ograniczony guard SaveChanges odrzuca kolizję bez przygotowania, nie wykonuje stagingu |

Detektor buduje słownik właścicieli pierwotnych ordinali. Staging jest potrzebny, gdy docelowy ordinal należał do innego Id, także usuwanego. Przeliczenie, edycja wartości, dopisanie na końcu, usunięcie ostatniego i wyczyszczenie kolekcji nie wymagają stagingu. Usunięcie ze środka z kompresją, wstawienie, zamiana i zastąpienie Id mogą go wymagać. Decyzja jest osobna dla każdej kolekcji.

`SalesInvoiceOrdinals` sprawdza poprawność map pierwotnych i docelowych, kompletność grafu względem trackera i SQL, Added wobec istniejących Id oraz OriginalValues istniejących encji. Wartości dopuszczalne to 1..10000 i 1..100, unikalne w danej kolekcji; przestrzeń tymczasowa wynosi odpowiednio 10001..20000 i 101..200. Kontrola sumy używa long. Błędne dane pierwotne/kontrakt dają wyjątek techniczny, błędny target — istniejący SalesInvoiceValidationException, stara wersja — SalesInvoiceConflictException. Nie ma zmiany publicznego kontraktu API.

Po UPDATE liczba rekordów musi odpowiadać mapie SQL. Każda istniejąca encja dostaje OriginalValue ordinalu po przesunięciu; pozostające encje mają wymuszony końcowy zapis ordinalu, także przy niezmienionej pozycji. Deleted pozostaje Deleted, Added nie jest przesuwane. Nie ma AcceptAllChanges pomiędzy stagingiem i zapisem EF. Metadane przygotowania są lokalne dla kontekstu, natywnej transakcji, tenanta, dokumentu i dokładnych map docelowych; using usuwa je także po błędzie. Nie ma cache map między operacjami. Kolejny zapis i drugi kontekst współdzielący transakcję czytają nowy stan SQL.

Guard działa po istniejących bramkach autoryzacji i dokumentu/nagłówka, przed historią i bazowym SaveChanges. Analizuje wyłącznie Added/Deleted/zmienione ordinale Lines i Participants, pomija usuwany agregat. Nowy agregat ma pusty stan pierwotny. Zapis wartości bez zmiany ordinalu i dotychczasowe ścieżki numeracji/statusów nie potrzebują dodatkowego przygotowania. Bezpośredni zapis kolizji kończy się przed DML. Nie rozszerzono kontraktu transakcji ani gwarancji na dowolny natywny SQL.

Przegląd writerów objął Add/Save/Delete/Unapprove repozytorium faktur, InvoiceNumberingRepository i SalesInvoiceOperationExecutor. Tworzenie grafu jest niekolizyjne, kasowanie agregatu pomijane przez guard, numeracja i zmiany statusu nie przestawiają ordinali. Edycja/przeliczenie używają chronionego SaveAsync. Inne moduły nie mają osobnego produkcyjnego writera Lines/Participants; ogólne bezpośrednie SaveChanges nadal podlega guardowi. Nie dodano ogólnego frameworka persystencji.

### 15.3. Decyzje implementacyjne i diagnostyka przed/po

Odczyt LINQ ograniczony TenantId/SalesInvoiceId zachowuje materializację owned i używa istniejącego accessora kolekcji EF, potem dotychczasowej ponownej kontroli RowVersion i Attach. Próba FromSql z hintem wygenerowała dodatkowe, niehintowane self joiny tabel dzielonych z owned; te skany nadal blokowały odczyt przy RCSI OFF. Przyjęto mały interceptor wyłącznie trzech jawnie oznaczonych TagWith odczytów, dodający hint do pojedynczego dostępu do tabeli. Nieobsługiwany kształt zapytania jest odrzucany. To zależność od SQL generowanego przez EF, wymagająca ponownej weryfikacji przy aktualizacji providera.

Początkowe testy pełnych dokumentów wykazały dodatkowo KEY/S na split SELECT `SalesInvoiceTaxSummaries` przy RCSI OFF. Dlatego ta kolekcja również otrzymała bezpośredni odczyt i wskazanie istniejącego indeksu tenant–dokument–TaxCode. Nie hintowano pozostałych kolekcji profilaktycznie. Mapy Id/Ordinal używają FORCESEEK z dwoma początkowymi kluczami właściwego indeksu; zamykamy reader przed kolejną komendą.

| Badany dostęp, mały zbiór | Przed optymalizacją | Po optymalizacji |
|---|---|---|
| UPDATE Lines, RCSI OFF/ON | Clustered Index Scan PK, KEY/U, LCK_M_U, B oczekuje na A | INDEX istniejącego IX, obserwowany Index Seek; B kończy się przy otwartym A |
| UPDATE Participants, RCSI OFF/ON | Clustered Index Scan PK, KEY/U, LCK_M_U | INDEX istniejącego IX, obserwowany Index Seek; B kończy się przy otwartym A |
| SELECT Participants, RCSI OFF | Clustered Index Scan PK, KEY/S, LCK_M_S | FORCESEEK IX, Index Seek + lookup PK; B kończy się przy otwartym A |
| SELECT Participants, RCSI ON | Scan może zakończyć się dzięki wersjonowaniu | Ukierunkowany seek kończy się również przy RCSI ON |
| SELECT Lines / TaxSummaries, RCSI OFF | W przebiegach produkcyjnej ścieżki skany split/owned joinów blokowały B | Bezpośrednie oznaczone odczyty; pełna macierz współbieżności przechodzi |

Nazwy indeksów: `IX_SalesInvoiceLines_TenantId_SalesInvoiceId_Ordinal`, `IX_SalesInvoiceParticipants_TenantId_SalesInvoiceId_Ordinal`, `IX_SalesInvoiceTaxSummaries_TenantId_SalesInvoiceId_TaxCode`. Nie zmieniono ich definicji. INDEX nie gwarantuje seeka w dowolnym przyszłym planie. W planach SELECT dopuszczalny jest lookup po PK; nie jest to skan cudzych dokumentów. Wariant diagnostyczny z połączeniem po Id również kończył się dla Lines (Clustered Index Seek), ale nie został wdrożony, ponieważ zaakceptowany wariant INDEX spełnił badane kryteria. Nie ma automatycznego fallbacku.

Dowody DMV i XML planów estymowanych z cache: `%TEMP%/xksef-opt1/{baseline,index,join}-{False,True}.json` dla Lines oraz `%TEMP%/xksef-opt1-participant-diagnostic/{update,read}-{baseline,index}-{False,True}.json` dla Participants. Obejmują aktualne wait_type, wait_resource i blokującą sesję. Są to diagnostyczne eksperymenty, nie dodatkowe przypadki regresji; natywne warianty porównawcze wykonywano wyłącznie w bazach fixture. Metryki kosztów/liczebności w planie są estymacjami, nie rzeczywistymi odczytami.

### 15.4. Profile i pomiary

Każdy profil wykonano przy RCSI OFF i ON: A zapisuje realny dokument i utrzymuje otwartego kontrolowanego rodzica; B z osobnym kontekstem i połączeniem musi zakończyć pełny produkcyjny zapis przed COMMIT A (limit 8 s). Dwa przebiegi to brak stagingu oraz odwrócenie obu kolekcji. Zmieniono kolejność tenantów między przebiegami. Średni/większy profil ma rozkład 80/20; mały po jednym dokumencie tenanta. Statystyki Lines/Participants zamrożono po pierwszej partii 20 dokumentów (mały już kompletny), potem dopisano resztę; przed drugim przebiegiem wykonano FULLSCAN. Nie jest to pełny iloczyn wszystkich możliwych stanów statystyk i kompilacji.

| Dokumenty / Lines / Participants | Rekordy stagingu dokumentu B (Lines/Participants) | Komendy B bez/z stagingiem | Odczyty logiczne Lines, OFF/ON | Odczyty logiczne Participants, OFF/ON |
|---|---:|---:|---:|---:|
| 2 / 6 / 4 | 3 / 2 | 25 / 27 | 42 / 42 | 26 / 26 |
| 300 / 3000 / 600 | 10 / 2 | 25 / 27 | 146 / 157 | 32 / 33 |
| 2000 / 40000 / 4000 | 20 / 2 | 25 / 27 | 378 / 379 | 30 / 30 |

Tabela pochodzi z celowanego `profile-verified.trx`. Odczyty to rzeczywiste komunikaty STATISTICS IO, zsumowane dla dwóch zapisów B wraz z wczytaniem, mapami i końcowym DML; nie są kosztem samego stagingu. Różnice pojedynczych stron zależą też od rozkładu losowych Guid. Komendy obejmują natywne applocki i batch map; nie obejmują BEGIN/COMMIT ani polecenia włączającego pomiar. To wykonania komend SqlClient/roundtripy wykonania, nie liczba pakietów TDS. Batch map to trzy SELECT w jednym wykonaniu. 25/27 porównuje dwa tryby nowej wersji, nie jest pomiarem całej starej ścieżki na tych samych danych. Strukturalnie usunięto dwa zbędne stagingowe UPDATE przy braku kolizji. Każdy rzeczywiście kolidujący dokument ma dokładnie jeden stagingowy UPDATE na kolekcję, zero dla niekolidującej. Końcowe liczniki dokumentów i dzieci sprawdzane są w SQL.

W sześciu profilach ostatni plan stagingu Lines z cache pokazał seek wskazanego IX. Nie rejestrowano tam osobno każdego operatora obu UPDATE; osobny eksperyment Participants dostarcza niezależnego planu tej tabeli. Dane i plany są w `profile-verified.trx` i końcowym TRX. Duże profile używają MARS OFF; pełny iloczyn MARS/RCSI pokrywają małe rzeczywiste dokumenty i testy bezpieczeństwa. Wyniki LocalDB nie stanowią benchmarku produkcyjnego ani dowodu braku eskalacji blokad/deadlocków przy dowolnym obciążeniu.

### 15.5. Testy i zachowanie A01/A02

Dodano **184 unikalne przypadki .NET**; powtórzenia i eksperymenty nie są doliczane:

| Grupa | Nowe przypadki |
|---|---:|
| 9 operacji × obie kolekcje × 4 konfiguracje, staging 0/1 i końcowe dane | 72 |
| Czysty detektor, właściciel usuwany/zastępowany | 2 |
| Niewiarygodne OriginalValues | 4 |
| Bezpośrednie kolizje obu kolekcji | 8 |
| Granice pierwotnych ordinali i nieprawidłowy SQL | 16 |
| Nieprawidłowy target / niekompletny graf | 16 |
| Niezależne rzeczywiste dokumenty: ten sam/obcy tenant, staging/brak | 16 |
| Błąd w stagingu, po obu UPDATE przed EF, po EF, anulowanie i fatalny rollback | 36 |
| Kolejne zapisy przez współdzielone kontrolowane konteksty | 4 |
| Ponownie dołączony kompletny graf, wartości owned i staging/brak | 4 |
| Trzy profile × RCSI OFF/ON | 6 |
| **Razem** | **184** |

Pełna nowa macierz obejmuje 176 przypadków, po 44 na MARS OFF/RCSI OFF, OFF/ON, ON/OFF, ON/ON. Dwa testy detektora i sześć profili są poza tą macierzą. Dotychczasowe 112 zachowano bez osłabiania asercji. Nie uruchamiamy całego zestawu .NET cztery razy. Dla niezależnych dokumentów B kończy się przed COMMIT A, z barierą otwartej transakcji; przy niepowodzeniu pobierany jest DMV. Nie zastępujemy dokumentów pustymi Draftami. Ten sam dokument i konflikt wersji pozostają sprawdzane przez dotychczasowe C1/NumberingC1 i repozytoryjne testy pełnej regresji.

Nowe testy rollbacku odwracają obie kolekcje, weryfikują brak tymczasowych ordinali, odłączenie grafu, brak późniejszego zapisu i możliwość ponownego wczytania. Udany lokalny rollback zachowuje wcześniejszy marker pracy rodzica; fatalny błąd odbiera możliwość COMMIT zarówno EF, jak i przechwyconemu natywnemu uchwytowi oraz wycofuje wcześniejszą pracę. Dotyczy pełnej macierzy. Metadane przygotowania są usuwane w każdym wariancie. A01/A02 oraz C1.1–C1.6 pozostają w istniejących scope/bramkach; nie przeniesiono DML przed checkpoint.

### 15.6. Przebiegi pośrednie i końcowa regresja

Niepowodzenia pośrednie pozostają jawne: pierwsze 72 funkcjonalne przeszły; pierwsza współbieżność 8/16 ujawniła tax-summary scan; kolejny zestaw 66/70 ujawnił cztery skany self joinów owned przy RCSI OFF. Po przejściu na oznaczone LINQ odczyty wszystkie 16 testów współbieżności i 16 negatywnych grafu/targetu przeszły. Sześć profili początkowo odrzucono, ponieważ testowy seeder próbował zapisać dwóch tenantów w jednym SaveChanges; poprawiono seeder na osobne grupy tenantowe bez osłabienia guarda C1. Jedna kompilacja testu miała błędny namespace wyjątku, poprawiony. Profile i powtórne stagingi następnie przeszły 10/10. Próba przebudowy podczas aktywnego testhosta zakończyła się MSB3021/MSB3027 z powodu blokady DLL przez testhost; wymaga sekwencyjnego build/test, nie zmiany kodu produkcyjnego. Nie dodano retry maskującego te błędy.

Pierwsza pełna regresja zakończyła się **4142/4146, 4 błędy, 0 pominięć, 19 min 6 s** (`regression.trx`), w tym wszystkie 168 ówczesnych nowych przypadków OPT1 przeszły. Ujawniła cztery timeouty istniejącej bariery testowej DraftStagingGate: zwykła edycja/pusty Draft celowo nie wykonuje już stagingowego UPDATE. Dostosowano barierę do SavingChanges bazowego EF, wywoływanego przez AppDbContext już po istniejącej ochronie dokumentu/nagłówka i przed EF DML. Zachowano wszystkie asercje konkurujących approve/delete/save, niezależnych dokumentów, konfliktów wersji i danych końcowych. Nie przywrócono zbędnego stagingu na potrzeby testu. To cztery istniejące przypadki, bez przyrostu licznika. Dodano ponadto 16 nowych przypadków jawnie obejmujących obie kolekcje guarda, ponowne dołączenie z niepustymi owned i błąd po obu stagingach; są wliczone w 184 powyżej. Celowane potwierdzenie po tych zmianach: **52/52, 0 błędów/pominięć, 2 min 21 s**, `completion-targeted.trx`.

Pełny przebieg po zmianach bariery i uzupełnieniu przypadków zakończył się **4161/4162, 1 błąd, 0 pominięć, 23 min 10 s** (`regression-verified.trx`). Wszystkie 184 nowe przypadki, 1034 Integration i 99 NumberingC1 przeszły. Jeden istniejący test WPF `InvoiceGridNativeCopyKeepsLocalDatePolishNumbersNullsAndZeros(purchase: False)` odczytał pusty systemowy schowek zamiast dwóch wierszy. Analiza wskazuje bezpośrednie Copy/GetText globalnego schowka; przyczyny pojedynczego pustego odczytu nie potwierdzono. Inny test natywnego kopiowania, `InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests(purchase: True)`, przeszedł, lecz trwał 2 min 26 s — to wyjaśnia długą przerwę w logu, bez aktywnego oczekiwania SQL. Cztery przypadki natywnego kopiowania przeszły osobno 4/4 (`wpf-clipboard.trx`, 1 s), bez zmian źródeł i asercji. Przebiegu nie przerywano. Powtórzono pełny zestaw na tych samych binariach z diagnostyką ewentualnego zawieszenia. Nie zastępujemy pełnej regresji tym powtórzeniem czterech testów.

**Końcowa pełna regresja przeszła: 4162/4162 .NET, 0 błędów i 0 pominięć, 19 min 16 s**, `regression-final.trx` (2026-12-03, 14:59:49–15:19:05 Europe/Warsaw). Potwierdzone TRX: 1034 Integration, 3128 pozostałych, wszystkie 184 nowe przypadki oraz 99 NumberingC1. Cztery przypadki natywnego kopiowania WPF przeszły także w tym pełnym przebiegu; wcześniejszego niepowodzenia nie usunięto z raportu. Blame potwierdził zakończenie wszystkich testów, bez potrzeby pliku sekwencji/dumpa. Hashe SHA-256 dziewięciu plików C# kodu i testów są niezmienione od zamrożenia przed końcowymi przebiegami; późniejsze zmiany dotyczą wyłącznie dokumentacji.

| Zestaw | Formalny baseline C1 | Końcowa weryfikacja OPT1 | Przyrost |
|---|---:|---:|---:|
| .NET z opt-in SQL quota | 3978 | **4162** | **184** |
| GUS offline safety | 13 | **13** | 0 |
| React/Vitest | 400 | **400** | 0 |
| Playwright | 164 | **164** | 0 |
| **Łącznie** | **4555** | **4739** | **184** |

Wszystkie końcowe zestawy: **0 błędów/pominięć**. GUS `gus-final.trx`: 137 ms; React 17 plików, 2,87 s; Playwright 5,8 min. Powtórzeń, diagnostyki i wcześniejszych przebiegów nie doliczono do liczby unikalnych przypadków. 4739 jest wynikiem weryfikacji implementacji, nie nowym formalnie zaakceptowanym baseline.

| MARS | RCSI | Nowa pełna macierz OPT1 | W tym współbieżność niezależnych dokumentów |
|---|---|---:|---:|
| OFF | OFF | 44/44 | 4/4 |
| OFF | ON | 44/44 | 4/4 |
| ON | OFF | 44/44 | 4/4 |
| ON | ON | 44/44 | 4/4 |
| **Razem** | | **176/176** | **16/16** |

Dotychczasowe 112/112 zachowano w pełnej regresji; z nowymi 176 daje to 288 unikalnych przypadków macierzy, już wliczonych w .NET. Pozostałe osiem nowych to sześć profili RCSI i dwa testy detektora. Plan stagingu Lines w każdym z sześciu profili również w przebiegu `regression-verified.trx` pokazał seek właściwego IX; osobne plany Participants opisuje §15.3.

Artefakty: `%TEMP%/xksef-opt1-tests/` (TRX), `%TEMP%/xksef-opt1-regression-final.log`, `xksef-opt1-build-final.log`, `xksef-opt1-web-build-final.log`, `xksef-opt1-react-final.log`, `xksef-opt1-playwright-final.log`, `xksef-opt1-ef-final.log`. Pełna regresja używa istniejących `GusQuota.Sql.runsettings`; GUS dodatkowo wyłącznie offline safety, Playwright lokalny preview/mockowane API. Nie wywoływano live KSeF/GUS ani roboczej bazy.

Końcowy build całego rozwiązania po wszystkich zmianach: **0 błędów, 2 istniejące NU1510, 32,90 s**. Wcześniejsze przebudowy pokazały także istniejące xUnit2031/CS8765/CS8602; nie pozostawiono nowego EF1002 (dwa stałe parametryzowane SQL zamiast interpolacji nazwy tabeli). TypeScript `tsc --noEmit` i Vite przeszły przez `npm run build`, z istniejącym ostrzeżeniem chunk >500 kB. Skaner diagnostyki: 3 pliki, 0 ustaleń. EF `has-pending-model-changes`: brak różnic modelu/migracji. Sandboxowa próba npm test zatrzymała się na `spawnSync git EPERM`; ten sam zestaw poza ograniczeniem uruchamiania procesów potomnych przeszedł 400/400. Nie zmieniano skanera ani testów React. Pozostają środowiskowe ostrzeżenia Node ExperimentalWarning/FORCE_COLOR/NO_COLOR oraz komunikat VSTEST_ARTIFACTS_DIRECTORY w GUS.

Polecenia odtworzenia końcowych kontroli (sekwencyjnie build przed testami .NET):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet test xKsef.Tests/xKsef.Tests.csproj --settings xKsef.Tests/GusQuota.Sql.runsettings --no-build --no-restore -m:1 -nr:false --blame-hang --blame-hang-timeout 3m --logger 'console;verbosity=normal' --logger 'trx;LogFileName=regression-final.trx' --results-directory "$env:TEMP/xksef-opt1-tests"
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore -m:1 -nr:false --filter FullyQualifiedName~GusBirLoginOnlySafetyTests --logger 'trx;LogFileName=gus-final.trx' --results-directory "$env:TEMP/xksef-opt1-tests"
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
# w xKsef.Web:
npm run build
npm test
npm run test:e2e
# w repozytorium:
git diff --check
```

### 15.7. Manifest i granice odbioru

Zmodyfikowane istniejące pliki (6):

- `xKsef.Infrastructure/Persistance/AppDbContext.cs`
- `xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs`
- `xKsef.Tests/Integration/SalesInvoiceOperationAuditTests.cs`
- `docs/SalesInvoiceImplementationPlan.md`
- `docs/XKSEF_CONTEXT.md`
- `docs/C1_AUTHORIZATION_MAINTENANCE.md`

Nowe pliki (6):

- `xKsef.Infrastructure/Persistance/SalesInvoiceOrdinals.cs`
- `xKsef.Infrastructure/Persistance/SalesInvoiceReadInterceptor.cs`
- `xKsef.Tests/Integration/SalesInvoiceOrdinalTests.cs`
- `xKsef.Tests/Integration/SalesInvoiceOrdinalSafetyTests.cs`
- `xKsef.Tests/Integration/SalesInvoiceOrdinalConcurrencyTests.cs`
- `xKsef.Tests/Integration/SalesInvoiceOrdinalProfileTests.cs`

Zależność od nazw/kluczy indeksów i kształtu oznaczonego SQL jest jawna. SQL 8622 lub brak indeksu pozostaje błędem technicznym, bez fallbacku i bez ujawniania SQL w walidacji użytkownika; nie podlega klasyfikacji BusinessFailure i zapisowi trwałego Failed. Dotychczasowa klasyfikacja 1205/1222/-2 i anulowania pozostaje bez zmian. Nie wymuszano osobnego testu usunięcia indeksu/8622; brak specjalnego mapowania wynika z kodu. Nie badano produkcyjnej skali, ADR/PVS, nieograniczonych rozmiarów transakcji ani wszystkich planów i stanów statystyk. Granice 10000/100 sprawdzono jako wartości ordinali, bez pomiaru wydajności/eskalacji dla pojedynczej faktury mającej 10000 pozycji (profile mają maksymalnie 20 pozycji na dokument). RCSI nie usuwa konfliktów UPDATE. Zalecenie operacyjne RCSI i monitorowanie opisuje dokument utrzymaniowy. Dotychczasowe zaakceptowane ograniczenie R03 pozostaje bez zmian.

R05 jest rozwiązane implementacyjnie w zweryfikowanych scenariuszach; formalne zamknięcie ustalenia wymaga niezależnego przeglądu i decyzji właściciela. OPT1-A01 ma implementacyjną ochronę zakresów i testy, również podlega przeglądowi. Nie potwierdzono nowego ustalenia Critical/High/Medium. **Obserwacja Low dotycząca testów/środowiska:** pojedynczy pusty odczyt systemowego schowka WPF, nieodtworzony w celowanym powtórzeniu, bez potwierdzonej przyczyny i bez dowodu związku z OPT1. Nie zmieniano WPF ani asercji w tym zakresie; pozostaje jawne ryzyko powtarzalności testu używającego globalnego zasobu systemowego. Ocena podlega niezależnemu audytowi. OPT1 nie jest formalnie zaakceptowany i nie zmienia formalnego baseline C1. Bez commita/push i kolejnego pakietu.

Stan końcowy: **master**, HEAD/lokalny origin/master/odczytany zdalny master nadal `9bdd3461186f21573694067a6682c3bc834a15a0`; **6 M/6 N, 0 staged, brak usunięć**. `git diff --check` i kontrola whitespace nowych plików poprawne; informacje LF→CRLF są komunikatem konwersji, nie błędem. Kontrola metadanych LocalDB po regresji nie wykazała pozostałych baz z bieżących przebiegów; trzy wcześniejsze bazy testowe (utworzone 28.11 oraz 03.12 o 08:15) pozostawiono bez zmian. Nie pozostawiono własnych aktywnych procesów testowych ani transakcji fixture. **OPT1 jest gotowy do niezależnego audytu**, z jawną obserwacją Low schowka i granicami pomiarów. Punkt wznowienia: niezależny przegląd i formalna decyzja właściciela; bez commita/push i bez kolejnego pakietu.

### 15.8. Formalne zamknięcie OPT1 — 2026-12-03

Właściciel formalnie zaakceptował i zamknął OPT1 po pozytywnym niezależnym audycie. OPT1.1–OPT1.8 i OPT1-T01–OPT1-T08 są zrealizowane i zaakceptowane. 3F-C1-R05 jest rozwiązane i zamknięte w granicach zaakceptowanych scenariuszy; OPT1-A01 jest rozwiązane i zamknięte. Wcześniejsze zapisy o oczekiwaniu na audyt/odbiór i niezaakceptowanym pakiecie pozostają historią.

Nowy obowiązujący baseline projektu: **4739/4739** — .NET **4162/4162**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć. Historyczny baseline C1 **4555/4555** pozostaje zachowany; przyrost wynosi **184 unikalne przypadki**. Niezależnie wykonane **64/64** testy audytowe potwierdzają wybrane scenariusze i nie są doliczane do baseline. Wynik audytu: **0 Critical, 0 High, 0 Medium, 1 Low**, brak poprawek blokujących odbiór.

**OPT1-AUD-R01 — otwarte, nieblokujące zadanie utrzymaniowe (Low).** SalesInvoiceReadInterceptor rozpoznaje marker tylko na początku komendy i liczy dopasowania FROM, więc dodatkowy self-join może zostać zaakceptowany z hintem tylko dla jednego dostępu, a marker poprzedzony komentarzem może zostać pominięty. Dla bieżących zapytań produkcyjnych nie potwierdzono regresji. Zalecane jest lokalne uszczelnienie rozpoznawania pełnego markera i dodatkowych odwołań do tabeli oraz dodanie testów kształtów SQL. **Ponowna analiza obowiązkowo najpóźniej przy aktualizacji EF Core lub zmianie zapytań objętych interceptorem.** Poprawki nie implementowano w zamykanym pakiecie.

Zachowano ograniczenia §15.3–15.7: brak wymuszenia 8622, zależność od nazw/struktury indeksów i SQL EF, granice profili i brak gwarancji usunięcia wszystkich blokad/deadlocków. XML planów ma charakter estymowany; STATISTICS IO i DMV stanowią rzeczywiste pomiary. Wyniki nie są benchmarkiem produkcyjnym. RCSI ON pozostaje rekomendacją z monitorowaniem version store, przestrzeni dyskowej, I/O i długotrwałych transakcji (§ dokumentu utrzymaniowego). Pojedyncza obserwacja pustego schowka WPF ma niepotwierdzoną przyczynę i nie jest nowym potwierdzonym defektem OPT1.

**Punkt wznowienia:** końcowe rozliczenie i formalny odbiór całego etapu 3 / pakietu 3F według §6 (po odebranych 3F-A, 3F-B, 3F-C1 i OPT1), na osobne zlecenie właściciela. Zamknięcie OPT1 nie oznacza automatycznego odbioru całego etapu 3. Następny etap głównego planu to etap 4 — pełny kalkulator i walidacja — dopiero po odbiorze etapu 3. Nie rozpoczęto następnego pakietu ani etapu 4.

Zasada dalszego rozwoju: optymalizacje infrastrukturalne podejmujemy w odpowiedzi na rzeczywiście potwierdzone problemy lub konkretne wymagania, unikając nieuzasadnionego rozszerzania architektury.

Przy formalnym zamknięciu zmieniono wyłącznie trzy istniejące dokumenty. Kod i testy zachowano; pełnej regresji nie powtarzano. Manifest jednego commita pozostaje w §15.7 (12 plików). Commit: `Optimize sales invoice persistence and resolve R05`; zwykły push origin/master, bez force push. Po publikacji wymagane zgodne HEAD, lokalny origin/master i rzeczywisty zdalny master oraz czysty katalog i pusty staging.

## 16. Formalne zamknięcie całego etapu 3 i 3F — 2026-12-03

Właściciel formalnie zaakceptował cały etap 3, łącznie z 3F, po pozytywnym końcowym rozliczeniu wymagań §6. Potwierdzono kompletność fundamentów domenowych, statusów i kontraktów, persystencji i migracji, historii i snapshotów, idempotencji i współbieżności, uprawnień, dostępnego API oraz pełnej regresji i dokumentacji. Wszystkie pakiety 3A–3F, części 3F-A/3F-B/3F-C1 oraz OPT1 są odebrane. Poprawki 3E-A01–A05 i C1/R01–R04 pozostają objęte wcześniejszymi odbiorami. R05 jest zamknięte w granicach zaakceptowanych scenariuszy, OPT1-A01 rozwiązane i zamknięte. Daty, wyniki i decyzje wcześniejszych odbiorów w §8–§15 pozostają historią bez ich nadpisywania. Specyfikacja 2.2 i zaakceptowane decyzje biznesowe są bez zmian; zakres etapów 4–17 nie został rozszerzony.

Obowiązujący baseline: **4739/4739** — .NET **4162/4162**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć. Historyczne wyniki, w tym 4321 i C1 4555, pozostają zachowane; OPT1 wnosi 184 unikalne przypadki. Niezależny audyt OPT1 64/64 nie zwiększa baseline. Odbiór wykorzystuje końcowe artefakty §15.6; przy zamknięciu zmieniono wyłącznie dokumentację, dlatego nie powtarzano regresji.

Otwarte **OPT1-AUD-R01 (Low)** pozostaje nieblokującym zadaniem utrzymaniowym: lokalne uszczelnienie rozpoznawania pełnego markera i dodatkowych dostępów do tabeli oraz testy kształtów SQL. Ponowna analiza obowiązkowo najpóźniej przy aktualizacji EF Core lub zmianie zapytań objętych interceptorem. Zachowano zaakceptowane granice C1/OPT1 i protokołu writerów, ograniczenie R03, niewymuszony 8622, zależność od indeksów i SQL EF, granice profili, estymowany charakter XML planów oraz rzeczywiste STATISTICS IO/DMV. Nie gwarantujemy eliminacji wszystkich blokad/deadlocków ani wydajności produkcyjnej. RCSI ON pozostaje rekomendacją z monitorowaniem version store, dysku, I/O i długich transakcji. Zachowano pojedynczą obserwację schowka WPF o niepotwierdzonej przyczynie. D2, wymuszanie protokołu w bazie oraz dalsze optymalizacje stronicowania/skali pozostają świadomie odłożone, bez nowego zlecenia implementacji.

**Odbiór kodu jest odrębny od wdrożenia.** Migracje 3D/3E na roboczej bazie pozostają niewykonane; wymagają osobnego kontrolowanego działania operatora. W tym zamknięciu nie wykonywano migracji ani jakichkolwiek zmian bazy. Odbiór nie upoważnia do uruchomienia nowej aplikacji na niezgodnym schemacie.

**Dokładny punkt wznowienia — etap 4, pełny kalkulator i walidacja:** rozliczenie istniejącego kalkulatora i walidatorów względem wymagań etapu 4 oraz przygotowanie referencyjnych przypadków obliczeniowych, szczególnie mieszanych metod VAT i dokładnej alokacji rabatu. To przyszłe zadanie na osobne zlecenie; nie rozpoczęto jego projektowania ani implementacji. Źródłem zakresu pozostaje §3, pozycja 4 planu i obowiązująca specyfikacja.

Podział odpowiedzialności: decyzje biznesowe i funkcjonalne podejmuje właściciel; istotne decyzje architektoniczne i bezpieczeństwa wymagają wspólnego uzgodnienia; zwykłe szczegóły implementacyjne rozstrzygamy samodzielnie w ramach zaakceptowanych wymagań. Zachowujemy niezależne audyty i formalne odbiory. Unikamy nadmiernego projektowania i nieuzasadnionych optymalizacji; prace infrastrukturalne wynikają z potwierdzonych problemów lub konkretnych wymagań.

Zakres zamknięcia: wyłącznie SalesInvoiceImplementationPlan.md i XKSEF_CONTEXT.md, kontrola spójności i git diff --check. Jeden commit `Close sales invoice implementation stage 3`, zwykły push origin/master, bez force push; po publikacji kontrola zgodności HEAD, lokalnego i zdalnego master oraz czystego katalogu i stagingu. Kod, testy, konfiguracje i schemat bazy bez zmian.
## 17. Pakiet 4A — kontrakty obliczeń, model danych i walidacja Draft

### 17.1. Nadrzędne decyzje właściciela — 2026-12-03

Właściciel zaakceptował podział etapu 4 na pakiety 4A–4C. **B2 zastępuje wcześniejszy wybór metody VAT per pozycja:** metoda jest wspólna dla dokumentu, cztery dotychczasowe wartości enumów pozostają bez zmian, PriceBasis pozostaje per pozycja. W metodach sumacyjnych VAT grupy wynika z sumy podstaw według stawki. Nie alokujemy różnic VAT/netto/brutto na pozycje; każda pozycja i podsumowanie zachowują własną zależność netto+VAT=brutto. Różnice sum pozycji i podsumowania są prawidłowe, nie wymagają akceptacji i nie oznaczają niekompletnych obliczeń. Kwota do zapłaty wynika z podsumowania dokumentu. Starsze zapisy o metodzie per pozycja i alokowaniu różnic są historyczne i ustępują B2.

4A: kontrakty, rabat na jednostkę, reprezentacja niekompletności i wyników przed globalnym rabatem, techniczna walidacja Draft, model EF/migracja i testy. 4B: docelowy kalkulator, dokładna alokacja i jej niewykonalność, VAT PLN, pełne wyniki częściowe i konwersja typu ceny. 4C: kalkulator React, wspólne wektory i końcowa integracja/odbiór. Dopuszczalne minimalne zmiany kalkulatora w 4A służą bezpiecznej obsłudze kontraktów; niewspierane obliczenia nie mogą prowadzić do zatwierdzenia. Istniejących obliczeń nie oznaczamy nową wersją docelowego algorytmu.

Draft zachowuje biznesowo błędną ilość/cenę i rabaty w technicznych zakresach; skale: ilość 6, cena/rabat jednostkowy 8, procent 4, kwota rabatu całej pozycji/globalnego 2. Błędne identyfikatory, relacje tenantowe, przekroczenie technicznego zakresu i precyzji nadal blokują zapis. Bez cichego zaokrąglania wejścia.

Właściciel dopuszcza utratę obecnych danych testowych, ale preferujemy prostą migrację zachowującą dane. Nie usuwamy historii migracji. Nadal chronimy historyczne zatwierdzenia, snapshoty i wersje obliczeń. Nie wykonujemy migracji ani usuwania/odtwarzania roboczej bazy; zaległe 3D/3E również poza tym zadaniem. 4A zaimplementowano i zweryfikowano, bez formalnego odbioru.

### 17.2. Rozliczenie implementacji 4A

Stan wejściowy: `master`, HEAD = lokalny `origin/master` = rzeczywisty zdalny `master` = `49a8d8649c254b14c1ba8753f2e9fdae5fb45a47`, czysty katalog i pusty staging. Etap 3/3F i OPT1 formalnie zamknięte. Zaakceptowany baseline pozostaje **4739/4739** (4162 .NET, 13 GUS offline, 400 React, 164 Playwright). Nowe decyzje zapisano w specyfikacji, planie i kontekście przed implementacją.

| Wymaganie 4A | Realizacja i dowód | Granica |
|---|---|---|
| B2: metoda dokumentu, typ ceny pozycji, stare wartości enumów | Zachowane cztery wartości 0–3; testy kontraktów, czterech metod oraz API/SQL/approve/numbering | Bez metod per pozycja |
| Rabat na jednostkę | `UnitAmount=2`, DTO/wire/ExactDecimal i JSON EF, round-trip 8 miejsc | Sam algorytm w 4B; dodatni i zerowy UnitAmount nie są obecnie obliczane |
| Reprezentacja częściowych wyników | Istniejące nullable wyniki pozycji/sumy, `CalculationComplete`, nowe `CalculationIssues` | Pełny algorytm zachowania wyników każdej poprawnej pozycji pozostaje w 4B |
| Wyniki przed globalnym rabatem | `ResultsBeforeGlobalDiscount`, zachowane wartości linii i grup bazowych PLN, końcowe sumy null | Powstają tylko przy kompletnych pozostałych danych bazowych |
| Techniczna integralność Draft | Zakresy ze znakiem i skale 6/8/4/2, odmowa nadmiernej precyzji/nieznanego enumu/obcych relacji/duplikatów | Bez cichego zaokrąglania |
| Błędy biznesowe mogą pozostać w Draft | Niedodatnia ilość, ujemna cena/rabat, procent >100, nadmierny rabat kwotowy; zapis i ponowny odczyt | Niekompletność/błędy blokują approve i issuance; błędy zatwierdzenia HTTP 422, integralności wejścia HTTP 400 |
| Persystencja i migracja | Dwie kolumny stanu obliczeń, usunięty biznesowy CHECK wejść, testy izolowane Up/Down i modelu | Roboczej bazy nie otwierano ani nie migrowano |
| Bezpieczna integracja kalkulatora | Niezależne pozycje i grupy B2, sumy z grup, brak alokacji różnic; wersja `sales-v3-4a` | To rzeczywista zmiana B2, nie deklaracja algorytmu 4B |
| Historia i gwarancje etapu 3 | Historyczny `sales-v3` czytany według starych reguł; nowy kontrakt snapshotu B2 z wersjonowaną walidacją; testy historycznych kwot i kursu | Nie przepisujemy starych wersji/wyników/snapshotów i nie przeliczamy historii |

Szczegóły kontraktów i zakresów: §28.1 specyfikacji. Nie powielano pola VAT per pozycja ani danych wyników, które już mają poprawną reprezentację nullable. Nie zmieniano autoryzacji, mechanizmu tenantów, numeracji, hashy v1/v2, OperationId, transakcji, RowVersion, savepointów C1/A02, ordinali/receipts OPT1 ani poświadczeń. Kontrola kompletności walidacji wydania korzysta teraz również z rzeczywistych błędów wyniku kalkulatora. Powtórzenie istniejących scenariuszy jest częścią regresji, nie nowym audytem infrastruktury.

**Jawna zależność od 4B:** każdy dodatni rabat globalny, rabat na jednostkę oraz waluta obca otrzymują stan Pending4B i nie mogą zostać zatwierdzone. Nie używamy rozbieżnych gałęzi starego algorytmu do zatwierdzania nowych danych. Przy samym problemie globalnego rabatu i poprawnej podstawie PLN zachowujemy oznaczone wyniki sprzed rabatu. Przy pozostałych nieobliczalnych danych 4A może pozostawić wszystkie wyniki null. Nie rozpoznajemy jeszcze matematycznej niewykonalności ani nie proponujemy najbliższej kwoty. Konwersja typu ceny z zachowaniem ekonomicznej wartości i kalkulator React pozostają poza 4A.

### 17.3. Migracja i ochrona danych

Nowa migracja `20261203202341_AddSalesInvoiceDraftCalculationState`:

- Up usuwa wyłącznie `CK_SalesInvoiceLines_Inputs` (Quantity/UnitPrice >= 0), dodaje wymagane `SalesInvoices.CalculationIssues nvarchar(max)` z domyślnym `N'[]'` oraz `ResultsBeforeGlobalDiscount bit` z domyślnym false.
- Nie zmienia typów decimal, kluczy, tenantowych FK, indeksów, ograniczeń wyników/statusów, numeracji ani tabel historii. Ujemne wejścia są dozwolone w Draft, a wyniki końcowe nadal muszą spełniać istniejące ograniczenia.
- Down przed DDL odmawia przy ujemnej ilości/cenie (SQL 51091), następnie usuwa nowe kolumny i przywraca poprzedni CHECK. To kontrola fizycznej odwracalności schematu, nie uniwersalny rollback aplikacji: nowsze dane/wersje obliczeń nadal wymagają zgodnego kodu.
- Test izolowany sprawdza Up/Down/Up, zachowanie zatwierdzenia i jego JSON, zachowanie `sales-v3`, domyślne wartości nowych pól, odmowę niebezpiecznego Down bez częściowego DDL oraz zgodność EF ze snapshotem. API potwierdza persystencję nowych danych i atomową odmowę zapisu po błędzie technicznym.

Zachowano całą historię migracji. Robocza baza nadal ma 3C według wcześniejszego potwierdzenia operatora; migracje 3D/3E i 4A pozostają na niej **niewykonane**. Nie usuwano danych ani nie zmieniano tej bazy. Odbiór kodu i wykonanie wdrożenia są odrębne.

### 17.4. Weryfikacja i rozliczenie baseline

Dodano **39 unikalnych przypadków .NET**: 20 w SalesInvoice4AContractTests, 17 SQL/API/migracji oraz 2 w SalesInvoiceSnapshotTests. Istniejące przypadki w 13 plikach testów dostosowano do B2, dopuszczalnego błędnego Draft i jawnej granicy Pending4B. Nie usunięto żadnego przypadku ani nie dodano skipów. Historyczny scenariusz kursu/snapshotu nadal jest sprawdzany odrębnie, bez przeliczania. Asercje bezpieczeństwa, tenantów, atomowości i współbieżności pozostają w regresji.

Przebiegi pośrednie ujawniły oczekiwania starej alokacji, biznesowego odrzucenia Draft i dostępności globalnego rabatu/VAT PLN. Dostosowano tylko odpowiednie oczekiwania i fixture obliczeń; nowe przypadki historycznych snapshotów zachowują kontrolę starego kontraktu. Początkowa próba bez uprawnień uruchamiania procesów wykazała EPERM generatora PDF oraz pusty odczyt schowka WPF; nie zmieniano tych testów ani ich asercji. W celowanych SQL wszystkie nowe przypadki przeszły przed doprecyzowaniem asercji kodu HTTP odmowy zatwierdzenia (rzeczywisty 422 zamiast oczekiwanego 400). Jeden build przerwano po braku postępu i ponowiono z wyłączoną współdzieloną kompilacją; build zakończył się poprawnie.

Końcowy build całego rozwiązania: poprawny, 0 błędów, 2 istniejące NU1510. TypeScript/Vite poprawne; model EF zgodny z migracją (także asercja na izolowanej bazie). React **400/400**, GUS offline **13/13**, Playwright **164/164** (5,4 min). Końcowa ponowna pełna regresja .NET **4201/4201** (1051 Integration, 3150 pozostałych), 0 błędów/pominięć, 16,62 min. Łącznie **4778/4778**, przyrost +39 względem formalnego baseline 4739. To wynik weryfikacji 4A i kandydat na następny baseline po odbiorze; nie oznacza formalnej akceptacji pakietu. Artefakty: `%TEMP%/xksef-4a-tests/`, logi `%TEMP%/xksef-4a-*.log`. Pełna regresja korzysta z GusQuota.Sql.runsettings; dotyczy izolowanych baz i stubów, bez live KSeF/GUS i bez roboczej bazy. Kod/testy zamrożono przed tym przebiegiem; hashe SHA256 zapisano w `%TEMP%/xksef-4a-source-hashes-final.json`.

Pierwsza pełna regresja: **4192/4201**, 9 niezgodności testów (16,99 min). Osiem przypadków używało bieżącego EF do zapisu na celowo starszym schemacie, bez nowych kolumn 4A; dziewiąty oczekiwał starego ostatniego ID migracji. Fixture 3C/3D/3E dostosowano do zapisu bieżącym EF na bieżącym schemacie, a następnie przejścia na historyczny schemat podlegający testowi. Guardy Down sprawdzamy na ich własnym schemacie, przed niezależnie zatwierdzanym Down późniejszej migracji. Wszystkie asercje ochrony danych, historii, RowVersion, tenantów, rezerwacji i hashy pozostały. Celowane migracje **11/11**, w tym wszystkie 9 poprawionych przypadków i migracja 4A. Nie zmieniano kodu produkcyjnego po pierwszym pełnym przebiegu. Następnie zamrożono również zmienione fixture i uruchomiono ponownie pełną regresję; końcowe hashe: `%TEMP%/xksef-4a-source-hashes-final.json`, TRX: `%TEMP%/xksef-4a-tests/regression-verified.trx`. Pierwszy nieudany TRX i log pozostają zachowane.

### 17.5. Manifest pakietu i punkt wznowienia

**Stan końcowy 4A — 2026-12-03:** zaimplementowany i zweryfikowany, gotowy do niezależnego audytu. Końcowy TRX potwierdza 4201/4201, zero błędów i pominięć; 1051 Integration oraz 3150 pozostałych. GUS offline 13/13, React 400/400, Playwright 164/164 — łącznie 4778/4778. +39 nowych unikalnych przypadków, 0 usuniętych. Powtórzenia i niezależne historyczne 64/64 OPT1 nie zwiększają baseline. Formalny baseline 4739 pozostaje historycznym obowiązującym punktem odniesienia do czasu odbioru 4A. Zakres C1/OPT1, wcześniejsze ograniczenia i otwarte OPT1-AUD-R01 nie zostały rozszerzone ani zmienione.

Kontrola po testach: wszystkie zamrożone hashe C# zgodne; w trakcie końcowego przebiegu i po nim zmieniano tylko dokumentację. `git diff --check` bez błędów, manifest zgodny z rzeczywistymi plikami, brak usunięć i pusty staging. Gałąź master; HEAD, lokalny origin/master i odczytany rzeczywisty zdalny master zgodne z wejściowym 49a8d8649c254b14c1ba8753f2e9fdae5fb45a47. Bez commita/push. Brak nowej nierozstrzygniętej decyzji wymagającej właściciela w granicach 4A; rekomendacja audytu dotyczy wyłącznie zakresu 4A i jawnych zależności od 4B, nie pełnego kalkulatora ani gotowości produkcyjnej.

Pakiet nie jest formalnie zaakceptowany. Następny krok: niezależny audyt 4A i decyzja odbiorowa właściciela. Dopiero po odbiorze i osobnym zleceniu 4B: docelowy kalkulator z dokładną alokacją rabatu, VAT PLN, pełnymi wynikami częściowymi i konwersją typu ceny. 4C: React i wspólne wektory integracyjne. **4B/4C nie rozpoczęto.** Nie ma nowej nierozstrzygniętej decyzji biznesowej lub architektonicznej w granicach 4A.

Otwarte OPT1-AUD-R01 (Low), obowiązek ponownej analizy interceptora przy aktualizacji EF Core/zmianie objętych zapytań oraz ograniczenia C1/OPT1 z §16 pozostają w mocy. Nie wdrażano nowych optymalizacji, nie zmieniano roboczej bazy, nie wykonywano commita/push. Decyzje biznesowe należą do właściciela; istotne decyzje architektury/bezpieczeństwa uzgadniamy wspólnie, zwykłe szczegóły implementacyjne rozstrzygamy samodzielnie. Audyty i formalne odbiory pozostają osobne.

Manifest: **28 zmodyfikowanych i 5 nowych plików**, bez usunięć; staging pusty.

- M `XKsef.Domain/SalesInvoices/Calculation/InvoiceCalculationResult.cs`
- M `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculator.cs`
- M `XKsef.Domain/SalesInvoices/SalesInvoice.cs`
- M `XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs`
- M `XKsef.Domain/SalesInvoices/SalesInvoiceValidator.cs`
- M `docs/SalesInvoiceFunctionalSpecification.md`
- M `docs/SalesInvoiceImplementationPlan.md`
- M `docs/XKSEF_CONTEXT.md`
- M `xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs`
- M `xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs`
- M `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotValidation.cs`
- M `xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs`
- M `xKsef.Contracts/SalesInvoices/SalesInvoiceWireEnums.cs`
- M `xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`
- M `xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceConfiguration.cs`
- M `xKsef.Tests/Application/SalesInvoiceIssuanceValidatorTests.cs`
- M `xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs`
- M `xKsef.Tests/Domain/FourVatCalculationTests.cs`
- M `xKsef.Tests/Domain/SalesInvoiceCalculationTests.cs`
- M `xKsef.Tests/Domain/SalesInvoiceSettlementTests.cs`
- M `xKsef.Tests/Infrastructure/FourVatCalculationModelTests.cs`
- M `xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs`
- M `xKsef.Tests/Integration/FourVatCalculationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoice3EMigrationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceApiContractAuditTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceBusinessHistoryTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceOperationTests.cs`
- M `xKsef.Tests/Integration/SalesInvoiceTests.cs`
- N `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculationIssues.cs`
- N `xKsef.Infrastructure/Migrations/20261203202341_AddSalesInvoiceDraftCalculationState.Designer.cs`
- N `xKsef.Infrastructure/Migrations/20261203202341_AddSalesInvoiceDraftCalculationState.cs`
- N `xKsef.Tests/Domain/SalesInvoice4AContractTests.cs`
- N `xKsef.Tests/Integration/SalesInvoice4ATests.cs`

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
### Manifest 4B-A — 12 M / 3 N

- M `XKsef.Domain/SalesInvoices/Calculation/FinancialMath.cs`
- M `XKsef.Domain/SalesInvoices/Calculation/InvoiceCalculationResult.cs`
- M `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculationIssues.cs`
- M `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculator.cs`
- M `docs/SalesInvoiceFunctionalSpecification.md`
- M `docs/SalesInvoiceImplementationPlan.md`
- M `docs/XKSEF_CONTEXT.md`
- M `xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs`
- M `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotValidation.cs`
- M `xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs`
- M `xKsef.Tests/Domain/SalesInvoice4AContractTests.cs`
- M `xKsef.Tests/Integration/SalesInvoice4ATests.cs`
- N `docs/analysis/sales-invoice-4ba-vectors.json`
- N `xKsef.Tests/Domain/SalesInvoice4BATests.cs`
- N `xKsef.Tests/Integration/SalesInvoice4BATests.cs`

## Poprawki po niezależnym audycie 4B-A — 2026-12-04

Pakiet pozostaje **niezaakceptowany formalnie**. AUD-R01 (High) i AUD-R02 (Medium) otrzymały poprawki implementacyjne; ich formalne zamknięcie wymaga niezależnej weryfikacji. Formalny baseline pozostaje **4778/4778**. OPT1-AUD-R01 pozostaje otwarte i nieblokujące. 4B-B/4B-C/4C nierozpoczęte.

### Stan wejściowy i dowody audytu

Potwierdzono master oraz zgodność HEAD, lokalnego origin/master i rzeczywistego refs/heads/master: `54ef89dd550f41a3658db6b3b15ff72a8e5f7f33`. Odczyt zdalny wykonano przez `git ls-remote`, bez fetch/push. Zgodne wszystkie 15 ścieżek manifestu powyżej: 12 M / 3 N, brak usunięć i pusty staging. Etap 3 (§16) oraz 4A formalnie zamknięte. Wynik niezaakceptowanej implementacji 4B-A: 4832 = 4255 .NET + 13 GUS offline + 400 React + 164 Playwright.

Zachowane artefakty `%TEMP%/xksef-4ba-independent-audit/` były dostępne: `reference-report.json`, `cases.json`, `actual.json`, źródła `reference.cjs` i `Program.cs`, `sql-probe.log` oraz `audit-targeted.trx`. Raport matematyczny obejmował 660 scenariuszy (28 JSON + 632 dodatkowe), 615 zgodnych i 45 rozbieżnych. SQL probe dokumentował 84 kontrole, w tym odtworzenie AUD-R01 przez zatwierdzenie i snapshot. Oryginałów nie zmieniono; kopie wejścia i wyniki poprawek zapisano w `%TEMP%/xksef-4ba-fixes-tests/`.

Przeanalizowano wszystkie 45 rozbieżności: **44 AUD-R02** (40 przypadków matrix: cztery metody × dwa typy ceny × pięć stawek, oraz difference-0..3) i **1 AUD-R01** (gross-converted-half-3). Pełne wejścia, oczekiwania, wyniki przed/po i przypisania zawiera `resolved-findings.json`. Przypadki bez rozbieżności, w tym analogiczne konwersje pozycyjne, także ponowiono.

### Przyczyna i zakres algorytmu

Dotychczasowe `Multiply`/`SubtractExact` wymagały dokładnej reprezentowalności źródła lub różnicy w decimal, mimo że były to wartości pośrednie. `Ratio` zamieniało ułamek na przybliżony decimal przed zaokrągleniem pozycji sumacyjnej, co mogło przesunąć wartość na próg pół grosza. To nie jest dopuszczalna różnica B2.

Dodano lokalny `FinancialMath.ExactValue`: licznik i dodatni mianownik BigInteger, redukcja przez NWD, dokładne mnożenie, odejmowanie, dodawanie, porównanie i iloraz. To pomocnicza reprezentacja tego kalkulatora, bez nowej zależności ani zmiany architektury. Nie używa float/double.

Dokładna reprezentacja pozostaje zachowana przy ilości × cenie, rabacie procentowym od iloczynu, ilości × rabacie jednostkowym, rabacie kwotowym pozycji, odjęciu rabatu, konwersji podstawy netto/brutto i sumowaniu podstaw grupy. Walidacja przekroczenia rabatu również porównuje dokładne wartości, bez wymagania decimal dla iloczynu. Każda metoda VAT wyznacza pozycję z tej samej dokładnej podstawy; metody sumacyjne niezależnie sumują dokładne podstawy grupy. Nie alokuje się różnic na pozycje.

Wymagane granice zaokrąglenia/konwersji:

- Podstawa pozycji: Round2 AwayFromZero dopiero po rabatach i odpowiedniej konwersji podstawy.
- Grupa w metodach sumacyjnych: Round2 dokładnej sumy podstaw, następnie VAT od tej zaokrąglonej podstawy.
- VAT pozycji/grupy: Round2 bezpośredniego ilorazu od właściwej zaokrąglonej podstawy; pozostała kwota z netto + VAT = brutto.
- Dopiero zaokrąglone kwoty pieniężne są konwertowane do decimal. Sumy pieniężne mają skalę 2 i zachowują kontrolę SQL MaxAmount.
- `LineDiscount` jest wymaganym wynikiem decimal kalkulatora i snapshotu. Konwersja `ToDecimalExact` zachowuje go bez zaokrąglenia; kontrolowana odmowa nadal dotyczy rzeczywiście niereprezentowalnego wymaganego wyniku. Nie wykorzystuje się tego decimal do obliczania podstawy.

Usunięto z prywatnego CalculateCore nieosiągalną starą gałąź alokacji globalnej i zależne od niej robocze Net/Gross/SourceAmount: sprawdzono użycia, oba wywołania CalculateCore przekazują GlobalDiscount=null. Zachowano publiczne kontrakty i pomocnicze metody FinancialMath, Pending4B dla dodatniego rabatu globalnego i waluty obcej oraz oznaczone wyniki sprzed rabatu. Nie wdrażano 4B-B ani starej alokacji pod nową etykietą.

### Udokumentowane scenariusze przed i po

| Ustalenie | Przed poprawką | Po poprawce: netto / VAT / brutto |
|---|---|---|
| AUD-R01, ByGrossTotals, 1.000001 × 12345679898292.68300813, VAT 23% | pozycja 12345692243972.59 / 2839509216113.69 / 15185201460086.28 | 12345692243972.58 / 2839509216113.69 / 15185201460086.27 |
| AUD-R02, PerLineNet, 1.123456 × 12345678901234.12345678, rabat 0.0001%, VAT 23% | ArithmeticRange, null wyników, blokada zatwierdzenia | 13869813165837.85 / 3190057028142.71 / 17059870193980.56 |

AUD-R01: dokładne brutto `15185201460086.2749999999999999`, zatem Round2 daje `.27`. AUD-R02: podstawa po rabacie `13869813165837.84773737682941976832`, dokładny rabat `13869827.03566488340226023168`, Round2 podstawy daje `.85`. Oba dokumenty są kompletne i przechodzą zatwierdzenie przy pozostałych poprawnych danych.

### Weryfikacja poprawek

Bez zmiany arytmetyki zachowanego modelu referencyjnego odtworzono **660/660, 0 rozbieżności**, w tym wszystkie **45/45** wcześniejszych błędów. `replay-reference.cjs` różni się wyłącznie źródłem historycznych 28 wektorów (z kopii zachowanych cases zamiast rozszerzonego pliku repozytorium); generowanie 632 prób, oczekiwania i porównania zachowano. `before-reference-report.json` przechowuje oryginalny raport; `reference-report.json` wynik po poprawce. Nie poprawiano modelu w celu zgodności z produkcją.

JSON rozszerzono z 28 do **118 wektorów**: 2 nazwane AUD-R01/AUD-R02, 24 przypadki poniżej/na/powyżej progu, 24 duże wartości wokół przykładu AUD-R01, 24 kombinacje rabatów/metod/typów ceny oraz 16 przypadków iloczynu niereprezentowalnego w decimal z poprawnymi wymaganymi wynikami. Oczekiwania wyprowadzono z niezależnego audytowego modelu BigInt; zapisano dowody w `derive-vectors-evidence.json`, `product-vectors-evidence.json` i `discount-exact.json`. Dodatkowe porównanie **118/118, 0 rozbieżności**, obejmujące wartości pozycji i sum, zachowano w `vectors-report.json`.

Dodano 16 domenowych przypadków rzeczywistego przekroczenia zakresu: 8 dla pojedynczej pozycji i zachowania innych wyników, 8 dla grupy albo sumy dokumentu przy reprezentowalnych pozycjach. Sprawdzają null wszystkich sum, zachowanie poprawnych pozycji, kontrolowany ArithmeticRange i blokadę zatwierdzenia. Dotychczasowy test utrwalający błędną odmowę AUD-R02 zmieniono na dokładne oczekiwania kwot i rabatu; nie osłabiono pozostałych granic.

Dwa nowe przypadki integracyjne `Stage4BAAuditCorrectionsSurviveSqlApprovalAndSnapshot` potwierdzają oba ustalenia przez API create/GET, bezpośredni ponowny odczyt SQL, approve, replay, reader snapshotu oraz niezmienność JSON po odczycie. Porównują wejścia, wyniki pozycji/sum i dokładny LineDiscount snapshotu. Oba przeszły. Celowany przebieg przed dodaniem ostatnich 16 wektorów: **269/269**, 0 błędów/pominięć; nie jest dodawany ponownie do baseline.

Pełna końcowa regresja: **4940/4940**, 0 błędów i pominięć: **.NET 4363/4363** (1057 Integration, 3306 pozostałych), **GUS offline 13/13**, **React 400/400**, **Playwright 164/164**. TRX `regression-final.trx`, czas .NET 17,12 min; Playwright 5,0 min. W tym pełnym przebiegu przeszły oba nowe przypadki API/SQL/approve/replay/snapshot, wszystkie 118 wektorów i 16 nowych przypadków rzeczywistego przekroczenia zakresu. Nie wykonywano 2 live GUS ani 5 Playwright live. Kod/testy i JSON zamrożono przed startem; końcowe porównanie `frozen-hashes.json` wykazało 0 zmian. Build rozwiązania: poprawny, 0 błędów, 2 istniejące NU1510 w końcowym buildzie. Wcześniejsza przebudowa pokazała istniejące CS8765/CS8602/CA1416/xUnit2031. TypeScript/Vite poprawne; pozostaje istniejące ostrzeżenie rozmiaru bundla. Formalny baseline nadal 4778/4778; 4940 to wynik regresji poprawek przed odbiorem.

Przyrost względem 4832: **108 unikalnych przypadków** (90 JSON + 16 domenowych + 2 API/SQL); 1 istniejący przypadek zmieniony, 0 usunięć/nowych skipów. Względem formalnego baseline 4778 przyrost całego 4B-A wynosi 162. Powtórzeń, 660 prób audytowych i diagnostyki nie doliczamy do baseline. Przebieg diagnostyczny 262/263 ujawnił omyłkę w nowej literalnej wartości rabatu testu, poprawioną według niezależnego BigInt; wyniki pieniężne były zgodne. Pierwszą sandboxową próbę MSBuild przerwano; build z pojedynczym węzłem poza sandboxem przeszedł. Narzędzie audytowe wymagało odtworzenia lokalnego project.assets.json, po czym build i replay przeszły.

### Gwarancje, manifest i dalszy krok

Zachowano skale 6/8/4, zakresy wejść, MaxAmount, ExactDecimal, model SQL, historyczne wersje sales-v3/sales-v3-4a, bieżące sales-v3-4ba i niezmienność historycznych snapshotów. Nie zmieniano autoryzacji, izolacji tenantów, atomowości, idempotencji, RowVersion, rollbacku, ochrony do rzeczywistego COMMIT, numeracji ani C1/OPT1. Pełna regresja ponownie sprawdza istniejące gwarancje; nie jest dowodem eliminacji wszystkich możliwych błędów współbieżności ani audytem podatkowym.

**Ograniczenie do ponownej oceny w 4C:** Draft z wybranym rodzajem rabatu i pustą wartością nie ma obecnie reprezentacji w nienullowalnym kontrakcie z JsonRequired dla Value. Nie zmieniono tego kontraktu; nie uznaje się tego za definitywnie zaakceptowane ograniczenie funkcjonalne. Rewizja przy projektowaniu formularza React w 4C.

Pliki zmienione w tym zadaniu (9): FinancialMath.cs, SalesInvoiceCalculationIssues.cs, SalesInvoiceCalculator.cs, Domain/SalesInvoice4BATests.cs, Integration/SalesInvoice4BATests.cs, sales-invoice-4ba-vectors.json oraz SalesInvoiceImplementationPlan.md, XKSEF_CONTEXT.md i SalesInvoiceFunctionalSpecification.md. Są to ścieżki z istniejącego manifestu 12 M / 3 N; nie dodano kolejnych plików repozytorium. Pozostałe wejściowe zmiany zachowano. Artefakty przechowywane poza repozytorium.

Końcowa kontrola 1055 hashy z audytu wykazała dokładnie 9 oczekiwanych zmian; pozostałe pliki zachowały zawartość. `git diff --check` i kontrola whitespace nowych plików poprawne. Nadal master, HEAD/lokalny origin/master bez zmian, manifest 12 M / 3 N, brak usunięć i pusty staging. `final-verification-summary.json` rozlicza TRX, przyrost 108 przypadków i niezmienność kodu/testów/wektorów. Porównanie nazw testów wykazało 109 nowych identyfikatorów i 1 stary identyfikator zastąpiony: jest to zmiana nazwy i oczekiwania testu AUD-R02, zatem 108 nowych przypadków, 1 zmieniony, 0 usuniętych. Artefakty obejmują końcowe logi i kopię raportu HTML Playwright.

**Rekomendacja: poprawki gotowe do niezależnego audytu AUD-R01/AUD-R02.** Brak rozbieżności względem zachowanego modelu oraz brak niepowodzeń pełnej regresji w wykonanym zakresie. Nie oznacza to formalnego zamknięcia ustaleń ani odbioru 4B-A w tej sesji. Bez migracji, roboczej bazy, commita/push i kolejnych pakietów.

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

### Kontrola zamknięcia, artefakty i zakres commita 4B-A

Stan wejściowy zamknięcia: master; HEAD, lokalny origin/master i odczytany rzeczywisty zdalny master zgodne: `54ef89dd550f41a3658db6b3b15ff72a8e5f7f33`. Manifest zgodny z sekcją „Manifest 4B-A — 12 M / 3 N”: 15 plików, brak usunięć i pusty staging. Porównanie hashy wszystkich **1055 plików** oraz zbioru ścieżek i statusów względem końcowego niezależnego audytu wykazało zero różnic. Niezmienność tych 1055 plików potwierdzono także podczas końcowej weryfikacji audytowej bramki REAUD-M01.

Przy formalnym zamknięciu zmieniono wyłącznie trzy istniejące dokumenty odbiorowe: SalesInvoiceImplementationPlan.md, XKSEF_CONTEXT.md i SalesInvoiceFunctionalSpecification.md. Produkcyjny kod, testy, wektory, konfiguracje i migracje pozostają w zweryfikowanej wersji; ponowna pełna regresja po samej dokumentacji odbioru nie jest wymagana i nie była wykonywana. Jeden commit obejmuje kompletny zaakceptowany manifest 12 M / 3 N (15 plików), łącznie z poprawkami AUD-R01/AUD-R02 i dokumentacją odbioru; zwykły push do origin/master, bez force push. Wymagane kontrole: zgodność manifestu, git diff --check, git diff --cached --check, niezmienność wszystkich pozostałych plików względem audytu, a po publikacji zgodne HEAD/origin/master/zdalny master, czysty katalog i pusty staging.

Artefakty niezależnego ponownego audytu: `%TEMP%/xksef-4ba-reaudit/report.json`, `independent-report.json`, `cancellation-report.json`, `oracle-crosscheck.json`, `sql-probe-verified.log` (268 kontroli) i pliki danych/oczekiwań. Końcowe domknięcie bramki: `%TEMP%/xksef-4ba-reaud-m01-dd00fc67/report.json`, `clipboard-preflight.json`, `clipboard-six.trx`, `regression.trx`, `gus.trx` oraz logi React/Playwright i kompilacji. Końcowy raport potwierdza GateSatisfied=true, 4940 zaliczonych przypadków, sześć poprawnych przypadków WPF w pełnym TRX, zero zmian hashy/manifestu/zestawu testów. Wcześniejszy nieudany przebieg pozostaje zachowany jako dowód diagnostyczny, bez zastępowania nim końcowego wyniku i bez doliczania powtórzeń do baseline.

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

### Weryfikacja bezpiecznego odłożenia 4B-B

Stan wejściowy: master, HEAD i origin/master d3f2a14c7353a515cc277b118d938116afb0d749, czysty katalog i staging. Po raporcie matematycznym nie było zmian implementacyjnych do usunięcia. W tym zadaniu zmieniono wyłącznie trzy dokumenty: specyfikację, plan i kontekst. Encje, DTO, SQL, kod kalkulatora, persystencja i snapshoty pozostają bez zmian. Nie wykonano migracji ani operacji na roboczej bazie.

Dowód blokady: SalesInvoiceCalculationIssues.Find oznacza dodatnie obsługiwane strukturalnie żądanie jako GlobalDiscountPending4B; niepoprawne wartości zachowują własne błędy. SalesInvoiceCalculator zachowuje żądanie, zwraca niekompletność, oznaczone wyniki sprzed rabatu i sumy null. SalesInvoiceIssuanceValidator ponownie liczy z danych wejściowych i odrzuca błędy/niekompletność, a domenowe Approve dodatkowo sprawdza CalculationComplete. SaveAndApproveAsync korzysta z tej samej walidowanej ścieżki ApproveAsync i istniejącego koordynatora atomowości, nie ma obejścia przez API operacji połączonej.

Celowana weryfikacja istniejących testów: łącznie **307/307**, w dwóch odrębnych zestawach: **303/303** (w tym 118 wektorów 4B-A, rabaty pozycyjne, B2, granice arytmetyczne, częściowe Draft, bezpośrednia odmowa API dla GlobalDiscountPending4B, zachowanie żądania i brak snapshotu zatwierdzenia, SQL/approve/replay/snapshot obu poprawek 4B-A i atomowość operacji połączonych) oraz **4/4** odrębne testy autoryzacji, odmowy dla obcego tenanta/anonimowego/braku CSRF, niekompletności i niezmienności historii/snapshotów. Zero błędów i pominięć. Artefakty: %TEMP%/xksef-global-discount-deferred/targeted.trx i guards-history.trx oraz logi. Testy SQL korzystały wyłącznie z izolowanych baz testowych LocalDB.

Pełnej regresji nie powtarzano, ponieważ nie zmieniono kodu ani testów. Formalny baseline 4940 pozostaje wynikiem zaakceptowanego pełnego przebiegu, nie wynikiem ponownie wykonanym w tym zadaniu. Testów nie dodawano, nie zmieniano, nie usuwano i nie osłabiano. Kontrola git diff --check poprawna; staging pusty. Bez commita/push. Następne zlecenie może dotyczyć analizy 4B-C niezależnie od odłożonego 4B-B.

## 4B-C — implementacja (2026-12-05)

### Stan wejściowy i upoważnienie

master, HEAD = lokalny origin/master = rzeczywisty zdalny master = a0b58d984c30f64b217a97dea978e7a85d8c2057, katalog roboczy i staging początkowo czyste. Formalny baseline 4940/4940 (.NET 4363, GUS offline 13, React 400, Playwright 164), 4B-A zamknięty, 4B-B Deferred; ostatnia historyczna weryfikacja celowana 307/307. Zlecenie właściciela z 2026-12-04 akceptuje cały plan 4B-C i warianty A decyzji 4B-C.1/4B-C.2. Bez commita/push, migracji, roboczej bazy i rozpoczynania 4C.

### Zakres i decyzje techniczne

- sales-v4: zachowane cztery metody VAT dokumentu, niezależny PriceBasis, B2, rabaty Percent/Amount/UnitAmount i dokładna arytmetyka 4B-A. Nie zmieniano wektorów 4B-A (118 wektorów, 117 unikalnych wejść).
- VAT PLN waluty obcej: dokładne netto pozycji po rabacie, Rate/QuotedUnits, sumowanie według kodu VAT, Round2 podstawy grupy, następnie Round2 VAT. Bez użycia zaokrąglonego VAT zagranicznego i bez alokowania na pozycje. VAT PLN pozycji walutowej jest null, wynik grupowy jest autorytatywny. Dla PLN zachowano wyniki dotychczasowe. Stawka zerowa nie wymusza reprezentowalności niepublikowanej podstawy pośredniej.
- Brak kursu i przekroczenie zakresu VAT PLN zachowują poprawne kwoty handlowe. Nullable w wynikach domenowych odróżnia brak od zera. W SQL utrwalamy wyłącznie kompletne grupy: brak VAT PLN oznacza brak takiej grupy w kolekcji, nie zero w obowiązkowej kolumnie. Handlowe sumy dokumentu i wyniki pozycji pozostają zapisane; uzupełnienie kursu odtwarza grupy. To pozwala zachować istniejący schemat bez migracji i bez ukrytych zer.
- 4B-C.1: czysta konwersja wymaga zachowania zaokrąglonych netto/VAT/brutto pozycji, grup i dokumentu oraz dostępnego VAT PLN. Procent rabatu jest zachowany. Dla kwotowego rabatu w nowej podstawie zachowujemy netto rabatu przy skali kontraktowej (Amount 2, UnitAmount 8). Dokładny odwrotny przedział zaokrąglenia daje wszystkie dopuszczalne wartości rabatu, nie tylko jedną próbę. Dwa wyszukiwania binarne na pełnej siatce cen do 8 miejsc wyznaczają przedział identycznych wyników; porównywane kwoty są monotoniczne. Suma pozostałych podstaw/kwot grupy jest obliczana raz, każda iteracja ma koszt niezależny od liczby pozycji. Sprawdzamy wszystkie siatki dokładnej reprezentacji wymaganego LineDiscount w decimal, wybieramy cenę najbliższą zwykłej konwerscji, a końcową propozycję ponownie sprawdzamy pełnym kalkulatorem. Niepowodzenie pojedynczej próby nie oznacza odmowy. Gdy nie ma reprezentowalnego rozwiązania: PriceConversionNotRepresentable, bez mutacji i bez mechanizmu akceptowania różnicy.
- POST /api/sales-invoices/convert-price: jawne Draft/LineId/TargetBasis, ExactDecimal i istniejące konwertery enumów. Stateless podgląd, bez odczytu/zapisu faktur i bez operacji idempotencji. Autoryzacja członkostwa tenanta w istniejącym filtrze oraz SalesInvoicesEditDraft przed i po obliczeniach. Zastosowanie wyniku pozostaje istniejącym zapisem Draft/RowVersion; nie zmieniono hashy ani protokołu transakcji/operacji.
- 4B-C.2: 135 kodów w jawnej liście SalesInvoiceCurrencies, przecięcie dwumiejscowych walut ISO SIX z dozwolonym słownictwem FA(3). Pozostałe: UnsupportedCurrencyPrecision, niekompletny Draft i blokada odbioru obliczeń/zatwierdzenia. Bez cichej redukcji skali, centralnej tabeli słownika lub tenantowych ustawień walut.
- Snapshoty: nowa wersja jawnie dołączona do B2; odrębna reguła VAT PLN pozycji/grup walutowych. sales-v3, sales-v3-4a i sales-v3-4ba zachowują historyczną interpretację; odczyt nie uruchamia kalkulatora ani nie modyfikuje zapisanych danych. Format JSON i schemat SQL pozostają istniejące.
- GlobalDiscountPending4B i oznaczone wyniki sprzed rabatu pozostają; dodatni rabat globalny nie jest ignorowany ani zerowany. Nie implementowano rabatów globalnych, dostawców kursów, słowników, przyszłych publikacji lub React 4C.

### Oficjalne źródła i ograniczenia eksportowe

Pobrano produkcyjne XSD z https://crd.gov.pl/wzor/2025/06/25/13775/schemat.xsd. SHA-256: B646B6B525F51ADF1BB2545F111FC8CA6E7AA6DD2F98948F1667D3695C06D958. Zweryfikowano TKwotowy (18/2), TKwotowy2 (22/8), pola P_13/P_14/P_14_W oraz KursWaluty typu TIlosci (22/6). Sprawdzono stronę MF https://ksef.podatki.gov.pl/informacje-ogolne-ksef-20/struktura-logiczna-fa-3/ i broszurę MF z 2026-03-04: https://ksef.podatki.gov.pl/media/jknpcymf/broszura-informacyjna-dotyczaca-struktury-logicznej-fa-3-04032026.pdf (opis P_14_1W i wartości walutowych). Dane ISO: https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-one.xml, publikacja 2026-09-17.

Początkowy dostęp bezpośrednio przez narzędzie przeglądania/ograniczoną sieć nie działał; odczyt oficjalnego XSD przez curl z dostępem sieciowym powiódł się. Nie oparto implementacji na domysłach lub roboczym schemacie. XSD opisuje reprezentację XML, nie zastępuje wymaganego algorytmu finansowego §21. Kurs wejściowy nadal ma 12 miejsc i jest zachowany w snapshotach; nie obcinamy go po cichu do eksportowych 6 miejsc. Generator XML z kontrolą utraty danych i reguły dostawców/wyboru kursów pozostają przyszłymi etapami. Ograniczenia eksportu nie blokują czystego kalkulatora na jawnych kursach.

### Weryfikacja i artefakty

Niezależny model docs/analysis/sales-invoice-4bc-reference.mjs wyprowadza 192 wektory w sales-invoice-4bc-vectors.json na ułamkach BigInt, bez bibliotek/helperów audytowanej implementacji. Uwzględnia wszystkie metody, PriceBasis, trzy rabaty oraz brak rabatu, różne stawki (w tym 0), kurs 12-miejscowy, kurs za 100 jednostek, kurs bardzo mały i duży. Regeneracja daje identyczny SHA-256 JSON. Oczekiwane kwoty pozycji i grup są porównywane przez testy domenowe.

Dodatkowo 32 niezależne, wyczerpujące porównania konwersji na ograniczonej siatce cen/rabatów (bez helperów produkcyjnych), 32 scenariusze konwersji pełnej macierzy metod/podstaw/rabatów, rzeczywista niewykonalność, okresowa cena jednostkowa, alternatywna cena przy niepowodzeniu pierwszej próby VAT PLN oraz wybór najbliższej ceny przy zerowych zaokrąglonych kwotach. Przypadki zakresów obejmują zachowanie kwot handlowych przy przekroczeniu VAT PLN i reprezentowalne zero podatku dla ogromnej pośredniej podstawy.

Nowe API/SQL: 8 przypadków metod/podstaw obejmuje brak kursu i utrzymanie kwot po odczycie, uzupełnienie kursu za 100 jednostek, zapis, SQL, przeliczenie, jawne ponowne potwierdzenie kwalifikacji po zmianie kursu, zatwierdzenie, replay i snapshot. Osobny przypadek sprawdza brak mutacji przy konwersji, obcego tenanta i odmowę prawa edycji. Zmiana kursu nadal prawidłowo unieważnia kwalifikacje; nie osłabiono tej kontroli w celu przejścia testów. Dodatkowe przypadki odczytu zachowują historyczne wersje B2. Pełny istniejący zestaw obejmuje bezpieczeństwo, współbieżność, idempotencję i C1/OPT1.

Przebiegi pośrednie: celowana regresja 2312/2313 (stare oczekiwanie nieobsługiwanego EUR w teście rozliczenia; zaktualizowane do poprawnego kompletnego EUR). Pierwsza kompilacja kolejnego zestawu podczas pracy wcześniejszego testhost napotkała blokadę DLL; późniejsze kompilacje wykonano po zakończeniu tego przebiegu, bez zamykania procesów użytkownika. Pierwsze nowe testy 237/246: 8 scenariuszy wymagało ponownego potwierdzenia kwalifikacji po zmianie kursu, a podgląd konwersji wymagał nadanych identyfikatorów; poprawiono fixture, zachowując mechanizmy produkcyjne. Następnie 278/278. Po przeglądzie dodano dalsze przypadki graniczne i zakończono solver konwersji. Własny pośredni pełny przebieg .NET przerwano przed końcem po zmianie źródeł; nie stanowi wyniku regresji i nie jest doliczany do liczby przypadków.

Końcowy pełny przebieg z wymaganym profilem quota SQL: **4646/4646**, 0 błędów i pominięć, 18 min 26 s; artefakt %TEMP%/xksef-4bc-tests/4bc-final-with-quota.trx. React 400/400, GUS offline 13/13, Playwright 164/164; TypeScript/Vite poprawne. Manifest SHA-256 1044 plików poza dokumentacją Markdown zapisano przed końcową regresją do %TEMP%/xksef-4bc-source-manifest.json. Potwierdzono niezmienność wszystkich 1044 plików manifestu podczas końcowego przebiegu. Powtórzeń i prób modelu referencyjnego nie doliczamy do regresji; formalny baseline nadal 4940/4940.

### Stan formalny i otwarte zagadnienia

4B-C bez formalnego odbioru. Nie zmieniano schematu ani skali SQL i nie dodano migracji. Nie wykonywano migracji roboczej bazy ani operacji na jej danych, commita i push; istniejące migracje są używane wyłącznie w izolowanych bazach testowych. Testy integracyjne korzystają z izolowanych baz LocalDB. Nie zmieniono produkcyjnych mechanizmów uprawnień, izolacji, współbieżności, idempotencji, poświadczeń, C1/OPT1 i zamrożonych hashy operacji. 4B-B Deferred, 4C nierozpoczęty.

OPT1-AUD-R01 otwarte nieblokujące; JsonRequired pustego rabatu do ponownej oceny w 4C; przyszłe testy wydajności i współbieżności BigInteger pozostają otwarte. Historyczne pomiary 10 000 pozycji 244–358 ms i 171–178 MiB łącznych alokacji nie są nowym pomiarem 4B-C ani jednoczesnym zajęciem pamięci. Nowy podgląd konwersji używa agregacji raz i ograniczonego wyszukiwania, ale nie deklarujemy SLA ani docelowej przepustowości.

### Manifest 4B-C

- `XKsef.Domain/SalesInvoices/Calculation/FinancialMath.cs` (M)
- `XKsef.Domain/SalesInvoices/Calculation/InvoiceCalculationResult.cs` (M)
- `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculationIssues.cs` (M)
- `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculator.cs` (M)
- `XKsef.Domain/SalesInvoices/SalesInvoice.cs` (M)
- `docs/SalesInvoiceFunctionalSpecification.md` (M)
- `docs/SalesInvoiceImplementationPlan.md` (M)
- `docs/XKSEF_CONTEXT.md` (M)
- `xKesf.Application/SalesInvoices/ISalesInvoiceRepository.cs` (M)
- `xKesf.Application/SalesInvoices/SalesInvoiceService.cs` (M)
- `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotValidation.cs` (M)
- `xKsef.Api/Controllers/SalesInvoicesController.cs` (M)
- `xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs` (M)
- `xKsef.Tests/Application/SalesInvoiceIssuanceValidatorTests.cs` (M)
- `xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs` (M)
- `xKsef.Tests/Domain/SalesInvoiceCalculationTests.cs` (M)
- `xKsef.Tests/Domain/SalesInvoiceSettlementTests.cs` (M)
- `xKsef.Tests/Integration/SalesInvoice4ATests.cs` (M)
- `xKsef.Tests/Integration/SalesInvoice4BATests.cs` (M)
- `XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCurrencies.cs` (N, untracked)
- `XKsef.Domain/SalesInvoices/Calculation/SalesInvoicePriceConversion.cs` (N, untracked)
- `docs/analysis/sales-invoice-4bc-reference.mjs` (N, untracked)
- `docs/analysis/sales-invoice-4bc-vectors.json` (N, untracked)
- `xKsef.Tests/Domain/SalesInvoice4BCTests.cs` (N, untracked)
- `xKsef.Tests/Integration/SalesInvoice4BCTests.cs` (N, untracked)

### Dodatkowe niezależne próby po zamrożeniu źródeł

Izolowany program %TEMP%/xksef-4bc-zero-probe/Program.cs (referencja wyłącznie do zamrożonej DLL domeny, bez przebudowy źródeł) potwierdził 192/192 próby konwersji całkowitego rabatu z literalnym oczekiwaniem netto/VAT/brutto/VAT PLN = 0, dla wszystkich metod, obu podstaw, trzech rodzajów rabatu, PLN/EUR, dwóch ilości i cen. Dodatkowo 48/48 dwukierunkowych konwersji z literalnymi kwotami 27,00/6,21/33,21 oraz VAT PLN 26,83 dla kursu 4,321 (6,21 dla PLN).

Osobny bounded oracle arytmetyki decimal na małych, bezpiecznych wartościach (bez helperów produkcyjnych) porównał 640/640 scenariuszy wykonalności z pełnym wyliczeniem ograniczonej siatki cen i rabatów; 628 wykonalnych i 12 rzeczywiście niewykonalnych. Oczekiwane kwoty wyprowadzono niezależnie, a zakres siatki obejmuje wszystkie rozwiązania tych małych scenariuszy. Log: %TEMP%/xksef-4bc-zero-probe.log. Te 880 dodatkowych prób, powtórzenia oraz wektory referencyjne już obecne w testach nie są dopisywane ponownie do liczby regresji ani do formalnego baseline.

### Domknięcie procedury regresyjnej

Pierwszy ukończony pełny przebieg: 4646 odkrytych, 4632 zaliczonych, 1 błąd i 13 pominiętych. Błąd HTTP 500 dotyczył wyłącznie nowego endpointu konwersji: atrybut Required umieszczony na właściwości rekordu kolidował z walidacją rekordu MVC. Przeniesiono go na parametr konstruktora, zachowując JsonRequired na właściwości. Dodano asercję HTTP 400 dla null Draft; pozostałe asercje zachowano. Celowane API/SQL i wszystkie quota SQL: 22/22, bez błędów i pominięć (%TEMP%/xksef-4bc-tests/4bc-api-quota-final.trx).

13 pominiętych przypadków należało do GusQuotaSqlServerTests i wymagało istniejącego xKsef.Tests/GusQuota.Sql.runsettings. Nie usunięto ich z zakresu; końcowy pełny przebieg uruchomiono ponownie z tym plikiem. Wyniku wcześniejszego przebiegu nie traktujemy jako zaliczonej regresji. Artefakt wcześniejszego niepowodzenia pozostaje w 4bc-final.trx, a końcowy przebieg zapisuje 4bc-final-with-quota.trx.

Końcowe polecenie .NET (po kompilacji aktualnych źródeł przez celowany przebieg):

```powershell
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --settings xKsef.Tests/GusQuota.Sql.runsettings --logger "trx;LogFileName=4bc-final-with-quota.trx" --results-directory "$env:TEMP/xksef-4bc-tests" -v:q
```

Ponownie zapisano manifest SHA-256 1044 plików po poprawce metadanych i asercji API, przed tym końcowym przebiegiem. Formalny baseline nadal 4940/4940. Poprawka nie zmieniła algorytmów finansowych ani wyników wcześniej zaliczonych modeli referencyjnych.

Niezależna kontrola zakresu walut porównała wszystkie kody z oficjalnych XML ISO SIX i XSD FA(3): 186/186 zgodnych wyników Supports, dokładnie 135 wspieranych kodów. Każdy z tych 135 kodów przeszedł też rzeczywisty walidator/kalkulator z literalnymi oczekiwaniami netto 1,00 / VAT 0,23 / brutto 1,23 / VAT PLN 0,23 przy kursie 1: 135/135. Program i log pozostają w %TEMP%/xksef-4bc-zero-probe. Nie użyto zaszytej listy aplikacji do wyznaczania oczekiwanego zbioru kodów. Są to dodatkowe kontrole poza liczbą testów regresyjnych.

### Wynik końcowy 4B-C — 2026-12-05

**Gotowy do niezależnego audytu, bez formalnego odbioru.** Pełna regresja: **5223/5223**, zero błędów i pominięć:

| Zestaw | Wynik końcowy | Poprzedni formalny baseline |
|---|---:|---:|
| .NET (w tym 1066 Integration i 3580 pozostałych) | 4646/4646 | 4363 |
| GUS offline | 13/13 | 13 |
| React | 400/400 | 400 |
| Playwright | 164/164 | 164 |
| Łącznie | **5223/5223** | **4940** |

Przyrost **283 zarejestrowanych przypadków .NET** (274 domenowe/aplikacyjne, 9 integracyjnych). **Formalny baseline pozostaje 4940/4940**; powyższy wynik nie jest formalnym odbiorem ani aktualizacją baseline. Celowane, rozłączne zestawy: **274/274** (4bc-targeted-final.trx) oraz **22/22** API/SQL i quota SQL (4bc-api-quota-final.trx). Nie sumujemy ich ponownie do regresji. Wszystkie 118 wektorów 4B-A pozostają niezmienione i zaliczone. Niezależne 192 wektory FX, 32 testy ograniczonego modelu konwersji, dodatkowe 880 prób finansowych oraz 186 kontroli ISO/FA(3) i 135 obliczeń walutowych zakończyły się pozytywnie; dodatkowych prób nie dodano do regresji.

Końcowy .NET: %TEMP%/xksef-4bc-tests/4bc-final-with-quota.trx, 18 min 26 s, 4646 Passed, brak innych wyników. GUS: 4bc-gus-final.trx. React: %TEMP%/xksef-4bc-react-final.log (400, kod wyjścia 0). Playwright: %TEMP%/xksef-4bc-playwright.log (164, kod wyjścia 0). Końcowa kompilacja całego rozwiązania po pełnej regresji: 0 błędów, 3 znane ostrzeżenia (%TEMP%/xksef-4bc-build-final.log). Źródła zgodne z pełnym przebiegiem i manifestem SHA-256. TypeScript/Vite poprawne. Początkowy status powłoki dla React wynikał z ostrzeżenia Node; jawny kod wyjścia został następnie potwierdzony jako 0, bez zmiany asercji.

SHA-256 wszystkich **1044 plików poza dokumentacją Markdown** nie zmieniły się podczas końcowej regresji. Po jej zakończeniu zmieniono wyłącznie dokumentację wyników. Końcowy manifest: **19 M / 6 N / 0 D**, staging pusty. HEAD, lokalny origin/master i rzeczywisty zdalny master zgodne: **a0b58d984c30f64b217a97dea978e7a85d8c2057**. Nie wykonano commita/push. Brak zmian schematu i nowych migracji, robocza baza nie była używana. Testy SQL działały na izolowanych LocalDB.

Nie stwierdzono rozbieżności w niezależnych modelach ani końcowej regresji. 4B-C rekomendowany do niezależnego audytu. Ograniczenia: wyłącznie 135 walut dwumiejscowych, jeden jawny kurs dokumentu, grupy bez VAT PLN nie są utrwalane jako kompletne, dostawcy kursów i eksport XML pozostają przyszłymi etapami. OPT1-AUD-R01, JsonRequired w 4C i przyszła ocena wydajności/współbieżności BigInteger pozostają otwarte. **Dokładny punkt wznowienia: niezależny audyt 4B-C; 4B-B Deferred, 4C nierozpoczęty.**

## Formalne zamknięcie 4B-C — 2026-12-05

Właściciel formalnie zaakceptował kompletny pakiet 4B-C wraz z wynikami niezależnego audytu z datą **2026-12-05**. Pakiet **formalnie zaakceptowany i zamknięty**; sales-v4, 135 walut dwumiejscowych, odrębny VAT PLN, konwersja cen i rabaty pozycyjne, B2 oraz zgodność historycznych snapshotów pozostają bez zmian. Ten wpis zastępuje wcześniejsze statusy niezaakceptowania i oczekiwania na audyt, zachowane jako historia.

### Formalny baseline i niezależny audyt

Nowy formalny baseline: **5223/5223** — **.NET 4646/4646** (1066 Integration, 3580 pozostałych), **GUS offline 13/13**, **React 400/400**, **Playwright 164/164**. Przyrost względem dotychczasowego 4940/4940: **283 przypadki**. Zero błędów i pominięć. 13 quota SQL jest zawartych w .NET; odrębne 13 GUS offline nie jest ich powtórzeniem. W pełnym .NET użyto wymaganego GusQuota.Sql.runsettings; artefakt %TEMP%/xksef-4bc-tests/4bc-final-with-quota.trx. Czasy i inne artefakty zachowano w raporcie implementacyjnym.

Niezależny audyt: **100 160 asercji kontrolnych**, bez rozbieżności względem potwierdzonych wymagań. Własny model wymierny i model przedziałowy, kompilacja źródeł poza repozytorium: 6000 przypadków finansowych, 3600 ocen wykonalności (191 uzasadnionych odmów), 960 dużych przypadków LineDiscount, 512 pełnych przeglądów ograniczonych przestrzeni, 112 kombinacji granicznych oraz ponowne 118/118 zatwierdzonych wektorów 4B-A (117 unikalnych wejść). Kontrola 186 kodów ISO/FA(3), 135 rzeczywistych obliczeń walutowych i 10 odmów. 50 kontroli HTTP/agregatu/snapshotów/modelu EF, w tym 17 prób niezmienności snapshotów. Nie wykryto błędów blokujących, naruszeń autoryzacji lub zapisów przez endpoint konwersji. Model EF bez pending model changes; 0 otwarć połączenia SQL w niezależnym narzędziu. Fizyczne utrwalenie oceniono również na podstawie modelu, kodu i zgodnych artefaktów wcześniejszej regresji API/SQL.

**Asercje, próby audytowe, przypadki referencyjne już obecne w testach oraz powtórzenia nie zwiększają liczby regresji ani formalnego baseline.** Niezależny raport i narzędzia: %TEMP%/xksef-4bc-independent-audit-20261205/report-audit-4bc.md oraz logi w tym katalogu. Zasadnicze wyniki i rozstrzygnięcia utrwalono niniejszym w repozytorium, aby odbiór nie zależał od trwałości TEMP.

### Ustalenia audytowe i ograniczenia

**4BC-AUD-R01 — informacyjne, rozstrzygnięte i zamknięte.** Właściciel potwierdził, że konwersja chroni kwoty po rabacie i obecną regułę 8 miejsc dla rabatu jednostkowego. Nie wymaga oddzielnej niezmienności porównywalnej ceny przed rabatem i rabatu całej pozycji. Przykład audytu: qty 100000000, Gross 1,23000001, UnitAmount Gross 0,00000001 → Net 1,00000001 i UnitAmount Net 0,00000001. Kwoty po rabacie są identyczne, choć rabat całej pozycji porównany w netto zmienia się z 0,81 na 1,00. To jest zgodne z rozstrzygnięciem; nie wdrażamy akceptowania różnicy ani nie odrzucamy konwersji wyłącznie z tego powodu.

**4BC-AUD-R02 — Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** Obecna kolekcja TaxSummaries agregatu/DTO obejmuje tylko grupy z kompletnym VAT PLN. Przy braku kursu poprawne kwoty handlowe nagłówka i pozycji pozostają, ale dostępna w czystym kalkulatorze grupa handlowa nie jest utrwalana jako kompletna. W 4C należy ocenić dostępność częściowych handlowych podsumowań VAT przy braku kursu. **Frontend nie może odtwarzać podsumowań B2 poprzez sumowanie zaokrąglonych wartości pozycji.** Przykład: trzy Net 0,024, qty 1, 23%, ByNetTotals: podsumowanie 0,07/0,02/0,09, suma pozycji 0,06/0,00/0,06. Decyzja o ponownej ocenie nie rozpoczyna analizy ani implementacji 4C.

Pozostają ograniczenia: 135 walut dwumiejscowych, jeden jawny kurs dokumentu, brak automatycznych dostawców/publikacji kursów i przyszła kontrola eksportu XML bez cichej utraty precyzji. Dodatnie rabaty globalne nadal blokują zatwierdzenie; 4B-B **Deferred**, bez powrotu do projektowania tej funkcjonalności.

### Pomiary konwersji — zachowany materiał audytowy

Dla **10 000 pozycji** w lokalnym Debug: rozgrzany proces **609–615 ms** i około **403 MiB łącznych alokacji**; odrębny zimny proces **1166 ms**, **416,64 MiB łącznych alokacji**, około **64,44 MiB szczytowego working set procesu**, około **19,96 MiB sterty po próbie**. Łączne alokacje oznaczają sumę przydzielonej pamięci w trakcie wykonania, a nie jej jednoczesne zajęcie lub working set. Wyniki nie stanowią produkcyjnego SLA ani testu obciążenia współbieżnego. Ogólna ocena wydajności i współbieżności BigInteger pozostaje otwarta.

### Kontrola zamknięcia i punkt wznowienia

Przed zamknięciem master, HEAD/lokalny i zdalny origin/master = a0b58d984c30f64b217a97dea978e7a85d8c2057; 19 M / 6 N / 0 D, staging pusty. Wszystkie **1061 plików** zgodne z manifestem niezależnego audytu. W zamknięciu zmieniono wyłącznie trzy dokumenty odbiorowe; zaakceptowany kod produkcyjny i testy pozostają niezmienione. Nie powtarzano pełnej regresji, nie wykonywano migracji ani operacji na bazie.

Manifest kompletnego pakietu do jednego commita: **25 plików, 19 M / 6 N / 0 D**, wyszczególnionych w rozdziale „Manifest 4B-C”. Zmiany po audycie dotyczą wyłącznie SalesInvoiceFunctionalSpecification.md, SalesInvoiceImplementationPlan.md i XKSEF_CONTEXT.md. Kontrola git diff --check jest wymagana przed commitem. Commit obejmuje całą zaakceptowaną implementację i dokumentację odbioru, zgodnie ze zleceniem właściciela.

Otwarte: **OPT1-AUD-R01**, **JsonRequired do oceny w 4C**, **4BC-AUD-R02 do oceny w 4C** oraz **przyszłe testy wydajności i współbieżności BigInteger**. **Dokładny następny punkt wznowienia: analiza pakietu 4C — kalkulator i formularz faktury sprzedaży w React, nierozpoczęta.** Nie rozpoczęto jej w ramach formalnego zamknięcia.


## 4C — realizacja zaakceptowanego planu (2026-12-05)

Decyzja właściciela 4C.1, wariant A: jeden pakiet kalkulatora React i działającego ręcznego formularza podstawowej faktury VAT Draft przed słownikami (etap 5) i kartoteką produktów (etap 6). Etap 7 uzupełni formularz później. Nie implementujemy zastępczych kartotek, globalnych rabatów (4B-B Deferred), automatycznych kursów, rat, lease, autosave, trwałych preferencji ani wystawiania. Implementacja w toku; baseline formalny 5223/5223 bez zmian. OPT1-AUD-R01 i przyszłe testy wydajności/współbieżności BigInteger pozostają otwarte. Nullable Value z wymaganą obecnością JSON rozwiązuje reprezentację pustego rabatu Draft; matematyka poprawnych wejść sales-v4 bez zmian. Podgląd bez zapisu zwraca grupy handlowe z nullable VAT PLN (4BC-AUD-R02), bez odtwarzania B2 z zaokrąglonych pozycji. Wyniki weryfikacji i instrukcja uruchomienia zostaną uzupełnione po wykonaniu testów.

### 4C — instrukcja praktycznego uruchomienia i odbioru

1. Wymagane są SQL Server/LocalDB z bazą aplikacji zgodną ze wszystkimi istniejącymi migracjami, skonfigurowane ASP.NET Core API oraz zbudowany frontend. WPF nie jest wymagany do formularza. Istniejące zależności startowe API (w tym skonfigurowany CredentialService) pozostają bez zmian. Formularz nie pobiera kursów z NBP/ECB ani nie wysyła do KSeF; GUS jest wywoływany tylko na żądanie użytkownika.
2. W katalogu xKsef.Web wykonać npm run build. Serwować dist przez istniejący mechanizm BrowserFrontend:Path API, pod tym samym originem co API. Przykład z katalogu repozytorium: dotnet run --project xKsef.Api/xKsef.Api.csproj --launch-profile https -- --BrowserFrontend:Path=C:\Users\pmichalak\source\repos\XKsef\xKsef.Web\dist. Adres: https://localhost:7127/app/sales-drafts; nowy formularz: https://localhost:7127/app/sales-drafts/new; odczyt/edycja: /app/sales-drafts/{GUID}. Sam serwer Vite bez proxy nie zapewnia połączenia z API. Przeglądarka korzysta z istniejącej sesji cookie i CSRF.
3. Przed uruchomieniem na roboczej bazie właściciel musi potwierdzić jej zgodność z istniejącymi migracjami. Wcześniejszy stan kontekstu wskazywał niewdrożone migracje 3D/3E; kolejne istniejące migracje obejmują także stan obliczeń 4A. 4C nie dodaje migracji. Automatyczna weryfikacja schematu przy starcie nie zastępuje zgody na aktualizację bazy. W ramach implementacji nie aktualizowano roboczej bazy ani nie uruchamiano przeciw niej testów.
4. Użytkownik wymaga członkostwa w aktywnym tenancie oraz SalesInvoices.Read i SalesInvoices.EditDraft do tworzenia/edycji. Backend nadal egzekwuje uprawnienia przy każdej operacji; role nie zastępują granularnych praw. Ograniczony odczyt serii w opcjach formularza nie wymaga InvoiceNumberSeries.Manage i nie udostępnia administracyjnej konfiguracji/historycznych ustawień. Aktywna seria FV i jej domyślność są używane, jeśli skonfigurowano je wcześniej. Brak serii lub nabywcy nie uniemożliwia zachowania biznesowo niekompletnego Draft.
5. Wybrać tenanta, wejść w Handel → Projekty sprzedaży → Nowa faktura. Wpisać ręcznie nazwę pozycji, ilość 1, cenę netto 10, VAT 23%; oczekiwane kwoty 10,00 / 2,30 / 12,30 PLN. Wybrać lub wpisać nabywcę. Zapisz projekt zachowuje Draft bez finalnego numeru. Zapisz i zamknij przenosi do listy, z której otwiera się ten sam GUID. Nowy GUID dokumentu i pozycji powstaje w React bez wcześniejszego rekordu SQL.
6. Odbiór właściciela: układ i stały pasek podsumowania/operacji; fokus nazwy; dodawanie przyciskiem i Tab po ostatniej kompletnej pozycji; duplikowanie z nowym GUID; szczegóły; brak sortowania/filtrowania. Sprawdzić trzy rodzaje rabatu, pustą wartość wybranego rabatu i ponowne otwarcie, zero, cztery metody VAT i różnicę B2. Przykład: trzy Net 0,024, ilość 1, 23%, ByNetTotals dają grupę 0,07/0,02/0,09, mimo sum pozycji 0,06/0,00/0,06.
7. Sprawdzić aktywnego kontrahenta, GUS, nabywcę jednorazowego i lokalną zmianę danych bez zmiany kartoteki; automatyczny wybór po dodaniu. Zmiana waluty wymaga jawnego potwierdzenia, bez przeliczania cen: ceny i kwotowe rabaty ręczne wymagają uzupełnienia w nowej walucie. Anulowanie niczego nie zmienia. EUR bez kursu zachowuje handlowe wyniki/grupy i pokazuje brak VAT PLN. Zastosować dodatni ręczny kurs z datą i Rate/QuotedUnits; dla PLN sekcja kursów jest ukryta. Podstawowe płatności nie zastępują przyszłego modułu rat i rozrachunków.
8. Sprawdzić błąd zapisu, konflikt RowVersion, edycję podczas oczekiwania na odpowiedź, anulowanie wyjścia/zmiany tenanta i zamknięcie strony. Utrata sesji/uprawnień ma usuwać niedostępne dane mimo ochrony niezapisanych zmian. Odczyt historycznego Approved prezentuje zapisane wyniki i wersję bez podglądu sales-v4. Draft z dodatnim rabatem globalnym zachowuje żądanie i blokadę; nie ma edytora ani operacji jego usunięcia. Wystawianie/XML/PDF pozostają poza 4C.

Odbiór wizualny należy do właściciela. Testy automatyczne i lokalne pomiary przeglądarki nie stanowią produkcyjnego SLA ani potwierdzenia wydajności współbieżnego backendu BigInteger. OPT1-AUD-R01 pozostaje otwarte i nieblokujące. 4B-B pozostaje Deferred; etapy 5–7 nie są rozpoczynane w ramach 4C.

### Manifest roboczy implementacji 4C

37 plików: 21 zmodyfikowanych, 16 nowych, bez usunięć; staging pusty. Brak zmian migracji, schematu SQL, WPF, poświadczeń i roboczej bazy. Nie wykonano commita/push. Pełny manifest:

- M: XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculationIssues.cs
- M: XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculator.cs
- M: XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCurrencies.cs
- M: XKsef.Domain/SalesInvoices/Calculation/SalesInvoicePriceConversion.cs
- M: XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs
- M: docs/SalesInvoiceFunctionalSpecification.md
- M: docs/SalesInvoiceImplementationPlan.md
- M: docs/XKSEF_CONTEXT.md
- M: xKesf.Application/SalesInvoices/ISalesInvoiceRepository.cs
- M: xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs
- M: xKesf.Application/SalesInvoices/SalesInvoiceService.cs
- M: xKsef.Api/Controllers/SalesInvoicesController.cs
- M: xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs
- M: xKsef.Web/src/app/App.tsx
- M: xKsef.Web/src/app/AppShell.tsx
- M: xKsef.Web/src/app/styles.css
- M: xKsef.Web/src/features/contractors/ContractorApiClient.ts
- M: xKsef.Web/src/features/contractors/ContractorDialog.tsx
- M: xKsef.Web/src/platform/api/ApiClient.ts
- M: xKsef.Web/src/platform/api/ApiError.ts
- M: xKsef.Web/src/platform/session/BrowserSessionStore.ts
- N: xKsef.Tests/Domain/SalesInvoice4CTests.cs
- N: xKsef.Tests/Integration/SalesInvoice4CTests.cs
- N: xKsef.Web/src/features/salesInvoices/LineGrid.tsx
- N: xKsef.Web/src/features/salesInvoices/SalesApiClient.test.ts
- N: xKsef.Web/src/features/salesInvoices/SalesApiClient.ts
- N: xKsef.Web/src/features/salesInvoices/SalesDrafts.tsx
- N: xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx
- N: xKsef.Web/src/features/salesInvoices/calculator.test.ts
- N: xKsef.Web/src/features/salesInvoices/calculator.ts
- N: xKsef.Web/src/features/salesInvoices/calculator.worker.ts
- N: xKsef.Web/src/features/salesInvoices/exact.ts
- N: xKsef.Web/src/features/salesInvoices/formState.ts
- N: xKsef.Web/src/features/salesInvoices/format.ts
- N: xKsef.Web/src/features/salesInvoices/types.ts
- N: xKsef.Web/src/features/salesInvoices/useCalculation.ts
- N: xKsef.Web/tests/e2e/sales-form.spec.ts

### 4C — zakres zrealizowany i granice odbioru

Zrealizowano decyzję 4C.1 (wariant A) jako jeden pakiet: ręczny formularz podstawowej faktury VAT Draft, osobna lista/trasa, nagłówek i daty, aktywne serie, snapshot sprzedawcy, nabywca z aktywnej kartoteki lub jednorazowy/GUS, lokalne zmiany i automatyczny wybór po dodaniu. Edytor AG Grid Community ma stabilne GUID, bezpośrednią edycję, szczegóły (indeks, GTIN, klasyfikacje, GTU i procedura), dodawanie/Tab/fokus, duplikowanie i usuwanie pozycji, bez sortowania i filtrowania. Wdrożono cztery metody VAT dokumentu i niezależny PriceBasis, trzy rabaty pozycyjne, waluty wspierane przez sales-v4, ręczny Rate/QuotedUnits, konwersję przez istniejący endpoint, grupy B2 i VAT PLN, wyniki częściowe, proste płatności, zapis i zapis z zamknięciem oraz ochronę nawigacji, zamknięcia strony i zmiany tenanta.

Dokument ma jeden reducer, oddzielne surowe teksty i sparsowane wartości. Nieprawidłowy tekst nie zastępuje wartości zerem; blokuje zapis technicznie niepoprawnego wejścia. Osobna, niezapisywana projekcja obliczeń oznacza błędne pole jako brakujące, dzięki czemu poprawne pozostałe pozycje zachowują wyniki. Kalkulator TS wykorzystuje dokładne ułamki BigInt i jawne zaokrąglenia/limity zgodne z sales-v4; nie dodano decimal.js. Dla dokumentów powyżej 200 pozycji działa Web Worker. Wejście liczbowe jest ograniczane przed BigInt. Backend pozostaje autorytatywny, a rozbieżności są pokazywane bez nadpisywania wejścia. Nie zmieniono zaakceptowanych wzorów finansowych backendu ani wersji sales-v4.

JsonRequired rozwiązano przez nullable Value przy nadal wymaganej obecności właściwości JSON. Obiekt rabatu z value:null zachowuje rodzaj w API/SQL/odczycie, pozostaje nieobliczalny i blokuje zatwierdzenie; brak całego rabatu jest odrębnym poprawnym stanem bez rabatu. Zachowano poprawne dane historyczne i hashe operacji. 4BC-AUD-R02 rozwiązano dla bieżącego formularza przez POST /api/sales-invoices/preview, bez zapisu: grupy handlowe zawierają nullable VatPln. Nie zmieniono istniejącego modelu utrwalonych grup ani historycznych snapshotów. Nie odtwarza się B2 z zaokrąglonych pozycji. Endpoint zachowuje autoryzację, tenanty, CSRF, limit 4 MB i 10000 pozycji; równoległe obliczenia są ograniczone do czterech bez kolejki (429 z Retry-After). GET /api/sales-invoices/form-options udostępnia tylko dane formularza i ograniczony wybór serii, bez nadawania prawa administracji numeracją. Listy możliwości kalkulatora nie są nowymi centralnymi słownikami.

Backend zachowuje lokalny snapshot nabywcy przy pierwszym zapisie, jednocześnie sprawdzając powiązanie z tenantem; dotychczasowe wybieranie kontrahenta przez samo ID nadal rozwiązuje dane kartoteki. Klient wykorzystuje zwracany identyfikator kontrahenta, zachowuje nieedytowane sekcje, wpłaty i snapshoty, bezpiecznie odczytuje strukturalne issues/kody/stan operacji. Konwersja korzysta z rzeczywistego pola line kontraktu backendu. Błędy, konwersje i zapisy są powiązane z kontekstem i rewizją edycji. Niepewne tworzenie jest ponawiane tym samym OperationId i zamrożonym payloadem; spóźniony zapis aktualizuje potwierdzoną wersję bez nadpisania nowszego wejścia. Utrata sesji/uprawnień omija ochronę dobrowolnego wyjścia i usuwa niedostępne dane.

4B-B pozostaje Deferred: brak edytora, obliczeń i nowej operacji usunięcia globalnego rabatu. Istniejące żądanie jest zachowane, z blokadą i oznaczeniem wyników sprzed rabatu. Nie rozpoczęto etapów 5–7. Dalsze słowniki, produkty, integracje i uzupełnienia formularza pozostają w tych etapach. Automatyczne kursy, raty, druga waluta płatności, kartoteka rachunków, autosave, lease, trwałe preferencje, kopia dokumentu, rozbudowane sekcje, XML/PDF i wystawianie nie należą do 4C. Nie dodano ani nie wykonano migracji SQL; robocza baza pozostała nieużywana przez automatyczne testy. Rozwiązania JsonRequired i 4BC-AUD-R02 są zrealizowane implementacyjnie i wymagają niezależnego audytu 4C, nie oznaczają formalnego odbioru.
### 4C — końcowa weryfikacja implementacji (2026-12-05)

**Pakiet zaimplementowany, gotowy do niezależnego audytu i praktycznego odbioru wizualnego właściciela. Nie jest formalnie zaakceptowany. Formalny baseline nadal 5223/5223.** Następny punkt: niezależny audyt 4C oraz odbiór wizualny; nie rozpoczynamy etapu 5 ani pozostałych prac etapów 5–7.

| Zestaw | Końcowy wynik | Zmiana względem formalnego baseline |
|---|---:|---:|
| .NET, wymagany GusQuota.Sql.runsettings | 4657/4657 | +11 |
| GUS offline | 13/13 | 0 |
| React/Vitest | 743/743 | +343 |
| Playwright | 188/188 | +24 |
| Razem weryfikacja implementacji | **5601/5601** | **+378** |

Zero błędów i pominięć w końcowych zestawach. .NET: 1073 Integration i 3584 pozostałe, pełny przebieg 30 min 10 s; 13 quota SQL jest wliczonych w .NET, nie w odrębne 13 GUS offline. React obejmuje 337 testów kalkulatora/modelu edycji (w tym wszystkie 118 wektorów 4B-A, 117 unikalnych wejść, i 192 wektory 4B-C), 6 testów nowego klienta API oraz 400 wcześniejszych. Dodatkowe przypadki obejmują literalnie wyprowadzone wyniki dla połówek grosza, czterech metod, dużych ilości, dokładnego znoszenia rabatu, zerowego VAT przy ogromnej podstawie PLN, Rate/QuotedUnits, B2 bez kursu, częściowych wyników oraz rewizji/surowego tekstu. Oczekiwania tych przypadków nie pochodzą z produkcyjnego kalkulatora TS. Nie doliczamy ponownie wektorów, asercji, prób pomiarowych i celowanych powtórzeń.

24 nowe scenariusze Playwright sprawdzają tworzenie/odczyt/pusty rabat, retry OperationId i późniejsze zmiany, zapis z zamknięciem, konflikt wersji, ochronę wyjścia i zmianę tenanta, unieważnienie sesji, spóźnione odpowiedzi, atomową zmianę waluty, niedokończony kurs, duplikowanie/Tab/fokus, zachowanie danych rozszerzonych i wpłat, historyczny odczyt bez przeliczania, blokadę rabatu globalnego, uprawnienia, GUS i nowego kontrahenta, 10000 pozycji, pozytywną konwersję rzeczywistego kontraktu line, brak aktywnego tenanta, czyszczenie opcjonalnego rachunku i pełny selektor aktywnych kontrahentów. Playwright używa kontrolowanego API; rzeczywiste API/SQL są niezależnie weryfikowane w .NET na izolowanych LocalDB. Nie są to testy przeciw roboczej bazie, rzeczywistemu GUS lub KSeF.

Końcowy pomiar 10000 prostych pozycji PLN w rzeczywistym Chromium: **1080,5 ms** dla całej próby Worker (uruchomienie, przekazanie danych i obliczenia), **97** zdarzeń timera głównego wątku w tym czasie. Pełny formularz osiągnął widoczne podsumowanie w **2039 ms**, renderując **21** wierszy dzięki wirtualizacji; edycja pozostawała dostępna. W próbach pośrednich Worker miał około 480–890 ms, a formularz około 1,6–2,1 s. To lokalne pomiary jednego scenariusza z kontrolowanym API, nie produkcyjne SLA, test przepustowości ani test współbieżności backendu BigInteger. Nie mierzono tu alokacji pamięci ani working set; wcześniejsze pomiary 4B-A/4B-C pozostają zapisane oddzielnie i bez zmiany interpretacji.

Artefakty lokalne (ignorowane przez Git): artifacts/4c-tests/4c-full-final.trx, 4c-gus-offline.trx i 4c-clipboard-six.trx; artifacts/4c-react-final.log; artifacts/4c-playwright-final.log; artifacts/4c-solution-build-final.log; artifacts/4c-web-build-final.log; artifacts/4c-worker-browser.json, 4c-form-browser.json i 4c-form-10000.png. Końcowa kompilacja całego rozwiązania: kod 0, zero błędów, dwa istniejące NU1510. TypeScript/Vite i kontrola diagnostyki sekretów poprawne. Manifest SHA-256 34 plików kodu/testów znajduje się w artifacts/4c-final-source-manifest.json; po końcowych przebiegach potwierdzono brak zmian w tych plikach. Uzupełnienia po regresji obejmują wyłącznie trzy dokumenty.

#### Przebiegi pośrednie i ostrzeżenia

- Pierwszy pełny .NET: 4656/4657, jeden pusty odczyt systemowego schowka w istniejącym teście WPF InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests(purchase:false). Nie zmieniano WPF ani asercji. Niezależny OleGetClipboard w STA zwrócił HRESULT 0 i obiekt, sześć testów schowka przeszło 6/6, a ponowny pełny .NET zakończył się 4657/4657. Obserwacja pozostaje środowiskowa bez dowodu trwałej przyczyny. Końcowe zestawy używające schowka uruchomiono kolejno, bez nieograniczonych powtórzeń.
- Pierwszy pełny Playwright: 183/184; istniejący test szybkiej zmiany filtrów dat nie zobaczył początkowego rekordu, wystąpił także ENOENT zapisu trace. W tym przebiegu nieprawidłowo nałożyła się próba drugiego własnego Playwright i przebudowa dist; nie traktujemy go jako prawidłowej końcowej regresji. Test dat przeszedł następnie w celowanym czystym przebiegu i pełnych przebiegach. Późniejsze 186/186 dotyczyło wcześniejszej wersji 4C, a końcowe 188/188 całego obecnego zakresu, bez równoległych uruchomień Playwright i bez przebudowy dist podczas testów.
- W implementacji poprawiono brak frontendowej kontroli technicznej skali wykazany przez R15, adapter częściowych wektorów (null zamiast nieistniejącej pozycji), obsługę fokusu/Tab, mapowanie pola line konwersji oraz wejście bez aktywnego tenanta. Początkowa asercja SQL nowego testu odwoływała się do ToDraft bez załadowanej nawigacji Details; poprawiono sam odczyt asercji na utrwalony rabat pozycji. Dostosowano selektory nowych testów do rzeczywistego AG Grid i polskich etykiet. Nie zmieniono oczekiwanych wektorów finansowych i nie osłabiono istniejących asercji. Celowane przebiegi nie zwiększają liczby testów.
- NU1510 dotyczy istniejących referencji System.Security.Cryptography.Xml w Infrastructure i CredentialService; nie usuwano ich poza zakresem. W kompilacjach pośrednich wystąpiły także istniejące CS8765/CS8602 (XML/XSLT), CA1416 (Windows DPAPI) i xUnit2031 w GUS offline; pliki źródłowe tych ostrzeżeń pozostają niezmienione. Node ostrzega o experimental strip-types i pierwszeństwie FORCE_COLOR nad NO_COLOR; nie są to błędy testów. Vite ostrzega o współdzielonym dużym chunku AG Grid ponad 500 kB; brak nowej biblioteki finansowej lub zależności. Git informuje o konwersji LF→CRLF zgodnie z bieżącą konfiguracją; git diff --check ma kod 0, a osobna kontrola wszystkich nowych/zmienionych plików nie wykazała trailing whitespace.

OPT1-AUD-R01 oraz przyszła ocena wydajności i współbieżności BigInteger pozostają otwarte. JsonRequired i 4BC-AUD-R02 rozwiązano implementacyjnie, do niezależnego audytu 4C; 4BC-AUD-R01 i wcześniejsze formalne odbiory pozostają bez zmian. 4B-B Deferred. Brak migracji, operacji na roboczej bazie, commita i push. HEAD/lokalny master/lokalny i rzeczywisty zdalny origin/master pozostają 450b675a775e8ad0c95f79e16b63e281d406ca62. Staging pusty, manifest 21 M / 16 N / 0 D.

## Odbiór praktyczny 4C — trzecia partia zmian, 2026-12-05

Decyzją właściciela zrezygnowano z osobnego widoku listy projektów. Draft jest prezentowany na wspólnej liście Faktury sprzedaży jako „Projekt”; jest to etykieta interfejsu, bez nadawania ani utrwalania numeru. Stara trasa /app/sales-drafts przekierowuje do /app/invoices/sales. Trasy tworzenia i edycji oraz endpointy Draft pozostają dostępne. Dwuklik projektu otwiera formularz z aktualną autoryzacją i AllowedActions; dwuklik importowanej faktury nadal otwiera PDF.

Integracja pozostaje w React: istniejący pełny wynik faktur dla okresu plus wszystkie strony listy Draft i szczegóły dokumentów pobierane z maksymalnie czterema równoległymi odczytami. Dopiero kompletny zestaw jest przekazywany do wspólnego filtrowania, sortowania i liczników tabeli. Zmiana liczby wyników, duplikaty stron lub błąd szczegółów nie prowadzą do prezentacji częściowej listy. Nie dodano endpointu, kontraktu HTTP ani schematu SQL. Koszt dodatkowych odczytów rośnie z liczbą projektów; nie jest to potwierdzenie wydajności dla dowolnej skali ani transakcyjny snapshot wielu żądań.

Dla Draft filtr daty wystawienia dotyczy daty planowanej; projekt bez daty pozostaje widoczny przy tym rodzaju filtra. Przy filtrze przyjęcia do KSeF projekty są wykluczone, ponieważ nie mają takiej daty. Domyślny zakres 30 dni pozostaje bez zmian. Kwoty pochodzą z zapisanych wyników kalkulatora, bez odtwarzania B2 przez sumowanie pozycji; null pozostaje brakiem wyniku. Niekompletność i wyniki przed rabatem globalnym są oznaczane w opisie wiersza i informacji listy. Projekty nigdy nie zwiększają podsumowania wystawionej sprzedaży, również po filtrowaniu tabeli.

Oba przyciski zapisu przekierowują po sukcesie do wspólnej listy. Zachowywany jest kontekst filtrów dat, wyszukiwanie i stan tabeli (w pamięci klienta, z rozdzieleniem generacji sesji/tenanta). Jeżeli odpowiedź potwierdza starszą wysłaną rewizję, a użytkownik wprowadził w międzyczasie nowsze niezapisane zmiany, formularz pozostaje otwarty, aby ich nie utracić. Błąd zapisu nie przekierowuje.

Tylko wiersze automatycznie dodane przez Tab otrzymują nietrwały znacznik pustej pozycji. Opuszczenie dowolnej ich komórki usuwa nadal pusty wiersz po obsłużeniu zdarzeń edycji AG Grid. Wartości domyślne nie chronią przed usunięciem; rzeczywisty wpis, także zero lub nieprawidłowa liczba, chroni pozycję. Wiersze ręcznie dodane i wcześniej zapisane nie podlegają temu mechanizmowi. Zachowane są identyfikatory pozostałych pozycji, czyszczenie stanu walidacji i naturalne przeniesienie fokusu bez ponownego dodawania w tym samym zdarzeniu.

Jawna odmowa uprawnienia SalesInvoices.Read nie jest traktowana jako utrata członkostwa w tenancie; lista pokazuje wówczas tylko dostępne faktury importowane. Pozostałe odmowy 403 i wygaśnięcie sesji zachowują dotychczasową obsługę. Bez zmian zasad finansowych, numeracji, procesów wystawiania i roboczej bazy. Baseline formalny 5223/5223 pozostaje bez zmian; 4C nadal przed formalnym odbiorem i niezależnym audytem. Zachowano 4B-B Deferred, OPT1-AUD-R01, ustalenia JsonRequired oraz przyszłą ocenę wydajności i współbieżności BigInteger.
Weryfikacja końcowa tej partii: React 762/762 (23 pliki testowe), Playwright 207/207 (7,3 min), zero błędów i pominięć. TypeScript/Vite poprawne; dist odświeżony. Zachowano znane ostrzeżenie o dużym pakiecie JavaScript. Testy integracji klienta obejmują wielostronicowy odczyt, ochronę przed powtarzającymi się stronami i uprawnienia; Playwright obejmuje wspólną listę, podsumowania, oba zapisy, zachowanie filtrów/sortowania oraz usuwanie pozycji i fokus. Backend i kontrakty HTTP nie zmieniły się w tej partii, dlatego nie powtarzano regresji .NET/GUS offline. GUS w testach przeglądarkowych korzystał wyłącznie z atrap. Bez migracji, operacji na roboczej bazie, commita i push. Wyników tych nie przeliczono na nowy formalny baseline.
### Manifest trzeciej partii odbioru praktycznego 4C

Ścieżki względem xKsef.Web:
- src/app/App.tsx;
- src/features/salesInvoices/SalesInvoiceForm.tsx, LineGrid.tsx, formState.ts, types.ts, nowy automaticRows.test.ts; usunięto widok SalesDrafts.tsx;
- src/modules/invoices/Invoice.ts, InvoiceApiClient.ts, InvoiceFilters.tsx, InvoiceTable.tsx, InvoicesPage.tsx, invoiceColumns.ts, useInvoices.ts, nowe salesDraftRows.ts i salesDraftRows.test.ts;
- src/platform/api/ApiClient.ts, ApiError.ts, ApiClient.test.ts;
- src/shared/table/DataTable.tsx;
- tests/e2e/sales-form.spec.ts, browser-session.spec.ts, real-invoices.spec.ts;
- tests/fixtures/sharedBrowserSession.ts;
- odświeżona, ignorowana przez Git zawartość dist/.

Dokumenty: docs/SalesInvoiceFunctionalSpecification.md, docs/SalesInvoiceImplementationPlan.md, docs/XKSEF_CONTEXT.md. Manifest dotyczy tej partii zmian względem wcześniejszej, niezakomitowanej implementacji 4C; nie stanowi listy całego istniejącego diff względem HEAD.
## 4C — poprawki po audycie R01–R04 (2026-12-12)

Wdrożono wszystkie cztery zlecone poprawki, bez zmiany założeń biznesowych i zaakceptowanego UX. Nie oznacza to formalnego odbioru 4C. Formalny baseline pozostaje 5223/5223; 4B-B pozostaje Deferred, etapu 5 nie rozpoczęto.

- R01: synchroniczny valueSetter AG Grid przekazuje zmiany do istniejącego reducera bez mutowania wierszy przez grid. Zapis kończy edycję i aktualizacje React przez flushSync, czeka na rozpoczęte konwersje podstawy ceny, następnie waliduje aktualny stan i tworzy payload. Ref chroni przed ponownym zapisem. Nie dodano opóźnień ani timerów do zapisu; zachowano OperationId, RowVersion i ochronę nowszych rewizji.
- R02: warunki kwalifikacji VAT w React obejmują wymaganą zgodność domesticRateCode, taxCode, kraju oraz brak foreignVatRate dla obsługiwanej arytmetyki. Sprzeczna kwalifikacja pozostaje nieobliczalna również przy HTTP 503. Backendowe reguły pozostały bez zmian.
- R03: globalDiscount.value=null zgłasza RequiredForCalculation pod globalDiscount.value, bez pozycji, grup i sum oraz z resultsBeforeGlobalDiscount=false, zgodnie z backendem. Obiekt rabatu jest zachowany. Zero i dodatnie żądanie zachowują dotychczasowe zasady, w tym GlobalDiscountPending4B; brak alokacji i nowych elementów UI.
- R04: nawigacja po błędach wyszukuje biznesowy RowNode przez stabilny GUID, następnie przewija i ustawia fokus przez API AG Grid. Nie wylicza przesunięć od paneli. Zachowano Full Width Rows, wysokość do 520 px i wirtualizację.

Trwała regresja: 45 nowych scenariuszy Playwright, wspólne 375 zamrożonych wektorów w docs/analysis/sales-invoice-4c-vectors.json sprawdzanych w 18 grupach przez .NET i React oraz 64 kontrole konwersji i dwie odmowy w testach .NET. Oczekiwane wyniki pochodzą z niezmienionego backendu sales-v4 i nie są generowane podczas testów; niezależne zaakceptowane wektory 4B-A/4B-C zachowano. Dane testowe nie zależą od plików tymczasowych audytu. Kontrola czułości: poprzedni kalkulator nie zgadza się z 22 z 375 nowych wektorów. Zgrupowanie ogranicza koszt utrzymania i liczbę rejestrowanych przypadków bez pomijania wejść.

Celowane: Playwright 45/45, .NET 22/22, React 355/355 (w tym dotychczasowe wektory). Powtórzenie diagnostyki: 2079/2079 zgodnych wyników React/.NET, 66/66 kontroli konwersji, 13/13 prób przeglądarkowych. Nie dodaje się ich ponownie do liczby regresji.

Pełna regresja: .NET 4673/4679 (6 błędów, 0 pominiętych), GUS offline 13/13, React 784/784, Playwright 269/269. Łącznie 5745 wykonanych przypadków: 5739 zaliczonych, 6 niezaliczonych, 0 pominiętych. Przyrost liczby przypadków: +85 względem 5660 i +522 względem formalnego baseline. Jest to liczba uruchomionych testów, nie nowy zaakceptowany baseline.

Sześć błędów dotyczy niezmienionych testów schowka WPF: po dwa warianty TrimmedInvoiceCellsKeepTheirFullTooltipAndNativeClipboardValues, InvoiceGridNativeCopyKeepsLocalDatePolishNumbersNullsAndZeros i InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests. OpenClipboard/OleGetClipboard zgłasza CLIPBRD_E_CANT_OPEN (0x800401D0); samodzielna diagnostyka potwierdziła odmowę dostępu Win32 5. Po wznowieniu schowek był dostępny i izolowane powtórzenie przeszło 6/6 bez zmian kodu/asercji, jednak blokada powróciła pod koniec ponownego pełnego .NET. Oba pełne przebiegi miały 4673/4679. Nie utożsamiamy izolowanego 6/6 z czystym wynikiem całego zestawu. Wymagany jest stabilny dostęp do schowka przez cały przebieg i ponowienie pełnego .NET; nie poprawiano ani nie osłabiano testów WPF.

Czasy końcowych zestawów: .NET 17 min 56 s, GUS offline 2,34 s, React 4,24 s, Playwright 9 min 39 s. Build rozwiązania poprawny (10,56 s, dwa znane NU1510), build frontendu poprawny (5,67 s, znane ostrzeżenie o pakiecie >500 kB), TypeScript poprawny (5,64 s). Node zgłasza znane ostrzeżenie eksperymentalnego strip-types. git diff --check poprawne. Manifest 1095 plików nie zmienił się podczas weryfikacji; po niej dopisano wyłącznie ten raport i aktualizację kontekstu.

Artefakty: %TEMP%/xksef-4c-fixes-20261211/summary.json, dotnet.trx, dotnet-final.trx, clipboard-retry.trx, playwright-report.json, logi buildów i TypeScript oraz podkatalog diagnostics. Pierwsze błędne wywołanie reporterów Playwright zakończyło się przed uruchomieniem testów; poprawiono cytowanie parametru PowerShell. Zachowano również wcześniejsze artefakty audytu. Pliki projektu zmienione względem stanu przed poprawkami: LineGrid.tsx, SalesInvoiceForm.tsx, calculator.ts, sales-form.spec.ts; nowe calculatorCompatibility.test.ts, SalesInvoice4CCompatibilityTests.cs i sales-invoice-4c-vectors.json; aktualizacje SalesInvoiceImplementationPlan.md i XKSEF_CONTEXT.md. To manifest tej poprawki, nie całego wcześniejszego diff 4C.

Nie zmieniano WPF ani backendu produkcyjnego, schematu SQL, poświadczeń i mechanizmów C1/OPT1. Nie wykonywano migracji roboczej bazy, wywołań live GUS/KSeF, commita ani push. HEAD/master/origin/master pozostają 450b675a775e8ad0c95f79e16b63e281d406ca62. Zachowano wcześniejsze niezacommitowane zmiany. Poprawki są zaimplementowane i celowanie zweryfikowane; pełna regresja pozostaje niezaliczona z powodu niestabilnego schowka Windows. 4C pozostaje bez formalnego odbioru. OPT1-AUD-R01 i przyszła ocena wydajności BigInteger pozostają bez zmian.

## Formalny odbiór 4C i zamknięcie etapu 4 — 2026-12-12

Decyzją właściciela pakiet 4C oraz etap 4 są formalnie zaakceptowane i zamknięte z poniższymi wyjątkami i odłożonym zakresem. Ten wpis zastępuje wcześniejsze wskazania oczekiwania na odbiór 4C, baseline 5223/5223 i wymogu ponawiania regresji wyłącznie z powodu wskazanych błędów schowka; starsze wpisy zachowano jako historię. Etap 4 zakończono w przyjętym zakresie bez rabatów globalnych: 4B-B pozostaje Deferred, nie jest uznany za zaimplementowany ani odebrany.

### Rozstrzygnięcia audytowe

- 4C-AUD-R01 — rozwiązane, zaakceptowane i zamknięte: synchroniczny valueSetter przekazuje edycję do reducera, flushSync kończy aktualizację przed walidacją i utworzeniem payloadu. Zapis czeka na konwersje ceny; zachowuje blokadę wielokrotnego zapisu, OperationId, RowVersion i nowsze rewizje. Bez timerów i mutowania wierszy przez grid.
- 4C-AUD-R02 — rozwiązane, zaakceptowane i zamknięte: zgodne warunki kind/taxCode/domesticRateCode/kraju/foreignVatRate; sprzeczna kwalifikacja pozostaje nieobliczalna przy HTTP 503. Bez zmiany reguł backendu.
- 4C-AUD-R03 — rozwiązane, zaakceptowane i zamknięte w zakresie pierwotnego pustego value: RequiredForCalculation pod globalDiscount.value, puste wyniki, resultsBeforeGlobalDiscount=false i zachowany obiekt. Nowa różnica dla niepoprawnych wartości ma odrębny identyfikator poniżej.
- 4C-AUD-R04 — rozwiązane, zaakceptowane i zamknięte: RowNode wyszukiwany przez GUID, prawidłowy fokus i przewijanie niezależnie od paneli i wirtualizacji; brak celu obsługiwany bez błędu.
- **4C-REAUD-R01 — OTWARTE, Low, nieblokujące; odłożone do wznowienia 4B-B.** Lokalizacja: calculator.ts, warunek niezerowego globalDiscount; backend: SalesInvoiceCalculationIssues.Discount. Reprodukcja: istniejący Draft z Percent 100.0001, 101 lub -1, albo Amount -1; powtórzyć dla czterech metod VAT. React zwraca GlobalDiscountPending4B, backend InvalidDiscount. Przy HTTP 200 formularz przejmuje poprawną diagnozę backendu, przy HTTP 503 zachowuje błędny kod lokalny. Potwierdzono 16 rozbieżności diagnostycznych; 20/20 prób granicznych ma zgodne wyniki finansowe. Końcowe sumy są puste, obliczenia niekompletne, zatwierdzenie zablokowane; wpływ dotyczy komunikatu i możliwego mylnego wskazania przyczyny. To zachowanie istniało przed poprawkami (zgodność starej i obecnej diagnozy 20/20), nie jest ich nową regresją. Zalecenie na czas wznowienia 4B-B: przed Pending4B odwzorować istniejącą walidację ujemnej wartości i Percent >100; nie zmieniać danych wejściowych, flag ani blokad. Przyszłe testy: Percent/Amount, ujemne wartości, zero, 100%, 100%+0.0001, 101%, null i brak obiektu, wszystkie cztery metody VAT; porównywać ścieżki i kody, nie tylko sygnatury finansowe; sprawdzić HTTP 200/503, zachowanie żądania i odmowę zatwierdzenia. W odbiorze nie implementowano tej poprawki ani rabatów globalnych.

### Akceptacja późniejszych zmian UX

Właściciel zaakceptował aktualny wygląd i zachowanie formularza. Odebrano również późniejsze zmiany: wspólną listę sprzedaży z etykietą Projekt bez numerowania i bez wliczania do wystawionej sprzedaży; dwuklik projektu do edycji i importowanej faktury do PDF; powrót obu zapisów do listy z zachowaniem filtrów dat, wyszukiwania i stanu tabeli oraz pozostawienie formularza przy nowszej lokalnej rewizji. Odebrano kompaktowy snapshot sprzedawcy, pełną szerokość nabywcy, aktywny selektor kartoteki (mysz/klawiatura), nabywcę jednorazowego, GUS i automatyczny wybór dodanego kontrahenta bez niejawnej zmiany kartoteki. Jawna odmowa SalesInvoices.Read pozostawia dostępną sprzedaż importowaną i kontekst tenanta.

Szczegóły siedmiu pól (indeks, GTIN, PKWiU, CN, PKOB, GTU, procedura) są Full Width Rows bezpośrednio pod właściwymi pozycjami, z niezależnym otwieraniem wielu paneli, zachowaniem danych i stabilnych GUID. Ikona wspólnie z dwuklikiem otwiera szczegóły; ponowny dwuklik ich nie zamyka, kontrolki i operacje zachowują własne działanie. Panele mają graficzne wyróżnienie i responsywną liczbę kolumn, bez osobnego nagłówka i wewnętrznego przycisku zamykania; zamknięcie ikoną w operacjach. Rozwijanie nie wymusza przewijania całego formularza. Odebrano ikony/tooltipy operacji, przycisk Dodaj pozycję obok nagłówka, dynamiczną wysokość tabeli do 520 px, zachowaną wirtualizację, dostępne przewijanie poziome i informację tylko przy rzeczywistym overflow. Data pozycji używa natywnego edytora daty. Sześć wariantów daty sprzedaży znajduje się w osobnym wierszu, bez przesuwania pozostałych pól. Automatyczna pusta pozycja po Tab jest usuwana przy opuszczeniu komórki; rzeczywisty wpis, także zero lub niepoprawny, ją zachowuje; pozycji ręcznych i zapisanych nie usuwa się automatycznie. Zachowano uzgodnioną stylistykę, odstępy, formatowanie i responsywność.

### Baseline odbiorowy i dowody

**Nowy formalny baseline odbiorowy: 5739/5745 — 6 błędów objętych wyłącznie zaakceptowanym wyjątkiem WPF, 0 pominiętych. To nie jest całkowicie zielona regresja.**

| Zestaw | Wszystkie | Zaliczone | Błędy | Pominięte |
|---|---:|---:|---:|---:|
| .NET, profil quota SQL | 4679 | 4673 | 6 | 0 |
| GUS offline | 13 | 13 | 0 | 0 |
| React | 784 | 784 | 0 | 0 |
| Playwright | 269 | 269 | 0 | 0 |
| Razem | 5745 | 5739 | 6 | 0 |

Poprzedni formalny baseline: 5223/5223. Przyrost wszystkich przypadków: 522. Zachowano wcześniejszą pełną regresję 5660/5660 przed poprawkami audytu (.NET 4657, GUS offline 13, React 766, Playwright 224); po poprawkach przybyło 85 przypadków. Quota SQL jest zawarte w .NET; odrębne 13 GUS offline nie jest powtórzeniem tych testów. Dodatkowych prób i powtórzeń nie dolicza się do baseline.

Pierwszy audyt wykrył dwa Medium i dwa Low; wszystkie R01–R04 poprawiono i poddano ponownej ocenie. Ponowny audyt rekomendował odbiór z nowym nieblokującym Low i wyjątkiem WPF. Dowody: zgodność finansowa React/.NET 2079/2079, konwersje netto/brutto 66/66, 375 wspólnych zamrożonych wektorów w 18 grupach obu platform, zachowane niezależne wektory 4B-A/4B-C, 45 nowych scenariuszy Playwright, celowane .NET 22/22 i React 355/355. Stary kalkulator nie zgadza się z 22 z 375 nowych wektorów. W ponownym audycie: Playwright 64/64 (45 trwałych, 13 pierwotnych, 6 dodatkowych), developerski StrictMode 19/19 bez wykrytych kontrolowanych ostrzeżeń flushSync, dodatkowe próby stanu/idempotencji/sesji 6/6, blokady zatwierdzania 219/219, cztery próby UI potwierdzające Low. Wszystkie buildy i TypeScript poprawne; git diff --check poprawne. Znane ostrzeżenia: NU1510, duży chunk Vite i eksperymentalny strip-types Node.

Ograniczenia ponownego audytu: ten sam agent/sesja co implementacja, co ogranicza niezależność personalną; przeglądarkowe API kontrolowane, bez nowej pełnej próby React–API–SQL i testu obciążenia. Sygnatury 2079 prób porównują finanse, nie pełen kontrakt diagnostyczny, dlatego nie wykrywały Low. Wektory 375 mają zamrożone wyniki backendu, nie są nowym niezależnym modelem matematycznym; wcześniejsze niezależne wzorce zachowano. Systemowego okna kalendarza poza DOM nie zweryfikowano automatycznie. Ograniczenia są przyjęte w odbiorze. Artefakty referencyjne: %TEMP%/xksef-4c-acceptance-20261211/, xksef-4c-audit-20261211/, xksef-4c-fixes-20261211/ i xksef-4c-reaudit-20261212/; nie wchodzą do commita ani zależności trwałych testów.

### Wyjątek WPF i priorytet projektu

Właściciel tymczasowo wstrzymał rozwój WPF. Priorytet: React i backend. Kod i testy WPF pozostają zachowane; bez usuwania, automatycznego pomijania i modyfikowania. Wyjątek odbiorowy obejmuje wyłącznie dwa warianty purchase=True/False każdego z trzech testów InvoiceContextIsolationTests: TrimmedInvoiceCellsKeepTheirFullTooltipAndNativeClipboardValues, InvoiceGridNativeCopyKeepsLocalDatePolishNumbersNullsAndZeros oraz InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests. Ich błąd to CLIPBRD_E_CANT_OPEN (0x800401D0). Izolowane ponowienie przeszło 6/6, lecz problem powrócił podczas pełnego .NET; dokładnej przyczyny blokady schowka nie ustalono ostatecznie. Formalny odbiór akceptuje ten konkretny stan. Wyjątek nie obejmuje przyszłych regresji WPF ani błędów współdzielonego backendu; nie zmienia rzeczywistych liczników testów.

### Otwarte zagadnienia i punkt wznowienia

4B-B Deferred; 4C-REAUD-R01 otwarte Low do jego wznowienia. OPT1-AUD-R01 pozostaje otwarte, nieblokujące Low. Przyszła ocena wydajności i współbieżności BigInteger pozostaje otwarta, bez deklaracji SLA. Ustalenia dotyczące pustego Value/JsonRequired i częściowych grup 4BC-AUD-R02 przyjęto jako zrealizowane w 4C; historycznych snapshotów i sales-v4 nie zmieniono. Dalsze słowniki, produkty, kursy, raty, autosave, rozbudowa formularza, XML/PDF i wystawianie zachowują przypisanie do późniejszych etapów, nie są brakami odebranego 4C.

**Historyczny punkt wznowienia przy zamknięciu etapu 4: analiza etapu 5 — Centralne słowniki VAT i walut**, zgodnie z §2.5 planu. VAT z kodami FA(3), okresami i snapshotami; podstawy zwolnień i tekst własny; centralne Currencies z ISO 4217 i minor units; dostępność/kolejność VAT i domyślność, bez własnych stawek i tenantowej dostępności/kolejności walut. Późniejsze A2 zastępuje wcześniejsze założenie wielu podstaw na pozycji. Analizy, szczegółowego projektowania ani implementacji etapu 5 nie rozpoczęto w samym zamknięciu etapu 4. Bieżący punkt wznowienia określa następny rozdział. Nie wykonano migracji roboczej bazy ani wywołań live GUS/KSeF.

Historyczna kontrola przed commitem odbioru 4C: master/HEAD/lokalny i zdalny origin/master wskazywały 450b675a775e8ad0c95f79e16b63e281d406ca62, 34 M / 34 N, staging pusty, brak usunięć. Wszystkie 1095 plików były zgodne z manifestem ponownego audytu. W formalnym odbiorze zmieniała się wyłącznie dokumentacja; zaakceptowany kod i testy pozostawały niezmienione. Komplet zmian 4C, poprawek, testów i odbioru przeznaczono do jednego commita oraz zwykłego push do origin/master, zgodnie ze zleceniem właściciela. Pełnej regresji nie powtarzano dla tych zmian dokumentacyjnych. Odbiór następnie utrwalono w 4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d; niniejsze zlecenie etapu 5 nie obejmuje commita/push.

## Historyczny plan etapu 5 — zakres zastąpiony decyzją 2026-12-13 (2026-12-12)

<a id="stage5-detailed-plan"></a>

### 5.0. Status, podstawa i granice

Stan wejściowy zadania planistycznego: master, HEAD i lokalny origin/master `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`, czysty katalog, pusty staging, brak usunięć. Nie wykonywano odświeżenia referencji ani weryfikacji zdalnego serwera w tym zadaniu. Etap 4/4C odebrany 2026-12-12; formalny baseline 5739/5745 z sześcioma zaakceptowanymi błędami CLIPBRD_E_CANT_OPEN WPF, 0 pominiętych. Historyczne 5660/5660 i 5223/5223 bez zmian. WPF wstrzymany, istniejące testy zachowane bez automatycznych pominięć. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące w dotychczasowym zakresie.

**Zaakceptowane wymagania:** wyłącznie decyzje właściciela [A1–A3/B1–B4 w §28 specyfikacji](SalesInvoiceFunctionalSpecification.md#stage5-owner-decisions). **Poniżej propozycje techniczne wykonawcy**, w tym nazwy struktur, kontraktów, wersji i mechanizmów synchronizacji; nie są nowymi decyzjami biznesowymi. Plan następnie zaakceptowany przez właściciela; zlecono implementację wyłącznie 5A. Poniższe wymagania i zakresy pozostają obowiązujące. Bieżące wykonanie, nieukończona bramka danych oraz wyniki testów opisane w rozdziale realizacji 5A. Pakiety 5B–5D nierozpoczęte.

Kolejność: **5A → 5B → 5C → 5D**. Testy bezpieczeństwa i integracji powstają w każdym pakiecie, nie dopiero w 5D. 5A dostarcza tabele referencyjne i publikację; 5B trwałe dane dokumentów i serwerowy resolver; 5C konfiguracje, prawa i React; 5D pełne wpięcie walidacji i kalkulatorów oraz odbiór etapu. Częściowe pakiety nie mogą reklamować kompletnej funkcji ani pozostawiać niezabezpieczonych endpointów.

Wyłączone: pełne produkty/UI etapu 6, pozostałe uzupełnienia formularza etapu 7, dostawcy kursów/raty/druga waluta etapu 8, ogólny autosave/lease/preferencje etapu 9, sekcje dodatkowe, generator XML/PDF, wystawianie i kwalifikacja wyjątków OutsideKsef z etapu 12, globalne rabaty, OSS/marża/korekty oraz zmiany WPF. Wyjątkiem od ogólnych preferencji etapu 9 są wymagane teraz trwałe ustawienia VAT firmy i użytkownika; nie budować przy tym uniwersalnego frameworka. B2, sales-v4 i wszystkie skale bez zmian.

### 5.1. Wspólne reguły techniczne i bezpieczeństwo

1. **Model danych.** Jeden globalny katalog VAT, podstaw i walut, bez TenantId. Stabilny identyfikator wpisu i niezmienne opublikowane wersje; odrębna wersja pakietu publikacyjnego, nie mylić z wersją kalkulatora. Okresy reprezentować jednoznacznie, proponowane granice od włącznie/do wyłącznie i null jako brak znanego końca; tłumaczenie dat ze źródła oraz zakaz nieuzasadnionych nakładek testować. Nie nadawać nieznanym datom fikcyjnych wartości. Upływ czasu nie wymaga joba aktywującego wpisy.
2. **Dane wejściowe klienta.** Klient przesyła wybór wpisu/wersji, dane dokumentu i intencję zachowania albo zmiany wartości. Backend rozstrzyga wartość stawki, kwalifikację, okres i inne metadane. Ręczna podstawa dopuszcza tylko rodzaj i treść, nie samodzielnie nadany identyfikator/wersję źródła. Nie ufać przysłanym snapshotom ani wynikom obliczeń; odrzucać podmianę autorytatywnych pól. React używa zwróconych danych, a nie własnego administracyjnie zmienialnego cennika podatkowego.
3. **Przypisanie w niezapisanym Draft.** Proponowany resolver/rozszerzenie istniejącego API podglądu zwraca kanoniczny snapshot przy wyborze, bez zapisu faktury, numerowania i skutków biznesowych. Zapis ponownie sprawdza pochodzenie. Istniejące snapshoty zachowuje na podstawie wersji dokumentu przechowywanego przez serwer; nowe przypisania rozwiązuje z niezmiennej wersji źródła. Nie pozwala klientowi sfabrykować starego wyboru w celu obejścia dostępności. Świadome ponowne przypisanie tej samej wartości wymaga jawnej intencji; brak takiej intencji zachowuje snapshot.
4. **Spójność obliczeń.** Jeden niemutowalny zestaw danych na operację, z wersją katalogu i konfiguracji. Czysty kalkulator dostaje go jako dane, bez I/O per pozycja. Stawka nowa/prawna nie staje się automatycznie nową możliwością sales-v4. Wersja danych referencyjnych nie zmienia wzorów i nie uprawnia do zmiany nazwy sales-v4 przy niezmienionej semantyce; wykryta konieczność zmiany matematyki wstrzymuje zależny zakres do decyzji właściciela.
5. **Konkurencja.** Proponowany mały rekord rewizji aktywnej publikacji w istniejącej bazie. Publikacja trzyma wyłączną blokadę tego zasobu do COMMIT; zapis/approve pobiera współdzieloną ochronę i sprawdza rewizję w transakcji. Konfiguracje VAT mają RowVersion; operacja faktury czyta właściwą konfigurację pod ochroną do COMMIT albo wykrywa jej zmianę przed skutkami biznesowymi i zwraca konflikt bez utraty Draft. Nie wystarczy rewalidacja wykonana przed rozpoczęciem transakcji.
6. **Kolejność zasobów.** Wpiąć ochronę referencji w jeden jawny punkt istniejącej hierarchii C1/OPT1, przed końcową walidacją i biznesowym DML; bez odwracania porządku istniejących blokad i bez konwersji S→X. Wspólny porządek nowych zasobów: katalog → konfiguracje (stabilne klucze). Publikator nie pozyskuje zasobów faktur ani tenantów; writer ustawień nie pozyskuje dokumentów. W 5B/5C potwierdzić dokładne wpięcie do Create/PUT/approve/operacji połączonych i replay testami SQL. Nie utrzymywać blokad przez HTTP. To proponowana lokalna synchronizacja, nie nowa usługa lub zmiana ustawień izolacji bazy.
7. **Cache.** Buforowane niezmienne wydania katalogu kluczowane wersją; w transakcji sprawdzana jest aktywna rewizja, nie sam cache procesu. Wieloinstancyjność nie może dać częściowo starego katalogu. Zmiana preferencji nie unieważnia snapshotów dokumentów.
8. **Idempotencja.** Zamrożonych projekcji i hashy wcześniejszych wersji, w tym SalesInvoiceOperationV1, nie rozszerzać. Dla nowych intencji/modelu wprowadzić jawną kolejną wersję hasha po przeglądzie obecnych wersji. Hash obejmuje żądanie i wskazane wersje/intencje, nie wynik resolvera zależny od czasu. Rejestr zamraża rozstrzygnięte snapshoty i wynik przy pierwszym wykonaniu. Replay po publikacji/zmianie ustawień nie rozwiązuje źródeł ponownie; inne nowe pole z tym samym OperationId oznacza konflikt. Zachować aktualną autoryzację replay i ochronę do COMMIT.
9. **Zaufanie i tenanty.** Globalny odczyt referencji nie daje dostępu do faktur. Odczyt i zapis ustawień tylko w autoryzowanej firmie, preferencje użytkownika przez tożsamość sesji, nie dowolne UserId klienta. Nowe prawa nie mogą wynikać z samego SalesInvoices.Read/EditDraft. Zmiana aktywnego tenanta, cofnięte prawa i spóźniona odpowiedź nie mogą odtworzyć niedostępnych ustawień.

### 5A. Centralne słowniki, źródła i publikacja

**Zakres i warstwy:** Domain — wartości referencyjne VAT, podstaw i walut oraz reguły integralności/okresów; Application — odczyt kompletnego wydania i kontrolowana publikacja; Infrastructure — globalne tabele, rekord publikacji, indeksy i transakcyjny importer pakietu dostarczanego z aplikacją. Contracts/API — odczyt wersjonowanych metadanych w istniejącym modelu autoryzacji; brak zdalnego endpointu zapisu katalogu. React — typy/klient odczytu, bez zmiany formularza przed 5B/5C. Nazwy tabel/serwisów dobrać do istniejących konwencji, bez osobnego mikroserwisu.

**Dane referencyjne i bramka prawna:** przygotować macierz każdego kodu FA(3), kwalifikacji, wartości i okresu VAT oraz właściwej daty podatkowej. Pełny zakres zgodnie z formalnie zaakceptowanymi 5A-L1–L3: od 1.01.2026 i ogłoszone zmiany przyszłe; wcześniejsze reguły tylko w zakresie wpływu na te transakcje. Zachować poprawne dane historyczne, bez pełnej rekonstrukcji od 2004 r. Objąć okres sprzedaży przecinający zmianę, daty pozycji, brak daty i przypadki przejściowe; nie rozciągać jednej daty na wszystkie transakcje. Cztery wyniki: dopuszczalna, niedopuszczalna, wymaga rozstrzygnięcia, poza zakresem weryfikacji. Niezweryfikowana obowiązkowa reguła blokuje publikację. Oficjalny kod XSD nie dowodzi aktualnego prawa do jego użycia. Każdy wiersz macierzy ma przepis/wersję, URL, datę weryfikacji, warunki i przypadki testowe. Przygotować analogiczne źródła podstaw zwolnienia oraz walut (ISO SIX bieżące/historyczne, minor units, zamknięty słownik FA(3)); nazwy/symbole mają jawne pochodzenie, nie są domniemaną częścią standardu. Nie przedstawiać niepełnej listy podstaw jako kompletnego wykazu wszystkich zwolnień.

**Weryfikacja źródeł jest zadaniem 5A przed publikacją danych**, nie wynikiem niniejszego zadania planistycznego. Przeprowadzona analiza podstaw/XSD stanowi materiał wejściowy w §28 B3; nie zastępuje pełnej macierzy okresów. Brak potwierdzenia źródła blokuje publikację zależnego wpisu, nie upoważnia do zgadywania. Źródła pobierać kontrolowanie podczas przygotowania wydania, bez live KSeF/GUS i bez sieci w zwykłych operacjach faktur.

**Publikacja:** manifest wersji, zgodność ze schematem aplikacji, hashe treści i źródła. Cały pakiet zatwierdzany atomowo; konflikt tej samej wersji o innej treści jest błędem, powtórzenie identycznej publikacji jest no-op. Dwa publikatory nie mogą utworzyć dwóch aktywnych wydań. Awaria/anulowanie cofa wszystko; stary katalog pozostaje dostępny. Wpisy opublikowane i ich wersje pozostają do odczytu; brak fizycznego usuwania. Starsza instancja aplikacji nie nadpisuje nowszej publikacji. Brak automatycznej synchronizacji, panelu systemowego i cyklicznej aktywacji okresów.

**Migracje/kompatybilność:** w implementacji utworzyć addytywną migrację wyłącznie struktur globalnych i manifestu. Bez zmian kwot, skali SQL i historycznych faktur. Publikacja oddzielona od wykonania migracji; zwykły start API nie migruje roboczej bazy ani nie publikuje danych bez kontrolowanego polecenia wdrożeniowego. Sprawdzić pustą bazę testową i bazę na aktualnym łańcuchu migracji.

**Bezpieczeństwo/idempotencja:** publikator jako kontrolowana lokalna operacja wdrożeniowa o minimalnych prawach; bez dostępu systemowego do treści tenantów. Idempotencja przez manifest/wersję i transakcję; nie podszywa się pod tenantowy OperationId faktury. Odczyt nie zmienia danych i nie wykonuje zapytań per pozycja.

**Testy:** jednostkowe kompletności, granic okresów, duplikatów, błędnych kodów i minor units; integracyjne API odczytu i odmowy zapisu; SQL publikacja/powtórzenie/inny hash/rollback/anulowanie/dwa publikatory/odczyt podczas publikacji/restart i stara instancja. Test zgodności opublikowanych wartości z zamrożonymi źródłami, niezależny od listy zaszytej w aplikacji. React — parsowanie wersji i metadanych; Playwright — celowany odczyt konfiguracji formularza bez zmiany zachowania, jeśli endpoint już podłączony. Jeśli w pakiecie nie ma zmiany UI, nie tworzyć sztucznych E2E.

**Odbiór:** zweryfikowane źródła i macierze, brak częściowej publikacji, zgodna historia walut/VAT, brak podmiany możliwości sales-v4, poprawna migracja na izolowanym SQL. **Regresja:** domenowe VAT/waluty/FA(3), API form-options, model EF/migracje i istniejące wektory kalkulatora. **Audyt:** źródła i okresy, kompletność katalogu, uprawnienia publikatora, atomowość/idempotencja oraz cache. **Ryzyka:** błędna data prawna, ISO inne niż słownictwo FA(3), częściowy seed; ograniczenie przez macierze z dowodami, manifest i transakcyjne testy awarii.

### 5B. Snapshoty, persystencja i zgodność

**Zależności:** odebrany 5A i istniejące C1/OPT1, wersje operacji i snapshotów. **Zakres:** Domain — snapshot VAT/podstawy/waluty, pochodzenie oraz wspólny model jednej opcjonalnej podstawy i trzech stanów domyślności; bez kolekcji podstaw i bez encji produktu. Application — serwerowe przypisanie/zmiana/zachowanie wartości, resolver dla Draft i preview; Contracts/API — jawne intencje, wersje źródeł i bezpieczny odczyt; Infrastructure — zapis/odczyt snapshotów oraz migracja addytywna. React — klient resolvera i model stanu umożliwiający zachowanie metadanych, bez pełnego panelu ustawień z 5C.

**Kompatybilność:** stare rekordy bez nowych metadanych zachowują jawny stan legacy/brak utrwalonych metadanych. Nie zgadywać opisu, okresu lub wersji. Zmiana wyłącznie ilości/ceny/rabatu oraz GET/ponowne otwarcie nie uzupełniają metadanych. Nowe przypisanie tworzy kompletny snapshot, w tym w niezapisanym Draft. Niezmienione stare kody nadal interpretowane zgodnie z zaakceptowanym sales-v4; przed zatwierdzeniem aktualne reguły prawne mogą zgłosić problem bez mutacji danych. Brak snapshotu historycznego nie może być automatycznie uznany za nowy, niedostępny wybór.

**Snapshot zatwierdzenia i operacje:** wersjonować nowe struktury wejścia/snapshotu zatwierdzenia; zachować czytniki i porównania historycznych sales-v3, sales-v3-4a, sales-v3-4ba i sales-v4. Matematyka bez zmian. Przygotować nową wersję hash dla nowych pól, bez modyfikacji zamrożonych projekcji; przetestować create, PUT, approve, operacje połączone, oryginalny i bieżący wynik replay oraz restart. Nie sumować powtórzeń do baseline. Ręczne podstawy mają pochodzenie ręczne, bez fikcyjnego ID źródła. Klient nie może przepisać pochodzenia na słownikowe.

**Bezpieczeństwo/współbieżność:** resolver autoryzuje firmę i operację, nie ujawnia cudzych dokumentów i nie ufa przysłanemu obrazowi starego dokumentu. Ochrona katalogu według 5.1 obejmuje walidację, przypisanie i rzeczywisty COMMIT, także przy zewnętrznym kontrolowanym rodzicu transakcji. Testy barierowe obejmują zmianę katalogu między preview a zapisem oraz w trakcie approve. Konflikt nie powoduje półzapisu, utraty wejścia, nowego numeru ani cichego odświeżenia snapshotu. Publikacja po rozpoczęciu operacji może nastąpić przed nią albo po niej, ale nie rozszczepia jej danych.

**Migracje:** nowe nullable pola/struktury dla starych danych, bez zmian istniejących kwot, wersji i zatwierdzeń; sprawdzić FK bez kaskad, read/write/rollback na SQL i model EF bez pending changes. Zachować wcześniejszy niewdrożony na roboczej bazie łańcuch migracji; nie scalać, nie przepisywać i nie wykonywać go bez osobnej zgody.

**Testy:** jednostkowe resolvera, intencji zachowania/ponownego wyboru, legacy i spoofingu; integracyjne pełny GET/PUT/preview/approve, tenanty, uprawnienia, CSRF, RowVersion i OperationId; SQL migracja danych legacy, dokładne kwoty, rollback, replay po publikacji/restart, snapshot po COMMIT rodzica i anulowanie. React — transport i zachowanie wszystkich nieedytowanych danych, identyfikacja rewizji; Playwright — nowy Draft z autorytatywnym snapshotem, zapis/odczyt, stara odpowiedź i błąd resolvera bez utraty edycji.

**Odbiór:** niezmienne snapshoty/historia, bez domniemanego backfill, zachowane hashe i replay, niedopuszczalna podmiana stawki/kwalifikacji/source, brak wycieku tenanta. **Regresja:** snapshoty, kontrakty, 3E/API, 3F/C1/OPT1 objęte zmienioną ścieżką, idempotencja, finanse oraz formularz create/save. **Audyt:** kompatybilność bajtów/hash i wersji, zaufanie do danych, migracje i ochrona do COMMIT. **Ryzyka:** automatyczny refresh, zerwanie starego replay, deadlock nowego zasobu; ograniczenie przez jawne intencje, zamrożone fixture i testy rzeczywistej kolejności blokad.

### 5C. Ustawienia VAT, domyślność, prawa i React

**Zależności:** 5A/5B. **Zakres:** Domain — konfiguracja dostępności zestawu firmy, kolejności system/firma/użytkownik, preferencje wartości i reset do dziedziczenia. Application — resolver hierarchii A3 i walidacja dozwolonych nadpisań. Infrastructure — ustawienia tenantowe oraz użytkownik–tenant z RowVersion, indeksami i kontrolą unikalności. API — odczyt/zapis/reset ustawień; bez katalogowego CRUD i bez dowolnego UserId. React — panele VAT firmy i własnych preferencji, selektory metadanych oraz pojedyncza podstawa z katalogu/ręczna, widoczny stan brak/dziedzicz/wartość tam, gdzie dotyczy ustawienia. Pełna kartoteka produktów i ogólny system preferencji poza zakresem.

**Prawa:** proponowane osobne uprawnienie zarządzania konfiguracją VAT firmy, wpięte w istniejące role i Inherit/Allow/Deny; domyślnie Admin, User bez tego prawa. Własne preferencje nie nadają zarządzania firmą i wymagają dostępu do tej firmy. Wykorzystać obecne mechanizmy autoryzacji bez zmiany wyjątków PermissionsManage. Dokładne nazwy dobrać implementacyjnie; nie nadawać nowych praw przez samo czytanie/edycję faktur. Globalny publikator nie uzyskuje tych praw ani dostępu do faktur.

**Algorytm:** jawny wybór > produkt > użytkownik–firma > firma > system. Niedostępny VAT produktu kończy się żądaniem ręcznego wyboru, nie fallbackiem. Niedostępna ogólna preferencja przechodzi niżej; brak poprawnej wymaga ręcznego wyboru. Dla podstawy Świadomie bez zatrzymuje dziedziczenie. Własny zestaw firmy nie dziedziczy nowych stawek; zestaw dziedziczony je dziedziczy. Kolejność nie wybiera domyślności; nowo dostępne wpisy dopisywane na końcu indywidualnej kolejności, bez zmiany zapisanych preferencji wartości. Reset usuwa override. Stawki wyłączonej przez firmę użytkownik nie może włączyć.

**Istniejące pozycje i UX:** wyłączony VAT pozostaje widoczny na pozycji, edytowalny i zatwierdzalny, jeśli prawnie poprawny. Po zmianie wartości nie oferować go jako nowego wyboru. Zmiana daty tylko ponownie ocenia poprawność, bez zmiany kodu/snapshotu. Zw→inna usuwa podstawę; inna→zw rozwiązuje aktualną domyślność i snapshot; duplikat zachowuje podstawę. Waluty: PLN pierwsze, pozostałe ISO, tylko aktywne/FA(3)/sales-v4 dla nowych wyborów; historyczna zapisana wartość nadal widoczna. Nie rozwijać listy walut konfiguracją tenanta. Zachować dwuklik/ikonę szczegółów, siedem istniejących pól, Tab/fokus, pełną szerokość wierszy, układ dat, zapis/retry i ochronę nowych rewizji.

**Migracje/bezpieczeństwo/idempotencja:** addytywne tabele ustawień, brak automatycznego nadpisania preferencji istniejących użytkowników. Zapis pełnego ustawienia/reset przez kontrolę wersji, atomowo; powtórzenie stanu nie duplikuje rekordów. Preferencje nie są nowym systemem operacji biznesowych; zapisy faktur nadal przez wersjonowany OperationId z 5B. Writer ustawień ma aktualne prawa pod istniejącą bramką; konflikt konfiguracji z przypisaniem/approve rozstrzygany w transakcji według 5.1. Wyłączenie firmowe nie jest samo w sobie przyczyną odmowy approve istniejącej prawnie poprawnej pozycji.

**Testy:** jednostkowe pełnej macierzy hierarchii i trzech stanów, resetu, nowej stawki i kolejności; integracyjne API odmowy dla obcej firmy/użytkownika, brak prawa, cofnięcie prawa, brak CSRF, nieaktualny RowVersion, pełna lista dozwolonych ustawień. SQL unikalność, brak kaskad, dwa zapisy preferencji oraz konfiguracja vs przypisanie/approve/publikacja. React — wszystkie przejścia zw, brak wartości, niedostępny produkt, legacy, waluty i resolver; Playwright — rzeczywista widoczność/dostępność pól, obsługa klawiaturą, panele/reset, brak obejścia wyłączenia, edycja starej pozycji, długość zbiorcza, tenant switch, spóźnione odpowiedzi i zachowanie UX 4C.

**Odbiór:** A1–A3/B1 działają w rzeczywistym przepływie API/SQL/React, brak niejawnej podmiany stawek i brak wyboru przez kolejność, prawidłowe prawa i izolacja. **Regresja:** preferencje/uprawnienia, formularz, sesja/tenant, snapshoty i finanse. **Audyt:** kompletna macierz A1/A3, bezpieczeństwo endpointów, wyścigi konfiguracji, dostępność kontrolek i brak rozszerzenia etapów 6/9. **Ryzyka:** błędny fallback produktu, utożsamienie null z dziedziczeniem, utrata nowej edycji; ograniczenie przez rozłączne stany/intencje i E2E z opóźnionymi odpowiedziami.

### 5D. Kalkulatory, gotowość dokumentu i końcowa weryfikacja

**Zależności:** odebrane 5A–5C. **Zakres:** Domain/Application — integracja katalogu z kalkulatorem/konwersją/walidacją, macierzą okresów i kontrolą gotowości podstaw; Infrastructure/API — jeden spójny kontekst referencyjny dla preview/save/validate/approve bez I/O per pozycja; React/Worker — te same autorytatywne dane i reguły reprezentowalności. Nie tworzyć generatora XML, kwalifikatora wyjątków etapu 12, nowego algorytmu finansowego i obsługi innych minor units. W 5A–5C matematyczne listy możliwości pozostają kontrolowane; w 5D usuwa się rozbieżne źródła bieżących metadanych bez usuwania wymaganej historycznej interpretacji.

**Reprezentacja podstaw:** wspólna czysta projekcja: wybierz podstawy pozycji zw, normalizuj jak xsd:token (XML whitespace, nie dowolne Unicode whitespace), deduplikuj parę rodzaj/treść bez zmiany znaczenia, zachowaj deterministyczną kolejność pierwszego wystąpienia według ordinali pozycji. Łącz średnikiem (proponowany zapis separatora `; `, liczony do limitu). Pole wybierz A→B→C z rzeczywiście występujących rodzajów. Licz znaki jak walidator XSD, nie bajty i nie ślepo długość UTF-16. Oryginały pozycji zachowane. Waliduj brak/niekompletność, limit po złożeniu i znaki, nie tylko obecność dowolnej podstawy w dokumencie. Brak lub zbiorcze >256 nie blokuje Draft; gotowość KSeF wymaga kompletności i reprezentowalności. Bez skracania, P_19N lub DodatkowyOpis jako obejścia. Obecnych bramek zatwierdzania nie osłabiać pod pretekstem przyszłych wyjątków OutsideKsef.

**Walidacja VAT:** oddzielić znany kod i możliwość obliczenia od nowego wyboru firmy i prawnej poprawności w dacie. Wyłączenie przez firmę nie unieważnia starej pozycji; zmiana daty nie zmienia snapshotu, ale wymaga ponownej oceny według zweryfikowanej macierzy. Niejednoznaczność widoczna i do rozstrzygnięcia przed approve; nie proponować automatycznej kwalifikacji. Snapshot nie wyłącza aktualnej walidacji. Finansowe sales-v4/B2, VAT PLN i konwersje pozostają identyczne dla niezmienionych obsługiwanych wejść.

**Migracje/kompatybilność/bezpieczeństwo:** docelowo bez nowej migracji poza ewentualną wykrytą luką 5B/5C, którą należy jawnie rozliczyć przed audytem. Stare odczyty i zatwierdzenia bez przeliczania, replay z utrwalonego wyniku. Backend ignoruje jako źródło prawdy/odrzuca podmienione wyniki React, kwalifikacje i wartości stawki. Konflikt wersji katalogu lub rewizji edycji nie jest rozbieżnością matematyczną i ma odrębną diagnozę. Rejestr operacji i snapshot zatwierdzenia commitują atomowo z dokumentem.

**Testy:** jednostkowe macierzy dat i reprezentacji (A/B/C, powtórzenia, mieszane rodzaje, brak, częściowe pola, 255/256/257, XML whitespace, znaki spoza BMP, identyczny tekst różnego rodzaju); walidacja technicznej projekcji na lokalnym XSD w izolowanym harnessie testowym, bez implementacji generatora faktur. Integracyjne/SQL validate/approve/save/replay, zmiana źródła w każdym oknie, rollback/COMMIT rodzica, brak dodatkowego I/O per pozycja. React/Playwright — identyczne diagnozy i dostępność kontrolek, Draft z brakiem/zbyt długim zestawem, blokada gotowości, zachowane wartości i historia. Testy finansowe .NET/React obejmują zamrożone 375 wektorów i niezależne oczekiwania 4B-A/4B-C, cztery metody B2, mieszane ceny/stawki, konwersje i waluty; porównywać także kody/path issues, nie tylko kwoty. Nie naprawiać odłożonego 4C-REAUD-R01: jego znany wyjątek diagnostyczny pozostaje jawny, bez osłabiania pozostałych asercji.

**Odbiór:** kompletna macierz zgodności decyzji→kod→test, niezmienione finanse i historia, poprawna gotowość KSeF bez generatora, pełna regresja i niezależny audyt całego etapu po zamrożeniu kodu. **Audyt:** finanse i granice możliwości, wejście klienta, dane prawne, długości/XSD, tenanty, publikacja/cache, konfiguracje, migracje, replay, rzeczywiste transakcje i UX. **Ryzyka:** testy porównujące wyłącznie dwa jednakowo błędne kalkulatory, brak diagnoz, wyścigi; ograniczenie przez niezależne fixture, negatywne scenariusze i bariery SQL.

### 5.2. Strategia weryfikacji, migracji i formalnych odbiorów

| Obszar | Bramka i dowód |
|---|---|
| A1 | 5A: macierz kod/okres/data/źródło; 5C/5D: stary wybór, data i brak automatycznej podmiany |
| A2 | 5B/5C: pojedyncza podstawa, trzy stany, pochodzenie, zw→inna→zw i duplikat |
| A3 | 5C: wszystkie poziomy hierarchii, wyjątek produktu, własny/dziedziczony zestaw, reset, nowe wpisy |
| B1 | 5A/5D: aktywność ≠ FA(3) ≠ możliwości sales-v4, kolejność PLN/ISO, niezmienione skale |
| B2 | 5B: snapshot przy wyborze, legacy, brak refresh/backfill, migracja i stare replay |
| B3 | 5D, podgląd w 5C: deduplikacja, A/B/C, normalizacja/256, Draft i blokada gotowości |
| B4 | 5A–5D: manifest, publikacja/awaria/powtórzenie, konfiguracje i wieloinstancyjne wyścigi |

Każdy pakiet: celowane .NET (Domain/Application/API/SQL adekwatne do zakresu), React i Playwright dla zmienionych przepływów, TypeScript, build frontendu i rozwiązania, git diff --check; sprawdzenie zgodności modelu EF z migracjami, gdy zmieniony model. Testy SQL wyłącznie na izolowanych bazach, z istniejącymi opt-in/profilami MARS/RCSI dla zmienionych ścieżek C1/OPT1. Nie powtarzać pełnych kosztownych macierzy po zmianie wyłącznie dokumentacyjnej; nowe testy współbieżności mają mierzalną barierę, oczekiwany serialny wynik i timeout, nie same opóźnienia.

Migracje tworzy się dopiero po zleceniu implementacji odpowiedniego pakietu. Najpierw nowe struktury katalogu (5A), potem rozszerzenia dokumentów (5B) i konfiguracje (5C), w istniejącym łańcuchu. Przed wdrożeniem kopia i kontrola zgodności schematu oraz wersji aplikacji. Żadne domniemane dane historyczne, zmiana skali, usuwanie i automatyczny rollback kasujący nowe snapshoty nie są planowane. Błąd publikacji pozostawia poprzednie wydanie; naprawa danych kolejną kontrolowaną wersją. Zastosowanie migracji roboczej bazy wyłącznie po osobnej akceptacji, bez łączenia go z odbiorem kodu.

W 5D pełne cztery standardowe zestawy: .NET, GUS offline, React, Playwright, plus TypeScript, oba buildy i diff --check. Bez live GUS/KSeF; bez automatycznego skip WPF. Raport osobno wszystkie/zaliczone/błędy/pominięte, czasy, środowisko i przyrost przypadków względem **5745 wszystkich / 5739 zaliczonych**, nie względem fikcyjnego 5745/5745. Dokładnie sześć zaakceptowanych przypadków schowka WPF ma dotychczasowy wyjątek, nie ogólną zgodę na nowe regresje lub ich ukrycie. Przy nawrocie rozróżnić te same testy/ten sam błąd od nowych ustaleń. Nie ustanawiać baseline bez formalnej decyzji właściciela.

Po każdym pakiecie: raport zmian/testów/ograniczeń → niezależny audyt odpowiedniego zakresu → poprawki i celowana weryfikacja → decyzja właściciela o odbiorze. Na końcu 5D audyt integracyjny całego etapu i formalny odbiór. Odbiór UX wymaga właściciela; automatyczne E2E nie zastępują tej decyzji. Commit/push tylko po osobnym zleceniu, nie jako automatyczny skutek zaliczenia testów. W aktualnym zadaniu nie uruchamia się audytu ani regresji.

### 5.3. Ryzyka, kwestie do potwierdzenia i punkt wznowienia

Nie wykryto sprzeczności wymagającej ponownego wyboru A1–B4. Nierozstrzygnięte merytorycznie szczegóły prawa nie stają się decyzjami programisty: pełna macierz okresów i dat musi zostać udowodniona w 5A przed publikacją. Rzeczywista niejednoznaczność lub brak źródeł zostaną zgłoszone z ograniczeniem zależnego zakresu. Nie deklarujemy dziś gotowej macierzy ani certyfikacji podatkowej.

Największe ryzyka techniczne: podrobienie snapshotu przez klienta (resolver i porównanie ze stanem serwera), odświeżenie starego dokumentu (jawne intencje), zerwanie hash/replay (nowa wersja i fixture), TOCTOU katalogu/konfiguracji (transakcyjna ochrona do COMMIT), błędne dziedziczenie produktu (osobny wynik wymagający wyboru), utrata semantyki wielu podstaw faktury (oryginały pozycji i czysta projekcja), mylenie aktywności z obsługą waluty (trzy odrębne kontrole). Granice przyszłych etapów i otwarte Low nie są rozszerzane.

**Rekomendowany pierwszy pakiet: 5A**, od weryfikacji źródeł i macierzy danych oraz projektu istniejącej lokalnej persystencji/publikacji. Dokładny punkt wznowienia po tym zadaniu: **akceptacja proponowanego planu 5A–5D przez właściciela, następnie osobne zlecenie implementacji 5A**. Decyzje A1–B4 są zaakceptowane; plan techniczny i implementacja nie są jeszcze odebrane. Nie rozpoczynać 5A ani etapów 6+ w ramach aktualizacji dokumentacji.

## 5A — historia pierwszej realizacji, przed akceptacją L1–L3 (2026-12-12)

Właściciel następnie formalnie zaakceptował powyższy plan 5A–5D i zlecił implementację wyłącznie 5A. Wskazania oczekiwania na akceptację i nierozpoczętego 5A w historycznej części planistycznej powyżej nie są aktualnym punktem wznowienia. Decyzje A1–B4 bez zmian. **Pakiet 5A nieukończony, nieodebrany; brak gotowości do końcowego audytu całego zakresu**, ponieważ pełna zweryfikowana macierz prawna jest niespełnioną bramką. Szczegółowy raport, macierze, źródła, instrukcja narzędzia i tabela kryteriów: [ReferenceData5A.md](ReferenceData5A.md).

Zaimplementowano typowany pakiet z walidacją i kanonicznym hashem, globalne wersjonowane tabele VAT/podstaw/walut, manifest i wskaźnik publikacji, lokalny publikator bez rejestracji DI/HTTP, atomowość/idempotencję/rollback, kontrolę sekwencji i spójny odczyt pod transakcyjnym applock. Opublikowane wpisy chronią triggery przed zmianą/usunięciem; Down migracji odmawia usunięcia historii. GET /api/reference-data ma członkostwo i SalesInvoices.Read przed/po odczycie, brak katalogu 503, odmowa prawa 403. React: wyłącznie klient i typy, bez podłączenia do formularza. Zmiana firmowej konfiguracji i zapis/approve faktury nie zostały wpięte do nowej blokady: to pozostaje 5B–5D, których nie rozpoczęto.

Migracja addytywna **20261212100132_AddCentralReferenceCatalog**, zgodny model EF, bez zmian tabel/skali/kwot faktur. Na izolowanym LocalDB sprawdzono przejście poprzedniej migracji, zachowanie starego dokumentu/RowVersion, brak automatycznego seeda, odmowę destrukcyjnego Down, niezmienność i rollback. Nie stosowano migracji roboczej bazy. Zaktualizowano istniejący test dokładnej listy migracji/tabel o pięć tabel i jeden pusty head; nie usunięto kontroli dokładności list.

Roboczy pakiet: **23 wpisy VAT / 14 kodów, 7 podstaw rodzaju A, 307 kodów walut (178 aktywnych, 129 wyłącznie historycznych), 9 reguł dat**. ISO bieżące/historyczne i słownictwo FA(3) potwierdzono z oficjalnych XML/XSD; 135 dotychczasowych możliwości sales-v4 bez zmian. Nieznane symbole, początki okresów i historyczne minor units nie są zgadywane. Odczytane ustawowe ramy stawek i reguły dat nie stanowią pełnej weryfikacji wszystkich czasowych preferencji/przepisów przejściowych/historii podstaw. Manifest **LegalMatrixVerified=false**, publikator odmawia przed SQL (`LegalMatrixNotVerified`). Testy mechaniki SQL/API używają oznaczonego syntetycznego wydania testowego; nie zatwierdzają danych produkcyjnych.

Końcowa weryfikacja powiązanego zakresu (nie pełna regresja projektu):

| Zestaw | Wszystkie | Zaliczone | Błędy | Pominięte | Czas |
|---|---:|---:|---:|---:|---|
| .NET: Domain/Application/Infrastructure, 5A, odpowiednie API 4C, waluty/FA(3), migracje | 3355 | 3355 | 0 | 0 | ok. 40 s testów, 43 s według Times TRX |
| React, pełny Vitest | 791 | 791 | 0 | 0 | 2,16 s |
| Playwright: sales-form.spec.ts | 105 | 105 | 0 | 0 | 4,7 min |
| Razem rozłączne końcowe zestawy | 4251 | 4251 | 0 | 0 | Nie jest nowym baseline |

45 nowych przypadków .NET jest zawartych w 3355, 7 nowych React w 791. Odrębnych celowanych powtórzeń nie dolicza się do powyższej sumy. Dodatkowe końcowe API 1/1 sprawdza rozszerzone asercje 503 przed publikacją i anonimowe 401, w tym samym istniejącym przypadku 5A, bez powiększenia liczby przypadków. Testy Playwright używają kontrolowanego API; API/SQL weryfikowano osobno na izolowanym LocalDB. Nie ma nowego UI 5A, więc nie dodawano sztucznych E2E.

Przebiegi pośrednie zachowano w `%TEMP%/xksef-5a-20261212/`: sandboxowe .NET 32/41 i 32/42 (9/10 błędów startu LocalDB), Vitest 0 uruchomionych i błąd spawn EPERM; ponowienie z uprawnieniami .NET 41/42 wykryło rzeczywisty błąd mapowania odmowy prawa (500 zamiast 403), poprawiony i potwierdzony 42/42. Szersze .NET 3353/3354 wykryło nieaktualną dokładną listę migracji/modelu; po aktualizacji 3354/3354. Zaostrzenie kluczy ujawniło błąd generatora (wielkie litery w ID), przebieg 3311/3355; poprawiono generator identyfikatorów, zachowując właściwe kody VAT, a końcowo 3355/3355. Każdy przebieg .NET miał 0 pominiętych; błędów nie ukryto przez skip ani zmianę wymaganych asercji. Wszystkie rzeczywiste wykryte błędy implementacyjne zostały poprawione; niespełniona bramka prawna pozostaje jawna.

TypeScript i build frontendu poprawne; build rozwiązania poprawny; kontrola EF `has-pending-model-changes`: brak różnic; git diff --check poprawne. Znane ostrzeżenia: NU1510, CS8765/CS8602 w niezmienionych plikach przy przebudowie, xUnit2031 w manualnych GUS, duży chunk Vite i eksperymentalny strip-types Node. Diagnostyczny skan sekretów frontendu: 3 pliki / 0 ustaleń. Nie uruchamiano pełnego .NET/WPF, odrębnego GUS offline ani pełnego Playwright; brak zmian tych obszarów nie uzasadniał wyjścia poza regresję 5A. Wyjątku WPF nie użyto do pomijania testów. Baseline 5739/5745 pozostaje bez zmian.

HEAD pozostaje `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`, master. Zmiany niezacommitowane i niezastage'owane, bez usunięć i bez push. Następny punkt: **uzupełnienie obowiązkowej pełnej macierzy prawnej w 5A i przegląd raportu**, bez oznaczania pakietu jako kompletnego, bez odblokowania roboczych danych samą zmianą flagi i bez rozpoczynania 5B–5D. Niezależnego audytu nie zlecano ani nie wykonywano.

Końcowy przegląd wszystkich plików nieśledzonych wykazał konieczność zachowania oryginalnych bajtów oficjalnych XML/XSD. Wąskie reguły `.gitattributes` wyłączają normalizację źródeł; oryginalne końcowe tabulatory ISO List Three mają udokumentowany wyjątek whitespace tylko dla tego pliku. Dla wszystkich czterech źródeł porównano wynik filtra Git przy `core.autocrlf=true/false` z surowymi bajtami — identyczny. Ponowienie generatora offline dało ten sam pakiet, a narzędzie verify z DLL zwróciło oczekiwane 2 (`LegalMatrixVerified=False`), bez SQL. Dodatkowe 32/32 testów Domain katalogu (0 błędów/pominięć, 266 ms) potwierdziło źródła i strukturę; powtórzenie nie zwiększa sumy 4251. Komunikat test SDK o braku VSTEST_ARTIFACTS_DIRECTORY wskazał użycie prywatnego katalogu tymczasowego, bez wpływu na wynik.

Stan końcowy: **11 zmodyfikowanych, 24 nieśledzone pliki, 0 staged, 0 usunięć**, HEAD/lokalny origin/master bez zmian. Zachowano cztery wcześniejsze dokumenty i ich decyzje. Najważniejsze grupy zmian: `.gitattributes`; dokumenty AGENTS/specyfikacja/plan/kontekst i nowy ReferenceData5A; Domain/ReferenceData; Application/ReferenceData; Contracts/ReferenceData i kontroler API; Infrastructure/ReferenceData z pakietem, DI i migracją/snapshotem; DevelopmentTools z poleceniem; generator offline i zamrożone oficjalne źródła; trzy nowe pliki testów .NET, aktualizacja dokładnej listy schematu/testowego csproj, klient React i jego testy. Brak plików tymczasowych/logów w tym zakresie; prosty skan nowych plików tekstowych nie wykazał kluczy prywatnych ani literalnych sekretów. `git diff --check` i dodatkowa kontrola każdego nieśledzonego pliku poprawne zgodnie z opisanym wyjątkiem oryginalnego ISO.

## 5A — realizacja zaakceptowanych L1–L3 (2026-12-12)

Wejście zgodne ze zleceniem: master, HEAD/lokalny origin/master 4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d, 11 M/24 N, 0 staged, brak usunięć. Zachowano wcześniejszą implementację, dokumentację i decyzje. Baseline 5739/5745 bez zmian, historyczna celowana regresja 4251/4251 zachowana w poprzednim rozdziale.

Wszystkie 5A-L1 (wariant C), L2 i L3 formalnie zaakceptowane. Wiążący zapis w §29 specyfikacji. Bieżące uzupełnienie realizuje wyłącznie 5A: granice okresów, cztery wyniki, macierz i 33 rozliczenia, oficjalne źródła i wpływy, powiązanie dowodów z wydaniem, testy. Zakończono weryfikację w zaakceptowanym zakresie; szczegóły wszystkich 33 rozliczeń, 33 źródeł i kryteriów w ReferenceData5A.md. Nie jest to odbiór właściciela ani niezależny audyt.

Zaakceptowana granica 2026 nie usuwa dawnych danych i nie ustanawia nowych dat prawnych. Procedury L2 wyłączone z implementacji pozostają jawnie poza zakresem. Zwykłe 23/8/5 nie wymagają dodatkowego potwierdzenia wyłącznie z powodu braku CN/PKWiU. Brak wiedzy o obowiązkowej regule nie może być zamieniony na decyzję użytkownika.

**Końcowa weryfikacja 5A po L1–L3:** .NET 3448/3448 (43,36 s TRX), React 795/795 (2,20 s), Playwright formularza 105/105 (4,2 min, --trace=off z powodu ENOSPC), razem **4348/4348**, 0 błędów/pominięć w końcowych zestawach. To poprzedni zakres 4251 powiększony o 97 przypadków, nie pełna regresja ani nowy baseline. Build rozwiązania/frontendu, TypeScript, EF bez różnic, odtwarzalność pakietu i diff --check poprawne. Raport zachowuje pośrednie 3447/3448 (stare potwierdzenie, poprawione jawne źródło plikowe narzędzia), 3417/3448 (31 błędów CREATE DATABASE/OS112) i dwa 104/105 Playwright (ENOSPC zapisu trace). Po rozdzieleniu zestawów .NET i wyłączeniu wyłącznie nagrywania trace cały uzgodniony zakres przeszedł bez zmian asercji.

21 rozliczeń rozwiązanych, 8 częściowo w zakresie L1, 4 poza L2/L3, 0 nadal blokujących. Dane: 23 wpisy VAT/14 kodów, 7 podstaw A, 307 walut (178 aktywnych/129 historycznych), 9 opisowych reguł dat i 32 reguły macierzy. 57 literalnych przypadków utrwalonych niezależnie od generatora. Schema 2, central-2026-12-12-l1-l3, sequence 1. Granice Known/Open/Unknown/NotUniversal, LegalRateValue odróżnia techniczne zero; wersja opisu podstawy nie jest początkiem przepisu.

LegalMatrixVerified=True z dowodami związanymi z wersją, zakresem, źródłami, datą i hashami treści/macierz/pokrycie/fixture. LegalMatrixNotVerified oraz LegalVerificationStale zachowane; rzeczywiste wydanie opublikowane tylko w izolowanym teście, 14/14 SQL. Robocza baza bez migracji i publikacji. Bez nowej migracji względem pierwszej realizacji 5A, algorytmy i formularz bez zmian.

**5A zaimplementowany i zweryfikowany, gotowy do niezależnego audytu, nieodebrany formalnie.** Kryteria implementacyjne spełnione w L1–L3; audyt i odbiór wymagają dalszych decyzji. Nie deklarujemy konsultacji podatkowej ani rzeczywistej walidacji KSeF. Stan końcowy: master/HEAD/lokalny origin/master 4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d, 11 M/59 N, 0 staged, brak usunięć, bez commita/push; wszystkie wejściowe zmiany zachowane. Następny krok: przegląd raportu i decyzja właściciela o zleceniu audytu 5A; bez rozpoczynania 5B–5D.


## Obowiązująca decyzja właściciela — 2026-12-13

xKsef jest programem do wystawiania i obsługi faktur, nie systemem interpretacji prawa podatkowego. Użytkownik samodzielnie wybiera VAT i odpowiada za decyzje podatkowe. W całym projekcie, także w przyszłych etapach, aplikacja nie analizuje przepisów i nie wykorzystuje ich do ograniczania wyborów, blokowania dokumentów, ostrzegania, wymuszania potwierdzeń ani zmiany danych. Nadal obowiązują techniczna poprawność danych i obliczeń, obsługiwany format FA(3), rzeczywiste możliwości funkcji i autoryzacja. Ograniczeń technicznych nie przedstawiamy jako oceny podatkowej.

Właściciel zaakceptował w całości punkty 1–10 planu uproszczenia 5A i zlecił implementację. Dotychczasowy wymóg naprawy R01–R08 przez rozwijanie macierzy prawnej anulowany. Nie obowiązuje macierz od 1.01.2026 ani jakiegokolwiek innego okresu. Wszystkie 14 kodów VAT, także 22/7/3/oo, jest dostępnych w katalogu niezależnie od dat; konfiguracja firmy jest preferencją użytkową.

| Decyzja | Obowiązujący zakres | Zastąpione założenia |
|---|---|---|
| A1 | Centralny VAT, dostępność firmy, zachowanie starego wyboru | Prawne okresy, ostrzeżenia, rozstrzygnięcia i blokady datowe |
| A2 | Jedna opcjonalna podstawa, rodzaj/treść, słownik lub tekst własny, trzy stany domyślności | Badanie prawnego okresu i uprawnienia podatnika |
| A3 | Hierarchia, kolejność i reset, bez niejawnej podmiany | Dostępność wynikająca z interpretacji prawa |
| B1 | ISO, minor units, historia, FA(3), możliwości sales-v4, dotychczasowe skale | Bez zmian |
| B2 | Snapshoty, wersje, pochodzenie, brak refresh/backfill, zgodność replay | Prawna rewalidacja snapshotów i okresy VAT |
| B3 | Techniczna projekcja A/B/C, normalizacja i limit, Draft bez pełnej podstawy | Ocena prawa do zwolnienia i kwalifikacja wyjątków podatkowych |
| B4 | Wersjonowanie, atomowość, idempotencja, integralność, historia i autoryzacja | Prawne potwierdzenia publikacji i aktywacja VAT według dat |
| L1–L3 | Zapis historyczny | Cała macierz, zakres prawny, interpreter i cztery wyniki wycofane |

W B3 zachowano wcześniejszy techniczny kontrakt reprezentacji obsługiwanego FA(3), bez skracania lub obchodzenia limitów. Nie dodaje się kwalifikatora prawnych wyjątków. Zmiana dotyczy także późniejszych etapów produktów, XML i wystawiania: silnika prawnego nie przenosi się do innego pakietu ani nie pozostawia pod wyłączoną flagą. Techniczne wymagania dokumentów pozostają.

| Pakiet | Aktualny zakres |
|---|---|
| 5A | Katalogi techniczne VAT/podstaw/walut, struktura, ISO/XSD, wersje, publikacja, niezmienność, autoryzowany odczyt i klient |
| 5B | Snapshoty i serwerowy resolver wyboru, pochodzenie, persystencja/replay; bez oceny podatkowej |
| 5C | Dostępność firmy, hierarchia wartości domyślnych, kolejność użytkownika, reset, uprawnienia i React; bez datowego filtrowania VAT |
| 5D | Integracja z kalkulatorami, techniczna gotowość i projekcja FA(3), zgodność .NET/React, regresja i odbiór etapu |

5B–5D pozostają nierozpoczęte. Algorytmy i skale bez zmian. R01/R02/R06/R07/R08 realizowane przez usunięcie funkcjonalności; R03 przez ochronę INSERT/UPDATE/DELETE; R04 przez poprawny kontrakt odmowy; R05 przez walidację uproszczonego DTO. Żadne ustalenie nie jest formalnie zamknięte przed ponownym audytem.
## Etap 5 — zintegrowana konfiguracja VAT (2026-12-13)

Na nowe zlecenie właściciela wykonano pełny użytkowy przepływ ustawień firmy/użytkownika i integracji formularza; wcześniejszy podział 5A–5D pozostaje wewnętrzny. Ekran VAT/Ustawienia VAT: `/app/settings/vat`. Zrealizowano trwałe ustawienia, kolejność i domyślność, dziedziczenie/reset, centralne katalogi, serwerowe snapshoty i zachowanie historii. Nie implementowano produktów ani mechanizmów interpretacji prawa.

Do lokalnej roboczej xKsef po zweryfikowanej kopii zastosowano nową migrację `20261213100000_AddVatPreferencesAndReferenceSnapshots` (23 zgodne migracje) i opublikowano `central-technical-2026-12-13` (14 VAT, 7 podstaw, 307 walut). Danych biznesowych i dwóch zastosowanych migracji 5A nie zmieniano. Gotowy stan nie wymaga od właściciela SQL, EF ani publikacji.

Celowane .NET 176/176, React 73/73, rzeczywiste Playwright React–API–SQL 4/4 i wcześniejsze szczegóły pozycji 17/17. TypeScript/build poprawne. Szczegóły, rozliczenie R01–R08, manifest, wyniki i instrukcja ręcznej weryfikacji w [VatConfigurationStage5.md](VatConfigurationStage5.md).

Etap 5 nie jest formalnie odebrany; pełna regresja i niezależny audyt nadal wymagane. Baseline 5739/5745 bez zmian. Bez WPF, rabatu globalnego, live KSeF/GUS, commita/push i następnych pakietów.

## Akceptacja funkcjonalna i UX etapu 5 — 2026-12-13

Właściciel zaakceptował funkcjonalność i interfejs etapu 5, z jedną korektą nawigacji. Zrealizowano koło zębate **Ustawienia** z tooltipem, rozwijające listę kategorii; obecnie **VAT** kieruje do `/app/settings/vat`. Osobna pozycja VAT/Ustawienia VAT z menu głównego została usunięta. Zachowano uprawnienia, natywną obsługę klawiatury i dostępność; listę kategorii można prosto rozszerzyć.

Raport pełnej regresji i dokładne rozliczenie testów: [Stage5Regression20261213.md](Stage5Regression20261213.md). Niezależnego audytu nie wykonano — zostanie zlecony osobno po wynikach. To akceptacja funkcjonalna i UX, bez formalnego zamknięcia etapu 5 ani rozpoczęcia etapu 6. Baseline 5739/5745 oraz wcześniej zaakceptowane ograniczenie sześciu testów WPF związanych ze schowkiem pozostają punktem odniesienia; pełna regresja nadal obejmuje WPF. Bez commita/push.

Pełna regresja: .NET **4757/4763**, GUS offline **13/13**, React **813/813**, Playwright **276/276 + 4/4** (rzeczywiste React–API–SQL). Razem **5863/5869**, przyrost **+124** względem formalnego baseline **5739/5745**, który pozostaje bez zmian. Sześć niepowodzeń to dokładnie zaakceptowane przypadki schowka WPF; pozostałe **243/243** testów WPF przeszły. Brak pominiętych testów i nowych niepowodzeń poza tym ograniczeniem. Model EF zgodny, **23/23** migracje bez różnic, kompilacja .NET/TypeScript/Vite i `git diff --check` poprawne. [Pełny raport, zmienione pliki i inwentarz testów](Stage5Regression20261213.md). Własne API testowe i syntetyczna baza zostały posprzątane; istniejący preview 4173 pozostawiono bez zmian.

## Decyzja właściciela 2026-12-13 — zakończenie rozwoju WPF

Rozwój klienta WPF został definitywnie zakończony. React jest docelowym klientem. Nie rozwijamy, nie naprawiamy ani nie dostosowujemy WPF; jego kod i testy pozostają w repozytorium. Nierozwiązane problemy schowka oraz fokusu z audytu są pozostawione poza dalszym zakresem decyzją właściciela, nie zostały naprawione. Testy specyficzne dla WPF nie są obowiązkową częścią dalszej regresji i nie warunkują odbioru. Obowiązkowe pozostają wszystkie testy współdzielone Domain/Application/Infrastructure/API/SQL/bezpieczeństwa, także historycznie używane przez WPF. Wyłączenie dotyczy dokładnie namespace `xKsef.Tests.Wpf.` (249 przypadków w dotychczasowym zestawie), a nie całego projektu testowego ani jego targetu Windows.

Trwa jeden pakiet naprawczy S5-AUD-01–04, bez reaudytu i formalnego odbioru, bez etapu 6. Migracje i historyczne dokumenty nie są modyfikowane. Raport pakietu: docs/Stage5AuditFixes20261213.md.

## Pakiet poprawek audytu etapu 5 — zakończenie implementacji

S5-AUD-01–04 oraz R05 poprawione implementacyjnie. Pełna regresja poza definitywnie wycofanym WPF: .NET 4525/4525, GUS offline 13/13, React 835/835, Playwright 286/286 + 4/4 rzeczywiste API/SQL; **5663/5663**, 0 błędów/pominięć. +43 nowe przypadki względem 5620/5620 przed pakietem bez WPF. 249 testów WPF zachowano, lecz wyłączono z dalszej obowiązkowej regresji decyzją właściciela; nierozwiązane problemy nie są naprawione. Historyczny baseline 5739/5745 ma porównywalny odpowiednik 5496/5496 bez WPF. Bez migracji/backfill/danych roboczych, zmiany algorytmów, reaudytu, commita/push i etapu 6. Gotowe do niezależnego reaudytu, bez formalnego odbioru. Szczegóły: Stage5AuditFixes20261213.md.

## Drugi pakiet poprawek po reaudycie etapu 5 — 2026-12-13

S5-REAUD-01 i S5-REAUD-02 poprawione implementacyjnie: historyczna preferencja po zmianie/usunięciu ID zachowuje treść i pochodzenie, nowe nieznane ID są odrzucane; walidacja DTO wymaga rzeczywistych typów enumów i pochodzenia form-options. Pełna regresja bez WPF: .NET 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 + 4/4 API/SQL, razem **5760/5760** (+97 względem 5663/5663), 0 błędów/pominięć. Nowe: 14 .NET, 73 React, 10 Playwright; 0 zmodyfikowanych istniejących i 0 usuniętych testów. Zgodny model EF, 23/23 migracje, build .NET/TypeScript i git diff --check poprawne. 249 testów WPF zachowano poza obowiązkowym zakresem; ich nierozwiązanych problemów nie uznano za naprawione. Bez migracji/backfill/danych roboczych, live KSeF/GUS, zmian algorytmów, commita/push. Bez niezależnego reaudytu w tej sesji i bez formalnego odbioru etapu 5; etap 6 nierozpoczęty. Raport: [Stage5ReauditFixes20261213.md](Stage5ReauditFixes20261213.md).

## Formalny odbiór etapu 5 — decyzja właściciela 2026-12-13

Właściciel formalnie zaakceptował i zamknął cały etap 5 (5A–5D), wszystkie poprawki audytowe i poprawki reaudytów, na podstawie pozytywnego Stage5FinalReaudit20261213.md oraz regresji 5760/5760. R01/R02/R06/R07/R08 zamknięte przez wycofanie zakresu interpretacyjnego; R03/R04/R05, S5-AUD-01–04 oraz S5-REAUD-01/02 zamknięte po potwierdzonych poprawkach. Końcowy reaudyt przyjęty. Wcześniejsze rekomendacje „do poprawek” i „nieodebrany” pozostają historią, zastąpioną tą decyzją; ich dowody i ograniczenia nie są usuwane.

Nowy formalny baseline: **5760/5760**, .NET bez WPF 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 oraz 4/4 rzeczywiste API/SQL. 0 błędów/pominięć. Poprzedni formalny 5739/5745 zawierał 249 WPF (243 zaliczone, 6 niezaliczonych); jego porównywalny zakres bez WPF to 5496/5496. Przyrost **+264**: .NET +109, React +124, Playwright +31, GUS 0. Wyłączenie WPF nie jest naprawą ani dodatkowym zaliczeniem; zachowano jego kod/testy i nierozwiązane problemy.

Stan wdrożony lokalnie: **23 zgodne zastosowane migracje**, opublikowany **central-technical-2026-12-13**, sequence 2, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**. Odbiór nie wykonuje nowych operacji bazy ani migracji. Użytkownik odpowiada za wybór VAT; brak interpretera prawa pozostaje ostateczną zasadą projektu. Zabezpieczenia techniczne FA(3), autoryzacja i algorytmy finansowe bez zmian.

4B-B pozostaje Deferred; OPT1-AUD-R01 oraz 4C-REAUD-R01 pozostają otwarte, nieblokujące, w dotychczasowych warunkach wznowienia. Zachowano późniejsze przypisanie kursów, rat, autosave/lease, rozbudowy formularza i wystawiania; bez rozszerzenia odbioru. Ograniczenia reaudytu (w tym brak trace/screenshot pierwszego timeoutu, celowany zakres i współdzielony fixture) pozostają opisane w Stage5FinalReaudit20261213.md.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z istniejącym planem; potem plan i wymagane decyzje przed implementacją. Etap 6 pozostaje nierozpoczęty. W tej sesji odbioru nie powtarza się regresji/audytu i nie wykonuje jego analizy. Szczegółowy rejestr odbioru: Stage5Acceptance20261213.md.