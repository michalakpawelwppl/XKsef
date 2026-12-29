# Etap 7 — niezależny, krytyczny audyt analizy, planu i kontraktów 7.0

Data: **2026-12-29**. Referencja: **`60bc44f125b059121e09c78606b840e013ef1853`**, `master`. Formalny baseline: **6507/6507**, bez zmian.

**Rekomendacja: nie akceptować planu do czasu poprawek S7-PLAN-AUD-R01 i S7-PLAN-AUD-R02.** Stwierdzono **0 Critical, 0 High, 2 Medium i 1 Low**. Są to ustalenia dotyczące kompletności projektu i planu dowodowego, a nie potwierdzone wykonaniem błędy przyszłej implementacji. Zakres wszystkich 17 decyzji jest obecny; dwa istotne przypadki graniczne nie mają dostatecznie jednoznacznego kontraktu i wymaganych asercji. Nie proponuje się zmiany zaakceptowanych wariantów D/U.

Audyt jest wyłącznie statyczny. Nie uruchomiono buildów, aplikacji, regresji ani operacji bazowych. Nie poprawiono audytowanych dokumentów, kodu, testów, migracji ani raportów historycznych. **7.0 nie otrzymuje formalnego odbioru; 7A nie rozpoczęto.** Jedynym nowym trwałym artefaktem tej pracy jest niniejszy raport.

## 1. Zakres, metoda i znaczenie ocen

Oceniono w całości trzy aktywne dokumenty:

- [Zaktualizowana analiza](Stage7SalesInvoiceFormAnalysisUpdated.md), dalej **A**.
- [Plan implementacji](Stage7SalesInvoiceFormImplementationPlan.md), dalej **P**.
- [Rejestr decyzji i kontrakty 7.0](Stage7ContractDecisions20261229.md), dalej **C**.

Odwołania A/P/C podają sekcje i numery wierszy wersji utrwalonych w §2. W odsyłaczach do źródeł `#L…` wskazuje początek istotnego fragmentu. Nie są to odniesienia do przyszłego kodu etapu 7.

Porównano rejestr z bieżącym zleceniem właściciela, wariantami D01–D10 z [przeglądu pierwotnej analizy](Stage7SalesInvoiceFormAnalysisReview20261228.md#L165) i odpowiednimi inwentaryzacjami [pierwszej analizy](Stage7SalesInvoiceFormAnalysis.md). Przeczytano właściwe fragmenty specyfikacji i [planu etapów](SalesInvoiceImplementationPlan.md), w szczególności historię kontraktów etapu 3/C1, snapshotów, wdrożeń i ograniczeń późniejszych etapów. Bieżące statusy zweryfikowano z [odbiorem 6E](Stage6EAcceptance20261228.md) i [OpenFindings](OpenFindings.md). Starsze rekomendacje wariantów traktowano jako historię, zgodnie z pierwszeństwem decyzji właściciela.

Statycznie prześledzono wybrane ścieżki przez Domain, Application, Infrastructure, API i React: zapis i źródła faktury, uprawnienia, kartotekę kontrahentów, koordynator operacji, blokady, historyczne projekcje wejścia, capture/readery snapshotów oraz asercje istniejących testów. Szczegółowe podstawy kodowe znajdują się w §6–§10. Nie ograniczono oceny do zgodności nazw i liczników w dokumentach.

Wykonano nieinwazyjne kontrole Git, sum SHA-256, lokalnych odsyłaczy, spójności liczby kolumn tabel, końcowych białych znaków oraz występowania identyfikatorów decyzji i kryteriów. Kontrole tekstu wykonano skryptem Node uruchomionym ze standardowego wejścia, bez tworzenia dodatkowego pliku. To **kontrole dokumentacji, nie testy aplikacji**.

Ocena „zgodne” oznacza zgodność opisanego wymagania/projektu w zbadanym zakresie. Nie oznacza wykonania, zaliczenia T7/K7 ani bezpieczeństwa wdrożonej funkcji. „Luka” oznacza konkretny brak kontraktu lub rozróżniającego scenariusza dowodowego. Nie uznano za nowy błąd samego wyboru pełnego U03-B, wspólnego jądra U04-A, odrębnego prawa Manage czy zachowania legacy bez tokenu.

## 2. Stan referencyjny i integralność materiałów

### 2.1. Git i zakres niezmienności

Na wejściu lokalne HEAD i `origin/master` wskazywały **`60bc44f125b059121e09c78606b840e013ef1853`**. Gałąź: `master`. Różnice śledzone i staging były puste. Zastano pięć nieśledzonych plików:

```text
?? docs/Stage7ContractDecisions20261229.md
?? docs/Stage7SalesInvoiceFormAnalysis.md
?? docs/Stage7SalesInvoiceFormAnalysisReview20261228.md
?? docs/Stage7SalesInvoiceFormAnalysisUpdated.md
?? docs/Stage7SalesInvoiceFormImplementationPlan.md
```

Dokumenty etapu 7 nie należą zatem do drzewa wskazanego commita. Przedmiotem audytu są ich lokalne bajty o poniższych sumach. Brak diff kodu względem HEAD potwierdza zgodność śledzonych źródeł z referencją, ale nie dowodzi pochodzenia nieśledzonych dokumentów z serwera Git. Nie wykonywano fetch, połączenia ze zdalnym Git ani weryfikacji wdrożenia.

| Materiał | Bajty | SHA-256 |
|---|---:|---|
| Stage7SalesInvoiceFormAnalysis.md | 90956 | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| Stage7SalesInvoiceFormAnalysisReview20261228.md | 61772 | `88E9347FBA637EE1C7307C1FA24E45C083F09E7BD07BF39E1F945B1282B0C255` |
| A — Stage7SalesInvoiceFormAnalysisUpdated.md | 51580 | `84EF8D3F02879DAAD23052A50C0E08C45E8FDB5AB1345430457C40837328CC4B` |
| P — Stage7SalesInvoiceFormImplementationPlan.md | 106312 | `C7C1EA609AE172EC523622E36DE1120CD6FCA97BADA88D9677A1959ADCF8978D` |
| C — Stage7ContractDecisions20261229.md | 40211 | `89589C93BA239FBB36A4E991B54F6C3A379F379E48BE277609684889635D1C55` |

Sumy dwóch dokumentów historycznych zgadzają się z wartościami zapisanymi w A §1 i P §1. Kontrola trzech aktywnych dokumentów: **0 brakujących lokalnych odsyłaczy, 0 niespójnych szerokości tabel, 0 wierszy z końcowymi białymi znakami**. Każdy zawiera D01–D10 i U01–U07; P ma **20 odrębnych wierszy kryteriów K7-01–K7-20**. Są to wyniki strukturalne, nie dowód kompletności semantycznej.

W źródłach jest 25 plików metadanych migracji głównego AppDbContext; ostatni to `20261218080429_AddSalesInvoiceProductSources`. Nie odczytywano `__EFMigrationsHistory` żadnej bazy i nie potwierdzano zastosowania migracji.

### 2.2. Formalne odniesienie i wcześniejsze decyzje

| Zestaw zaakceptowany wcześniej | Formalny baseline, bez ponownego wykonania |
|---|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794/4794 |
| GUS offline | 13/13 |
| React | 1223/1223 |
| Standardowy Playwright, pojedynczy pełny przebieg, retries=0 | 409/409 |
| Rzeczywiste React–API–SQL | 68/68 |
| **Razem** | **6507/6507** |

Etapy 1–6 pozostają formalnie zaakceptowane. Weryfikacja historycznych odbiorów w tej pracy jest dokumentacyjna; nie przeprowadzono ponownego audytu ich surowych wyników lub manifestów 1289/6946/1325. Pierwsze Playwright 402/409, dodatkowe E9 26/38, cztery testy indeksu i pozostałe próby historyczne pozostają poza baseline. Brak wykonanej zewnętrznej kopii oraz brak surowych artefaktów w czystym klonie pozostają ograniczeniami.

## 3. Macierz zgodności wszystkich 17 decyzji

Warianty D porównano z historycznymi kartami i ich przyjętym brzmieniem w aktualnym rejestrze. U01–U07 dodatkowo porównano bezpośrednio z bieżącym zleceniem. Nie dysponowano osobnym, pełnym zapisem wcześniejszej rozmowy właściciela o D01–D10; nie potwierdza się niezależnie autorstwa tego zapisu decyzji.

| Decyzja | Ocena i sprawdzona semantyka | Miejsca w dokumentach; realizacja i dowód |
|---|---|---|
| D01 A+A1+L1 | Zgodne: profil per tenant, NIP z TaxEntity, osobne delegowane prawo, stare snapshoty bez rebind. Uwaga organizacyjna O01 nie jest zmianą decyzji | A §2/4/5; C w.13, 54–66, §7; P §7A, T7-A1–A3/C2/G4, K7-02/09/19 |
| D02 C | Zgodny zamknięty zakres F01–F12; kwota akcyzy oddzielona od kwalifikacji. Low R03 dotyczy oznaczania zmienianych reguł e-mail | A §4; C §3; P §2.1/7D/7G, T7-D1/D4/G3, K7-13/14 |
| D03 B | Zgodne: świeży compare/resolve, maski, null jako jawne usunięcie, zachowanie niewybranych grup i lokalnych zmian. Stare utrwalone wersje odróżniono od nowych nieaktualnych intencji | A §5; C §5; P §2.2/7C, T7-C1–C3, K7-03/16/20 |
| D04 B | Zgodne rozdzielenie create/link/save, pełny prefill i trwały wynik. R02 wymaga domknięcia relacji do zachowywanej starej ścieżki „Dodaj i wstaw” | C w.16, §5.2/6.1; P §7B/7E, T7-B2/B3/E1–E3/H1, K7-05/15 |
| D05 A | Zgodne: sześć trybów, 36 par, atomowa utrata tylko po zgodzie, self no-op, brak czyszczenia GET | C w.17; P §2.3/7D, T7-D2, K7-04 |
| D06 B | Zgodne: payload bieżącej rewizji, wspólne reguły, zero zapisu i brak fałszywej gotowości. R03: ewidencja nowej reguły gotowości | A §6.3; C w.18/146; P §7G, T7-G1–G4, K7-06/19 |
| D07 B | Zgodne: 0/1/wiele alternatyw, 16 par, osobny kraj Other, bez doboru VAT i kraju z adresu | C w.19/106; P §2.3/7C/7D, T7-D3/C3, K7-04/16 |
| D08 B | Zgodne: góra/dół, klawiatura, stałe GUID, Ordinal i trwały reopen, bez Drag & Drop | C w.20; P §7F, T7-F1–F3, K7-17 |
| D09 A | Zgodne: zachowane dwa zamknięcia i wiele paneli, bez ponownego otwierania 4C | C w.21; P §7F/§6, T7-F2, K7-10/17 |
| D10 B | **Luka R01:** opis statusów/unknown i trzech buforów jest poprawny, ale brak jawnej granicy nowy payload–stara projekcja przy replay | A §6.2; C w.22/145/155/208; P §3.2/7B/7H, T7-B2/H1–H3, K7-08/15/18 |
| U01 A | Zgodne: optional exact ExciseAmount, null≠0, zawarta w cenie, bez drugiego doliczenia; ExciseRefund tylko preserve | C w.23/60–61; P §7D/7F/7G, T7-D4/F3/G3, K7-07/14 |
| U02 A | Zgodne: waluta faktury, clear wszystkich nie-null, w tym 0, jeden istniejący dialog, cancel i GET/save bez clear | C w.24; P w.108/296/297/526, T7-D4/I4, K7-14 |
| U03 B | Zgodne: wszystkie C01–C06 we wszystkich warstwach i mapowaniach; token agregatu, presence i rodzic z GLN. Brak śladu aktywnego wariantu ograniczonego katalogu | A §4.1/5; C §3.2/4/8; P §7B i macierz C01–C06, T7-B1/B4/C3/E1/I3, K7-13/20 |
| U04 A | **Luka R01** na granicy rozszerzenia protokołu; poza nią właściwie ograniczono jądro, adaptery, storage i szczególny audyt 7B. Produkty poza ekstrakcją | A §6.1; C §6.1/8.1; P §7B/§4.1, T7-B2/B3/I1/J2, K7-15 |
| U05 A+A | Zgodne: Manage niezależne od Read; nowy kontrahent initiator-only status/replay; brak Contractors.Write i brak takiej zmiany dla faktur | C §7; P §3.4/7A/7B/7H, T7-A2/B3/H3, K7-02/08/19 |
| U06 A | Zgodny projekt końcowej ochrony źródeł, historii i rollout bez starych writerów. O01 dotyczy momentu wykazania gwarancji między 7A a 7C; R01 ochrony znaczenia historycznego klucza | C w.28, §9; P §3.2/7C/7I, T7-A3/C3/I3, K7-09/19/20 |
| U07 A | **Luka R02:** pełne zastąpienie i potwierdzenie opisano dla Select kontrahenta, bez zamknięcia wszystkich istniejących wejść zastępujących Buyer, zwłaszcza GUS | C w.29/122–126; P w.104/279/308/515/528, T7-C3/E3, K7-03/05/16 |

Nie znaleziono aktywnego powrotu do globalnego profilu TaxEntity, ręcznej edycji sprzedawcy, priorytetu NIP→UE→Other przy wielu numerach, braku trwałej idempotencji nowego flow ani odłożenia zaakceptowanych D08/D10. Występowanie takich wariantów w dwóch dokumentach historycznych nie jest sprzecznością aktywnego planu.

## 4. Macierz wymagań i K7-01–K7-20

Każdy wiersz poniżej opisuje przyszły dowód. **Żadne K7 nie zostało w tej sesji zaliczone wykonawczo.** Obecność wszystkich 20 kryteriów potwierdzono; dla kryteriów dotkniętych R01/R02 nie potwierdza się kompletności ich obecnej operacjonalizacji.

| K7 / wymaganie | Pakiet i planowana rodzina testów | Wymagany dowód i ocena pokrycia planu |
|---|---|---|
| 01 — nowa faktura, częściowy Draft | 7A/C/D/G/I; A3/C3/D1/G1/I2 | Realny formularz→API→SQL→reopen, także braki; opisane. Przebieg GUS z utratą danych wymaga R02 |
| 02 — sprzedawca i tenant | 7A/C/I; A1–A3/C2/I2 | Dwa tenanty jednego TaxEntity, obcy tenant, grant/deny/revoke, Manage bez Read; opisane |
| 03 — round-trip i refresh | 7B/C/D/I; B4/C1–C3/D1/I2 | Pełne Party i metadane, 64/32 maski, null/[]/race/cancel, SQL niewybranych grup; R02 dla innych wejść zastąpienia Buyer |
| 04 — daty i identyfikacja | 7C/D/G; D2/D3/G3 | 36/16 par, pusto/niepusto, self/cancel/stale, payload i gotowość; opisane |
| 05 — kontrahent z jednorazowego | 7B/C/E/H; B2/E1–E3/H1 | Trzy oddzielne zdarzenia create/link/save, pełny prefill, retry; R02 dla relacji ze starym „Dodaj i wstaw” |
| 06 — walidacja i cele | 7G/I; G1–G4/I2 | Payload B różny od zapisanego A, indeksy i GUID, zero SQL mutacji, stale response; opisane |
| 07 — finanse i produkty | 7D/F/G/I; D4/F3/I1 | Zamrożone wektory i jawne przykłady, pełne metadane produktu, akcyza bez doliczenia; opisane |
| 08 — prawa, konflikty i retry | 7A/B/C/H/I; A2/B2/B3/C2/H1–H3 | Tenant, inicjator, CSRF, revoke i końcowy SQL; R01 dla nowej treści pod historycznym kluczem |
| 09 — historia i protokół | 7A/B/C/I; A3/B2/C3/I3 | Upgrade ze starego schematu, stare snapshoty i replay bez rebind, Down refusal/restore; R01 dla granicy projekcji |
| 10 — ergonomia i koszt | 7D/F/H/I; F2/H3/I4 | Natywne gesty, fokus, preview, mały viewport i ostatnia linia, realne bytes/czasy; opisane |
| 11 — regresja i niezależność | 7I/J; I1/J1/J2 | Pięć rozłącznych zestawów, zachowane 6507 rejestracji, jeden pełny Playwright retries=0; opisane, bez nowego wyniku |
| 12 — dossier i dług | 7I/J; I1–I4/J1 | Manifesty, źródło→asercja→raw, nieudane próby i cleanup, niezmienione Low; opisane |
| 13 — D02-C i U03-B | 7A–G/I; B4/C3/D1/D4/E1/G3 | Wszystkie F/C, 0/1/3/4 kontaktów, cztery GLN, nowe pola także w samodzielnym katalogu; opisane |
| 14 — akcyza i waluta | 7D/F/I; D4/F3/I4 | null/0/max/over/skala/raw, jeden dialog i wszystkie nie-null, kopia/ruch/reopen; opisane |
| 15 — trwałe create i reuse | 7B/H/I/J; B2/B3/I1/I3/J2 | Jeden COMMIT, osobny rejestr, savepoint/kill/restart, oryginał vs current; R01 dla starego projekcyjnego zakresu wejścia |
| 16 — intencje i własność | 7B/C/E/I; C1–C3/E3/I2 | Pochodzenie per grupa, nieaktualne pending intents odrzucone, LinkCreated bez fałszywego baseline; R02 dla kompletności wejść zmiany nabywcy |
| 17 — trwała kolejność | 7F/I; F1–F3/I2 | Pełne mapy po GUID, raw/invalid, SQL Ordinal i reopen, wszystkie metody B2; opisane |
| 18 — ustalanie wyniku | 7B/E/H/I; B2/E2/H1–H3 | Frozen create, trzy bufory PUT, brak auto-PUT/merge i wnioskowania COMMIT z równości; R01 dla znaczenia replay |
| 19 — profil i walidacja bez mutacji | 7A/C/G/I; A2/A3/C3/G2/G4 | Brak profilu nie blokuje kompletnej historii, zero identity/receipt/historii/RowVersion zmian przez walidację; opisane, R03 uzupełnia wersjonowanie reguł |
| 20 — token i zasoby | 7B/C/I/J; B1/B3/B4/C2/I4/J2 | Każdy writer i dziecko, spójny read, merge pod ochroną, guardy DML/order/foreign/revoke; opisane |

### 4.1. Zamknięte pola katalogu i ich mapowanie

| Pole U03-B | Typ, opcjonalność i walidacja w planie | Select / Refresh / Prefill / Create / LinkCreated |
|---|---|---|
| C01 otherTaxCountryCode | Nullable kod Other, dwie wielkie litery; nie pochodzi z siedziby i sam nie tworzy alternatywy numeru | Spójna TaxIdentity z OtherTaxNumber; prefill właściwego kraju, create utrwala; link zachowuje Party |
| C02 RegisteredOffice.Gln | Nullable tekst max 13 w AddressesData; istniejąca struktura siedziby i limity pozostają | MainAddress obejmuje GLN, w tym jawne null przy refresh; prefill przenosi GLN bez parsowania ulicy |
| C03 correspondenceAddress | Nullable odrębny typowany obiekt country/line1/line2, limity 2/512/512, kraj technicznie wymagany dla nowego obiektu | Cała osobna grupa; zgodny format linii umożliwia prefill bez zgadywania; create utrwala |
| C04 correspondenceAddress.gln | Nullable tekst max 13; własna obecność liścia, odrębny od GLN siedziby | Należy do korespondencji; mapowanie i usunięcie całego rodzica jawne |
| C05 contacts | 0..3 uporządkowanych par nullable email/phone, limity 255/16; bez null elementu, sortowania/deduplikacji | Cała grupa z kolejnością; tylko kontakty nabywcy w prefill/create, żadnych sprzedawcy |
| C06 eori | Nullable tekst max 256, odrębny od tożsamości podatkowej | Osobna grupa i jednoznaczny prefill/create; nie staje się czwartą alternatywą D07 |

Wszystkie sześć elementów mają przypisane Domain/SQL/request/command/DTO/readery/UI/walidację i testy T7-B1/B4/C1/C3/D1/E1/G3/H2/I3. Jest to pełny zakres biznesowych pól U03-B. LinkCreated w każdym przypadku oznacza wyłącznie powiązanie ID, bez kopiowania korekt dialogu na fakturę.

Semantyka presence jest dostatecznie opisana w C §4/P §2.1.1: missing zachowuje aktualny stan, explicit null czyści nullable liść/obiekt, contacts:null lub [] daje [], obecna lista zastępuje kolejność. Presence liści korespondencji przechodzi przez wszystkie warstwy. Brak GLN przy zachowanej siedzibie zachowuje GLN; usunięcie rodzica ze znanym GLN wymaga świadomego `clearFields:["registeredOffice"]`, inaczej atomowe 409. Nieznane lub sprzeczne instrukcje dają 400. To nie jest brakująca decyzja właściciela.

Nowy klient używa expectedVersion; legacy bez tokenu ma bezpieczny merge nowych pól pod blokadą aktualnego agregatu, ale nie pełną ochronę przed konfliktami starych pól core. To ograniczenie zapisano jawnie i nie klasyfikuje się go jako nowego ustalenia.

## 5. Wyniki obszarów A–H

| Obszar | Wynik audytu statycznego |
|---|---|
| **A. Kompletność i spójność** | Wszystkie 17 decyzji i 20 K7 są obecne; aktywne dokumenty w zasadniczym zakresie zgodne. Rozróżnienie decyzji, przyszłego kodu i formalnego odbioru prawidłowe. Luki R01/R02 oraz Low R03 opisano oddzielnie. Brak nieaktualnego aktywnego wariantu ograniczonego U03 |
| **B. Kartoteka U03-B** | Zamknięta lista C01–C06, limity, presence/legacy, token agregatu, migracja i mapowania opisane spójnie. Plan trafnie identyfikuje odtwarzanie danych przez serwis i usuwanie adresów przez repozytorium. Nie wykazano nowego braku biznesowego pola |
| **C. Profil i źródłowość** | Profil per tenant zamiast zmiany współdzielonego TaxEntity, niezależne Manage/Read i brak ręcznego sprzedawcy są poprawne. Jest brak profilu, ochrona kompletnej historii, własność grup i kontrola źródła przy save. O01 wymaga pilnowania momentu odbioru 7A; nie stwierdzono wdrożonego obejścia |
| **D. Wspólne jądro** | U04-A wykonalne jako ograniczona ekstrakcja z typowanymi adapterami; odrębne rejestry i polityki dostępu rozpoznane. Szczególny audyt 7B jest szeroki. R01 pozostawia istotną lukę w kontrakcie i testach replay między generacjami wejścia |
| **E. Formularz** | Select/Refresh/LinkCreated/detach, daty, tożsamość, ruch linii, akcyza, kod 8, walidacja i unknown PUT mają rozbudowane kryteria. R02: brak zamkniętego wykazu wszystkich istniejących wejść całkowitej zmiany Buyer i testów utraty danych na każdej ścieżce |
| **F. Migracje i zgodność** | Addytywne M7-A/B1/B2/C, bez backfill snapshotów i dublowania istniejących pól faktury; upgrade/restore i niedopuszczenie starych writerów opisane. Stary request odróżniono od starego binarium. R01 dotyczy zgodności znaczenia historycznego klucza, R03 wersji reguł w nowych snapshotach |
| **G. Implementacja i testy** | Karty 7.0–7J określają wejścia, komponenty, kontrakty, prawa, historię, błędy, koszty, dowody i odbiór. Zależności są acykliczne; 7B poprzedza nowe mapowania, 7I integruje równoległe D/F. Rozdzielono mock od realnego SQL i baseline od dodatkowych prób. R01/R02 pokazują dwa przypadki, których sam szeroki nagłówek rodziny T7 nie zabezpiecza |
| **H. Granice zakresu** | Zachowane. Nie rozpoczyna się KSeF/issue, autosave/lease/auto-merge, XML/PDF, nowych podatkowych kwalifikatorów ani rozwoju WPF. Wybrane wcześniejsze pola D02-C/U03-B są objęte jawną decyzją, a nie nieautoryzowanym rozszerzeniem. Pięć Low i 4B-B zachowują statusy |

## 6. Oddzielna ocena bezpieczeństwa architektury 7B

### 6.1. Fakty z kodu referencyjnego

[SalesInvoiceOperationExecutor](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs#L14) autoryzuje przed odczytem klucza, wymaga czystego kontekstu i własnej transakcji, blokuje `xKsef:operation`, porównuje kind/InvoiceId/wejście według zapisanej wersji, utrzymuje savepoint, zapisuje trwały wynik i ponownie autoryzuje przed COMMIT. Jest konkretnie powiązany z fakturą, jej wynikiem i repozytorium. [Konfiguracja rejestru](../xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs#L14) zawiera fakturowe FK/CHECK. Nie jest gotowym wykonawcą dowolnego agregatu.

[ContractorService](../xKesf.Application/Contractors/ContractorService.cs#L25) generuje ID, buduje dane ponownie przy update i odczytuje poprzedni agregat przed zapisem. [ContractorRepository](../xKsef.Infrastructure/Persistance/Repositories/ContractorRepository.cs#L27) odczytuje core i adresy osobnymi zapytaniami; Add/Update same otwierają transakcję, a update przepisuje scalars i usuwa nieobecne adresy. Token korzenia bez objęcia tych ścieżek i dzieci nie wystarczyłby. Analiza i plan prawidłowo rozpoznają ten problem.

[TenantAuthorizationTransactions](../xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs#L105) rozpoznaje własność rzeczywistej transakcji/połączenia, izolację i hierarchię zasobów. Obecny dispatcher `BeforeLockAsync` zna konkretne namespace faktur; nowych namespace kontrahenta/profilu nie można uznać za automatycznie objęte tym samym guardem. P §3.3 i K7-20 wymagają jawnego wpięcia i negatywnych prób, więc nie uznano samego tego przyszłego zakresu pracy za brak planu.

[SalesInvoiceSourceLocks](../xKsef.Infrastructure/Persistance/SalesInvoiceSourceLocks.cs#L14) chroni istniejącą kolejność VAT/katalog/produkty i deklarację przed DML. [SalesInvoiceRepository](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs#L11) przygotowuje źródła pod ochroną dokumentu przed stagingiem. [SalesInvoicePersistenceScope](../xKsef.Infrastructure/Persistance/SalesInvoicePersistenceScope.cs#L36) rozdziela własną transakcję/savepoint oraz bezpieczny rollback i unieważnienie faktycznej transakcji przy awarii odzyskiwania. Ograniczona ekstrakcja powinna zachować te gwarancje, a nie tylko przenieść pętlę odczytu receipt.

### 6.2. Ocena kontraktów i planowanych dowodów

| Właściwość | Ocena projektu 7B i granica dowodu |
|---|---|
| Zakres wspólnego kodu | C §6.1/P §3.3/7B ograniczają do UoW, auth, klucza, weryfikacji wejścia, checkpointu, atomowości, replay i unknown; adaptery typowane. Bez uniwersalnej platformy komend |
| Stare rejestry i wyniki | Zachowane SalesInvoiceOperations, namespace, PK/FK/CHECK, rezerwacje i odczyt usuniętej faktury; wymagane stare wektory i realne operacje przed/po ekstrakcji |
| Odrębność kontrahenta | Osobny PK(TenantId,OperationId), namespace contractor-operation, requested/result ID i inicjator; brak FK do faktury |
| Uprawnienia i inicjator | Auth przed kluczem, po wait i przed COMMIT, także przy replay. Tylko nowy rejestr kontrahenta initiator-only; polityka faktur pozostaje. Wspólny kernel nie może sam narzucić jednego modelu obu adapterom |
| Kolejność blokad | Authorization→operation→document/header→serie/liczniki→VAT/katalog/produkty→źródła stron→DML. Writer źródła nie wraca po fakturę; profil przed kontrahentem, GUID według OrderIds. Guardy i brak konwersji S→X wymagają przyszłego wykonania |
| Granice transakcji | Jedna własna chroniona transakcja create i staging bez zagnieżdżonego BeginTransaction; rozpoznany rodzic zamiast dowolnego ambient. Testy dirty/foreign i rzeczywistego połączenia są wymagane |
| Znane odmowy | Rollback do savepoint i trwały bezpieczny rezultat; malformed/auth przed uruchomieniem nie tworzą fikcyjnej operacji. Nieznany błąd SQL/transportu nie staje się trwałą odmową |
| Niepewny COMMIT | Oba okna przed/po COMMIT, restart/kill, utracona odpowiedź; brak wpisu nie dowodzi rollbacku. Retry ten sam klucz i frozen input |
| Równoległy OperationId | T7-B2/B3 wymagają identycznych i różnych payloadów, ID i inicjatorów, auth po wait, jednego końcowego skutku; samo 201 nie wystarcza |
| Trwałość i późniejsza edycja | Oryginalny rezultat odrębny od bieżącego kontrahenta, niemodyfikowalny po zakończeniu, bez TTL znoszącego retry; edycja źródła nie zmienia fingerprint pierwotnego żądania |
| Historyczne projekcje | **Niepełne: R01.** Zamrożenie v1–v4 i wprowadzenie v5 nie zastępuje jawnej odmowy nowego wejścia pod starą projekcją |
| Produkty | Pozostają poza ekstrakcją. Istniejące źródła i creation fingerprint podlegają regresji przekrojowej, bez przebudowy dla ujednolicenia |
| Końcowe kontrole | P w.264/407/429 wymaga SQL i replay każdej próby, obu okien COMMIT oraz zachowania nieudanych wyników. To istotnie mocniejsze niż sprawdzanie odpowiedzi HTTP lub braku deadlock_report |

**Wniosek architektoniczny:** nie znaleziono podstaw do odrzucenia samego U04-A ani konieczności nowej architektury. Nie potwierdzono jednak bezpieczeństwa przyszłego wydzielenia. Zakres niezależnego audytu 7B jest zasadniczo właściwy, lecz wymaga dopisania kontraktu i rozróżniających asercji R01. Pełna regresja 6507 nie obejmuje jeszcze nieistniejącej nowej semantyki intencji stron i nie zamyka tej luki samym zachowaniem dawnych testów.

## 7. Formularz, profil i walidacja — podstawa oceny

[SalesInvoiceService.PrepareAsync](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs#L157) obecnie chroni NIP/tenant sprzedawcy, ale przyjmuje pozostałe dane klienta. Prawidłowo zaplanowano egzekwowanie U06, z osobnym zachowaniem niezmienionego starego Seller. [TenantService](../xKsef.Infrastructure/Tenants/TenantService.cs#L23) ponownie używa TaxEntity dla NIP; nowy profil musi być per tenant. [TenantPermissionPolicy](../xKesf.Application/Tenants/TenantPermissionPolicy.cs#L13) wiąże większość praw biznesowych z Read, zatem samo dodanie stałej Manage nie wystarczy. P wprost wymaga osobnej niezależnej gałęzi i realnych negatywnych prób.

Profil ma zamknięte Name, Address, CorrespondenceAddress, Contacts i Eori; NIP jest odczytywany z TaxEntity. Pięć zmiennych grup sprzedawcy daje 32 maski; sześć grup nabywcy daje 64. Pusta maska jest jawnie odrzucana, LinkCreated jest odrębną operacją. Brak własności pola różni się od źródłowego null. Wcześniej utrwalone grupy mogą mieć różne wersje; nowe efektywne intencje muszą być aktualne przy save. To spójny, choć wymagający wykonawczo kontrakt.

[SalesInvoiceForm](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L73) ma obecnie różne wejścia zmiany Buyer; ich rozdzielenie jest podstawą R02. Daty w w.155 i identyfikacja w w.167 zachowują nieaktywne dane, co prawidłowo wskazano jako zakres D05/D07. Nie uznano tych starych zachowań za nowo wprowadzone błędy planu. Plan ma pełne macierze 36/16 i testy payload/save/GET/readiness, a nie samych kontrolek.

[formState.saved](../xKsef.Web/src/features/salesInvoices/formState.ts#L120) zachowuje nowszą lokalną rewizję i ma specjalne zużywanie zapisanych intencji produktów. P wymaga analogicznego bezstratnego rozliczenia nowych intencji stron, odróżnienia wysłanego i lokalnego stanu oraz trzech buforów przy unknown PUT. Nie proponuje automatycznego podbicia Version, PUT ani merge. Ograniczenie pamięci do sesji przeglądarki jest jawne, zgodne z pozostawieniem autosave w etapie 9.

[SalesInvoiceFa3Validator](../XKsef.Domain/SalesInvoices/SalesInvoiceFa3Validator.cs#L41), [IssuanceValidator](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs#L43) i [istniejące asercje](../xKsef.Tests/Application/SalesInvoiceIssuanceValidatorTests.cs#L217) potwierdzają różnicę między strukturą Draft a gotowością. GLN `ABC` jest świadomie dopuszczane; narzucenie nowego wzorca cyfr byłoby nieuzasadnione. Akcyza ma istniejące pole i walidację skali/zakresu; nie potrzeba dublującej kolumny faktury. Plan nie zmienia sales-v4 ani podatkowego wyboru użytkownika.

Niezapisująca walidacja ma wspólne wejście i adapter do istniejącego agregatu; nie ma zapisu „próbnej faktury”. Wymagane są kontrprzykład A/B, kontrola stanu SQL przed/po, indeksowane cele kontaktów/korespondencji oraz niezależne oczekiwane kody. T7-G nie opiera się wyłącznie na porównaniu funkcji do samej siebie. Low R03 dotyczy odrębnego, pominiętego aspektu historycznej identyfikacji reguł.

## 8. Rejestr nowych ustaleń

### S7-PLAN-AUD-R01 — nowa treść wejścia nie ma jawnej granicy replay pod v1–v4

| Właściwość | Treść |
|---|---|
| Severity / status | **Medium, otwarte; blokuje rekomendację formalnej akceptacji planu** |
| Dokument / sekcja | C §6.1 w.155 i §9 w.208; P §3.2 w.158, §7B w.260–264, §7C w.282 oraz K7-09/15/18 |
| Miejsce w kodzie | [Executor w.31–36](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs#L31); [dispatcher/projekcje hasha w.11–46](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs#L11); [zamrożone pola V1 w.38–79](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationV1.cs#L38) |
| Wymagania / decyzje | U04-A, D10-B, ochrona historycznych wyników U06-A; K7-08/09/15/18 |
| Nowa decyzja właściciela | **Nie** — potrzebne doprecyzowanie techniczne istniejącej gwarancji klucza i projekcji |

**Problem.** Dokumenty wymagają nowej projekcji dla intencji/pochodzenia stron oraz zachowania v1–v4 i replay według zapisanej wersji. Nie ustalają jednak wprost zachowania dla istniejącego klucza v1–v4, gdy ponowiony request zawiera nowe, semantycznie istotne intencje lub metadane, których stara projekcja nie obejmuje. Zachowanie starych wektorów i dodanie v5 nie wykluczają pominięcia takich pól przy obliczaniu starej projekcji. Rodziny T7-B2/C3/I3 nie wskazują tego krzyżowego przypadku jako obowiązkowej negatywnej asercji.

**Dowód i kontrprzykład projektowy.** Executor przy replay wywołuje `Compute(command, operation.HashVersion)`, a nie wybór najnowszej wersji. Zamrożona projekcja V1 enumeruje pola Draft i Party; nowe człony nie zostaną przez nią automatycznie objęte. Obecny kod ma jawne bramki `HasReferences`/`HasProducts`, odrzucające nowszą semantykę pod nieobsługującą jej starszą wersją. [Test ReferenceSelectionUsesV3AndCannotReplayUnderAFrozenOlderHash](../xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs#L11) wymaga takiej odmowy dla wcześniejszego rozszerzenia. Samo zachowanie tego testu nie sprawdzi nowych pól etapu 7.

Możliwa niezgodna realizacja obecnego szczegółowego planu testów: dodać wybór v5 dla nowych operacji i jego poprawne wektory, pozostawić dawne wektory bez zmian, lecz nie rozszerzyć bramki dopuszczalności wejścia przy odczycie dawnego receipt. Żądanie o starych polach A i dodatkowej nowej intencji B mogłoby dostać replay wyniku A pod dawnym kluczem. To problem **projekcji kontraktu wejścia**, nie słabości kryptografii; żadnej analizy kryptograficznej nie wykonywano.

**Konsekwencja.** UI może uznać nową intencję za objętą sukcesem historycznej operacji, chociaż nie była częścią jej wejścia. Naruszona byłaby gwarancja rozróżniania zmienionego wejścia oraz czytelność Original/Current. Nie twierdzi się, że nieistniejąca implementacja etapu 7 już popełnia ten błąd.

**Kierunek poprawy.** Dopisać wersjonowaną macierz dopuszczalności wejścia: stare requesty w swoim dawnym zakresie zachowują replay bez ponownego rozwiązywania bieżących źródeł; semantycznie nowa treść pod nieobejmującą jej zapisaną projekcją jest odrzucana stabilnym konfliktem protokołu/klucza, przed uznaniem wyniku za zgodny z requestem. Nie zmieniać bajtów dawnych projekcji ani przeliczać zapisanych hashy. Puste reprezentacje zgodne ze starym protokołem należy odróżnić od rzeczywistej nowej intencji.

**Kryterium weryfikacji poprawki planu.** C i P wskazują osobno dla v1, v2, v3 i v4: niezmieniony dawny request→stary wynik; ten sam klucz+nowa semantyka stron→odmowa bez biznesowego DML i bez zmiany receipt; nowy klucz+nowy protokół→nowa projekcja. Przyszłe testy obejmują zakończony sukces i trwałą odmowę, zmianę źródła po pierwotnym COMMIT oraz v5 razem z produktami/referencjami. Wymagać kontroli SQL/rejestru, a nie tylko testu wyboru `VersionFor`. Dopisać punkt do szczególnego audytu 7B i odbioru 7C/7J.

### S7-PLAN-AUD-R02 — U07 i potwierdzenie utraty nie obejmują jawnie wszystkich wejść zmiany nabywcy

| Właściwość | Treść |
|---|---|
| Severity / status | **Medium, otwarte; blokuje rekomendację formalnej akceptacji planu** |
| Dokument / sekcja | C §1 w.29 i §5.1 w.122–126; A §5 w.135–137; P §2.2 w.104, §7C w.279, §7E w.308–315, K7-01/03/05/16 |
| Miejsce w kodzie | [SalesInvoiceForm.selectContractor w.73](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L73), [createdContractor w.109–112](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L109), [akcje nabywcy w.160–164](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L160), [osobny callback GUS w.194](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx#L194) |
| Wymagania / decyzje | U07-A, ochrona lokalnych danych D03/D10, zachowanie istniejącego UX i funkcji; K7-01/03/05/13/16 |
| Nowa decyzja właściciela | **Nie**, dla zastosowania uzgodnionej ochrony utraty danych. Ewentualny świadomy wyjątek dla określonej ścieżki wymagałby jawnej decyzji właściciela |

**Problem.** Kontrakt szczegółowy opisuje Select **innego kontrahenta** oraz Refresh tego samego SourceContractorId. Plan zachowuje istniejące GUS i „Dodaj i wstaw”, ale nie zamyka listy wejść zastępujących Buyer ani nie wymaga tych samych asercji utraty/cancel/stale revision dla każdej z nich. „GUS nabywca” w K7-01 potwierdza ścieżkę utworzenia podstawowej faktury, a nie semantykę zastępowania już wypełnionej strony. Nie określono też wyraźnie skutku dla istniejących intencji/baseline po zastąpieniu Buyer danymi GUS.

**Dowód.** Bieżący callback GUS wykonuje osobne `patch({ buyer: … })`, poza `selectContractor`, budując jedynie nazwę, tożsamość i adres. Może więc zastąpić istniejącego Buyer i usunąć kontakty, korespondencję, GLN, EORI oraz inne zachowane pola. P §7C wymaga potwierdzenia dla Select innego kontrahenta; testy T7-C3/E3 wymieniają Select/Refresh/LinkCreated/detach. W P §7E zachowano osobny „Dodaj i wstaw”; jego dotychczasowy callback także podmienia Buyer. Brak obowiązkowej macierzy tras nie pozwala obiektywnie odróżnić pełnego wykonania U07 od poprawy wyłącznie lookupu katalogowego.

**Konsekwencja.** Wykonawca może poprawnie wdrożyć i przetestować nowy katalogowy Select, zachowując cichą utratę rozbudowanych danych przez GUS lub starą ścieżkę dialogu. Jest to luka planu ochrony danych istniejącego formularza, nie żądanie nowej integracji live ani rozszerzenia danych GUS o pola U03-B.

**Kierunek poprawy.** Wskazać zamknięty wykaz wejść całkowitej podmiany nabywcy: lookup, istniejące „Dodaj i wstaw” i wybór wyniku GUS, z rozróżnieniem nowego LinkCreated i detach, które nie podmieniają pól. Każda pełna podmiana musi wyliczać rzeczywistą utratę przed mutacją, obejmować wszystkie pola starego Buyer i właściwe metadane, respektować kontekst/revision oraz zachować całość przy cancel. GUS nie otrzymuje fikcyjnego katalogowego źródła ani wersji kontrahenta. Nie trzeba ujednolicać implementacji komponentów, aby ujednolicić kontrakt skutku.

**Kryterium weryfikacji poprawki planu.** Dla każdej trasy przypisać T7 i K7 oraz jawne przypadki: pusty Buyer bez zbędnej zgody; pełny Buyer z kontaktami/oboma GLN/korespondencją/EORI/niewidocznymi polami; accept; cancel; zmiana rewizji/tenanta podczas pobierania lub potwierdzenia; usunięcie nieaktualnego powiązania/intencji bez fałszywego provenance. Potwierdzić potem pełne save/GET/SQL oraz brak zmian przy cancel. Wynik GUS wolno zapewnić lokalnym deterministycznym fixture; badana podmiana i zapis faktury mają być rzeczywiste.

### S7-PLAN-AUD-R03 — dodanie reguły e-mail nie jest rozliczone w wersji reguł snapshotu

| Właściwość | Treść |
|---|---|
| Severity / status | **Low, otwarte; nie blokuje samoistnie akceptacji planu** |
| Dokument / sekcja | A §6.3 w.167; P §7G w.344 oraz §3.2 w.158; C §3.1 w.64 i §6.1 w.155 |
| Miejsce w kodzie | [IssuanceValidator w.48–50](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs#L48); [SnapshotCapture.RulesVersion w.11 i capture w.48–49](../xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotCapture.cs#L10); [test stałej wersji](../xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs#L112) |
| Wymagania / decyzje | D02-C, D06-B, historia i traceability U06-A, K7-09/19 |
| Nowa decyzja właściciela | **Nie** — techniczne oznaczenie zmienionych reguł i zgodności historii |

**Problem i dowód.** Plan jawnie dodaje do wspólnej gotowości kontrolę formatu e-mail, podczas gdy bieżąca ścieżka sprawdza tu znaki XML i limity w warstwie strukturalnej. Capture zapisuje odrębne `RulesVersion="issuance-v2"`. Dokumenty omawiają nowy hash/projekcję/capture dla pochodzenia stron, ale nie określają, jak ta rzeczywista zmiana reguł gotowości wpłynie na RulesVersion i jej dotychczasową asercję. Nowa projekcja danych nie jest tym samym identyfikatorem co wersja reguł.

**Konsekwencja.** Dwa nowe zatwierdzenia z różnych zestawów reguł mogłyby mieć tę samą etykietę reguł, utrudniając późniejszą interpretację dowodów. Nie wykazano zmiany historycznych snapshotów; nie jest to argument przeciw uzgodnionej kontroli technicznego formatu e-mail.

**Kierunek poprawy i kryterium weryfikacji.** Rozliczyć wersję reguł w 7G/7I: wskazać identyfikator nowych reguł lub istniejący jednoznaczny mechanizm ich rozróżnienia, miejsce capture i test. Przyszła asercja ma odróżniać nową walidację e-mail od dotychczasowej, potwierdzić właściwą etykietę nowych snapshotów oraz zachowanie starych odczytów/replay. Sam GET/PUT technicznie dopuszczalnego starego Draft nadal nie może zostać zaostrzony tą regułą gotowości.

## 9. Obserwacje i odziedziczone ryzyka — poza rejestrem nowych błędów

### 9.1. Obserwacje

**O01 — granica odbioru 7A względem 7C.** P w.236/243/246 przewiduje podłączenie profilu do nowej faktury i „red/green źródłowej luki” w materiale 7A, a Service.PrepareAsync/protected write path i pełny protokół przypisuje 7C zależnemu od 7A+7B (P w.214/272). Sam kod referencyjny nadal dopuszcza dowolne dane Seller poza tożsamością. Należy ustalić w zleceniu wykonawczym, czy część ochronna trafia do 7A, czy jej dowód i dopuszczenie całości nastąpią dopiero po 7C. Nie klasyfikuję tego jako nowej potwierdzonej luki bezpieczeństwa: plan ma końcową ochronę U06 i rollout zgodnego zestawu, nie nakazuje publikacji samotnego 7A. Nie wolno natomiast odebrać źródłowości w 7A na podstawie samego ustawienia profilu i disabled inputu, ani wprowadzić przejściowego bypassu dla fixture.

**O02 — stan po awarii przeglądarki.** P w.364/372 jawnie utrzymuje frozen payload tylko w sesji formularza. Trwały rejestr serwera nie przywróci utraconego lokalnego OperationId/payloadu po utracie całego procesu przeglądarki. Jest to opisane ograniczenie D10 przy pozostawieniu autosave w 9, a nie nowy błąd. Test restart/kill backendu z zachowanym żądaniem klienta nie może być przedstawiany jako dowód odzyskania niezapisanej pracy po restarcie przeglądarki.

**O03 — rodziny testów nie są wynikami ani liczbą nowych rejestracji.** Plan prawidłowo odróżnia 64/32 maski i 36/16 przejść od przyrostu baseline, wymaga zachowania failed/trace i pojedynczego pełnego Playwright. Przyszły audyt powinien sprawdzić konkretne asercje i multizbiór przypadków; sam spis T7 nie wystarcza. Nie zaleca się mechanicznego zwiększania liczby testów bez nowych kontrprzykładów.

### 9.2. Pięć Low i 4B-B

| Pozycja odziedziczona | Status zachowany i znaczenie dla audytu planu |
|---|---|
| S6E-AUD-R02 | **Low otwarte**, ryzyko zaakceptowane. Dwa poprawione cykle i kontrolowany 409 nie rozstrzygają wyników historycznych operacji i brakujących końcowych kontroli. Nowe locki wymagają własnych celowanych prób; to nie zamknięcie Low |
| S6E-REAUD-R01 | **Low otwarte**. Niewyjaśnione opóźnienia/timeouty pozostają; nowe błędy UI należy oceniać oddzielnie i zachowywać pierwotne deadline |
| S6B-AUD-R03 | **Low otwarte**. 500 zamiast normatywnego 413 przy przekroczeniu body. Plan zachowuje granice i jawne niezgodne próby, bez uznawania 500 za prawidłowy kontrakt |
| OPT1-AUD-R01 | **Low otwarte**. Zmiana objętego SQL/EF uruchamia wcześniejszy obowiązek analizy i negatywnych prób; samo U04 nie jest naprawą parsera/markera |
| 4C-REAUD-R01 | **Low otwarte**, powrót przy wznowieniu 4B-B. Nowe cele walidacji nie są zgodą na naprawę kalkulatora lub odłożonych rabatów |
| 4B-B | **Deferred**; nie przywrócono solvera, globalnego rabatu ani usuwania historycznego żądania |

WPF pozostaje poza rozwojem i obowiązkową regresją. Nie zamknięto ani nie przeklasyfikowano żadnej powyższej pozycji. Nowe R01–R03 w tym raporcie nie są automatycznie wpisane do OpenFindings i nie zastępują wcześniejszych identyfikatorów.

## 10. Kompletność 7.0, zależności i wymagane decyzje

Kontrakty 7.0 mają wystarczająco określony zasadniczy model pól, presence/clear, maski, aktualność grup, granice transakcji, uprawnienia, migracje i rollout. Nazwy nowych DTO/tras i liczba fizycznych migracji są prawidłowo oznaczone jako projekt. Ich roboczy charakter sam nie stanowi ustalenia audytowego. K7-01–K7-20 i macierze pól/rodzin testów są obecne i w większości mają obiektywnie sprawdzalne rezultaty.

Do rekomendacji odbioru 7.0 brakuje domknięcia R01 i R02 w **kontraktach oraz odpowiadających kartach/testach/kryteriach**, a nie tylko deklaracji „zachować zgodność” lub „zachować dane”. R03 wymaga jawnego rozliczenia w wykonaniu albo jawnego przyjęcia tego nowego Low; nie jest odziedziczonym ryzykiem zaakceptowanym wraz z etapem 6.

Graf 7.0→7A/7B/7D/7F, 7A+7B→7C, 7B+7C+7D→7E, 7A+7C+7D→7G, 7B+7C+7E→7H, 7A–7H→7I→7J jest acykliczny i logicznie uzasadniony. Integracja G z E/F/H jest jawnie przypisana 7I. O01 dotyczy momentu dowodu źródłowości, nie wymaga nieuzasadnionego globalnego przestawienia całego harmonogramu.

**Nie wykryto koniecznej nowej decyzji biznesowej sprzecznej z D01–D10/U01–U07.** R01 jest rozstrzygnięciem technicznym zgodności protokołu, R02 doprecyzowaniem pełnego wykonania zaakceptowanej ochrony utraty nabywcy, R03 ewidencją wersji reguł. Gdyby wykonawca chciał wyłączyć istniejącą trasę GUS/„Dodaj i wstaw” z uzgodnionej ochrony, byłaby to proponowana zmiana zakresu wymagająca decyzji właściciela; raport takiego wyjątku nie przyjmuje.

Osobną decyzją właściciela pozostają przyjęcie poprawionego planu/odbiór 7.0 oraz zlecenie określonego zakresu implementacji. Niniejszy raport nie nadaje tych zgód i nie rozpoczyna 7A.

## 11. Ograniczenia dowodowe

- Audyt nie uruchamiał kodu ani testów. Nie ma nowego wyniku regresji, pomiaru wydajności, próby deadlock/COMMIT/restore lub demonstracji UI. Przejrzane asercje są dowodem zakresu istniejących testów, nie ich zaliczenia dzisiaj.
- Nie istnieje jeszcze implementacja etapu 7. Ustalenia R01/R02 opisują braki kontraktu i rozróżniających prób wobec rzeczywistej struktury referencji; nie są raportem z wykorzystania podatności lub utraty danych w nowym kodzie.
- Przegląd kodu i testów był celowany w ryzyka A–H, nie stanowił ponownego pełnego audytu wszystkich zaakceptowanych modułów, parsera SQL, mechanizmów kryptograficznych, systemu operacyjnego ani infrastruktury produkcyjnej.
- Stan Git i sumy identyfikują lokalne materiały. Nie weryfikowano serwera zdalnego, wdrożenia, bazy roboczej, autorstwa wcześniejszych rozmów lub kompletności wszystkich lokalnych surowych archiwów.
- Nie sprawdzano aktualności zewnętrznego prawa, schematu lub rejestrów przez Internet. Oceniano zgodność z lokalnie zamrożonymi kontraktami i decyzją o braku interpretacji prawa, nie aktualny audyt podatkowy/FA(3). Nie wykonywano live KSeF/GUS.
- Niezależność tej pracy polega na odrębnej roli audytora, samodzielnej weryfikacji źródeł i niewprowadzaniu własnych poprawek do ocenianych materiałów. Nie jest deklaracją certyfikacji przez zewnętrzną organizację ani potwierdzeniem tożsamości autorów wcześniejszych sesji.

## 12. Rekomendacja i końcowy stan

**Nie akceptować planu do czasu poprawek dwóch Medium: S7-PLAN-AUD-R01 i S7-PLAN-AUD-R02.** Po poprawkach potrzebna jest niezależna weryfikacja zmienionych kontraktów i macierzy; nie potrzeba ponownego wyboru przyjętych D/U. S7-PLAN-AUD-R03 pozostaje nowym otwartym Low, samoistnie nieblokującym. Brak Critical/High nie oznacza potwierdzenia bezpieczeństwa przyszłej implementacji.

Końcowy zakres zmian tej sesji: wyłącznie dodanie `docs/Stage7IndependentPlanAudit20261229.md`. Ponowna kontrola potwierdziła niezmieniony HEAD i lokalny origin/master, pusty staging/brak zmian śledzonych oraz identyczne sumy pięciu materiałów wejściowych. Stan Git: pięć zastanych dokumentów i jeden nowy raport jako nieśledzone pliki:

```text
?? docs/Stage7ContractDecisions20261229.md
?? docs/Stage7IndependentPlanAudit20261229.md
?? docs/Stage7SalesInvoiceFormAnalysis.md
?? docs/Stage7SalesInvoiceFormAnalysisReview20261228.md
?? docs/Stage7SalesInvoiceFormAnalysisUpdated.md
?? docs/Stage7SalesInvoiceFormImplementationPlan.md
```

**Baseline 6507/6507 bez zmian.** Bez kodu, testów, migracji, operacji bazowych, buildów/regresji, commita i push. Pięć odziedziczonych Low otwartych; 4B-B Deferred; WPF poza zakresem. **Praca zatrzymana; oczekiwanie na decyzję właściciela.**
