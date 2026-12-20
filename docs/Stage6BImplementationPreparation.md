> **Formalny odbiór 6B — decyzja właściciela 2026-12-20:** pakiet B1–B6 i dziewięć kryteriów zakończenia zaakceptowane; **6B formalnie zamknięty**, S6B-AUD-R01/R02 formalnie zamknięte po pozytywnym ponownym audycie, 0 nowych ustaleń. Nowy formalny baseline **6139/6139** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22), **+145 do 5994/5994**; dodatkowe **27/27** scenariuszy audytowych poza baseline. Pierwotna implementacja i pierwszy audyt 6106/6106; poprawki i reaudyt 6139/6139. Manifest poprawek 11227/11227, reaudytu 3411/3411 zgodne przed odbiorem; kod bez zmian po audycie. **S6B-AUD-R03 pozostaje otwarte Low, nieblokujące, poza zakresem 6B (500/413), bez naprawy.** 6A pozostaje zamknięte, cały etap 6 nieodebrany. **Punkt wznowienia: 6C, nierozpoczęty; oczekiwanie na osobne zlecenie, bez analizy/przygotowania/implementacji 6C–6E.** A1–A6, PLAN-R01–R05 i rzeczywiste ograniczenia audytów zachowane; WPF poza rozwojem i obowiązkową regresją. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. Odbiór bez ponawiania regresji/audytu i bez operacji bazy roboczej; jeden końcowy commit i zwykły push jawnie zlecone przez właściciela. [Rejestr odbioru i ograniczenia](Stage6BAcceptance20261220.md). Wcześniejsze statusy poniżej są historią, zastąpioną tą decyzją.

# 6B — uzupełniający plan wykonawczy po odbiorze 6A

Data: **2026-12-18**. Status: **przygotowanie zakończone; implementacja 6B nierozpoczęta, oczekuje na decyzję właściciela**. Dokument uszczegóławia wyłącznie 6B zaakceptowanego planu etapu 6. Nie zastępuje analizy całego etapu, nie jest raportem implementacji, audytem ani formalnym odbiorem.

## 1. Zweryfikowany punkt wejścia i podstawa

Odczyt lokalnego Git potwierdził:

| Kontrola | Wynik |
|---|---|
| Gałąź | `master` |
| HEAD | `3deff56b2ea3a1e7fb85e098b6ffd9d49555df35` |
| Lokalna referencja `origin/master` | Ten sam commit |
| `git status --short` na wejściu | Brak wpisów; katalog roboczy i staging czyste |
| Pliki migracji w repozytorium | **24** migracje, ostatnia `20261215190830_AddTenantProductCatalog` |

Nie wykonywano fetch ani odczytu serwera origin; zgodność dotyczy lokalnej referencji zdalnej. Liczba migracji wynika z plików, nie z otwarcia bazy roboczej. Wdrożenie 6A do bazy roboczej nie wynika z odbioru i pozostaje osobnym zadaniem.

Przeczytano [AGENTS.md](../AGENTS.md), [kontekst projektu](XKSEF_CONTEXT.md), [zaakceptowaną analizę](Stage6ProductCatalogAnalysis.md), [zaakceptowany plan](Stage6ProductCatalogImplementationPlan.md), w szczególności §7–8, §11–13 i PLAN-R01–R05, oraz [rejestr odbioru 6A](Stage6AAcceptance20261217.md). Dodatkowy kontekst dostarczają [poprawki audytu](Stage6AAuditFixes20261217.md), [poprawki reaudytu](Stage6AReauditFixes20261217.md) i [końcowa niezależna weryfikacja](Stage6AFinalIndependentReview20261217.md). Starsze wzmianki o nieodebranym 6A i baseline 5760 są historią.

Obowiązuje formalny baseline **5994/5994**: .NET bez WPF **4650**, GUS offline **13**, React **983**, standardowy Playwright **331**, rzeczywiste React–API–SQL **17**. To wynik formalnego odbioru 6A z 2026-12-17, a nie pomiar tej sesji. Wszystkie ustalenia 6A pozostają zamknięte. Dodatkowych 1128 niezależnych wykonań nie dolicza się ponownie. Etap 6 jako całość nieodebrany; 6B–6E nierozpoczęte.

## 2. Aktualność planu wobec kodu po 6A

**Zakres i reguły zaakceptowanego 6B pozostają aktualne.** Potrzebne są poniższe doprecyzowania techniczne, bez ponownego podejmowania A1–A6.

| Rzeczywisty kod | Wniosek wykonawczy dla 6B |
|---|---|
| `XKsef.Domain/Products/Product.cs`, `ProductConfiguration.cs`: Product, ProductPrice, źródła VAT/podstawy w ProductData, RowVersion korzenia, fingerprint tworzenia; część danych produktu przechowywana jako JSON | Użyć istniejącego agregatu i jego rzeczywistych referencji. Nie tworzyć drugiego katalogu, tabel wersji produktu ani pełnego cennika w pozycji |
| `TenantPermissionPolicy.cs`: osobna gałąź produktów już istnieje; Write/status zależą od Products.Read, katalog nie zależy od praw faktury | Nie implementować ponownie historycznie planowanego wyjątku. Dołożyć warunki operacji kontekstowych, zachowując obecną politykę |
| `ProductRepository.cs`, `ProductWriteGuard.cs`: chroniona autoryzacja, X per produkt dla mutacji; S dla odczytu całego agregatu; cena zmienia wersję korzenia; zakaz usuwania i zmiany tożsamości/fingerprintu | Resolver używa tego samego zasobu blokady. Nie wywołuje publicznego GetAsync produktu w transakcji faktury, bo ten rozpoczyna własną transakcję |
| `ProductWriteGuard.LockReadAsync`: batch maksymalnie **100** ID, sortowanie przez OrderIds, OPENJSON i S do końca transakcji | Paczka resolve do 200 żądań korzysta z kolejnych porcji do 100 ID, po uprzednim globalnym uporządkowaniu i deduplikacji. Nie zwiększać limitu guardu bez potrzeby |
| `ProductDto` nie zwraca wewnętrznych VatReference/ExemptionReference/CurrencyReference, choć encje je posiadają | Kanoniczne źródło budować z encji w infrastrukturze; publiczne DTO katalogu nie jest nośnikiem dowodu pochodzenia |
| `VatSettingsService.cs`: Lock ustawień → SqlReferenceCatalog.ReadAsync → odczyt preferencji; Resolve/VerifyWrite obsługują historię etapu 5, ale nie produkt | Rozszerzyć wspólną ścieżkę resolvera o produkt i pełne preconditions; nie mnożyć resolverów VAT w API/React |
| `SalesInvoiceService.cs`: Resolve przed persystencją, VerifyWrite we wspólnym callbacku autoryzacyjnym repozytorium | Rozdzielić callback praw i weryfikację źródeł. Szczegóły kolejności w §8; samo dopisanie odczytu produktu do obecnego callbacku jest niewystarczające |
| `SalesInvoiceLineInput`, `SalesInvoiceLine`, DTO i mapper: ProductCode jest tekstem; brak SourceProductId/ProductSourceSnapshot i intencji | Powiązanie musi być nowym nullable ID. Nie rozpoznawać produktu po kodzie/nazwie/GTIN |
| `SalesInvoiceOperationHash`: rzeczywiste v1/v2/v3; VersionFor wybiera v3 przy referencjach. Snapshot capture wybiera fa3-model-v1/v2. Historia przyjmuje wyłącznie format 1 | Dodać rzeczywiste wersje produktów i jawny dispatch; nie dopisywać pól do starych projekcji |
| `SalesInvoicesController`: limit **4 000 000 bajtów**; `ProductsController`: **256 000 bajtów** | PLAN-R05 wymaga pomiaru obu kontraktów i snapshotów. Nie utożsamiać limitu faktury z 4 MiB ani z gwarancją dowolnych 10000 pozycji |
| React `Line`/`Draft` dopuszczają dodatkowe pola, `SalesApiClient.readInvoice` zwraca otrzymany obiekt, reducer używa kopii przez spread | Zapewnić typowany round-trip nowych metadanych i bezpieczną kopię pozycji; nie polegać wyłącznie na przypadkowym zachowaniu index signature |

Zaakceptowane zabezpieczenia 6A dotyczące spójnego odczytu, rozpoznawania nieustalonego skutku mutacji i ograniczonego guardu DML pozostają obowiązujące. Nie rozszerzać deklaracji guardu do pełnego parsera T-SQL. Zmiany zapytań pozycji objętych OPT1 wymagają ponownej oceny wpływu na **OPT1-AUD-R01**, bez automatycznego zamknięcia tego ustalenia.

## 3. Granica pakietu i zachowane decyzje

| W 6B | Pozostaje na później |
|---|---|
| Nullable relacja linii, snapshot format 1, persystencja i ochrona metadanych | **6C:** selektor/autouzupełnianie, dialog wielokrotnego wyboru, decyzja o powtórzonym produkcie i wspólny formularz produktu otwierany z faktury |
| Kontekstowe API resolve, Select i LinkCreated, backendowe tworzenie z zapisanego źródła faktury, kopia pozycji | **6C:** pełne akcje reducer/raw/revision dla wyboru, klawiatura i obsługa spóźnionych odpowiedzi nowych przepływów |
| Backendowa semantyka Refresh i grupowych baseline, składanie intencji, obsługa cenowej grupy w docelowej walucie | **6D:** endpoint paczkowego compare, prezentacja różnic/dezaktywacji, akcje refresh pojedyncze/zbiorcze oraz rozszerzenie istniejącego dialogu zmiany waluty |
| Nowe wersje hashy, zatwierdzeń i historii; odczyt starych formatów; testy zgodności i pierwsze pomiary dużego Draft | **6E:** końcowe pomiary z gotowym UI, przekrojowa weryfikacja całego etapu, osobno zlecony niezależny audyt i przygotowanie formalnego odbioru |
| Minimalne dostosowanie klientowskiego modelu/transportu i istniejącego duplikowania konieczne do zachowania metadanych | Bez prowizorycznego selektora lub panelu refresh w 6B |

Refresh jako intencja backendu należy do 6B według §12 zaakceptowanego planu. Jego użytkowy przepływ i compare należą do 6D; nie przesuwać do 6D ochrony snapshotów potrzebnej już pierwszemu zapisowi 6B. Każdy pakiet ma własną obowiązkową regresję odpowiednią do zmian; 6E nie zastępuje weryfikacji 6B.

| Decyzja | Niezmienny warunek 6B |
|---|---|
| A1 | Wiązać niezmienne Id, nigdy zmienny opcjonalny Code; zachować przyjętą normalizację i unikalność per tenant także dla nieaktywnych |
| A2 | Nowy wybór/Refresh wymaga Products.Read oraz rzeczywistych praw odczytu i edycji faktury. LinkCreated/tworzenie dodatkowo Products.Write. Zwykła edycja zachowanego źródła działa bez Products.Read |
| A3 | Produkt zapisuje się niezależnie od Draft. LinkCreated dodaje wyłącznie powiązanie i kanoniczny baseline; nie zmienia żadnego pola pozycji. Nie zapisuje Draft automatycznie; usunięcie/anulowanie Draft nie usuwa produktu |
| A4 | Ręczny pusty wiersz: ilość null; Select: dotychczasowa ilość albo 1 tylko dla null; nowy katalogowy: 1. Zero, ujemna i ułamek zachowane. Kopia zachowuje ilość, a produkt nie ma ilości domyślnej |
| A5 | Select zastępuje wszystkie odpowiadające pola, także null, bez porównania, checkboxów, ostrzeżeń i potwierdzenia. Cena i Net/Gross razem; rabat, data i metoda VAT bez zmian. Późniejsza ręczna edycja legalna |
| A6 | Product.Name → line.Description. Product.Description pozostaje wyłącznie w katalogu, także poza snapshotem źródła i projekcją eksportową |

Nie dodawać interpretacji prawa, datowych ograniczeń VAT, oceny podatkowej, magazynu, rabatów globalnych, kursów automatycznych, autosave/lease, pełnego kopiowania dokumentu, XML/PDF ani wystawiania. WPF ma zerowy zakres rozwoju. 4B-B pozostaje Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące na dotychczasowych warunkach.

## 4. Model danych i plan migracji

### 4.1. Pozycja i źródło

Do `SalesInvoiceLineInput`, `SalesInvoiceLine`, DTO zapisu/odczytu oraz odpowiadających projekcji dodać:

- `SourceProductId: Guid?` — źródło per tenant, niezależne od ProductCode;
- `ProductSourceSnapshot: ProductSourceSnapshot?` — wersjonowany, niemodyfikowalny obraz kanonicznych danych źródłowych;
- osobne, nietrwałe dane żądania: sekwencja `SourceSelection` i identyfikacja kopii. Nie utrwalać komend jako pól gotowych do ponownego wykonania w GET.

Snapshot format 1 obejmuje ProductId, grupy danych i **wersję źródła każdej grupy**. Grupy: nazwa; indeks/jednostka/identyfikatory/klasyfikacje; VAT/TaxTreatment; podstawa z trybem i pochodzeniem; Annex15; cena z kodem waluty, Amount, PriceBasis i jawnym rozróżnieniem brak wpisu/cena zero. Grupy zależne VAT/podstawa aktualizuje się spójnie. Częściowy refresh nie podnosi wersji pozostałych grup.

Utrwalać rzeczywiste referencje produktu i rozstrzygnięte pochodzenie poziomu Product/User/Company/System/Explicit. Odróżniać dane produktu od wyniku dziedziczenia. Zachować historyczny tekst/rodzaj/wersję podstawy i nieznane pochodzenie null. Nie nadawać historycznemu wyborowi bieżącej publikacji. Nie kopiować opisu, pełnego cennika, całej publikacji ani całych preferencji do każdej pozycji. Kontekst współbieżności opisany w §6 jest odrębnym dowodem oczekiwań, a nie bieżącą wersją całego historycznego snapshotu.

### 4.2. DDL i integralność

Po osobnym zleceniu implementacji przygotować jedną nową addytywną migrację **AddSalesInvoiceProductSources**, jej Designer i bieżący ModelSnapshot. Nie modyfikować 24 istniejących migracji.

| Zmiana | Ograniczenia |
|---|---|
| `SalesInvoiceLines.SourceProductId uniqueidentifier NULL` | Composite FK `(TenantId, SourceProductId)` → istniejący alternatywny klucz Products `(TenantId, Id)`, Restrict/NO ACTION |
| `SalesInvoiceLines.ProductSourceSnapshot nvarchar(max) NULL` | CHECK poprawnego JSON dla wartości nie-null; backend/guard sprawdza format, parę ID/snapshot i zgodność ProductId wewnątrz |
| Filtrowany indeks `(TenantId, SourceProductId)` | `WHERE SourceProductId IS NOT NULL`; bez nawigacji powodującej automatyczne ładowanie katalogu |
| Nullable metadane pochodzenia tworzenia produktu, opisane w §7 | Minimalny JSON `Products.CreationSource`, ISJSON; niezmienny po utworzeniu, bez relacji własności do faktury |

Ostatnia pozycja jest uzupełnieniem technicznym PLAN-R04 względem ogólnego planu: obecny produkt przechowuje hash, lecz nie przechowuje kontekstu faktury źródłowej. Zwięzły serwerowo zweryfikowany opis pozwoli kontrolować źródło przy retry i LinkCreated bez przechowywania całego requestu. Obejmuje rodzaj źródła oraz InvoiceId/LineId i wersję źródłową przy tworzeniu; nie tworzy FK do usuwalnego Draft ani kaskady. Stare produkty pozostają z null, bez backfill. Guard chroni to pole jak istniejący CreationPayloadHash. Nie powstaje nowy rejestr operacji produktów.

Brak UPDATE istniejących wierszy, wyszukiwania po ProductCode, dopisywania domyślnych ID, odświeżania VAT, przeliczeń i przebudowy historycznych JSON. Nie zmieniać skal/precyzji istniejących kolumn finansowych. Pusta ręczna pozycja i każda stara faktura mają null/null. Zmiana nazwy/kodu/ceny/aktywności produktu nie wykonuje DML na fakturach.

Guard zapisu faktury powinien odrzucać podmianę źródła, niespójny ID/snapshot, nieznany format i bezpośredni zapis niezaufanego baseline poza kanonizacją. Same FK/ISJSON nie dowodzą pochodzenia. Użyć istniejącego protokołu chronionej persystencji; nie rozszerzać przy okazji guardu DML do dowolnej składni SQL.

### 4.3. Weryfikacja i Down

Testy migracyjne na własnych syntetycznych bazach: Up/Down/Up bez nowych danych; upgrade z **24 migracji po 6A**, oraz kompatybilność ścieżki 23 → 24 → nowa. Przygotować Draft/Approved/Issued, historię, referencje i numerację w obsługiwany sposób. Porównać liczniki, SHA-256 projekcji starych kolumn/JSON, RowVersion, revision, wyniki, numery, rezerwacje i liczniki przed/po. Nie hashować `SELECT *` z dołożonymi kolumnami jako rzekomej zmiany starych danych.

Down odmawia **przed DDL**, jeśli istnieje nowe źródło/snapshot linii, CreationSource produktu, historia formatu 2, zatwierdzenie fa3-model-v3 albo operacja sales-invoice/v4 — także po usunięciu aktywnego Draft. Nie usuwa danych w celu umożliwienia rollbacku. Przy braku takich danych pozwala wrócić do schematu 6A; jego dotychczasowe ograniczenia Down nadal obowiązują. Kontrola modelu i historii migracji ma wskazać wyłącznie zamierzone różnice. Robocze wdrożenie wymaga osobnego zadania, backup/restore i kontroli przed/po; brak migracji przy starcie API pozostaje.

## 5. Powiązania, mapowanie i autonomia faktury

### 5.1. Właściwe operacje

`POST /api/sales-invoices/product-selections/resolve` jest podglądem/rozstrzygnięciem bez zapisu faktury, historii lub SalesInvoiceOperations. Obsługuje maksymalnie 200 żądań w paczce, jednoznaczne LineId, ProductId, oczekiwane wersje, kontekst faktury/waluty i tryb. Duże dokumenty korzystają z porcji; maksimum faktury nadal 10000 pozycji. Wersje Base64 muszą zawierać 8 bajtów; enumy, grupy i listy mają ścisłą walidację, limity i odrzucanie duplikatów/niespójności.

Wynik zawiera proponowane wartości, kanoniczny baseline, wersję produktu i pełny kontekst oczekiwań §6. Istniejąca faktura wymaga sprawdzenia tenanta, praw, stanu Draft i wersji na backendzie; nowe niezapisane Draft nie udają istniejących zasobów. Resolve nie utrzymuje transakcji pomiędzy żądaniami HTTP.

| Intencja | Działanie |
|---|---|
| Select | Pełne mapowanie A5 na etapie zastosowania propozycji. Ustanawia nowe źródło wszystkich grup. Ponowny wybór tego samego produktu również jest Select |
| LinkCreated | Weryfikuje utworzenie przez aktora i tożsamość/fingerprint create; ustanawia rzeczywisty baseline produktu, zachowując wszystkie wartości linii, także null ilości, cenę i VAT |
| Refresh | Weryfikuje istniejące powiązanie; zmienia wyłącznie wskazane atomowe grupy źródła i propozycje tych grup. Pusta maska nie odświeża niczego. Brak automatycznego refresh |
| Kopia linii | Nowy LineId, źródło z zaufanej wcześniejszej linii tej samej faktury albo ze zweryfikowanej sekwencji niezapisanej linii. Nie jest nowym Select |
| Brak intencji | Zachowanie istniejącego źródła z serwerowego obrazu. Brak pobierania aktualnego produktu i brak wymagania Products.Read |

Właściwy zapis pozostaje przez istniejące create, PUT i save-and-approve. Przed COMMIT serwer odtwarza i weryfikuje nowe źródła, a potem konsumuje intencje. **Nie narzuca ponownie wszystkich wartości Select na końcowy payload**: użytkownik mógł je już legalnie zmienić ręcznie po wyborze. Backend chroni autentyczność źródła i referencji, a nie wymusza równości lokalnej ceny/nazwy z katalogiem. Różnica lokalnych wartości wobec kanonicznego baseline jest poprawnym stanem.

### 5.2. Macierz Select do wspólnych testów API i później React

| Dane | Efekt |
|---|---|
| Name | Description pozycji; bez Product.Description |
| Code, Unit, Gtin, Pkwiu, Cn, Pkob, Gtu, Procedure | Zastąpienie, również wartościami null |
| VAT | Produkt lub dziedziczenie według §6; stare touched VAT nie ma pierwszeństwa w nowym Select |
| Podstawa | Spójny tryb/rodzaj/tekst/źródło dla rozstrzygniętego VAT; None zatrzymuje dziedziczenie |
| Cena istniejąca w walucie faktury | UnitPrice i PriceBasis atomowo; zero pozostaje zerem |
| Brak wpisu ceny | UnitPrice=null; zachowany dotychczasowy PriceBasis, dla nowego wiersza domyślny Net; bez PLN fallback/konwersji |
| Annex15 | Jawna wartość użytkownika przez istniejący adapter kwalifikacji: UserProposed albo Unresolved, bez DeterministicRule i bez kopiowania cudzego potwierdzenia/audytu |
| Quantity | Obecna, gdy nie-null; w przeciwnym razie 1. Nowy katalogowy wiersz 1 |
| Discount, SaleDate, VatMethod i pola bez odpowiednika | Bez zmian; nie zmniejszać rabatu po wyborze niższej ceny |

Zachować adaptery TaxCode/TaxTreatment/ExemptionBasis oraz istniejące techniczne unieważnianie potwierdzeń kwalifikacji. Kalkulator i walidator oceniają wynik zwykłymi regułami; metadane produktu nie są nowym parametrem podatkowym.

Nieaktywny produkt nie jest nowym Select/LinkCreated/Refresh. Wcześniejsze powiązanie i wierna kopia zapisanej linii pozostają dopuszczalne bez aktywności/aktualnej wersji źródła. GET, ponowne otwarcie, zwykła edycja i approve/unapprove nie synchronizują danych. Bez Products.Read użytkownik nadal czyta snapshot faktury zgodnie z jej prawami. Nie dodawać niejawnego odpinania powiązania po edycji ręcznej.

## 6. Resolver i pełna ochrona rozstrzygnięcia — PLAN-R01

Rozszerzyć istniejący `VatPreferenceResolver` i ścieżkę `VatSettingsService.ResolveAsync/VerifyWriteAsync`. Wewnętrzny loader zwraca jeden spójny kontekst publikacji, firmy, użytkownika i wybranych produktów. Autoryzację utrzymać na granicy operacji: zwykły katalog nie potrzebuje SalesInvoices.Read; użycie na fakturze potrzebuje praw faktury i nowego wyboru produktu. Nie tworzyć resolvera VAT w React ani pobierać katalogu/preferencji per pozycja.

Hierarchia: **jawny bieżący wybór → produkt → użytkownik–firma → firma → system**. Stary wybór pozycji nie jest jawnym wyborem nowej operacji Select. Późniejsza ręczna zmiana VAT ma własne Explicit, bez zmiany pochodzenia baseline produktu. Konkretny VAT produktu niedostępny w konfiguracji wymaga ręcznego wyboru; brak cichego fallbacku. Brak VAT produktu uruchamia niższe poziomy. Inherit/None/Explicit podstawy i przejścia zw → inny → zw zachowują reguły etapu 5. Nowe nieznane ID odrzucane, historyczny wybór zachowany przy niezwiązanej zmianie.

Obecny TaxCode jest wymaganym stringiem i nie ma reprezentacji null w zapisywanym dokumencie. Resolve może zwrócić stan „wymagany ręczny wybór”; właściwy zapis nowej intencji wymaga reprezentowalnego kodu. Nie wprowadzać sentinela ani przebudowy nullable VAT. Draft z samym brakiem ceny nadal jest dopuszczalny.

Każda propozycja wiąże jawny wersjonowany kontekst oczekiwań, obejmujący:

1. Tenant/aktora i zakres dokumentu/LineId, walutę oraz rodzaj operacji i grupy.
2. ProductId i RowVersion każdego faktycznie użytego źródła.
3. Sequence, Version i identyfikację integralności bieżącej publikacji katalogu technicznego.
4. Wersje rekordów ustawień firmy i użytkownika; **jawny znacznik braku rekordu**, odróżniony od istniejącego rekordu z wartościami dziedziczonymi.
5. Kanoniczny wynik wybranych grup i rzeczywiste źródła VAT/podstawy; użyte jawne wybory użytkownika.

Proponowana implementacja: jawne preconditions oraz wersjonowany digest kanonicznej projekcji wyniku. Nie traktować digestu ani klientowskiego JSON jako uwierzytelnionego snapshotu. Przy zapisie serwer pod blokadami ponownie ładuje źródła, porównuje preconditions **i** wynik, a snapshot buduje sam. Sam ExpectedProductVersion lub porównanie wyniku bez wersji preferencji nie wystarczają. Także dodanie/usunięcie ustawienia, reset, zmiana publikacji przy tej samej stawce lub zmiana źródła przy tej samej treści dają konflikt. Nie zastępować rozstrzygnięcia nowszym.

Kontekst jest wspólny tam, gdzie źródła są wspólne; w żądaniu paczkowym można odwołać się do niego przez lokalne ID, zamiast powtarzać go w każdej linii. Brak globalnego cache wyników między tenantami/aktorami. Wyścig daje kontrolowane **409** bez częściowego zapisu faktury/historii. Błędne typy i formaty dają 400; 401/403/404 oraz istniejące 422 zachowują znaczenie. Nowe wyjątki produktu i referencji trzeba świadomie zmapować także na ścieżce SalesInvoices, nie polegać na lokalnym catch w ProductsController.

## 7. Tworzenie z faktury i retry — PLAN-R04

Rozszerzyć istniejący POST `/api/products`, bez osobnego endpointu tworzenia z faktury i bez automatycznego zapisu Draft. Dodać opcjonalny typowany `CreateSource` do żądania, odrębny od obecnych CopySourceId/CopySourceVersion. Te tryby wzajemnie się wykluczają; PUT produktu ich nie przyjmuje.

Jeśli źródło wskazuje zapisaną fakturę, backend sprawdza jej tenant, SalesInvoices.Read, SalesInvoices.EditDraft i rzeczywiste warunki edycji, InvoiceId/LineId oraz 8-bajtową wersję. Wiersz musi należeć do tej faktury. Prefill jest edytowalny: nie wymagać, aby końcowe dane produktu były równe zapisanej linii. Historyczne pochodzenie wolno odziedziczyć wyłącznie z serwerowego źródła, dla faktycznie zachowanych danych; nowe zmienione wybory przechodzą zwykłą walidację. Nie przyjmować arbitralnych referencji klienta jako źródła.

Dla niezapisanego Draft/nowej niezapisanej linii prefill jest lokalną kopią danych użytkownika, nie dowodem odczytu istniejącego rekordu. Utworzenie produktu korzysta z normalnych praw katalogu i walidacji; nie nadaje fikcyjnego historycznego pochodzenia. Późniejsze kontekstowe LinkCreated nadal wymaga edycji faktury oraz Products.Read/Write. Nie zapisywać Draft tylko po to, aby uzyskać źródło.

Zachować **product-create/v1 bajtowo** dla dotychczasowych zwykłych create/kopii. Dla nowego kontekstowego create wprowadzić osobny `product-create/v2` z zamrożoną normalizacją danych oraz CreateSource. ProductRepository wybiera wersję odpowiednio do żądania/zapisanego rekordu; dodanie opcjonalnego pola do serializacji v1 nie może zmienić starych fingerprintów. Przy pierwszym zapisie utrwalać serwerowy CreationSource z §4. Dla zwykłego nowego produktu źródło pozostaje null.

Retry identycznego ID/inicjatora/payloadu sprawdza zapisany fingerprint i **bieżące prawa dostępu do źródła**, ale po rozpoznaniu ukończonego create nie odczytuje nowych wartości wiersza jako danych do kolejnego tworzenia i nie wymaga zgodności dawnej wersji ze zmienioną wersją źródła. Źródło niedostępne/obce lub odebrany dostęp nie mogą ujawnić faktury; stosować 404/403 zgodnie z kontraktem. Usunięcie Draft nie usuwa produktu, nawet jeżeli uniemożliwi kontekstowy retry. Produkt jest nadal samodzielnym zasobem katalogu.

LinkCreated weryfikuje ProductId, CreatedBy, niezmienną tożsamość/fingerprint create i zapisany kontekst, gdy występuje, oraz bieżącą wersję/aktywność produktu. Dodać zwięzłe potwierdzenie tożsamości tworzenia do odpowiedzi create/retry; nie utożsamiać go z dowolnym ProductId ani prawem dostępu. Zmiana produktu po create daje konflikt nowego powiązania; sam produkt pozostaje zapisany. Ponowienie create zwraca **Current/Replayed**, nie udaje pierwotnego niezmiennego stanu.

Nie zmieniać zaakceptowanego zachowania nieustalonego skutku create/kopii z 6A: stabilny GUID i zamrożone pierwsze żądanie, jawne identyczne retry, bez automatycznego tworzenia nowego ID po 500/502/503. Rozszerzyć klasyfikację odpowiedzi tylko o rzeczywiste nowe kontrakty. UI otwierające formularz z faktury i obsługa nowej odpowiedzi należą do 6C; 6B zapewnia i testuje backend oraz zgodność transportu.

## 8. Transakcje, autoryzacja i kolejność blokad — PLAN-R02

### 8.1. Fakty z obecnych wywołań

`TenantAuthorizationTransactions` chroni poziomy: **1 autoryzacja → 2 OperationId → 3 dokument → 4 nagłówek → 5 seria → 6 licznik → 7 zapis**. Odrzuca obce transakcje, zmianę trybu blokady, niezgodną kolejność i mieszanie tenantów/administracji uprawnieniami. Zachować rzeczywiste połączenie, READ COMMITTED, savepoint/MARS, rollback i unieważnienie transakcji po utracie ochrony.

`VatSettingsService.ResolveAsync` bierze S `xKsef:vat-settings:{tenant}`, następnie `SqlReferenceCatalog.ReadAsync` bierze S publikacji. `ProductRepository.WriteAsync` bierze S autoryzacji → S publikacji → X produktów w OrderIds. Status produktu bierze autoryzację → X produktu. Odczyt produktów bierze autoryzację → S produktów. Te mutacje nie mogą później żądać zasobów dokumentu lub ustawień VAT.

Ważny punkt integracji: `SalesInvoicePersistenceScope.ExecuteCoreAsync` wykonuje przekazany `authorize` **przed** `SalesInvoiceWriteLocks.AcquireAsync`. `SalesInvoiceService.CreateAsync/UpdateAsync` przekazuje tam dziś callback obejmujący także `references.VerifyWriteAsync`. Dla samodzielnego zapisu może to pozyskać ustawienia/publikację przed dokumentem. Dodanie do niego produktów utrwaliłoby niewłaściwą kolejność dla nowej ścieżki. To konkretna przyczyna lokalnego doprecyzowania, nie ponowne otwarcie odbiorów 3F/5/6A.

### 8.2. Docelowy protokół 6B

1. Czysta jednostka pracy; transakcja chroniona i S autoryzacji tenanta, aktualne członkostwo/aktywność/prawa. W operacjach rejestrowanych najpierw OperationId i obsługa zakończonego replay, zanim resolver sięgnie do aktualnego produktu.
2. Dokument/nagłówek oraz faktycznie wymagane seria/licznik w dotychczasowej kolejności. Dla kontekstowego tworzenia produktu zadeklarować dokument źródłowy przed ustawieniami/katalogiem/produktem; sam produkt nie rozpoczyna potem odczytu faktury.
3. S ustawień VAT (także gdy firma/użytkownik nie mają rekordu) → S publikacji → S użytych produktów w **globalnym OrderIds**, porcje do 100. Mutacja produktu używa zgodnego X; bez S→X i bez wyłącznej blokady całego tenanta.
4. Pod blokadami weryfikacja pełnego kontekstu resolve i kanonizacja źródeł; zastosowanie zaufanych metadanych przed budową/mutacją agregatu i capture historii. Wszystkie potrzebne ID źródeł zebrać wcześniej, aby nie pozyskiwać później mniejszego ID.
5. Zapis poziomu 7, istniejące ordinal staging, FK, RowVersion, historia i wynik operacji; ponowna autoryzacja i kontrola utrzymania ochrony do rzeczywistego COMMIT. W save-and-approve utrzymać te same blokady pomiędzy zapisem i zatwierdzeniem; nie otwierać nowego scope źródeł ani nie aktualizować ich ponownie.

Implementacyjnie rozdzielić obecny delegat na **kontrolę praw** oraz **przygotowanie/weryfikację źródeł po uzyskaniu zasobów dokumentu** w chronionej ścieżce repozytorium/scope. Wywołanie przed blokadą dokumentu może kontrolować wyłącznie prawa. Nowa logika source nie może być dopiero post-SQL korektą agregatu. Wstępny resolve poza transakcją zapisu pozostaje propozycją; walidacja do COMMIT jest obowiązkowa. Utrzymać granice Application/repository; bez nowego frameworka transakcji i zagnieżdżonych BeginBusinessAsync.

Ustawienia/publikacja/produkty nie są obecnie automatycznie objęte numeracją poziomów 1–7 w `BeforeLockAsync`. Sam helper nie dowodzi ich kolejności. Utrwalić ją w jednym współdzielonym punkcie pozyskania źródeł i testach ścieżek/wyścigów, bez renumerowania istniejącej hierarchii. Ponowne żądanie już trzymanego klucza nie może oznaczać konwersji ani dołożenia nieprzewidzianego niższego zasobu po DML.

Brak nowej intencji na zachowanej linii nie bierze blokady aktualnego produktu, nie kontroluje jego wersji/aktywności i nie wymaga Products.Read. Istniejący resolver może nadal obsługiwać odpowiednie dane referencyjne etapu 5; nie wolno przy tym odświeżyć produktu ani historycznej referencji. Źródła odczytywać paczkowo i AsNoTracking, bez kolekcji Product/Price w ChangeTracker powodujących zbędne prace ProductWriteGuard.

Timeout, SQL 1205/1222, ujemny wynik applock, anulowanie, lokalny/fatalny rollback zachowują dotychczasowe znaczenie. Przy błędzie brak częściowych cen, linii, historii i efektów operacji; następna komenda nie może użyć cofniętego obrazu. W delegate transakcji brak HTTP, live KSeF/GUS i oczekiwania na użytkownika.

## 9. Składanie intencji przed jednym zapisem — PLAN-R03

Zamiast pojedynczego pola „ostatnia intencja” kontrakt przyjmuje uporządkowane kroki dotyczące linii oraz zwięzłe konteksty ich źródeł. Kanonizator wylicza wynik **per grupa** od zaufanego poprzedniego obrazu. ID kroków/odwołania muszą być jednoznaczne; cykle kopii, obce LineId i nieprawidłowa kolejność są odrzucane. Ograniczyć rozmiar i liczbę kroków w obrębie limitu body; bez nieograniczonego dziennika w bazie.

| Sekwencja | Kanoniczny wynik |
|---|---|
| Select A → ręczna nazwa/cena | Baseline A; lokalne wartości ręczne, z właściwym pochodzeniem ręcznych referencji |
| Select A → Select B | Baseline B wszystkich grup. Kroki A bez wpływu na wynik można usunąć podczas kanonizacji; brak pozostałości A w podstawie lub klasyfikacjach |
| Select A → Refresh nazwy | Baseline nazwy z odświeżenia, inne grupy z A; niezastąpione źródła muszą przejść walidację swoich preconditions |
| LinkCreated B → ręczna zmiana → Refresh ceny | Lokalne wartości zachowane poza świadomie zastosowaną ceną; bazowe pozostałe grupy z zapisanego B |
| Refresh nazwy → Refresh ceny | Obie zmiany grup pozostają; drugi krok nie usuwa pierwszego |
| Select/LinkCreated → zmiana waluty z przyjętą ceną → ręczna cena | Cenowy baseline docelowej waluty z zaakceptowanej propozycji; lokalna cena ręczna; pozostałe grupy źródła zachowane |
| Zmiana waluty bez przyjętej propozycji | Bez fikcyjnej aktualizacji cenowego baseline. Jego dotychczasowa waluta jest nadal jawna; ręczna cena w nowej walucie nie wymaga katalogu |
| Kopia zapisanej linii → ręczne zmiany/Refresh | Bazowy snapshot z serwerowej poprzedniej linii tej samej faktury, potem tylko jawne zmiany grup. Nie wymaga aktywności produktu dla samej kopii |
| Kopia niezapisanej linii po Select/Refresh | Kopia zweryfikowanej sekwencji/grup, nowy LineId; brak zaufania do samego skopiowanego JSON |

Zmiana waluty nie odświeża nazwy/VAT/klasyfikacji. Cena+PriceBasis+waluta stanowią całość; VAT+TaxTreatment i zależny stan podstawy również. Rodzaj+tekst+źródło podstawy nie mogą pochodzić z różnych kroków. Ręczna zmiana wartości nie przesuwa baseline i nie ustanawia źródła Product/Catalog. Wersje grup pochodzą tylko ze zweryfikowanych źródeł, nie z globalnego „najnowszego produktu”.

Gdy zachowane grupy wymagają wcześniejszej wersji, której obecny produkt już nie ma, zapis nowej nieskonsumowanej intencji kończy się konfliktem. Nie rekonstruować jej z klientowskiego snapshotu i nie dodawać historii wersji produktów. Jawnie zastąpiony krok nie musi pozostać warunkiem świeżości, ale jego obecność/treść w wysłanym żądaniu pozostaje objęta hashem operacji.

Dla kopii zapisanej linii źródłem jest poprzedni obraz z bazy pod blokadą dokumentu, nawet gdy oryginał jest usuwany w tym samym żądaniu. Nowa linia bez legalnego źródła kopii/intencji nie może podać dowolnego historycznego baseline. Zwykłe pominięcie metadanych przez starszego klienta przy zachowanym LineId nie jest żądaniem odpięcia; serwer zachowuje je. Jawnie inne ID/snapshot bez intencji odrzuca. Po zapisie GET nie zawiera kroków do ponownego wykonania.

## 10. Utrwalanie, wersje i zgodność historii

Przeprowadzić nowe pola przez DTO/mapper → input/Normalize/freeze → line.Apply/ToInput → ToDraft → JSON converter i ValueComparer EF → odczyt repozytorium → DTO → capture/freeze zatwierdzenia → historię/porównania → hash/replay. Kolekcje snapshotu muszą być odporne na późniejszą mutację referencji. Utrata źródła po zmianie notatki/ilości jest błędem round-trip.

| Format | Realizacja 6B |
|---|---|
| ProductSourceSnapshot | Własny format 1; stare null pozostaje null, w dawnych JSON pola nullable pomijane |
| Hash operacji faktury | `sales-invoice/v4` przy nowych polach/intencjach/kopii; jawna projekcja dawnych danych i produktów. v1/v2/v3, ich kolejność pól/decimal/null i literalne wektory niezmienione |
| Zatwierdzenie | `fa3-model-v3` dla nowych metadanych. Reader/validation/disclosure/capture oraz ApprovedSalesInvoiceComparison rozpoznają v1/v2/v3; produkty i baseline internal-only |
| Historia biznesowa | Format 2 dla obrazów nowych źródeł, odczyt 1 i 2; aktualizacja kompletności kształtu JSON bez osłabienia walidacji wersji 1 |
| Kalkulator, ModelVersion i RulesVersion | Bez zmiany tylko z powodu metadanych; nadal sales-v4, B2, issuance-v2 i dotychczasowe skale/algorytmy |

Hash v4 obejmuje SourceProductId, deklarowane metadane, pełną uporządkowaną sekwencję/maski/grupy, konteksty oczekiwań, wersje i źródło kopii. Zmiana Select/LinkCreated/Refresh, waluty, ProductId, snapshotu lub preconditions nie może dać tego samego znaczenia klucza. Nowych danych ze starą zapisaną wersją nie wolno pominąć — kontrolowany konflikt UnsupportedHashVersion/OperationKeyReused, bez skutków. Nie hashować dopiero nowszego, rozwiązanego z katalogu obrazu zamiast żądania.

Replay wybiera zapisany format **przed** nowym resolve i nie wykonuje zakończonego wyboru ponownie, także po zmianie/dezaktywacji produktu. Bieżące prawa do operacji/faktury nadal obowiązują. Zwrot historycznych danych nie jest nowym odczytem katalogu i nie wymaga ponownego istnienia/aktywności źródła. Zachować Original/Current, wynik po usunięciu Draft, savepointy i atomowość save-and-approve. Resolve/compare nie dostają OperationId i nie dopisują rejestru.

ApprovedSalesInvoiceComparison dla starszych projekcji porównuje ich zamrożony zestaw pól; ignoruje wyłącznie nieobecne w danej wersji metadane produktu. Nadal wykrywa rzeczywistą zmianę dawnych danych. Nowa projekcja obejmuje powiązanie i grupowe baseline. Czytelnicy historii i zatwierdzeń nie pobierają aktualnego produktu i nie uruchamiają kalkulatora. Nowe zatwierdzenie zawiera faktyczne wartości faktury z legalnymi ręcznymi różnicami wobec źródła.

## 11. Kolejność wykonania po zleceniu implementacji

| Krok | Konkretny wynik do weryfikacji |
|---|---|
| B1 — kontrakt i kompatybilność | Typ snapshotu/grup, kontekst R01, kroki R03 i CreateSource R04, macierz mapowania, zamrożone fixture starych formatów; nowe wersje oraz testy ich rozróżniania |
| B2 — model i migracja | Nullable pola, CreationSource, konfiguracja/ValueComparer, guard metadanych, nowa migracja/Designer/ModelSnapshot; Up/Down/upgrade bez zmian danych |
| B3 — resolver i transakcje | Wspólny loader, odczyty paczkowe, kanonizator i oddzielny etap przygotowania pod blokadami dokumentu; dowód rzeczywistej kolejności oraz konfliktów ustawień/produktu |
| B4 — serwisy i API | Resolve, kontekstowe create/retry/LinkCreated, kopie, integracja create/PUT/save-and-approve; jednolite błędy/prawa; intencje konsumowane |
| B5 — historia i minimalny klient | Capture/reader/comparison/hash/replay, pełny round-trip; typowanie/transport i kopia istniejącej linii w React, bez nowych kontrolek wyboru |
| B6 — pomiary i bramka regresji | PLAN-R05 przed 6C, celowane SQL/API/security/compatibility, pełna obowiązkowa regresja i raport implementacyjny; zatrzymanie przed 6C |

Główne miejsca zmian: `XKsef.Domain/SalesInvoices/{SalesInvoiceTypes,SalesInvoice,SalesInvoiceValidator}.cs`, `History/`, ewentualne typy źródeł w `Products/`; `xKesf.Application/SalesInvoices/` (service, mapper, Operations, Snapshots, History) i `ReferenceData/IVatSettingsService.cs`; `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs`, `Products/ProductRepository.cs`, `Persistance/` (scope/repository/guard/configuration), `Migrations/`; kontrakty SalesInvoices/Products i kontrolery/obsługa wyjątków/DI. Ścieżki `xKesf.Application` i `Persistance` zachowują istniejącą pisownię repozytorium.

W React sprawdzić `types.ts`, `SalesApiClient.ts`, `formState.ts` i istniejącą obsługę duplikowania w formularzu/siatce. Zakres kodu klienta ograniczyć do bezstratnego odczytu/zapisu i kopii. Nowe akcje wyboru/refresh oraz użytkowy formularz A3 nie są wynikiem B5.

## 12. Testy 6B i obowiązkowa regresja

Poniższe testy dopiero należy zaimplementować i wykonać w zleconej implementacji. Nie ustala się liczby nowych przypadków jako substytutu pokrycia.

| Obszar | Wymagany dowód |
|---|---|
| Domain/kanonizator | Cała macierz A4–A6, null/0/ujemna/ułamek ilości, brak ceny/zero/Net/Gross, A3 bez zmiany pól, autonomia, grupy atomowe, niemutowalność/freeze |
| Resolver etapu 5 + produkt | Pełna hierarchia; null VAT, niedostępny VAT bez fallbacku, Inherit/None/Explicit, przejścia zw, historia zmienionego/usuniętego ID, odrzucenie nowych nieznanych ID i podszytego pochodzenia |
| PLAN-R01 | Zmiana tylko user/company, także utworzenie/usunięcie brakującego rekordu; publikacja przy tej samej stawce/tekście, inny origin; produkt bez zmiany ustawień i odwrotnie. Stary kontekst/zmieniony wynik daje 409 bez efektów |
| PLAN-R03 | Wszystkie sekwencje §9, kopia po częściowym refresh, ręczna edycja po wyborze/cenie w innej walucie, ponowny Select tego samego ID, grupy z różnych kroków, cykle/obce kopie odrzucone |
| A2 i bezpieczeństwo API | Admin/User × Inherit/Allow/Deny; katalog z Deny faktur nadal działa, nowa operacja kontekstowa wymaga Read/EditDraft, LinkCreated też Write; zwykła faktura bez Products.Read działa. Obce TenantId/ProductId/InvoiceId/LineId, CSRF, generacja sesji, NoStore, ścisłe enumy/JSON/Base64/ExactDecimal/limity |
| SQL/protokół R02 | Bariery między odczytem i COMMIT: cofnięcie praw/członkostwa/aktywności tenanta, edycja/dezaktywacja produktu, preferencje, publikacja. Używać rzeczywistych repozytoriów i autoryzacji, obok testów z atrapami |
| SQL/współbieżność | Wieloproduktowe globalne OrderIds, porcje 100/200, brak S→X; niezależne produkty/dokumenty bez zbędnej serializacji. SQL 1205/1222, timeout applock, anulowanie, MARS ON/OFF i RCSI ON/OFF w istotnych scenariuszach, lokalny/fatalny rollback i następna komenda |
| CreateSource/LinkCreated R04 | Zmieniony edytowalny prefill, obca faktura/linia, stara wersja pierwszego create, retry po zmianie linii, odebrane prawa/usunięte źródło, inny inicjator/fingerprint, nieudany link po udanym create. Brak ponownego tworzenia lub nadpisania produktu |
| Persystencja/migracje | Composite FK, ISJSON i guard ID/formatu/pary; AsNoTracking i brak przypadkowego zapisu ceny; ścieżki §4.3, brak backfill, odmowa Down również po usunięciu aktywnego Draft |
| Historia/hash/replay | Literalne v1/v2/v3 identyczne, nowe wektory v4 i wersja product-create/v2; restart/utrata odpowiedzi/post-COMMIT 500 oraz transport 502/503 rozróżnione. Replay po zmianie/dezaktywacji nie pobiera produktu do odtworzenia operacji |
| Round-trip/autonomia | Input/DTO/SQL/ToDraft/freeze/history/approval; zwykła notatka/ilość, zmiana katalogu, brak Products.Read, nieaktywny produkt, usunięcie Draft. Stare i nowe approve/unapprove i porównania bez I/O katalogowego |
| Finanse i React | Te same wyniki wektorów .NET/React przed/po samych metadanych, cztery metody VAT i rabaty pozycyjne; niekompletna cena, B2 i sales-v4 bez zmian. Istniejący formularz zachowuje źródło przy zapisie i kopii, bez uruchamiania intencji z GET |

Nowe integracyjne próby API→izolowany SQL mają obejmować Select na pustej/wypełnionej pozycji, LinkCreated, częściowy backendowy Refresh, kopię, zapis/odczyt/approve/unapprove i replay. Dla React→API→SQL w 6B wystarczy użycie istniejącego formularza do otwarcia i zwykłej edycji/kopii Draft przygotowanego przez API z powiązaniem, także bez Products.Read. Użytkowe E2E wybierania/tworzenia z formularza i dialogu odświeżania pozostają w 6C/6D.

Pełna bramka po implementacji 6B:

- .NET Domain/Application/Infrastructure/API/SQL/bezpieczeństwo, z wyłączeniem **dokładnie namespace `xKsef.Tests.Wpf.`**. Nie wyłączać całego projektu ani targetu Windows. Użyć istniejącego opt-in `xKsef.Tests/GusQuota.Sql.runsettings`, aby nie zgubić 13 testów quota SQL;
- osobne **GUS offline**, React/Vitest z security diagnostics, standardowy Playwright oraz dotychczasowe rzeczywiste zestawy VAT i produktów na własnych izolowanych bazach wraz z nowymi próbami 6B; bez live GUS/KSeF i testów używających bazy roboczej;
- build rozwiązania, TypeScript/Vite, zgodność modelu EF ze snapshotem i SQL migracji, kontrola historii migracji, licencje według istniejących skryptów, `git diff --check`;
- inwentarz nowych/zmienionych/przemianowanych/usuniętych przypadków względem **5994**, osobne wyniki pięciu zestawów, niepowodzenia pośrednie i ich przyczyny. Powtórzeń, asercji i pomiarów nie doliczać. Istniejące oczekiwania zmieniać tylko z uzasadnieniem;
- manifest zamrożonego kodu i wyników, izolacji oraz sprzątnięcia wyłącznie własnych zasobów. Bez końcowego raportu sugerującego brak ograniczeń tylko na podstawie atrap.

Zachować znane ostrzeżenia zależności i ograniczenia dowodowe 6A; nie naprawiać zależności przy okazji. Jednostkowy historyczny wyjątek whitespace z rejestru odbioru dotyczy wyłącznie wskazanej linii historycznego raportu, nie nowych zmian.

## 13. Pierwsze pomiary przed React — PLAN-R05

W B6 przygotować syntetyczne Draft: 1/100/1000/10000 linii, powtarzalny jeden produkt i wiele różnych produktów, warianty bez źródeł/z pełnym Select/z częściowymi grupami oraz bogatszymi istniejącymi polami. Zmierzyć rzeczywisty UTF-8 request/response, JSON kolumny snapshotu, historię i zatwierdzenie, serializację, czas/łączne alokacje i szczyt pamięci oddzielnie, SQL round-trips/parametry oraz czas utrzymania blokad.

Porównać **ten sam wcześniej reprezentowalny dokument** przed/po dodaniu źródeł wobec limitu 4 000 000 bajtów, a nie tylko minimalne puste 10000 wierszy. Sprawdzić również wzrost requestu create produktu z CreateSource wobec 256 000 bajtów. Wykazać jednorazowe ładowanie wspólnych referencji, deduplikację ProductId, brak N+1 odczytów i brak przekroczenia limitu parametrów SQL; koszt blokad per odrębny produkt raportować uczciwie jako koszt protokołu.

Najpierw ograniczyć projekcję i powtórzenia kontekstu, bez utraty samodzielności historycznego snapshotu. Jeśli nadal występuje potwierdzona regresja reprezentowalności, zapisać dokładne liczby i propozycję konkretnego limitu lub kontraktu przed 6C. Nie zwiększać limitów bez pomiarów, nie obniżać po cichu maksimum 10000 i nie deklarować SLA. Końcowe pomiary gotowego przepływu nadal należą do 6E.

## 14. Jednoznaczne kryteria zakończenia implementacji 6B

Implementację można zgłosić jako zakończoną dopiero po łącznym spełnieniu poniższych warunków:

1. API/SQL dowodzi Select A4–A6, LinkCreated bez zmiany żadnych wartości linii, backendowego Refresh grup i kopii; ręczne faktury pozostają pełnoprawne.
2. Każde nowe źródło powstaje serwerowo, przechodzi pełne preconditions R01 pod zgodnymi blokadami R02; sekwencje R03 i kontekstowe create/retry R04 mają testy pozytywne i negatywne. Sam ExpectedProductVersion nie wystarcza.
3. Produkt, linia i snapshot zachowują tenant; cofnięcie praw nie pozwala skutecznie zapisać po zakończonej rewokacji. Zwykły zapis zachowanego źródła nie wymaga Products.Read/aktualności/aktywności produktu.
4. Nie ma niejawnej synchronizacji ani utraty metadanych w całym round-trip. GET, re-open i approve/unapprove nie odświeżają katalogu; historia/porównania nie rekonstruują się z bieżących produktów.
5. Stare fingerprinty create, hashe v1–v3, historie i zatwierdzenia zachowują interpretację i wyniki; nowe wersje rozróżniają wszystkie istotne dane i intencje, replay działa po zmianie źródła/restartach bez powtarzania skutków.
6. Nowa migracja przechodzi upgrade/Up/Down/Up, ochronę Down i porównanie starych danych; model zgodny, bez niepowiązanego DDL, backfill i operacji bazy roboczej.
7. Pomiary R05 wykonane i opisane przed 6C; brak nierozliczonej regresji reprezentowalnego Draft lub N+1. Wyniki finansowe i algorytm sales-v4 bez zmian.
8. Obowiązkowa regresja §12 zakończona bez nowych nierozwiązanych błędów/pominięć/flaky; każdy brak dowodu lub problem jawnie blokuje odpowiednie kryterium. Raport zawiera pliki, manifesty, wyniki, przyrost względem 5994 i ograniczenia.
9. Brak nowego selektora/refresh UI z 6C/6D, WPF, prac 6E, roboczego wdrożenia, commita/push. Zakończenie implementacji nie oznacza formalnego odbioru ani samodzielnej zmiany baseline; po raporcie następuje zatrzymanie na decyzję właściciela.

## 15. Decyzje właściciela i wynik obecnego przygotowania

**Nie stwierdzono nierozstrzygniętej decyzji funkcjonalnej ani architektonicznej blokującej przygotowany zakres 6B.** A1–A6 oraz PLAN-R01–R05 są zachowane. Typy DTO/grup, nowa projekcja, nullable CreationSource, wersja fingerprintu, porcjowanie odczytów i rozdzielenie callbacków są szczegółami wykonawczymi wynikającymi z aktualnego kodu i przyjętych wymagań, nie nowymi pytaniami biznesowymi.

Do decyzji właściciela pozostaje **zlecenie implementacji wyłącznie 6B na podstawie tego uzupełnienia**. Przyszłe wdrożenie migracji do bazy roboczej i formalny odbiór wymagają odrębnego zlecenia. Ewentualna konieczność zmiany zaakceptowanego zachowania, architektury lub limitu body powinna być przedstawiona dopiero z konkretnym dowodem z implementacji/pomiarów; obecna analiza nie wykazała potrzeby otwierania decyzji funkcjonalnych.

W tej sesji wykonano wyłącznie odczyty repozytorium i przygotowano **ten jeden raport**. Nie zmieniano kodu produkcyjnego/testów, migracji, zależności, historycznych raportów ani formalnego baseline. Nie uruchamiano kompilacji, testów, regresji, audytu, aplikacji i operacji bazowych; nie wykonywano commita/push. Kontrole dokumentu i Git nie są nowym wynikiem regresji.

**Punkt zatrzymania: raport przygotowania 6B gotowy do decyzji właściciela. Implementacja 6B oraz 6C–6E pozostają nierozpoczęte.**
