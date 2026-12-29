# Formalna akceptacja planu etapu 7 i zamknięcie pakietu 7.0

Data decyzji właściciela: **2026-12-29**.

**Właściciel formalnie akceptuje analizę etapu 7, plan implementacji 7.0–7J i kontrakty techniczne oraz zamyka pakiet 7.0. Potwierdza wszystkie 18 decyzji D01–D10/U01–U07/GUS-01 i formalnie zamyka S7-PLAN-AUD-R01–R03 wyłącznie w zakresie dokumentacyjnym.** Podstawą jest pozytywny [niezależny reaudyt](Stage7IndependentPlanReaudit20261229.md).

**Cały etap 7 nie jest formalnie zaakceptowany. Implementacja pozostaje nierozpoczęta. Kolejny pakiet: 7A, wyłącznie po odrębnym poleceniu właściciela.** Akceptacja projektu technicznego nie potwierdza poprawności przyszłego kodu, zaliczenia przyszłych testów ani gotowości do wdrożenia.

## 1. Podstawa i stan repozytorium

Referencyjny commit: **`60bc44f125b059121e09c78606b840e013ef1853`**. Przed odbiorem HEAD, lokalny master, lokalny origin/master i rzeczywisty zdalny `refs/heads/master` odczytany przez `git ls-remote` wskazywały tę samą referencję. Nie stwierdzono nieoczekiwanej rozbieżności lokalnego i zdalnego repozytorium.

Na wejściu: osiem nieśledzonych dokumentów wymienionych poniżej, brak zmian śledzonych i pusty staging. Kod, testy, konfiguracja aplikacji i migracje odpowiadały referencji. Właściciel jawnie zlecił jeden commit dokumentacji i standardowy push do origin/master, bez force. Kontrola odczytu zdalnego jest kontrolą Git, bez dostępu do bazy roboczej lub usług KSeF/GUS.

## 2. Osiem dokumentów i ich integralność

Przed akceptacją ponownie odczytano wszystkie osiem plików. Siedem materiałów wejściowych reaudytu ma dokładnie sumy zapisane w jego §2.1; sam raport reaudytu ma sumę utrwaloną przy jego sporządzeniu w poprzedniej sesji. Zgodność: **8/8**. Są to dokładnie lokalne wersje będące podstawą pozytywnego reaudytu i jego wynik, bez redakcji po reaudycie.

| Dokument | SHA-256 zaakceptowanych bajtów lokalnego pliku |
|---|---|
| [Analiza pierwotna](Stage7SalesInvoiceFormAnalysis.md) | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| [Przegląd analizy](Stage7SalesInvoiceFormAnalysisReview20261228.md) | `88E9347FBA637EE1C7307C1FA24E45C083F09E7BD07BF39E1F945B1282B0C255` |
| [Aktualna analiza](Stage7SalesInvoiceFormAnalysisUpdated.md) | `E38B8C2695C72C5E3AE95CC523B7253A87C1333AC31AD9ADEF428C211A5407E6` |
| [Plan implementacji](Stage7SalesInvoiceFormImplementationPlan.md) | `55EC7A12CB8F9AE4F501B9D6180158670F789FDF3F5C3EC73B10722303379B61` |
| [Kontrakty 7.0](Stage7ContractDecisions20261229.md) | `7CEED3A6F7E31B289EE98B339ACC409C26EEB0A196073134AA5B76FCA60072E9` |
| [Niezależny audyt](Stage7IndependentPlanAudit20261229.md) | `D20C8B3E08B3728790F0D01F3BC0D354A171A44698ED11B886E654B573B8CA95` |
| [Raport poprawek](Stage7PlanRemediation20261229.md) | `57A0F0B6BAF5CCF4F852AEB5A23946FB56C7839F5892EE6658980D8D9EFEF265` |
| [Niezależny reaudyt](Stage7IndependentPlanReaudit20261229.md) | `33BB197B0D1D2A94D50F73F5AE940AC65DB7FF68C1B80B8699F2F0429C5B020C` |

Nie zmieniono żadnego z tych ośmiu dokumentów, w tym zapisów „plan niezaakceptowany” w ich historycznym stanie przekazania. Niniejsza późniejsza decyzja zastępuje tamten status wyłącznie w zakresie formalnej akceptacji planu/7.0 i dokumentacyjnego zamknięcia ustaleń. Nie przepisuje wcześniejszych wyników i ograniczeń.

Standardowa kontrola `git diff --cached --check` wskazuje dwie odziedziczone puste linie końcowe: analiza pierwotna (wiersz 501) i raport reaudytu (wiersz 374). Zachowano je, aby nie zmieniać zaakceptowanych bajtów i sum. Pozostałe kontrole whitespace wykonano z wyłączeniem wyłącznie `blank-at-eof`, bez zmiany konfiguracji repozytorium; nie stwierdzono innych problemów.

Repozytorium stosuje `text=auto` i lokalnie core.autocrlf=true. Część plików ma lokalne CRLF, część LF. Powyższe sumy identyfikują niezmienione bajty lokalne; Git standardowo przechowuje znormalizowane końce linii LF. Przy staging sprawdza się treść każdego bloba względem zaakceptowanego pliku po wyłącznie tej normalizacji. Konwersja końców linii przez Git nie jest zmianą merytoryczną ani redakcją raportów; suma pliku po checkout może zależeć od ustawień końców linii. Nie zmieniano konfiguracji Git lub .gitattributes.

## 3. Rejestr 18 potwierdzonych decyzji

| Decyzja | Wariant i wiążący zakres |
|---|---|
| D01 | A+A1+L1: wersjonowany profil sprzedawcy per tenant, NIP z TaxEntity read-only, osobne delegowane prawo, stare snapshoty bez rebind |
| D02 | C: zamknięte rozszerzenie formularza F01–F12, strony/daty/tożsamość/walidacja/status, kod 8 Inna, akcyza w granicach U01/U02 |
| D03 | B: aktualne źródło, diff, jawne maski, wersje i kontrola intencji; brak automatycznego refresh/rebase |
| D04 | B: pełny prefill istniejącego dialogu, trwałe idempotentne create, osobny link i zapis faktury, LinkCreated bez podmiany Party |
| D05 | A: sześć trybów dat, 36 przejść, atomowa utrata tylko po zgodzie, cancel i self no-op, bez czyszczenia historii |
| D06 | B: walidacja bieżącego niezapisanego payloadu wspólnymi regułami, rewizja i cele, zero biznesowego DML |
| D07 | B: 0/1/wiele identyfikatorów, jawny wybór alternatywy, 16 par, osobny kraj Other, bez doboru VAT |
| D08 | B: ruch góra/dół/klawiatura, stałe GUID, Ordinal i trwały reopen, zachowane źródła i finanse |
| D09 | A: dwa sposoby zamykania i wiele paneli pozostają; bez ponownego otwierania 4C |
| D10 | B: status i replay create, frozen input, odrębne konflikty; unknown PUT z trzema buforami, bez auto-PUT/merge |
| U01 | A: opcjonalny ExactDecimal ExciseAmount, null i zero różne, zawarta w cenie bez drugiego doliczenia; ExciseRefund editor w 10 |
| U02 | A: waluta faktury; jedna istniejąca zgoda waluty czyści wszystkie nie-null kwoty, także 0; cancel/GET/zwykły zapis zachowują dane |
| U03 | B: pełne C01–C06 we wszystkich warstwach i mapowaniach; presence/legacy, token agregatu, bez automatycznej synchronizacji |
| U04 | A: ograniczone wspólne jądro, typowane adaptery i osobny rejestr kontrahenta, zachowane v1–v4/storage/klucze/wyniki; szczególny audyt 7B |
| U05 | A+A: SellerProfile.Manage niezależne od Read; status/replay kontrahenta tylko inicjator z aktualnymi prawami; polityka faktur bez tej zmiany |
| U06 | A: ścisła kontrola nowych źródeł, ochrona historii, bez fake provenance/backfill/bypass; zgodny rollout bez starych writerów |
| U07 | A: inny ContractorId to pełny nowy Buyer bez dziedziczenia, rzeczywista strata wymaga zgody; ten sam→D03, link/detach bez utraty wartości |
| GUS-01 | A + UX: pusty Fill, ten sam NIP domyślnie Update, inny tylko Replace, ambiguous jawny cel bez sprzecznej aktualizacji; preserve poza-GUS/link w Update, pełna wymiana/odłączenie w Replace, diff/zgoda/cancel, bez auto-CRUD i kwalifikacji podatkowych |

Potwierdzono **18/18**. Szczegółowe limity, klasyfikacja tożsamości GUS, pola/presence i zachowanie źródeł pozostają w zaakceptowanych kontraktach; powyższy rejestr nie zastępuje ich skróconymi nowymi regułami.

## 4. Kompletność kryteriów i pakietów

Potwierdzono **20/20 odrębnych kryteriów K7-01–K7-20** w §7 planu i ich rozliczenie w §7 reaudytu:

| Kryteria | Zakres |
|---|---|
| K7-01, K7-02, K7-03, K7-04, K7-05 | Nowa/częściowa faktura, sprzedawca/tenant, round-trip/refresh, daty/tożsamość, kartoteka z jednorazowego |
| K7-06, K7-07, K7-08, K7-09, K7-10 | Walidacja/cele, finanse/produkty, prawa/konflikt/retry, historia/protokół, ergonomia/koszt |
| K7-11, K7-12, K7-13, K7-14, K7-15 | Pełna regresja/niezależność, dossier/dług, D02-C/U03-B, akcyza/waluta, trwałe create/reuse |
| K7-16, K7-17, K7-18, K7-19, K7-20 | Intencje/własność, kolejność, ustalanie wyniku, źródłowość/niezmieniająca walidacja, token/ochrona zasobów |

Potwierdzono **11/11 kart pakietów**: 7.0 — dokumentacja i odbiór planu; 7A — profil/prawo; 7B — pełny katalog/tokeny/jądro; 7C — źródła stron i GUS; 7D — pola/przejścia; 7E — prefill/create/link; 7F — kolejność/panele; 7G — walidacja; 7H — wynik operacji; 7I — integracja/regresja/upgrade; 7J — niezależny audyt i decyzja odbiorowa.

Graf jest acykliczny, z jawną zależnością 7A→7B dla helpera kontaktów. Pełna szczelność zapisu Seller jest odbierana w 7C/7I; 7A dostarcza profil/provider/prawa. Akceptacja kart i przyszłych kryteriów nie oznacza ich wykonawczego zaliczenia. Tylko 7.0 jest teraz formalnie zamknięte; 7A–7J nie zostały rozpoczęte implementacyjnie.

## 5. Łańcuch audytu, poprawek i reaudytu

Pierwotny niezależny audyt: **0 Critical, 0 High, 2 Medium, 1 Low**, rekomendacja wstrzymania akceptacji do poprawy R01/R02. Raport zachowano bez zmiany jego historycznej rekomendacji.

Poprawki dokumentacyjne domknęły reprezentowalność/replay, pełny wykaz wejść Buyer i wersjonowanie reguł. Właściciel dodatkowo przyjął GUS-01 A wraz z UX. R01 wprowadza bramkę pełnego wejścia przed porównaniem pod zapisaną projekcją, jawne Z/N i v5; R02 rozlicza P01–P16/L01–L09 oraz GUS-I/K/F/U/N; R03 rozdziela HashVersion, ProjectionVersion i RulesVersion issuance-v3 oraz chroni historyczne snapshoty/replay.

Niezależny reaudyt ocenił każde R01–R03 jako **rozliczone w pełni dokumentacyjnie** i zarekomendował akceptację planu/zamknięcie 7.0. Potwierdził **0 nowych Critical, 0 High, 0 Medium, 0 Low**, 18 decyzji, 20 K7, 11 kart, 97 unikalnych wierszy normatywnych macierzy i 90 wystąpień odsyłaczy. Nie utożsamiał liczników z pokryciem semantycznym lub wykonanymi testami. Odbiór potwierdził ponownie strukturalną kompletność i integralność materiałów, bez ponawiania audytu aplikacji.

## 6. Formalne zamknięcie ustaleń planu

| Ustalenie | Severity zachowana w historii | Decyzja właściciela 2026-12-29 |
|---|---|---|
| S7-PLAN-AUD-R01 | Medium | **Formalnie zamknięte w zakresie dokumentacyjnym**: reprezentowalność nowych intencji i historyczny replay, na podstawie §3 pozytywnego reaudytu |
| S7-PLAN-AUD-R02 | Medium | **Formalnie zamknięte w zakresie dokumentacyjnym**: ochrona wszystkich ścieżek nabywcy i GUS-01, na podstawie §4 reaudytu |
| S7-PLAN-AUD-R03 | Low | **Formalnie zamknięte w zakresie dokumentacyjnym**: issuance-v3, wersjonowanie reguł i ochrona snapshotów, na podstawie §5 reaudytu |

Zamknięcie nie obniża ich historycznej severity i nie jest deklaracją wdrożenia napraw kodu. Wymagania i kontrprzykłady pozostają obowiązkowe dla przyszłych T7/odbiorów/audytów, szczególnie 7B i 7J. Historyczne raporty audytu, poprawek i reaudytu pozostają niezmienione.

## 7. Baseline i ograniczenia dowodowe

| Zestaw zaakceptowany wcześniej | Niezmieniony baseline |
|---|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794/4794 |
| GUS offline | 13/13 |
| React | 1223/1223 |
| Standardowy Playwright | 409/409 |
| Rzeczywiste React–API–SQL | 68/68 |
| **Razem** | **6507/6507** |

**Przyrost względem etapu 6: 0.** To wynik historyczny przyjęty z etapem 6, nie nowe wykonanie testów. W pakiecie 7.0 oraz odbiorze nie uruchamiano buildów lub regresji. Nie ma nowych dowodów wykonawczych UI/API/SQL/COMMIT/restore lub gotowości wdrożenia. Sprawdzono statyczne kontrakty i istniejące asercje, nie poprawność przyszłej implementacji.

Ograniczenia obu audytów pozostają wiążące: celowany statyczny zakres kodu, brak pełnego odtworzenia pośrednich nieśledzonych wersji, brak ponownego audytu produkcji/bazy roboczej/surowych archiwów wcześniejszych etapów, brak zewnętrznej weryfikacji prawa/schematu lub integracji live. Reaudyt wykonał audytor pierwszego raportu odrębny od autora poprawek; nie jest to certyfikacja zewnętrznej organizacji. Siedem sum wejść reaudytu i hash jego własnego pliku jednoznacznie wiążą niniejszą akceptację z lokalnymi wersjami dokumentów.

Pierwsze Playwright 402/409, dodatkowe E9 26/38 i historyczne próby pozostają poza baseline. Zewnętrznej kopii surowych dowodów nie wykonano, czysty klon ich nie zawiera. Formalny odbiór 7.0 nie zmienia tego ograniczenia ani nie tworzy takiej kopii.

## 8. Odziedziczone otwarte ustalenia i Deferred

| Ustalenie | Status pozostający w mocy |
|---|---|
| S6E-AUD-R02 | **Low, otwarte**; zachowane ograniczenia wyników historycznych operacji i końcowych kontroli dużej próby, osobna kampania skali/współbieżności |
| S6E-REAUD-R01 | **Low, otwarte**; niewyjaśnione opóźnienia/timeouty, bez zamknięcia samym retry lub zmiany deadline |
| S6B-AUD-R03 | **Low, otwarte**; 500 zamiast normatywnego 413 przy przekroczeniu body, bez zmiany limitów |
| OPT1-AUD-R01 | **Low, otwarte**; dotychczasowe warunki ponownej analizy przy zmianie EF/objętego SQL |
| 4C-REAUD-R01 | **Low, otwarte**; warunek powrotu przy wznowieniu 4B-B |
| 4B-B | **Deferred**; bez wznowienia rabatu globalnego/solvera |

WPF pozostaje definitywnie poza rozwojem i obowiązkową regresją, z zachowaniem kodu/testów i historycznych problemów. Nie zamknięto, nie naprawiono ani nie przeklasyfikowano żadnego odziedziczonego Low. Nadrzędna decyzja o braku interpretacji prawa i samodzielnym wyborze VAT przez użytkownika pozostaje bez zmian.

## 9. Zakres publikacji i punkt zatrzymania

Odbiór obejmuje osiem niezmienionych dokumentów etapu 7, niniejszy protokół i aktualizacje bieżącego statusu w AGENTS.md, XKSEF_CONTEXT.md, głównym planie etapów oraz OpenFindings.md. Ostatnie cztery pliki są centralnymi rejestrami, nie historycznymi raportami audytów/odbiorów; dotychczasowe wpisy i pięć Low zachowano. Treść ośmiu zaakceptowanych materiałów nie jest redagowana dla nadania im nowego statusu.

Przed commitem kontrola obejmuje dokładny wykaz staging, niezmienność ośmiu sum i zgodność ich blobów po standardowej normalizacji EOL, brak zmian kodu/testów/konfiguracji/migracji, HEAD i aktualny odczyt zdalnego master. Publikacja: jeden commit `Formally accept Stage 7 implementation plan and close Stage 7.0` i zwykły push do origin/master. Hash wynikowego commita i zgodność HEAD/master/lokalnego origin/master/zdalnego master oraz czysty working tree/pusty staging są weryfikowane po publikacji i podawane w raporcie końcowym; nie wpisuje się samoodnoszącego hasha do tego samego commita.

**Stan formalny: analiza, plan 7.0–7J i kontrakty zaakceptowane; 7.0 zamknięte; R01–R03 zamknięte dokumentacyjnie; 18/18 decyzji potwierdzonych. Etap 7 jako całość nieodebrany, 7A nierozpoczęte.** Bez zmian aplikacji, testów, migracji, bazy i baseline. Po publikacji praca zatrzymana; oczekiwanie na odrębne polecenie rozpoczęcia 7A.
