# Niezależny audyt implementacji 7A — 2026-12-31

**Rekomendacja: wstrzymać formalną akceptację 7A do usunięcia S7A-AUD-R01 i niezależnego potwierdzenia poprawki.** Wynik: **0 Critical, 0 High, 1 Medium, 4 Low**. Pełna obowiązkowa regresja kandydata została niezależnie wykonana: **6656/6656**. Dodatkowe próby ujawniły rzeczywiste naruszenie kontraktu ingressu, którego ta regresja nie wykrywa.

**Formalny baseline pozostaje 6507/6507.** Nie zaakceptowano 7A ani etapu 7, nie zamknięto odziedziczonych ustaleń, nie poprawiano implementacji i istniejących testów. Nie wykonano stagingu, commita ani push. 7B–7J pozostają poza wykonaniem.

## 1. Rola, wymagania i metoda

Audyt wykonano w odrębnej sesji w roli audytora. Nie uczestniczono w implementacji ani jej poprawianiu. Jest to niezależna weryfikacja kodu i wykonania, nie certyfikacja zewnętrznej organizacji.

Źródłem wymagań są zaakceptowane [kontrakty 7.0](Stage7ContractDecisions20261229.md), [plan](Stage7SalesInvoiceFormImplementationPlan.md), [aktualna analiza](Stage7SalesInvoiceFormAnalysisUpdated.md) i [decyzja odbiorowa 7.0](Stage7PlanAcceptance20261229.md). Uwzględniono [pierwszy audyt planu](Stage7IndependentPlanAudit20261229.md), [reaudyt](Stage7IndependentPlanReaudit20261229.md), warunki wcześniejszych audytów autoryzacji i etapu 6 oraz [OpenFindings](OpenFindings.md). [Przygotowanie 7A](Stage7AImplementationPreparation.md) uszczegóławia wykonanie; [raport wykonawcy](Stage7AImplementation20261231.md) i jego macierz są deklaracjami podlegającymi sprawdzeniu.

Zachowano wszystkie 18 decyzji właściciela. Dokumentacyjne zamknięcie S7-PLAN-AUD-R01–R03 nie zostało otwarte ponownie. Zgodnie z rozstrzygnięciem O01 audyt 7A odbiera profil, provider i uprawnienia. Pełna ochrona przyjmowania/odświeżania Seller, protokół intencji, issuance-v3 oraz pozostałe funkcje 7B–7J nie są zaliczane na podstawie tego pakietu.

Metoda obejmowała przegląd wszystkich zmian względem HEAD, śledzenie ścieżek autoryzacji i transakcji, ocenę asercji, pełną regresję oraz oddzielne własne próby domenowe, SQL i przeglądarkowe. Rzeczywiste przekroje korzystały z produkcyjnego React i API na świeżych syntetycznych bazach LocalDB. Istniejący guard sprawdzał PID, bazę rzeczywiście używaną przez API i blokował outbound. Nie używano live KSeF/GUS ani bazy roboczej.

## 2. Utrwalony kandydat i integralność

Stan wejściowy utrwalono **2026-12-31 09:17:01 UTC**, przed testami i analizą implementacji.

| Element | Ustalony stan |
|---|---|
| HEAD, lokalny master, lokalny origin/master | `f237f7030f897c4f74f7b14de630ea918037d3da` |
| Gałąź | master; lokalne ahead/behind 0/0 |
| Staging | Pusty; bez staged diff |
| Implementacja względem wejścia wykonawcy | **61/61 plików**: 33 zmodyfikowane śledzone, 28 nowych |
| Dodatkowy plik wejściowy | `docs/Stage7AImplementationPreparation.md`, nieśledzony, niezmieniony; poza przyrostem 61 |
| Pełny inwentarz kandydata | **1330 plików**, w tym 1259 plików innych niż Markdown |
| Indeks Git, SHA-256 na wejściu | `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9` |
| Archiwum źródeł audytora | 1330 plików, 11671146 B; SHA-256 `7E73124F710FF8418CFDD22732220EAEB7F63EF21D2D35E2A65A5F518C3EDAB0` |

Nie zakładano czystego checkoutu. Przedmiotem audytu jest HEAD **wraz z dokładnie utrwalonym katalogiem roboczym**, a nie sam commit. Nie wykonywano fetch/ls-remote; zgodność z origin/master powyżej dotyczy lokalnej referencji, nie nowej kontroli zdalnego serwera.

Zestawienie deklaracji §17 raportu wykonawcy, jego manifestu zmian i rzeczywistego Git dało 61/61, bez brakujących lub dodatkowych plików implementacji. Sumy wszystkich 1330 plików końcowego manifestu źródeł były zgodne. Sprawdzono także 76 referencji: **8 zaakceptowanych dokumentów, 50 plików 25 wcześniejszych migracji i 18 plików projektów/zależności** — bez zmian.

Kontrola dowodów wykonawcy:

| Manifest | Sprawdzone pozycje | Rozbieżności |
|---|---:|---:|
| `final-dossier-seal.json` | 12 | 0 |
| `final-source-manifest.json` | 1330 | 0 |
| `final-change-manifest.json` | 61 | 0 |
| `final-evidence-manifest.json` | 6536 | 0 |
| `final-runtime-binary-manifest.json` | 12 | 0 |
| `frontend-build-manifest.json` | 30 | 0 |

Dodatkowo utrwalono 6907 plików dowodowych wykonawcy i powiązanych hostów do końcowego porównania. Zachowano oryginalne raporty, failed, interrupted i wcześniejsze wersje manifestów.

Niezależna kompilacja źródeł odtworzyła **bajtowo identyczne 5/5 bibliotek**: Domain, Contracts, Application, Infrastructure i API. Osobny build React odtworzył **30/30 identycznych plików** frontendu. Obowiązkowy zestaw .NET uruchomiono ze sprawdzonego, zamrożonego `candidate/bin/Debug/net10.0-windows/xKsef.Tests.dll`; nie podmieniano jego bibliotek ani istniejących testów.

Dowody audytora: [stan i sumy](../artifacts/stage7a-audit-20261231/candidate.json), [integralność](../artifacts/stage7a-audit-20261231/integrity.json), [archiwum](../artifacts/stage7a-audit-20261231/candidate-source.zip), [porównanie buildów](../artifacts/stage7a-audit-20261231/independent-build-final.json). Końcową kontrolę zawiera [candidate-final-verification.json](../artifacts/stage7a-audit-20261231/candidate-final-verification.json).

## 3. Macierz zgodności 7A0–7A7

„Częściowo” oznacza konkretną niezgodność poniżej, nie brak wykonania całego pakietu. Identyfikatory A-R/A-K pochodzą z planu przygotowania; decyzje i granice odbioru z zaakceptowanego 7.0 mają pierwszeństwo.

| Zakres / kontrakt | Wynik niezależnej kontroli | Dowód i ocena |
|---|---|---|
| 7A0; A-R12/A-K10 — kandydat, referencje, dowody | HEAD, index, 61 zmian, 1330 źródeł, archiwum i manifesty powiązane; historia zachowana | §2, integralność bez rozbieżności — zgodne |
| 7A1; D01/D02, A-R01/R02 — model i DTO | Osobny TenantSellerProfile, optional Name/oba adresy/GLN/Contacts/Eori; Missing odrębny od pustego Present | Domain/Contracts/Mapping; własne AD01, AR02, AR13, AR14 — zgodne |
| Presence i surowe wartości | Pominięcie zachowuje; explicit null czyści; contacts null/[] daje []; lista zastępowana w kolejności; nested merge zachowuje niewskazane liście | AD01, przypadki domenowe i SQL pełnej regresji — zgodne |
| Limity i EmailFormat-v1; R03-V05 | Limity UTF-16, kraj ASCII, GLN bez wymyślonej walidacji cyfr; walidacja e-mail na kopii, bez zmiany tekstu i reinterpretacji pominiętych kontaktów | Domain/React, AD01; AR10 odrzuca błędne surrogaty JSON jako 400 — zgodne |
| 7A2; D01/U05, A-R04/R05 — niezależność praw | Manage nie wymaga Read; Read/EditDraft nie daje Manage; Admin/User/Unknown i Allow/Deny/Inherit poprawne | AP01: 81 wektorów; AR01, AR04, AR12 i regresja — zgodne |
| Delegowanie i brak eskalacji | Istniejąca administracja, ponowna autoryzacja, token nadpisania; manager nie deleguje; Admin bez praw biznesowych ma panel | AR01, AR12, testy API i standardowe UI — zgodne |
| 7A3; D01, A-R01/R03/R07 — izolacja | TenantId jako PK/FK i filtr, osobne klucze locka, NIP przez Tenant→TaxEntity; brak zapisu wspólnego TaxEntity | Wspólny TaxEntity w AC01/AC02, AR01/AR13; brak rozszerzenia dostępu — zgodne |
| M7-A; A-R11/A-K06 | Fresh, upgrade 25→26, bez backfill, model bez pending changes, bezpieczne Down; restore | AM01/AG01/AM02 oraz regresja; pełne porównanie 7 tabel po native restore — zgodne |
| Transakcje i hierarchia | Auth Shared → tożsamość HOLDLOCK → profile key; własna czysta transakcja, brak S→X/foreign scope/mieszania DML; guard i native COMMIT | AC01/AC02/AG01 × MARS/RCSI, trwałe próby guardów i barier COMMIT — zgodne w zbadanym zakresie |
| Konflikty create/update i no-op | 8 równoległych create i 8 update mają po jednym zwycięzcy; stale odmawia, zgodny no-op nie zmienia całego rekordu | AC01 × 4 konfiguracje; dokładne SQL przed/po — zgodne |
| 7A4; A-R06 — API i błędy | GET/PUT, strict envelope, CSRF, readonly NIP i sanitowane błędy poprawne; timeout auth ma błędne 500 | **Częściowo: S7A-AUD-R02 Low** |
| Limit 32000 B, Content-Length/bez niego | Poprawny maksymalny JSON 22176 B akceptowany z Content-Length, odrzucany z chunked; TestServer nie ujawnia problemu | **Niezgodne: S7A-AUD-R01 Medium**, rzeczywisty Kestrel i SQL |
| Provider/form-options; A-R09/A-K08 | Status, format, token i pełne dane; Missing nie dziedziczy nazwy; inicjalizacja tworzy kopię; brak automatycznej zmiany starego Party | AR02/AR03/AR06/AR14, testy historii — zgodne co do danych; informacja historyczna: R04 |
| 7A5; A-R08/A-K07 — lokalna praca i unknown | Osobne base/sent/local/server, ochrona revision, brak auto-PUT/merge/token bump; cancel/accept i A→B zachowują właściwy stan | AR02 przed/po rzeczywistym COMMIT, AR03/AR04/AR05, standardowe generacje i sesje — zgodne |
| Komunikaty i dostępność formularza | Lock 409 nazwany zmianą wersji; brak informacji Missing w istniejącym dokumencie; brak powiązania błędu z kontrolką | **Częściowo: S7A-AUD-R03/R04/R05 Low** |
| 7A6; A-R12/A-K09 — regresja i przekroje | 6656/6656; zachowane wszystkie dawne rejestracje; osobne własne kontrprzykłady | §5–§7; zielona regresja nie usuwa R01 |
| 7A7; A-K10 — dossier i przekazanie | Manifesty poprawne, historia zachowana, sprzątanie potwierdzone; kompletność testów ingressu była przeszacowana | Dossier użyteczne, ograniczenie jakości asercji w §7 |
| Granice 7A / wpływ na moduły | Bez nowego jądra 7B, kontrahentowych pól/protokołu, issuance-v3, migracji historycznych i finansów; istniejące Seller API nie staje się dowodem U06 | O01 i §9; 7B–7J niewykonane, WPF bez zmian |

Nie wykazano obejścia izolacji tenantów, nieuprawnionego delegowania, utraty danych profilu przez konkurencyjny zapis ani automatycznego nadpisania nowszej lokalnej pracy w zbadanych ścieżkach. To wynik określonych prób, nie gwarancja dla dowolnego SQL lub topologii produkcyjnej.

## 4. Nowe ustalenia

### S7A-AUD-R01 — Medium, otwarte, blokujące rekomendację odbioru: poprawne body chunked odrzucane poniżej 32000 B

**Wymaganie:** A-R06/A-K05, §6.3 i H05 przygotowania; rzeczywisty limit całego envelope 32000 B UTF-8, n/n+1 również bez Content-Length. To dotyczy nowej trasy profilu, niezależnie od odziedziczonego S6B-AUD-R03.

**Reprodukcja:** na świeżym hoście wykonano PUT tego samego poprawnego, maksymalnego profilu, bez dodatkowego whitespace. Name, oba adresy, GLN, EORI i trzy kontakty mają dopuszczalne granice. Zastosowano poprawne escapowanie Unicode. Cały JSON ma **22176 B**.

| Transmisja tego samego JSON | Rzeczywisty wynik | SQL |
|---|---|---|
| Content-Length: 22176 | 200; całe zwrócone Data dokładnie równe wejściu | 1 profil |
| Jawne Transfer-Encoding: chunked, fragmenty po 8 B | **413 PayloadTooLarge** | 0 profili |

Dodatkowo przy dwóch fragmentach chunked body 31981 B przechodzi, a **31982/31999/32000 B daje 413**, chociaż nie przekracza limitu payloadu. W finalnej próbie nagłówek chunked był jawny i utrwalony. Browser oraz osobne połączenia Node z Content-Length prawidłowo rozróżniają 31999/32000/32001 jako 200/200/413.

**Przyczyna:** [SellerProfileController.cs](../xKsef.Api/Controllers/SellerProfileController.cs), w.13 i resource filter, nakładają na siebie natywny `[RequestSizeLimit(32000)]` oraz logiczny licznik 32000 B. Limit transportu Kestrel przy chunked obejmuje również narzut ramek. Próg 31981/31982 dla tej samej segmentacji odpowiada 19 B framingu. Natywny limit przerywa odczyt, zanim filtr może poprawnie ocenić logiczny envelope. Wyniki zmieniają się wraz z segmentacją, mimo identycznych danych. Nie jest to błąd EmailFormat-v1 ani długości pól — identyczny JSON przechodzi i jest w całości odtwarzany przy Content-Length.

**Skutek:** zgodny klient strumieniowy nie może zapisać poprawnego profilu. Brak częściowego SQL i zachowanie danych w UI ograniczają skutek; naruszony jest jednak obowiązkowy kontrakt wejścia, także dla kanonicznego maksymalnego profilu. Stąd Medium, a nie klasyfikacja jako samej różnicy tekstu błędu.

**Rekomendacja:** rozdzielić ograniczenie logicznego body UTF-8 od transportowego sposobu ograniczania żądania, zachowując biznesowe 32000 B i atomową odmowę +1 B. Sposób implementacji wymaga osobnego zlecenia. Dodać trwały test rzeczywistego Kestrel z jawnym chunked, kilkoma segmentacjami, maksymalnym profilem bez paddingu oraz kontrolą SQL po każdym wyniku. Nie wystarczy kolejny test TestServer z `TryComputeLength=false`.

**Dowody:** [pierwsza diagnostyka](../artifacts/stage6c-implementation/stage7a-audit-20261231-locks2-independent/ingress-diagnostic.json), [maksymalny profil i próg](../artifacts/stage6c-implementation/stage7a-audit-20261231-ingress2-independent/ingress-diagnostic.json), [jawne nagłówki i pełny round-trip](../artifacts/stage6c-implementation/stage7a-audit-20261231-ingress3-independent/ingress-diagnostic.json), [oddzielny program audytu](../artifacts/stage7a-audit-20261231/ingress-diagnostic.mjs). Trzy kampanie mają 15/20/20 obserwacji, odpowiednio 13/16/14 zgodnych z kontraktem; nie są 55/55.

### S7A-AUD-R02 — Low, otwarte: timeout zasobu autoryzacji staje się 500/unknown

**Wymaganie:** kontrolowana odmowa uzyskania zasobu ma stabilny konflikt, bez sugerowania niepewnego COMMIT; aktualna autoryzacja i atomowość pozostają wymagane.

**Dowód:** AR11 utrzymuje Exclusive na `xKsef:authorization:{tenant}` w odrębnym połączeniu, następnie wykonuje realny PUT z nadal uprawnionego formularza. Po timeout odpowiedź to **500 UnexpectedError**, a nie kontrolowany 409. Pełny rekord SQL jest niezmieniony i lokalna edycja pozostaje.

**Przyczyna:** [TenantAuthorizationTransactions](../xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs) zgłasza istniejący `SalesInvoiceOperationConflictException` przy nieuzyskaniu authorization locka. Ścieżka dostępu może osiągnąć go już w filtrze tenanta. [SellerProfileExceptionHandler](../xKsef.Api/ExceptionHandlers/SellerProfileExceptionHandler.cs), w.28, nie mapuje tej kontrolowanej odmowy i wybiera domyślne 500.

**Skutek:** klient przechodzi w unknown, choć operacja nie weszła do biznesowego DML; wymaga niepotrzebnego uzgadniania wyniku. Nie wykazano obejścia prawa ani utraty danych.

**Rekomendacja:** ograniczone do nowej trasy mapowanie znanego timeoutu na właściwy konflikt i odrębny test API z barierą auth; bez globalnej zmiany starszych endpointów i bez auto retry.

Dowód: [odpowiedź AR11](../artifacts/stage7a-audit-20261231/extracted-complete/locks2-2-AR11-auth-lock-timeout.json), `locks2-independent-real.json` i trace.

### S7A-AUD-R03 — Low, otwarte: timeout profilu przedstawiany jako zmiana wersji

**Dowód:** AR09 otrzymuje rzeczywiste **409 SellerProfileLockUnavailable**, ale UI pokazuje „Profil ma inną wersję”. Porównanie całego rekordu SQL potwierdza brak zmiany, a lokalna wartość pozostaje.

**Przyczyna:** [SellerProfilePage.tsx](../xKsef.Web/src/features/sellerProfile/SellerProfilePage.tsx), w.48, przypisuje ten sam komunikat każdemu statusowi 409, bez rozróżnienia `details.code`.

**Skutek:** błędna diagnoza i wskazówka dotycząca ponawiania operacji. Dane i ochrona wersji są zachowane.

**Rekomendacja:** odrębne komunikaty dla AlreadyExists, VersionConflict i LockUnavailable; jawne ponowienie pozostaje decyzją użytkownika, bez automatycznego PUT lub podmiany tokena.

Dowód: [odpowiedź, komunikat i kontrola SQL AR09](../artifacts/stage7a-audit-20261231/extracted-complete/locks2-1-AR09-timeout-response-and-ui.json).

### S7A-AUD-R04 — Low, otwarte: brak informacji MissingProfile w istniejącym dokumencie

**Wymaganie:** karta 7A, wiersz „Snapshoty / historia”: kompletny stary snapshot pozostaje i otrzymuje nieblokującą informację o braku źródła, bez wymuszania rebind.

**Dowód:** AR06 tworzy dokument z pełnymi historycznymi danymi Seller, przy rzeczywistym Missing profilu. Po otwarciu widoczne są dane historyczne, a Party SQL pozostaje identyczne. Brakuje jednak informacji „Brak profilu sprzedawcy”. Wyświetlana jest istniejąca informacja o różnicy snapshotu wobec danych firmy.

**Przyczyna:** [SalesInvoiceForm.tsx](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx), w.143, przekazuje `sourceMissing` wyłącznie przy `!id`. Istniejący dokument nie może otrzymać tej informacji mimo poprawnego statusu Missing w options.

**Skutek:** użytkownik historii nie otrzymuje uzgodnionego rozróżnienia braku źródła. Nie wykazano automatycznej zmiany historycznych wartości.

**Rekomendacja:** prezentować nieblokującą informację również dla istniejącego dokumentu, zachowując Party i jego gotowość. Nie utożsamiać tej poprawki informacyjnej z implementacją protokołu refresh z 7C.

Dowód: [zawartość formularza AR06](../artifacts/stage7a-audit-20261231/extracted-complete/repeat1-7-AR06-historical-missing-ui.txt), oba pełne własne raporty Playwright i trace.

### S7A-AUD-R05 — Low, otwarte: błąd pola bez programowego powiązania z kontrolką

**Wymaganie:** A-R08/A-K07 i §9.1 przygotowania — walidacja ma wskazywać właściwą kontrolkę oraz listę z obsługą fokusu; ergonomia K7-10.

**Dowód:** po wpisaniu błędnego e-maila AR07 widzi listę z diagnozą i blokadę zapisu, ale input nie ma oznaczenia niepoprawności ani powiązania z opisem błędu. Utrwalony DOM to input z typem, wartością i inputMode, bez `aria-invalid`/`aria-describedby`.

**Przyczyna:** [SellerProfilePage.tsx](../xKsef.Web/src/features/sellerProfile/SellerProfilePage.tsx) renderuje błędy jako niezależne teksty w liście; inputy nie otrzymują identyfikatorów błędów i powiązań. Brakuje również ścieżki skierowania fokusu po błędzie zapisu.

**Skutek:** gorsza obsługa przez technologie asystujące i trudniejsze odnalezienie błędnego pola. Nie pozwala to zapisać niepoprawnego e-maila.

**Rekomendacja:** utrzymać strukturalne ścieżki błędów, powiązać opisy z kontrolkami i zapewnić właściwy fokus po nieudanej próbie zapisu. Nie przenosić fokusu przy każdym klawiszu. Wykonana próba dowodzi braku powiązania; nie zastępuje pełnego audytu czytników ekranu.

Dowód: [DOM AR07](../artifacts/stage7a-audit-20261231/extracted-complete/repeat1-8-AR07-validation-control.txt), raport i trace.

## 5. Pełna obowiązkowa regresja

| Zestaw | Formalny baseline | Wykonanie audytora | Przyrost kandydata |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794 | **4879/4879** | +85 |
| GUS offline | 13 | **13/13** | +0 |
| React | 1223 | **1262/1262** | +39 |
| Standardowy Playwright | 409 | **426/426** | +17 |
| Rzeczywiste React–API–SQL | 68 | **76/76** | +8 |
| Razem | **6507/6507** | **6656/6656** | **+149** |

Końcowe zestawy mają 0 failed, 0 skipped i 0 flaky. Standardowy Playwright to **jeden pełny przebieg**, workers=1, retries=0, około 24,3 min. .NET wykonano raz, około 32,5 min, z SQL quota włączoną przez dotychczasowe runsettings. GUS to wyłącznie 13 przypadków bezpieczeństwa offline. Dodatkowych prób audytora nie doliczono do tej tabeli.

Rzeczywiste konfiguracje: VAT **4/4**, produkty **13/13**, sources **5/5**, 6C **17/17**, 6D **29/29**, 7A **8/8**. Każda wybrana konfiguracja jest pełna; nie sklejano pojedynczych zaliczeń z różnych przebiegów.

Pierwsze 6D miało **20 pass / 2 fail / 7 niewykonanych**. Przyczyną był błąd nowego runnera audytu: `XKSEF_STAGE6D_EVIDENCE` nie kończyło się wymaganym `artifacts/stage6d-implementation`. Poprawiono wyłącznie runner i uruchomiono pełne 29 przypadków na świeżej bazie, otrzymując 29/29. Oryginalny wynik, log i trace pozostają. Pozostałych pięciu konfiguracji nie powtarzano. Nie przypisano tego błędu aplikacji ani odziedziczonej niestabilności UI.

Porównano **multizbiory nazw przypadków**, nie tylko sumy: zachowane .NET 4794/4794, React 1223/1223, standard 409/409, rzeczywiste 68/68; brak utraconych rejestracji. GUS zachowuje 13/13. Zmiany istniejących testów sprawdzono w diff: aktualizacje migracji, jawne źródło nazwy i izolowanie dowodów zachowują dawne cele/asercje; dodano również porównania źródła. Nie stwierdzono usunięcia starego przypadku w celu uzyskania zielonego wyniku.

Raw: [podsumowanie i inwentarze](../artifacts/stage7a-audit-20261231/regression-summary.json), [TRX .NET](../artifacts/stage7a-audit-20261231/dotnet/regression.trx), [TRX GUS](../artifacts/stage7a-audit-20261231/gus/gus.trx), `react.json`, `standard.json`, `real-{vat,products,sources,stage6c,stage7a}.json`, `repeat1-real-stage6d.json`. Wszystkie znajdują się w [osobnym dossier](../artifacts/stage7a-audit-20261231/).

TypeScript, kontrola licencji, diagnostyka sekretów, osobny build frontendu i kompilacje źródeł zakończyły się poprawnie. W logach zachowano istniejące ostrzeżenia kompilatora/NuGet, w tym NU1902/NU1903; zależności nie były aktualizowane. Ocena ostrzeżeń o pakietach nie stanowi nowego audytu podatności wszystkich zależności.

## 6. Własne próby i pełne rozliczenie wykonań audytora

Własne testy są wyłącznie w `artifacts/stage7a-audit-20261231`; istniejących testów implementacyjnych nie zmieniono.

### 6.1. Domena, SQL, migracja i restore

[Osobny program audytora](../artifacts/stage7a-audit-20261231/sql/Program.cs) wykonał **12/12**, następnie dodatkową samodzielną próbę native restore **1/1**, bez powtarzania pierwszych dwunastu:

| Próba | Niezależne oczekiwania / wynik |
|---|---|
| AP01 | 81 kombinacji roli i override Manage/Read/Products.Read; oczekiwania wyliczone niezależnie od policy; brak eskalacji delegacji |
| AM01 | Istniejąca baza 25 migracji → 26; tenanty/TaxEntity bez zmian, zero profili/backfill; pusty Down/Up, brak pending model changes |
| AC01 × 4 MARS/RCSI | Po 8 create i 8 update: dokładnie jeden zwycięzca każdej grupy, 14 kontrolowanych odmów; spójne Name/Eori/token; pełny SQL no-op i odrębny tenant |
| AC02 × 4 MARS/RCSI | B wspólnego TaxEntity zapisuje przy locku A; anulowany read nie przechodzi przez Exclusive; committed zmiana roli widoczna dla czekającego PUT; cały SQL bez zmian po odmowie |
| AD01 | Surowe wartości, nested presence, zachowanie listy i niewskazanych grup; indeksowany błąd e-maila atomowy; explicit clear |
| AG01 | Used Down odmawia 51171; ExecuteDelete, obcy scope i S→X odrzucone; pełny SQL bez zmian |
| AM02, osobno 1/1 | Native BACKUP/RESTORE do drugiej własnej bazy; dokładne porównanie 7 tabel, w tym profili, grantów, ról, tożsamości i starej faktury. Po restore User z Manage Allow/Read Deny nadal zarządza profilem bez nabycia Read; B pozostaje niezależny |

Wektory i operacje wewnątrz scenariuszy nie są nowymi rejestracjami baseline. Źródła i dowody: [12 wyników](../artifacts/stage7a-audit-20261231/sql-results/results.json), [restore](../artifacts/stage7a-audit-20261231/sql-restore-proof/results.json), [pełne stany przed/po restore](../artifacts/stage7a-audit-20261231/sql-restore-proof/restore-full-state.json).

### 6.2. Rzeczywista przeglądarka, API i SQL

[Własny zestaw](../artifacts/stage7a-audit-20261231/independent-real.spec.ts) zawiera 16 przypadków AR01–AR14, z parametryzacją AR02/AR08. Obejmuje managera bez Read, obcy i uprawniony tenant wspólnego TaxEntity, dwa wyścigi tokenów, rzeczywisty COMMIT i utratę odpowiedzi, pełne bufory adresów/kontaktów/EORI, nowszą rewizję, dirty switch, revoke/regrant z zachowanym Read, historię, ingress, timeouty i koszt źródła.

| Wykonanie | Wynik | Rozliczenie |
|---|---:|---|
| Pierwszy pełny własny zestaw | **6 pass / 4 fail / 6 niewykonanych** | AR06/R04 i AR07/R05 niezgodne; AR08 znany Content-Length: ECONNRESET; kolejny restart workera ponownie tworzył konto, trafił na 429 i uniemożliwił sześć dalszych prób |
| Drugi pełny własny zestaw | **10 pass / 6 fail / 0 skipped** | Własny owner logowany raz na host i ponownie używany po restarcie workera; bez osłabienia rate limitera aplikacji. AR06/07 nadal failed; AR08 reset i nieprawidłowe 413; AR09/11 miały zbyt krótki 10 s czas obserwacji wobec 10 s timeoutu SQL |
| Pierwsze uruchomienie celowane locków | **Nie uruchomiło testów** | Metaznak `|` w filtrze przekazanym przez `.cmd` został zinterpretowany przez Windows. Brak JSON z testami. Następna diagnostyka nie miała jeszcze cookies. Host/baza posprzątane; oba logi zachowane |
| Poprawione celowane AR09/AR11 | **0 pass / 2 fail** | Własny observer ma 30 s, aby odebrać odpowiedź po 10 s limitu serwera; nie zmieniano deadline aplikacji ani istniejących testów. Oba testy osiągnęły właściwe normatywne asercje: R03 i R02, z pełnym SQL przed/po |
| Diagnostyka ingressu, trzy osobne hosty | **13/15, 16/20, 14/20 zgodnych obserwacji** | Osobne połączenia, rozróżnienie faktycznego Content-Length/chunked, progi framingu i identyczny maksymalny JSON bez paddingu; R01. Ostatnie wykonanie jawnie ustawia nagłówki |
| AL01, odziedziczony body limit | **0/4 zgodnych odpowiedzi HTTP**, SQL bez zmian | Cztery +1 B: 256001/8000001/4000001/4000001, wszystkie 500 zamiast 413; potwierdzenie nadal otwartego S6B-AUD-R03, bez nowego ustalenia |

Nie przedstawia się drugiego własnego przebiegu jako 16/16 ani nie zastępuje jego niepowodzeń wynikami pojedynczych powtórek. Wyniki dodatkowe są oddzielone od obowiązkowego 6656/6656. W każdym wykonanym zestawie Playwright retries=0; restarty workera po failed nie są ponownym zaliczeniem tego samego testu.

Pierwotnego ECONNRESET nie uznano za naprawiony samym kolejnym wynikiem. Kontrole połączenia IPv4/IPv6 dały 401 na prawidłowym anonimowym GET, a osobne połączenia Node `agent:false` rozliczyły status i końcowy SQL każdego żądania. Pozostawiono wcześniejsze resety oraz brak ich pełnej atrybucji. R01 opiera się na odtwarzalnych 413 poprawnego chunked, nie na interpretacji resetu jako pewnej odmowy.

AR10 potwierdził 400 dla samotnych surrogate w JSON oraz błędnego typu kraju — bez DML. AR12 potwierdził jednego zwycięzcę Allow/Deny przy tym samym tokenie nadpisania; aktualne prawo odpowiadało wynikowi SQL. AR13 odmówił tokena z drugiego uprawnionego tenanta wspólnego TaxEntity bez zmiany obu profili.

AR14 utworzył własny maksymalny profil i dokumenty 1/100/10000 linii. Ponowiony na tej własnej bazie odczytowy probe wykonawcy dał **9/9 obserwacji: stale 10 komend EF i 25 rund SqlClient**, niezmienione dane i token. To użycie sprawdzonego licznika wykonawcy na niezależnym fixture, nie dziewięć nowych testów własnego programu ani SLA.

Zachowano również nieudane operacje narzędziowe audytora: pierwszy freeze zablokowany przez sandbox przed spawn Git, kolizję nazw eksportu dwóch załączników AR02 oraz próby eksportu katalogu SQL ze skróceniem/niezgodnymi opcjami sqlcmd. Nie są testami aplikacji. Poprawiono wyłącznie własne narzędzia; surowe wyniki nie zostały nadpisane, końcowy eksport katalogu i unikalne załączniki zweryfikowano.

### 6.3. Zachowana historia wykonawcy

Manifesty potwierdzają zachowanie historycznych wyników opisanych w §8/§12 raportu implementacji. Nie zamieniono ich na sukces końcowej regresji:

- 7A3: 8/8, następnie 12/20 i 20/20; 7A4: 61/62, potem 62/62.
- 7A5 browser: 13/15, następnie 18/18 i 18/18; początkowy brak workera React zachowany jako problem środowiska.
- Rozszerzenia 7A6: 69/71, 71/71, błąd kompilacji, 74/74, 80/80, 1/1 i 3/3; realne 6/6 i 8/8 pozostają poza sumowaniem przyrostu.
- Celowe red wyścigu odczytów 0/1 i dwa przerwane pełne standardy zachowane.
- Pełne .NET: 4763/4878 i 4875/4879 przed końcowym 4879/4879; korekty celowane 54/55, potem 56/56 nie są dodatkowymi rejestracjami.
- Pierwszy ukończony standard 421/426 z ENOSPC i błędami przygotowania próby; korekta starego GET 4/4 i późniejsze pełne 426/426 są oddzielne.
- Rzeczywiste 6C 16/17 i 7A 7/8 zachowane; dopiero pełne powtórzenia 17/17 i 8/8 wybrano do dossier wykonawcy.

To historia wykonawcy sprawdzona w dossier, nie ponownie wykonane w audycie wszystkie dawne prototypy. Dzisiejsze własne wyniki i ich błędy są rozliczone osobno powyżej.

## 7. Jakość asercji i dowodów wykonawcy

Dossier jest kompletne lokalnie i integralne. Mocne strony to rzeczywiste SQL, cztery konfiguracje MARS/RCSI, bariera native COMMIT, rozróżnienie przed/po COMMIT, sprawdzanie tokenów, odmowa foreign/ambient scope, kontrola nieistniejącego profilu, restore oraz historia snapshotów. Nie ograniczono audytu do statusu 200 lub samej liczby testów.

Stwierdzono jednak istotną lukę pokrycia: `SellerProfileExactBodyBoundaryWithAndWithoutContentLength` używa TestServer i własnego HttpContent. Brak Content-Length w takim teście **nie odtwarza ramek rzeczywistego HTTP chunked i ograniczenia Kestrel**. Test może przejść, podczas gdy produkcyjny endpoint odrzuca ten sam poprawny JSON. Rzeczywisty test maksymalnego envelope wykonawcy korzysta z browser fetch, który nie sprawdza tej segmentacji. Deklaracja pełnej weryfikacji granicy bez Content-Length jest więc szersza od dowodu.

Pozostałe luki asercji odpowiadają Low: standardowy UI sprawdza ogólne 409, nie rozróżnia lock timeout od version conflict; próby autoryzacji badają głównie committed revoke, bez pełnego kontraktu HTTP przy timeout auth; historia sprawdza zachowanie danych, bez informacji Missing w istniejącym widoku; testy błędów formularza sprawdzają tekst/listę, bez powiązania z inputem.

Część prób awarii wykonawcy porównuje określone pola, token i drugi tenant, a nie literalnie wszystkie kolumny audytu. Nie należy rozszerzać każdej takiej asercji do deklaracji dowolnego pełnego stanu. Własne próby odmów/no-op/unknown porównują całe rekordy profilu, a AM02 pełne stany siedmiu tabel. Nie zastępuje to pełnej analizy wszystkich historycznych operacji.

Surowe dowody pozostają lokalne i ignorowane przez Git. Czysty klon ich nie zawiera. Nie wykonano zewnętrznej kopii; integralność lokalnych hashy nie jest potwierdzeniem niezależnego przechowania.

## 8. Pięć odziedziczonych Low

| Ustalenie | Ocena wpływu 7A i aktualny status |
|---|---|
| S6E-AUD-R02 | **Low, nadal otwarte.** Pełne 6D obejmuje ponownie dwa równoczesne zapisy po 10000 linii, SQL i replay obu dokumentów. Własne race profilu i odrębność wspólnego TaxEntity przeszły. Nie wykazano pogorszenia tych przekrojów. Nie ponowiono całej kampanii E9 z korelacją XE/OS i nie wypełniono historycznych luk czterech dokumentów/dwóch operacji |
| S6E-REAUD-R01 | **Low, nadal otwarte.** Jeden pełny standard 426/426, bez zmiany deadline i retry. Nie zamyka historycznych opóźnień ani ich nieustalonej przyczyny. Własne błędy ścieżek, kont, parametrów i timeout obserwatora opisano osobno |
| S6B-AUD-R03 | **Low, nadal otwarte.** Świeże cztery +1 B dają nadal 500, bez SQL. Nowa trasa profilu ma inny, nowo wykazany problem R01; nie naprawia ani nie zamyka dawnego ustalenia |
| OPT1-AUD-R01 | **Low, nadal otwarte.** Nie zmieniono wersji EF ani objętych starych zapytań/tagów. Rozszerzenie DML o profil sprawdzono negatywnie, ale regex nie jest pełnym parserem ani ochroną przed dowolnym DBA SQL. Brak wykazanego nowego obejścia; warunek powrotu przy zmianie EF/objętego SQL zachowany |
| 4C-REAUD-R01 | **Low, nadal otwarte.** Finanse, rabaty i ich diagnostyka poza zmianą; pełna regresja zachowana, brak wykazanego pogorszenia. Nie ponowiono wszystkich 16 historycznych różnic diagnostycznych; warunek wznowienia z 4B-B pozostaje |

**4B-B pozostaje Deferred, WPF poza rozwojem i obowiązkową regresją.** Nowe wyniki niczego tu automatycznie nie zamykają. Historyczne 402/409 i E9 26/38 oraz ograniczenia archiwizacji pozostają w mocy.

## 9. Sprzątanie, niezmienność i ograniczenia

Sprawdzono sprzątnięcie **13/13 własnych hostów**, ich baz i keyringów, również po błędnych uruchomieniach narzędziowych. Własne próby programu SQL pozostawiły **13/13 potwierdzeń usunięcia baz**. Native backup z AM02 został usunięty przez własny fixture. Bazy i keyringi wykonawcy nie były zasobami nowych prób.

Końcowy odczyt katalogu LocalDB wykazał dokładnie **11 historycznych baz testowych**, zgodnych z zastanym wykazem, bez dodatkowych lub brakujących nazw. Nie usuwano ich. Fixture obowiązkowej regresji zakończyły disposal; nie pozostała nowa baza testowa. Dowody: [cleanup](../artifacts/stage7a-audit-20261231/owned-cleanup.json), [pełny katalog końcowy](../artifacts/stage7a-audit-20261231/final-test-databases-full.json).

Kandydat pozostał niezmieniony: 1330/1330 źródeł, HEAD i staging oraz 6907/6907 utrwalonych plików dowodowych wykonawcy są objęte końcowym porównaniem. Jedynym nowym dokumentem repozytorium jest niniejszy raport; dodatkowe źródła testów i wyniki są osobno w ignorowanym dossier audytu. Nie redagowano centralnych rejestrów i formalnych statusów ani historycznych raportów. Końcowy stan i pieczęć audytu znajdują się w `candidate-final-verification.json` i `audit-seal.json` w dossier.

Ograniczenia: Windows/Chromium, .NET target 10, SDK 11.0.101, Node 22.15.0 i SQL Server LocalDB; brak produkcyjnego rollout, wielowęzłowego obciążenia i innych silników przeglądarki. Równolegle wykonywana regresja na jednym hoście nie jest kontrolowanym benchmarkiem; nie ustalono SLA. Testy scope/guardów nie dowodzą odporności na dowolny bezpośredni dostęp administratora SQL. Nie audytowano ponownie wszystkich modułów historycznych i zależności, algorytmów finansowych, kryptografii, CredentialService ani live integracji. Nieznany wynik po utracie całej przeglądarki nadal nie ma autosave/receipt profilu. Nie przypisuje się 7A gwarancji U06, które zgodnie z kontraktem należą do 7C/7I.

## 10. Decyzja rekomendowana właścicielowi

**Nie rekomenduję obecnie formalnego odbioru 7A.** Blokującą przyczyną jest **S7A-AUD-R01 Medium**: rzeczywisty endpoint nie przyjmuje poprawnego maksymalnego profilu w obsługiwanym wariancie transportu. Obowiązkowe 6656/6656 jest potwierdzone, ale nie obala tego kontrprzykładu.

Właściciel powinien osobno zlecić usunięcie R01, następnie niezależny reaudyt poprawki, rzeczywistego ingressu i odpowiedniej regresji. Cztery nowe Low wymagają odrębnej decyzji: naprawy albo jawnego przyjęcia ryzyka; nie uznano ich za zaakceptowane przez samo sporządzenie raportu. Pięć odziedziczonych Low pozostaje otwartych na dotychczasowych warunkach.

**Punkt zatrzymania: raport przekazany, oczekiwanie na decyzję właściciela. Bez implementacji poprawek, formalnej akceptacji, zmiany baseline, stagingu/commita/push i rozpoczynania 7B–7J.**
