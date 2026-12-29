# Etap 7 — przegląd analizy formularza faktury sprzedaży

Data: **2026-12-28**. Kod referencyjny: **`60bc44f125b059121e09c78606b840e013ef1853`**, gałąź `master`. Formalny baseline: **6507/6507**, bez zmian.

**Status: analiza do decyzji właściciela. Dokument nie stanowi zgody na implementację, szczegółowego planu wykonawczego ani odbioru etapu 7.** Zlecenie obejmuje wyłącznie przegląd, identyfikację decyzji i propozycję podziału prac. Po sporządzeniu dokumentu prace zostają zatrzymane.

## 1. Wynik przeglądu i granice dowodów

[Raport źródłowy](Stage7SalesInvoiceFormAnalysis.md) jest **aktualny względem wskazanego kodu w zasadniczych ustaleniach, lecz niekompletny jako podstawa zlecenia etapu 7**. Formularz, ręczny zapis, kalkulator i integracja produktów już istnieją. Etap 7 powinien uzupełnić te przepływy; ponowne zbudowanie całego formularza dublowałoby zaakceptowany zakres 4C–6.

Największą luką funkcjonalną jest brak pełnego źródła sprzedawcy. Pozostałe istotne uzupełnienia to bezpieczne odświeżanie stron, spójne przejścia między trybami dat i identyfikacji, zapis wpisanego nabywcy jednorazowego do kartoteki oraz walidacja i przejście do właściwego pola. Potwierdzono również statyczną niezgodność mapowania płatności „Inna”.

Raport źródłowy zapowiada w §1 osiem decyzji S7-D01–S7-D08 i odsyła do §9–§10, ale **kończy się na §8.5**. Nie zawiera zapowiedzianych kart decyzji, wariantów ani podziału na podetapy i kryteriów ich odbioru. Niniejszy przegląd uzupełnia te elementy bez edycji oryginału. Identyfikatory D01–D08 poniżej porządkują tematy wskazane w jego odwołaniach; treść wariantów jest propozycją tego przeglądu, nie odtworzoną decyzją właściciela. D09–D10 ujawniają dodatkowe granice pozostawione w C10/G10 raportu.

### 1.1. Kontrola wejścia

| Kontrola | Wynik przeglądu |
|---|---|
| HEAD i lokalny `origin/master` | Oba wskazują `60bc44f125b059121e09c78606b840e013ef1853` |
| Pliki śledzone i staging na wejściu | Brak zmian; staging pusty |
| Plik źródłowy analizy | Obecny jako **nieśledzony** `docs/Stage7SalesInvoiceFormAnalysis.md`; zachowany bez zmian, bez dodawania do stagingu |
| SHA-256 oryginału | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| Rzeczywisty zdalny `master` | Zgodność przyjęta ze stanu referencyjnego podanego przez właściciela. Próba odczytu `git ls-remote --exit-code origin refs/heads/master` w tej sesji nie powiodła się z powodu niedostępnego połączenia przez lokalne proxy; nie jest świeżym potwierdzeniem serwera |
| Metoda | Statyczny przegląd dokumentacji, kodu i wybranych asercji testowych; bez uruchamiania aplikacji, buildów, testów, baz i usług zewnętrznych |

6507/6507 to **wcześniej zaakceptowany wynik**, a nie wynik tej sesji: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4794, GUS offline 13, React 1223, standardowy Playwright 409, rzeczywiste React–API–SQL 68. Nie przeliczano baseline ani historycznych manifestów. Pierwsze 402/409 Playwright, dodatkowe 26/38 E9 i cztery testy indeksu pozostają poza baseline zgodnie z [odbiorem 6E](Stage6EAcceptance20261228.md).

Nie przeprowadzano audytu uruchomieniowego, oceny częstości usterek ani weryfikacji aktualności zewnętrznych przepisów/specyfikacji. Wnioski o brakach wynikają z odczytu instrukcji i kontraktów. Istnienie testu lub jego wcześniejsze zaliczenie nie dowodzi kompletnego przepływu UI dla wszystkich danych. Nie dodano nowych formalnych ustaleń audytowych do OpenFindings.

## 2. Źródła i zgodność z zaakceptowanymi etapami 1–6

Pierwszeństwo mają bieżące zlecenie i późniejsze decyzje właściciela, w szczególności decyzja z 2026-12-13 o wycofaniu interpretacji prawa oraz odbiór całego etapu 6 z 2026-12-28. Starsze opisy „brak formularza/kartoteki” w planie i kontekście są historyczne. Zaakceptowany etap nie oznacza implementacji wszystkich docelowych funkcji specyfikacji.

| Etap i źródło | Obowiązujący rezultat i zależność etapu 7 |
|---|---|
| 1 — [plan, §2.1](SalesInvoiceImplementationPlan.md), [kontekst](XKSEF_CONTEXT.md) | Rozdział wymagań od inwentaryzacji kodu, zachowanie historii i istniejącej architektury. Nazwa dawnego [backendowego etapu 1](SALES_INVOICE_STAGE1.md) nie oznacza ukończenia całej sprzedaży według późniejszej specyfikacji |
| 2 — [specyfikacja, §26](SalesInvoiceFunctionalSpecification.md) | 24 rozstrzygnięte decyzje: częściowy Draft, dokładne finanse, backend jako autorytet, snapshoty, stabilne GUID, niezależne prawa, kontrola wersji i idempotencja komend. Nie wymagają ponownego wyboru |
| 3 — plan, §8–§16; specyfikacja, §27 | Domena/statusy, trwały rejestr operacji, historia, pełny GET/PUT, RowVersion, tenanty i autoryzacja. Lease, kompletne wystawianie i trwały wynik wysyłki nie wynikają z obecności fundamentów. Zachować odebrane C1/OPT1 |
| 4 — plan, formalne zamknięcia 4A/4B-A/4B-C i odbiór 4C z 2026-12-12 | `sales-v4`, B2, cztery metody VAT dokumentu, niezależny Net/Gross pozycji, trzy rabaty pozycji, ręczny kurs i VAT PLN. Formularz dostarczony wcześniej w 4C. Odbiór objął późniejszy układ i powrót obu zapisów do listy. 4B-B pozostaje Deferred |
| 5 — [odbiór 2026-12-13](Stage5Acceptance20261213.md), [konfiguracja VAT](VatConfigurationStage5.md) | Techniczne słowniki, pochodzenie i snapshoty, dostępność VAT, hierarchia i preferencje w DB, opcjonalna pojedyncza podstawa zwolnienia. Bez podatkowego kwalifikowania transakcji, ostrzeżeń prawnych lub doboru VAT według dat/adresu |
| 6A — [odbiór](Stage6AAcceptance20261217.md) | Kartoteka per tenant i niezależne prawa produktów; jeden produkt może mieć jedną cenę dla danej waluty; aktywność i wersje |
| 6B — [odbiór](Stage6BAcceptance20261220.md) | Serwerowy resolver, snapshoty grupowe, jawne intencje Select/LinkCreated, niezależne utworzenie produktu i zamrożone pochodzenie kopii |
| 6C — [odbiór](Stage6CAcceptance20261222.md) | Autouzupełnienie, wybór wielu, reakcja na powtórzony ProductId, dokładne atomowe +1 oraz zamknięta poprawka S6C-AUD-R01 |
| 6D — [odbiór](Stage6DAcceptance20261226.md) | Porównanie trzech stanów, częściowy jawny Refresh, puste maski domyślne, ochrona niewybranych grup i atomowa zmiana waluty z cenami produktów |
| 6E — [odbiór całości](Stage6EAcceptance20261228.md), [rejestr etapu 6](Stage6Acceptance.md), [OpenFindings](OpenFindings.md) | 6A–6E i cały etap 6 zamknięte. Zamknięte S6E-AUD-R01, REM-O01 / S6D-REAUD-R01, E8-UI-O02. Pięć Low nadal otwartych z zaakceptowanym ryzykiem i ograniczeniami dowodów |

WPF pozostaje wycofane z rozwoju i obowiązkowej regresji. Nie proponuje się jego napraw, usuwania testów ani przenoszenia nowych kontrolek do WPF.

## 3. Ocena aktualności raportu źródłowego

| Element raportu | Ocena i potrzebne uzupełnienie |
|---|---|
| §2 — HEAD, odbiór, baseline, Low | Właściwy punkt odniesienia. Historyczne stwierdzenie o czystym katalogu dotyczy wejścia tamtej analizy; w tej sesji jej plik jest już nieśledzonym wejściem. Nie utożsamiać zgodności lokalnego refa z nowym odczytem serwera |
| §3 — wcześniejsza realizacja formularza, zmiany VAT, waluta z 6D | Aktualne. Zachować późniejsze odbiory zamiast wracać do pierwotnego szkicu etapów |
| §4–§5 — inwentaryzacja i macierz | W zasadniczej części zgodne z kodem. `Complete` jest lokalnym statusem wymaganego minimum, nie formalnym odbiorem etapu 7 ani oceną całego obszaru. Np. adres nabywcy ma kontrolki, ale nie pełną nawigację błędów; wybór serii istnieje, lecz pusta opcja ma mylącą semantykę |
| S7-G01–G04, G06–G11 | Mechanizmy potwierdzone statycznie; szczegóły w §4. Brak nowej klasy audytowej i reprodukcji uruchomieniowej |
| G05 — walidacja | Słuszny brak, ale wymaga wyraźnego rozstrzygnięcia: obecny endpoint sprawdza **ostatni zapisany** dokument po ID, bez payloadu bieżącego Draft i bez wersji w odpowiedzi. Samo podłączenie endpointu nie realizuje walidacji niezapisanych zmian |
| G08 — jednorazowy do kartoteki | Potwierdzony brak. Należy dodatkowo rozdzielić niezależny sukces kartoteki, późniejsze powiązanie faktury i niepewny wynik create kontrahenta; rejestr operacji faktury nie obejmuje automatycznie kontrahentów |
| G12 i indeks testów | Właściwe rozróżnienie mock/API/SQL. Brak dedykowanej asercji nie jest dowodem nowej usterki. Potrzebne scenariusze odbioru dla przyszłej implementacji, a nie nowe testy w tej analizie |
| §7–§8 — granice i architektura | Aktualne kierunkowo. Trwałe źródło sprzedawcy może wymagać nowego modelu/kontraktów/migracji, choć faktura już przechowuje adres. Nie można obiecać całego etapu wyłącznie jako zmiany React |
| Zapowiedziane §9–§10 | **Brak treści**: brak opcji, zalet/wad, zależności i kryteriów odbioru. Uzupełnienie w §7–§9 tego przeglądu |
| C10 — przycisk zamykania szczegółów | Rzeczywista rozbieżność opisu odbioru 4C z bieżącym komponentem i asercjami. Nie stanowi dowodu nowej regresji; wymaga potwierdzenia oczekiwanego detalu, bez cofania późniejszych odbiorów |

## 4. Wymagania wykonane, częściowe i brakujące

Oznaczenia: **wykonane** oznacza obecność przepływu w zaakceptowanym zakresie; **częściowe** — fundament działa, ale pozostaje konkretna luka; **brak** — brak wymaganej drogi użytkownika. Nie przelicza się procentu ukończenia przez liczbę pól lub wierszy tabeli.

| Obszar | Status | Dowód obecnego zachowania / pozostała praca |
|---|---|---|
| Osobna trasa, GUID, nowy i otwierany Draft | Wykonane | `App.tsx`, `SalesInvoiceForm.tsx`, `formState.ts`: ID przed zapisem, odczyt dokumentu, blokada edycji poza dozwolonym Draft, ochrona kontekstu sesji/tenanta |
| Ręczny zapis, dane po błędzie, nowsza lokalna rewizja | Wykonane minimum | `save()` i reducer zachowują nowsze dane; create utrzymuje OperationId i pierwotny payload. Oba przyciski wracają do listy przy braku nowszej rewizji, zgodnie z odbiorem 4C |
| Status/numer i znaczenie pustej serii | Częściowe — G09/G11 | Brak jawnej prezentacji stanu/nienadanego numeru. „Bez serii” wysyła null, a `PrepareAsync` zachowuje poprzednią lub wybiera default przy create. Dopasować UI do kontraktu, bez zmiany numeracji i nadawania numeru Draft |
| Daty i sześć trybów sprzedaży | Częściowe — G04 | Kontrolki istnieją. `onChange` ustawia tryb i ewentualnie SaleDate, pozostawia SalePeriod i daty linii. CommonDate → Period zachowuje wspólną datę; PerLine → inny tryb zachowuje daty pozycji. Pełny walidator zwraca `SaleDateModeConflict`. Potrzebna spójna zmiana stanu, nie rozluźnienie walidatora |
| Nazwa/NIP sprzedawcy i odczyt snapshotu | Częściowe — G01/G02 | Summary jest read-only. `TaxEntity` ma tylko Id/Nip/Name; form-options nie dostarcza adresu. `PrepareAsync` ogranicza NIP i tenant, lecz przyjmuje inne dane sprzedawcy od klienta |
| Pełne źródło adresu sprzedawcy | Brak — G01 | Walidator wymaga adresu; standardowa nowa faktura utworzona wyłącznie w tym UI nie ma drogi jego pozyskania. Dokumenty uzupełnione przez API mogą adres posiadać. Test wyświetlania wstrzykniętego adresu nie dowodzi źródła |
| Snapshoty i odświeżanie stron | Częściowe — G03 | Zwykły zapis zachowuje dane dokumentowe. Compare jest niepełny i oparty na danych z otwarcia. Refresh zastępuje cały Party, więc może usunąć adres sprzedawcy, kontakty lub inne szersze dane. Potrzebna świeżość i jawny zakres zastąpienia |
| Nabywca ręczny, aktywna kartoteka, GUS, odłączenie | Wykonane minimum | Lookup, pusty „Dodaj i wstaw”, GUS na żądanie i jednorazowy nabywca istnieją. Odłączenie usuwa link, zachowuje snapshot; lokalna zmiana nie edytuje kartoteki. Nie przywracać osobnej pełnej listy tylko dla zgodności z dawnym szkicem |
| Identyfikacja zagraniczna i przejścia gałęzi | Częściowe — G07 | Model ma kraj identyfikatora, UI pokazuje go tylko dla VAT UE. Other nie ma kontrolki kraju; zmiana rodzaju nie uzgadnia numeru/kraju. None ze starym numerem może zostać odrzucone. Kraj identyfikatora, kraj adresu i kraj opodatkowania to różne dane |
| Wpisany jednorazowy → kartoteka | Brak — G08 | `ContractorDialog` nie ma prefill z Party. Limity nazwy 512 vs 500, wymagany akronim i swobodny vs strukturalny adres wykluczają bezwarunkowe kopiowanie. Potrzebny świadomy dialog i reguła powiązania |
| Edycja AG Grid, szczegóły, Tab, duplikowanie/usunięcie | Wykonane | Stabilne GUID, raw/invalid, commit aktywnego edytora, wirtualizacja i przyjęty układ. Ręczne przestawianie pozycji nie ma kontrolki; to opcja D08, nie automatycznie brak obowiązkowego zakresu |
| Wszystkie odebrane operacje produktowe | Wykonane w zakresie 6 | Select, wiele produktów, powtórzenia/+1, CreateSource/LinkCreated, kopie/receptury, compare/Refresh i waluta. Nie zastępować ich uproszczonym kopiowaniem pól |
| VAT, kwoty i podsumowania | Wykonane w zakresie 4–6 | `sales-v4`, Exact/BigInt, cztery metody B2, rabaty pozycji i VAT PLN. Różnica sumy zaokrąglonych linii od grup w B2 jest zaakceptowana. Podsumowania nie mogą udawać końcowych dla niekompletnego dokumentu |
| Techniczne błędy wejścia i walidacja pełnego dokumentu | Częściowe — G05/G12 | raw/invalid, preview i backend istnieją. `CalculationComplete` nie oznacza kompletności stron/dat. UI Draft składa listę głównie z preview i błędów HTTP, nie z pełnej walidacji aktualnego dokumentu |
| Przejście z błędu do pola | Częściowe — G05 | GUID wskazuje właściwy wiersz, ale fokus zawsze trafia w description. Brak celów nagłówka i otwierania właściwego panelu szczegółów |
| Prosta płatność, pierwszy termin i rachunek | Wykonane minimum z luką G06 | Reszta payloadu płatności jest zachowywana. „Inna” ustawia null + opis, a walidator gotowości wymaga kodu 8 dla opisu. To punktowa zgodność istniejącego UI, nie cały etap 8 |
| Konflikt i niepewny wynik | Częściowe — G10 | Serwerowe Version/rejestr działają, dane pozostają. Komunikat 409 jest wspólny dla różnych przyczyn; brak klienta statusu operacji. PUT ma kontrolę wersji, nie to samo replay co create |
| Ochrona wyjścia | Wykonane minimum | confirm, blocker, beforeunload i aktywny edytor. Autosave/lease/trójwariantowy dialog pozostają etapem 9 |

Statyczne podstawy G01–G11: [SalesInvoiceForm.tsx](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx), funkcje `partyFromContractor`, `save`, `sellerChanged`/`buyerChanged` i kontrolki; [SalesInvoiceService.cs](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs), `FormOptionsAsync`, `PrepareAsync`, `ValidateIdentifier`; [walidator gotowości](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs), [walidator płatności](../XKsef.Domain/SalesInvoices/SalesInvoicePaymentValidator.cs), [ContractorDialog.tsx](../xKsef.Web/src/features/contractors/ContractorDialog.tsx) i [ContractorService.cs](../xKesf.Application/Contractors/ContractorService.cs). Nie są to nowe wyniki reprodukcji.

## 5. Zależności i warunki zachowania dotychczasowych kontraktów

### 5.1. Produkty, snapshoty i VAT

Obowiązują [A1–A6 i PLAN-R01–R05](Stage6ProductCatalogImplementationPlan.md), z doprecyzowaniami odebranych 6C/6D:

- Ręczny pusty wiersz ma ilość null, nowy katalogowy 1; istniejący zachowuje ilość, a null zmienia się na 1. Powtórzenie produktu wymaga przyjętej decyzji użytkownika, +1 musi być dokładne i atomowe. Nie dodawać produktowi domyślnej ilości.
- Select nadpisuje wszystkie odpowiadające pola katalogowe, również null, z ceną i Net/Gross; zachowuje rabat i datę według A5. Nazwa produktu staje się edytowalną nazwą pozycji; opis produktu nie przechodzi na fakturę. LinkCreated zachowuje lokalne dane wiersza.
- Aktualizacja katalogu i zwykły odczyt/zapis nie odświeżają faktury. Refresh jest jawny, z domyślnie pustą maską; niewybrane snapshoty/wersje pozostają. VAT i podstawa są grupą zależną. Receptury kopii nie mogą zacząć śledzić zmienianego pierwowzoru.
- Zmiana waluty zachowuje odebrany dialog i atomowość, ceny katalogowe dla nowej waluty, ręczne braki, usunięcie kursu i wartości rabatów kwotowych oraz zachowanie procentowych. Nie wprowadzać cichej konwersji.
- VAT/podstawa korzystają z technicznej hierarchii i snapshotów etapu 5, w tym odrębnych stanów dziedzicz/none/explicit. Produkt bez własnego VAT nie oznacza dowolnej pierwszej stawki. Nie wprowadzać stałych list w nowym komponencie.

[writeDraft](../xKsef.Web/src/features/salesInvoices/productSources.ts) celowo pomija odtwarzalne metadane linii; [serwerowy resolver](../xKsef.Infrastructure/Products/SalesInvoiceProductSources.cs) zachowuje lub rekonstruuje pochodzenie. Nie jest to dowód utraty snapshotu. Przy uzupełnianiu stron/nagłówka trzeba nadal przenosić konteksty i receptury źródeł oraz zachować runtime dane spoza widocznych kontrolek. Nie rekonstruować całego Draft wyłącznie z pól nowego formularza.

`sales-v4`, skale, reguły B2 i backendowa konwersja Net/Gross pozostają bez zmian. Waluty muszą należeć do istniejącego przecięcia katalogu, formatu i możliwości kalkulatora; obecny silnik obsługuje waluty dwumiejscowe. Brak kursu nie usuwa wyników handlowych ani nie upoważnia do wyliczenia VAT PLN przez proste przemnożenie zagranicznego VAT. Dodatkowe walidacje nie mogą interpretować prawa podatkowego lub sugerować stawki na podstawie kontrahenta, daty czy kraju.

### 5.2. Uprawnienia i wielodostępność

`SalesInvoices.Read` jest warunkiem operacji na fakturze; edycja wymaga dodatkowo `SalesInvoices.EditDraft` i stanu Draft. Approve/Unapprove/DeleteDraft pozostają niezależnymi prawami. `AllowedActions` służy UI, a ponowna serwerowa kontrola bieżących praw i transakcji pozostaje autorytetem. Nie nadawać użytkownikowi praw administracji seriami tylko dla wyboru serii na fakturze.

Nowy wybór/odświeżenie produktu wymaga `Products.Read`, tworzenie dodatkowo `Products.Write`; brak tego dostępu nie odbiera ręcznej pracy i zachowanych snapshotów. Obecna kartoteka kontrahentów jest chroniona sesją i tenantem; nie posiada analogicznego do produktów zestawu niezależnych praw w jej kontrolerze. Nie zakładać istnienia `Contractors.Write` ani nie przenosić go automatycznie do projektu etapu 7.

Tenant wynika z uwierzytelnionego kontekstu. Nowe odczyty źródeł, profil sprzedawcy i zapis kontrahenta muszą filtrować tenant oraz odrzucać odpowiedzi starej sesji/tenanta i starej rewizji dokumentu. [TaxEntity](../XKsef.Domain/Tenants/TaxEntity.cs) jest współdzielone: [TenantService.CreateAsync](../xKsef.Infrastructure/Tenants/TenantService.cs) ponownie używa wpisu tego samego NIP. **Administrator jednego tenanta nie uzyskuje przez to prawa edycji sprzedawcy innych tenantów.** D01 musi ustalić własność danych i prawa przed implementacją.

Snapshot stron jest dokumentowy, `SourceContractorId` nie stanowi stale aktualizowanego powiązania. Weryfikacja tenanta kontrahenta odbywa się w Application, mimo przechowania ID w JSON bez samodzielnego SQL FK. UI filtruje aktywnych; `PrepareAsync` nie egzekwuje ogólnej odmowy nieaktywnych. Nie wprowadzać blokady zwykłego zapisu historycznego snapshotu. Rozdzielić niedostępność/nieaktywność źródła od braku nabywcy.

### 5.3. Idempotencja, współbieżność i zgodność historii

| Przypadek | Co istnieje / co musi zachować etap 7 |
|---|---|
| Create faktury | InvoiceId + OperationId, trwały wynik, zamrożony payload w UI i replay serwera. 202 oznacza trwającą operację. Retry tego samego klucza nie może pobierać nowego profilu/nowych snapshotów i zmieniać pierwotnego żądania |
| PUT istniejącego Draft | Pełny agregat + Version/RowVersion, transakcyjna kontrola stanu/praw i przygotowania. Timeout nie dowodzi rollbacku; kolejny PUT może otrzymać 409 po wcześniejszym COMMIT. Nie obiecywać identycznego mechanizmu replay jak przy create |
| Nowe źródło sprzedawcy/refresh | Trzeba określić intencję i wersję odczytanego źródła. Nie egzekwować „zawsze bieżącego źródła” przez zmianę każdego zapisu: zniszczyłoby to autonomię dokumentu i stabilność retry |
| Kontrahent z faktury | Osobny zapis kartoteki. Obecny create generuje ID po stronie serwera i nie używa rejestru OperationId faktury. Nie deklarować atomowego create kontrahenta + zapis faktury ani gwarancji jednego utworzenia przy niepewnej odpowiedzi |
| Historia i hash operacji | [SalesInvoiceOperationHash](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs) rozróżnia zapisane wersje v1–v4. Nowe dane/intencje wymagają oceny kompatybilności projekcji i ewentualnej nowej wersji, bez zmiany dawnych definicji |
| Stare Draft/Approved | Zachować istniejące wartości i brak dawnego pochodzenia. GET nie dopisuje profilu, nie przelicza zatwierdzonych wyników i nie uzupełnia historii aktualnymi danymi. Stary Draft bez pełnego sprzedawcy pozostaje możliwy do odczytu i niepowiązanego zapisu, a brak gotowości jest jawny |

Istniejąca [persystencja](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs) zachowuje spójny odczyt dzieci i końcową RowVersion, ochronę nagłówka, kontrolę autoryzacji oraz atomową kolejność pozycji. Nie dzielić PUT na niezależne zapisy sekcji, nie dodawać automatycznego scalania i nie zmieniać hierarchii blokad przy zwykłym uzupełnianiu UI.

## 6. Pięć otwartych Low, odroczenia i ryzyka

### 6.1. Dług zastany — bez zmiany klasyfikacji lub zakresu

| Pozycja | Wpływ na etap 7 i warunek dalszej pracy |
|---|---|
| **S6E-AUD-R02 — Low, otwarte** | Dwa odtworzone cykle SQL poprawiono; kontrolowany 409 writera pod Shared jest uzasadniony i atomowy. Nadal brak końcowego wyniku dwóch historycznych operacji oraz końcowej kontroli czterech dokumentów/replay dużej próby E9. 36 początkowych 201 nie oznacza pełnej weryfikacji 36 dokumentów. Więcej danych/odczytów profilu może wydłużyć zapis. Osobne badanie skali i współbieżności z korelacją OS/HTTP/SQL, pełnymi kontrolami końcowymi; bez nowej naprawy, gwarancji braku deadlocków lub SLA w etapie 7 |
| **S6E-REAUD-R01 — Low, otwarte** | Pięć niewyjaśnionych opóźnień UI/teardown i dwa timeouty skorelowane ze standby/hibernacją pozostają. Zmiany formularza/grida wymagają zachowania śladów i dotychczasowych deadline w przyszłej weryfikacji. Późniejsze 409/409 i powtórzenie testu nie zamykają ustalenia. Osobne badanie powtarzalności nie zostało zlecone |
| **S6B-AUD-R03 — Low, otwarte** | Przekroczenie body daje 500 zamiast 413. Nie zmieniać limitów: create/PUT/save-and-approve 8 000 000 B, kontroler sprzedaży domyślnie 4 000 000 B m.in. dla preview/resolve/compare; limit liczby to nadal 10 000 linii. Rozbudowa payloadu wymaga uwzględnienia granic UTF-8 i zachowania danych po odmowie. Naprawa obsługi statusu tylko na osobne zlecenie |
| **OPT1-AUD-R01 — Low, otwarte** | Kontrola kształtu/markerów SQL nie jest pełnym parserem. Najpóźniej przy zmianie EF Core lub objętych zapytań ponowna analiza i negatywne próby wymagane dotychczasowym warunkiem. Sam nowy komponent nie wymaga przebudowy interceptora; zmiana zapytania w implementacji nie może ominąć tego warunku |
| **4C-REAUD-R01 — Low, otwarte** | Historyczny niepoprawny rabat globalny przy HTTP 503 może mieć lokalnie mylący kod. Kwoty i blokada gotowości pozostają. Powrót z 4B-B, bez poprawiania kalkulatora przy okazji listy błędów etapu 7 |
| **4B-B — Deferred** | Rabat globalny pozostaje bez edytora/solvera/propozycji kwoty i bez nowego terminu. Zachować historyczne żądanie i blokady. Nie jest zależnością ukończenia podstawowego formularza |

Obowiązuje [bieżący rejestr](OpenFindings.md), a nie jego starsze tabele. Nie otwiera się ponownie formalnie zamkniętych ustaleń REM/indeksu/ostatniej pozycji bez nowego dowodu regresji. Ich testy pozostają ochroną przy przyszłych zmianach.

### 6.2. Ryzyka nowego zakresu

Priorytet poniżej oznacza kolejność uwagi w przygotowaniu etapu, **nie nową formalną klasę audytową**.

| ID / rodzaj / priorytet | Ryzyko i skutek | Warunek ograniczenia / przyszły dowód |
|---|---|---|
| R7-01 biznesowe, wysoki | „Gotowe obliczenia” zostają odebrane jako gotowa faktura mimo braku sprzedawcy, danych lub przyszłych kwalifikacji | Rozdzielić Draft, kompletność kalkulacji, sprawdzenie danych i wystawienie; nie pokazywać gotowości na podstawie starych danych. D01/D06 |
| R7-02 bezpieczeństwo/architektura, wysoki | Globalna edycja TaxEntity przez jednego tenanta zmienia dane innych firm korzystających z tego NIP | Jawna własność profilu i prawo zapisu; test dwóch tenantów z tym samym TaxEntity, odmowa obcego ID i cofnięcie prawa. D01 |
| R7-03 biznesowe/integralność, wysoki | Refresh usuwa lokalny lub historyczny adres/kontakty; egzekwowanie źródła nadpisuje stare dokumenty | Świeży odczyt, porównanie i jawny zakres apply; zachowanie pól spoza źródła, brak automatycznego rebase. Zwykły zapis i anulowanie bez zmian. D03 |
| R7-04 techniczne/regresyjne, wysoki | Asynchroniczny profil/GUS/compare/validacja odpowiada po zmianie dokumentu, tenanta lub rewizji i podmienia dane | Istniejące RequestContext/AbortController plus sprawdzenie klucza dokumentu i rewizji; kontrolowany test opóźnionej odpowiedzi i zmiany praw |
| R7-05 biznesowe/techniczne, wysoki | Sprzeczne ukryte daty/identyfikatory dopuszczają zapis Draft, lecz uniemożliwiają dalszą pracę | Macierze przejść i jawny efekt usunięcia danych; bez domyślania kraju lub kwalifikacji. D05/D07 i §9 |
| R7-06 integralność, wysoki | Przebudowa obiektu formularza gubi nieedytowane płatności, Party, referencje VAT, konteksty produktów lub receptury kopii | Bezstratne round-trip całego Draft przez rzeczywiste React–API–SQL; osobne asercje danych i snapshotów, nie tylko końcowych sum |
| R7-07 techniczne/biznesowe, wysoki | Retry tworzy nową fakturę/kontrahenta albo „odświeża” payload tego samego OperationId | Zamrożenie create, odczyt trwałego wyniku tam, gdzie jest dostępny; brak automatycznego retry niepewnego create kontrahenta/PUT. D04/D10 |
| R7-08 architektoniczne, średni | Dodanie profilu prowadzi do uniwersalnego silnika snapshotów, nowego globalnego store lub zmian całego repozytorium | Ponowne użycie istniejących warstw i protokołów; nowe kontrakty wyłącznie w zatwierdzonym zakresie. Migracja źródła możliwa po decyzji, nie zakładana dla każdego pola |
| R7-09 biznesowe, średni | Zapis kontrahenta zmienia fakturę według zmodyfikowanego prefill, a faktura później nie zapisuje się | Oddzielne wyniki obu zapisów, jawne powiązanie bez podmiany bieżącego snapshotu. Bez cichego skracania nazwy lub dzielenia adresu. D04 |
| R7-10 wydajność, średni | Nowe obserwatory na całym Draft, diff 10 000 linii i pełna lista kontrahentów zwiększają koszt renderu, kalkulacji i sieci | Brak API per klawisz, kontrolowane odświeżanie/debounce, wirtualizacja i odrzucanie starych wyników. Pomiary właściwych zmienionych przepływów, bez obietnicy skali 100 000 kontrahentów |
| R7-11 regresyjne, wysoki | Nowe akcje odtwarzają utratę aktywnego inputu/fokusu, przycisku w trakcie preview lub zasłonięcie ostatniej pozycji | Zachować editorBarrier, stabilny renderer, klawiaturę, testy natywnych gestów i wirtualizacji. Błąd ma otworzyć właściwą pozycję/panel bez nadpisania wpisywanego tekstu |
| R7-12 dowodowe, średni | Zielony mock lub ponowienie maskuje brak SQL/pełnych kontroli; lokalne artefakty znikają | Rozdzielić wyniki standardowe/dodatkowe, zachować failed/trace i manifesty; nie deklarować zewnętrznego archiwum. Czysty klon nie zawiera surowych dowodów 6E |
| R7-13 zakres/biznesowe, wysoki | Uzupełnienie UI staje się wdrożeniem wystawiania lub interpretera prawa; dostępny enum myli się z gotową funkcją | Ścisła granica §10, techniczne komunikaty i brak nowych przycisków procesu wystawienia. Nie usuwać nieobsługiwanych kwalifikacji przez ustawienie „No” |

## 7. Decyzje wymagające akceptacji właściciela

Poniższe **10 kart pozostaje nierozstrzygniętych**. Rekomendacje nie są przyjętymi wymaganiami. D01–D06 wymagają wyboru przed implementacją zależnych pakietów; D07–D08 są opcjonalnymi rozszerzeniami; D09 jest potwierdzeniem rozbieżności opisu UX; D10 ustala granicę obsługi niepewnego zapisu. Brak decyzji nie upoważnia do wyboru wariantu przez upływ czasu. Zwykła organizacja komponentów, etykiety serii zgodne z obecnym kontraktem i wybór techniki mapowania błędu nie wymagają osobnych decyzji właścicielskich.

### S7-D01. Źródło sprzedawcy, własność, prawa i stare dokumenty

**Do zatwierdzenia:** gdzie utrzymywać nazwę/adres firmy używane na fakturze, kto nimi zarządza oraz jak zachować dane historyczne. NIP pozostaje związany z TaxEntity, sprzedawca na fakturze pozostaje read-only.

| Wariant źródła | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Wersjonowany profil sprzedawcy **per tenant**, NIP z TaxEntity; nazwa i adres w profilu, osobne ustawienia | Zachowuje izolację mimo wspólnego NIP; umożliwia pełny formularz bez edycji strony na fakturze; spójne źródło refresh | Nowa trwała struktura, API i prawdopodobna migracja; profil może różnić się między tenantami tego samego podmiotu |
| B. Rozszerzenie globalnego TaxEntity | Jedno źródło dla wszystkich tenantów tego NIP, mniej duplikacji danych | Wymaga odrębnego modelu zarządzania wspólnym podmiotem i zgód/uprawnień ponad tenantami; obecny Admin tenanta nie wystarcza; szersza decyzja architektoniczna |
| C. Ręczna edycja sprzedawcy na fakturze | Szybka droga uzupełnienia adresu, brak trwałego profilu | Sprzeczna z przyjętą zasadą źródłowości/read-only; wymagałaby jawnej zmiany wymagania, pozostawia brak zarządzanego źródła |

**Rekomendacja: A.** Wyraźnie zatwierdzić, że nazwa i adres są danymi fakturowania tenanta, a nie globalną zmianą TaxEntity. Pierwsze ustawienie może proponować obecną nazwę firmy, ale nie może wymyślać adresu ani przypisywać dawnym dokumentom nowego pochodzenia.

**Prawo edycji profilu — osobny wybór w D01:** A1 — dedykowane prawo w istniejącym modelu uprawnień (zaleta: rozdzielenie fakturowania i administracji, wada: nowa pozycja katalogu/panelu i macierz testów); A2 — wyłącznie administrator tenanta według uzgodnionego istniejącego mechanizmu (zaleta: mniejszy zakres, wada: brak delegowania i powiązanie obsługi danych firmy z administracją). **Rekomendacja: A1**, z domyślną możliwością zarządzania dla administratora i bez prawa edycji profilu wynikającego z samego EditDraft. Odczyt danych potrzebnych do formularza pozostaje dostępny uprawnionemu czytelnikowi faktury; aktualizacja profilu musi ponownie kontrolować bieżące prawa i wersję.

**Stare dokumenty — wybór polityki w D01:** L1 — zachowanie istniejącego snapshotu przy odczycie/niepowiązanym zapisie, jawna aktualizacja do nowego profilu (zaleta: zgodność historii, wada: okres współistnienia niepełnych danych); L2 — obowiązkowa zamiana na bieżący profil przy pierwszym zapisie (zaleta: szybsze ujednolicenie, wada: nadpisanie dawnych danych i możliwa blokada zwykłej pracy). **Rekomendacja: L1**, bez uzupełniania Approved i bez fałszywego dowodu pochodzenia. Brak pełnego profilu pozwala na częściowy Draft, ale jest jawny w walidacji gotowości. D03 określa egzekwowanie intencji źródłowej nowych zapisów.

### S7-D02. Minimalny zakres pól i punktowa zgodność płatności

**Do zatwierdzenia:** granica podstawowego formularza, zwłaszcza pól obecnych wyłącznie w API oraz G06.

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Uzupełnienie braków już widocznego przepływu: podstawowy profil sprzedawcy, daty, techniczna identyfikacja nabywcy z krajem Other, status/nienadany numer, walidacja; punktowa poprawka „Inna” → 8 w etapie 7 | Domyka podstawowe działania; mały, konkretny zakres regresji płatności; nie przenosi całego etapu 8/10 | Nie udostępnia wszystkich pól modelu; trzeba jawnie nazwać granice gotowości |
| B. A bez poprawki „Inna”, z jawnym przeniesieniem G06 do etapu 8 | Ścisła granica tematyczna płatności w etapie 8 | Utrzymuje znaną niezgodność istniejącej kontrolki i gotowości; wymaga jawnego przyjęcia tego ograniczenia etapu 7 |
| C. Rozszerzenie 7 o IssuePlace, kontakty/GLN/EORI, korespondencję i akcyzę lub wszystkie dostępne DTO | Więcej danych dostępnych od razu | Istotne zwiększenie zakresu, walidacji i testów; rozmywa granice 10 i nie rozwiązuje automatycznie reszty kwalifikacji |

**Rekomendacja: A.** Minimalny profil obejmuje nazwę, NIP oraz kraj i linie adresu. Szersze kontakty/GLN/EORI/korespondencja, akcyza i miejsce wystawienia pozostają zachowywane w payloadzie, z edytorami odłożonymi do późniejszego, osobno wskazanego zakresu (zwykle 10). Język PDF pozostaje w 11. Jeżeli właściciel wybierze pojedyncze dodatkowe pole, powinno zostać wymienione wprost; istnienie DTO nie stanowi zgody na całą sekcję. Naprawa kodu 8 nie zmienia semantyki innych płatności, rat, wpłat ani rachunków.

### S7-D03. Porównanie, świeżość i zakres refresh stron

**Do zatwierdzenia:** co użytkownik odświeża, jak widzi lokalne zmiany i co zrobić ze zmianą źródła podczas operacji.

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Świeży odczyt na żądanie i pełne zastąpienie podstawowych pól po pokazaniu różnic, bez powiązania wersji ze źródłem przy zapisie | Mniej zmian kontraktów; znacząco bezpieczniejszy od starej listy z otwarcia | Źródło może zmienić się między odczytem a zapisem; wymaga jawnej akceptacji takiej semantyki snapshotu |
| B. Świeży odczyt z wersją lub równoważnym kontraktem aktualności, diff i jawny wybór spójnych grup pól; serwer sprawdza zaakceptowaną intencję | Chroni lokalne dane i pozwala wykryć nieaktualny wybór; realizuje źródłowość sprzedawcy bez aktualizacji każdego PUT | Rozszerzenie protokołu, a dla kontrahenta ocena sposobu wersjonowania, którego obecne DTO nie udostępnia; dodatkowe scenariusze konfliktu |
| C. Automatyczna synchronizacja ze źródłem przy otwarciu lub zapisie | Najmniej działań użytkownika | Narusza przyjętą autonomię snapshotów i może usuwać lokalne dane; zmieniałaby dotychczasowe wymagania |

**Rekomendacja: B**, w ograniczeniu do stron, bez uniwersalnego silnika snapshotów. Grupy wynikają z modelu strony, nie z sześciu grup produktów. Pola nieposiadane przez dane źródło pozostają bez zmian; jawne null w polu objętym zastąpieniem jest pokazywane jako usunięcie. Brak źródła lub uprawnień nie usuwa snapshotu i nie zamienia strony na pustą. Zmiana rewizji/tenanta lub źródła unieważnia propozycję, bez cichego rebase; anulowanie nic nie zmienia. Zwykły zapis zachowuje snapshot, a serwer rozróżnia zachowanie starego od przyjęcia nowego źródła. Nie utrzymywać transakcji/blokady przez czas otwarcia dialogu.

### S7-D04. Zapis wpisanego nabywcy do kartoteki i późniejsze powiązanie

**Do zatwierdzenia:** mapowanie danych, rezultat niezależnego zapisu i zachowanie faktury po sukcesie lub niepewnym wyniku.

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Prefill w istniejącym formularzu kontrahenta, użytkownik uzupełnia akronim/adres, zapis kartoteki niezależny; opcjonalny link po znanym sukcesie bez zmiany danych faktury | Realizuje brakujący przepływ z zachowaniem autonomii; ponowne użycie istniejących walidatorów | Nie da się automatycznie odwrócić swobodnego adresu; create kontrahenta zachowuje obecne ograniczenia przy niepewnej odpowiedzi |
| B. Nowy przepływ z trwałą idempotencją tworzenia kontrahenta i stabilną tożsamością żądania, poza niezależnym zapisem faktury | Pozwala bezpiecznie uzgadniać retry po utracie odpowiedzi; silniejszy kontrakt rezultatu | Nowy kontrakt i persystencja/rejestr lub równoważne rozszerzenie kartoteki; szerszy zakres niż prefill, wymaga wyraźnego zlecenia |
| C. Automatyczne utworzenie i ponowne wstawienie danych kartoteki zamiast bieżącego Party | Prosty przebieg dla identycznych danych | Grozi obcięciem nazwy, błędnym parsingiem adresu i utratą lokalnych zmian; brak atomowości z zapisem faktury |

**Rekomendacja: A w etapie 7.** Wstępnie wypełniać tylko jednoznaczne pola, swobodny adres pozostawić jako widoczną pomoc do świadomego uzupełnienia pól strukturalnych. Bez obcinania 512 do 500 i automatycznego akronimu bez decyzji użytkownika. Nie używać obecnego „Dodaj i wstaw” jako niejawnego zastąpienia nabywcy w tym nowym przepływie. Powiązać zwrócone ID wyłącznie przy nadal właściwym kontekście i rewizji; zmiana faktury podczas dialogu pozostawia zapis kartoteki, z możliwością późniejszego wyboru/linku. Błąd faktury nie cofa zapisanego kontrahenta. Przy nieznanym wyniku brak automatycznego ponowienia i brak deklaracji, że nic się nie zapisało; użytkownik sprawdza kartotekę. Jeżeli wymagana jest gwarancja bezpiecznego retry create kontrahenta, konieczny wybór B i osobne włączenie jego kosztu do zakresu.

### S7-D05. Przełączanie dat sprzedaży

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Przy zmianie trybu usunąć dane przeciwstawnych gałęzi w jednej zmianie Draft; pokazać skutek przed utratą niepustych danych | Payload od razu spójny; łatwe odtworzenie i testowanie, brak ukrytych dat | Użytkownik może musieć wpisać daty ponownie po powrocie do trybu |
| B. Pamiętać nieaktywne wartości tylko w sesyjnym stanie UI, a do Draft i API przekazywać wyłącznie aktywną gałąź | Wygodny powrót między trybami bez sprzecznego payloadu | Dodatkowy stan, reguły dirty/reset/load/kopii/usunięcia linii; pamięć nie przetrwa ponownego otwarcia |
| C. Zachować obecne sprzeczne wartości i tylko pokazywać błąd | Mały koszt zmiany | Użytkownik nie może poprawić ukrytych pól; nie domyka G04 |

**Rekomendacja: A.** Nie wymagać potwierdzenia przy samych pustych polach; poinformować o usunięciu rzeczywistych danych. SameAsIssueDate synchronizuje z datą wystawienia; CommonDate nie przenosi okresu/dat linii; Period i PerLine nie zachowują wspólnej daty; NotDetermined/Unknown nie zachowują przeciwstawnych dat. Pusty Draft nadal może być niekompletny. Reguła dotyczy jawnego przełączenia, nie automatycznego czyszczenia starego dokumentu przy GET. Nie dopisywać przeliczeń terminów/kursów z etapu 8 ani reguł podatkowych.

### S7-D06. Walidacja i znaczenie gotowości w etapie 7

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Lokalna walidacja pól/preview + jawne sprawdzenie ostatniej zapisanej wersji przez istniejący validate-issuance | Mała zmiana API, używa gotowej walidacji | Nowy i zmieniony Draft pozostają bez pełnej walidacji serwerowej; wynik trzeba oznaczyć jako dotyczący zapisu, po zmianach nieaktualny. Sam brak zmian lokalnych nie wyklucza zapisu innej sesji |
| B. Uzupełnić niezapisującą walidację bieżącego payloadu Draft, wspólnymi regułami backendu, obok lokalnego feedbacku | Może objąć nową i niezapisaną fakturę bez wymuszania zapisu; jednoznaczny związek wyniku z rewizją; domyka podstawowy brak G05 | Wymaga jawnego rozszerzenia API, kontroli kontekstu/wersji, kosztu i zakresu walidacji źródeł. Nie wystarczy wywołać istniejącego endpointu po ID |
| C. Włączyć wszystkie edytory kwalifikacji, zatwierdzenie i proces Wystaw do etapu 7 | Szybszy dostęp do szerszego obiegu | Znaczne przesunięcie etapów 10–15, brak generatora i kompletnego procesu; nie wynika z zlecenia |

**Rekomendacja: B**, bez zapisywania lub zatwierdzania w celu sprawdzenia danych. Lokalne błędy techniczne na bieżąco; pełniejsze sprawdzenie na jawne żądanie lub w kontrolowanym cyklu po zmianach, bez API per klawisz. Wynik wiązać z konkretnym kluczem dokumentu i rewizją; stare odpowiedzi odrzucać. A może być świadomie przyjętym zawężeniem pierwszego pakietu, ale nie dowodem pełnej walidacji niezapisanego formularza.

Przy obu wariantach: oddzielić błędy techniczne od braków dopuszczalnego Draft i od informacji o sekcjach późniejszych etapów. Brak przyszłych kwalifikacji ma pozostać jawny, bez automatycznego „No”, potwierdzania podatków i bez zmiany reguł walidatora dla uzyskania zielonego wyniku. Nie nazywać wyniku „faktura wystawiona” ani gwarancją poprawności podatkowej. Brak pola w zakresie 7 może nie mieć edytowalnego celu; wtedy wskazać sekcję/przyczynę, zamiast kierować zawsze do nazwy pozycji. Sposób akceptacji przyszłych ostrzeżeń nie jest nowym procesem etapu 7.

### S7-D07. Kilka identyfikatorów w kartotece — opcjonalny wybór

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Zachować priorytet NIP → VAT UE → Other → None; poprawić ręczne przejścia i kraj Other | Mały zakres i zachowanie obecnego zachowania | Użytkownik sam zmienia identyfikator, jeśli chce inny zapisany w kartotece |
| B. Przy wyborze kontrahenta z wieloma identyfikatorami dać jawny wybór spośród jego danych | Mniej ręcznego przepisywania, jednoznaczna decyzja użytkownika | Dodatkowa interakcja i testy snapshotów/refresh; nie może sugerować właściwej stawki VAT |

**Rekomendacja: A dla minimum 7**, B jako wyraźnie zamówione rozszerzenie. Niezależnie od wyboru naprawa G07 jest podstawowym zakresem: zmiana rodzaju uzgadnia numer/kraj, None nie wysyła starego numeru, a kraj Other jest dostępny. Automatyczne wyprowadzanie kraju identyfikatora lub opodatkowania z adresu jest wykluczone. Zmiana gałęzi nie może po cichu usuwać wpisanych danych bez czytelnego skutku.

### S7-D08. Ręczne przestawianie pozycji — opcjonalne

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Odłożyć bez ustalania terminu; zachować aktualną kolejność i backendowy zapis Ordinal | Brak rozszerzenia odebranego grida, mniejsze ryzyko regresji fokusu i źródeł | Użytkownik nie może wygodnie zmienić kolejności w UI |
| B. Dodać ograniczone operacje góra/dół z klawiaturą | Przewidywalna zmiana kolejności, możliwa bez nowej zależności | Nowe zachowanie UI i macierz: GUID, otwarte panele, kopie, źródła, ordinale, save/reopen/SQL |
| C. Drag-and-drop w wirtualizowanej tabeli | Wygodny gest dla części użytkowników | Większy koszt dostępności, autoscroll, wirtualizacji i gestów; dodatkowe ryzyko regresji |

**Rekomendacja: A.** Jeśli właściciel uzna funkcję za potrzebną teraz — B, bez sortowania i filtrowania pozycji, z zachowaniem GUID. Sama obecność Ordinal nie tworzy obowiązku C.

### S7-D09. Potwierdzenie detalu zamykania szczegółów

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. Potwierdzić bieżący dodatkowy przycisk wewnątrz panelu obok działania ikony w operacjach | Zachowuje obecny kod i testowane ścieżki klawiatury/fokusu | Późniejszy opis UX musi jawnie wyjaśnić różnicę wobec tekstu odbioru 4C |
| B. Przywrócić wyłącznie ikonę w operacjach, jak zapisano w odbiorze 4C | Zgodność z tamtym opisem i mniej kontrolek | Zmiana bieżącego, później testowanego UI; wymaga nowego zlecenia i sprawdzenia dostępności/fokusu |

**Rekomendacja: A.** To potwierdzenie rozbieżności opisowej przed przyszłym odbiorem UI, nie unieważnienie 4C/6 ani powód do przebudowy paneli. Bez nowej decyzji analiza nie zmienia żadnego z wariantów w kodzie.

### S7-D10. Granica obsługi konfliktu i niepewnego zapisu

| Wariant | Zalety | Wady / konsekwencje |
|---|---|---|
| A. W 7 doprecyzować komunikaty/kody i bezpieczne ponowienie create tym samym żądaniem; zachować lokalne dane i możliwość świadomego odczytu aktualnej wersji. PUT o nieznanym wyniku bez automatycznego ponowienia/scalania | Ograniczony zakres, zachowanie obecnych gwarancji; nie dubluje lease/merge z etapu 9 | Ręczne porównanie i uzgodnienie części niepewnych wyników; trzeba to wyjaśnić użytkownikowi |
| B. Dodać mały interfejs uzgodnienia: status istniejącego OperationId create oraz odczyt/porównanie aktualnego Draft przy niepewnym PUT | Czytelniejszy wynik bez tworzenia nowej faktury; wykorzystuje istniejące endpointy tam, gdzie są | Nowy stan UI i scenariusze 202/403/404/409/zmiany rewizji. Odczyt podobnych danych po PUT nie dowodzi sam w sobie autorstwa wcześniejszego COMMIT |
| C. Pełne automatyczne scalanie, lease i retry zapisów | Szerszy komfort równoległej pracy | Otwiera etap 9 i nowe reguły konfliktów; ryzyko utraty intencji, nie wynika z uzupełnienia komunikatu |

**Rekomendacja: A w etapie 7**; B tylko po jawnym dopisaniu do jego zakresu. Rozróżniać co najmniej konflikt wersji dokumentu, źródła i OperationId oraz stan trwania/nieznanego wyniku. Nie zamieniać niepewnego create na nowy OperationId, nie kasować pamiętanego payloadu i nie pokazywać rollbacku bez dowodu. Nie utożsamiać wszystkich 409 z S6E-AUD-R02. C pozostaje poza 7.

## 8. Proponowany podział etapu 7

To **propozycja zależności i rezultatów do zaakceptowania**, nie rozpoczęcie pakietów ani szczegółowy plan kodowania. Kolejność nie oznacza zlecenia następnego pakietu. Warianty opcjonalne wymagają dopisania do zakresu i kryteriów; nie są ukryte w oszacowaniu obowiązkowego minimum.

| Podetap | Zakres i zależności | Kryterium odbioru rezultatu |
|---|---|---|
| **7.0 — uzgodnienie zakresu i kontraktów** | Decyzje D01–D06 i D10 przed zależnymi pracami; jawne odłożenie/włączenie D07/D08; wskazanie oczekiwanego UX D09. Uszczegółowienie API profilu/refresh/walidacji i wpływu na stare dane | Zapisane wybory, zamknięta lista pól i intencji, macierz praw i kompatybilności, kryteria pakietów; brak nierozstrzygniętego wyboru biznesowego ukrytego jako „szczegół implementacyjny”. Brak obietnicy, że nowe źródło nie wymaga migracji |
| **7A — źródło sprzedawcy** | D01/D02; istniejące tenanty i autoryzacja etapów 3/5. Profil, ustawienia, wersja, odczyt dla nowego Draft i serwerowa obsługa zachowania/stworzenia snapshotu | Nowy Draft otrzymuje nazwę/NIP/adres z zatwierdzonego źródła; bez bezpośredniej edycji sprzedawcy na fakturze. Dwa tenanty z tym samym TaxEntity nie zmieniają swoich profili. Utrata prawa/konflikt wersji daje atomową odmowę. Brak profilu jest jawnym brakiem, nie wymyślonym adresem. Stare Draft/Approved i replay pozostają zgodne. Jeśli migracja potrzebna — osobno zweryfikowane świeże/istniejące syntetyczne dane i procedura aktualizacji, bez operacji bazy roboczej |
| **7B — strony i kartoteka kontrahentów** | 7A oraz D03/D04 i ewentualne D07. Świeże porównanie/refresh, dostępność źródła, zapis istniejącego nabywcy jednorazowego z prefill i linkowaniem | Refresh pokazuje i stosuje dokładnie zaakceptowany zakres; niewybrane i nieposiadane przez źródło dane pozostają. Brak/zmiana źródła, rewizji lub praw zachowuje Draft. Anulowanie nie zmienia danych. Create kontrahenta ma oddzielny, jednoznacznie opisany wynik, bez zastąpienia nabywcy lokalnego. Powiązanie/odłączenie i niezależność kartoteki wykazane w save/GET/SQL |
| **7C — spójność podstawowego wejścia** | 7.0, D02/D05; niezależne od dostarczenia profilu w 7A. Daty, identyfikatory i kraj Other, „Inna” jeśli wybrana w D02, semantyka serii i techniczne limity pól | Wszystkie przejścia trybów dat i identyfikatorów mają spójny wynik bez ukrytych sprzecznych pól. Dane usuwane świadomie, bez czyszczenia historii przy odczycie. Zapisany/odczytany payload odpowiada UI. „Inna” z opisem nie wywołuje PaymentMethodConflict z powodu błędnego mapowania. Pusta seria nie obiecuje czyszczenia, którego serwer nie realizuje. Błędne biznesowo, lecz technicznie dopuszczalne Draft nadal zapisują się |
| **7D — walidacja i nawigacja do problemów** | Zintegrowane 7A–7C, D06. Wariant walidacji zapisanej/bieżącej rewizji, czytelne kody/poziomy i cele pól | Wynik dotyczy wskazanej rewizji i nie zmienia danych/SQL/stanu. Nie zastępuje walidacji kalkulatorem. Stary wynik nie może oznaczyć nowego Draft jako gotowego. Nawigacja obejmuje nagłówek, strony, komórkę i otwierane szczegóły po GUID, także po wirtualizacji; nieznana ścieżka ma bezpieczny opis. Brak czerwieni wszystkich nietkniętych pól na starcie; brak API per klawisz. Przyszłe braki są jawne i nie blokują technicznie dozwolonego zapisu Draft |
| **7E — czytelność stanu i zapisu** | 7C/7D, D09/D10. Status/nienadany numer, teksty, komunikaty odmów i niepewnych wyników; przyjęty detal szczegółów | Draft nie ma fikcyjnego numeru; status nie udaje wystawienia. Znany i nieznany wynik są rozróżniane, lokalne dane nie giną. Create ponawia ten sam payload/OperationId; spóźniony sukces nie nadpisuje nowszej rewizji. PUT nie otrzymuje fikcyjnej gwarancji replay. Zachowane oba powroty do listy, aktywny edytor, filtr listy i ochrona wyjścia |
| **7F — weryfikacja przekrojowa, audyt i odbiór** | Wszystkie zlecone pakiety i wybrane opcje; kryteria §9. Odrębne wykonanie weryfikacji, niezależny audyt/ewentualny reaudyt, decyzja właściciela | Dowody rzeczywistego UI–API–SQL i kompletna obowiązująca regresja, bez ukrywania wcześniejszych niepowodzeń; rozliczenie nowych i zachowanych testów, pięciu Low/Deferred i ograniczeń. Formalny odbiór i ewentualna zmiana baseline wyłącznie osobną decyzją właściciela, nie samym wynikiem wykonawcy |

Zależności: **7.0 → 7A → 7B; 7.0 → 7C; 7A + 7B + 7C → 7D → 7E → 7F**. Część prezentacji 7E można przygotować po 7.0, ale jej odbiór wymaga sprawdzenia zapisu i walidacji całego zintegrowanego formularza. Opcjonalne przestawianie pozycji lub szersze uzgodnienie wyników muszą przejść własne kryteria przed 7F. Nie zaleca się dat ani estymat przed wyborem wariantów D01/D03/D06, ponieważ mogą zmienić zakres kontraktów i persystencji.

## 9. Przyszła weryfikacja i wspólne kryteria odbioru

Poniższych prób **nie wykonano ani nie zaimplementowano w tej analizie**. Stanowią proponowane dowody przyszłego, osobno zleconego wykonania.

| Kryterium | Wymagany dowód dla wybranego zakresu |
|---|---|
| K7-01 — nowa podstawowa faktura PLN i częściowy Draft | Rzeczywisty React → API → SQL → ponowne otwarcie. Pełne źródło sprzedawcy, nabywca ręczny/kartotekowy/GUS w kontrolowanym środowisku, wybrana seria, linie i wyniki. Osobno brak nazwy/nabywcy/kwoty/adresu: zapis dopuszczalny zgodnie z kontraktem, brak fałszywej gotowości. Dalsza gotowość może wymagać danych etapu 10; fixture ich nie zastępuje domyślną decyzją aplikacji |
| K7-02 — sprzedawca i izolacja | Dwa tenanty współdzielące TaxEntity oraz obcy tenant; create/edit/read profilu, odmowa praw i ich cofnięcie podczas zapisu. Brak zmiany drugiego profilu i cudzych dokumentów. Próba podstawienia danych spoza zaakceptowanej intencji źródłowej odrzucona bez skutków, bez blokowania niezmienionego starego snapshotu |
| K7-03 — pełny round-trip i refresh stron | Nabywca ze zmianą lokalną oraz dokument z szerszymi Party (kontakty, korespondencja, GLN/EORI i pola kwalifikacji), płatnościami/uczestnikami. Zwykła zmiana nagłówka i save/GET/SQL zachowują dane. Refresh osobno: brak zmian, wybrane zmiany, null, brak/nieaktywność źródła, anulowanie, źródło zmienione w trakcie, stara odpowiedź i utrata praw; kontrola wartości i metadanych, nie tylko sum |
| K7-04 — daty i identyfikacja | Macierz sześciu trybów dat, wszystkie 36 przejść (w tym pozostanie w trybie), z pustymi i niepustymi gałęziami, datami linii i zmianą daty wystawienia. Macierz czterech rodzajów identyfikatora UI, wszystkie 16 przejść, numer/kraj/pustka, None i zagraniczny Other. Kontrola reducer/payload/save/GET oraz gotowości, nie tylko widoczności kontrolek. Wariant pamięci UI, jeśli wybrany, wymaga dodatkowo reset/load/copy/remove |
| K7-05 — kontrahent z jednorazowego | Prefill, ręczna korekta nazwy 500/512 i akronimu, swobodny adres, anulowanie, odmowa i niepewny wynik. Niezależny sukces kartoteki przy niezapisanej/usuniętej lub zmienionej fakturze; brak niejawnego zastąpienia Party i brak automatycznych duplikatów przez retry. Jeśli wybrano D04-B, także restart/replay/inny payload tego samego klucza |
| K7-06 — walidacja bez mutacji | Gdy D06-B: nowy i zmieniony Draft bez zapisu, wynik powiązany z rewizją, zero nowych zapisów/zmian Version lub stanu. Gdy D06-A: jednoznaczna etykieta zapisanej wersji i nieaktualność po zmianie; brak deklaracji walidacji bieżącego payloadu. Testy backendu korzystają ze wspólnych reguł. Błędy nazw, krajów, dat, ceny i szczegółów prowadzą do właściwych celów po GUID; nieznane pole nie powoduje błędu UI |
| K7-07 — zgodność finansów i produktów | Zamrożone wektory i jawne przykłady czterech metod B2, Net/Gross, precyzja/null/zero, trzy rabaty pozycji i VAT PLN. Przekroje Select/LinkCreated/Refresh/kopia/receptura/powtórzony ProductId/+1/zmiana waluty z niepowiązaną edycją nagłówka/stron i zapisem. Nie zmieniono `sales-v4`, snapshotów niewybranych grup ani odłożonych reguł globalnych |
| K7-08 — uprawnienia, konflikt i retry | UI/API/SQL: Read bez EditDraft, EditDraft bez administrowania seriami, brak Products.Read/Write, cofnięcie członkostwa/praw, CSRF, obce ID i nieaktualny tenant. Create: utracona odpowiedź, 202, replay, zmiana profilu po pierwszym żądaniu, inny payload tego samego OperationId, późna odpowiedź przy nowszej rewizji. PUT: stale Version i nieznany wynik bez nadpisania nowszego dokumentu; osobno 409 źródła i operacji. Kontrola braku skutków SQL przy odmowie |
| K7-09 — stara historia i protokół | Stare Draft bez nowego profilu/pochodzenia, Approved i archiwalne snapshoty czytane bez uzupełniania/przeliczania. Replay według zapisanych wersji projekcji/hashu. Jeśli nowe trwałe dane — nowe migracje i test upgrade na własnej syntetycznej bazie, bez zmieniania istniejących migracji lub wdrożenia na bazę roboczą w ramach samego odbioru kodu |
| K7-10 — ergonomia i koszt | Klawiatura/Tab/Shift+Tab/Enter/Spacja, commit aktywnego inputu, natywne akcje podczas preview, fokus po błędzie, mały viewport i ostatnia pozycja; wybrane dokumenty do limitu 10 000 linii z wirtualizacją i Workerem. Pomiar zmienionych operacji z jawnym środowiskiem i wielkością body UTF-8. Limit liczby linii nie stanowi gwarancji payloadu dla dowolnych tekstów. Brak zmiany timeoutów dla zielonego wyniku |
| K7-11 — pełna regresja i niezależny odbiór | Dopiero w przyszłej sesji wykonawczej: pełne rozłączne zestawy .NET bez dokładnego namespace WPF, GUS offline, React, jeden pełny standard Playwright z retries=0 oraz rzeczywiste React–API–SQL. Wykazać zachowanie zakresu 6507 i oddzielnie przyrost; nie sumować ponowień i przypadków dodatkowych do baseline. Nowe failures/timeouty zachować i ocenić, nie uznać automatycznie za stare Low. Niezależny audyt oraz formalna decyzja po zakończeniu wykonania |
| K7-12 — dossier i dług | Macierz wymaganie → kod → konkretna asercja → wynik/dowód, manifest źródeł i wyników, ograniczenia i historia nieudanych prób. Każde z pięciu Low nadal otwarte, chyba że osobno zlecono i formalnie odebrano naprawę; 4B-B Deferred. Sposób trwałego przechowania nowych dowodów opisany zgodnie z rzeczywistym wykonaniem, bez deklarowania niewykonanej zewnętrznej kopii |

### 9.1. Co rzeczywiście potwierdzają przejrzane testy

- [buyer.test.ts](../xKsef.Web/src/features/salesInvoices/buyer.test.ts) sprawdza odłączenie samego linku i zachowanie danych; [SellerSummary.test.ts](../xKsef.Web/src/features/salesInvoices/SellerSummary.test.ts) wyświetlenie gotowego snapshotu i niewymyślanie adresu. Nie dowodzą kompletnego źródła sprzedawcy.
- [SalesInvoice4CTests.cs](../xKsef.Tests/Integration/SalesInvoice4CTests.cs), `Stage4CFirstSavePreservesLocalBuyerSnapshotAndCatalog`, tworzy kontrahenta, zapisuje inną lokalną nazwę/adres na fakturze i sprawdza niezmienioną nazwę w kartotece. To dowód autonomii snapshotu, nie bezpiecznego refresh wszystkich pól.
- [SalesInvoiceIssuanceValidationTests.cs](../xKsef.Tests/Integration/SalesInvoiceIssuanceValidationTests.cs), `IssuanceValidationReadsLatestPersistedDraftAndNeverChangesIt`, porównuje GET przed/po i sprawdza zmienioną zapisaną fakturę. To potwierdza odczyt zapisanych danych, nie walidację niezapisanego formularza. Dodatkowy test sprawdza m.in. `AddressRequired`/`PartyRequired` dla niepełnego zapisu.
- [sales-form.spec.ts](../xKsef.Web/tests/e2e/sales-form.spec.ts) kontroluje API przez routing Playwright. Sprawdzono asercje zachowania oryginalnego create po utracie odpowiedzi, nowszej edycji, konfliktu i powrotu do listy oraz bieżącego przycisku zamykania szczegółów. Browser działa rzeczywiście, ale te asercje nie są dowodem persystencji SQL.
- [SalesInvoicePaymentTests.cs](../xKsef.Tests/Integration/SalesInvoicePaymentTests.cs) i walidator płatności obejmują kontrakt backendowy; poprawny kod 8 w danych testowych nie dowodzi mapowania kontrolki „Inna” w React.

Kod zależności sprawdzono również w [formState.ts](../xKsef.Web/src/features/salesInvoices/formState.ts), [useCalculation.ts](../xKsef.Web/src/features/salesInvoices/useCalculation.ts), [SalesApiClient.ts](../xKsef.Web/src/features/salesInvoices/SalesApiClient.ts), [kontraktach sprzedaży](../xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs), [kontrolerze sprzedaży](../xKsef.Api/Controllers/SalesInvoicesController.cs), [VatSettingsService](../xKsef.Infrastructure/ReferenceData/VatSettingsService.cs) i [salesDraftRows.ts](../xKsef.Web/src/modules/invoices/salesDraftRows.ts). Wspólna lista sprzedaży ładuje własne Draft, nie cały obieg Approved/Issued; dodanie procesu zatwierdzenia wymagałoby także zapewnienia odnalezienia dokumentów, poza minimum 7.

## 10. Granice względem późniejszych etapów

| Zakres | Pozostaje poza proponowanym minimum 7 |
|---|---|
| **8** | Cache/dostawcy NBP/ECB, kursy pozycji/krzyżowe, druga waluta, pełna kartoteka bankowa/IBAN, raty, wpłaty/saldo i domyślne warunki kontrahenta. Już odebrana zmiana waluty z cenami pozostaje w 6D; punktowe G06 tylko według D02 |
| **9** | Autosave, lease, pełny dialog wyjścia, ogólne preferencje w DB, kopiowanie całej faktury i pełny UI usuwania. Preferencje VAT w DB i kopie pozycji już istnieją; nie należy ich zlecać ponownie |
| **10** | Dodatkowe podmioty/role, adnotacje i kwalifikacje, transport, dokumenty powiązane, dodatkowe opisy/notatki, pliki, obciążenia/odliczenia i szersze edytory danych stron. Zachować obecne dane, nie domyślać ich treści |
| **11** | XML FA(3), walidacja XSD i PDF własnej sprzedaży, w tym język PDF. Walidacja znaków XML lub podgląd importowanej faktury nie stanowią tego generatora |
| **12–15** | Wystawienie poza KSeF/online, trwały wynik wysyłki, UPO, kolejka, automatyzacja, offline i naprawy techniczne. Brak nowego przycisku Wystaw lub osobnego Approve w 7; zachować przyjęty docelowy obieg |
| **16–17** | Algorytmy i procesy marży, korekt, zaliczek i rozliczeniowych. Obecność enumów/modeli nie jest zgodą na odblokowanie funkcji |
| **4B-B, WPF, otwarte Low** | Statusy i warunki wznowienia z §6 pozostają bez zmian. Nie stanowią ukrytego pakietu „domknięcia” etapu 7 |

Przynależność do późniejszego etapu nie przywraca historycznych zapisów o silniku interpretacji prawa. W całym projekcie użytkownik wybiera VAT i odpowiada za decyzje podatkowe; pozostają wymagania techniczne, obsługiwany format, rzeczywiste możliwości funkcji i autoryzacja.

## 11. Rezultat tej sesji i punkt zatrzymania

Utworzono wyłącznie **`docs/Stage7SalesInvoiceFormAnalysisReview20261228.md`**. Oryginał analizy zachowano bez zmian. Nie zmieniano kodu aplikacji, testów, schematu, migracji, zależności, dokumentów odbiorowych ani OpenFindings. Nie uruchamiano regresji, aplikacji, operacji bazowych ani live KSeF/GUS. Nie wykonano commita/push ani zmian stagingu.

Kontrola dokumentacyjna: odsyłacze do lokalnych plików, składnia tabel i zbiór D01–D10; porównanie SHA-256 oryginału, niezmienności HEAD i braku różnic śledzonych/stagingu. Kontrola whitespace nowego pliku wykonywana osobno, ponieważ nieśledzonego pliku nie obejmuje zwykły `git diff --check`. To kontrole dokumentacji, nie zaliczenia testów aplikacji ani zmiana formalnego baseline **6507/6507**.

**Punkt zatrzymania: przekazanie przeglądu i listy D01–D10 właścicielowi. Oczekiwanie na dalsze polecenie; bez implementacji, przygotowywania migracji, napraw Low lub rozpoczynania późniejszych etapów.**
