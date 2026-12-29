# Etap 7 — niezależny reaudyt analizy, planu i kontraktów po R01–R03 i GUS-01

Data: **2026-12-29**. Kod referencyjny: **`60bc44f125b059121e09c78606b840e013ef1853`**, `master`. Formalny baseline: **6507/6507**, bez zmian.

**Rekomendacja audytora: zaakceptować plan i zamknąć 7.0.** Wszystkie trzy pierwotne ustalenia **S7-PLAN-AUD-R01, R02 i R03 są rozliczone w pełni na poziomie dokumentacji, kontraktów i planowanych dowodów**. Nie stwierdzono nowych ustaleń wymagających identyfikatora S7-PLAN-REAUD-Rxx: **0 Critical, 0 High, 0 Medium, 0 Low**. Pięć odziedziczonych Low pozostaje otwartych.

Jest to rekomendacja do decyzji właściciela, **nie formalna akceptacja planu ani zamknięcie 7.0 w jego imieniu**. Plan jest przygotowany do osobnego zlecenia 7A po tej decyzji. Nie rozpoczęto implementacji. Wynik reaudytu dokumentów nie potwierdza jeszcze poprawności przyszłego kodu, zaliczenia testów ani bezpieczeństwa wdrożenia.

## 1. Zakres i metodologia

Reaudyt objął:

- **AUD:** [pierwszy niezależny audyt](Stage7IndependentPlanAudit20261229.md), jego kontrprzykłady, kryteria weryfikacji R01–R03 i obserwacje O01–O03.
- **REM:** [raport poprawek](Stage7PlanRemediation20261229.md), wraz z deklaracjami integralności i liczników.
- **A:** [aktualną analizę](Stage7SalesInvoiceFormAnalysisUpdated.md).
- **P:** [plan implementacji](Stage7SalesInvoiceFormImplementationPlan.md).
- **C:** [rejestr decyzji i kontrakty 7.0](Stage7ContractDecisions20261229.md).

Sprawdzono kontrakty w ich wzajemnym kontekście, nie tylko dopisane nagłówki. Punktem odniesienia były warunki naprawy z AUD oraz wiążące brzmienie GUS-01 z bieżącego zlecenia. Wykonano przekrojowy przegląd 18 decyzji, 20 K7, 11 kart pakietów, zależności, szczególnego audytu 7B i granic etapów. Uwzględniono dwie pierwotne analizy, [specyfikację](SalesInvoiceFunctionalSpecification.md), właściwe części [planu etapów i historii odbiorów](SalesInvoiceImplementationPlan.md), [odbiór 6E](Stage6EAcceptance20261228.md) oraz [OpenFindings](OpenFindings.md).

Ponownie prześledzono wybrane rzeczywiste źródła i asercje: executor i projekcje operacji, wrappery HTTP/Application, źródłowość Seller, callbacki Buyer, mapper/readery/dialog GUS, validator NIP, walidację gotowości oraz capture/reader/comparison snapshotów. Sprawdzano, czy nowy kontrakt obejmuje wcześniej wskazany kontrprzykład i czy przyszły test odróżni poprawną implementację od pozornego pokrycia. Nie uruchamiano tych testów.

Kontrole strukturalne wykonano skryptami Node przekazanymi przez standardowe wejście: sumy plików i fragmentów, identyfikatory wierszy, lokalne cele odsyłaczy, układ tabel, białe znaki i znaki zastępcze UTF-8. Git odczytywano nieinwazyjnie. Nie utworzono dodatkowych skryptów, manifestów lub logów w repozytorium. **Jedynym nowym trwałym artefaktem jest ten raport.**

Odwołania do wierszy A/P/C/REM dotyczą plików o sumach z §2. Odsyłacze kodowe `#L…` wskazują początek istotnego fragmentu. „Rozliczone w pełni” oznacza rozliczenie ustalenia audytu **planu**. Nie oznacza wykonanej naprawy aplikacji lub formalnego zamknięcia przez właściciela.

## 2. Stan referencyjny i integralność

### 2.1. Git i materiały

Na wejściu HEAD i lokalny `origin/master` wskazywały **`60bc44f125b059121e09c78606b840e013ef1853`**. Gałąź: `master`; brak różnic śledzonych i pusty staging. Zastano siedem nieśledzonych dokumentów etapu 7: A/P/C/REM, AUD oraz dwie pierwotne analizy. Nie należą one do drzewa commita referencyjnego. Nie wykonywano fetch, odczytu zdalnego serwera Git ani sprawdzania wdrożenia.

| Materiał | Bajty | SHA-256 na wejściu reaudytu |
|---|---:|---|
| AUD — Stage7IndependentPlanAudit20261229.md | 46068 | `D20C8B3E08B3728790F0D01F3BC0D354A171A44698ED11B886E654B573B8CA95` |
| REM — Stage7PlanRemediation20261229.md | 40718 | `57A0F0B6BAF5CCF4F852AEB5A23946FB56C7839F5892EE6658980D8D9EFEF265` |
| A — Stage7SalesInvoiceFormAnalysisUpdated.md | 65729 | `E38B8C2695C72C5E3AE95CC523B7253A87C1333AC31AD9ADEF428C211A5407E6` |
| P — Stage7SalesInvoiceFormImplementationPlan.md | 132145 | `55EC7A12CB8F9AE4F501B9D6180158670F789FDF3F5C3EC73B10722303379B61` |
| C — Stage7ContractDecisions20261229.md | 104358 | `7CEED3A6F7E31B289EE98B339ACC409C26EEB0A196073134AA5B76FCA60072E9` |
| Stage7SalesInvoiceFormAnalysis.md | 90956 | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| Stage7SalesInvoiceFormAnalysisReview20261228.md | 61772 | `88E9347FBA637EE1C7307C1FA24E45C083F09E7BD07BF39E1F945B1282B0C255` |

AUD i obie pierwotne analizy zgadzają się z wcześniej utrwalonymi sumami. A/P/C mają inne sumy niż wersje ocenione w AUD; REM §1.1 poprawnie przytacza tamte historyczne wartości. Aktualne zmiany oceniono semantycznie względem zarejestrowanych kontrprzykładów i warunków naprawy. Nie rekonstruowano pełnego bajtowego diff wszystkich pośrednich, nieśledzonych wersji; same sumy przytoczone przez wykonawcę nie zastępują takich kopii.

### 2.2. Niezależne sprawdzenie deklarowanych kontroli

| Kontrola | Wynik reaudytu i jego znaczenie |
|---|---|
| 18 decyzji | Potwierdzono D01–D10, U01–U07 i GUS-01 we wszystkich czterech aktywnych dokumentach; 18 odrębnych pozycji w rejestrze C §1. Zgodność treści oceniona w §6 |
| 20 kryteriów | Potwierdzono 20 odrębnych wierszy K7-01–K7-20 w P §7, bez duplikatów numeracji; ocena semantyczna w §7 |
| 11 pakietów | Potwierdzono 11 kart: 7.0 oraz 7A–7J; zależności i granice ocenione w §8 |
| 97 wierszy macierzy C | **97 wierszy i 97 unikalnych ID**: R01-M 10, R02-P 16, R02-L 9, R03-V 9, GUS-I 13, GUS-K 6, GUS-F 12, GUS-U 4, GUS-N 18. Brak duplikatów tych ID |
| 90 odsyłaczy | **90 wystąpień** w A/P/C/REM: odpowiednio **48/16/9/17**. To liczba wystąpień, nie 90 różnych plików. Wszystkie lokalne pliki docelowe istnieją; nie jest to automatyczny dowód poprawności każdego fragmentu nagłówkowego |
| Tabele / tekst | W czterech aktywnych dokumentach: 0 niespójnych szerokości tabel, 0 wierszy z końcowymi białymi znakami, 0 znaków zastępczych U+FFFD |
| Zachowanie normatywnego R01 podczas domknięcia GUS | C od nagłówka §6.2 do §6.3: **13476 znaków**, SHA-256 UTF-8 `D8EF19E5A186FDDD735D46E9CE06B52599DB9FD09C5E2DF3770DB5DEB70DBEF6` — zgodne z REM §9 |
| Zachowanie normatywnego R03 podczas domknięcia GUS | C od nagłówka §6.3 do §7: **8312 znaków**, SHA-256 UTF-8 `D7496D90E1D18E08D23D834EB73D94C8A76DE3EE9BEF6173887AC89CBC5CCA53` — zgodne z REM §9 |

Sumy fragmentów potwierdzają zgodność aktualnego tekstu z utrwalonymi w REM fingerprintami. Nie są niezależnym odtworzeniem zdarzeń wcześniejszej sesji. Niezależna ocena braku regresji R01/R03 po GUS opiera się dodatkowo na treści powiązań i scenariuszach GUS-N14/N17/N18, opisanych poniżej.

Żadna z tych kontroli nie jest testem aplikacji ani przyrostem baseline. **Formalne 6507/6507** pozostaje wcześniejszym wynikiem: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4794, GUS offline 13, React 1223, standardowy Playwright 409, rzeczywiste React–API–SQL 68. Etapy 1–6 pozostają zaakceptowane; ich regresji i surowych manifestów nie ponawiano.

## 3. S7-PLAN-AUD-R01 — rozliczone w pełni

**Ocena: rozliczone w pełni dokumentacyjnie, bez pozostawienia pierwotnej luki Medium.** Podstawa: C §6.2, w.349–414; A §6.2, w.200–210; P §3.5, karta 7B i §5.3; REM §3. Nie jest to potwierdzenie nieistniejącej jeszcze implementacji v5.

### 3.1. Przyczyna w kodzie i rzeczywista zmiana kontraktu

[Executor](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs#L30) przy istniejącym receipt porównuje wejście przez `Compute(command, operation.HashVersion)`. [Dispatcher](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs#L20) ma już odrębne bramki referencji i produktów; [V1](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationV1.cs#L38) jawnie enumeruje pola. Dodanie samego VersionFor=v5 nie chroniłoby historycznego porównania — to był kontrprzykład AUD.

Nowe C §6.2 usuwa ten kontrprzykład przez **obowiązkową bramkę reprezentowalności całej semantyki przed porównaniem i replay**, a nie tylko przez deklarację zachowania starych hashy. Wskazuje trzy zamknięte człony Draft: `partySourceProtocolVersion`, `partySourceIntents`, `partySourceMetadata`, oraz transport we właściwych Data/Draft i SaveApproveInput.Data. Wyklucza zgubienie ich w mapperze, nieprawidłowym wrapperze i alternatywnym wejściu JsonElement.

| Granica | Sprawdzony kontrakt po poprawce |
|---|---|
| Z — brak nowej semantyki | Protocol pominięty/null, intents pominięte/null/[], metadata pominięte/null. Neutralność dotyczy tylko tych nowych członów; nie scala dawnych null/[]/tekstu i nie usuwa provenance |
| N — nowa semantyka | Jawny protocol=1 ma znaczenie także bez aktywnych intencji; poprawne intencje/metadata są częścią pełnego wejścia v5. Równe końcowe Party nie dowodzą równości intencji |
| Błędne nowe człony | 400 InvalidPartySourceProtocol/InvalidRequest, w tym brak wersji dla intencji, null element, pusty niepoprawny obiekt i duplicate JSON; nie degradują się do Z |
| Nieobsługiwany protokół | 409 UnsupportedPartySourceProtocol, bez fallback |
| Dawne pola Party | SourceContractorId, Contacts/Eori/Gln już były w dawnym wejściu. Samo ich występowanie nie wybiera N; kontrolka UI nie zmienia automatycznie wersji operacji |
| Nowy klucz | N→v5; Z+produkty→v4; Z+same referencje→v3; pozostałe Z→v2. Wersji nie wybiera klient; v1 pozostaje tylko dla historycznego replay |
| Istniejący klucz | Auth i zgodność Kind/InvoiceId, następnie obsługiwana zapisana wersja, reprezentowalność, Compute pod tą wersją i porównanie. Bez podmiany wersji na najnowszą lub dopasowywania requestu danymi receipt |

Macierz C §6.2.3 jest jednoznaczna: v1 dopuszcza dawne L i Kind 0–3, v2 L, v3 L/R, v4 L/R/P; **każde v1–v4 z N odmawia**. Pod v5 brak pierwotnej semantyki N albo jej zmiana daje OperationKeyReused. Nowa v5 obejmuje także pełne referencje, produkty i kopie z v4, a dotychczasowy warunek „produkty tylko v4” musi zostać rozszerzony o v5. Nie usuwa to ochrony starszych projekcji.

### 3.2. Konflikty, awarie i przyszłe dowody

Rozdzielono 409 UnsupportedHashVersion z klasyfikacją niewyrażalnego wejścia lub nieznanej zapisanej projekcji od 409 OperationKeyReused dla zmienionego reprezentowalnego wejścia. Pozostały osobne konflikty wersji dokumentu/źródła. Odmowa pod istniejącym kluczem nie tworzy nowego Failed i nie przepisuje receipt, wejścia, rezerwacji lub historii.

R01-M01–M10 wymagają teraz iloczynu historycznych wersji, neutralnych form presence, nowych intencji i statusów, w tym **starego sukcesu i trwałej odmowy**. M02 sprawdza v1–v4+N również przy identycznym końcowym Party; M04 zmianę lub usunięcie N pod v5; M05 v5 z referencjami/produktami i wrapperem SaveApprove; M10 typed/JsonElement/HTTP i mappery. To rozróżnienia, których brakowało wcześniej. [Istniejąca asercja o referencjach pod starszą projekcją](../xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs#L11) jest zachowana jako wzorzec, a nie przedstawiana jako gotowe pokrycie nowych członów.

M06–M09 i T7-B5/H1/I3/I5/J3 obejmują zmianę/usunięcie źródła po COMMIT, równoległe Z/Z, N/N i Z/N, auth po wait, 202, kill/restart oraz oba okna niepewnego COMMIT z końcowym SQL i replay. Auth przed wynikiem i przed końcowym COMMIT pozostaje wymagane. Nie ma dirty read ani dowodu rollbacku z 404/timeoutu. Identyczny historyczny replay nie wywołuje nowego source resolve lub gotowości e-mail.

Zachowano semantykę 3D–3F: trwały klucz/rezerwacje, savepoint rozpoznanych odmów, odrębność błędu technicznego i biznesowego, oryginał vs bieżący stan, izolację i aktualne prawa. Nie przeniesiono ograniczenia kontrahenta do inicjatora na faktury. GUS nie dodaje GusApply do wejścia serwera ani nie aktualizuje frozen requestu; ewentualny rzeczywisty Detach jest objęty już opisanym protokołem. **Nie stwierdzono regresji R01 po GUS-01.**

Kontrakt pozwala niezależnym wykonawcom uzyskać tę samą semantykę dopuszczalności, wyboru wersji i konfliktów. Konkretna implementacja projekcji i jej wektory nadal wymagają późniejszej weryfikacji wykonawczej. Ocena dotyczy funkcjonalnej zgodności istniejącej idempotencji; nie prowadzono analizy kryptograficznej.

## 4. S7-PLAN-AUD-R02 i GUS-01 — rozliczone w pełni

**Ocena: rozliczone w pełni dokumentacyjnie.** Podstawa: C §5.3–5.5.8, w.137–322; A §5.1; P §3.5–3.6/5.3/6 i karty C/D/E/H/I/J; REM §4/6. Przyjęto wiążący wariant GUS-01 A z UX, zamiast wymagać ponownego wyboru właściciela lub utrzymywać wcześniejszy zakaz każdej aktualizacji bez wspólnego NIP.

### 4.1. Zgodność z rzeczywistą integracją

[GusContractorDto](../xKsef.Api/Contracts/Contractors/GusContractorDto.cs) oraz [GusEntity/GusAddress](../xKesf.Application/Gus/GusEntity.cs) nie dostarczają Contacts, GLN, EORI, korespondencji ani katalogowych ID/RowVersion. KRS w podstawowym BIR nie jest wyprowadzany z kryterium szukania, ShortName w DTO jest null. Aktualny [reader React](../xKsef.Web/src/features/contractors/ContractorApiContracts.ts#L69) wymaga części nullable właściwości i nie zachowuje presence; C w.239 jawnie zleca dostosowanie go do nowego kontraktu, z zachowaniem wymagalności fullName/REGON/envelope.

Obecna faktura ma osobny [callback GUS](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L194), a [createdContractor](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L109) wywołuje pełną podmianę po odczycie utworzonego rekordu. Dialog katalogu ma własny [mapper](../xKsef.Web/src/features/contractors/GusContractorMapping.ts) i [asercje czyszczenia null/pustych pól](../xKsef.Web/src/features/contractors/GusContractorMapping.test.ts), a [fetch dialogu](../xKsef.Web/src/features/contractors/ContractorDialog.tsx#L130) obecnie automatycznie stosuje pojedynczy wynik. C w.279 i GUS-N13 wymagają zmiany także tego konkretnego zachowania i jawnego rozliczenia dotychczasowych asercji. Poprawka nie ogranicza się już do katalogowego selectContractor.

### 4.2. Pustka i tożsamość — wszystkie wiążące gałęzie UX

| Przypadek | Ocena kontraktu i wymagany skutek |
|---|---|
| Pusty Buyer | C w.188–190 wymaga neutralności wszystkich danych Party, statusów, audytu, linku, metadanych, pending intents oraz raw/invalid tej strony. Sam brak nazwy/NIP nie wystarcza. Country PL, kontakt null/null, GLN="0", spacje lub link wykluczają pustkę. Fill bez dodatkowego pytania o cel |
| Ten sam NIP | Poprawny NipKey z istniejącym checksum, dozwolonymi separatorami i normalizacją tylko kopii do porównania. Domyślne Update; pełne Replace pozostaje osobną jawną opcją. Update zachowuje trójkę i link |
| Inny NIP | Dwa różne poprawne porównywalne klucze: tylko Replace albo cancel. Update jest niedopuszczalne także w typowanym handlerze, nie tylko disabled w UI; GusIdentityConflict bez mutacji |
| VAT UE PL | Alias tylko dla poprawnej gałęzi PL i numeru będącego NipKey. Równość/różnica klasyfikowana jak wyżej; porównanie nie konwertuje EuVat na Nip i nie potwierdza rejestracji |
| Inny VAT UE / Other / brak numeru / błędna lokalna trójka | Niejednoznaczność i jawny cel bez domyślnego Update. Other, także Other/PL lub podobne cyfry, nie jest automatycznie NIP. Zajęta/niepełna trójka pozostaje w Update; całkowicie pustą neutralną można uzupełnić według I09 |
| Niepoprawny wynik GUS | Błędny niepusty NIP, zły typ lub wymagany brak response nie staje się cichym None. Query Nip Q i wynik o innym NIP: błąd bez apply; REGON/KRS/query nie uzupełniają brakującego NIP |
| Snapshot kontra kartoteka | Bieżący snapshot jest autorytetem celu GUS. B=A/K=B/G=A nadal Update z linkiem i osobną informacją o rozbieżności K; B=A/K=B/G=B tylko Replace i odłączenie, mimo zgodności G/K |

[ContractorIdentifierValidator](../xKesf.Application/Contractors/ContractorIdentifierValidator.cs#L12) rzeczywiście dopuszcza ASCII cyfry/spacje/myślniki i sprawdza długość oraz checksum NIP. [Normalizer](../xKesf.Application/Contractors/ContractorIdentifierNormalizer.cs) używa Trim/rozpoznania pustki. Kontrakt NipKey nie usuwa dowolnych znaków, nie dopisuje PL i nie używa konwersji do liczby. Nie ma ukrytego dopasowania po nazwie, adresie lub powiązanym rekordzie.

### 4.3. Pola, dane niedostarczone i metadane

GUS-I01–I13, K01–K06, F01–F12 i U01–U04 określają wejście oraz wynik. Missing, null, blank i supplied mają odrębne stany w propozycji; **pierwsze trzy nie są clear w Update**. Zły typ, błędny NIP i ponadlimitowa nowa projekcja dają brak apply zamiast obcięcia lub fallback.

Do Buyer przechodzą tylko fullName→Name, dozwolony NIP oraz składniki siedziby→Line1/Line2/kraj PL według opisanego mapowania BIR. REGON/KRS/shortName i dodatki administracyjne nie są nowymi polami faktury lub identyfikatorem Other. PL w adresie nie staje się krajem identyfikatora ani decyzją VAT.

**Istotna granica częściowego adresu jest jawna:** linie InvoiceAddress są niepodzielnymi tekstami. F03/F04 i przykład w C w.256 określają building-only jako kandydat całej nowej linii z pełnym diff starej linii, wskazaniem brakujących składników i zgodą na realną stratę. Nie ma parsera starego tekstu ani cichego mieszania fragmentów. Brak wszystkich nowych składników danej linii zachowuje ją; bez nowych linii nie powstaje automatycznie adres/kraj. To odróżnia jawnie zaakceptowaną zamianę niepustej linii od potraktowania samego missing jako polecenia clear. N07 wymaga rozróżniającej próby, nie tylko kompletnego adresu.

Update zachowuje oba GLN, całą korespondencję, Contacts i kolejność/raw, EORI, pozostałe liście/kwalifikacje Buyer, SourceContractorId i rzeczywiste baseline/wersje katalogu. Zmienione wartości są lokalną edycją, a nie nowym baseline. Pending Select/Refresh/LinkCreated nadal muszą przejść kontrolę aktualności przy save; GUS nie odnawia ich ważności.

Replace buduje nowy Buyer bez starych danych/linku/aktywnego binding i anuluje tylko intencje tej poprzedniej strony. Wymagany względem zapisanego kontekstu Detach zachowuje bazową InvoiceVersion; nie tworzy fikcyjnego Select/Refresh GUS. Seller, produkty, globalne Fa3.Qualifications i dawna historia pozostają. Nie tworzy się GUS RowVersion, katalogowego source snapshotu, rejestru GUS ani serwerowej intencji GusApply. Backend nie ma obiecywać odróżniania takiego samego dopuszczalnego Buyer wpisanego ręcznie — jest to już dozwolona lokalna edycja nabywcy.

### 4.4. Wszystkie pozostałe wejścia Buyer

| Trasa C §5.3 | Ocena skutku i powiązania z testami |
|---|---|
| P01 inny ContractorId | Pełny Select U07, także dwa rekordy o tym samym NIP; pełne dane nowego źródła, realna strata/zgoda, nowe kontrolowane pochodzenie. C4/L02/L05 |
| P02 ten sam SourceContractorId | Otwiera D03, bez resetu także przy lokalnie zmienionym NIP. C4/L05 |
| P03 Refresh D03 | Wybrane posiadane grupy, null/[] widoczne, niewybrane i własne wersje zachowane; jedna zgoda w dialogu D03. C1–C4/L03 |
| P04 Dodaj i wstaw | Create i osobny chroniony P01. Cancel/stale przy wstawianiu nie cofa utworzenia rekordu. E4/L07 |
| P05 fetch/lista GUS | Propozycja bez zmiany faktury; pobranie nie jest zgodą na apply. C5/N12 |
| P06 zastosowanie GUS w fakturze | Fill/Update/Replace i klasy tożsamości według GUS-01, pola/presence/link/strata kompletne. C5/I/K/F/U/N |
| P07 GUS w dialogu kartoteki | Tylko jawny supplied prefill, także jeden wynik bez auto-apply; C01–C06 i GLN zachowane, brak auto-save i mutacji faktury. E4/C5/N13 |
| P08 ręczny liść | Tylko edytowany liść, bez odtwarzania całego Party; brak dialogu na każdy klawisz. Link i baseline pozostają. D5/L08 |
| P09 rodzaj/alternatywa tożsamości | Spójna trójka D07, 16 par, self no-op, realna utrata/cancel; bez inferencji kraju/VAT lub przepinania linku. D3/D5 |
| P10 usunięcie grupy/adresu/kontaktu | Zakres straty obejmuje wszystkie liście usuwanego obiektu, np. jego GLN/telefon, a nie inne grupy. D5/L08 |
| P11 detach/jednorazowy | Dane zachowane, usunięty bieżący związek/pending intencje jawnie; odznaczenie jednorazowego tylko fokus lookupu. C4/D5 |
| P12 D04 Prefill/Create | Kopia do dialogu, niezależny create, brak mutacji Buyer; unknown zachowuje frozen input. E1–E4 |
| P13 D04 LinkCreated | Tylko zweryfikowany ID/rezultat w aktualnym kontekście; bez podmiany danych lub fałszywego baseline. E3/E4 |
| P14 backend ID-only/nowy SourceContractorId | Nowe źródło wymaga protokołu, nie starego okrojonego mappera w PrepareParty. Zwykły zapis snapshotu nie staje się Select. C3/C4 |
| P15 new/load/saved | Buyer=null nowego Draft albo pełny zapisany stan, bez auto-refresh; późny save nie usuwa nowszej edycji/intencji. C4/H3 |
| P16 D10 przyjęcie serwera | Sam GET/diff bez mutacji; świadome przyjęcie całego stanu z trzema buforami i ochroną realnej straty. H2/C4 |

C w.141–145 i L01–L09 wspólnie obejmują pełny pre-state, niewidoczne pola, kwalifikacje/audyt, raw/invalid/dirty, link/baseline/intents oraz cancel/close/odmowę. Null/empty różnią się od zero/false i tekstu z zerami. Nie przeniesiono własności katalogu na globalne kwalifikacje dokumentu i nie dodano automatycznych potwierdzeń podatkowych.

### 4.5. Aktualność, równoległość i wystarczalność dowodów

C §5.5.6 oraz N09–N15 wymagają editorBarrier, lokalnej generacji i tokenu tenant/session/documentKey/InvoiceVersion/clientRevision/Buyer/link/source context/query. A→B→A także unieważnia odpowiedź. Tylko najnowsza nieanulowana generacja może zmieniać results/loading/error; stare success/error/finally są ignorowane również po nieskutecznym Abort. Zmiana celu unieważnia diff/zgodę, double apply blokuje consumed proposal, no-op Update nie zwiększa dirty.

Dla P07 token dotyczy konkretnego dialogu i jego rewizji, bez fikcyjnego InvoiceVersion samodzielnej kartoteki. Kontekst faktury dla późniejszego linku pozostaje osobny. Cancel/error/403/429/5xx/stale nie zmieniają pre-state, nie ożywiają starego wyniku ani nie tworzą kontrahenta. Unknown create/PUT i bieżące prawa nie są obchodzone przez GUS.

T7-C4/C5/D5/E4/H2/I5/J3 wiążą te rozróżnienia z K7 i odbiorami pakietów. N16 wymaga rzeczywistego save/GET/SQL obu celów oraz niezmienionych danych/wersji/rejestrów kontrahentów; fixture może zastąpić wyłącznie zewnętrzne GUS. Techniczne liczniki/sesje/quota GUS są jawnie wyłączone z obietnicy braku biznesowego DML — zgodnie z rzeczywistą integracją, bez fałszywej gwarancji „zero jakichkolwiek zapisów po fetch”.

**Wniosek:** pierwotna luka niepełnego wykazu wejść i nieokreślonej ochrony GUS została usunięta. GUS-01 współistnieje z D03/D04/D07/U03-B/U06/U07: nie jest katalogowym Refresh, nie podmienia LinkCreated, nie tworzy pochodzenia źródłowego i nie uchyla kontroli zapisu. Brak potrzeby nowej decyzji właściciela dla opisanych gałęzi.

## 5. S7-PLAN-AUD-R03 — rozliczone w pełni

**Ocena: rozliczone w pełni dokumentacyjnie, bez pozostawienia pierwotnego Low planu.** Podstawa: C §6.3, w.416–445; A §6.5; P §3.5/7G/5.3, T7-G5/I3/I5/J3; REM §5. Nie zmieniono etykiet lub treści żadnego istniejącego snapshotu.

### 5.1. Uzasadnienie i niezależne osie wersji

[SnapshotCapture](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotCapture.cs#L10) obecnie zapisuje RulesVersion=issuance-v2, a [istniejący test](../xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs#L107) jawnie to sprawdza. [IssuanceValidator](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs#L43) kontroluje tu m.in. XML kontaktów, bez nowej reguły formatu. Zaplanowane dodanie reguły wymaga rozliczenia rzeczywistego nowego zestawu gotowości, nie zmiany samej etykiety w teście.

Kontrakt rozdziela **HashVersion sales-invoice/v5** dla wejścia/replay, **ProjectionVersion fa3-model-v4** dla nowych metadanych danych/capture/disclosure, **RulesVersion issuance-v3** dla wykonanej gotowości oraz niezmienione **CalculationVersion sales-v4** i istniejący ModelVersion. Nowy approval bez nowych metadanych stron może mieć dawną projekcję danych i issuance-v3; nowa projekcja v4 z dawną/null/nieobsługiwaną RulesVersion jest niedopuszczalną nową kombinacją. Nie rozszerzono tej odmowy na wcześniej odczytywane historyczne etykiety.

Odczytany lokalny [TAdresEmail](analysis/fa3-sources/ElementarneTypyDanych_v10-0E.xsd) rzeczywiście ma bazę xsd:token, minLength 3, maxLength 255 i wzorzec `(.)+@(.)+`. EmailFormat-v1 jest zamrożonym sprawdzeniem kopii, bez zmiany zapisanego tekstu, RFC/DNS/MX, liczenia @ lub wymagania kropki domeny. Zachowano surowe limity/XML; null nie jest tym samym co jawny pusty tekst. Nie przeprowadzano zewnętrznej weryfikacji aktualności schematu ani wykonania tej przyszłej reguły.

### 5.2. Macierz zgodności i skutków

| Scenariusz C | Ocena rozliczenia |
|---|---|
| V01 historyczny snapshot | Bajty, etykieta, kontakty i audyt zachowane; brak latest walidacji, cofania lub nowego capture podczas GET/historii/compare |
| V02 zwykły GET/PUT starego Draft | Niezmienione kontakty i dopuszczalny strukturalnie zapis nie są blokowane samym nowym formatem; bez czyszczenia lub automatycznej migracji |
| V03 świadoma edycja kontaktów Draft | Raw/invalid/null/pusty tekst/kolejność zachowane. Dopuszczalny strukturalnie save nadal możliwy; jawna gotowość v3 wskazuje indeksowany InvalidEmailFormat |
| V04 Select/Refresh | Kopiowane dokładne wartości wybranej grupy, także historycznie niezgodne; bez naprawy/odznaczenia Contacts. Gotowość ocenia również zachowane niewybrane kontakty |
| V05 nowe dane źródeł | Nowe jawnie podane Contacts profilu/katalogu mają EmailFormat-v1 i 400 przy błędzie; null jest dozwolone. Legacy missing zachowuje listę bez traktowania jej jako nowego inputu; present lista jest sprawdzana |
| V06 niezapisana faktura | Validate bieżącego requestu identyfikuje issuance-v3, ma właściwe cele i rewizję; zero SaveChanges/identity/receipt/historii/zmiany wersji |
| V07 nowy approval | Rzeczywista wspólna walidacja v3 tego samego payloadu, także dla supplied result writerowi i po unapprove; nowe capture zawsze issuance-v3. Stary approval pozostaje |
| V08 historyczny replay | Najpierw tożsamość wejścia z R01, potem Original bez nowej walidacji/etykiety. Zmieniony kontakt pod tym samym kluczem nie jest identycznym wejściem |
| V09 Approved/Issued i istniejący proces | Odczyt i comparison w zamrożonym kontrakcie, bez wymagania latest gotowości lub zmiany danych już zatwierdzonego dokumentu; bez implementacji issue w etapie 7 |

[Reader](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceApprovalSnapshotReader.cs), [SnapshotValidation](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotValidation.cs#L8) i [comparison](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceApprovalSnapshotWriter.cs#L29) obecnie sprawdzają zamrożoną strukturę/tożsamość/arytmetykę bez uruchamiania aktualnego kalkulatora lub IssuanceValidator. C w.434 zachowuje tę zasadę; tylko dla nowo oznaczonego v3 wymaga zamrożonej czystej reguły tej wersji, nigdy „latest”. C w.443 dodatkowo zabrania ukrywania aktywnej nowej semantyki agregatu przez jej usunięcie ze starej projekcji porównania.

T7-G5 rozdziela stary fixture issuance-v2 z e-mail `abc`, nową diagnozę InvalidEmailFormat oraz nowy approval issuance-v3. Wymaga granic, XML/xsd:token na kopii, indeksów i niezmienności danych. Nie wystarczy podmiana tekstu stałej dotychczasowej asercji. Helper źródeł dostarcza 7A, 7B go używa, a 7G wiąże go z nową gotowością/capture; zależność 7A→7B jest jawna.

GUS Update zachowuje stare kontakty, również niezgodne z v3. Nie tworzy nowego pochodzenia ani nie uruchamia nowego approval, a identyczny replay pozostaje poza ponowną walidacją. N18 i T7-I5/J3 wymagają tego przekroju. **Nie stwierdzono regresji R03 po GUS-01.**

## 6. Macierz zgodności wszystkich 18 decyzji

Wszystkie oceny dotyczą zgodności aktualnego projektu i wymagań przyszłego dowodu, nie ich wykonania. Podstawowe warianty D porównano również z kartami historycznego przeglądu; bieżące zlecenie bezpośrednio potwierdza wiążący status wszystkich 18 oraz szczegóły GUS-01.

| Decyzja | Ocena semantyki po poprawkach | Obowiązkowy ślad realizacji/dowodu |
|---|---|---|
| D01 A+A1+L1 | Zgodna: tenantowy profil, NIP read-only, osobne delegowane Manage, historia bez rebind. O01 pierwszego audytu rozliczone granicą odbioru 7A kontra 7C/7I | C §1/7/8; P 7A/7C, T7-A1–A3/C2/I3, K7-02/09/19 |
| D02 C | Zgodna: zamknięte F01–F12, pełne dane stron, miejsce wystawienia, kod 8 i akcyza z granicą U01; reguła e-mail rozliczona odrębnym issuance-v3 | C §3/6.3; P 7D/7G, T7-D1/D4/G3/G5, K7-13/14 |
| D03 B | Zgodna: świeże źródło, maski i kontrola intencji, brak rebase, niewybrane i utrwalone wersje zachowane. GUS jest lokalną zmianą, nie fikcyjnym providerem D03 | C §5/5.5.5; P 7C, T7-C1–C5, K7-03/16/20 |
| D04 B | Zgodna: prefill/create/link oddzielne, trwały wynik, LinkCreated bez podmiany Party. Stary AddAndInsert przechodzi odrębny Select | C P04/P07/P12/P13; P 7B/7E, T7-B2/E1–E4, K7-05/15 |
| D05 A | Zgodna: sześć trybów/36 par, atomowa utrata/cancel, self no-op, SameAsIssueDate, brak czyszczenia historii | P §2.3/7D, T7-D2, K7-04 |
| D06 B | Zgodna: nowy niezapisany payload, wspólne reguły, wynik rewizji, cele i brak DML. Nowa gotowość v3 nie jest nowym obowiązkiem zapisu Draft | C §6/6.3; P 7G, T7-G1–G5, K7-06/19 |
| D07 B | Zgodna: 0/1/wiele, 16 par, osobny kraj Other; PL VAT alias służy wyłącznie porównaniu GUS, bez konwersji lub kwalifikowania VAT | C I03–I10/P09; P 7D, T7-D3/D5/C5, K7-04/16 |
| D08 B | Zgodna: ruch góra/dół/klawiatura, stałe GUID, Ordinal i reopen, wszystkie dane/snapshoty/finanse przy ID | P 7F, T7-F1–F3, K7-17 |
| D09 A | Zgodna: oba zamknięcia i wiele paneli pozostają; brak ponownego otwierania 4C lub zmiany kodu tylko dla dokumentacji | P 7F, T7-F2, K7-10/17 |
| D10 B | Zgodna: rozdzielone konflikty i unknown, frozen create, trzy bufory PUT, brak auto-PUT/merge. R01 domyka znaczenie historycznego replay | C §6.2; P 7H/5.3, T7-B5/H1–H3/I5, K7-08/18 |
| U01 A | Zgodna: exact/null/0 ExciseAmount, bez drugiego doliczenia, ExciseRefund tylko preserve z edytorem w 10 | C §3; P 7D/7F/7G, T7-D4/F3/G3, K7-07/14 |
| U02 A | Zgodna: waluta faktury, wszystkie nie-null kwoty w tym 0 czyszczone jedną istniejącą zgodą; cancel/GET/zwykły save bez clear | P §2.2/7D, T7-D4/I4, K7-14 |
| U03 B | Zgodna: pełne C01–C06 we wszystkich warstwach/mapowaniach, presence/legacy/root token, bez kraju z adresu lub auto-sync. GUS nie uzyskuje własności nowych danych katalogu | C §3.2/4/5.5; P 7B–7E, T7-B1/B4/C3/E1/I3, K7-13/20 |
| U04 A | Zgodna: ograniczone jądro, typowane adaptery, osobny rejestr kontrahenta, stare storage/klucze/wyniki/hash zachowane, pogłębiony audyt 7B z nową bramką R01 | C §6.1/6.2/8.1; P 7B/4.1, T7-B2/B3/B5/I1/J3, K7-15 |
| U05 A+A | Zgodna: Manage niezależne od Read; tylko nowy kontrahent initiator-only status/replay, bez Contractors.Write i zmiany polityki faktur | C §7; P §3.4, T7-A2/B3/H3, K7-02/08/19 |
| U06 A | Zgodna: nowe przyjęcia źródła kontrolowane, stare snapshoty/replay i niezmieniony zwykły PUT zachowane; brak fake provenance, backfill, przejściowego bypassu i starych writerów w rollout | C §6.2/6.3/9; P 7C/7I, T7-A3/C3/I3/I5, K7-09/19/20 |
| U07 A | Zgodna: pełny Select innego ContractorId bez dziedziczenia, ten sam ID→D03, LinkCreated/detach bez utraty wartości. GUS-01 ma osobny, jawny cel zgodny z najnowszą decyzją | C P01–P16/§5.5; P T7-C4/C5/E4, K7-03/05/16 |
| GUS-01 A + UX | Zgodna ze wszystkimi wskazanymi w zleceniu gałęziami: pusty Fill, same default Update, different tylko Replace, ambiguous jawny cel, outside-GUS/link preserve, diff/zgoda/cancel i brak auto-CRUD/kwalifikacji | C §5.5 I/K/F/U/N; A §5.1; P §3.6/5.3/6, T7-C5/E4/I5/J3, K7-01/03/04/05/08/10/12/13/16/18/19/20 |

Nie wykryto aktywnego powrotu do odrzuconych wariantów: globalnego profilu TaxEntity, ręcznego Seller, automatycznego priorytetu numeru przy wielu identyfikatorach, ograniczonego U03, braku trwałej idempotencji nowego D04 lub odłożenia zaakceptowanych D08/D10. Historyczne warianty w pierwotnych analizach nie są bieżącym kontraktem. Decyzja GUS-01 rzeczywiście zastąpiła wcześniejszą rekomendację blokowania każdego Update bez wspólnego NIP.

## 7. Kompletność K7-01–K7-20

Wszystkie 20 kryteriów ma planowany rezultat, rodzinę dowodów i miejsce odbioru. P §3.5 i §5.3 czynią szczegółowe macierze C integralnymi wymaganiami, więc ich powiązania nie są jedynie opcjonalnymi sugestiami przy szerokim nagłówku T7. **Nie jest to zaliczenie żadnego K7 wykonaniem w tej sesji.**

| K7 | Ocena pokrycia po poprawkach i istotny przyszły dowód |
|---|---|
| 01 | Nowa/częściowa faktura i realny UI–API–SQL–reopen. GUS nie zalicza ochrony utraty samym pustym formularzem; T7-C5/I5 obejmuje zdefiniowany Fill |
| 02 | Tenanty wspólnego TaxEntity, obcy tenant, Manage/Read/grant/revoke. Odbiór profilu 7A oddzielony od protected write Seller w 7C/7I |
| 03 | Pełne Party i metadane, 64/32 maski, null/[]/nieposiadane, cancel/race. Wszystkie P01–P16 i GUS Update/Replace mają porównanie pre-state oraz SQL |
| 04 | 36/16 przejść, kind/number/country, self/cancel/stale. NipKey i PL VAT alias bez obejścia D07 lub uznania Other za NIP |
| 05 | Pełny prefill C01–C06, create/link/save oddzielne. E4/N13 obejmują stary AddAndInsert i GUS w dialogu z preserve oraz bez single-result auto-apply |
| 06 | Lokalny request B różny od zapisanego A, indeksy/GUID/cele, stale response i zero DML. Nowy response issuance-v3 oraz T7-G5 |
| 07 | Zamrożone wektory sales-v4, B2, Net/Gross, precyzja/rabaty/VAT PLN i źródła produktów. Akcyza bez drugiego doliczenia, bez przywrócenia 4B-B |
| 08 | Tenant/CSRF/revoke/inicjator i osobne konflikty. Nowe N pod każdym v1–v4 odrzucone przed replay, GUS konflikt zabroniony również w handlerze |
| 09 | Stare dane/hash/receipt/snapshoty, upgrade/restore i rollout. R01-M oraz R03-V rozliczają starą historię bez przepisywania lub nowych etykiet |
| 10 | Natywne gesty/preview/fokus/panele/mały viewport/ostatnia linia i koszty do 10000 linii. GUS ma dokładne cztery klasy UX i brak zbędnej zgody przy braku straty |
| 11 | Pięć rozłącznych zestawów, zachowane 6507 rejestracji, jawny przyrost i jeden pełny Playwright retries=0; failed/timeouty nie znikają przez retry |
| 12 | Dossier źródło→asercja→raw, manifesty i cleanup; 18 decyzji oraz niezmienione pięć Low/4B-B. Macierze i ich liczniki nie są wynikami testów |
| 13 | F01–F12 i C01–C06 z limitami/edytorami/preserve/SQL; pełny samodzielny katalog. GUS nie posiada GLN/EORI/Contacts/korespondencji; skutki Update i Replace odrębne |
| 14 | Akcyza exact/null/0/max/over/skala/raw, jeden istniejący dialog waluty i pełny cancel, zwykły save/GET bez clear, kopia/ruch/reopen |
| 15 | Typowane jądro/rejestr kontrahenta, atomowy biznes+receipt, savepoint/restart/kill/COMMIT i stare storage. B5 obowiązkowo bada granicę zapisanej projekcji |
| 16 | Serwerowa weryfikacja rzeczywistych źródeł i per-group baseline. Wszystkie trasy Buyer, brak GUS RowVersion/GusApply, Update nie odnawia pending intents, Replace odłącza tylko Buyer |
| 17 | Stałe GUID, raw/invalid i źródła przy ruchu, niezmienne mapy finansów oraz atomowy SQL Ordinal/reopen; bez nowego endpointu lub ID |
| 18 | Frozen create bez dopisywania nowego protokołu, trzy bufory PUT i brak auto-PUT/merge. Generacje GUS chronią też error/finally i A→B→A, nie zmieniają unknown input |
| 19 | Źródłowość Seller, brak profilu i historyczna kompletność; walidacja bez mutacji. Nowy approval v3 odróżniony od starego odczytu/replay; GUS nie usuwa starego invalid e-mail |
| 20 | Każdy writer i dziecko zmienia root token, spójny read i merge presence pod ochroną; order/foreign/DML-before-declare/revoke/rollback. GUS generacja nie udaje RowVersion lub lease, biznesowy katalog pozostaje niezmieniony |

Obiektywność kryteriów poprawiono przez konkretne negatywne przypadki: stary klucz z nową intencją przy tych samych wartościach Party; pełny Buyer podmieniany osobnym callbackiem GUS; zachowany stary e-mail czytany bez v3, ale odrzucony przy nowym sprawdzeniu gotowości. Sprawdzenie samego VersionFor, sum finansowych lub nowej tekstowej stałej nie spełnia tych kryteriów.

## 8. Przekrojowa kontrola regresji dokumentacyjnej i pakietów

### 8.1. Wszystkie 11 kart i zależności

| Pakiet | Sprawdzona granica i ocena |
|---|---|
| 7.0 | Dokumenty/18 decyzji/kontrakty i obecny reaudyt T7-0R przed akceptacją. Brak przeniesienia reaudytu planu dopiero do przyszłego 7J |
| 7A | Profil/provider/prawo i zamrożony helper nowych kontaktów. P w.277/284/286/287 wyraźnie ogranicza odbiór do tej części, bez samodzielnej deklaracji szczelności zapisu Seller |
| 7B | Pełne U03-B/root token/legacy i ograniczone jądro. Nowe B5/ingress oraz pogłębiony niezależny audyt obejmują R01 i Contacts R03, nie tylko UI klienta |
| 7C | Pełny protokół stron, protected write i P01–P16/GUS classifier/presence/generacje. Właściwe miejsce pełnego dowodu U06; C4/C5 i SQL/capture obowiązkowe |
| 7D | F01–F12, daty/tożsamość/akcyza i dialogi/raw współpracujące z GUS. Bez nowego kalkulatora lub kwalifikacji; 36/16 par pozostają |
| 7E | Istniejący dialog, pełny prefill/idempotentny D04, P07 oraz odrębny Select AddAndInsert. Create nie jest transakcją faktury, LinkCreated nie kopiuje korekt |
| 7F | Ograniczony reorder i zachowanie paneli, źródeł i kwot. Brak nowej funkcji GUS; dane stron mają przetrwać ruch |
| 7G | Current validation i cele, wspólna gotowość/capture issuance-v3, bez zapisów w celu sprawdzenia. Historyczny reader/replay nie woła latest |
| 7H | Original/Current/unknown, kody R01 i frozen input; niepewny PUT z trzema buforami i bez automatycznych komend. GUS nie obchodzi pending/unknown |
| 7I | Integracja wszystkich pakietów, upgrade/restore, pięć zestawów i I5. GUS przez fixture, faktura/API/SQL rzeczywiste; pełne końcowe kontrole i historia failed |
| 7J | Osobny przyszły audyt kodu/dowodów po 7I z J3 i własnymi kontrprzykładami. Brak samodzielnego odbioru, audytu własnych poprawek lub domyślnej publikacji |

Zgodny w A/P/C/REM graf jest acykliczny:

```text
7.0 → 7A / 7D / 7F
7A → 7B
7A + 7B → 7C
7B + 7C + 7D → 7E
7A + 7C + 7D → 7G
7B + 7C + 7E → 7H
7A–7H → 7I → 7J
```

Nowa krawędź 7A→7B jest uzasadniona jednym zamrożonym helperem kontaktów dostarczonym przed walidacją nowych C05. Nie tworzy cyklu przez UI 7G. Integracja G z E/F/H pozostaje w 7I; graficzna kolejność liter nie oznacza obowiązku całkowicie sekwencyjnego kodowania. Pełny rollout jest dopiero po integracji, bez starych writerów i ulg dla fixture. Podział prac nad GUS między C/D/E/H ma wskazany wspólny kontrakt oraz końcowy dowód I/J.

### 8.2. Szczególny zakres audytu architektury 7B

Zachowano wszystkie istotne punkty AUD §6, a nowe P w.305/448 i C §6.2 doprecyzowują brakujący wcześniej punkt reprezentowalności. Sprawdzono je wobec rzeczywistych zależności [executora](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs), [fakturowych FK/CHECK](../xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs), [własności i hierarchii transakcji](../xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs), [source locks](../xKsef.Infrastructure/Persistance/SalesInvoiceSourceLocks.cs), [persistence scope](../xKsef.Infrastructure/Persistance/SalesInvoicePersistenceScope.cs) i [repozytorium kontrahenta](../xKsef.Infrastructure/Persistance/Repositories/ContractorRepository.cs).

| Ryzyko architektoniczne | Kontrakt i wymagany przyszły dowód zachowane po poprawkach |
|---|---|
| Nadmierna ekstrakcja | Tylko małe jądro UoW/auth/klucz/checkpoint/atomowość/replay/unknown z typowanymi adapterami; bez platformy komend i przebudowy produktów |
| Zmiana starego kontraktu faktur | Te same storage/namespace/PK/FK/CHECK/rezerwacje/wyniki i v1–v4; dosłowne wektory oraz komendy przed/po ekstrakcji |
| Pomylenie agregatów i dostępu | Osobny rejestr kontrahenta PK(TenantId,OperationId), brak podstawiania ContractorId jako InvoiceId; initiator-only tylko dla nowego kontrahenta |
| Utrata auth podczas wait/replay | Auth przed kluczem, po wait i przed faktycznym COMMIT/odpowiedzią; tenant i bieżące prawa sprawdzane również dla historycznego wyniku |
| Transakcja i odmowa | Czysta własna jednostka, brak dowolnego parent/nested BeginTransaction, staging w rozpoznanej transakcji, savepoint i trwała znana odmowa; dirty/foreign/rollback negatywnie |
| Błędne rozstrzygnięcie COMMIT | Oba okna przed/po, kill/restart i zachowane wejście, pełny końcowy SQL/receipt/replay każdej próby. Timeout/404 nie są dowodem odmowy |
| Odwrócenie blokad | Zachowany porządek auth→operation→invoice/header→serie/liczniki→VAT/katalog/produkty→źródła stron→DML. Guardy nowych namespace wymagają implementacji i prób; globalny X tenanta lub konwersja S→X nie są rozwiązaniem |
| Pozorny token źródła | Każdy writer core/dzieci/aktywności/kolejności dotyka korzenia, spójny odczyt i merge aktualnego agregatu pod ochroną. Samo dodanie RowVersion nie wystarcza |
| Zgubienie nowego wejścia | R01-M/B5: typed/JsonElement/HTTP, poprawne i błędne wrappery, v5 razem z produktami i zachowane dawne replay. Nie wystarczy dodatni test VersionFor |

Obecne [OperationAuditTests](../xKsef.Tests/Integration/SalesInvoiceOperationAuditTests.cs) i [OperationTests](../xKsef.Tests/Integration/SalesInvoiceOperationTests.cs) mają m.in. corrected input, unknown hash, kill/COMMIT, savepoint i niezmienność wyników. Odczytano ich zakres jako istniejący punkt kontroli; nie przedstawia się ich jako wykonanego dzisiaj dowodu nowej architektury. Wymagania 3D–3F nie zostały zniesione przez wspólny kernel lub nową regułę kontaktów.

**Ocena 7B:** na poziomie planu zakres bezpieczeństwa i niezależnej weryfikacji jest wystarczający do rozpoczęcia późniejszego, osobno zleconego wykonania. Sam niniejszy reaudyt nie potwierdza bezpieczeństwa przyszłej ekstrakcji.

### 8.3. Zachowanie zakresu i historii

Nie wykryto zmiany sales-v4, VAT/B2/algorytmów finansowych, autonomii dokumentu lub zasad źródeł produktów. IssuePlace/Contacts/GLN/EORI/korespondencja/kwota akcyzy pozostają jawnym wcześniejszym zakresem D02-C; ExciseRefund nadal bez edytora w 7. GUS nie kwalifikuje podatkowo dokumentu, nie nadaje VAT ani nie potwierdza IsEuVatRegistered/PlPrefix/TaxpayerStatus.

M7-A/B1/B2/C pozostają logicznymi, przyszłymi migracjami addytywnymi, bez zmiany istniejących plików lub backfill historii. Upgrade, Down refusal, restore/roll-forward i zgodne binaria mają własne przyszłe dowody; starszy request do nowego serwera jest odróżniony od niedopuszczalnego starego writera. Nie rozszerzono planu o autosave/lease/auto-merge etapu 9, XML/PDF etapu 11 lub procesy issue/KSeF kolejnych etapów. Sprawdzenie wpływu nowej reguły na istniejący approval nie jest uruchomieniem nowego procesu wystawiania.

## 9. Rejestr nowych ustaleń oraz obserwacje

### 9.1. Nowe ustalenia

| Severity | Liczba nowych S7-PLAN-REAUD-Rxx |
|---|---:|
| Critical | 0 |
| High | 0 |
| Medium | 0 |
| Low | 0 |

Nie nadano nowych identyfikatorów. Nie pozostał kontrprzykład z AUD R01–R03 wymagający dalszej poprawki planu przed rekomendacją odbioru. Nie zaklasyfikowano zaakceptowanego Update w niejednoznaczności, historycznego snapshotu bez rebind, legacy bez tokenu lub zachowania GLN przy lokalnej zmianie adresu jako nowych błędów tylko z powodu możliwości wyboru innego wariantu.

### 9.2. Obserwacje i granice interpretacji

- **Walidacja current kontra po ID:** zbiorczy wiersz A §6.5 w.238 dotyczy wspólnej reguły issuance-v3, a nie rozszerzenia transportu starego validate-issuance o niezapisany formularz. Konkretne kontrakty C w.334, P w.144/386 i opis referencji w A §3 odróżniają nowy validate-draft (bieżący request) od zachowanego validate-issuance po ID (zapisany agregat). Nie uznano skrótu tabeli za osobną decyzję zmiany istniejącego API. Przyszły kontrprzykład zapisany A/lokalny B nadal musi dowodzić działania nowego endpointu.
- **Pamięć klienta:** O02 pierwszego audytu pozostaje jawnym ograniczeniem sesji przeglądarki. Backendowy restart/kill z zachowanym frozen input nie dowodzi odzyskania niezapisanej pracy po utracie całej przeglądarki. Nie jest to nowy dług ani zgoda na autosave.
- **Koszt i liczniki:** 97 wierszy to wykaz tras/scenariuszy, z których część wymaga iloczynów wariantów; nie 97 rejestracji lub zaliczonych testów. Duże dokumenty, locki i nowe callbacki nadal wymagają rzeczywistego wykonania, bez podnoszenia deadline dla zielonego wyniku lub deklaracji SLA.

### 9.3. Odziedziczone ryzyka

**S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają Low otwarte**, z wcześniej zaakceptowanym ryzykiem i dotychczasowymi warunkami wznowienia. Rekomendacja planu ich nie naprawia ani nie zamyka. Celowane przyszłe próby nowych locków nie zastępują osobnej kampanii skali; nowe timeouty nie mogą być automatycznie przypisywane do starego Low. Normatywne 413 nie staje się zgodnym 500, a zmiana objętego SQL nadal wymaga analizy OPT1.

**4B-B pozostaje Deferred; WPF poza rozwojem i obowiązkową regresją.** Zamkniętych REM-O01/S6D-REAUD-R01, E8-UI-O02 i S6E-AUD-R01 nie otwarto ponownie. Nie zmieniono OpenFindings ani historycznych odbiorów.

## 10. Gotowość 7.0 i planu do osobnego rozpoczęcia 7A

**Kontrakty 7.0 są gotowe do formalnej decyzji odbiorowej.** Istotne zachowania nowego wejścia/replay, źródeł, Buyer, GUS, wersji reguł, presence, uprawnień, transakcji i historii są rozstrzygnięte. R01–R03 mają rozróżniające scenariusze i powiązania do testów/kryteriów/audytów, a GUS-01 ma zaakceptowany cel we wszystkich klasach. Robocze nazwy przyszłych klas, fizyczna liczba migracji i wybór organizacji komponentów pozostają normalnymi decyzjami wykonawczymi w ustalonych granicach.

**Plan jest gotowy do osobnego zlecenia 7A po akceptacji przez właściciela.** Karta 7A określa model/profil, API/prawo, tenant, wersjonowanie, brak profilu, nowe Contacts i własne testy. Dawne O01 jest rozliczone: 7A odbiera profil/provider/prawa, a pełna szczelność źródłowego zapisu Seller ma dowód w 7C/7I. Nie wolno przedstawiać samego readonly inputu jako realizacji U06 lub publikować izolowanego 7A jako pełnego rozwiązania. Nie jest to brakująca decyzja biznesowa.

**Nie wykryto nowej koniecznej decyzji właściciela poza przyjętymi 18.** Do właściciela należą nadal formalna akceptacja planu, zamknięcie 7.0/rozliczenie ustaleń planu oraz zakres przyszłego zlecenia implementacji. Niniejszy raport nie udziela tych zgód i nie rozpoczyna 7A ani pakietów zależnych.

## 11. Ograniczenia dowodowe

- Reaudyt jest statyczny: bez buildów, testów/regresji aplikacji, serwera, przeglądarki, operacji bazowych, migracji lub live GUS/KSeF. Nie ma nowego pomiaru UI/SQL, próby COMMIT/kill/restore lub wykonanej demonstracji utraty/cancel. Kontrole dokumentacji nie zmieniają baseline.
- Implementacja etapu 7 nie istnieje w referencji. Rozliczenie oznacza usunięcie luk planu; nie dowodzi, że przyszłe mapowania/guardy/projekcje/capture zrealizują kontrakt. Wykonanie wymaga własnych testów i późniejszych niezależnych audytów, szczególnie 7B i 7J.
- Reaudyt wykonał audytor pierwszego raportu, w roli odrębnej od autora pakietu poprawek. Nie redagowano ocenianych A/P/C/REM i nie implementowano własnych poprawek. Nie deklaruje się niezależnej certyfikacji przez zewnętrzną organizację lub nowego audytora powtarzającego od zera cały pierwszy audyt.
- Sumy identyfikują aktualne lokalne materiały i zgodność z wartościami zapisanymi wcześniej. Nie odtwarzano pełnych pośrednich wersji nieśledzonych plików. Nie potwierdzano autorstwa wcześniejszych rozmów D01–D10; bieżące zlecenie określa ich wiążący status i bezpośrednio podaje GUS-01.
- Nie wykonywano fetch lub niezależnej kontroli zdalnego Git, wdrożenia i `__EFMigrationsHistory` bazy roboczej. Brak zmian śledzonych potwierdza zgodność lokalnego kodu z podanym HEAD, nie stan produkcji.
- Nie powtarzano odbiorów 1–6, surowych wyników lub manifestów 1289/6946/1325. Pierwsze Playwright 402/409, dodatkowe E9 26/38 i historyczne próby pozostają oddzielnie. Brak zewnętrznej kopii dowodów i brak surowych artefaktów w czystym klonie pozostają ograniczeniami.
- Lokalny XSD odczytano jako zamrożoną specyfikację pola. Nie weryfikowano Internetem aktualnego prawa/schematu lub rejestrów i nie przeprowadzano audytu podatkowego. Nie badano słabości kryptografii; analizowano wyłącznie funkcjonalny kontrakt istniejących projekcji idempotencji i integralność plików.

## 12. Rekomendacja i końcowy stan Git

**Rekomendacja: zaakceptować plan i zamknąć 7.0.** R01 i R02 (pierwotne Medium) oraz R03 (pierwotne Low) są **rozliczone w pełni dokumentacyjnie**. Nie stwierdzono nowych ustaleń Critical/High/Medium/Low ani nowej decyzji biznesowej wymaganej do tego odbioru. Istniejące pięć Low pozostaje zgodnie z wcześniejszą akceptacją ryzyka; rekomendacja nie jest formalnym zamknięciem tych pozycji lub etapu 7.

Pozytywna ocena dotyczy planu i kontraktów przygotowanych do implementacji. Nie jest akceptacją przyszłego kodu, zaliczeniem T7/K7 lub zgodą na wdrożenie. Formalna decyzja o planie/7.0 i ewentualne zlecenie 7A pozostają po stronie właściciela.

Końcowy zakres zmian tej sesji: wyłącznie dodanie `docs/Stage7IndependentPlanReaudit20261229.md`. Kontrola końcowa potwierdziła niezmieniony HEAD i lokalny origin/master, pusty staging, brak zmian śledzonych i identyczne sumy wszystkich siedmiu materiałów wejściowych. Stan Git: siedem zastanych plików i jeden nowy raport jako nieśledzone:

```text
?? docs/Stage7ContractDecisions20261229.md
?? docs/Stage7IndependentPlanAudit20261229.md
?? docs/Stage7IndependentPlanReaudit20261229.md
?? docs/Stage7PlanRemediation20261229.md
?? docs/Stage7SalesInvoiceFormAnalysis.md
?? docs/Stage7SalesInvoiceFormAnalysisReview20261228.md
?? docs/Stage7SalesInvoiceFormAnalysisUpdated.md
?? docs/Stage7SalesInvoiceFormImplementationPlan.md
```

**Baseline 6507/6507 bez zmian.** Bez zmian audytowanych dokumentów, raportów historycznych, kodu, testów lub migracji; bez operacji bazowych, buildów/regresji, commita i push. **Nie rozpoczęto 7A. Praca zatrzymana; oczekiwanie na decyzję właściciela.**

