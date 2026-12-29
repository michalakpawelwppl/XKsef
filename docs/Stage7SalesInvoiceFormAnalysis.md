# Etap 7 — analiza przedimplementacyjna formularza faktury sprzedaży w React

Data: **2026-12-28**. Stan analizowanego kodu: **master, 60bc44f125b059121e09c78606b840e013ef1853**.

**Status dokumentu: analiza i propozycje do decyzji właściciela. Nie jest planem wykonawczym, zgodą na implementację ani odbiorem etapu 7.** Nowe zlecenie analizy zastępuje wcześniejszy punkt zatrzymania po publikacji etapu 6 wyłącznie w zakresie niniejszego raportu.

## 1. Podsumowanie zarządcze

Etap 7 powinien uzupełnić istniejący formularz. Zasadnicza część jego pierwotnego zakresu już działa: osobne trasy, ręczny zapis i ponowne otwarcie Draft, nabywca ręczny/kartotekowy/GUS, edytowalna tabela, szczegóły, trzy rodzaje rabatu pozycji, cztery metody VAT, dokładna arytmetyka, podsumowania, podstawowa ochrona niezapisanych zmian oraz pełna zaakceptowana integracja produktów z etapów 6A–6E. Nie ma podstaw do ponownej budowy tych mechanizmów ani przywracania starszego układu formularza.

Najważniejsze pozostałe problemy:

1. **Nie ma pełnego źródła danych sprzedawcy.** TaxEntity przechowuje tylko nazwę i NIP. Formularz nie umożliwia uzupełnienia adresu sprzedawcy, a istniejący walidator zatwierdzenia go wymaga. Samo dodanie kontrolki React nie realizuje zaakceptowanej zasady „z danych firmy, bez bezpośredniej edycji na fakturze”. Wymaga decyzji o źródle danych i prawach do jego zmiany.
2. **Porównanie i odświeżanie stron jest uproszczone.** Nie ma wersjonowanego, świeżego odczytu źródła przy odświeżaniu; sprzedawca jest porównywany tylko po nazwie/NIP, nabywca po części danych. Zastąpienie całego obiektu może usunąć jego dane niewidoczne w UI. Zwykły zapis zasadniczo zachowuje niewidoczne pola; należy odróżnić go od jawnego zastępowania strony.
3. **Przełączanie trybu dat sprzedaży pozostawia przeciwstawne dane.** Na przykład przejście z domyślnej wspólnej daty do okresu nie usuwa wspólnej daty. Draft może się zapisać, ale walidacja zatwierdzenia odrzuci taki zestaw. Trzeba uzgodnić ergonomię zachowania nieaktywnych wartości.
4. **Niepełna walidacja w UI i nawigacja do problemów.** Podgląd kalkulatora nie zastępuje walidacji całego dokumentu. Formularz nie wykorzystuje validate-issuance; link błędu pozycji zawsze prowadzi do nazwy, a błędy nagłówka/stron nie mają celu. Brakuje też opcjonalnego zapisu już wpisanego nabywcy jednorazowego do kartoteki.
5. **Konkretny błąd mapowania podstawowej płatności:** „Inna” ustawia PaymentMethod=null i opis, podczas gdy backend przy walidacji zatwierdzenia wymaga PaymentMethod=8. Nie wymaga to przebudowy modułu płatności.

To **ustalenia statycznej analizy**, a nie nowy audyt uruchomieniowy. Nie nadano im formalnych klas audytowych ani nie zmieniono rejestru OpenFindings. Szczegóły i granice dowodów: §6.

Raport zawiera **8 nierozstrzygniętych decyzji S7-D01–S7-D08**: **6 do uzgodnienia przed implementacją zależnego zakresu** oraz **2 opcjonalne, możliwe do odłożenia**. Nie blokują one przygotowania niniejszej analizy ani nie otwierają ponownie decyzji już zaakceptowanych. Zakres obowiązkowy i propozycje są rozdzielone w §9–§10.

Kursy automatyczne, pełne płatności/rachunki, autosave/lease, ogólne preferencje, kopiowanie całych faktur, sekcje dodatkowe, XML/XSD/PDF i wystawianie zachowują przypisanie do etapów 8–17. **4B-B pozostaje Deferred, pięć Low pozostaje otwartych, baseline 6507/6507 pozostaje bez zmian.**

## 2. Zweryfikowany stan wejściowy

### 2.1. Repozytorium i formalny odbiór

| Kontrola | Wynik tej analizy |
|---|---|
| Katalog | C:/Users/pmichalak/source/repos/XKsef |
| Gałąź | master |
| HEAD | 60bc44f125b059121e09c78606b840e013ef1853 — Complete Stage 6E and formally accept Stage 6 product catalog |
| Stan początkowy | git status --porcelain=v1 pusty: brak zmian śledzonych, stagingu i nowych nieignorowanych plików |
| Lokalny refs/remotes/origin/master | Ten sam SHA co HEAD; to lokalny ref, nie świeże potwierdzenie serwera |
| Zdalne repozytorium | Skonfigurowane origin GitHub; nie wykonywano fetch, ls-remote, push ani innego odczytu sieciowego |
| Status 6A–6E i całego etapu 6 | Formalnie zaakceptowane i zamknięte 2026-12-28; potwierdzają [odbiór 6E](Stage6EAcceptance20261228.md), [rejestr etapu 6](Stage6Acceptance.md), [AGENTS.md](../AGENTS.md) i początek kontekstu |
| Ograniczenia środowiska | Nie sprawdzano stanu bazy roboczej, wdrożenia, usług ani działającej przeglądarki |

Odczytano [kontekst projektu](XKSEF_CONTEXT.md) zgodnie z AGENTS.md. Zlecenie analizy jest późniejsze od instrukcji zatrzymania po etapie 6 i upoważnia do analizy etapu 7, bez uruchamiania jego implementacji.

### 2.2. Baseline i ryzyka zastane

| Rozłączny zestaw | Zaakceptowany wynik |
|---|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. | 4794/4794 |
| GUS offline | 13/13 |
| React | 1223/1223 |
| Standardowy Playwright, jeden pełny przebieg, retries=0 | 409/409 |
| Rzeczywiste React–API–SQL | 68/68 |
| **Razem** | **6507/6507** |

To **przyjęte wyniki wcześniejszego odbioru**, nie testy wykonane w tej sesji. Ich zakres i ograniczenia zweryfikowano w §4–§7 odbioru 6E i [śledzonych metadanych dowodów](Stage6EAcceptanceEvidence20261228.json). Pierwsze 402/409 Playwright, dodatkowe 26/38 E9 i cztery testy indeksu pozostają poza baseline. Nie odtworzono ani nie przeliczono historycznych wyników.

Otwarte Low: **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01**. Formalne zamknięcia REM-O01 / S6D-REAUD-R01, E8-UI-O02 i S6E-AUD-R01 pozostają w mocy. Aktualny status wyznacza początek [OpenFindings.md](OpenFindings.md), a nie jego historyczne tabele.

Odbiór 6E potwierdza historyczną kontrolę źródeł 1289/1289, historii 6946/6946 i archiwum 1325/1325. Niniejsza analiza **nie powtarza kontroli tych manifestów i archiwów**. Zewnętrznej kopii surowych dowodów nie wykonano; czysty klon ich nie zawiera. Nie zakłada się, że lokalne ignorowane artefakty są trwałym, niezależnym archiwum.

## 3. Pierwotny zakres etapu 7 i jego aktualność

### 3.1. Źródła i rozdzielenie ich znaczenia

| Źródło | Rola w analizie |
|---|---|
| [Główny plan](SalesInvoiceImplementationPlan.md), §2, etapy 1–17 oraz §4 | Zaakceptowana kolejność i granice etapów. Wczesne zdania „brak formularza/kartoteki” są historycznym opisem realizacji |
| [Specyfikacja sprzedaży](SalesInvoiceFunctionalSpecification.md), v2.2 z 2026-11-29, §1–25, §26–27 | Wymagania docelowe i zaakceptowane decyzje. Nie są inwentaryzacją aktualnego kodu |
| Ten sam plan, §17 oraz „4B-C”, „4C”, „Formalny odbiór 4C…” | Późniejsze decyzje o algorytmach i wcześniejszej realizacji formularza; odbiór 4C z 2026-12-12 |
| [Odbiór etapu 5](Stage5Acceptance20261213.md) i końcowa decyzja 2026-12-13 w specyfikacji | Techniczne słowniki, domyślność VAT/podstaw i ostateczne wycofanie interpretacji prawa |
| [Plan produktów](Stage6ProductCatalogImplementationPlan.md), §2 A1–A6, PLAN-R01–R05; [odbiory 6A](Stage6AAcceptance20261217.md), [6B](Stage6BAcceptance20261220.md), [6C](Stage6CAcceptance20261222.md), [6D](Stage6DAcceptance20261226.md), [6E](Stage6EAcceptance20261228.md) | Wiążące zachowania produktów, selekcji, snapshotów, odświeżania i waluty wraz z ograniczeniami |
| [Dawny etap backendu 1](SALES_INVOICE_STAGE1.md), [dawna analiza](SALES_INVOICE_PREIMPLEMENTATION_ANALYSIS.md), [mapowanie FA(3)](analysis/FA3_ELEMENT_MAPPING.md) | Historia i materiał pomocniczy. Nie ustanawiają nowych wymagań etapu 7 |
| Kod i asercje wskazane w §4.9 | Dowód obecnej implementacji; samo istnienie encji, enumu lub pliku testu nie stanowi dowodu kompletnego przepływu UI |

Plan etapu 7 obejmował osobną trasę i układ, daty/serię/walutę, strony i snapshoty, kartotekę/GUS/nabywcę jednorazowego, edytowalny AG Grid, szczegóły/Tab/duplikowanie, walidację, podsumowania oraz ręczny zapis/odczyt Draft. Kryteria obejmowały częściowy Draft, zachowanie danych przy błędzie, GUID, aktualne prawa, poprawność sum i ochronę przed starym kontekstem tenanta. **Nie obejmował kompletnego wystawiania.** Minimalna ochrona niezapisanych zmian była w 7, a pełny obieg z autosave/lease w 9.

### 3.2. Co wykonano wcześniej

| Pierwotny zakres | Zrealizowane wcześniej | Co pozostaje do rozważenia w 7 |
|---|---|---|
| Strona, układ, tabela, szczegóły, zapis/odczyt | 4C, decyzja 4C.1 A z 2026-12-05, odbiór 2026-12-12 | Uzupełnienia danych i walidacji, bez przebudowy odebranego UX |
| Kalkulator klienta, backend jako autorytet, konwersja ceny | 4A/4B-A/4B-C/4C, aktualnie sales-v4 | Zachowanie istniejących algorytmów i poprawne użycie wyników |
| Nabywca ręczny/kartoteka/GUS/dodanie | 4C | Bezpieczny refresh, dane zagraniczne i zapis istniejącego nabywcy jednorazowego |
| VAT, podstawy, waluty i hierarchia VAT | 5, odebrany 2026-12-13 | Nie odtwarzać stałych list i nie wprowadzać interpretacji datowej |
| Selekcja produktów, wiele produktów, powtórzenia, tworzenie z pozycji | 6B/6C | Zachować A1–A6, intencje, receptury kopii i odmowy |
| Porównanie źródeł produktów, grupowy Refresh, zmiana waluty z cenami | 6D/6E | To ukończony zakres 6, mimo pierwotnego opisu części zmiany waluty w etapie 8 |
| Minimalna ochrona wyjścia i lokalnych rewizji | 4C | Pełny dialog wyjścia, autosave i lease nadal 9 |

Nie ma podstaw do oznaczenia całego etapu 7 jako Complete: sprzedawca, odświeżanie stron i pozostałe luki nie zostały domknięte samą akceptacją 4C–6. Nie ma też podstaw do ponownego zlecania całego pierwotnego zakresu.

### 3.3. Rozbieżności dokumentów i pierwszeństwo decyzji

| ID | Sprzeczne lub niejednoznaczne zapisy | Obowiązujący stan albo nierozstrzygnięta granica |
|---|---|---|
| C01 | Plan §2.7 i starszy kontekst §3: brak formularza; decyzja 4C.1 2026-12-05 i odbiór 4C 2026-12-12: formularz wykonany | Jawnie zaakceptowane przesunięcie realizacji do 4C; etap 7 obejmuje uzupełnienia |
| C02 | Specyfikacja §1: sprzedawca/nabywca obok siebie; odbiór 4C 2026-12-12: kompaktowy sprzedawca i pełna szerokość nabywcy | Późniejszy zaakceptowany UX obowiązuje. Nie proponuje się powrotu do starego układu |
| C03 | Specyfikacja §2: pełna lista kontrahentów; aktualny selektor tylko dla wpisanego tekstu, test jawnie wyklucza przycisk pełnej listy | Odbiór 4C przyjął aktualny aktywny selektor. Brak osobnego przycisku nie jest sam w sobie nowym brakiem do naprawy; ewentualne rozszerzenie wymaga nowej decyzji |
| C04 | Starsza instrukcja 4C rozróżnia „Zapisz projekt” i „Zapisz i zamknij”; odbiór praktyczny 2026-12-05 i formalny 2026-12-12 nakazują powrót obu do listy | Zachować zaakceptowane zachowanie, w tym pozostanie przy nowszej lokalnej rewizji |
| C05 | Starsza specyfikacja/metadane: metoda VAT per pozycja i alokacja różnic; B2 z 2026-12-03 i odbiory 4: jedna metoda dokumentu, niezależna cena Net/Gross | Rozstrzygnięte. Nie jest decyzją do ponownego uzgodnienia |
| C06 | Starsze §20–25, plan etapów 8/10/11/16: prawne okresy, sugestie/ostrzeżenia/kwalifikator; nadrzędna decyzja 2026-12-13 | Interpretacja podatkowa wycofana także w przyszłych etapach. Pozostają techniczna struktura, obsługiwane algorytmy i autoryzacja |
| C07 | Plan etapu 8 przypisuje mu atomową zmianę waluty; odbiór 6D 2026-12-26 i 6E 2026-12-28 potwierdza jej wykonanie | Zachować wcześniejszą realizację w 6D. Dostawcy kursów, raty, druga waluta i rachunki pozostają 8 |
| C08 | Dawny etap backendu 1, 2026-11-27: adres sprzedawcy uzupełniany w projekcie; specyfikacja v2.2 §2: sprzedawca bez bezpośredniej edycji; kod nadal przyjmuje dane inne niż NIP | Wymagana nieedytowalność na fakturze jest zaakceptowana. Nierozstrzygnięty jest model pełnego źródła/profilu oraz zasady bezpiecznego refresh: D01/D03 |
| C09 | Specyfikacja §13: walidacja całego dokumentu; podstawowy 7 zapisuje Draft, kwalifikacje/adnotacje przypisane 10, UI wystawiania 12–15 | Nie utożsamiać walidacji kalkulatora z gotowością do zatwierdzenia. Sposób prezentacji przyszłych braków w 7 wymaga D06; nie dodawać osobnego „Zatwierdź” sprzecznego z §9 |
| C10 | Odbiór UX 4C opisuje brak wewnętrznego przycisku zamykania szczegółów; obecny LineDetails i test wymagają „Zamknij szczegóły” | Rozbieżność opisowa na bieżącym HEAD. Nie zmieniano komponentu ani odbioru. Brak podstaw do stylistycznej przebudowy; przy przyszłym odbiorze UI właściciel powinien wskazać oczekiwany detal |
| C11 | Dawna hierarchia ilości per produkt/użytkownik; A4 zaakceptowane 2026-12-15: produkt bez domyślnej ilości, ręczna null, katalogowa 1 | A4 obowiązuje; ogólne domyślności pozostałych parametrów i preferencje mają odrębny zakres |

W wierszach C01–C07/C11 zastosowano **jawne późniejsze decyzje właściciela**, a nie samodzielne rozstrzygnięcie sprzeczności. C08–C10 zachowują wskazaną niepewność.

## 4. Inwentaryzacja rzeczywistego formularza

### 4.1. Nagłówek i inicjalizacja

SalesInvoiceFormRoute udostępnia /app/sales-drafts/new i /app/sales-drafts/:id. Stara trasa listy przekierowuje do /app/invoices/sales. Nowy GUID powstaje po stronie klienta; baza nie jest tworzona samym otwarciem. Odtworzenie zmiany tenanta/sesji wymusza klucz generacji w AppShell, a klient API odrzuca odpowiedzi starego kontekstu [K01/K02/K11].

newDraft ustawia: Kind=Vat, PLN, PerLineNet, domyślną aktywną serię dla Vat albo null, dzisiejszą lokalną datę wystawienia i wspólną datę sprzedaży, jedną pustą pozycję, brak nabywcy/kursu/rabatu globalnego, przelew i termin +14 dni. Pozycja ręczna ma ilość/cenę null, jednostkę „szt.”, cenę Net i 0% rabatu. VAT/podstawa pochodzą z form-options, nie z dowolnej pierwszej stawki. Ilości katalogowe mają reguły A4 [K02/K07/K12].

Typ dokumentu jest tylko do odczytu „Faktura VAT”, zgodnie z jedynym obsługiwanym typem. API odrzuca inne Kind mimo szerszego enumu. W nagłówku nie są wyświetlane osobne statusy, numer, KsefStatus ani IsKsefRequired; dane te częściowo istnieją w GET. Numer jest nullable i serwerowy; nie ma podstaw do nadawania pozornego numeru Draft.

Form-options zwraca aktywne serie i oznaczenie domyślności; brak uprawnienia administracji seriami nie blokuje ich wyboru. Nieaktywna zapisana seria otrzymuje w UI etykietę historyczną. Backend PrepareAsync weryfikuje aktywność każdej podanej serii przy zapisie; walidacja zatwierdzenia wymaga aktywnej serii. **„Bez serii” nie zawsze oznacza wyczyszczenie:** backend wybiera draft.NumberSeriesId ?? existing.NumberSeriesId, a przy tworzeniu może zastosować domyślną. UI może więc wysłać null, lecz odczytać z powrotem serię. To rozbieżność semantyki pustej opcji do wyjaśnienia technicznego [K02/K05, T04].

Jest sześć trybów daty sprzedaży: SameAsIssueDate, CommonDate, Period, PerLine, NotDetermined, Unknown. W trybie zgodności zmiana daty wystawienia aktualizuje SaleDate; okres ma od/do; PerLine pokazuje natywny edytor daty w gridzie. Wybór innego trybu jedynie ukrywa część danych, nie uzgadnia całego payloadu. Wartość przyszła daty wystawienia ma wyróżnienie pomarańczowe, bez traktowania samej przyszłości jako błędu [K02/K03/K06].

IssuePlace, PdfLanguage i Notes są w modelu/GET/PUT, ale bez edytorów. IsKsefRequired jest stanem agregatu i wynikiem GET; nie jest polem SalesInvoiceDraftDto, więc dodanie checkboxa w React nie wystarczy do jego zapisu. Jego obsługa w procesach należy do późniejszych etapów.

### 4.2. Sprzedawca

TaxEntity ma Id/Nip/Name; Tenants wskazuje go przez TaxEntityId. NIP jest unikalny globalnie w TaxEntities, a **wiele tenantów może wskazywać ten sam TaxEntity**. TenantService.CreateAsync ponownie używa istniejącego podmiotu dla tego NIP. Nie można więc dopisać edycji współdzielonego profilu bez rozstrzygnięcia izolacji i praw [K10].

FormOptionsAsync tworzy Seller wyłącznie z Name i Nip. SellerSummary potrafi pokazać adres z istniejącego snapshotu, ale nie dostarcza źródła adresu. PrepareAsync zachowuje podany snapshot lub stary snapshot i pilnuje NIP istniejącego sprzedawcy; inne wartości przyjmuje od klienta. **UI jest nieedytowalne, lecz API nie egzekwuje pełnej zasady źródłowości sprzedawcy.** Nie wykazano możliwości podmiany na cudzy NIP.

SellerChanged porównuje tylko nazwę i identyfikator z opcjami pobranymi przy otwarciu. Nie porównuje adresu, kontaktów i pozostałych danych. „Odśwież dane sprzedawcy” wstawia cały options.seller. Jeżeli dokument ma adres, a opcje go nie mają, ta akcja usuwa adres w lokalnym Draft i może utrwalić jego brak. Nie ma nowego odczytu źródła przy kliknięciu ani widoku dokładnych różnic. Zwykły GET/PUT nie aktualizuje automatycznie snapshotu.

IssuanceValidator wymaga adresu sprzedawcy. Testy zatwierdzania dostarczają go jawnie przez API, a test SellerSummary wstrzykuje gotowy adres; nie dowodzą kompletności rzeczywistych opcji formularza [T02/T04/T06/T07]. Pełne źródło i bezpieczny refresh to główne braki etapu 7, zależne od D01–D03.

### 4.3. Nabywca i kartoteka kontrahentów

BuyerLookup lokalnie filtruje pełną pobraną listę aktywnych kontrahentów po pełnej/skróconej nazwie i NIP. Lista wyników ma obsługę myszy, strzałek, Enter, Escape, Tab i powrotu do wpisanego tekstu. Pusty tekst nie pokazuje pełnej kartoteki. Nie szuka po VAT UE/innym identyfikatorze, nie stronicuje na serwerze i nie wirtualizuje wyników. Ograniczenie skali jest odrębne od poprawności obecnego aktywnego selektora [K04/T02].

partyFromContractor wybiera identyfikację w kolejności NIP > VAT UE > inny > brak. Dla VAT UE rozdziela dwa pierwsze znaki kraju i resztę numeru. Kopiuje pierwszy adres. Bieżący serwis kontrahentów dopuszcza tylko jeden adres RegisteredOffice; nie ma zatem podstaw do twierdzenia, że obecnie losowo wybiera pomiędzy wieloma obsługiwanymi adresami. Katalog nie ma osobnego kraju innego identyfikatora. REGON/KRS służą kartotece/GUS, nie są odrębnymi polami identyfikacji faktury [K04/K13].

Możliwa jest lokalna edycja nazwy, rodzaju/numeru identyfikatora, kraju VAT UE i obu linii adresu/kraju adresu. Zmiany zachowują SourceContractorId i nie zapisują kartoteki; test SQL/API sprawdza obie strony tej separacji [T04]. „Nabywca jednorazowy” odłącza wyłącznie link, zachowując obiekt [T01/T02].

„Dodaj i wstaw” otwiera pusty ContractorDialog, po zapisie odczytuje zwrócone ID i wybiera kontrahenta tylko przy niezmienionej rewizji faktury. GUS na żądanie może wstawić nabywcę jednorazowego bez zapisu kartoteki. Sam ContractorDialog obsługuje również GUS. **Brakuje drogi „zapisz tego już wpisanego nabywcę jednorazowego do kartoteki” z prefill i świadomym powiązaniem.** Nie należy utożsamiać jej z istniejącym dodaniem nowego, pustego kontrahenta.

Snapshot przy ponownym otwarciu pozostaje dokumentowy. BuyerChanged korzysta z listy pobranej przy wejściu, sprawdza adres, nazwę i numer, ale nie rodzaj identyfikatora, jego kraj, aktywność i szersze pola. Brak linkowanego kontrahenta w liście nie generuje osobnej diagnozy niedostępnego źródła; błąd pobrania listy jest wyciszany dla zachowania ręcznego nabywcy. „Odśwież z kartoteki” używa tego samego lokalnego obiektu, zastępując cały Party.

Identyfikacja krajowa, VAT UE, Other i None są obsługiwane w modelu/API. W UI kraj identyfikatora jest edytowalny tylko dla EuVat; Other nie ma osobnego pola kraju. Zmiana rodzaju nie czyści numeru/kraju pochodzących z innej gałęzi. Backend sprawdza m.in. checksum NIP, składnię VAT UE i sprzeczne None z numerem, więc Draft może zostać odrzucony z technicznych powodów mimo wizualnego wyboru gałęzi. Kontakty, adres korespondencyjny, GLN, EORI i numery klienta są przenoszone w istniejącym payloadzie, lecz bez pełnego UI. Nie są automatycznie nowym zakresem 7 [K05/K06/K09].

### 4.4. Pozycje i produkty — zaakceptowane 4–6

LineGrid używa własnego edytowalnego AG Grid Community, a nie listowego DataTable. GUID pozycji jest stabilny; Ordinal wynika z kolejności tablicy i jest zapisywany przez backend. Nie ma sortowania ani filtrowania pozycji, domyślnie nie można przesuwać kolumn. Jest dodawanie ręczne i przez Tab z ostatniej kompletnej pozycji, duplikowanie na koniec z nowym GUID i usuwanie. **Nie ma kontrolki ręcznego przestawiania pozycji**, choć backend obsługuje zmianę kolejności; jej potrzeba nie wynika automatycznie z samego istnienia Ordinal (D08).

Automatyczny pusty wiersz po Tab jest usuwany po opuszczeniu komórki, jeżeli nie był rzeczywiście dotknięty. Zero i niepoprawny tekst chronią przed usunięciem; wiersze ręczne i zapisane nie są tak usuwane. raw/invalid oddzielają tekst użytkownika od dokładnej wartości. valueSetter i editorBarrier/flushSync kończą edycję przed zbudowaniem payloadu. Zachowano poprawki utraty ręcznej nazwy i stabilnego renderera akcji [K02/K03/T02/T09/T10].

Kolumny obejmują nazwę, jednostkę, ilość, cenę, Net/Gross, VAT, rodzaj i wartość rabatu, wyniki netto/VAT/brutto, warunkową datę i operacje. Szczegóły to rozwijane Full Width Rows z niezależnym stanem wielu paneli, siedmioma polami indeks/GTIN/PKWiU/CN/PKOB/GTU/procedura i dodatkowymi podstawami zwolnienia dla zw. Panel jest wirtualizowany; ma pomiar wysokości i przekazywanie fokusu. Nie jest potrzebna zamiana na modalny formularz wyłącznie dla zgodności z dawnym słowem „dialog”.

Integracja produktów obejmuje autouzupełnianie po nazwie/kodzie/GTIN, F2/selektor, wielokrotny wybór, decyzje przy powtórzonym ProductId, dokładne +1 i wskazanie konkretnej pasującej pozycji. Select nadpisuje wszystkie pola katalogowe, również null, z ceną i Net/Gross; zachowuje rabat i datę, a ilość według A4. Produkt.Name jest nazwą pozycji; opis produktu nie jest kopiowany. CreateSource/LinkCreated tworzy produkt niezależnie od zapisu faktury, bez podmiany lokalnych danych pozycji [K07/T08/T09].

Snapshot ma grupy Name, Identity, Vat, Exemption, Annex15, Price; VAT i podstawa tworzą zależną grupę. Istnieje porównanie trzech stanów, domyślnie puste maski, wybór pojedynczy/zbiorczy i jawne zastępowanie także lokalnych zmian. Niewybrane snapshoty wraz z wersjami pozostają zachowane. Kopie mają zamrożone receptury, także dla niezapisanych kroków i usuniętego pierwowzoru. Nie jest to kopiowanie całej faktury [K07/T08/T09].

Przy otwarciu dokumentu i późniejszym powrocie do okna może nastąpić niezapisujący compare produktów; nie zmienia faktury. Brak Products.Read zachowuje ręczną pracę i stare snapshoty. Odmowa lub nieaktualne źródło nie wykonują cichego rebase. Zmiana waluty odbywa się w osobnym jawnym dialogu, stosuje dostępne ceny katalogowe, inne pozostawia do ręcznego uzupełnienia, usuwa kurs i wartości rabatów kwotowych, zachowuje procentowe. Anulowanie nic nie zmienia. Te reguły zostały odebrane w 6D, nie wymagają ponownego wyboru [T09].

Limit wynosi 10000 pozycji. Tabela zachowuje wirtualizację, wysokość do 520 px i przewijanie; kalkulator klienta przechodzi do Workera powyżej 200 linii. Rzeczywiste testy produktów i SQL potwierdzają konkretne duże przepływy; nie dowodzą dowolnego zestawu dodatkowych pól ani produkcyjnego SLA.

### 4.5. Kalkulacje i podsumowania

Backend sales-v4 i React Exact/BigInt mają cztery metody wspólne dla dokumentu. Typ ceny jest niezależny dla pozycji. Zmiana metody zachowuje wejście; zmiana Net/Gross korzysta z backendowej, niezapisującej konwersji zachowującej wartości ekonomiczne albo jawnej odmowy. Nie wystarczy zmienić samej etykiety podstawy ceny [K08/T03/T05].

Rabaty: Percent, Amount całej pozycji i UnitAmount, jeden typ naraz, przed VAT. Skale zaakceptowane: ilość 6, cena i rabat jednostkowy 8, procent 4, kwota pozycji/rabatu kwotowego 2; brak cichego zaokrąglania. SQL utrzymuje decimal(22,6), decimal(22,8), kwoty decimal(18,2), kurs decimal(28,12). Wyświetlanie używa polskiego formatu, a API ExactDecimal jako tekstów. number nie jest typem obliczeń finansowych; numeryczna wartość enumu metody płatności nie jest kwotą.

B2: w metodach sumacyjnych zaokrągla się pełną podstawę grupy przed VAT; nie alokuje różnic na pozycje. Kwoty końcowe pochodzą z grup. Dla trzech pozycji 0,024 netto / 23% ByNetTotals grupa to 0,07/0,02/0,09, choć suma zaokrąglonych pozycji jest inna. To poprawność zaakceptowanego algorytmu, nie brak do naprawienia.

VAT PLN wynika z przeliczonych dokładnych podstaw netto grup przez Rate/QuotedUnits, zaokrąglenia podstawy do 2 i obliczenia VAT grupy. Nie jest prostym przeliczeniem zagranicznego VAT. Brak kursu pozostawia wyniki handlowe i nullable VAT PLN; w walucie obcej VAT PLN poszczególnych pozycji pozostaje null. Nie należy go odtwarzać z grup ani rozdzielać [T03/T05].

useCalculation liczy lokalnie, po 400 ms odpytuje preview, anuluje stare żądanie i sprawdza rewizję. Wynik backendu ma pierwszeństwo; różnica sygnatur finansowych daje komunikat. Sygnatura nie porównuje wszystkich diagnoz. Błąd backendu może pozostawić lokalny wynik z ostrzeżeniem, co nie oznacza zatwierdzenia. Odczyt Approved używa zapisanych wyników i wersji, bez bieżącego preview [T02/T03].

Poprawne pozycje zachowują wyniki przy błędzie biznesowym innych; nie ma końcowej sumy z niekompletnego podzbioru. Błędna liczba techniczna pozostaje w raw, blokuje zapis i nie pozwala pokazywać starej ceny jako nowego wyniku. 4B-B nadal nie ma edytora ani działania usunięcia historycznego żądania. Pięć Low, w tym różnica kodu 4C-REAUD-R01, nie zmienia algorytmów.

### 4.6. Statusy, zapis i operacje

| Operacja / stan | Backend | Rzeczywisty React |
|---|---|---|
| Utworzenie Draft | POST z InvoiceId/OperationId; trwały wynik i replay | Jest; OperationId i zamrożony payload pozostają dla ponowienia niepewnego create |
| Zapis istniejącego Draft | Pełny PUT z Version; przeliczenie/autoryzacja/transakcja | Jest; brak PATCH per pole |
| Ponowne otwarcie | GET z aktualnymi AllowedActions | Jest; wspólna lista sprzedaży dodaje Draft przez osobny odczyt |
| Draft po błędzie | 400/409/422/5xx według kontraktu; brak sukcesu domyślnego | Dane pozostają, oba przyciski zachowują widok przy błędzie |
| Approved | Backend approve/save-and-approve, snapshot i niezależne prawa | Tylko odczyt pod bezpośrednią trasą; brak UI zatwierdzania |
| Cofnięcie Approved | unapprove z Version/Revision/OperationId i kontrolą rezerwacji | Brak przycisku/klienta; nie oznacza braku backendu |
| Usunięcie Draft | DELETE, Version, prawo, kontrola stanu/rezerwacji, zachowanie historii/rejestru | Brak UI; pełne usuwanie z lease przypisane do 9 |
| Issued/Cancelled | Model i część przejść domeny istnieją | Formularz blokuje edycję; brak procesu wystawienia/anulowania |
| Issue/cancel/editOutsideKsef | AllowedActions zwraca ProcessNotImplemented | Nie ma aktywnych przycisków |

Approved nie jest wystawieniem i nie nadaje numeru. Specyfikacja §9 zakłada docelowo jeden „Wystaw”, bez osobnego przycisku zatwierdzania. Obecność endpointu approve nie upoważnia do dodania w 7 odmiennego obiegu.

loadDraftRows pobiera tylko Draft, wszystkie strony i następnie pełne szczegóły z maksymalnie czterema równoległymi GET. Imported StoredInvoice i własny SalesInvoice są różnymi modelami. **Approved własnej sprzedaży nie jest obecnie włączane do wspólnej listy przez tę ścieżkę.** Rozszerzenie obiegu Approved wymagałoby także zapewnienia ponownego odnalezienia dokumentu, nie tylko przycisku zmiany statusu [K14].

Zapis kończy aktywny edytor i czeka na konwersje/operacje produktowe. Odpowiedź do starszej rewizji aktualizuje wersję i znacznik zapisu bez podmiany nowszych lokalnych zmian. Oba przyciski wracają do listy tylko przy braku nowszej rewizji. UI pozostaje edytowalne podczas oczekiwania, z wyłączonymi kolejnymi zapisami; to celowe zachowanie chronione asercjami [T02/T03].

202 create oznacza trwającą operację, nie sukces. 409 pokazuje wspólny komunikat o wersji/operacji; nie scala zmian. Przy niepewnym PUT API oznacza mutationOutcomeUnknown, formularz zachowuje dane i ogranicza operacje źródeł. Nie ma interfejsu odczytu statusu operacji ani porównania wersji w formularzu. **sourceConflict nie wyłącza samego przycisku zapisu**, a jego komunikat nie jest pełnym narzędziem rozwiązania konfliktu. RowVersion nadal chroni serwer przed nadpisaniem starej wersji [K02/K11/T02/T06].

### 4.7. Walidacja i zgodność warstw

| Warstwa | Co sprawdza | Czego z tego nie wolno wnioskować |
|---|---|---|
| raw/invalid, inputDecimal | Składnia i precyzja wejścia; brak zamiany pustki na zero | Nie waliduje całej struktury stron ani wszystkich limitów długości |
| Kalkulatory | Zakresy arytmetyki, ilość/cena/rabat, TaxCode i zgodność obsługiwanej kwalifikacji, kurs i niekompletność | Complete kalkulacji nie oznacza kompletności nazwy, adresu, dat i kwalifikacji FA(3) |
| PrepareAsync / walidacja DTO / SalesInvoiceValidator | Typy/wersje, NIP/VAT UE, własność ID i źródeł, limity, struktura, FK, aktywna seria | Draft może nadal być biznesowo niegotowy |
| IssuanceValidator i IssuanceRules | Pełniejsze wymagania stron/dat/serii, kwalifikacji, kompletności wyników, płatności i XML characters | To nie jest generator, pełna walidacja XSD ani certyfikacja podatkowa |
| Operacje i repozytorium | Uprawnienia, wersja, status, transakcja, replay | Nie są zastępowane wyłączonym przyciskiem React |

Biznesowo niepoprawna ilość/cena/rabat w zakresie technicznym może zostać w Draft. Zbyt duża skala, niepoprawny identyfikator i cudzy ID nie mogą. React oraz backend rozróżniają te przypadki, ale UI nie pokrywa wszystkich reguł z wyprzedzeniem. Przykładowo długość nazwy/indeksu i kod kraju bywają odrzucane dopiero przez serwer; lista błędów nie zapewnia dotarcia do właściwego pola.

visibleCalculationIssues ukrywa nietknięte błędy linii, natomiast nie ma analogicznego ogólnego mechanizmu dla nagłówka i kursu. Na nowym pustym formularzu nie ma czerwieni dla każdej pustej komórki, ale może być informacja o niekompletności, a w obcej walucie od razu problem kursu. Wymaga rozróżnienia błędu technicznego, braku biznesowego i informacji o przyszłej sekcji.

Po zapisie formularz nie przełącza listy błędów edytowalnego Draft na saved.missingData. Składa ją z błędów HTTP i preview. Braki nazwy nabywcy/adresu sprzedawcy/kwalifikacji mogą więc nie być widoczne jako pełna lista gotowości. API issues ma Path/Code/Message; validate-issuance rozdziela Errors/Warnings, ale nie ma pełnego docelowego kontraktu poziomu/parametrów/wymogu akceptacji w pojedynczym Issue. Tego nie należy „uzupełnić” samymi etykietami React [K06/K09, D06].

Kliknięcie błędu pozycji znajduje RowNode po stabilnym GUID i przewija poprawny wiersz, także zwirtualizowany. Zawsze jednak ustawia kolumnę description. Nie otwiera panelu dla PKOB/podstawy ani nie przenosi do ceny/dat; błędy bez LineId nie przenoszą nigdzie. Istniejące testy 4C-AUD-R04 asercyjnie obejmują błędy description, nie wszystkie pola [T02].

### 4.8. UX, klawiatura i granice oceny

Przyjęty układ obejmuje stałą nawigację aplikacji, kompaktowego sprzedawcę, nagłówek, nabywcę na pełnej szerokości, pozycje, prostą płatność obok grup VAT i dolny sticky pasek kwot/operacji. CSS przechodzi do jednej kolumny przy węższym oknie. Nie ma podstaw do zmiany go tylko z powodu różnicy wobec pierwszego szkicu specyfikacji.

Naturalny DOM daje porządek Tab/Shift+Tab w nagłówku i nabywcy; grid ma osobne reguły pomijania wierszy szczegółów, wejścia w przyciski/panel, automatycznego wiersza i powrotu fokusu. Szczegółowe asercje obejmują edytory, gesty, otwieranie paneli, przewijanie i różne szerokości. Nie potwierdzają pełnej dostępności czytników ekranu ani każdego powiększenia i urządzenia.

Początkowy pusty wiersz jest dostępny; kod jawnie ustawia edycję nazwy po dodaniu wiersza. Nie ma analogicznej jawnej inicjalizacji fokusu na nazwie przy pierwszym załadowaniu. Wymóg początkowego fokusu należy sprawdzić w przyszłym uruchomieniu, bez deklarowania nowej usterki wyłącznie z braku wywołania focus.

Ochrona wyjścia to dwuwariantowy window.confirm dla nawigacji/zmiany tenanta i beforeunload przeglądarki. Uwzględnia aktywny edytor. Wskaźnik dirty opiera się na revision/savedRevision, więc sam aktywny, jeszcze niezatwierdzony tekst edytora może nie zmienić etykiety przed commit, choć chroni przed wyjściem. Pełny trójwariantowy dialog z „Zapisz i zamknij”, autosave i lease należą do 9.

Niezapisany stan żyje w pamięci. Potwierdzone odrzucenie zmian, zamknięcie procesu lub odświeżenie przeglądarki może go usunąć; nie ma obietnicy odtworzenia po awarii. Utrata sesji/członkostwa usuwa niedostępny widok zgodnie z zasadami bezpieczeństwa. Nie należy wprowadzać niezleconego localStorage jako sposobu obchodzenia tej granicy.

### 4.9. Indeks kodu i faktycznie przejrzanych asercji

Skróty K/T w macierzy wskazują poniższe konkretne źródła. Nie oznaczają wykonania testów w tej sesji.

| ID | Pliki i sprawdzony zakres |
|---|---|
| K01 | [App.tsx](../xKsef.Web/src/app/App.tsx), SalesFormRoute; [AppShell.tsx](../xKsef.Web/src/app/AppShell.tsx), klucz sessionGeneration/tenantGeneration |
| K02 | [SalesInvoiceForm.tsx](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx), inicjalizacja, partyFromContractor, save, sellerChanged/buyerChanged, walidacja i RateEditor; [formState.ts](../xKsef.Web/src/features/salesInvoices/formState.ts), newDraft/reducer/calculationDraft |
| K03 | [LineGrid.tsx](../xKsef.Web/src/features/salesInvoices/LineGrid.tsx), edit/skipDetails/klawiatura; [LineDetails.tsx](../xKsef.Web/src/features/salesInvoices/LineDetails.tsx); [LineActions.tsx](../xKsef.Web/src/features/salesInvoices/LineActions.tsx); [useLineGridLayout.ts](../xKsef.Web/src/features/salesInvoices/useLineGridLayout.ts); [styles.css](../xKsef.Web/src/app/styles.css), selektory sales-* |
| K04 | [BuyerLookup.tsx](../xKsef.Web/src/features/salesInvoices/BuyerLookup.tsx), [buyer.ts](../xKsef.Web/src/features/salesInvoices/buyer.ts), [SellerSummary.tsx](../xKsef.Web/src/features/salesInvoices/SellerSummary.tsx) |
| K05 | [SalesInvoiceService.cs](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs), FormOptionsAsync/PrepareAsync/CreateAsync/UpdateAsync/ValidateIdentifier; [SalesInvoiceReadService.cs](../xKesf.Application/SalesInvoices/SalesInvoiceReadService.cs), ToDtoAsync i AllowedActions |
| K06 | [SalesInvoiceValidator.cs](../XKsef.Domain/SalesInvoices/SalesInvoiceValidator.cs), [SalesInvoiceFa3Validator.cs](../XKsef.Domain/SalesInvoices/SalesInvoiceFa3Validator.cs), [SalesInvoiceIssuanceValidator.cs](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs), [SalesInvoiceIssuanceRules.cs](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceRules.cs), [SalesInvoicePaymentValidator.cs](../XKsef.Domain/SalesInvoices/SalesInvoicePaymentValidator.cs) |
| K07 | [useInvoiceProducts.tsx](../xKsef.Web/src/features/salesInvoices/useInvoiceProducts.tsx), [productSelection.ts](../xKsef.Web/src/features/salesInvoices/productSelection.ts), [productSources.ts](../xKsef.Web/src/features/salesInvoices/productSources.ts), writeDraft/duplicateDraftLine; [useInvoiceProductRefresh.tsx](../xKsef.Web/src/features/salesInvoices/useInvoiceProductRefresh.tsx), [productRefresh.ts](../xKsef.Web/src/features/salesInvoices/productRefresh.ts); [SalesInvoiceProductSources.cs](../xKsef.Infrastructure/Products/SalesInvoiceProductSources.cs) |
| K08 | [SalesInvoiceCalculator.cs](../XKsef.Domain/SalesInvoices/Calculation/SalesInvoiceCalculator.cs), Calculate/CalculateCore; [SalesInvoicePriceConversion.cs](../XKsef.Domain/SalesInvoices/Calculation/SalesInvoicePriceConversion.cs); [calculator.ts](../xKsef.Web/src/features/salesInvoices/calculator.ts), [exact.ts](../xKsef.Web/src/features/salesInvoices/exact.ts), [useCalculation.ts](../xKsef.Web/src/features/salesInvoices/useCalculation.ts) |
| K09 | [SalesInvoiceTypes.cs](../XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs), [SalesInvoice.cs](../XKsef.Domain/SalesInvoices/SalesInvoice.cs), ToDraft/ApplyBusinessData/ToInput; [SalesInvoiceContracts.cs](../xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs), [SalesInvoiceFa3Contracts.cs](../xKsef.Contracts/SalesInvoices/SalesInvoiceFa3Contracts.cs), [SalesInvoiceContractMapper.cs](../xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs); [SalesInvoiceConfiguration.cs](../xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceConfiguration.cs) |
| K10 | [TaxEntity.cs](../XKsef.Domain/Tenants/TaxEntity.cs), [Tenant.cs](../XKsef.Domain/Tenants/Tenant.cs), [TenantService.cs](../xKsef.Infrastructure/Tenants/TenantService.cs), CreateAsync/GetTaxEntityAsync; [TaxEntityConfiguration.cs](../xKsef.Infrastructure/Persistance/Configuration/TaxEntityConfiguration.cs), [TenantConfiguration.cs](../xKsef.Infrastructure/Persistance/Configuration/TenantConfiguration.cs) |
| K11 | [SalesApiClient.ts](../xKsef.Web/src/features/salesInvoices/SalesApiClient.ts), [types.ts](../xKsef.Web/src/features/salesInvoices/types.ts), [ApiClient.ts](../xKsef.Web/src/platform/api/ApiClient.ts), [ApiError.ts](../xKsef.Web/src/platform/api/ApiError.ts), [RequestContext.ts](../xKsef.Web/src/platform/session/RequestContext.ts), [SalesInvoiceExceptionHandler.cs](../xKsef.Api/ExceptionHandlers/SalesInvoiceExceptionHandler.cs) |
| K12 | [VatSettingsService.cs](../xKsef.Infrastructure/ReferenceData/VatSettingsService.cs), ResolveLoaded/VerifyWriteAsync; [ReferenceCatalogClient.ts](../xKsef.Web/src/features/referenceData/ReferenceCatalogClient.ts); [VatConfigurationStage5.md](VatConfigurationStage5.md), część operacyjna z pierwszeństwem późniejszego odbioru |
| K13 | [ContractorDialog.tsx](../xKsef.Web/src/features/contractors/ContractorDialog.tsx), [ContractorFormModel.ts](../xKsef.Web/src/features/contractors/ContractorFormModel.ts), [ContractorFormValidation.ts](../xKsef.Web/src/features/contractors/ContractorFormValidation.ts), [ContractorService.cs](../xKesf.Application/Contractors/ContractorService.cs), [ContractorDto.cs](../xKsef.Contracts/Contractors/ContractorDto.cs), [ContractorsController.cs](../xKsef.Api/Controllers/ContractorsController.cs) |
| K14 | [salesDraftRows.ts](../xKsef.Web/src/modules/invoices/salesDraftRows.ts), draftRow/loadDraftRows; [SalesInvoicesController.cs](../xKsef.Api/Controllers/SalesInvoicesController.cs), limity i endpointy; [SalesInvoiceOperationContracts.cs](../xKsef.Contracts/SalesInvoices/SalesInvoiceOperationContracts.cs) |
| K15 | [SalesInvoiceRepository.cs](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs), WriteDraftAsync/GetAsync/SaveAsync/DeleteAsync/UnapproveAsync; [SalesInvoiceReadInterceptor.cs](../xKsef.Infrastructure/Persistance/SalesInvoiceReadInterceptor.cs); [SalesInvoiceOperations.cs](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperations.cs) i [SalesInvoiceOperationHash.cs](../xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs) |
| T01 | [buyer.test.ts](../xKsef.Web/src/features/salesInvoices/buyer.test.ts): detach zachowuje cały snapshot i usuwa tylko link; [SellerSummary.test.ts](../xKsef.Web/src/features/salesInvoices/SellerSummary.test.ts): gotowy adres jest wyświetlany, brak nie jest fabrykowany |
| T02 | [sales-form.spec.ts](../xKsef.Web/tests/e2e/sales-form.spec.ts): asercje obu powrotów do listy, active lookup i brak osobnego przycisku pełnej listy, GUS bez zapisu kartoteki, dodanie po zwróconym ID, dane po błędzie/late save, read-only Approved bez preview, null rabatu, waluty, szczegóły, Tab/Shift+Tab, wirtualizacja 10000, nawigacja błędu description po GUID. API w tym pliku jest kontrolowane przez page.route |
| T03 | [calculator.test.ts](../xKsef.Web/src/features/salesInvoices/calculator.test.ts): konkretne wyniki B2, VAT PLN, null/zero/raw, późny zapis; [calculatorCompatibility.test.ts](../xKsef.Web/src/features/salesInvoices/calculatorCompatibility.test.ts): porównuje sygnatury finansowe, kody/ścieżki i brak mutacji na zamrożonych wektorach 4C |
| T04 | [SalesInvoice4CTests.cs](../xKsef.Tests/Integration/SalesInvoice4CTests.cs): Stage4CFirstSavePreservesLocalBuyerSnapshotAndCatalog sprawdza snapshot i niezmienioną kartotekę; null rabatu sprawdzony również bezpośrednio w SQL; opcje nie wymagają administrowania seriami |
| T05 | [Domain/SalesInvoice4BCTests.cs](../xKsef.Tests/Domain/SalesInvoice4BCTests.cs): przykład 245,53 PLN, konwersje i odmowy bez mutacji; [Integration/SalesInvoice4BCTests.cs](../xKsef.Tests/Integration/SalesInvoice4BCTests.cs): osiem kombinacji metody/ceny, SQL, approval/replay/snapshot oraz handlowe wyniki bez kursu |
| T06 | [SalesInvoiceApi3ETests.cs](../xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs): create/replay/inny payload/delete, brak odtworzenia usuniętego Draft, atomic save-and-approve, odmowy i AllowedActions; [SalesInvoiceUnapprovalTests.cs](../xKsef.Tests/Integration/SalesInvoiceUnapprovalTests.cs): historia dwóch zatwierdzeń, rezerwacje i jeden zwycięzca współbieżności |
| T07 | [SalesInvoiceIssuanceValidationTests.cs](../xKsef.Tests/Integration/SalesInvoiceIssuanceValidationTests.cs): walidacja nie zmienia GET, braki stron/adresu/dat; [SalesInvoiceSnapshotTests.cs](../xKsef.Tests/Integration/SalesInvoiceSnapshotTests.cs): utrwalenie mimo zmian źródeł i odmowa nieustalonych kwalifikacji bez zapisów. Fixture jawnie dostarcza adres sprzedawcy i potwierdzone kwalifikacje |
| T08 | [SalesInvoiceProductSourceTests.cs](../xKsef.Tests/Integration/SalesInvoiceProductSourceTests.cs), [SalesInvoiceProductCopyTests.cs](../xKsef.Tests/Integration/SalesInvoiceProductCopyTests.cs): lokalna autonomia, LinkCreated, odmowy nowych źródeł, zamrożone kopie i brak skutków SQL przy konfliktach |
| T09 | [productRefreshRemediation.test.ts](../xKsef.Web/src/features/salesInvoices/productRefreshRemediation.test.ts): odrzucenie niewybranych podmienionych grup i ich zachowanie dla 31 masek; [stage6d/product-refresh.spec.ts](../xKsef.Web/tests/stage6d/product-refresh.spec.ts): rzeczywisty save/reopen/SQL, częściowy Name, zachowane ceny, Gross/zero, anulowanie, brak Products.Read; [stage6d/remediation.spec.ts](../xKsef.Web/tests/stage6d/remediation.spec.ts) i [e2e/stage6d-remediation.spec.ts](../xKsef.Web/tests/e2e/stage6d-remediation.spec.ts): granice poprawki ręcznego inputu |
| T10 | [stage6d/concurrent-save.spec.ts](../xKsef.Web/tests/stage6d/concurrent-save.spec.ts): dwie odpowiedzi 201, po 10000 linii, replay i SQL każdego agregatu; test nie jest gwarancją dla każdego obciążenia. Rozliczenie gestów/indeksu i nieudanych prób określa odbiór 6E |
| T11 | [SalesInvoicePaymentTests.cs](../xKsef.Tests/Integration/SalesInvoicePaymentTests.cs): round-trip płatności, konkretne PaymentMethod=8 dla „Inna”, snapshot/SQL i niekompletność zatwierdzenia; brak asercji przejścia React „Inna” → validate-issuance |
| T12 | [SalesInvoiceApiContractAuditTests.cs](../xKsef.Tests/Integration/SalesInvoiceApiContractAuditTests.cs): rzeczywiste OpenAPI/enums/ExactDecimal i kontrakt operacji; bez dowodu kompletnej walidacji runtime wszystkich pól przez readInvoice React |

## 5. Macierz kompletności pól i funkcjonalności

### 5.1. Jak czytać macierz

Każdy wiersz określa zakres, względem którego nadano status. **Complete oznacza kompletność w zaakceptowanym zakresie**, a nie pełny docelowy system sprzedaży ani nowy formalny odbiór. Partial oznacza istniejącą część przepływu; Missing — brak wymaganej funkcji; Deferred — formalne odroczenie; FutureStage — późniejszy etap; DecisionRequired — nierozstrzygnięte doprecyzowanie; NotApplicable — funkcja nie ma zastosowania w tym zakresie.

Skróty modelu: D = SalesInvoiceDraft, I = SalesInvoice, L = SalesInvoiceLineInput/Line, P = SalesInvoicePartyData, E = ExchangeRateData, Det = SalesInvoiceDetailsData. DTO i mapowania: K09, kontrakty operacyjne: K14. Skróty SQL: H = SalesInvoices, LIN = SalesInvoiceLines, PAR = SalesInvoiceParties.Data JSON, DET = SalesInvoiceDetails.Data JSON, FX = SalesInvoiceExchangeRates, TAX = SalesInvoiceTaxSummaries. „Istnieje” odnosi się do mapowania EF/migracji, bez inspekcji roboczej bazy.

Prawa: **R** = SalesInvoices.Read; **E** = R + SalesInvoices.EditDraft i dozwolony Draft; **A/U/X** = niezależne Approve/Unapprove/DeleteDraft wraz ze stanem i wersją; **PR/PW** = Products.Read/Write, dodatkowo E przy wyborze/powiązaniu. Wszystkie mutacje cookie podlegają CSRF i tenantowi. Approved/Issued nie są edytowane polem Draft. „Zachowanie” oznacza przesłanie istniejącej wartości w pełnym PUT, nie edytor. Źródła: **F** = specyfikacja sprzedaży, **P7/P8…** = odpowiedni etap planu; **O4/O5/O6** = formalne odbiory z §3.

### 5.2. Nagłówek i strony

| ID / pole lub funkcja / sekcja | Model | Persystencja | Kontrakt API | React | Odczyt | Zapis | Walidacja | Stan / prawa | Istniejące testy i granica | Źródło wymagania | Status | Proponowany etap |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| H01 Rodzaj dokumentu | D.Kind | H.Kind | Draft.Kind, enum tekstowy | Stałe „Faktura VAT” | API/UI | Tylko Vat | Backend wyłącznie Vat | R/E | T02/T12; enum nie oznacza obsługi innych typów | F§1, P7/P17 | Complete | Ukończone 4C; inne typy 17 |
| H02 Status dokumentu | I.DocumentStatus | H, CHECK | GET DocumentStatus | Steruje blokadą; brak jawnej etykiety statusu | API; UI pośrednio | Przejścia komendami | Macierz stanów | R; komendy A/U/X | T02/T06, Approved read-only | F§9, P3/P7 | Partial | 7 prezentacja; procesy później |
| H03 Numer faktury | I.InvoiceNumber | H + rezerwacje | GET InvoiceNumber | Nie pokazuje pola numeru | API, nie UI | Tylko numeracja | Numer zgodny ze stanem | R; bez ręcznej edycji | T02/T06, Draft bez numeru | F§1/10 | Partial | 7 odczyt/„nienadany”; nadanie 12–15 |
| H04 Ręczna edycja numeru Draft | Brak wejścia | Nie dotyczy | Brak pola w Draft | Brak | Nie dotyczy | Niedopuszczalny | Numer serwerowy | Brak prawa do ręcznej zmiany | T02 sprawdza brak numerowania | F§10 | NotApplicable | Nie dodawać |
| H05 Seria | D.NumberSeriesId | H, tenantowy FK | Opcje + Draft | Lista aktywnych i zachowany historyczny wybór | API/UI | Tak; null nie zawsze czyści | Prepare aktywność; approve wymagalność | R/E | T04/T07; brak asercji intencji „Bez serii” w istniejącym Draft | F§1/10, P7 | Partial | 7 dopasowanie pustej opcji do kontraktu |
| H06 Data wystawienia | D.PlannedIssueDate | H.date | Draft | Edytor, dziś, pomarańczowa przyszłość | API/UI | Tak/null Draft | Zakres FA(3), wymagana przy approve | R/E | T02/T07 | F§1, P7 | Complete | Ukończone 4C; harmonogram 14 |
| H07 Sposób daty sprzedaży | D.SaleDateMode | H | Draft enum | 6 wariantów | API/UI | Tak | Fa3Validator + IssuanceValidator | R/E | T02 sprawdza UI wariantów, nie pełną gotowość po zmianie | F§1, P7 | Partial | 7, D05 |
| H08 Wspólna data / jak wystawienia | D.SaleDate | H.date | Draft | Edytor / synchronizacja w trybie SameAsIssueDate | API/UI warunkowo | Tak | Spójność trybu/daty dopiero pełna walidacja | R/E | T02/T07 | F§1 | Partial | 7 przejścia trybów |
| H09 Okres sprzedaży | D.SalePeriod | H.SalePeriodFrom/To/Version | InvoiceSalePeriodDto | Od/do | API/UI warunkowo | Tak | Początek <= koniec, komplet i brak konfliktu | R/E | T07 testuje poprawny okres w API; brak pełnego przełączenia React→approve | F§1, P7 | Partial | 7, D05 |
| H10 Waluta dokumentu | D.Currency/Reference | H + JSON referencji | Draft + form-options | Centralny selektor | API/UI | Jawny dialog zmiany | Aktywna, FA(3), MinorUnits=2, sales-v4 | R/E, PR przy cenach źródłowych | T05/T09 | F§5, O5/O6D | Complete | Ukończone 5/6D |
| H11 Miejsce wystawienia | D.IssuePlace | H nvarchar(256) | Draft.IssuePlace | Tylko zachowuje | API/stan, brak UI | Zachowanie | Długość/XML chars | R/E | T07 utrwala przez snapshot; brak edytora E2E | Model FA(3); brak jednoznacznego P7 | DecisionRequired | D02; opcjonalne 7 lub 10 |
| H12 Język PDF | D.PdfLanguage | H enum | Draft.PdfLanguage | Brak wyboru | API/stan | Zachowanie | Enum | R/E | T12 kontrakt; brak UI PDF | F§15, P11 | FutureStage | 11 |
| H13 Obowiązek KSeF | I.IsKsefRequired | H; Tenant.DefaultIsKsefRequired | GET, brak w Draft | Brak edytora | API, nie UI | Brak ścieżki formularza | Domena/stan; domyślność przy create | R; późniejsze komendy | T06, stan i uprawnienia; nie UI checkbox | F§9/27.1.1, P12–15 | FutureStage | Procesy 12–15 |
| S01 Sprzedawca — nazwa/NIP | P; źródło TaxEntity | PAR; TaxEntities | InvoicePartyDto + opcje | Read-only summary | API/UI | Snapshot; API przyjmuje nazwę | Związanie NIP z tenantem | R/E; brak ustalonej edycji profilu | T01/T04/T07 | F§2, P7 | Partial | 7, D01/D03 |
| S02 Źródłowy adres sprzedawcy | P.Address; brak w TaxEntity | PAR tak; profil nie istnieje | Party.Address tak; opcje bez adresu | Potrafi wyświetlić dostarczony | API/warunkowo UI | Brak drogi uzupełnienia w React | Approve wymaga adresu | R/E; profil wymaga ustalenia praw | T01 wstrzykuje adres, T07 dowodzi wymagalności | F§2, P7 | Missing | 7 po D01 |
| S03 Kraj / dwie linie adresu sprzedawcy | InvoiceAddress | PAR JSON | Address.CountryCode/Line1/Line2 | Wyświetla dostępne dane | API/warunkowo UI | Brak inicjalizacji źródłowej | Kod kraju, długości, XML | R/E | T01/T07; brak źródłowego round-trip React | F§2 | Partial | 7, D01/D02 |
| S04 Snapshot sprzedawcy po zmianie źródła | P | PAR + approval/history | GET/Draft | Zachowuje; porównuje nazwę/NIP | API/UI częściowo | Ręczny pełny refresh | NIP serwerowo, brak pełnego compare | R/E | T07 chroni zatwierdzenie; brak bezpiecznego refresh adresu UI | F§2/27.2.6 | Partial | 7, D03 |
| S05 Kontakty/korespondencja/GLN/EORI sprzedawcy | P.Contacts/CorrespondenceAddress/Eori | PAR JSON | Party pełny | Brak edytora i pełnej prezentacji | API/stan | Zachowanie poza zastąpieniem Party | Limity do 3 kontaktów, kraje/tekst | R/E | T07 częściowy snapshot; brak pełnego UI | Model; szersze FA(3) | DecisionRequired | D02; zwykle 10 |
| B01 Wybór aktywnego kontrahenta | P.SourceContractorId | PAR JSON, odczyt tenantowy Application | Party + Contractors GET | Lookup NIP/nazwy | API/UI | Tak | UI filtr aktywności, API kontrola tenanta | R/E | T01/T02/T04 | F§2; O4 UX | Complete | Ukończone 4C w przyjętym zakresie |
| B02 Pełna lista / wyszukiwanie bez tekstu | Nie wymaga nowej encji | Bez zmiany | Lista już istnieje | Brak wyników dla pustego tekstu | Lista API; lookup po tekście | Wybór przez lookup | Aktywność | R/E | T02 jawnie wyklucza osobny przycisk | F§2 kontra O4 UX | Complete | Zachować przyjęty selektor; nowa zmiana osobno |
| B03 Nabywca ręczny i odłączenie linku | P | PAR JSON | Party | Tak, checkbox i pola | API/UI | Tak | Identyfikatory/struktura | R/E | T01/T02, zachowanie danych | F§2, P7 | Complete | Ukończone 4C |
| B04 Dodanie nowego kontrahenta z faktury | Contractor/P | Kartoteka + PAR po wyborze | POST Contractor, GET ID | „Dodaj i wstaw”, pusty dialog | API/UI | Niezależny zapis kartoteki | Wymagana nazwa skrócona/adres według katalogu | E + istniejący dostęp kartoteki | T02 sukces ID/błąd/anulowanie | F§2 | Complete | Ukończone 4C |
| B05 GUS dla jednorazowego i przy dodawaniu | P/Contractor | Snapshot; katalog tylko po jawnej akcji | Contractors GUS | Na żądanie, wybór wyniku | API/UI | Tak; sam GUS nie zapisuje katalogu | NIP/REGON/KRS, kontekst i rewizja | R/E, tenant | T02 sprawdza brak zapisów kartoteki | F§2 | Complete | Ukończone 4C |
| B06 Zapis już wpisanego jednorazowego do kartoteki | P→Contractor | Brak dedykowanego przepływu | Istnieje create, brak mapowania/prefill Party | Brak | Nie | Nie z bieżącego Party | Różne limity/model adresu | E + zasady kartoteki | T02 testuje pusty dialog, nie tę funkcję | F§2, P7 | Missing | 7, D04 |
| B07 Nazwa nabywcy | P.Name | PAR | Party.Name | Edytowalna | API/UI | Tak, lokalnie | <=512, wymagana dla approve | R/E | T02/T04 | F§2 | Complete | Ukończone; diagnostyka G05 |
| B08 Rodzaj/numer identyfikatora | P.IdentifierKind/Identifier | PAR | Party | Nip/EuVat/Other/None | API/UI | Tak | NIP checksum, VAT UE, None bez numeru | R/E | T02 krajowy/brak; brak pełnej macierzy zagranicznej UI | F§2 | Partial | 7 |
| B09 Kraj VAT UE | P.IdentifierCountryCode | PAR | Party | Pole tylko EuVat | API/UI | Tak | Słownik prefiksów i składnia | R/E | K05; brak pełnego rzeczywistego UI testu | F§2 | Partial | 7 walidacja i przejścia identyfikacji |
| B10 Kraj innego identyfikatora | P.IdentifierCountryCode | PAR | Party | Brak pola dla Other | API/stan, nie UI | Tylko zachowanie starego | CountryCode FA(3) dla Other | R/E | Brak dedykowanej asercji UI; K06 | F§2 zagraniczni | Partial | 7, minimum D02 |
| B11 Adres nabywcy | P.Address | PAR | Address DTO | 2 linie i kraj | API/UI | Tak | Forma kraju, limity, XML; brak adresu ostrzeżenie approve | R/E | T02/T04 | F§2 | Complete | Ukończone w zakresie prostego adresu |
| B12 Różnice i refresh nabywcy | P + SourceContractorId | PAR | GET pełny; brak wersji Contractor DTO | Częściowy compare, stary lokalny katalog | API/UI częściowo | Zastępuje Party | Brak kontroli świeżości/pełnego diff | R/E | T04 zachowanie snapshotu; brak pełnego refresh UI→SQL | F§2/27.2.6 | Partial | 7, D03 |
| B13 Zmiana/dezaktywacja/brak źródła nabywcy | Contractor.IsActive + P | Kartoteka/PAR | Contractor DTO | Niepełna sygnalizacja źródła | API/stan częściowo | Zwykły zapis zachowuje stare | Prepare nie odrzuca IsActive=false | R/E | T02 filtr nowych wyborów; brak API macierzy zmiany aktywności | F§2, autonomia snapshotu | Partial | 7 porównanie; bez kasowania starego |
| B14 Wybór identyfikatora, gdy kontrahent ma kilka | P + ContractorData | PAR | Jeden aktywny rodzaj w Party | Stały priorytet NIP>UE>Other | API/UI tylko wybrany | Wybór ręczny przez pola | Bez oceny podatkowej | R/E | Brak dedykowanej asercji wyboru alternatywy | F§2 nie określa priorytetu | DecisionRequired | D07 opcjonalnie 7 |
| B15 Kontakty/adres korespondencyjny/GLN/EORI | P | PAR | Party pełny | Brak kontrolek; zachowuje | API/stan | Zachowanie; refresh może usunąć | K06 limity | R/E | T07 backend; brak wszystkich pól UI→SQL | Model FA(3), nie automatycznie P7 | DecisionRequired | D02; zwykle 10 |
| B16 BuyerLinkKey/CustomerNumber/statusy/PlPrefix | P | PAR JSON + audyt | Party/Qualification DTO | Bez edytora | API/stan | Zachowanie | Limity/enums/kwalifikacje | R/E; przyszłe sekcje | T07 częściowo CustomerNumber; brak edytora | F§22/27; P10 | FutureStage | 10; D06 tylko prezentacja braków |

### 5.3. Pozycje, produkty i finanse

| ID / pole lub funkcja / sekcja | Model | Persystencja | Kontrakt API | React | Odczyt | Zapis | Walidacja | Stan / prawa | Istniejące testy i granica | Źródło wymagania | Status | Proponowany etap |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| L01 GUID faktury/pozycji | I.Id/L.Id | Klucze, ValueGeneratedNever | GUID wejścia/GET | crypto.randomUUID, stabilne | API/stan | Tak | Niepuste, unikalne, własność | R/E | T02/T06/T08 | F§26.17/24, P7 | Complete | Ukończone |
| L02 Dodanie ręczne/Tab/usunięcie/duplikat | D.Lines | LIN, dzieci i Ordinal | Pełny Draft | Jest | API/UI | Tak | 10000, nowe ID kopii | R/E | T02/T09 | F§4, O4 | Complete | Ukończone 4C/6 |
| L03 Automatyczny pusty wiersz | Stan klienta | Nie zapisuje znacznika | Brak osobnego pola | Jest, raw/touch chronią | UI | Tylko świadoma treść w Draft | Nie usuwa ręcznych/zapisanych | E | T02 asercje Tab/zero/blur | O4 2026-12-12 | Complete | Ukończone |
| L04 Kolejność i Lp. | Kolejność D.Lines, LIN.Ordinal | Unikalny indeks dokument/ordinal | Kolejność tablicy | Odczytuje, bez sortowania | API/UI | Zapisuje kolejność | Repo przygotowuje ordinale atomowo | R/E + Version | T02/T08; testy SQL ordinal istnieją | F§4/26.17 | Complete | Ukończone w przyjętym zakresie |
| L05 Ręczna zmiana kolejności przez użytkownika | Ordinal już istnieje | LIN | Bez nowego kontraktu | Brak operacji góra/dół/drag | Nie w UI | API może zmienić tablicę | Stabilne GUID | E | Brak UI asercji | Brak jednoznacznego wymogu kontrolki | DecisionRequired | D08, opcjonalne |
| L06 Nazwa/jednostka | L.Description/Unit | LIN tekst | Line DTO | Edytory bezpośrednie | API/UI | Tak | Limity 512/256, approve wymaga | R/E | T02/T09 | F§4, A6 | Complete | Ukończone; walidacja pola §6 |
| L07 Ilość | L.Quantity | LIN decimal(22,6) | ExactDecimal? | raw + edytor | API/UI | Tak/null Draft | Skala/range, biznesowo >0 | R/E | T03/T09; +1 granice odebrane 6C | F§20, A4 | Complete | Ukończone |
| L08 Cena i typ Net/Gross | L.UnitPrice/PriceBasis | LIN decimal(22,8)/enum | ExactDecimal + enum | Edytor + konwersja backendu | API/UI | Tak/atomowa konwersja | Skala/range, ekonomiczna reprezentowalność | R/E | T03/T05/T02 | B2, 4B-C | Complete | Ukończone |
| L09 Metoda VAT dokumentu | D.VatMethod | H | Draft enum | 4 metody | API/UI | Tak | Wspólna metoda, bez alokacji | R/E | T03/T05 | B2 2026-12-03 | Complete | Ukończone |
| L10 Rabat pozycji | L.Discount | LIN JSON | Kind + required nullable Value | 3 rodzaje | API/UI | Tak, także błędny biznesowo | 4/2/8 miejsc, granice techniczne | R/E | T03/T04/T05 | F§4/20, O4 | Complete | Ukończone |
| L11 VAT/podstawa zwolnienia | L.TaxCode/ExemptionBasis + references | LIN + JSON/owned fields | Line DTO/reference DTO | Stawka, zw: dziedzicz/none/katalog/własny | API/UI | Tak | Konfiguracja, techniczne limity A/B/C | R/E; bez datowej oceny prawa | T03/T09 + odbiór 5 | F§20, O5 | Complete | Ukończone 5/6 |
| L12 Siedem szczegółów pozycji | L.ProductCode/Gtin/Pkwiu/Cn/Pkob/Gtu/Procedure | LIN kolumny | Line DTO | Full Width Row | API/UI | Tak | Długości, GTU i enum procedury | R/E | T02 siedem pól/fokus/zapis | F§4, O4 UX | Complete | Ukończone |
| L13 Data sprzedaży pozycji | L.SaleDate | LIN.date | Line.SaleDate | Natywny edytor w PerLine | API/UI warunkowo | Tak | Wymagana dla PerLine; inne tryby zabraniają wartości | R/E | T02 commit/cancel/save; brak wszystkich przejść | F§1/4 | Partial | 7, D05 |
| L14 Powiązanie i snapshot produktu | L.SourceProductId/ProductSourceSnapshot | LIN FK z tenantem + JSON | Line + source metadata | Jest | API/UI/diff | Serwer odtwarza; nie ufa przesłanemu snapshotowi | Wersje/konteksty/tenant | E+PR przy nowym wyborze | T08/T09 | A1–A6, PLAN-R01–R05 | Complete | Ukończone 6 |
| L15 Autouzupełnienie i wybór wielu | D.Lines + intencje | LIN po zapisie | resolve, porcje | Jest | API/UI | Atomowe apply | Zakres odpowiedzi, revison/version, limity | E+PR | T08/T09; odbiór 6C | F§3, O6C | Complete | Ukończone 6C |
| L16 Powtórzony ProductId i +1 | L.Quantity | LIN | Existing/new choice + resolve | Jest, wybór wiersza | API/UI | Zachowuje parametry starego | Dokładny zakres decimal(22,6) | E+PR | O6C: poprawka R01; T09 przekroje | F§3, A4 | Complete | Ukończone |
| L17 Produkt z pozycji | L + Product | Product niezależnie od LIN | CreateSource/LinkCreated | Wspólny ProductDialog | API/UI | Dwa niezależne zapisy | Bieżące prawa/fingerprint | E+PR+PW | T08/T09 | A3, O6B/C | Complete | Ukończone |
| L18 Porównanie i wybrane Refresh | Grupy snapshotu | LIN JSON | compare/resolve | 3 stany, maski, bulk | API/UI | Tylko wybrane grupy | Aktualność; Vat+Exemption razem | E+PR; stare bez PR zachowane | T09 maski/SQL | O6D, PLAN6D | Complete | Ukończone 6D |
| L19 Kopie i receptury źródeł | Kopia L + productCopySources | Wynik w LIN, receptura przejściowa | SourceSelection/CopySourceLineId | Kopie niezależne | API/stan/UI | Canonicalizacja po zapisie | Zamrożone pochodzenie, brak cykli | E, prawa dla nowych źródeł | T08/T09 | PLAN-R03, O6B/C/D | Complete | Ukończone; to nie kopia faktury |
| L20 Annex15 | L.Annex15 | LIN JSON | QualificationDecisionDto | Źródło i Refresh; brak ogólnego ręcznego edytora linii | API/compare | Z produktów i zachowanie | Stan kwalifikacji, bez wnioskowania prawnego | R/E+PR dla refresh | T09 wybrane/niewybrane grupy | A5, P10 dla adnotacji | Partial | Ukończony zakres 6; edytor 10 |
| L21 Rozszerzony TaxTreatment / OSS / marża | L.TaxTreatment | LIN owned | TaxTreatment DTO | Brak ogólnego edytora | API/stan | Zachowanie; zmiana VAT może resetować | Kalkulator odmawia nieobsługiwanym | R/E | T03/T07 | P10/P16, model nie oznacza gotowości | FutureStage | 10/16, bez algorytmów w 7 |
| L22 Kwota akcyzy | L.ExciseAmount | LIN, kwota | Line.ExciseAmount | Brak kontrolki | API/stan | Zachowanie | Kwota >=0, 2 miejsca, limity | R/E | Brak dedykowanej ścieżki React; backend K06 | Model FA(3), nie jawny P7 | DecisionRequired | D02; rekomendacja później |
| L23 Pary dodatkowego opisu linii | Det.AdditionalDescriptions.LineId | DET JSON | AdditionalDescriptionDto | Brak edytora | API/stan | Zachowanie; usuwane z usuniętą linią | Stabilny LineId, limity | R/E | T02/T03 częściowa ochrona danych rozszerzonych | F§8/22, P10 | FutureStage | 10 |
| C01 Kwoty linii i grup VAT | Wynik kalkulatora | LIN/TAX/H | LineResults/TaxSummaries/Totals | Odczyt | API/UI | Wyłącznie backend | B2/sales-v4/2 miejsca | R; wyliczenie przy E | T03/T05 | O4 | Complete | Ukończone |
| C02 VAT PLN | Wynik + E | H/TAX; LIN nullable | Totals/Groups/Lines | Grupy i stopka | API/UI | Wyliczenie backendu | Podstawy netto grup; brak kursu null | R/E | T03/T05 konkretne wartości | F§21, O4B-C | Complete | Ukończone; dostawcy 8 |
| C03 Niekompletne obliczenia | CalculationComplete/issues | H + nullable kwoty | Issues/missingData | Komunikat, częściowe linie | API/UI | Draft dopuszczony | Brak końcowej sumy z podzbioru | R/E | T03/T04 | F§26.5, O4 | Complete | Ukończone; pełna gotowość osobno |
| C04 Zgodność klient/backend | D + wynik | Backend autorytatywny | preview/convert | Debounce, Worker, komunikat różnicy | API/UI | Klient nie zapisuje swoich sum | Sygnatura finansowa; stale fences | R/E | T03/T05, ograniczenia oracle | F§26.8, P7 | Complete | Ukończone |
| C05 Globalny rabat | D.GlobalDiscount | H JSON | Jest do zachowania historii | Brak edytora/usuwania | API/alert | Tylko zachowanie żądania | Dodatni blokuje gotowość | R/E | T02/T05 | Decyzja 2026-12-04 | Deferred | 4B-B, bez wznowienia w 7 |

### 5.4. Płatności, walidacja i operacje

| ID / pole lub funkcja / sekcja | Model | Persystencja | Kontrakt API | React | Odczyt | Zapis | Walidacja | Stan / prawa | Istniejące testy i granica | Źródło wymagania | Status | Proponowany etap |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| P01 Jeden ręczny kurs | D.ExchangeRates/E | FX, historia | ExchangeRateDto | Rate/QuotedUnits/date | API/UI częściowo | Manual, max 1 | Dodatniość, skale, kierunek, data | R/E | T02/T05 | O4, P8 docelowo | Complete | Ukończone minimum |
| P02 NBP/ECB/kursy pozycji/krzyżowe | Fragment E; brak dostawcy/relacji per line | Brak kompletnego cache | Enum nie jest integracją | Brak | Metadane API; brak usługi | Brak procesu | Późniejsze techniczne reguły | Później | T05 tylko zadane kursy | P8 | FutureStage | 8 |
| P03 Metoda płatności 1–7 | Det.PaymentMethod | DET | Details | Prosty select | API/UI | Tak | Backend 1–8/null | R/E | T02 podstawy, T11 API | F§6, O4 | Complete | Minimum ukończone |
| P04 „Inna” + opis | Det.PaymentMethod/OtherPaymentDescription | DET | Kod 8 + tekst | Wysyła null + tekst | API/UI | Niepoprawna gotowość approve | PaymentMethodConflict | R/E | T11 poprawne 8; brak testu UI tego mapowania | F§6, obecny kontrakt | Partial | 7 ograniczona zgodność lub jawnie 8 |
| P05 Pierwszy termin płatności | Det.PaymentTerms | DET | Lista terminów | Tylko DueDate[0] | API/UI pierwszy | Tak; reszta zachowana | Data i opis terminu backend | R/E | T02/T11; brak autozmiany po dacie | O4 minimum; P8 | Partial | Ukończone minimum; reguły/hierarchia 8 |
| P06 Pierwszy rachunek ręczny | Det.BankAccounts | DET | BankAccountDto[] | Numer pierwszego | API/UI pierwszy | Tak; inne zachowane | Struktura FA(3), nie pełny IBAN | R/E | T02 usunięcie jednego; API banków osobno | O4 minimum, P8 | Partial | 8 dla pełnego modułu |
| P07 Kartoteka banków, faktoring, raty, wpłaty/saldo | Det fragmentaryczny | DET, brak pełnej kartoteki/harmonogramu | Część DTO już jest | Brak pełnego UI | API/stan częściowo | Zachowanie starych pól | Nie udawać księgi wpłat | R/E, przyszłe prawa | T11 backend round-trip | F§6/21, P8 | FutureStage | 8 |
| P08 Druga waluta i kurs umowny | Brak kompletnego modelu | Brak kompletnej persystencji | Brak pełnego kontraktu | Brak | Nie | Nie | Do ustalenia przy 8 | Później | Brak pełnego przepływu | F§21, P8 | FutureStage | 8; PDF 11 |
| V01 Walidacja wejścia liczbowego | raw/invalid + D | Tylko wartości reprezentowalne | ExactDecimal | Jest | UI | Blokuje tekst technicznie błędny | Składnia/skala/range serwera | E | T02/T03 | F§13/20 | Complete | Ukończone minimum |
| V02 Walidacja nazw/identyfikacji/krajów/dat | D/P | Po poprawnym zapisie | Issue.Path/Code/Message | Tylko część lokalna i serwerowa | API/alert/UI częściowo | Backend odrzuca techniczne błędy | K05/K06 | R/E | T04/T07; brak kompletnego frontendu | F§13, P7 | Partial | 7 |
| V03 Centralna lista pełnej gotowości | Wynik IssuanceValidation | Nie zapisuje samego sprawdzenia | validate-issuance Errors/Warnings | Niewykorzystany; tylko preview/HTTP | API; nie pełne UI | Nie dotyczy | Osobno Draft i approve | R do endpointu | T07 niezmienny GET; brak React | F§13, P7/P10 | Partial | 7, D06 |
| V04 Nawigacja do konkretnego pola | Issue.Path, stabilny LineId | Brak nowych danych | Istniejące path | GUID→nazwa; brak innych celów | UI częściowo | Nie dotyczy | Brak celu bezpieczny | R | T02 asercje wyłącznie description | F§13, P7 | Partial | 7 |
| V05 Dane po nieudanym zapisie | FormState/D | SQL atomowy | ProblemDetails/Version | Zachowuje lokalną rewizję | API/UI | Ponowienie jawne | Brak fałszywego sukcesu | E | T02/T03/T06 | F§13/14, O4 | Complete | Ukończone; UX konfliktu częściowy |
| V06 Poziomy/parametry/akceptacja ostrzeżeń | Fragmenty walidacji/snapshotów | Approval JSON | Pojedynczy Issue ma 3 pola | Brak pełnego kontraktu/UI | API częściowo | Brak pełnego dialogu | Nie tworzyć akceptacji podatkowych | R/A później | T06/T07 backend, brak przyszłego obiegu UI | F§26.14/15, P8/13/14 | FutureStage | Właściwe procesy; D06 granica |
| O01 Utwórz/ręczny PUT/ponowny GET | I/D | Cały agregat/transakcja | POST/PUT/GET | Jest | API/UI | Tak | Version, IDs, źródła, prawa | R/E | T02/T04/T08/T09 | P7 | Complete | Ukończone |
| O02 Trwałe OperationId create | Operation + I | Rejestr i historia | OperationResponse | Zamrożone pending/retry | API/UI częściowo | To samo żądanie, ten sam klucz | Inny payload konflikt | E | T02/T06 | F§26.23, P3/P7 | Complete | Ukończone create |
| O03 Konflikt/niepewny wynik/status operacji | I.Version/Operation | SQL rowversion/rejestr | 409/202/status endpointy | Komunikat, dane zachowane; brak narzędzia uzgodnienia | API/UI częściowo | Brak auto-merge | Version chroni zapis | R/E | T02/T06 | P7 minimum, P9 pełny obieg | Partial | 7 komunikaty; 9 pełny UX |
| O04 Approve/save-and-approve | I.Approval | Niezmienny snapshot/history | Endpointy istnieją | Brak akcji | API; bez procesu UI | Tylko API | Pełna walidacja, Version/Revision/OperationId | A; połączone także E | T06/T07 | F§9, P12–14 | FutureStage | Nie dodawać osobnego approve w 7 |
| O05 Unapprove | I, rezerwacje | Historia zachowana | Endpoint istnieje | Brak akcji | API | API | Bez aktywnej/finalnej rezerwacji i niepewności | U + R | T06 realne SQL/race | F§27.1.9; właściwy obieg | FutureStage | Razem z UI Approved, poza podstawowym 7 |
| O06 Delete Draft | I | Usuwa dzieci, zachowuje tożsamość/history/operacje | DELETE+Version | Brak akcji | API | API | Draft, prawa, rezerwacje | X+R | T06 brak odtworzenia przez replay | P9 | FutureStage | 9 |
| O07 Edycja zależna od praw/statusu | I.CanEditDraft/AllowedActions | Prawa tenantowe/version | GET AllowedActions | Read-only poza E/Draft | API/UI | Serwer egzekwuje | Bieżące prawa, tenant, CSRF | R/E | T02/T06/T12 | F§26.18, P7 | Complete | Ukończone; bez cache praw jako autorytetu |
| O08 Minimalna ochrona niezapisanych zmian | revision/raw/edytor | Pamięć | Brak nowej persystencji | confirm/blocker/beforeunload | UI | Ręczny zapis | Aktywny edytor też chroniony | E; utrata dostępu nadrzędna | T02 | P7, O4 | Complete | Ukończone minimum |
| O09 Autosave/lease/pełne wyjście | Brak lease formularza | Brak pełnej implementacji | Brak docelowego API lease | Brak | Nie | Nie | Wersja już istnieje | Później | Brak pełnego obiegu | P9 | FutureStage | 9 |
| O10 Preferencje tabel/sekcji ogólne | Stan lokalny UI | Brak wspólnej DB preferencji | Brak pełnego API | Szerokości sesyjne, brak resetu/trwałości | UI częściowo | Nie do DB | Użytkownik–tenant docelowo | Później | T02 layout nie dowodzi DB | F§17, P9 | FutureStage | 9; VAT preferencje już 5 |
| O11 Kopiowanie całej faktury | Brak procesu | Brak procesu | Brak komendy | Brak | Nie | Nie | Nowe ID/statusy/rewalidacja później | Później | T08 kopie linii nie dowodzą faktur | F§16, P9 | FutureStage | 9 |
| O12 Dodatkowe podmioty/kwalifikacje/rozliczenie/notatki | Participants/Fa3/Det/Notes fragmentaryczne | H/PAR/DET/Participants | Częściowe DTO | Brak pełnych sekcji | API/stan częściowo | Zachowanie znanych pól | Model techniczny i dostęp | R/E, dalsze prawa | T07/T11 backend, nie pełne UI | F§8/22, P10 | FutureStage | 10 |
| O13 XML/XSD/PDF własnej sprzedaży | Brak kompletnego generatora | Brak finalnych artefaktów sprzedaży | Brak właściwych endpointów | Brak | Importowany PDF jest inną funkcją | Brak | Nie utożsamiać XML chars z XSD | Później | Istniejące testy importu nie dowodzą eksportu | P11 | FutureStage | 11 |
| O14 Wystawienie/KSeF/kolejki/offline | Fundamenty stanów i numeracji | Fragmenty rezerwacji/operacji | Brak pełnego procesu | Brak | Stan API częściowo | Brak procesu | ProcessNotImplemented | Później | T06 celowo issue=false | P12–15 | FutureStage | 12–15 |
| O15 Marża/korekty/zaliczki/rozliczeniowe | Enums i referencje | Fragmenty | Backend odrzuca inne Kind | Brak | Fragmenty API | Brak obsługiwanej funkcji | Osobne algorytmy i formaty | Później | T07 odmawia marży/OSS | P16/P17 | FutureStage | 16/17 |

### 5.5. Najistotniejsze rozróżnienia danych

**Model i API bez UI:** IssuePlace, PdfLanguage, Notes, pełne Party, Annex15 do ręcznej zmiany, ExciseAmount, Participants/Fa3, pełne płatności i rozliczenie. To różne zbiory: część ma świadome późniejsze przypisanie, część wymaga D02. Nie są jedną listą obowiązkowych pól etapu 7.

**UI bez prawidłowej pełnej semantyki zapisu:** „Inna” zapisuje rozpoznawalny Draft, lecz nieprawidłowy kod dla zatwierdzenia; „Bez serii” może nie wyczyścić serii; przełączenie sposobu sprzedaży może zapisać wzajemnie sprzeczne daty. Nie wykazano utraty zapisanej poprawnej kwoty finansowej przez te przypadki.

**Odczyt bez edycji:** numer/statusy, zapisane wyniki, stare Approved, pola niewystawione w UI. Część ograniczeń jest wymagana. Odczyt w payloadzie nie oznacza, że użytkownik widzi tę wartość na stronie.

**Szczególne ryzyko utraty:** pełne zastąpienie Seller/Buyer podczas refresh i wybierania źródła; bezpośrednie mapowanie nabywcy nie przenosi kontaktów/korespondencji/EORI. Zwykły PUT bazujący na spread istniejącego Draft zachowuje szerszy payload; wyjątki intencyjne (zmiana VAT, waluty, usunięcie pozycji/rachunku) trzeba oceniać według ich zaakceptowanych reguł. Pomijanie ProductSourceSnapshot/SourceProductId w writeDraft jest **świadomą kompresją protokołu 6B**, a nie wykazaną utratą: backend zachowuje lub rekonstruuje źródło, co sprawdzają T08/T09.

**Pokrycie niepełne:** nie znaleziono adekwatnej końcowej asercji rzeczywistego React–API–SQL dla pełnego źródła sprzedawcy, bezpiecznego odświeżenia obu stron, wszystkich gałęzi zagranicznych identyfikatorów, zapisania jednorazowego do kartoteki ani „Inna” z walidacją gotowości. Istniejące testy odrębnych warstw nie wypełniają automatycznie tych luk.

## 6. Zidentyfikowane braki i niezgodności

Identyfikatory S7-G służą wyłącznie temu raportowi. Nie są nowymi pozycjami formalnego rejestru audytu i nie zmieniają odbiorów 1–6. „Statycznie wykazane” oznacza zgodny przepływ instrukcji w kodzie, bez wykonania reprodukcji.

| ID | Ustalenie i podstawa | Skutek / granica dowodu | Wstępna przynależność |
|---|---|---|---|
| **S7-G01** | TaxEntity oraz FormOptionsAsync nie mają adresu, UI SellerSummary jest tylko odczytowe; IssuanceValidator.Party wymaga adresu sprzedawcy [K02/K05/K06/K10] | Nowa faktura tworzona wyłącznie tym UI nie ma jak otrzymać adresu ze źródła. Nie dotyczy dokumentu już uzupełnionego przez API. Test summary z gotowym adresem nie usuwa braku | Konieczne uzupełnienie 7; D01/D02 |
| **S7-G02** | PrepareAsync kontroluje NIP sprzedawcy, ale przyjmuje jego pozostałe dane od klienta [K05] | Brak pełnej serwerowej realizacji „sprzedawca tylko ze źródła lub zachowanego snapshotu”. To luka zgodności wymagania, bez dowodu naruszenia cudzej tożsamości/tenanta | 7 po D01/D03; potrzebna zgodność starych dokumentów |
| **S7-G03** | sellerChanged/buyerChanged mają niepełny zakres porównania; przycisk refresh używa opcji/listy z otwarcia i zastępuje cały Party [K02/K04] | Przykład statyczny: zapisany Seller z adresem + zmieniona nazwa TaxEntity → widoczny refresh → options.seller bez adresu zastępuje stary obiekt. Potencjalny zapis braku adresu. Brak nowej częstości/śladu runtime | 7; D03, bez cichej aktualizacji |
| **S7-G04** | Zmiana saleDateMode nie czyści SaleDate, SalePeriod i dat linii, poza ustawieniem SameAsIssueDate [K02]; pełny walidator wymaga rozłączności [K06] | CommonDate z dzisiaj → Period z poprawnym od/do nadal ma CommonDate w payloadzie; analogicznie PerLine → inny tryb pozostawia daty linii. Zapis Draft jest dopuszczony, gotowość approve odmawiana. Nie zmieniać walidatora dla obejścia | 7; D05 określa ergonomię |
| **S7-G05** | Klient nie używa validate-issuance; lista łączy preview/HTTP. Link błędu zawsze ustawia description, brak celu nagłówka i otwierania szczegółów [K02/K06/K11] | Możliwe finansowe Complete przy brakującym nabywcy/adresie/nazwie. T02 sprawdza poprawny GUID dla description; nie dowodzi nawigacji do innego pola | 7 nawigacja; pełna gotowość D06 |
| **S7-G06** | onChange płatności dla „other” ustawia PaymentMethod=null, OtherPaymentDescription=''; walidator wymaga metody 8 przy niepustym opisie [K02/K06] | Po wpisaniu opisu zapis Draft może się udać, a validate-issuance zwróci PaymentMethodConflict. Statyczny kontrprzykład; test T11 dostarcza 8 z API, nie przez UI | Ograniczona poprawka zgodności 7 lub jawny pakiet 8; nie rozbudowa płatności |
| **S7-G07** | UI nie edytuje kraju Other; zmiana IdentifierKind zachowuje numer/kraj, mapping kontrahenta bierze pierwszy według priorytetu [K02/K05] | Nabywca zagraniczny ma niepełny przepływ. None ze starym numerem odmawiane przez backend. Nie wolno zgadywać kraju opodatkowania z kraju adresu | 7 minimum; alternatywy identyfikatorów D07 |
| **S7-G08** | ContractorDialog wywoływany bez prefill; brak komendy/UI zapisania bieżącego jednorazowego [K02/K13] | Wymaganie F§2 pozostaje niewykonane. Proste skopiowanie Party do Contractor jest niejednoznaczne: 512 vs 500 znaków, obowiązkowa nazwa skrócona, adres swobodny vs strukturalny | 7 po D04, bez cichego cięcia/parsingów |
| **S7-G09** | „Bez serii” wysyła null, PrepareAsync przyjmuje poprzednią/default [K02/K05] | Pusta opcja sugeruje intencję inną od istniejącego kontraktu. Nie jest to dowód uszkodzenia numeracji | 7: opisać lub ograniczyć opcję zgodnie z kontraktem; nie wymaga zmiany reguł numeracji |
| **S7-G10** | 409/niepewny wynik mają ogólny komunikat; UI nie rozróżnia kodów/rejestru operacji w pełnym obiegu [K02/K11/K14] | Zachowanie danych i RowVersion działają. Brak wygodnego rozwiązania konfliktu lub jednoznacznego uzgodnienia wyniku w widoku, bez dowodu podwójnego create | 7 czytelność i bezpieczne ponowienie; pełny konflikt/lease 9 |
| **S7-G11** | Brak jawnej prezentacji stanu/numeru, część błędów ma techniczne ścieżki, brak pełnej lokalizacji komunikatu checkboxa („powi?za?...”) [K02] | Problemy informacyjne, nie przesłanka przebudowy layoutu. Numer Draft powinien zostać nienadany | Niewielkie uzupełnienia 7 |
| **S7-G12** | Niewystarczające asercje przekrojowe dla G01/G03/G04/G06/G07/G08; indeks §4.9 odróżnia mock i SQL | Brak testu nie dowodzi innej usterki. Przed przyszłym odbiorem trzeba wykazać konkretne scenariusze i zachowanie szerszych snapshotów | Weryfikacja przyszłej implementacji 7; bez nowych testów teraz |

Nie klasyfikuje się jako nowe braki: wycofanego WPF, Deferred 4B-B, braku wystawiania/XML/PDF, nieimplementowanych preferencji DB/lease, zgodnych różnic B2, pomijania odtwarzalnych metadanych produktów ani zaakceptowanego powrotu obu zapisów do listy.

## 7. Granice względem późniejszych etapów

| Obszar | Rzeczywiste przypisanie i istniejące fundamenty | Granica etapu 7 |
|---|---|---|
| Ręczny kurs i VAT PLN | Minimum 4B-C/4C ukończone; algorytm sales-v4 | Zachować i poprawnie prezentować; bez zmiany algorytmu |
| Cache NBP/ECB, kursy pozycji, daty tabel/pochodzenie, ręczne odstępstwa | **8**, zgodnie z głównym planem, z uwzględnieniem wycofania interpretacji prawa 2026-12-13 | Nie tworzyć dostawców ani automatycznych sugestii podatkowych |
| Atomowa zmiana waluty z cenami produktów | Pierwotnie również opis w **8**, faktycznie odebrana w **6D/6E** | Uznawać za ukończoną; nie przenosić ponownie ani upraszczać |
| Kartoteka rachunków, IBAN, domyślność, snapshoty | **8**; obecnie tylko numery w dokumencie/strukturalny walidator | Nie budować kartoteki bankowej w 7 |
| Płatności, raty, wpłaty, saldo, warunki kontrahenta | **8**; proste pola i częściowe DTO istnieją | Zachować dane; dopuszczalna propozycja punktowej zgodności „Inna”, bez harmonogramu/rozrachunków |
| Druga waluta i kurs umowny | **8**, prezentacja PDF **11** | Nie dodawać drugiej waluty w 7 |
| Autosave | **9**; ręczny zapis już działa | Nie dodawać debounce zapisu ani lokalnej kopii faktury jako zastępstwa |
| Lease i współbieżność edycji | **9**; RowVersion/rejestr operacji i blokady transakcyjne z **3/6** już istnieją | Zachować kontrolę wersji, dane po odmowie i czytelność komunikatów; bez lease |
| Preferencje ogólne użytkownik–tenant | **9**; **VAT/podstawy mają już preferencje DB z 5** | Nie nazywać wszystkich preferencji brakującymi; nie dodawać ogólnego magazynu w 7 |
| Kopiowanie całych faktur | **9**; **kopie pozycji i receptur odebrane w 6** | Nie mylić obu funkcji |
| Usuwanie Draft i pełny dialog wyjścia | Backend usuwania z **3E**; docelowy UI z lease w **9** | Minimum ochrony już spełnione; bez automatycznego przesunięcia Delete do 7 |
| Dodatkowe podmioty/wielorole, przedstawiciel, kwalifikacje/adnotacje | **10**, fragmenty modelu z 3; bez interpretera prawa po 2026-12-13 | Bez pełnej sekcji w 7. D06 dotyczy wyłącznie pokazywania granicy gotowości |
| Dokumenty powiązane, transport, pliki, dodatkowe opisy/notatki | **10**, niektóre DTO/relacje istnieją | Nie otwierać wszystkich gałęzi FA(3) tylko dlatego, że istnieją |
| Obciążenia/odliczenia | UI **10**; kalkulator/DTO backendowe istnieją wcześniej | Zachować wartości niewidoczne; nie budować nowego modułu rozrachunków |
| Generator XML FA(3), XSD i PDF Draft | **11**; PDF Imported StoredInvoice nie jest tą funkcją | Brak eksportera nie jest zadaniem 7; XML chars w walidatorze nie zastępują XSD |
| Wystawienie poza KSeF, edycja/anulowanie lokalnego Issued | **12**, z istniejącymi fundamentami domeny/numeracji | Bez nowego procesu i przycisku Wystaw w 7 |
| Online KSeF, trwały wynik wysyłki, UPO, nieznany wynik | **13**; SDK i CredentialService nie stanowią gotowego procesu | Bez wywołań live, numeracji wysyłkowej i własnego „sukcesu” przed wynikiem |
| Automatyczne wystawianie, trwała kolejka, powiadomienia | **14** | Bez harmonogramu i obietnicy pracy bez zalogowania |
| Offline, techniczne naprawy, terminy i QR | **15** | Bez fallbacku i merytorycznych zmian wystawionego offline |
| VAT marża | **16**, po standardowych etapach | Nie odblokowywać samego znacznika przez zmianę walidatora |
| Korekty, zaliczki i rozliczeniowe | **17** | Nie udostępniać enumów jako działających rodzajów |
| Rabaty globalne | Osobno **4B-B Deferred**, bez nowego terminu | Nie włączać do 7 ani do „domknięcia” kalkulacji |

Główny plan wciąż zawiera historyczne odwołania do analiz prawa i automatycznych kwalifikacji. Późniejsza nadrzędna decyzja 2026-12-13 wycofuje takie działanie aplikacji również dla 8–17. Niniejszy raport zachowuje **przynależność etapów**, ale nie zleca wycofanego silnika pod nową nazwą. Nie przeprowadzono nowej wykładni prawa ani weryfikacji aktualności zewnętrznych specyfikacji.

## 8. Architektura i ryzyka techniczne

### 8.1. Ocena struktury i stanu

Istniejący podział jest wystarczającą podstawą: SalesInvoiceForm koordynuje dokument i zapis, reducer posiada dane/revision/raw/invalid, LineGrid/LineDetails obsługują edycję, useCalculation odpowiada za preview, a hooki produktów za własne operacje. App/Session/ApiClient utrzymują kontekst. Domain wylicza i kontroluje strukturę/stany, Application rozstrzyga źródła/prawa, Infrastructure zapisuje agregat, API mapuje kontrakty [K01–K15].

Nie wykazano konieczności nowego globalnego store, frameworka formularzy, mediatora, mikrousługi ani zmiany bazy. Ewentualne wydzielenie spójnego edytora danych strony lub mapowania błędu jest lokalną organizacją komponentów, nie pretekstem do przebudowy całego formularza.

Luźne indeksy [key:string]:unknown w typach React umożliwiają zachowanie szerszego payloadu. Nie dają jednak kontroli kompletności mapowań. readInvoice sprawdza jedynie część kontraktu, m.in. nie waliduje szczegółowo każdego Party/Line/Action i wszystkich kwot linii. Nowe kontrolki wymagają jawnych typów i sprawdzenia używanych danych, bez redukcji obiektu do widocznych pól. Nie ma potrzeby przy okazji przepisywania wszystkich walidatorów DTO klienta.

### 8.2. Bezpieczeństwo, integralność i zgodność danych

Tenant jest brany z uwierzytelnionego kontekstu i X-Tenant-Id, nie z dowolnego pola formularza. Repozytorium i źródła filtrują tenant; klucze produktów/dzieci są złożone, uprawnienia są ponownie weryfikowane w kontrolowanym zapisie. Nowy profil sprzedawcy musi zachować tę samą granicę. **Samo powiązanie TaxEntity nie jest uprawnieniem do modyfikowania danych wspólnych wszystkich tenantów tego NIP** [K10/K15].

SourceContractorId w Party jest przechowywany w JSON i weryfikowany przez Application. Brak SQL FK do kontrahenta nie jest pozwoleniem na brak tenantowego odczytu. Aktywność kontrahenta jest filtrem UI, nie pełną regułą PrepareAsync; stary snapshot i nowy wybór to odrębne przypadki.

GET rozdzielonego agregatu utrzymuje ochronę dokumentu, odczytuje dzieci w tenancie i sprawdza końcową RowVersion. PUT ma transakcyjne przygotowanie, blokadę dokumentu i kontrolę wersji przed stagingiem. Przy zmianie kolejności zachowana jest atomowość ordinali. Nie należy zamieniać tych zapisów na niezależne requesty pól.

OperationId dotyczy komend biznesowych, a zwykły PUT ma własną kontrolę Version. Zamrożone wersje hashy i projekcji snapshotów nie mogą zostać zmienione przez automatyczne dopisanie nowego pola. Dodanie źródła sprzedawcy lub nowych intencji refresh wymaga oceny hasha/projekcji i kompatybilności **tylko w zmienionym zakresie**. Odczyt starego Approved nie ma przeliczać wyników, uzupełniać adresu ani tworzyć pochodzenia, którego wcześniej nie zapisano.

Nie ma lease edytora, ale istnieje optimistic concurrency i ochrona transakcyjna; brak lease nie jest brakiem wszelkiej współbieżności. Podobnie zachowane snapshoty i ręczny refresh nie są automatycznym połączeniem ze źródłem.

### 8.3. Wpływ potencjalnych uzupełnień na warstwy

„Warunkowo” oznacza zależność od wybranego wariantu, nie zgodę na jego wdrożenie.

| Potencjalny zakres | React | Kontrakty API | Backend | Model domenowy | Migracja | Zmiana architektury |
|---|---|---|---|---|---|---|
| Status/nienadany numer, teksty i właściwy cel błędu | Tak | Zwykle nie | Zwykle nie | Nie | Nie | Nie |
| Spójne przejścia dat według istniejących reguł | Tak | Nie, jeśli użyte obecne pola | Bez zmiany reguł walidacji | Nie | Nie | Nie |
| Kod 8 „Inna” | Tak | Nie | Nie, reguła już istnieje | Nie | Nie | Nie |
| Kraj identyfikatora Other i walidacja techniczna pól | Tak | Nie dla Party; katalog nie ma osobnego pola kraju identyfikatora | Ewentualne doprecyzowanie mappera, bez podatkowego wnioskowania | Zwykle nie; zmiana katalogu warunkowa | Zwykle nie; katalog warunkowo | Nie |
| Pełny profil źródłowy sprzedawcy D01 | Tak: osobne ustawienia + summary/refresh | Prawdopodobnie nowe/rozszerzone operacje profilu; Party już ma adres | Tak, autorytatywne źródło i prawa | Tak dla źródła; niekoniecznie dla faktury | **Tak, jeśli dodane trwałe źródło danych** | Nie jest z góry konieczna; globalne TaxEntity wymaga osobnej oceny uprawnień |
| Porównanie/bezpieczny refresh stron D03 | Tak | Obecne odczyty wystarczą do wariantu minimum; wersjonowany compare warunkowo | Tak dla egzekwowania sprzedawcy; inne ścieżki zależą od wariantu | Snapshot może pozostać; metadane źródła warunkowo | Tylko przy nowych trwałych danych | Bez nowego systemu snapshotów |
| Zapis jednorazowego do kartoteki D04 | Tak, prefill i świadome pola | Istniejące Contractor create/get mogą wystarczyć | Zwykle istniejący serwis; mocniejsza idempotencja osobno do oceny | Nie przy użyciu obecnych modeli | Zwykle nie | Nie |
| Prezentacja pełnej gotowości D06 | Tak | Obecne Errors/Warnings dla minimum; parametry/ack wymagałyby rozszerzenia | Niezapisująca walidacja już jest; wariant niezapisanego Draft warunkowo | Bez zmiany algorytmów | Zwykle nie | Nie |
| Opcjonalne przestawianie pozycji D08 | Tak | Nie | Dotychczasowy PUT/ordinale | Nie | Nie | Nie |
| Autosave/lease/pełne preferencje | Poza 7 | Poza 7 | Poza 7 | Ocenia etap 9 | Ocenia etap 9 | Brak zlecenia |

Nie zakłada się uniwersalnej migracji SalesInvoice tylko dlatego, że rozbudowany zostanie React. Znaczna część pól już ma pełną persystencję. Nie należy jednak obiecywać rozwiązania źródła sprzedawcy wyłącznie zmianą React przy jednoczesnym zachowaniu obecnego wymagania źródłowości.

### 8.4. Wydajność i rozszerzalność

Wirtualizacja grida ogranicza DOM, a Worker odciąża kalkulację powyżej 200 linii. Nie usuwa kosztu strukturalnych kopii Draft, serializacji, sieci, odczytu całego dokumentu i backendowej kalkulacji. useCalculation zależy od całego state, więc zmiana niefinansowego pola może ponowić lokalne liczenie i preview po debounce. Samo otwarcie panelu nie powinno zmieniać biznesowej rewizji, co chronią testy.

W kodzie istnieją wyszukiwania liniowe wewnątrz przetwarzania kolekcji, np. dopasowywanie wyników po ID i ApplyBusinessData. To wskazanie miejsc potencjalnego kosztu, **bez nowej diagnozy wąskiego gardła**. Dodanie wielu obserwatorów lub renderowanie pełnych diff wszystkich pozycji na każdą literę zwiększałoby ryzyko; użyć już istniejących wzorców porcjowania/stronicowania.

Zapis create/PUT/save-and-approve ma limit **8000000 B**, a preview/resolve/compare domyślnie **4000000 B**. 10000 linii to limit liczby, nie gwarancja zmieszczenia każdej kombinacji tekstów i metadanych w każdym endpointcie. Pełny profil/dodatkowe snapshoty mogą podnieść payload. Nie proponuje się automatycznego podnoszenia limitów, usuwania dowodów pochodzenia ani dzielenia biznesowego PUT na niespójne części.

Pełna lista kontrahentów i wyniki lookup są lokalne; nie ma dowodu skali 100000 kontrahentów analogicznego do produktów. Wspólna lista sprzedaży wykonuje dodatkowe GET dla Draft. Rozszerzanie jej na Approved/Issued lub pełna przebudowa listy wymaga odrębnego zakresu, nie wynika z uzupełnienia podstawowego formularza.

### 8.5. Wpływ pięciu otwartych Low

| Low | Związek z potencjalnym 7 | Obowiązująca granica |
|---|---|---|
| S6E-AUD-R02 | Większy payload lub więcej odczytów źródeł może zwiększyć czas blokad. Kontrolowany 409 writera i luki końcowych kontroli dużej próby pozostają | Nie obiecywać braku deadlocków/SLA. Osobno zlecane pomiary z korelacją HTTP/SQL/OS; brak automatycznej naprawy w 7 |
| S6E-REAUD-R01 | Zmiana React/grida/helperów wymaga uwzględnienia znanych timeoutów przygotowania/teardown w przyszłej weryfikacji | Zachować ślady i deadline; brak zamknięcia samym retry. Analiza statyczna ich nie bada ani nie zamyka |
| S6B-AUD-R03 | Więcej pól może częściej dojść do granicy body, gdzie nadal jest 500 zamiast 413 | Zachować istniejące limity i dane po błędzie; naprawa statusu HTTP wymaga osobnego zakresu |
| OPT1-AUD-R01 | UI bez zmiany EF/zapytań nie naprawia ani nie rozszerza parsera interceptora | Przy zmianie objętego zapytania/EF wrócić do kontroli, zgodnie z rejestrem; nie przebudowywać teraz repozytorium |
| 4C-REAUD-R01 | Historyczny niepoprawny rabat globalny może dać mylący lokalny kod przy 503 | Powrót z 4B-B; nie używać 7 do odblokowania rabatu albo zmiany kwot |


