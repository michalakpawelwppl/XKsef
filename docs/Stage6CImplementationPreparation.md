> **Formalny odbiór 6C — decyzja właściciela 2026-12-22.** Właściciel przyjął pozytywny niezależny reaudyt i z datą **2026-12-22 formalnie zaakceptował i zamknął 6C (C0–C6, C-F01–C-F12, PLAN6C-R01–R04, dziesięć kryteriów) oraz S6C-AUD-R01**. Nowy formalny baseline **6295/6295**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362 (jeden pełny przebieg), rzeczywiste React–API–SQL 39; 0 błędów/pominięć/flaky w końcowych zestawach, **+156 do 6139, +24 do 6271**. Dodatkowe 72 przypadki reaudytu i historyczne próby poza baseline. Manifesty przed odbiorem zgodne: źródła 1254/1254, audyt 150/150, poprawka 158/158, reaudyt 194/194; kod bez zmian po reaudycie. **6A/6B/6C zamknięte; cały etap 6 nieodebrany. Punkt wznowienia: 6D — przygotowanie szczegółowego planu odświeżania danych produktów na fakturze i obsługi zmiany waluty; 6D/6E nierozpoczęte, oczekiwanie na osobne zlecenie.** S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. A1–A6, PLAN-R01–R05, ograniczenia dowodowe/pomiarowe i ostrzeżenia zachowane; WPF poza rozwojem, problemy nienaprawione. Odbiór bez ponawiania regresji i operacji bazy roboczej/live KSeF/GUS; właściciel jawnie zlecił jeden commit i zwykły push. [Rejestr odbioru i ograniczenia](Stage6CAcceptance20261222.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy — poprawka S6C-AUD-R01: 2026-12-21.** Właściciel przyjął wynik niezależnego audytu 6C (6271/6271, dodatkowe 25/27, jedno blokujące Medium) i zlecił wyłącznie R01. Poprawka S6C-AUD-R01 zaimplementowana i zweryfikowana wykonawczo: **6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362, rzeczywiste React–API–SQL 39), 0 błędów/pominięć/flaky; **+24 do 6271/6271, +156 do formalnego baseline 6139/6139**. Dokładny zakres wyniku +1 jest sprawdzany przed resolve i zastosowaniem w reducerze; odmowa zachowuje cały Draft, dialog, zaznaczenie i rozstrzygnięcia. **R01 nie jest formalnie zamknięte, 6C i cały etap 6 nieodebrane; wymagany osobno zlecony niezależny reaudyt i decyzja właściciela.** Formalny baseline **6139/6139 pozostaje bez zmian**; próby audytowe nie zostały automatycznie doliczone. 6A/6B zamknięte, S6B-AUD-R03 otwarte Low poza zakresem bez naprawy, 4B-B Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. A1–A6, PLAN-R01–R05 i PLAN6C-R01–R04 zachowane; bez zmian backendu, HTTP, modelu, migracji, zależności, algorytmów finansowych i limitów. 6D/6E nierozpoczęte; bez rozwoju WPF, operacji bazy roboczej/produkcyjnej, live KSeF/GUS, commita/push i reaudytu we własnej sesji implementacyjnej. [Raport poprawki i dowody](../artifacts/stage6c-remediation/Stage6CRemediation20261221.md), [historyczny audyt](../artifacts/stage6c-audit/Stage6CIndependentAudit20261221.md). Wcześniejsze statusy poniżej są historią.

> **Decyzja właściciela 2026-12-20; status wykonania 2026-12-21:** niniejszy plan i C0–C6 zaakceptowane; zlecono implementację wyłącznie 6C. PLAN6C-R01–R04 wykonane: R01 — przegląd i zmiana całego zaznaczenia, także spoza bieżącej strony; R02 — jedno wspólne rozstrzygnięcie wielu powtórzeń, zwiększ/nowa/anuluj; R03 — widoczny postęp, anulowanie przed atomowym zastosowaniem całości; R04 — jawne potwierdzenie istnienia zapisanego produktu po błędzie LinkCreated, ponawianie wyłącznie powiązania. **Implementacja i weryfikacja zakończone: 6271/6271 (+132); 6C oczekuje na osobno zlecony niezależny audyt i decyzję właściciela, bez formalnego odbioru.** Formalny baseline nadal 6139/6139; 6D–6E nierozpoczęte. [Raport implementacji, macierze, ograniczenia i manifesty](../artifacts/stage6c-implementation/Stage6CImplementation20261221.md). Bez commita/push. Poniżej zachowano oryginalny plan przygotowany przed decyzją właściciela; historyczne zapisy o braku zgody na implementację nie zastępują późniejszego zlecenia.

# 6C — szczegółowy plan wykonawczy implementacji

Data: **2026-12-20**. Status: **analiza i przygotowanie zakończone; plan do zatwierdzenia, implementacja 6C nierozpoczęta**. Dokument uszczegóławia zaakceptowany zakres 6C. Nie jest implementacją, audytem ani formalnym odbiorem. Jedyną zmianą tej sesji jest niniejszy dokument.

## 1. Zweryfikowany punkt wejścia

| Kontrola odczytowa | Wynik |
|---|---|
| Gałąź, HEAD, lokalny master i lokalny origin/master | `master`, `ad5ef7052bb648250234f44e65fe191bacaf8f49` |
| Rzeczywisty origin/master | `git ls-remote --exit-code origin refs/heads/master`: ten sam hash |
| Katalog roboczy i staging przed analizą | Czyste, bez wpisów `git status --porcelain=v1 --untracked-files=all` |
| Formalny stan | Etapy 1–5 zamknięte; 6A zamknięte 2026-12-17, 6B zamknięte 2026-12-20; cały etap 6 nieodebrany |
| Formalny baseline | **6139/6139**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22 |
| Dodatkowe próby 6B | 27/27 poza baseline |
| Ustalenia | S6B-AUD-R01/R02 formalnie zamknięte; S6B-AUD-R03 otwarte Low, nieblokujące, poza 6B; 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące |

Nie wykonywano fetch, buildów, testów aplikacji, migracji ani odczytów/zapisów baz danych. Weryfikacja Git obejmuje rzeczywisty serwer, a nie tylko lokalną referencję. Bieżące zlecenie upoważnia do przygotowania 6C; historyczny zakaz rozpoczynania przygotowania w sesji odbioru 6B nie zastępuje nowego zlecenia. **Nie ma zgody na implementację 6C ani rozpoczęcie 6D/6E.**

Podstawa: [AGENTS.md](../AGENTS.md), [kontekst](XKSEF_CONTEXT.md), [analiza etapu 6](Stage6ProductCatalogAnalysis.md), [plan etapu 6](Stage6ProductCatalogImplementationPlan.md), [rejestr etapu](Stage6Acceptance.md), [odbiór 6B](Stage6BAcceptance20261220.md), [przygotowanie 6B](Stage6BImplementationPreparation.md). Uwzględniono końcowy [reaudyt 6B](../artifacts/stage6b-reaudit/Stage6BIndependentReaudit20261219.md), jego ograniczenia i wyniki przyjęte odbiorem. Raporty i surowe dowody pozostają historyczne; ta sesja ich nie powtarza i nie nadaje nowej akceptacji wcześniejszym pakietom.

Istotne ograniczenia podstawy: 27 dodatkowych prób 6B używało funkcji klienta i API/SQL przez fetch, bez renderowania przyszłych kontrolek 6C; istniejące 22 próby rzeczywistego React również nie zastępują dowodów nowego selektora. Pierwszy audyt powstał w rozmowie implementacyjnej, a reaudyt w osobnej rozmowie, lecz z tymi samymi bibliotekami/LocalDB i częściowo współdzielonymi fixture/pomocnikami — bez poświadczenia zewnętrznej niezależności organizacyjnej. Historyczny red sprawdzono z zachowanych artefaktów, bez ponownego uruchomienia starego backendu. Pomiary R05 wykazały maksimum 7 942 096 B żądania, około 29,9 MB odpowiedzi i 3,33 GB łącznych alokacji dużego profilu; nie dowodzą obsługi dowolnego zestawu maksymalnych pól ani SLA gotowego UI. Ograniczenia, próby pośrednie i ostrzeżenia opisane w rejestrze odbioru pozostają aktualne; przygotowanie 6C ich nie zamyka.

## 2. Cel i granica 6C

Rezultat użytkowy: w istniejącym formularzu React użytkownik świadomie wybiera produkty/usługi, wprowadza pozycje ręczne, tworzy produkt z pozycji, edytuje niezależne dane faktury i zapisuje je istniejącym protokołem 6B. Selekcja i tworzenie nie zapisują Draft automatycznie.

| W 6C | Poza 6C |
|---|---|
| Podpowiedzi w edytorze nazwy, wybór do konkretnego wiersza | Nowy silnik wyszukiwania, pobranie pełnej kartoteki do klienta |
| Dialog wielu produktów, jawna obsługa powtórzeń | Trwałe zaznaczenie całego katalogu, operacje masowe na produktach |
| Wspólny formularz create/edit/copy/fromLine; A3 i LinkCreated | Nowy niezależny formularz produktu lub nowy rejestr operacji |
| Atomowe akcje reducer/raw/revision, ochrona odpowiedzi i edytora | Przebudowa formularza, globalnej tabeli, autosave, lease, trwały magazyn Draft |
| Zachowanie snapshotów, kopii, ręcznych zmian i zapisu/GET | **6D:** compare, sygnalizacja zmian/dezaktywacji przy otwarciu, użytkowy Refresh pojedynczy/zbiorczy i propozycje cen w dialogu waluty |
| Regresja i pomiary odpowiednie do nowej integracji UI | **6E:** przekrojowa weryfikacja całego etapu, końcowe pomiary kompletnego 6A–6D i przygotowanie odbioru etapu |

Brak compare w 6C jest granicą zakresu. Nie pobierać aktualnych produktów wyłącznie dlatego, że otwarto fakturę. Przy wyborze obowiązuje aktywność produktu; historyczna pozycja pozostaje czytelna/edytowalna także po dezaktywacji i bez Products.Read. Nie dodać w 6C prowizorycznego mechanizmu wykrywania wszystkich nieaktywnych źródeł dokumentu.

WPF ma zerowy zakres rozwoju. Bez interpretacji prawa, datowych filtrów VAT, magazynu, rabatów globalnych, automatycznych kursów, pełnego kopiowania dokumentu, XML/PDF i wystawiania. S6B-AUD-R03 nie jest zadaniem naprawczym 6C; nie zmieniać obsługi 500/413 ani limitów przy okazji.

### 2.1. Powiązanie z zaakceptowanymi decyzjami i korektami planu

Poniższe warunki obowiązują bez ponownego zatwierdzania. Identyfikatory testów odsyłają do §10.

| Uzgodnienie | Zastosowanie w 6C i dowód |
|---|---|
| A1 | Zachować opcjonalny kod: trim/pusty→null, unikalność per tenant także dla nieaktywnych, bez rozróżniania wielkości liter; bez generatora. Powtarzalne nazwy/GTIN nie są identyfikatorem wyboru. C-F01, P01/P02 i regresja 6A |
| A2 | Zachować Products.Read/Write/ChangeActiveStatus i Inherit/Allow/Deny. Write nie obchodzi braku Read, ChangeActiveStatus nie zastępuje Write; uprawnienia katalogu niezależne od faktur. C-F10, P05/I02 |
| A3 | Ten sam formularz create/edit/copy/fromLine; kopia produktu nadal ma nowy ID, pusty kod i stan aktywny. Zapis produktu i Link niezależne od Draft; żadnego mapowania Select po create. C-F06, U05/P02/E03/E05 |
| A4 | Ręczny null, nowy katalogowy 1, istniejący null→1, zachowanie 0/ujemnej/ułamka i ilości duplikatu. C-F01/02/03/07, U01/U03/P03 |
| A5 | Pełne nadpisanie odpowiadających danych, także null; bez pytania. Zachowanie rabatu/daty/metody VAT i późniejszej ręcznej autonomii. C-F02/05/08, U01/U02/P04/E01 |
| A6 | Tylko nazwa trafia do treści pozycji; opis pozostaje w katalogu. §4.4, U01/E01 |
| PLAN-R01 | Przekazywać pełny kontekst źródeł z resolve, w tym publikacji i preferencji firmy/użytkownika oraz ich braku. Sama wersja produktu nie wystarcza. Konflikt źródeł obsłużyć bez podmiany wyniku. §5.3/7, U07/I02/E05 |
| PLAN-R02 | Korzystać z istniejących chronionych zapisów; bez zmiany kolejności poziomów blokad 1–7, TenantAuthorizationTransactions/VatSettingsService/SqlReferenceCatalog i gwarancji 3F. Brak planowanej zmiany backendu; P05/I02 i pełna regresja wyścigów/cofnięcia praw |
| PLAN-R03 | Zachować składanie grup Select/LinkCreated/Refresh/kopii/ręcznej edycji i istniejące zachowanie waluty. Nie zastępować całej sekwencji ostatnią częściową intencją; szczególny przypadek pełnego Select opisuje §5.3. U03/U08/P04/E04 |
| PLAN-R04 | CreateSource zawiera rzeczywisty rodzaj źródła, ID/wersję tam, gdzie dotyczy; serwer sprawdza aktualne prawa również przy replay, bez ponownego tworzenia na podstawie zmienionej faktury. §6.2–6.3, U05/U07/P05/E03/E05 |
| PLAN-R05 | Oprzeć integrację na istniejących pomiarach 6B, zmierzyć nowe koszty UI i transportu; nie przenosić końcowych prac 6E do 6C. §8, R05-C i zachowane źródło pomocnika pomiarowego |

Gwarancje S6B-AUD-R01/R02 pozostają dodatkową obowiązkową bramką: zamrożony stan chwili kopiowania i poprawna osiągalność receptur (§5.3, U03/E04), bez ponownego otwierania formalnie zamkniętych ustaleń.

## 3. Rzeczywista implementacja i miejsca integracji

Poniższe ustalenia pochodzą z odczytu kodu zaakceptowanego commita, nie wyłącznie z historycznego planu.

| Pliki istniejące | Jest obecnie | Konsekwencja dla 6C |
|---|---|---|
| `xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx` | Stabilny documentId, options/GET, bieżący stan w ref, leave guards, kontrola praw dokumentu, kontrolery, oczekiwanie na konwersje, `flushSync(stopEditing)` przed zapisem | Ponownie użyć bariery edytora i kontekstu. Dodać obsługę operacji produktowych do tej samej koordynacji |
| `formState.ts` | draft/revision/savedRevision/version, raw/invalid, automaticEmpty/touchedFields; ogólna akcja draft czyści raw według różnicy wartości; saved zastępuje cały draft tylko przy zgodnej revision | Potrzebne dedykowane akcje Select/Link/dodania/zwiększenia oraz konsumowanie metadanych po opóźnionym zapisie. Sam spread/proposal i ogólne draft nie wystarczą |
| `LineGrid.tsx`, `lineGridRows.ts`, `useLineGridLayout.ts` | Wirtualizacja, stabilne GUID, osobne Full Width Rows szczegółów, synchroniczny valueSetter, F2/Tab, pruning automatycznego wiersza na blur, obsługa fokusu | Selektor w kolumnie nazwy musi współpracować z tym cyklem. Nie identyfikować pozycji po rowIndex; panele przesuwają indeksy |
| `LineDetails.tsx` | Siedem pól indeks/GTIN/PKWiU/CN/PKOB/GTU/procedura, podstawa zwolnienia, ResizeObserver i reveal po ID | Zachować pola i nawigację. Akcja „Zapisz jako produkt” może być przyciskem w panelu, bez zajmowania kolejnych kolumn siatki |
| `products/ProductsPage.tsx` | Lista stronami i debounce 200 ms, wybór pojedynczy; **ProductDialog jest niewyeksportowaną funkcją w tym pliku** | Wydzielić tę samą implementację dialogu do modułu współdzielonego w obrębie features/products; nie pisać drugiego formularza |
| `products/ProductClient.ts`, `useProductDialog.ts` | list/get/options/save/status, model formularza i stabilne retry; save zwraca tylko Product, pomijając creationIdentity; ProductWrite nie ma CreateSource | Rozszerzyć typy klienta do istniejącego HTTP 6B i udostępnić pełny wynik create dla fromLine. Zachować zachowanie katalogowych wywołań save |
| `salesInvoices/productSources.ts`, `types.ts` | Typowane snapshoty/konteksty/kopie, writeDraft/calculationInput, duplicateDraftLine z niezależnym LineId receptury, OriginLineId i nowymi StepId; pruning receptur | Używać tych funkcji. Nie odtwarzać starej receptury identyfikowanej aktualnym LineId oryginału |
| `SalesApiClient.ts` | create/update używają writeDraft; preview/convert używają calculationInput; brak metody resolve | Dodać typowany klient resolve i walidację odpowiedzi. Snapshoty formularza nie są bezpośrednim dowodem w zapisie |
| `platform/session/RequestContext.ts`, `SessionProvider.tsx`, `BrowserSessionStore.ts`, `platform/api/ApiClient.ts` | Tenant/session generations, AbortSignal, assertCurrent/isCurrent, ochrona CSRF i weryfikacja sesji; session nie przechowuje granularnych Products.* | Korzystać z tej platformy. Nie wywodzić Products.Write z samej roli Admin |
| `xKsef.Contracts/{Products/ProductContracts,SalesInvoices/ProductSourceContracts}.cs` | CreateSource, ProductResult z CreationIdentity; request resolve z PriorContexts/PriorCopySources; proposal, selection, RequiresTaxSelection | Istniejące kontrakty wystarczają do projektowanych przepływów |
| `xKsef.Infrastructure/Products/{ProductRepository,SalesInvoiceProductSources}.cs` | Serwerowe list/get i resolve, kontrola źródła, aktywności, wersji i praw; create/retry i LinkCreated | Nie przenosić resolvera do React. Wyświetlany ProductDto nie zastępuje resolve |

`ProductQuery` ma q/active/kind/sort/descending/page/pageSize. **Nie ma parametru currency ani oddzielnego endpointu podpowiedzi.** Lista zwraca ProductDto z cenami; walutę prezentacji wybiera klient z otrzymanych cen. Wyszukiwanie serwera obejmuje Contains po nazwie/kodzie/GTIN z rankingiem dokładnego kodu/GTIN i prefiksu, następnie sortowanie oraz Id. Nie obiecywać wyłącznie wyszukiwania prefiksowego na podstawie dawnego planu. `ProductClient.list` egzekwuje stronę do 100; dla podpowiedzi wystarczy pageSize=20.

## 4. Zachowane wymagania i projekt UX

### 4.1. Macierz zachowań

| ID | Wymaganie 6C / decyzja | Zachowanie |
|---|---|---|
| C-F01 | Ręczny wiersz; A1/A4/A5 | Ręczny tekst jest pełnoprawny. Brak SourceProductId nie jest błędem. Samo podobieństwo nazwy/indeksu/GTIN do katalogu niczego nie przypisuje; indeks nadal opcjonalny |
| C-F02 | Wybór do wiersza; A4–A6 | Jawny wybór uruchamia Select. Tak samo w pustej i wypełnionej pozycji, również ponowny wybór tego samego ID. Bez pytania o nadpisanie, porównania i checkboxów pól |
| C-F03 | Nowe pozycje z dialogu | Nowe GUID i ilość 1; kolejność dodania stabilna według kolejności jawnego zaznaczenia. Nie zastępować heurystycznie dowolnego pustego ręcznego wiersza; wybór do niego jest osobnym C-F02 |
| C-F04 | Powtórzenie przy dodawaniu; plan §8.4 | Gdy SourceProductId już występuje: zwiększ ilość wskazanej pozycji / dodaj nową / anuluj. Przy wielu dopasowaniach wybór konkretnej pozycji po ID. Nie dotyczy Select do wskazanego wiersza |
| C-F05 | Ręczna edycja po wyborze | Nazwa/cena/VAT i inne wartości mogą różnić się od baseline. Nie odpinać źródła, nie przesuwać snapshotu i nie wymuszać ponownej równości z produktem |
| C-F06 | Produkt z pozycji; A3 | Edytowalny prefill we wspólnym formularzu; niezależny POST produktu, potem LinkCreated. Żadne edytowalne pole linii nie zmienia się wskutek linkowania, także null ilości, VAT, cena i kwalifikacje |
| C-F07 | Kopie i usunięcie | Zachować chwilę kopiowania, ręczne wartości i ilość; nowy GUID. Wykorzystać zamrożone receptury R01 i osiągalność R02; usunięcie ostatniej kopii nie pozostawia zależności blokującej fakturę |
| C-F08 | Zapis/ponowne otwarcie | Jedynie istniejący zapis Draft utrwala dane; GET nie ponawia komend, nie aktualizuje katalogu i nie uruchamia nowych resolverów dla zachowanych źródeł |
| C-F09 | Nieaktywność i wersje | W nowym wyborze tylko aktywny produkt. Dezaktywacja/edycja między listą a resolve lub zapisem daje obsługiwany konflikt. Historyczne dane faktury pozostają autonomiczne |
| C-F10 | Prawa i tenant | Nowy Select: prawa odczytu/edycji faktury i Products.Read; create/link dodatkowo Products.Write. Zwykła edycja/kopia zapisanej linii działa bez Products.Read |
| C-F11 | Edytor i szczegóły | Ostatnia wartość aktywnej komórki jest rozstrzygnięta przed operacją; zachowany raw pól nieobjętych wyborem, rozwinięcia, fokus, wirtualizacja i leave guards |
| C-F12 | Wyścigi i retry | Spóźniony wynik nie nadpisuje nowszej edycji/wyboru, innego dokumentu, waluty, tenanta lub sesji; niepewny POST nie tworzy drugiego produktu |

### 4.2. Podpowiedzi w nazwie

Rozszerzyć istniejący edytor nazwy; poza edycją nazwa pozostaje zwykłym tekstem faktury. Podpowiedzi pobierać po krótkim debounce, z limitem q=200 i pageSize=20, active=active. Otwarcie nowej listy nie zmienia dirty/revision. Pokazywać nazwę, indeks albo „bez indeksu”, GTIN/jednostkę, typ i cenę w walucie dokumentu z netto/brutto albo „brak ceny”. VAT produktu prezentować jako jego domyślność / „dziedzicz”; nie wyliczać efektywnego VAT dla każdego wyniku po stronie klienta ani odpytywać resolvera per podpowiedź.

Strzałki zmieniają aktywną opcję, Enter wybiera dopiero jawnie wskazaną opcję; sam wpisany tekst plus Enter bez wskazania pozostaje ręczną edycją. Tab nie wybiera produktu automatycznie. Escape najpierw zamyka podpowiedzi; dalsze anulowanie edytora zachowuje dotychczasowe zachowanie siatki. Kliknięcie opcji nie może wcześniej utracić identyfikatora wiersza przez blur. Dostępne nazwy, combobox/listbox, aria-expanded/controls/activedescendant, status ładowania i brak wyników; nie opierać wskazania wyłącznie na kolorze.

Przycisk w obrębie selektora otwiera dialog pojedynczego wyboru dla tego LineId; przycisk **„Wybierz produkty”** nad siatką otwiera tryb dodawania wielu pozycji. Nie zmieniać istniejącego dwukliku nazwy/wiersza w niejawne przypisanie produktu; zachować obsługę szczegółów. Nie przepisywać na produkty lokalnego filtrowania pełnej listy z BuyerLookup — można wykorzystać wzorzec klawiatury, nie jego źródło danych.

### 4.3. Dialog i duża kartoteka

Użyć AG Grid Community i wzorca obecnego dialogu produktu/kontrahenta, z serwerowymi stronami, q i filtrem typu. W trybie wyboru oferować aktywne produkty; administracyjne przeglądanie/reaktywacja nieaktywnych pozostają w kartotece. Strona 50, maksymalnie 100, bez pobierania całej firmy. Zaznaczenie wyłącznie jawnych ID w pamięci otwartego dialogu, również po zmianie strony/wyszukiwania; licznik i możliwość usunięcia zaznaczenia. Bez „zaznacz wszystkie wyniki w bazie”. Zamknięcie lub zmiana kontekstu zeruje tę sesję wyboru.

Tryb docelowego wiersza stosuje jeden produkt; brak dialogu nadpisania. Tryb wielu produktów ma akcję „Dodaj wybrane”, wynikającą z wielokrotnego wyboru, oraz wymagane decyzje o powtórzeniach. Decyzje zebrać przed mutacją Draft. Przy przekroczeniu miejsca do 10 000 pozycji pokazać ograniczenie i pozostawić wybór do zmniejszenia; nie dodać po cichu pierwszych N.

Rozstrzygnięcia do 200 elementów w paczce. Większy wybór dzielić na porcje i stosować lokalnie **jedną transakcją reducera po uzyskaniu całego poprawnego wyniku**. Błąd/anulowanie którejkolwiek porcji pozostawia Draft bez częściowego dodania. Listę wyboru zachować do korekty. Ten atomowy model jest szczegółem wykonawczym spójnego zastosowania jednego zatwierdzonego wyboru, nie nową operacją bazową.

Przy zwiększeniu ilości: null→1, inaczej dokładne +1 w skali 6 z kontrolą zakresu, przy użyciu Exact/inputDecimal, nigdy JS Number. Zachować cenę, VAT, rabat, źródło i wszystkie pozostałe wartości; bez Select/Refresh i bez pobierania świeżej ceny. Niepoprawny raw ilości lub przekroczenie zakresu uniemożliwia tę konkretną operację; użytkownik może poprawić ilość albo wybrać nową pozycję. Nie zastępować niepoprawnego tekstu poprzednią sparsowaną liczbą.

### 4.4. Mapowanie Select

Źródłem propozycji jest backend `ProductSourceMapping.Propose` przez resolve. Klient stosuje jawną macierz, zamiast własnego resolvera lub scalania `nowe ?? stare`.

| Grupa | Po wyborze |
|---|---|
| Nazwa | Product.Name → line.Description; Product.Description nigdy nie trafia do treści/snapshotu linii |
| Indeks/jednostka/GTIN/PKWiU/CN/PKOB/GTU/procedura | Zastąpienie także null; adaptacja istniejących wire enumów zgodnie z kontraktem, bez Number dla danych finansowych |
| VAT/podstawa | Propozycja resolvera, właściwe taxTreatment, tryb/treść/rodzaj/pochodzenie; atomowo i według Inherit/None/Explicit |
| Cena | Kwota i Net/Gross razem; cena 0 pozostaje 0; brak wpisu w walucie faktury → UnitPrice=null, dotychczasowy PriceBasis zachowany |
| Annex15 | Propozycja istniejącego adaptera; bez kopiowania cudzego potwierdzenia/audytu i bez DeterministicRule |
| Ilość | Dotychczasowa nie-null, w tym 0/ujemna/ułamek; null→1. Dla nowego katalogowego wiersza 1 |
| Rabat/data/metoda VAT/inne pola bez odpowiednika | Bez zmian; nie zmniejszać rabatu dlatego, że nowa cena jest niższa |
| Metadane | Snapshot i SourceProductId z odpowiedzi, kontekst oraz zweryfikowany krok żądania; źródło faktury nie jest kopią ProductDto |

Gdy `requiresTaxSelection=true`, nie przyjmować starego VAT pozycji jako świadomego wyboru. W przejściowym stanie selektora użytkownik wskazuje dostępny kod jawnie, po czym następuje ponowny resolve z explicitTaxCode. Do tego czasu propozycja nie jest zatwierdzonym poleceniem w Draft. Anulowanie pozostawia wiersz bez zmian. Nie dodawać sentinela ani nullable TaxCode do kontraktu; brak technicznie reprezentowalnego wyboru nie jest oceną podatkową. Gdy problemem jest tylko brak ceny, poprawny Draft z null ceną nadal można zachować.

W istniejącej fakturze ponowny Select tego samego produktu również świadomie ustanawia nowy pełny baseline. Nie wymaga poprzedzającego compare/Refresh z 6D.

## 5. Stan formularza, komendy i odpowiedzi asynchroniczne

### 5.1. Bariera operacji i ochrona pustego wiersza

Przed zatwierdzeniem Select/Link, otwarciem prefill, kopią/usunięciem powiązanej pozycji i zapisem używać jednej formowej bariery: `flushSync(stopEditing)` → zakończenie oczekujących konwersji → odczyt **current.current**, nie starej closure. Nie rozwiązywać tego timerem ani późnym onCellValueChanged. Nie pozwolić, aby valueSetter po zastosowaniu propozycji jeszcze raz zapisał dawny tekst zapytania. Interakcje podpowiedzi nie mogą wpadać w obsługę Tab/dwukliku szczegółów.

Automatyczny pusty wiersz może być usuwany przez queueMicrotask(pruneAutomatic) podczas blur. Rozpoczęcie wyboru do tego wiersza musi ustanowić krótkotrwałą ochronę jego ID przed pruning, zanim edytor straci fokus. Sukces usuwa go z automaticEmpty. Anulowanie zwalnia ochronę i zachowuje istniejące reguły usuwania rzeczywiście pustego automatycznego wiersza. Nie oznaczać całego dokumentu jako zmienionego samym otwarciem selektora; nie przywracać wiersza świadomie usuniętego w trakcie żądania.

### 5.2. Dedykowane akcje reducera

Zaprojektować typowane akcje dla zastosowania jednego/zbioru Select, LinkCreated, zwiększenia ilości, kopiowania/usunięcia wraz z metadanymi UI oraz potwierdzenia zapisu ze wskazaniem wysłanej rewizji/obrazu. Nazwy robocze, nie istniejący kod.

Akcja otrzymuje oczekiwaną revision/version/document identity oraz ID operacji wyboru. Sprawdza je również reducer, a nie tylko callback. Sukces zmienia pola i metadane atomowo, revision zwiększa raz, nie rusza savedRevision. Sam request, przejście stron, błąd lub anulowanie nie zmienia revision. TouchedFields nie blokuje A5; po zastosowaniu odpowiednie pola mają stan zgodny ze świadomą akcją, a późniejsza edycja ponownie stan ręczny.

Raw/invalid usuwać **według zestawu pól nadpisanych**, również gdy sparsowana nowa cena jest równa starej — obecne porównanie wartości w ogólnej akcji draft nie usunie wtedy np. niepoprawnego raw ceny. Zachować raw ilości, rabatu i innych wierszy. Ilość null→1 może wyczyścić jedynie poprawny pusty raw tej ilości; błędny tekst ilości pozostaje widoczny i blokuje zapis przez istniejący invalid/calculationDraft. Link nie czyści żadnego raw ani potwierdzenia. Przy kopii przenieść powiązany raw/invalid pól liczbowych do nowego ID, aby nie udawać poprawnej liczby zamiast skopiowanego niepoprawnego tekstu; oryginał zachowuje swój stan. Usunięcie porządkuje tylko klucze usuniętej pozycji i istniejące additionalDescriptions.lineId.

### 5.3. Protokół 6B i zamrożone kopie

Wprowadzić w module klientowskim czyste przygotowanie wejścia resolve i zastosowania wyniku, z testami:

1. Dla niezapisanego dokumentu `invoiceId/invoiceVersion=null`; stabilny documentId formularza nie udaje istniejącej faktury. Dla zapisanego dokumentu przekazywać aktualny ID i wersję serwerową, także przy nowej lokalnej linii.
2. LineId pozostaje stabilne; żądanie ma ProductId i wersję z wybranego wyniku list/get. Przekazywać tylko pola wejściowego DTO linii. Nie wysyłać UI raw/invalid ani udawać, że JSON snapshotu stanowi zaufane źródło.
3. Do paczki dołączyć wymagane PriorContexts i zamrożone PriorCopySources: domknięcie zależności od linii tej paczki oraz konteksty wszystkich przesyłanych kroków. Nie dołączać całej dużej faktury do każdego requestu. Sprawdzać brak utraconego rodzica, kontekstu lub pochodzenia przy kopii z usuniętego źródła.
4. Odpowiedź sprawdzić przed zmianą Draft: komplet i unikalność LineId, powiązanie pozycji z żądaniem i produktem, kontekst i identyfikatory kroków, wersje/formaty, flagę RequiresTaxSelection i typy wire danych. Błędna odpowiedź to kontrolowany błąd; nie częściowe zastosowanie. Nie wyliczać własnych digestów ani źródeł VAT w przeglądarce.
5. **Pełny nowy Select zastępuje wszystkie grupy.** Można reprezentować go nowym pełnym krokiem zamiast niepotrzebnego prefiksu komend tej linii i znieść jej dawną krawędź CopySourceLineId. Wymaga to zachowania wszystkich osobnych, zamrożonych receptur nadal potrzebnych kopiom. Nie modyfikować współdzielonej receptury, jej OriginLineId ani treści jej kroków. Takie przygotowanie lokalnego nowego żądania nie zmienia serwerowego protokołu, starszych hashy ani zamrożonego requestu niepewnej operacji. Dowód obowiązkowy: kopia A pozostaje A, podczas gdy oryginał świadomie wybiera B, również przy nieaktualnym A bez innych zależności. Nie stosować reguły „ostatnia intencja” do częściowych grup Refresh; zachować pełną obsługę sekwencji 6B w istniejącym transporcie.
6. LinkCreated zachowuje wartości i potrzebną sekwencję źródeł, nie korzysta z mapowania Select. Zachować gotową obsługę częściowych baseline 6B, nawet gdy 6C nie udostępnia użytkowego Refresh.
7. Duplikowanie zawsze przez duplicateDraftLine: nowe ID, głęboka kopia kroków, niezależna receptura i poprawne współdzielenie tylko niezmiennego stanu. WriteDraft nadal odpowiada za projekcję transportu i pruning R02; nie dodawać drugiego rozbieżnego algorytmu grafu w komponencie.

Porządkować wyłącznie nieużywane konteksty po sprawdzeniu wszystkich linii i receptur. Nie gubić kontekstu nadal używanego przez kopię. Zachować istniejące ograniczenia: 32 kroki na deklarację, do 2000 kontekstów, do 10 000 receptur i do 10 000 rzeczywistych linii. Osiągnięcie limitu ma prowadzić do czytelnego komunikatu technicznego i jawnego zapisu/korekty, bez autosave, obcinania historii albo podnoszenia limitów. Żaden housekeeping nie modyfikuje payloadu oczekującego identycznego retry.

### 5.4. Kontekst, konkurencyjne operacje i zapis

Każda asynchroniczna operacja wiąże RequestSnapshot, dokument, LineId/listę ID, revision, serwerową version, walutę i rosnący identyfikator intencji. Zmiana sesji/tenanta (także A→B→A), trasy, usunięcie wiersza, nowa intencja lub inna revision unieważnia odpowiedź. Używać AbortController i niezależnej kontroli aktualności po await; AbortSignal nie dowodzi, że serwer nie wykonał mutacji. Nie przywracać fokusu do poprzedniego kontekstu lub nieistniejącej komórki.

Wybór nie może ścigać się z zapisem i konwersją ceny. Na czas wysłanego zapisu blokować rozpoczynanie/zastosowanie **nowych operacji źródłowych**, w tym kopii tworzącej komendy. Nie blokować z tego powodu całej dotychczasowej ręcznej edycji nagłówka i danych faktury. Zapis czeka na zakończenie albo jawne anulowanie wcześniejszego zastosowania wyboru; nie zapisuje połowy paczki. Zachować obecne retry faktury z zamrożonym OperationId/payloadem. Przy nieustalonym wyniku lub konflikcie wersji nie podmieniać automatycznie wersji kontekstu i nie wydawać nowych źródeł na domniemanym stanie dokumentu.

Obecna akcja saved przy nowszej revision zachowuje lokalny Draft — to poprawne dla ręcznej edycji, lecz wymaga dopracowania konsumpcji komend produktu. Po odpowiedzi dla wysłanej rewizji:

- przy zgodnej revision przyjąć cały serwerowy Draft jak dotychczas;
- przy nowszej revision zachować ręczne wartości, raw/invalid i dirty, zaktualizować version i savedRevision wyłącznie dla wysłanej rewizji; dla nadal istniejących wysłanych linii przyjąć kanoniczne metadane produktu i skonsumować tylko wykonane instrukcje;
- referencje VAT/podstawy/currency scalać wyłącznie, gdy odpowiadające wartości i intencje nie zmieniły się względem wysłanego obrazu; nie nadawać starego pochodzenia nowemu ręcznemu wyborowi;
- nie przywracać usuniętych linii ani nadpisywać dodanych ręcznie; posprzątać tylko konteksty/receptury bez pozostałych zależności. Po kolejnym zwykłym PUT nie wykonywać ponownie już skonsumowanego Select.

To lokalne uzgodnienie wyniku istniejącego zapisu, nie automatyczny merge konfliktu RowVersion ani nowe zachowanie backendu. Ma mieć testy opóźnionej odpowiedzi z równoczesną edycją nazwy, ilości, VAT, nabywcy, usunięciem linii i dodaniem ręcznej pozycji. W razie niemożności jednoznacznego dopasowania nie zgadywać — zachować dane i obsłużyć konflikt istniejącą ścieżką.

## 6. Wspólny formularz i tworzenie z pozycji — A3

### 6.1. Wydzielenie bez regresji 6A

Przenieść istniejący ProductDialog z ProductsPage do współdzielonego pliku `features/products/ProductDialog.tsx` (ścieżka proponowana). Strona nadal używa tej samej implementacji create/edit/copy. Zachować walidację indeksu/cen/podstaw, historyczne wartości, prawa, konflikt wersji, świadome wczytanie aktualnych danych, klawiaturę i przywracanie fokusu przez useProductDialog. Nie zmieniać aktywności przez zwykły PUT.

Dodać typowany wariant otwarcia fromLine i wynik zapisu `{current,replayed,creationIdentity}`. Dla dotychczasowych wywołań katalogu zachować obecny publiczny wynik save albo zastosować mały adapter; nowa metoda pełnego wyniku nie może obchodzić mutationResponse ani klasyfikacji nieustalonego skutku 6A.

### 6.2. Jawny prefill i źródło

| Element | Zasada |
|---|---|
| Nazwa, indeks, jednostka, identyfikatory/klasyfikacje/procedura | Z aktualnych wartości linii po barierze edytora, głęboko skopiowane; indeks edytowalny, może wymagać usunięcia/zmiany przy kolizji, bez generatora |
| Typ | Edytowalny start Product, bez wnioskowania towar/usługa z nazwy lub klasyfikacji |
| Opis katalogowy | Pusty/null; nazwa pozycji nie staje się równocześnie opisem produktu |
| Cena | Bieżąca UnitPrice przed rabatem i bieżący PriceBasis, wyłącznie waluta dokumentu; null → brak wpisu. Zero pozostaje zero; nie kopiować pełnego cennika źródła |
| Błędny raw ceny / cena ujemna | Nie użyć ukradkiem wcześniejszej poprawnej wartości. Pokazać treść wymagającą poprawy w polu ceny produktu; Produkt ma techniczny zakres nieujemny/22,8. Błędy innych pól faktury pozostają w fakturze |
| VAT i podstawa | Faktyczny kod linii; konkretna treść podstawy jako Explicit z rzeczywistym rodzajem/ID, świadomy brak jako None, nierozstrzygnięte dziedziczenie zgodnie z jego trybem. Użytkownik może zmienić tryb i treść. Serwer ustala pochodzenie; klient nie wysyła własnych snapshotów jako dowodu |
| Annex15 | Mapowanie jawnej wartości Unknown/No/Yes na dane produktu; bez potwierdzeń, reason, cudzych aktorów/czasów i automatycznej klasyfikacji |
| Ilość/rabat/metoda VAT/data/numery faktury | Nie są danymi produktu, nie wchodzą do prefill |

Dla linii istniejącej w ostatnim serwerowym obrazie faktury użyć `SavedInvoiceLine` z ID/LineId i aktualną wersją dokumentu. Dotyczy również zapisanej linii później lokalnie edytowanej: prefill jest edytowalny, a zachowanie dawnych referencji weryfikuje serwer na zgodnych wartościach. Przypadek zapisanej podstawy dziedziczonej zachowującej historyczne pochodzenie ma już test `ProductSources6BContextualPrefillKeepsActualInheritedBasisProvenance` i wymaga testu ścieżki React.

Dla nowego Draft albo nowej lokalnej linii zapisanej faktury użyć `LocalLine`: LineId, bez fikcyjnego InvoiceId/wersji w CreateSource. Samo istnienie documentId w formularzu nie zmienia rodzaju źródła. Nie zapisywać faktury dla uzyskania SavedInvoiceLine.

### 6.3. POST, wynik niepewny i LinkCreated

Zamrozić pierwszy payload i ProductId; zapis produktu jest samodzielny. Sukces POST/identycznego retry dostarcza Current i CreationIdentity. Dopiero wtedy resolve LinkCreated dla tego samego LineId oraz prawidłowego dokumentu i kontekstu. Użyć identity, aktualnej zwróconej wersji i sprawdzonej odpowiedzi. Nie uruchamiać Select i nie zapisywać Draft. Link zachowuje wszystkie lokalne wartości i kwalifikacje, również gdy produkt ma inną nazwę/cenę/VAT po edycji prefill.

Przy utracie odpowiedzi/niepewnym skutku przechować niezmienny payload w kontrolerze żywego przepływu; ponowić wyłącznie ten sam POST i ID. Nie uznawać ogólnego 500/502/503, niepoprawnej odpowiedzi 2xx albo post-COMMIT 403 za pewny brak zapisu. Rozszerzać białą listę potwierdzonych odmów klienta tylko o rzeczywiste kody 6B sprawdzone z backendem i testami; nie oznaczać każdego 409/403 jako bezskutecznego. Nie dodawać trwałego magazynu sesji/Draft ani obietnicy odzyskiwania po zamknięciu procesu przeglądarki.

Jeżeli produkt zapisano, a LineId usunięto, kontekst/revision zmieniono, dokument zapisano w międzyczasie lub link odmówił: produkt pozostaje w katalogu, faktura bez linku i bez utraty wartości. Podać jednoznaczny komunikat „Produkt zapisano; nie powiązano z pozycją” i możliwość ponowienia wyłącznie właściwego etapu po sprawdzeniu kontekstu. Nie powtarzać create z nowym GUID; nie podpinać po nazwie do innej linii. Po zmianie/dezaktywacji produktu backend może odmówić LinkCreated mimo replay create — nie omijać tego przez podszycie Select. Zamknięcie/anulowanie formularza przed zapisem nie zmienia linii; usunięcie Draft nigdy nie usuwa zapisanego produktu.

## 7. Prawa, błędy i stany UI

Nie dodawać endpointu praw ani uprawnień wynikających wyłącznie z roli. Małe pierwsze list(q/pageSize) może ustalić Products.Read przez rzeczywisty wynik i canWrite z ProductPage; w obrębie bieżącego kontekstu współdzielić ten odczyt z selektorem. Listy po 403 katalogu wyczyścić i zamknąć operacje katalogowe, pozostawiając odczytane snapshoty i ręczny dokument. ApiClient rozpoznaje Products.* w ProblemDetails.permission — zachować ten mechanizm. 401/weryfikacja sesji lub rzeczywista utrata tenanta korzysta z istniejącego BrowserSessionStore. Możliwości UI są podpowiedzią; backend ponownie autoryzuje każdą operację.

| Stan/odpowiedź | Zachowanie |
|---|---|
| Brak Products.Read | Ręczne wiersze, historia i zachowane źródła pozostają; nowe wybory/tworzenie niedostępne, bez żądania produktu dla każdej linii |
| Read bez Write | Select dostępny zgodnie z prawami faktury; fromLine niedostępne. ChangeActiveStatus nie zastępuje Write |
| Brak edycji faktury/Approved | Dane dokumentu czytelne zgodnie z Read; brak nowych operacji produktowych, nawet jeśli katalog można edytować osobno |
| Loading/brak wyników/pusta kartoteka | Status, nadal dostępna ręczna nazwa; brak automatycznego POST, przypisania lub kasowania danych |
| 400 / pola formularza produktu | Komunikat techniczny przy odpowiednim polu, fokus na błąd; nie zaokrąglać i nie ucinać |
| 404 produktu/źródła | „Nie istnieje lub jest niedostępny”; nie ujawniać innego tenanta, zachować Draft i wybór do korekty |
| 409 źródła/preconditions/nieaktywność | Zachować lokalne dane; jawnie ponowić odczyt/wybór. Nie aktualizować reszty faktury i nie podmieniać wersji automatycznie |
| 409 indeksu/wersji produktu | Istniejące reguły dialogu 6A; indeks jako błąd pola, lokalny formularz zachowany |
| RequiresTaxSelection | Jawny wybór kodu przed zatwierdzeniem propozycji, zgodnie z §4.4; bez komunikatu sugerującego interpretację podatkową |
| Timeout/błąd sieci resolve | Brak mutacji Draft, możliwość jawnego powtórzenia przy aktualnym kontekście |
| Niepewny POST produktu | Zamrożony identyczny retry; przy udanym create i błędzie linku oddzielić oba rezultaty |

Każda wiadomość dotyczy właściwego dialogu/wiersza. Nie logować requestów zawierających dane klienta w konsoli produktu, nie pokazywać SQL. Nie dodawać potwierdzenia nadpisania A5 pod pozorem obsługi błędu. Dotychczasowe potwierdzenia wyjścia i zmiany waluty zachować.

## 8. Backend, kontrakty, baza i wydajność

**Plan bazowy: brak zmian backendu, publicznych kontraktów HTTP, modelu danych, migracji i zależności.** Braki typów TypeScript nie są brakami API 6B. Dodać klientowskie typy CreateSource/ProductResult/ResolveRequest/ResolveResponse oraz ich walidatory; nie zmieniać przy okazji formatu snapshotu 1, historii 2, fa3-model-v3 ani hashy v1–v4/product-create-v1/v2.

Wykorzystać GET list/get/options, POST produktu i POST `/api/sales-invoices/product-selections/resolve`; save/GET faktury jak obecnie. Nie tworzyć osobnego endpointu create-from-line, DELETE, compare ani zapisu pozycji. Nie dopisywać cen po walutach do SQL modelu faktury; snapshot 6B już zawiera wybraną cenę/baseline.

Lista zwraca obecnie pełne ceny i opis ProductDto na stronę. Nie przedstawiać jej jako lekkiej projekcji autocomplete z ceną jednej waluty. Zacząć od pageSize=20 i ograniczonego czasu życia wyników; zmierzyć rzeczywisty payload przy produkcie z dużym cennikiem, nie zakładać, że ma trzy ceny. Ewentualna zmiana projekcji backendu wymaga najpierw dowodu problemu i osobnego opisu wpływu na zgodność, prawa i testy. Nie zakłada się jej w tym planie ani nie projektuje nowego API na zapas.

Resolve ma maksymalnie 200 pozycji/paczkę i domyślny limit kontrolera faktur **4 000 000 B**, nie 8 MB. Dlatego istotne jest domknięcie tylko potrzebnych receptur/kontekstów z §5.3 oraz pomiar bajtów rzeczywistego żądania. Dalszy podział na porcje nie może odcinać rodziców kopii; pojedynczego przekroczonego, nieredukowalnego grafu nie obcinać ani nie wysyłać w pętli retry — pokazać ograniczenie techniczne. Create/PUT/save-and-approve nadal **8 000 000 B**, produkt **256 000 B**, maksimum linii 10 000. Nie naprawiać R03 przez podniesienie tych limitów.

Nie wykonywać resolve/get per komórka lub każdorazowe renderowanie; żądania tylko po wyszukaniu/świadomym wyborze, paginowane i anulowalne. Zaznaczenie i lookupy trzymać w mapach/zbiorach po ID, bez pełnego katalogu w pamięci. Wyniki/stany spoza bieżącej generacji usuwać. Zachować istniejący worker kalkulatora, wirtualizację i 520-pikselowy obszar pozycji; nie materializować DOM 10 000 wierszy. Nie przebudowywać globalnie siatki z powodu lokalnej integracji selektora.

Pomiary 6C mają objąć liczbę requestów, ich bajty i porcje, czas lokalnego zastosowania i kalkulacji, responsywność/scroll, renderowane wiersze, pamięć żywego formularza i koszt dużych cen. Zestawić z dowodami R05 i obecnym zachowaniem 10000 pozycji. To test nowego UI 6C, nie uruchomienie pakietu 6E ani deklaracja SLA.

## 9. Podział prac i zależności

Nazwy nowych plików poniżej są proponowane. Istniejące ścieżki i pisownię `xKesf.Application`, `Persistance` zachować.

| Krok | Praca i główne pliki | Zależność / wynik do weryfikacji |
|---|---|---|
| C0 — kontrakty zachowań | Zamrożone fixture istniejących DTO i macierzy A4–A6, przypadki kopii, raw i odpowiedzi zapisów; ustalenie asercji biznesowych | Start po osobnym zleceniu implementacji. Zero zmiany API; testy opisują wynik, nie tylko kształt helpera |
| C1 — klient i wspólny formularz | ProductClient, wydzielenie ProductDialog z ProductsPage, rozszerzenie wyniku create i CreateSource; nowy ProductSelectionClient albo metoda SalesApiClient; typy | C0; stare create/edit/copy/permissions/retry katalogu przechodzą, nowe DTO odpowiadają C# 6B |
| C2 — stan i protokół | formState, productSources, czyste adaptery mapowania/prefill/resolve i kontroler operacji; akcje z guardami, zależności receptur, raw, saved merge | C0/C1 typy; jednostkowe dowody R01/R02, pełnego Select, niezmienności Link i opóźnionego zapisu |
| C3 — wybór do wiersza | LineGrid i nowy ProductLookup/editor, popup, bariera edycji, ochrona automaticEmpty, powrót fokusu | C1+C2; ręczny tekst i klawiatura pozostają, rzeczywisty Select działa bez pytania |
| C4 — dialog wielu i powtórzenia | Proponowany ProductPickerDialog, kontrolowane strony/zaznaczenie, wybór celu zwiększenia ilości, porcje i pojedynczy commit reducera | C1+C2; działa z istniejącą siatką bez globalnej przebudowy, all-or-none i limit 10000 |
| C5 — produkt z pozycji | LineDetails/akcja fromLine, wspólny ProductDialog, ProductClient i kontroler create→LinkCreated, komunikaty niepewnego skutku | C1+C2, po stabilizacji barier C3; brak POST/PUT Draft i brak nadpisania linii |
| C6 — spięcie i regresja | SalesInvoiceForm/save, kopiowanie/usuwanie, błędy i permissions, CSS istniejących dialogów, testy browser/API/SQL i pomiary | C3–C5; pełna macierz i końcowy raport, zatrzymanie przed 6D |

Nie usuwać publicznych metod lub właściwości bez sprawdzenia użyć. Wydzielenie dialogu nie uzasadnia przepisywania panelu uprawnień ani zmiany architektury. W razie potwierdzonej konieczności zmiany istotnego kontraktu, limitu lub zachowania biznesowego przedstawić konkretną rozbieżność właścicielowi, zamiast realizować ją w ramach „refaktoryzacji”.

## 10. Macierz testów i dowodów

Obecny Vitest pracuje w środowisku **node**, obejmuje `*.test.ts`; repozytorium nie ma w tym celu Testing Library/jsdom ani runnera Playwright CT. Nie zakładać dodania zależności. Czyste funkcje/reducer/klient testować Vitest; **zachowanie komponentów React w przeglądarce** testować standardowym Playwright na istniejących trasach z kontrolowanym API. Są to testy komponentów w integracji ekranu, nie deklaracja izolowanego mount przez nieistniejący runner. Rzeczywiste przejścia utrwalania mają osobny zestaw React–API–SQL. Nie dodawać produkcyjnych tras demonstracyjnych tylko dla testów.

| Grupa / wymagania | Test i oczekiwany dowód |
|---|---|
| U01 — C-F01/02/03; A4–A6 | Vitest adapter/reducer: pusty/wypełniony wiersz, null/0/ujemna/ułamek ilości, brak ceny/zero/Net/Gross, wszystkie katalogowe null, rabaty Percent/Amount/UnitAmount i data/metoda VAT bez zmian. Nazwa bez opisu; literalne oczekiwania pól, nie wynik drugiego wywołania tego samego mappera |
| U02 — C-F05/11 | raw ceny błędny i równa parsowana nowa cena; raw ilości/rabatu oraz innych wierszy zachowany; touched nie blokuje Select; Link nie czyści raw/kwalifikacji; prawidłowe revision/savedRevision i calculationDraft |
| U03 — C-F07; R01/R02 | A→kopia→B; kopia kopii; ręczne zmiany rodzeństwa; kopia po istniejącym partial Refresh; B Select na kopii bez utraty A u rodzeństwa; usunięcie oryginału/ostatniej kopii; nadal potrzebny graf zachowany, nieprawidłowy nie jest cicho ukrywany. Nie mutować wejścia, snapshotów, zamrożonych retry i wcześniejszych receptur |
| U04 — C-F04 | Dokładne +1 przy null/0/ujemnej/ułamku, granica skali/zakresu i błędny raw; wybór jednego z kilku wierszy; nowa linia vs anulowanie. Brak resolve i zmiany pozostałych danych przy zwiększeniu |
| U05 — C-F06; A3 | Prefill ze wszystkich pól, brak opisu/ilości/rabatu/cudzego audytu, cena przed rabatem i bieżąca waluta, null/0/błędny raw/ujemna cena; zapisane/nowe LineId w nowym i zapisanym Draft, prawidłowy CreateSource i zachowanie podstawy dziedziczonej |
| U06 — C-F12 | Odwrócone odpowiedzi, ignorowany abort, tenant/session A→B→A, nowa waluta/wersja/revision/intencja, usunięty wiersz, powtórzony Enter. Brak aplikacji do innego celu; co najwyżej jeden lokalny commit |
| U07 — klient/protokół | Kompletny ProductResult z identity, nieprawidłowe/missing identity i błędna odpowiedź 2xx jako niepewny wynik create, mapowanie LineId niezależne od kolejności odpowiedzi, brakujące konteksty/duplikaty, minimalny graf paczki; historyczne klasyfikacje retry 6A bez osłabienia |
| U08 — C-F08/12 | Opóźnione saved: ręczna edycja nazwy/VAT/ilości/nabywcy, dodanie/usunięcie wiersza. Kanoniczne metadane i konsumpcja wykonanych komend bez utraty nowych wartości, raw i dirty. Następny PUT bez ponownego Select; nowe źródła nie są aplikowane w trakcie zapisu |
| P01 — komponenty selektora | Playwright z kontrolowanym API: loading/pusto/error, ranking i powtarzalne nazwy bez kodu, wybór jednoznacznie po ID, ARIA, strzałki/Enter/Tab/Escape/pointer, F2/dwuklik, tylko jawny wybór wywołuje resolve; brak pytania A5 |
| P02 — komponenty dialogów | Strony/filtry/zaznaczenie po ID, duplikaty i cel zwiększenia, anulowanie, błąd jednej porcji bez częściowego zastosowania, 9999/10000/10001 wynikowych pozycji; wspólny formularz nadal obsługuje create/edit/copy/fromLine i błędy kodu/wersji |
| P03 — AG Grid i szczegóły | Rzeczywisty aktywny edytor ceny/ilości/rabatu/procedury przed kliknięciem wyboru, otwarcie selektora z automaticEmpty przed blur, kopiowanie/usunięcie, siedem pól i podstawa, kilka paneli, zmiany wysokości, 600/1600 px, brak nakładania i utraty scroll/fokusu |
| P04 — waluty i finanse | Wybór ceny w PLN/EUR, brak ceny/0/inne basis, brak fallback/konwersji; anulowanie obecnego dialogu waluty bez zmian, reset kursu/rabatu kwotowego jak obecnie. Cztery metody VAT, rabaty pozycyjne, niekompletna cena, niedostępny VAT z jawnym rozstrzygnięciem. Zachowane wspólne wektory .NET/React |
| P05 — prawa i sesja | Read bez Write, brak Read katalogu z edytowalną fakturą, odmowa praw faktury, postępująca rewokacja, brak tenanta, wylogowanie i zmiana użytkownika/trasy/waluty podczas wyszukiwania/create/link. Brak ujawnienia wcześniejszych wyników i odtwarzania fokusu w starym kontekście |
| I01 — API/SQL i istniejący backend | Trwałe DTO wysyłane przez nowy klient, prawidłowe Select/Link, kontekst SavedInvoiceLine/LocalLine, aktywność/wersja i brak skutków po odmowie. Rozszerzyć istniejące testy integracji tylko tam, gdzie nowy przepływ wymaga brakującego dowodu; nie przepisywać działających testów 6B |
| I02 — gwarancje 6A/6B | Zachować i wykonać wszystkie istniejące przypadki R01/R02, uprawnienia, preconditions produktu/preferencji/publikacji, MARS/RCSI/COMMIT/rollback, stare formaty, hashe i replay, Up/Down i model. Nie osłabiać ich asercji dla wygody nowego UI |
| E01 — realny Select | Zalogowany użytkownik, syntetyczny tenant i produkty; faktyczne użycie nowego selektora w pustej/wypełnionej linii, ręczna zmiana, UI save i ponowne otwarcie. SQL potwierdza SourceProductId, snapshot, kwoty i brak komend persisted |
| E02 — realny dialog | Faktyczne zaznaczenie wielu stron i warianty powtórzenia; suma pozycji/ilości zgodna z wybranymi decyzjami, stare ceny i VAT zachowane przy zwiększeniu; cały dokument można dalej edytować ręcznie |
| E03 — realny fromLine | POST produktu odczytany w SQL przed zapisem Draft; zmieniony prefill i Link bez zmiany wartości/kwalifikacji linii. Osobno nowy Draft, zapisany wiersz i nowa lokalna linia istniejącego dokumentu; anulowanie i usunięcie Draft nie usuwają produktu |
| E04 — realne R01/R02 w UI 6C | Wybrać A nowym selektorem → kopia → oryginał wybiera B → kopia kopii → niezależne edycje → zapis/GET/SQL; osobno usunięcie wszystkich zależności i ręczny dokument po zmianie produktu/odebraniu Products.Read |
| E05 — realne błędy/retry | Kontrolowana utrata odpowiedzi po rzeczywistym create przez fixture, identyczny retry i jeden produkt; create udane/link nieudany nie tworzy drugiego. Zmiana produktu/ustawień/praw przed zapisem daje konflikt bez niejawnej podmiany; zachowane źródło po zmianie/dezaktywacji i bez Products.Read nadal działa |
| E06 — realna historia/operacje | Po zapisie UI dane potwierdzić istniejącym API approve/unapprove/history/replay: aktualna cena/kartoteka nie odświeża historii. Nie dodawać nowego UI zatwierdzania jako warunku tego testu |
| R05-C — wydajność nowej integracji | Duża syntetyczna kartoteka (również 100 tys. produktów) i 1/100/1000/10000 linii, jeden/różne produkty, duży cennik, zaznaczenie >200; ograniczone zapytania/DOM, wielkości list/resolve/writeDraft, czas reducer/worker/scroll i pamięć z jawną metodą pomiaru |

Każdy E01–E06 ma używać nowych kontrolek React, nie wyłącznie page.evaluate z bezpośrednim POST zamiast wyboru użytkownika. Przygotowanie danych i kontrola skutku mogą używać API/SQL. Same atrapy HTTP nie dowodzą utrwalenia źródła, transakcji ani idempotencji.

### Pełna bramka po implementacji

1. .NET Domain/Application/Infrastructure/API/SQL/bezpieczeństwo, z wyłączeniem wyłącznie `FullyQualifiedName!~xKsef.Tests.Wpf.` i istniejącym `xKsef.Tests/GusQuota.Sql.runsettings`; obecne 4771 obejmuje 13 quota SQL. Nie wykonywać live testów manualnych ani wyłączać całego targetu Windows.
2. Osobne GUS offline 13 (`GusBirLoginOnlySafetyTests`), React/Vitest z security diagnostics (obecnie 1002), standardowy Playwright (331), rzeczywiste VAT 4 + produkty 13 + źródła/kopie 5 oraz nowe realne scenariusze 6C. Można dodać małą konfigurację Playwright dla `tests/stage6c`, dziedzicząc istniejącą bramkę tożsamości hosta i bazy; nie zastępować starych 22 nowymi testami.
3. Build całego rozwiązania, TypeScript/Vite, licencje i `git diff --check`; kontrola zgodności EF jako potwierdzenie braku zamierzonej zmiany modelu. Nie dodawać migracji bez wykazanej potrzeby i osobnego rozliczenia.
4. Wszystkie zapisy testowe wyłącznie w własnych izolowanych syntetycznych bazach, zablokowany live KSeF/GUS, kontrola procesów/portów i sprzątanie wyłącznie własnych zasobów. Zachować limity logowania; odpowiednio rozdzielić zestawy w czasie zamiast zwiększać limity/retry po 429.
5. Zarejestrować nowe/zmienione/przemianowane/usunięte przypadki względem **6139**, pięć rozłącznych zestawów i ich przyrost; test komponentu wykonywany przez Playwright liczy się tylko w Playwright. Nie doliczać powtórzeń, asercji, 27 prób 6B ani pomiarów. Nie deklarować z góry liczby nowych testów jako kryterium kompletności.
6. Raport implementacji z macierzą C-F01–C-F12/U/P/I/E, surowymi wynikami, próbami pośrednimi, pomiarami, plikami, manifestem zamrożonego kodu i zasobów. Surowe wyniki w ignorowanym `artifacts/stage6c-implementation/`; wymagane do powtarzania testów źródła pomocników muszą być wersjonowane. Zachować istniejący śledzony `artifacts/stage6b-implementation/measure-react-transport.mjs` i jego wąski wyjątek `.gitignore`, bez ponownej utraty zależności R05 w czystym klonie.

Końcowe obowiązkowe zestawy bez nowych nierozwiązanych błędów, pominięć i flaky. Nie ukrywać pierwszego timeoutu/429 ani nie zmieniać asercji dla zielonego wyniku. Pełna regresja jest warunkiem wykonanej implementacji 6C, nie czynnością bieżącego przygotowania. Formalny baseline pozostaje 6139 do odrębnej decyzji właściciela.

## 11. Ryzyka i działania ograniczające

| Ryzyko | Ograniczenie / bramka |
|---|---|
| Kopia ponownie zależna od późniejszego oryginału | Tylko zamrożone receptury 6B, testy U03/E04, brak mutacji OriginLineId/kroków przy nowym Select |
| Osierocony graf albo utracony rodzic w porcjach resolve | Domknięcie zależności i kontekstów na paczkę; osobno cały writeDraft; test ostatniej kopii i rodzica spoza bieżących linii |
| Zapis nowej nazwy/ceny nadpisany późnym valueSetter | Jedna bariera i jawna kolejność commit edytora→capture→resolve→guarded reducer |
| Zniknięcie automatycznego pustego wiersza podczas kliknięcia opcji | Krótkotrwała ochrona ID przed pruning, test rzeczywistego blur/microtask i anulowania |
| Utrata raw lub fałszywa poprawność po Select/fromLine | Jawne maski nadpisania, test równej wartości sparsowanej i niepoprawnego raw; brak odczytu starej ceny jako prefill |
| Komendy wykonane drugi raz po spóźnionym save | Metadane uzgadniane z wysłanym obrazem; blokada nowych operacji źródłowych podczas zapisu; U08 |
| A3 przypadkowo zachowuje się jak A5 | Osobny handler/reducer Link, porównanie wszystkich wartości przed/po i SQL produktu niezależnie od Draft |
| Niepewne create powoduje duplikat | Stabilny ID/payload, pełny ProductResult, zachowanie 6A mutationOutcomeUnknown i brak automatycznego nowego POST |
| Zbyt szeroki payload / dużo cen / długi graf | Rzeczywisty pomiar list i minimalnych resolve, granice 4/8 MB, 256000, 32/2000/10000; bez podnoszenia limitów i N+1 |
| Rozrost zakresu pod hasłem snapshotów | Porównanie/dezaktywacja przy reopen, użytkowy Refresh i nowe ceny w dialogu waluty pozostają w 6D; pełna weryfikacja etapu w 6E |

## 12. Jednoznaczne kryteria zakończenia i odbioru 6C

1. C-F01–C-F12 mają trwałe testy i dowody właściwej warstwy; wybór do pustej/wypełnionej linii faktycznie działa w React, bez pytania o nadpisanie i bez niejawnego przypisania po samym tekście.
2. Serwerowy resolver 6B jest jedynym źródłem baseline i rozstrzygnięć VAT/podstawy; typowany klient obsługuje wymagany ręczny wybór, brak ceny, zero, wszystkie katalogowe null i poprawne waluty. Nie zmieniono algorytmów finansowych ani decyzji A1–A6.
3. Działa dialog wielokrotnego wyboru, wszystkie trzy reakcje na powtórzony produkt, wskazanie celu przy wielu dopasowaniach, limit 10 000 i atomowość operacji lokalnej po porcjach.
4. Jeden wspólny formularz obsługuje katalog i fromLine. Udany create plus LinkCreated pozostawia każdą wartość faktury bez zmian; retry nie duplikuje produktu, a błąd linku nie usuwa go ani nie zapisuje Draft.
5. AG Grid nadal poprawnie kończy aktywnego edytora, obsługuje raw/invalid, automaticEmpty, szczegóły, klawiaturę/fokus/scroll i 10 000 wirtualizowanych linii. Jest dowód ostatniej wartości przed bezpośrednim zapisem i wyborem.
6. Żadna stara odpowiedź nie zmienia nowszego kontekstu lub intencji. Late save konsumuje wykonane komendy bez utraty nowszej ręcznej edycji; następny zapis działa na poprawnej serwerowej wersji i nie odtwarza źródła.
7. R01/R02 zachowane w rzeczywistych nowych przepływach UI, w tym kopie kopii, reselect, usunięcie oryginału/ostatniej zależności i dalszy ręczny dokument. Odczyt/zapis zachowanego źródła nie wymaga aktualności/aktywności produktu ani Products.Read.
8. Pełna obowiązkowa regresja i buildy zakończone, przyrost do 6139 rozliczony, brak nowych nierozwiązanych problemów; nowy zestaw rzeczywistego React–API–SQL używa kontrolek 6C i potwierdza persystencję, a nie tylko atrapy.
9. Pomiary 6C pokazują ograniczone żądania, brak całej kartoteki w pamięci, zachowaną wirtualizację i jawne koszty/limity. Nie deklaruje się SLA ani zakończenia pomiarów 6E.
10. Raport, manifesty, surowe wyniki i cleanup są kompletne. Brak niezamówionych zmian backendu/kontraktów/migracji, wdrożenia roboczego, rozwoju WPF, prac 6D/6E, commita/push lub automatycznego formalnego odbioru. Odbiór wymaga osobnego audytu i decyzji właściciela zgodnie z procesem projektu.

## 13. Wynik przygotowania i decyzje właściciela

**Nie zidentyfikowano rzeczywiście nierozstrzygniętej decyzji biznesowej, istotnej kwestii UX ani zmiany architektury wymagającej ponownego wyboru wariantu przez właściciela.** A1–A6, reakcje na duplikat, samodzielny create/Link, aktywność, autonomia i granica Refresh wynikają z zaakceptowanego planu. Nie przedstawia się ich ponownie jako C-DEC-Rxx. Debounce, umiejscowienie przycisku fromLine w szczegółach, rozmiar strony, atomowe zastosowanie jednego zatwierdzonego wyboru i techniczna obsługa nieaktualnych odpowiedzi są decyzjami wykonawczymi opisanymi wyżej.

Akceptacji wymaga **niniejszy plan wykonawczy i osobne zlecenie implementacji wyłącznie 6C**. Nie jest to brakująca decyzja biznesowa. Jeśli implementacja ujawni konkretny konflikt z zaakceptowanym zachowaniem lub konieczność istotnej zmiany API/architektury/limitów, należy przedstawić go z wariantami, skutkami i rekomendacją przed wykonaniem zmiany; nie zakłada się dziś takiej potrzeby.

W tej sesji wykonano wyłącznie odczyty dokumentacji/kodu/Git i przygotowano **ten jeden dokument**. Nie zmieniano aplikacji, testów, kontraktów, kontekstu projektu, formalnego baseline ani statusów odbioru. Nie uruchamiano regresji, aplikacji, buildów, migracji lub operacji bazowych; nie wykonywano commita/push. **Implementacja 6C nierozpoczęta, 6D–6E nierozpoczęte. Punkt zatrzymania: decyzja właściciela o planie i dalszym zleceniu.**
