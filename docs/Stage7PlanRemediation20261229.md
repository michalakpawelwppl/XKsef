# Etap 7 — raport dokumentacyjnych poprawek po niezależnym audycie planu

Data: **2026-12-29**. Kod referencyjny: **`60bc44f125b059121e09c78606b840e013ef1853`**, master. Formalny baseline **6507/6507**, bez zmian.

**GUS-01 A wraz z UX zaakceptowane; rejestr obejmuje 18/18 decyzji. R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu. Plan niezaakceptowany, 7.0 formalnie niezamknięte.** Domknięto brakującą semantykę R02, zachowując poprawki R01/R03 i oceny pierwotnego [audytu](Stage7IndependentPlanAudit20261229.md). Nie zamknięto formalnie ustaleń ani nie rozpoczęto 7A/implementacji.

## 1. Zakres, metoda i materiały wejściowe

Przeczytano pełny raport audytu, łącznie z macierzami decyzji/K7, podstawą architektoniczną 7B, szczegółowymi R01–R03, obserwacjami O01–O03, ograniczeniami i rekomendacją. Przyjęty wynik audytu: **0 Critical, 0 High, 2 Medium, 1 Low**. Nie modyfikowano tego raportu, jego ocen ani dowodów. Poprawki są pracą autora dokumentacji, nie niezależnym reaudytowaniem własnej pracy.

Zaktualizowano wyłącznie:

- **A:** [analizę](Stage7SalesInvoiceFormAnalysisUpdated.md).
- **P:** [plan implementacji](Stage7SalesInvoiceFormImplementationPlan.md).
- **C:** [rejestr decyzji i kontrakty 7.0](Stage7ContractDecisions20261229.md).
- Zaktualizowano niniejszy raport, utworzony wcześniej w pakiecie poprawek R01–R03; w fazie domknięcia GUS nie dodano nowego pliku.

Przeprowadzono celowaną analizę statyczną istniejących ścieżek i asercji: executor/projekcje operacji, wejścia Buyer w React i Application, mapowanie GUS obu formularzy, walidator gotowości oraz capture/reader/writer/comparison snapshotów. Nie uruchomiono buildów, testów, aplikacji, serwera, regresji lub operacji bazowych; nie pobierano danych live GUS/KSeF i nie sprawdzano zewnętrznego prawa/schematu. Lokalne zamrożone XSD służy wyłącznie określeniu technicznej reguły formatu.

### 1.1. Historyczne wejście pierwszej fazy poprawek R01–R03

| Materiał przed poprawkami | SHA-256 |
|---|---|
| Raport niezależnego audytu | `D20C8B3E08B3728790F0D01F3BC0D354A171A44698ED11B886E654B573B8CA95` |
| Historyczna analiza pierwotna | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| Historyczny przegląd 2026-12-28 | `88E9347FBA637EE1C7307C1FA24E45C083F09E7BD07BF39E1F945B1282B0C255` |
| A — analiza aktualna | `84EF8D3F02879DAAD23052A50C0E08C45E8FDB5AB1345430457C40837328CC4B` |
| P — plan | `C7C1EA609AE172EC523622E36DE1120CD6FCA97BADA88D9677A1959ADCF8978D` |
| C — kontrakty | `89589C93BA239FBB36A4E991B54F6C3A379F379E48BE277609684889635D1C55` |

Tabela §1.1 identyfikuje wcześniejszą fazę: jej wejściowe A/P/C odpowiadały bajtom ocenionym w audycie. Bieżące wejście domknięcia GUS jest w §1.2. Dokumenty pozostają lokalnie nieśledzone i nie należą do drzewa commita referencyjnego. Nie wykonywano fetch/odczytu origin ani sprawdzania wdrożenia/bazy roboczej. Śledzony kod zgodny z HEAD, bez nowego audytu całego kodu lub ponawiania odbiorów 1–6.

### 1.2. Wejście dokumentacyjnego domknięcia GUS-01

W bieżącym zleceniu zaakceptowano A wraz z UX. Wszystkie cztery aktywne dokumenty są aktualizowane, bez nowych plików. Hashy tej tabeli nie utożsamia się z wersją ocenioną w niezmienionym audycie z §1.1.

| Materiał na wejściu GUS | SHA-256 |
|---|---|
| A | `85B3F7F628D2DC4C1BDC85BED5E0676DA53820EE92CD2CD7F55FCC7DF79288CA` |
| P | `311C56FFDB32C53B6070E482A9AF5C052D78634DEBE65ED00CA96ADB87CFF64C` |
| C | `375116EF0E8FAD90E5228AF802C857B257CFF7A793A57D4B1B36B85A2711185F` |
| Niniejszy raport | `15AC58A3B405BF4127742142AF19C206392B0AEEA6E0009AE8123975C9E4CCD6` |

Kontrakty C §6.2 (R01) i C §6.3 (R03) wyodrębniono na wejściu do osobnej kontroli integralności; nie redagowano ich przy domykaniu GUS. Raport audytu i obie pierwotne analizy zachowują SHA-256 z §1.1. Kontrole końcowe rozlicza §9.

## 2. Mapa ustaleń i status poprawek

| Ustalenie | Przyczyna → zmiana kontraktu | Pakiety → przyszły test | Kryterium odbioru → dowód dokumentacyjny | Status tej pracy |
|---|---|---|---|---|
| **S7-PLAN-AUD-R01, Medium** | VersionFor nowego requestu i dispatch według historycznego receipt nie chronią same przed pominięciem nowej semantyki → jawny rejestr Z/N, gate reprezentowalności przed hash/replay, macierze L/R/P/N i kody | 7B/7C/7H/7I/7J → T7-B5/H1/I3/I5/J3, R01-M01–M10 | A7-B/C/H/J; K7-08/09/15/18 → C §6.2, A §6.2, P §3.5/5.3/6 i niniejszy §3 | **Poprawione dokumentacyjnie; do niezależnego reaudytu**, bez formalnego zamknięcia |
| **S7-PLAN-AUD-R02, Medium** | Osobne callbacki GUS/createdContractor, ID-only i utrata Buyer → właściciel GUS-01 A + UX → pustka/NipKey/identity, pola/presence, cel, link/meta, cancel i najnowsza generacja; P01–P16/L01–L09 i GUS-I/K/F/U/N | 7C/7D/7E/7H/7I/7J → T7-C4/C5/D5/E4/H2/I5/J3 | A7-C/D/E/H/I/J; K7-01/03/04/05/08/10/12/13/16/18/19/20 → C §5.3–5.5.8, A §5.1, P §3.5–3.6/5.3/6 i raport §4/6/8/9 | **Poprawione dokumentacyjnie i przekazane do niezależnego reaudytu**, bez formalnego zamknięcia |
| **S7-PLAN-AUD-R03, Low** | Dodanie formatu e-mail do gotowości bez rozliczenia odrębnej RulesVersion → issuance-v3, zamrożony EmailFormat-v1, osobne osie wersji i polityka historii/nowego inputu | 7A/7B/7C/7G/7I/7J → T7-A1/B4/C4/G5/I3/I5/J3, R03-V01–V09 | A7-A/B/G/I/J; K7-06/09/13/19 → C §6.3, A §6.5, P §3.5/5.3/6 i niniejszy §5 | **Poprawione dokumentacyjnie; do niezależnego reaudytu**, Low nieprzeklasyfikowane i formalnie niezamknięte |

Nie uznano samego dopisania nagłówka T7 lub deklaracji „zachować zgodność” za poprawkę. Poniżej i w C są scenariusze odróżniające poprawną realizację od wskazanego przez audytora kontrprzykładu. Są to wymagania przyszłych dowodów, a nie dzisiejsze zaliczenia.

## 3. R01 — replay, reprezentowalność i zachowanie v1–v4

### 3.1. Przyczyna potwierdzona statycznie

[SalesInvoiceOperationExecutor](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs) przy odczytanym kluczu wywołuje Compute(command, operation.HashVersion). [SalesInvoiceOperationHash](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs) zawiera bramki HasReferences/HasProducts; [V1](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationV1.cs) jawnie enumeruje pola. Nowy człon domeny nie trafia sam do dawnej projekcji. Istniejące [asercje hash/kontraktu wejścia](../xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs) wymagają odmowy referencji pod starą projekcją, zachowania literalnych wektorów i odróżnienia błędnego payloadu od poprawionego. Nie uruchamiano tych testów.

Ryzyko było na granicy **semantyki wejścia**, nie w algorytmie kryptograficznym: dopisanie v5 i zachowanie dawnych wektorów mogłoby współistnieć z błędnym porównaniem nowej intencji przez v1–v4, które jej nie reprezentują. Nowa treść mogłaby dostać stary sukces albo starą odmowę jako pozornie własny wynik.

### 3.2. Poprawiony kontrakt

Nowe logiczne człony Draft są zamknięte: partySourceProtocolVersion, partySourceIntents i partySourceMetadata. **Z** oznacza brak nowej semantyki (wersja pominięta/null; intencje pominięte/null/[]; metadata pominięte/null). Nie oznacza to clear źródła i nie scala dawnych null/[]/tekstu biznesowego. **N** oznacza jawny protocol=1, również bez aktywnych intencji, lub poprawne nowe intencje/metadata w tym protokole. Intencja bez poprawnego protokołu, puste niepoprawne obiekty, null elementu, zduplikowane/nieznane człony nowego protokołu nie mogą zostać pominięte przez mapper.

Rozliczono rzeczywiste wrappery HTTP Data/Draft i Application SaveApproveInput.Data: człony pozostają w Draft, a Kind/Revision/ExpectedVersion w wejściu operacji. Pola w złym miejscu lub w komendzie bez Draft nie są ignorowane; obecne Disallow zachowane. Dawne SourceContractorId/Contacts/Eori/Gln nie są same nową semantyką N, bo już występują w historycznej projekcji. Rozszerzenie dopuszczalności v5 obejmuje także dotychczasową bramkę produktów, bez wyłączenia ochrony starszych wersji.

Kolejność: auth → chroniona blokada klucza/aktualne prawa → Kind/InvoiceId → zapisana wersja i reprezentowalność → porównanie → replay. Stara wersja jest wybierana do porównania tylko wtedy, gdy obejmuje całą semantykę requestu. Bez usuwania nowych pól, zmiany dawnych projekcji/hashy/receipt lub fallback do najnowszej wersji. Dopiero zgodność pełnego wejścia pozwala zwrócić Original Succeeded/Failed/InProgress + osobny Current, bez nowych źródeł lub walidacji e-mail.

| Zapisana HashVersion | L = Z bez R/P | R = Z+referencje | P = Z+produkty, z R lub bez | N = nowe strony, z R/P lub bez |
|---|---|---|---|---|
| v1 | Porównanie v1, tylko dawne Kind 0–3 | UnsupportedHashVersion | UnsupportedHashVersion | UnsupportedHashVersion |
| v2 | Porównanie v2 | UnsupportedHashVersion | UnsupportedHashVersion | UnsupportedHashVersion |
| v3 | Porównanie v3 | Porównanie v3 | UnsupportedHashVersion | UnsupportedHashVersion |
| v4 | Porównanie v4 | Porównanie v4 | Porównanie v4 | UnsupportedHashVersion |
| v5 utworzona dla N | OperationKeyReused | OperationKeyReused | OperationKeyReused | To samo N→replay; zmienione→OperationKeyReused |
| Nieobsługiwana zapisana wersja | UnsupportedHashVersion | Tak samo | Tak samo | Tak samo |
| Brak receipt, stara rezerwacja klucza | LegacyReservationKeyRequiresReconciliation | Tak samo | Tak samo | Tak samo |
| Brak receipt/rezerwacji | Nowa v2 | Nowa v3 | Nowa v4 | Nowa v5 |

„Porównanie” oznacza: identyczne pełne reprezentowalne wejście → dawny Original; inne → OperationKeyReused. Nie oznacza, że każdy request w danej komórce jest identyczny. Nowe operacje nadal przechodzą wszystkie bieżące U06/D03/walidację; sam wybór v2/v3/v4 nie daje prawa do nowego Seller/source bez intencji. Kind/InvoiceId, auth i składnia mają pierwszeństwo. Wersja nie jest wyborem klienta.

| Klasa wyniku | Kod / skutek |
|---|---|
| Niewyrażalne wejście pod zapisaną wersją | 409 UnsupportedHashVersion / PersistedProjectionCannotRepresentInput; bez biznesowego DML i zmiany receipt |
| Nieznana zapisana wersja | 409 UnsupportedHashVersion / UnknownStoredProjection, bez fallback |
| Inne Kind/InvoiceId lub zmienione reprezentowalne wejście | 409 OperationKeyReused, nie konflikt dokumentu/źródła |
| Nieobsługiwana wersja protokołu stron | 409 UnsupportedPartySourceProtocol |
| Malformed nowe człony/duplicate/type lub brak wersji dla intencji | 400 InvalidPartySourceProtocol/InvalidRequest, nie klasa Z |
| Brak blokady / niepewność | 202 trwanie lub Unknown po utracie transportu; timeout/404 nie dowodzi rollbacku |

### 3.3. Macierz rozróżniających dowodów

| Scenariusze C | Co musi wykazać przyszły test |
|---|---|
| R01-M01/M03 | Osobno v1–v4, identyczny request ze wszystkimi neutralnymi formami oraz Success/Failed; stare wyniki/hash/historia bez zmiany. Poprawiony dawny błędny payload nadal różny od oryginalnego |
| R01-M02/M04 | Każde v1–v4+Select/Refresh/LinkCreated/Detach/jawny protocol/metadata → odmowa, także przy identycznym końcowym Party; każde zmienione N lub przejście N→Z pod v5 → OperationKeyReused |
| R01-M05 | Nowy N, N+R, N+P i N+R+P zawsze v5, wszystkie istotne stare i nowe człony rozróżniane. Żadnej zmiany dawnych wektorów/znaczącego null/tekstu/kolejności |
| R01-M06 | Utrata odpowiedzi po pierwotnym COMMIT, źródło potem zmienione/usunięte: identyczne wejście nadal Original, stare klucze z nowym N nadal odmowa |
| R01-M07 | Równoległe Z/Z, N/N, Z/N i dwa różne N: jeden zatwierdzony receipt, najwyżej jeden skutek; wynik drugiego zależny od rzeczywiście zapisanej wersji albo 202. Auth po wait |
| R01-M08/M09/M10 | Oba okna COMMIT/kill/restart z zachowanym frozen input, nieznana wersja/legacy reservation/current deleted/revoke/online InProgress oraz ingress typed/HTTP. Pełny końcowy SQL i replay każdej badanej operacji; błędne nowe pole nie ginie w mapperze |

Te scenariusze trafiają do T7-B5/C3/H1/I3/I5/J3 i szczególnego audytu 7B, a ich kody do UI 7H. Brak implementacji tych prób w tej sesji. Zachowane wszystkie gwarancje 3D–3F: bieżąca autoryzacja, klucze/rezerwacje, savepoint i trwałe odmowy, dokładny input, oryginał vs current, brak dirty read i nierozstrzyganie COMMIT z braku odpowiedzi.

## 4. R02 — kompletna mapa Buyer i ochrona utraty

### 4.1. Przyczyna i zakres źródeł

[SalesInvoiceForm](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx) ma odrębne selectContractor, createdContractor i callback GUS z krótkim patch Buyer, a także ręczne zmiany i refresh. [buyer.detachBuyer](../xKsef.Web/src/features/salesInvoices/buyer.ts) zachowuje wartości przez spread. [Service.PrepareParty](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs) ma uzupełnianie ID-only. [GusContractorMapping](../xKsef.Web/src/features/contractors/GusContractorMapping.ts) w formularzu katalogu aktualizuje inny model i posiada [testy](../xKsef.Web/src/features/contractors/GusContractorMapping.test.ts) oczekujące czyszczenia mapowanych null/pustych pól przy zachowaniu niemapowanych. To nie jest ta sama semantyka co kompletny katalogowy Select ani dowód własności Contacts/GLN/EORI. ContractorDialog.fetchGus dodatkowo sam wywołuje applyGus dla jednego wyniku; kontrakt po GUS-01 wymaga także tutaj rozdzielenia fetch od jawnego zastosowania, niezależnie od liczby wyników.

Pełny katalog U03-B jest właścicielem sześciu grup; GUS nie dostarcza wszystkich tych grup, nie ma ContractorId/RowVersion i nie potwierdza podatkowo statusów. **Nieobecność pola lub null w odpowiedzi GUS nie jest poleceniem usunięcia danych faktury.** Wariant pełnej wymiany strony, jeśli wybrany przez właściciela, musi być osobną świadomą decyzją użytkownika z wykazem utraty; nie może udawać częściowego refresh.

### 4.2. Zaktualizowana macierz tras

| Trasa | Tożsamość / skutek | Dane, link i potwierdzenie |
|---|---|---|
| P01 lookup innego ContractorId | Nowy Buyer U07, pełne zastąpienie | Pełne nowe sześć grup, neutralne pozostałe pola, brak dziedziczenia starych danych. Pełny wykaz utraty/zgoda, cancel bez mutacji. Nowy kontrolowany link/baseline |
| P02 ten sam SourceContractorId | Otwiera D03, bez podmiany | Stary Buyer/link/baseline zachowane, także przy lokalnie zmienionym NIP |
| P03 Refresh D03 | Wybrane posiadane grupy | Null/[] jawnie w diff, niewybrane i lokalne spoza grup zachowane. Zgoda w tym samym dialogu, wersje tylko wybranych grup |
| P04 Dodaj i wstaw | Create katalogu, potem osobny P01 | Po sukcesie wymagany chroniony Select. Cancel/stale nie zmienia faktury i nie usuwa stworzonego kontrahenta. Nie używa callbacku LinkCreated |
| P05 fetch/lista GUS | Bez zmiany danych/tożsamości | Propozycja nie jest apply; cancel/error nie zmienia wartości/metadanych |
| P06 zastosowanie GUS na fakturze | GUS-01 A + UX: pusty Fill; zgodny domyślnie Update; sprzeczny tylko Replace; niejednoznaczny jawny cel | Update zachowuje poza-GUS wartości/link/baseline; Replace usuwa dawną stronę/link po zgodzie na realną stratę. C §5.5 zamyka I/K/F/U/N, bez fikcyjnej wersji źródła |
| P07 GUS w dialogu katalogu | Tylko supplied prefill roboczego formularza, nie Buyer | Missing/null/blank nie kasuje wartości; nowe C01–C06 spoza GUS i GLN zachowane, brak auto-save/create. Późniejsze User save, P04 Select i D04-LinkCreated odrębne, stare testy clear mają jawnie zmienione oczekiwania gałęzi Update |
| P08 ręczny liść | Lokalna zmiana, numer/kraj może zmienić deklarowaną tożsamość | Tylko wskazany liść, bez dialogu na każdy klawisz; pozostałe pola, link i kontrolowany source baseline bez automatycznej zmiany |
| P09 rodzaj/alternatywa identyfikatora | Atomowy kind/number/country D07 | 16 par, self no-op, zakres utraconych nieaktywnych wartości/zgoda/cancel. Brak VAT/kraju z adresu lub auto-przepięcia linku |
| P10 usunięcie grupy/adresu/kontaktu | Miejscowa destrukcyjna edycja | Zakres obejmuje GLN/telefon i pozostałe liście usuwanego obiektu, potwierdzenie realnej straty, reszta Party zachowana |
| P11 detach/jednorazowy | Tylko bieżący związek, bez zmiany tożsamości/danych | Wartości Buyer zachowane, aktywny link/intencje odłączone jawnie; dawna historia nieprzepisywana. Odznaczenie jednorazowego tylko fokus lookupu |
| P12 D04 prefill/create | Brak zmiany faktury | Kopia do dialogu i niezależny create, poprawki dialogu nie wracają na fakturę; sukces może istnieć bez faktury |
| P13 D04 LinkCreated | Tylko zweryfikowany ID/link | Żadnej podmiany Party i fikcyjnego baseline, bieżący tenant/dokument/revision i znany wynik operacji |
| P14 backend ID-only/nowy SourceContractorId | Nowe źródło wymaga protokołu | Bez dawnego okrojonego mappera poza Select. Zwykły zapis zachowanego snapshotu nie jest nowym wyborem |
| P15 new/load/saved | Buyer=null nowego Draft albo odtworzenie zapisanego | Pełny snapshot/metadane, bez odświeżenia źródła; odpowiedź save zachowuje nowszą lokalną rewizję i jej intencje |
| P16 D10 przyjęcie serwera | Odczyt do diff nic nie zmienia; przyjęcie zastępuje cały stan | Trzy bufory i świadoma utrata lokalnej pracy z ochroną rewizji, cancel bez zmian, brak auto-PUT/merge i dopisywania nowej historii przy diff |

Katalog/GUS nie potwierdzają TaxpayerStatus/PlPrefix/IsEuVatRegistered ani globalnych kwalifikacji. Pełny U07 nowej strony neutralizuje pozostałe dane samego Buyer i pokazuje ich utratę; częściowy refresh/local/detach/link nie zmienia kwalifikacji po cichu. Globalne Fa3.Qualifications nie są częścią Buyer, pozostają bez automatycznej interpretacji lub zmiany.

### 4.3. Wspólne wymagania dialogu i prób

Dialog identyfikuje operację i strony oraz pokazuje wartości przed→po: zastępowane/usuwane, także niewidoczne pola, oba GLN, kolejność kontaktów, kwalifikacje i wygasające link/baseline/intents. Pusty/identyczny stan nie wywołuje zbędnej zgody. Zero/false/tekst z zerami nie giną przez truthiness; neutralne Unknown bez pochodzenia nie udaje utraconej deklaracji. Zgoda dotyczy konkretnego tenanta/sesji/documentKey/InvoiceVersion/clientRevision i propozycji po editorBarrier, bez rebase. Cancel/close/odmowa zachowują pełny Draft/raw/invalid/dirty/link/baseline/intents.

| Macierz C | Obowiązkowe rozróżnienie |
|---|---|
| L01/L02 | Buyer pusty/identyczny versus pełny z Contacts/GLN/EORI/korespondencją/niewidocznymi DTO/kwalifikacjami; brak zbędnej zgody versus pełna rzeczywista strata |
| L03/L04 | Accept, cancel i close osobno dla każdej grupowej trasy; stale revision/tenant/doc/session/pravo podczas fetch i potwierdzenia, bez częściowej mutacji |
| L05/L06 | Ten sam katalogowy ID z lokalnie innym NIP versus dwa różne ID o tym samym NIP; GUS brak nowego pola/null/niepełny adres nie jest clear |
| L07/L08 | Sukces katalogu po cancel/stale/usunięciu faktury, Select versus LinkCreated; ręczny liść versus usunięcie grupy/D07; zachowanie kwalifikacji poza właściwą zmianą |
| L09 | Pełne accept→save/GET/SQL oraz cancel/no-apply→identyczny stan. Deterministyczny fixture GUS przy rzeczywistej badanej zmianie i zapisie, bez live GUS |

T7-C4/C5/D5/E4/H2/I5/J3 i właściwe K7 obejmują cały wykaz tras oraz zaakceptowane GUS-01 A + UX. C §5.5 definiuje puste/same/different/ambiguous, presence i własność, wszystkie skutki/cancel/generacje; nie ma już nierozstrzygniętego celu apply. Same tabele nie dowodzą wykonania przyszłych testów.

## 5. R03 — reguły snapshotu i kompatybilność e-mail

### 5.1. Przyczyna i zmieniony kontrakt

[IssuanceValidator](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs) obecnie sprawdza w kontaktach m.in. XML; [Fa3Validator](../XKsef.Domain/SalesInvoices/SalesInvoiceFa3Validator.cs) strukturę i długości. [Capture](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotCapture.cs) nadaje issuance-v2, a [test snapshotu](../xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs) sprawdza tę konkretną etykietę. Dodanie reguły formatu do bieżącej gotowości zmienia zestaw reguł, niezależnie od nowej projekcji danych dla źródeł stron.

Wprowadzono projekt **RulesVersion issuance-v3** oraz zamrożonej reguły EmailFormat-v1 według lokalnego TAdresEmail: xsd:token na kopii do sprawdzenia, min 3/max 255 i `(.)+@(.)+`, bez RFC/DNS/MX, bez modyfikacji zapisanego tekstu lub automatycznego null. Surowe limity/XML nadal obowiązują. To nie jest pełna walidacja XSD ani wymóg podatkowy.

| Oś wersji | Funkcja i zgodność |
|---|---|
| HashVersion sales-invoice/v1–v5 | Tożsamość wejścia operacji/replay, R01; nie dowód użytej gotowości |
| ProjectionVersion fa3-model-v1–v3 / nowa v4 | Zamrożona treść snapshotu/capture/disclosure, nowa v4 obejmuje nowe metadane stron. Sama nie zmienia RulesVersion |
| RulesVersion issuance-v3 | Nowy zestaw faktycznie wykonanych reguł gotowości z EmailFormat-v1; wszystkie nowe approvals, także bez kontaktów, mają tę etykietę |
| CalculationVersion / ModelVersion | Kalkulator sales-v4 bez zmian; istniejący model nie otrzymuje numeru wersji hasha/reguł |

### 5.2. Macierz historii, edycji i przyszłej walidacji

| Scenariusz C | Oczekiwane zachowanie |
|---|---|
| V01 stary snapshot i dawna RulesVersion | Dawny zamrożony odczyt, zachowane bajty/wartości/etykieta/audyt; żadnej reinterpretacji jako v3, latest walidacji lub automatycznej korekty |
| V02 zwykły GET/PUT niezmienionych kontaktów Draft | Zachowanie w dotychczasowych granicach struktury; nowy format e-mail sam nie blokuje save i nie czyści danych |
| V03 świadoma edycja kontaktów Draft | Raw/invalid/null/pusty tekst i kolejność zachowane. Strukturalnie dopuszczalny save możliwy; jawne sprawdzenie gotowości v3 wskazuje InvalidEmailFormat z indeksem, bez automatycznej normalizacji |
| V04 Select/Refresh | Dokładne wartości wybranej grupy, diff i cancel, bez naprawy/usunięcia niepoprawnego e-mail. Bieżąca gotowość ocenia również niewybrane zachowane kontakty |
| V05 nowe Contacts źródła / legacy missing | Nowe jawnie podane dane profilu/katalogu: EmailFormat-v1, błędne → 400 atomowo. Opcjonalny null dozwolony; missing legacy zachowuje listę bez uznawania za nowy input; przesłana lista jest sprawdzana jako nowa całość |
| V06 niezapisany formularz | Bieżący request/revision i response rulesVersion=issuance-v3 bez SaveChanges/snapshotu/receipt/licznika; stare response odrzucane |
| V07 nowe approve, także po unapprove | Faktyczna walidacja v3; niepoprawny e-mail blokuje nowe zatwierdzenie, poprawny/null nie. Nowy snapshot issuance-v3 dopisany bez zmiany poprzedniego, bez wyjątku grandfather dla nowego approval |
| V08 historyczny replay | Po pełnej zgodności R01 zwraca Original bez nowej walidacji/etykiety. Zmieniony kontakt pod tym samym kluczem nie jest replay |
| V09 Approved/Issued i istniejący proces numeracji | Brak cofania lub blokowania samego odczytu starego ważnego zatwierdzenia nową regułą. Comparison porównuje zamrożone dane/wyniki, nie latest gotowość |

Nowe capture z dawną projekcją danych może mieć issuance-v3; nowa projekcja fa3-model-v4 ma jawny reader i issuance-v3. Nieznanych historycznych etykiet nie stempluje się jako v3; niezgodny nowy format odrzucany bez retroaktywnej odmowy dawnego odczytu. Stare porównanie nie może ukrywać aktywnych nowych metadanych bieżącego agregatu przez ich usunięcie z projekcji. Pełna tabela zgodności w C §6.3.

**T7-G5** musi zachować stary frozen fixture issuance-v2 z kontaktem, który nowa gotowość odrzuci, oraz odrębnie sprawdzić nowe capture issuance-v3. Nie wystarczy zmienić stałej oczekiwanej w istniejącym teście. T7-I3/I5/J3 sprawdza realny upgrade/history/replay oraz brak DML przy validation. Nie potrzeba nowej decyzji biznesowej o przepisaniu historycznych kontaktów: jest to zabronione, a nowa bieżąca kontrola gotowości była już jawnym zakresem planu.

## 6. Domknięta decyzja właściciela GUS-01 A + UX

**Zaakceptowano wariant A i szczegółowy UX.** Zastąpiono wcześniejsze warianty/oczekującą rekomendację; właściciel dopuścił jawny cel Update również przy niejednoznaczności bez sprzecznych identyfikatorów. Nie wolno utrzymać dawnej blokady każdej aktualizacji bez wspólnego NIP. GUS-01 jest osiemnastą zaakceptowaną decyzją, a nie formalną akceptacją planu/7.0.

| Klasa | Wymagany cel | Dane/link i strata |
|---|---|---|
| Pusty Buyer według wszystkich pól/kontekstu | Uzupełnienie bez dodatkowego celu | Nowy jednorazowy Buyer, bez utraty/linku/CRUD katalogu. Ukryty status, GLN/kraj, kontakt, raw, link lub intencja wyklucza pustkę |
| Ten sam poprawny NipKey, także poprawny PL VAT alias do porównania | Domyślnie Update, dostępne jawne pełne Replace | Update zachowuje poza-GUS wartości i link/baseline, zgoda przed realną stratą. Samo porównanie nie zmienia gałęzi VAT UE lub formatowania |
| Dwa różne poprawne porównywalne NIP | Wyłącznie Replace albo cancel | Nie dopuszczać Update także w handlerze. Replace usuwa stary link/nieprzenoszone dane po wykazie/zgodzie na rzeczywistą stratę |
| Other, obcy VAT UE, brak numeru/None, lokalnie błędna trójka | Jawny wybór celu bez domyślnego Update | Zajęte/niepełne trójki zachowane w Update; całkowicie pustą neutralną można uzupełnić jedynym NIP GUS z podglądem. Brak GUS NIP nigdy nie czyści w Update |

**Rozstrzygnięte szczegóły C §5.5:**

- Pustka jest zamkniętą kontrolą wszystkich liści Party, statusów/kwalifikacji/audytu i Buyer-source context/raw/invalid. Nie jest samym brakiem nazwy/NIP. Same spacje, country PL lub jawny kontakt null/null stanowią dane; domyślne Nip/None bez numeru/kraju może być neutralne.
- NipKey stosuje istniejący validator NIP i usuwa tylko spacje/myślniki z kopii. PL VAT alias wymaga poprawnej gałęzi i numeru będącego NipKey; nie konwertuje źródłowo EU/Other ani nie potwierdza rejestracji. Błędny niepusty NIP wyniku oznacza błąd response, nie None.
- Bieżący snapshot jest autorytetem: B=A/K=B/G=A nadal Update z zachowanym linkiem i informacją rozbieżności źródła; B=A/K=B/G=B konflikt, tylko Replace i odłączenie linku. K ani kryterium szukania nie dopisuje brakującego NIP lub nie narzuca wyboru alternatywy.
- Zamknięte pola GUS do Buyer: fullName, nip i supplied składniki siedziby rzutowane na Line1/Line2/kraj PL źródła BIR. Missing/null/blank nie jest clear w Update, wymagany fullName/REGON/envelope bez fikcyjnych defaultów. Linie są niepodzielne: nowa niepusta linia z dostarczonych składników, pełna strata/diff/zgoda, bez parsowania starej. Brak całej nowej linii ją zachowuje; postOfficeCity nie zastępuje city.
- Update zachowuje GLN, EORI, Contacts/kolejność/tekst, korespondencję z GLN, lokalne liście/kwalifikacje i rzeczywiste baseline/wersje. Replace usuwa starą stronę/link/aktywny Buyer-binding i jego intencje, zachowując Seller/produkty/globalne kwalifikacje i dawną historię. Istniejący Detach względem zapisanego kontekstu, bez GusApply lub fikcyjnej RowVersion GUS.
- requestGeneration/token session/tenant/documentKey/Version/revision/Buyer/query chroni response, wybór i apply. A→B→A także stale; latest-only results/error/loading/finally mimo Abort, cel zmieniony unieważnia diff/zgodę, double apply blokowane consumed. Cancel/close/odmowa zachowują pełny pre-state, no-op Update nie zwiększa dirty.
- P07 zmienia tylko roboczy formularz katalogu na supplied wartościach; nowe nieposiadane C01–C06 i GLN zachowane. Brak automatycznego create/PUT; User save, P04 Select i D04-LinkCreated oddzielne. Także pojedynczy wynik pozostaje propozycją, bez auto-apply po fetch. Dotychczasowy test clear przy null otrzymuje jawne nowe oczekiwanie Update, z zachowaniem celu i bez skip.

Macierze: **GUS-I01–I13** (tożsamość), **K01–K06** (B/K/G), **F01–F12** (własność), **U01–U04** (UX), **N01–N18** (negative/concurrency/round-trip). Obejmują oba cele z accept/cancel/close, malformed/presence/partial address, stale konteksty, R2 przed R1, stare finally, frozen unknown, rzeczywiste save/GET/SQL bez zmiany katalogu i zachowane R01/R03. To 53 nazwane scenariusze/wiersze, nie 53 zaliczone lub nowe obowiązkowe testy.

**Łańcuch rozliczenia:** S7-PLAN-AUD-R02 → osobne callbacki i niejawna utrata Buyer → właściciel GUS-01 A + UX → C §5.3–5.5.8/P01–P16/L01–L09/I/K/F/U/N → 7C/7D/7E/7H/7I/7J → T7-C4/C5/D5/E4/H2/I5/J3 → K7-01/03/04/05/08/10/12/13/16/18/19/20/A7-C/D/E/H/I/J → A §5.1, P §3.5–3.6/5.3/6, C i raport §4/6/8/9. R02 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu bez formalnego zamknięcia. Nie wykryto koniecznej kolejnej decyzji właściciela.

## 7. Wpływ na pakiety, zależności, testy i audyty

| Pakiet | Przyrost lub doprecyzowanie |
|---|---|
| 7.0 | R01–R03, nowe macierze i GUS-01; reaudyt dokumentacji T7-0R **przed** ewentualną akceptacją planu/implementacją, bez czekania na 7J |
| 7A | Zamrożony helper EmailFormat-v1 dla nowych kontaktów i provider profilu. O01: odbiór profilu/praw nie jest odbiorem pełnego zabezpieczenia zapisu Seller |
| 7B | T7-B5: bramki reprezentowalności i pełne R01; wspólny helper kontaktów dla C05 i R03. Pogłębiony audyt jądra obejmuje HTTP/mapper/SQL i oba okna COMMIT, nie tylko wybór wersji |
| 7C | P01–P16 i GUS-I/K/F/U/N, T7-C5: classifier aktualnego snapshotu, presence, mapowanie, propozycja, cele i generacje; pełny dowód U06 nadal tutaj/7I. GUS-01 A z UX zaakceptowane, bez nowej zależności pakietów |
| 7D | T7-D5: ręczny liść, D07 i grupowe usunięcie bez ubocznej podmiany Buyer lub kwalifikacji; kontakty/raw/zero/null zachowane |
| 7E | T7-E4: istniejący AddAndInsert jako Select odrębny od D04-LinkCreated; GUS wewnątrz formularza i zachowanie C01–C06, cancel bez rollback create |
| 7F | Bez nowej funkcji; zachowanie pełnego Party/metadanych/akcyzy przy ruchu nadal obowiązuje |
| 7G | RulesVersion issuance-v3 i capture powiązane z rzeczywistym wspólnym wynikiem walidacji, T7-G5 i zgodność historii, response rulesVersion i cele |
| 7H | Kody R01 i brak samowolnej aktualizacji frozen historycznego wejścia; P16 przyjęcie serwera, Original/Current/unknown nadal rozdzielone |
| 7I | T7-I5: upgrade, stare receipt/snapshoty oraz nowe cykle, pełny SQL i końcowy replay. Nie zakłada się żadnego wykonania dzisiaj |
| 7J | T7-J3: przyszły niezależny audyt kodu/dowodów z własnymi kontrprzykładami R01–R03, niezależny od wcześniejszego reaudytu dokumentacji T7-0R |

Zaktualizowany graf: **7.0→7A/7D/7F; 7A→7B; 7A+7B→7C; 7B+7C+7D→7E; 7A+7C+7D→7G; 7B+7C+7E→7H; 7A–7H→7I→7J.** Nowa krawędź 7A→7B rozlicza dostarczenie jednego zamrożonego helpera nowych kontaktów, bez odwróconej zależności źródeł od UI 7G i bez nowego pakietu. Część koncepcyjna jądra B jest opisana po 7.0, ale pełny odbiór B wymaga tej reguły.

O01 rozstrzygnięto jako kolejność dowodów: 7A odbiera profil/provider/prawa, 7C/7I domykają źródłowy zapis faktury. Sam readonly input lub ustawienia nie dowodzą szczelności API; bez przejściowego bypassu produkcyjnego/fixture. O02 pozostaje ograniczeniem pamięci sesji przeglądarki, bez nowego autosave. O03: liczba wierszy macierzy nie jest przyrostem testów/baseline; zachować nieudane próby i konkretne asercje.

## 8. Zgodność 18/18 zaakceptowanych decyzji i K7

| Decyzja | Wybór pozostający w mocy / zgodność poprawek |
|---|---|
| D01 | A+A1+L1; profil per tenant, NIP read-only, delegacja i historia bez rebind. O01 tylko precyzuje miejsce dowodu |
| D02 | C; F01–F12 i U03-B bez rozszerzenia edytorów poza przyjęty zakres, EmailFormat-v1 rozliczony w regułach |
| D03 | B; kontrolowany częściowy refresh, zachowane niewybrane grupy/wersje, bez rebase. GUS nie jest fikcyjnym providerem D03 |
| D04 | B; prefill/create/link oddzielne, trwałe retry i LinkCreated bez zmiany Party. Stary AddAndInsert jawnie osobnym Select |
| D05 | A; 36 przejść i utrata/cancel/self bez zmian |
| D06 | B; bieżący payload, wspólne reguły i zero DML, teraz jawna wersja reguł/cele |
| D07 | B; 0/1/wiele, 16 par i kraj Other, bez inferencji VAT/kraju; ręczna zmiana nie usuwa innych grup |
| D08 | B; kolejność/GUID/finanse/źródła zachowane, bez nowego scope |
| D09 | A; dwa zamknięcia i wiele paneli pozostają, bez otwierania 4C |
| D10 | B; R01 uszczelnia znaczenie replay i konfliktów; unknown/frozen/Original–Current/PUT diff bez auto-merge |
| U01 | A; kwota akcyzy exact/null/0 w szczegółach, zawarta w cenie bez drugiego doliczenia, ExciseRefund editor w 10 |
| U02 | A; jedna istniejąca zgoda waluty obejmuje wszystkie nie-null kwoty, również zero; bez konwersji/GET clear |
| U03 | B; wszystkie C01–C06, pełne warstwy/mapping, legacy presence i token agregatu bez zmiany zakresu |
| U04 | A; ograniczone wspólne jądro, osobny rejestr kontrahenta, stare v1–v4/klucze/wyniki/rezerwacje zachowane; R01 bez uniwersalnego silnika |
| U05 | A+A; Manage niezależne od Read, initiator-only kontrahenta, brak Contractors.Write i zmiany polityki faktur |
| U06 | A; historia/niezmieniony zwykły PUT, brak fake provenance i starych writerów; nowe approval odróżnione od starego replay |
| U07 | A; rzeczywisty Select innego kontrahenta w pełni zastępuje Buyer z ochroną utraty; ten sam→D03; link/detach bez zmiany wartości. GUS-01 nie stanowi wyjątku od tego kontraktu |
| GUS-01 | A + UX, zaakceptowane: pusty Fill bez celu, same domyślnie Update, different tylko Replace, ambiguous jawny cel bez sprzecznych identyfikatorów. Update preserve/link, Replace pełna wymiana/odłączenie z ochroną realnej straty; bez auto-CRUD katalogu/kwalifikacji/fikcyjnej wersji, niezależność snapshotu |

Zachowano wszystkie **K7-01–K7-20**. Doprecyzowania wpisano w odpowiednie istniejące wiersze, nie stworzono zastępczych kryteriów o innych numerach. P §6 wiąże każdy R z przyczyną, zmianą, pakietem, scenariuszem, K7/A7 i dokumentem. R01 szczególnie K7-08/09/15/18; R02 K7-01/03/05/13/16/18; R03 K7-06/09/13/19. Pozostałe przekroje finansów/produktów/dat/waluty/ergonomii i pełnej regresji pozostają.

## 9. Kontrole spójności dokumentacji i Git

Wykonano kontrole statyczne dokumentacji i integralności, bez aplikacji lub baz. Nie są to testy aplikacji ani niezależny reaudyt. Kontrola identyfikatorów uzupełnia analizę semantyczną z poprzednich sekcji; sam licznik nie dowodzi kompletności kontraktu.

| Kontrola | Wynik |
|---|---|
| Rejestry A/P/C i raport | Każdy zachowuje 18/18 zaakceptowanych D01–D10/U01–U07/GUS-01. GUS-01 A wraz z UX domknięte dokumentacyjnie; brak nowej nierozstrzygniętej decyzji |
| Karty pakietów / kryteria | 11 kart 7.0–7J, 20 odrębnych wierszy K7-01–K7-20, powiązania R→kontrakt→pakiet→T7→K/A7→dokument |
| Macierze normatywne C | Zachowane R01-M01–M10 (10), R02-P01–P16 (16), R02-L01–L09 (9), R03-V01–V09 (9); GUS-I01–I13 (13), K01–K06 (6), F01–F12 (12), U01–U04 (4), N01–N18 (18). Razem 97 nazwanych wierszy scenariuszy/tras; nie oznacza 97 rejestracji testów |
| Zależności i statusy | Zachowane 11 pakietów i acykliczny graf, krawędź 7A→7B reguły kontaktów i O01 w 7C/7I. R01–R03 dokumentacyjnie do reaudytu, bez formalnego zamknięcia, akceptacji planu lub implementacji |
| Odsyłacze i Markdown | 0 brakujących lokalnych plików docelowych w czterech dokumentach, 0 niezgodnych szerokości tabel, 0 końcowych białych znaków; poprawny UTF-8, bez znaków zastępczych |
| Integralność materiałów chronionych | Audyt i obie pierwotne analizy mają dokładnie SHA-256 z §1.1. Śledzony kod/testy/migracje/odbiór bez zmian. C §6.2 R01 i C §6.3 R03 identyczne bajtowo z wejściem GUS, osobna kontrola poniżej |
| Git | master; HEAD i lokalny origin/master nadal `60bc44f125b059121e09c78606b840e013ef1853`; 0 zmian śledzonych, 0 staged, git diff --check bez uwag |

Dodatkowa kontrola przeciw regresji dokumentacyjnej R01/R03: porównano całe normatywne sekcje C, nie sam tytuł lub obecność identyfikatora. Wynik jest kontrolą integralności tekstu, nie nowym testem kryptograficznym lub aplikacji.

| Fragment / granice | Znaki na wejściu i wyjściu | Niezmieniony SHA-256 UTF-8 |
|---|---:|---|
| C od nagłówka §6.2 R01 do nagłówka §6.3 | 13476 | `D8EF19E5A186FDDD735D46E9CE06B52599DB9FD09C5E2DF3770DB5DEB70DBEF6` |
| C od nagłówka §6.3 R03 do nagłówka §7 | 8312 | `D7496D90E1D18E08D23D834EB73D94C8A76DE3EE9BEF6173887AC89CBC5CCA53` |

Kontrola semantyczna dodatkowo rozlicza GUS: brak GusApply/źródłowej wersji, wynik to istniejące pola Party i ewentualny rzeczywisty Detach; brak zmiany frozen input, źródłowych baseline lub receipt. GUS Update zachowuje kontakty również niezgodne z issuance-v3; stare snapshots/replay nie są walidowane ponownie. Nie zmieniono wyboru wersji hasha lub reguł, czytników/kontraktów historii ani zakresu niezależnego audytu R01/R03. Przyszłe T7-C5/N14/N17/N18/I5/J3 muszą to potwierdzić wykonawczo.

Na wejściu i na końcu domknięcia GUS siedem tych samych nieśledzonych dokumentów. Zaktualizowano wyłącznie A/P/C i istniejący raport poprawek; żadnego nowego pliku, commita/push, fetch lub stagingu. Rzeczywistego serwera origin nie sprawdzano.

```text
?? docs/Stage7ContractDecisions20261229.md
?? docs/Stage7IndependentPlanAudit20261229.md
?? docs/Stage7PlanRemediation20261229.md
?? docs/Stage7SalesInvoiceFormAnalysis.md
?? docs/Stage7SalesInvoiceFormAnalysisReview20261228.md
?? docs/Stage7SalesInvoiceFormAnalysisUpdated.md
?? docs/Stage7SalesInvoiceFormImplementationPlan.md
```

## 10. Ryzyka i ograniczenia dowodowe

- To dokumentacyjna poprawka planu nieistniejącej implementacji etapu 7. Żadna macierz nie jest wynikiem uruchomionego testu, pomiaru deadlock/COMMIT/restore lub demonstracji UI; nie potwierdza produkcyjnego SLA.
- GUS-01 A wraz z UX jest zaakceptowane; R02 otrzymało kompletny kontrakt i materiał do niezależnego reaudytu. To nie dowód poprawności nieistniejącej implementacji ani formalne zamknięcie ustalenia. Wystarczalność poprawek wymaga niezależnej oceny.
- Ryzyko pominięcia pola między HTTP i bramką wymaga przyszłego testu realnego ingress, nie tylko testu Compute. Ryzyko zgubienia Buyer wymaga pełnych porównań pre/post, nie samego bilansu finansowego. RulesVersion wymaga dowodu rzeczywiście wykonanej reguły, nie tylko etykiety.
- Nie przeprowadzono ponownego audytu surowych wyników wcześniejszych etapów lub ich archiwów. Pierwsze 402/409 Playwright, E9 26/38 i cztery testy indeksu pozostają poza baseline. Zewnętrznej kopii nie wykonano, surowych historycznych dowodów nie ma w czystym klonie.
- **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają Low otwarte. 4B-B Deferred; WPF poza rozwojem i obowiązkową regresją.** Nie zmieniano OpenFindings ani historycznych odbiorów. R03 jest odrębnym nowym Low planu, nie ryzykiem odziedziczonym z etapu 6.
- Nie zmieniono kalkulatora sales-v4, VAT, rabatów/solverów, produktów, poświadczeń, szyfrowania, integracji lub późniejszych granic etapów. Brak interpretacji prawa, doradzania VAT i automatycznych potwierdzeń kwalifikacji pozostaje nadrzędny.

## 11. Przekazanie i punkt zatrzymania

**R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu; GUS-01 A z UX zaakceptowane, 18/18 decyzji zachowanych.** Materiały mają domknięte kontrakty/oczekiwane scenariusze, bez nowej nierozstrzygniętej decyzji właściciela. Nie ogłasza się formalnego zamknięcia ustaleń, akceptacji planu/7.0 lub zgody na implementację. Po kontroli dokumentacji praca zatrzymana do decyzji właściciela.

Baseline **6507/6507** i odbiory etapów 1–6 pozostają bez zmian. Bez kodu/testów, migracji EF, operacji bazowych, buildów/regresji, commita/push i rozpoczęcia 7A. Praca zatrzymana; oczekiwanie na decyzję właściciela.
