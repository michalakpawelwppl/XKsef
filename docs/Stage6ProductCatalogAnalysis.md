> **Formalny odbiór 6D — decyzja właściciela 2026-12-26:** 6D (D0–D7, D-F01–D-F20, PLAN6D-R01–R04 i dwanaście kryteriów w zweryfikowanym zakresie) **zaakceptowane i zamknięte** na podstawie niezależnego reaudytu. **S6D-AUD-R01 i S6D-AUD-R02 formalnie zamknięte. Nowy formalny baseline 6472/6472: +177 do 6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1223, standardowy Playwright 383 — jeden pełny przebieg, retries=0, rzeczywiste React–API–SQL 67). Powtórzone pierwotne próby audytu **81/81** oraz nowe **22/25** pozostają oddzielnie, poza baseline. Trzy niezgodne wykonania nowych prób dotyczą **S6D-REAUD-R01 / REM-O01: Low, otwarte, nieblokujące**, jawnie zaakceptowanego przez właściciela; problem utraty kliknięcia szczegółów nie jest naprawiony. S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące; 4B-B Deferred, problemy WPF i ograniczenia dowodowe/pomiarowe zachowane. **6A–6D zamknięte; cały etap 6 nieodebrany; 6E nierozpoczęte, oczekiwanie na osobne zlecenie bez jego analizy/przygotowania/implementacji.** Przed odbiorem zgodność źródeł reaudytu 1275/1275 i manifestów dowodów potwierdzona; bez zmiany kodu/testów, ponawiania regresji, operacji bazy roboczej i live KSeF/GUS. Jeden commit i zwykły push jawnie zlecone przez właściciela. [Raport odbioru](Stage6DAcceptance20261226.md), [rejestr otwartych ustaleń](OpenFindings.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-22 — implementacja 6D:** zaakceptowane D0–D7, D-F01–D-F20 oraz PLAN6D-R01–R04 zaimplementowane i zweryfikowane. **6D oczekuje na osobno zlecony niezależny audyt i decyzję właściciela; bez formalnego odbioru.** Końcowa regresja **6416/6416**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1181, standardowy Playwright 375 (jeden pełny przebieg, retries=0), rzeczywiste React–API–SQL 61; 0 błędów/pominięć/flaky w zestawach końcowych. **+121 względem formalnego baseline 6295/6295, który pozostaje bez zmian**; dodatkowe 72 przypadki reaudytu 6C i powtórzenia poza liczeniem. Addytywny odczyt compare, świadomy częściowy Refresh i zmiana waluty z cenami; zachowane A1–A6, PLAN-R01–R05, kopie/receptury, S6C-AUD-R01, finanse i limity. M01–M03 obejmują pełne operacje do 10000 linii/100000 produktów z jawnymi ograniczeniami lokalnych pomiarów, bez SLA. 6A/6B/6C pozostają zamknięte; **6E nierozpoczęte, cały etap 6 nieodebrany**. S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. WPF poza rozwojem i obowiązkową regresją, jego problemy nienaprawione. Brak zmian modelu/migracji/zależności, operacji bazy roboczej/produkcyjnej i live KSeF/GUS; własne izolowane zasoby posprzątane. Bez commita/push i niezależnego audytu w sesji implementacyjnej. **Punkt wznowienia: osobno zlecony niezależny audyt 6D.** [Raport, macierze, pomiary, ograniczenia i manifesty](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md). Wcześniejsze statusy poniżej opisują historię sprzed implementacji 6D.

> **Formalny odbiór 6C — decyzja właściciela 2026-12-22.** Właściciel przyjął pozytywny niezależny reaudyt i z datą **2026-12-22 formalnie zaakceptował i zamknął 6C (C0–C6, C-F01–C-F12, PLAN6C-R01–R04, dziesięć kryteriów) oraz S6C-AUD-R01**. Nowy formalny baseline **6295/6295**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362 (jeden pełny przebieg), rzeczywiste React–API–SQL 39; 0 błędów/pominięć/flaky w końcowych zestawach, **+156 do 6139, +24 do 6271**. Dodatkowe 72 przypadki reaudytu i historyczne próby poza baseline. Manifesty przed odbiorem zgodne: źródła 1254/1254, audyt 150/150, poprawka 158/158, reaudyt 194/194; kod bez zmian po reaudycie. **6A/6B/6C zamknięte; cały etap 6 nieodebrany. Punkt wznowienia: 6D — przygotowanie szczegółowego planu odświeżania danych produktów na fakturze i obsługi zmiany waluty; 6D/6E nierozpoczęte, oczekiwanie na osobne zlecenie.** S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. A1–A6, PLAN-R01–R05, ograniczenia dowodowe/pomiarowe i ostrzeżenia zachowane; WPF poza rozwojem, problemy nienaprawione. Odbiór bez ponawiania regresji i operacji bazy roboczej/live KSeF/GUS; właściciel jawnie zlecił jeden commit i zwykły push. [Rejestr odbioru i ograniczenia](Stage6CAcceptance20261222.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy — poprawka S6C-AUD-R01: 2026-12-21.** Właściciel przyjął wynik niezależnego audytu 6C (6271/6271, dodatkowe 25/27, jedno blokujące Medium) i zlecił wyłącznie R01. Poprawka S6C-AUD-R01 zaimplementowana i zweryfikowana wykonawczo: **6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1110, standardowy Playwright 362, rzeczywiste React–API–SQL 39), 0 błędów/pominięć/flaky; **+24 do 6271/6271, +156 do formalnego baseline 6139/6139**. Dokładny zakres wyniku +1 jest sprawdzany przed resolve i zastosowaniem w reducerze; odmowa zachowuje cały Draft, dialog, zaznaczenie i rozstrzygnięcia. **R01 nie jest formalnie zamknięte, 6C i cały etap 6 nieodebrane; wymagany osobno zlecony niezależny reaudyt i decyzja właściciela.** Formalny baseline **6139/6139 pozostaje bez zmian**; próby audytowe nie zostały automatycznie doliczone. 6A/6B zamknięte, S6B-AUD-R03 otwarte Low poza zakresem bez naprawy, 4B-B Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. A1–A6, PLAN-R01–R05 i PLAN6C-R01–R04 zachowane; bez zmian backendu, HTTP, modelu, migracji, zależności, algorytmów finansowych i limitów. 6D/6E nierozpoczęte; bez rozwoju WPF, operacji bazy roboczej/produkcyjnej, live KSeF/GUS, commita/push i reaudytu we własnej sesji implementacyjnej. [Raport poprawki i dowody](../artifacts/stage6c-remediation/Stage6CRemediation20261221.md), [historyczny audyt](../artifacts/stage6c-audit/Stage6CIndependentAudit20261221.md). Wcześniejsze statusy poniżej są historią.

> **Status wykonawcy 2026-12-21 — implementacja 6C:** zaakceptowane przez właściciela C0–C6 oraz PLAN6C-R01–R04 wykonane i zweryfikowane. **6C zaimplementowany, oczekuje na osobno zlecony niezależny audyt i decyzję właściciela; bez formalnego odbioru.** Końcowa obowiązkowa regresja **6271/6271** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1092, standardowy Playwright 358, rzeczywiste React–API–SQL 37), 0 błędów/pominięć/flaky; **+132 do formalnego baseline 6139/6139, który pozostaje bez zmian** (React +90, Playwright +27, realne +15). Nowe kontrolki React/AG Grid i persystencja SQL zweryfikowane; pomiary kartoteki 100 tys. i dokumentów do 10000 pozycji z jawnymi ograniczeniami. 6A/6B pozostają formalnie zamknięte, S6B-AUD-R01/R02 zamknięte; **S6B-AUD-R03 otwarte Low, nieblokujące, poza zakresem, bez naprawy**. A1–A6, PLAN-R01–R05, backend/kontrakty/model/migracje/zależności/algorytmy i limity zachowane. Wyłącznie własne syntetyczne bazy, własny host/baza/keyring posprzątane; bez operacji bazy roboczej/produkcyjnej, rozwoju WPF, commita/push i niezależnego audytu w sesji implementacyjnej. **6D/6E nierozpoczęte; punkt wznowienia: decyzja właściciela o niezależnym audycie 6C.** Cały etap 6 nieodebrany; 4B-B Deferred, OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. [Raport, macierze, ograniczenia i manifesty](../artifacts/stage6c-implementation/Stage6CImplementation20261221.md). Po raporcie praca zatrzymana. Wcześniejsze statusy poniżej są historią.

> **Formalny odbiór 6B — decyzja właściciela 2026-12-20:** pakiet B1–B6 i dziewięć kryteriów zakończenia zaakceptowane; **6B formalnie zamknięty**, S6B-AUD-R01/R02 formalnie zamknięte po pozytywnym ponownym audycie, 0 nowych ustaleń. Nowy formalny baseline **6139/6139** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22), **+145 do 5994/5994**; dodatkowe **27/27** scenariuszy audytowych poza baseline. Pierwotna implementacja i pierwszy audyt 6106/6106; poprawki i reaudyt 6139/6139. Manifest poprawek 11227/11227, reaudytu 3411/3411 zgodne przed odbiorem; kod bez zmian po audycie. **S6B-AUD-R03 pozostaje otwarte Low, nieblokujące, poza zakresem 6B (500/413), bez naprawy.** 6A pozostaje zamknięte, cały etap 6 nieodebrany. **Punkt wznowienia: 6C, nierozpoczęty; oczekiwanie na osobne zlecenie, bez analizy/przygotowania/implementacji 6C–6E.** A1–A6, PLAN-R01–R05 i rzeczywiste ograniczenia audytów zachowane; WPF poza rozwojem i obowiązkową regresją. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. Odbiór bez ponawiania regresji/audytu i bez operacji bazy roboczej; jeden końcowy commit i zwykły push jawnie zlecone przez właściciela. [Rejestr odbioru i ograniczenia](Stage6BAcceptance20261220.md). Wcześniejsze statusy poniżej są historią, zastąpioną tą decyzją.

> **Formalny odbiór 6A — decyzja właściciela 2026-12-17:** pakiet 6A, S6A-AUD-R01–R06 i S6A-REAUD-R01/R02 zaakceptowane i zamknięte na podstawie końcowej niezależnej weryfikacji i jej manifestu. Nowy formalny baseline **5994/5994** (.NET bez WPF 4650, GUS offline 13, React 983, standardowy Playwright 331, rzeczywiste React–API–SQL 17), **+234** względem 5760/5760; 1128 dodatkowych niezależnych wykonań bez doliczania. A1–A6, PLAN-R01–R05 i jawne ograniczenia zachowane. Cały etap 6 nieodebrany; 6B–6E nierozpoczęte. **Punkt wznowienia: 6B — powiązania produktów z pozycjami faktur, resolver i snapshoty. Status: nierozpoczęty.** 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące; WPF definitywnie poza rozwojem i obowiązkową regresją, problemy zachowane. Bez operacji bazy roboczej i ponawiania regresji/audytu. [Rejestr odbioru i ograniczenia](Stage6AAcceptance20261217.md). Poniższe wcześniejsze statusy są historią, zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-17 — pakiet naprawczy 6A:** na zlecenie właściciela zaimplementowano S6A-AUD-R01–R06. Pełna świeża regresja **5931/5931** (.NET bez WPF 4626, GUS offline 13, React 959, standardowy Playwright 322, rzeczywiste API/SQL 11), 0 błędów/pominięć; **+107** względem 5824/5824. SQL dla stron 1/50/100: 8/8/8 rund protokołu i 24/24/24 z rzeczywistą autoryzacją repozytorium. Gotowe do osobno zleconego niezależnego reaudytu. Ustalenia nie są formalnie zamknięte, 6A/etap 6 pozostają nieodebrane; 6B–6E nierozpoczęte. Formalny baseline etapu 5 nadal **5760/5760**. Wyłącznie izolowane bazy testowe; bez operacji bazy roboczej, nowych migracji, commita/push. Raport: [Stage6AAuditFixes20261217.md](Stage6AAuditFixes20261217.md). Poniższe wcześniejsze aktualizacje zachowano jako historię.

> **Historyczny status 2026-12-15:** plan 6A–6E formalnie zaakceptowany z PLAN-R01–R05. 6A zaimplementowany i zweryfikowany: 5824/5824 (+64). Następny krok: niezależny audyt 6A. Bez odbioru 6A/etapu 6 i bez rozpoczęcia 6B. Wcześniejsze zapisy propozycji poniżej opisują historię przygotowania planu.

# Etap 6 — analiza katalogu produktów i usług

Data analizy: **2026-12-14**; aktualizacja: **2026-12-15**. **Decyzje biznesowe A1–A6 zaakceptowane zleceniem właściciela. Plan 6A–6E formalnie zaakceptowany 2026-12-15 z PLAN-R01–R05; wyłącznie 6A zaimplementowany i zweryfikowany, gotowy do niezależnego audytu.** Aktualizacja zastępuje wcześniejsze warianty i sprzeczne rekomendacje analizy. Akceptacja planu nie oznacza formalnego odbioru 6A ani etapu 6. Szczegóły wykonawcze: [plan implementacji](Stage6ProductCatalogImplementationPlan.md).

## 1. Stan początkowy i źródła

HEAD: `e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`, gałąź `master`. Na wejściu do planowania jedynym nieśledzonym plikiem był niniejszy dokument; brak zmian śledzonych. Nie odświeżano zdalnych referencji. Historyczna analiza z 2026-12-14 powstała przy tym samym HEAD, na wejściu czysty master.

Etap 5 formalnie zamknięty 2026-12-13; baseline **5760/5760**: .NET bez WPF 4539, GUS offline 13, React 908, Playwright 296 + 4 API/SQL. Stan 23 migracji i katalogu central-technical-2026-12-13 (14 VAT, 7 podstaw, 307 walut) przyjęto z dokumentów odbioru; nie odczytywano ani nie zmieniano bazy podczas planowania.

Podstawa wymagań:

- AGENTS.md i [kontekst](XKSEF_CONTEXT.md): wycofanie interpretacji prawa, definitywne zakończenie WPF i odbiór etapu 5.
- Zlecenie właściciela przygotowania planu z zaakceptowanymi A1–A6; pierwszeństwo przed wcześniejszymi propozycjami.
- [Specyfikacja](SalesInvoiceFunctionalSpecification.md): §3, §4, §5, §16, §20 oraz 3.2.5/3.2.6. B2 etapu 4 zastępuje metodę VAT per pozycja. §28 A2/A3/B1/B2 obowiązują technicznie, z późniejszym usunięciem reguł prawnych.
- [Plan sprzedaży](SalesInvoiceImplementationPlan.md), etap 6: produkty per tenant, ceny per waluta, klasyfikacje i Annex15, ProductId, snapshot, selektory i ręczne odświeżanie.
- [Odbiór etapu 5](Stage5Acceptance20261213.md), [konfiguracja VAT](VatConfigurationStage5.md), poprawki i końcowy reaudyt: historia, rzeczywiste pochodzenie, walidacja DTO i izolacja.

Przejrzano związany kod Domain/Application/Infrastructure/API/React, bez analizy prawa, aktualizacji bibliotek ani usług zewnętrznych. Historyczne dokumenty odbioru i specyfikacja pozostają niezmienione; aktualne rozstrzygnięcia zapisano w tych dwóch dokumentach etapu 6.

## 2. Rzeczywista implementacja

| Obszar | Jest obecnie | Brakuje dla etapu 6 |
|---|---|---|
| Domain | SalesInvoiceLineInput/Line: Description, Unit, Quantity, UnitPrice, PriceBasis, TaxCode, ProductCode, GTIN, PKWiU, CN, PKOB, GTU, Procedure, Annex15 i podstawa zwolnienia | Agregat produktu, ceny produktu, źródłowy ProductId i niezależna podstawa porównania |
| Application | Przygotowanie Draft, autorytatywne obliczenia, operacje dokumentu, snapshoty zatwierdzenia, historia, hashe v1–v3 | Zarządzanie produktami, wyszukiwanie, przypisanie/porównanie/odświeżenie produktu |
| Infrastructure | AppDbContext, chronione transakcje tenantowe, RowVersion faktury/preferencji, zapis JSON snapshotów, katalogi centralne | Tabele produktów/cen, indeksy wyszukiwania i unikalności, mapowanie nullable metadanych pozycji |
| API | SalesInvoices, form-options, preview/convert, ustawienia VAT; Contractors jako wzorzec CRUD | Products, paginacja/wyszukiwanie i kontekstowe rozstrzygnięcie wybranych produktów |
| React | AG Grid Community, szczegóły pozycji, aktywny edytor, klawiatura, duplikowanie, revision/dirty/raw, anulowanie starych odpowiedzi, DataTable i dialog kontrahenta | Lista/dialog produktu, autouzupełnianie, wielokrotny wybór, porównanie źródła i świadome zastosowanie danych |
| WPF | Zachowany kod i testy wycofanego klienta | Nie planuje się nowych funkcji ani dostosowań |

Nie znaleziono implementacji produktu ani SourceProductId/ProductId w tych punktach integracji. ProductCode jest tekstem pozycji, nie relacją do kartoteki.

Istotne pliki: `XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs`, `SalesInvoice.cs`; `xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs`; `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs`; konfiguracja/repozytorium i kontroler Contractors; `xKsef.Web/src/features/salesInvoices/{LineGrid,LineDetails,formState,SalesInvoiceForm}.tsx/ts`, komponenty Contractors oraz ApiClient/RequestContext. Dokładna mapa zmian w planie.

Kontrahenci dostarczają wzorzec układu, dialogu, dwukliku, błędów i ochrony kontekstu. Ich repository pobiera całą listę, a aktualizacja nie ma RowVersion. Nie kopiować tych ograniczeń; naprawa kontrahentów poza zakresem.

W kodzie zidentyfikowano dwie istotne zależności: TenantPermissionPolicy wymaga SalesInvoices.Read dla praw biznesowych z wyjątkiem administracji serii; VatSettingsService.Authorize również korzysta z SalesInvoices.Read. Produkty potrzebują jawnej gałęzi uprawnień katalogowych i ponownego użycia resolvera z autoryzacją odpowiedniej operacji, bez wymagania dostępu do faktur dla samej kartoteki. Obecny AppDbContext rozpoznaje chronione zapisy faktur/serii i autoryzacji; ochrona produktów nie wynika automatycznie z dodania DbSet.

## 3. Założenia wcześniej zaakceptowane i zachowane

1. Katalog per tenant; produkt albo usługa, nazwa, opcjonalny indeks, jednostka, VAT, klasyfikacje, opis, aktywność. Annex15 jako jawna informacja użytkownika, bez klasyfikatora podatkowego.
2. Aktywacja/dezaktywacja, bez fizycznego usuwania. Bez magazynu.
3. Opcjonalna cena osobno dla każdej waluty, maksymalnie jedna na walutę, netto albo brutto. Brak ceny nie oznacza zera. Bez automatycznej konwersji.
4. Autouzupełnianie po nazwie/indeksie/GTIN i dialog wielokrotnego wyboru; ręczne pozycje pełnoprawne.
5. Dodanie powtórzonego ProductId: zwiększenie ilości konkretnej pozycji, nowa pozycja albo anulowanie; przy wielu dopasowaniach wybór wiersza. Zwiększenie zachowuje cenę, VAT, rabat, podstawę i inne parametry. Nie dotyczy bezpośredniego wyboru w wskazanym wierszu A5.
6. Identyfikator źródła i niezależne dane faktury; lokalna edycja zachowuje powiązanie. Zmiana/dezaktywacja źródła nie zmienia faktur.
7. Ponowne otwarcie Draft sygnalizuje zmiany źródła i dezaktywację; osobne jawne odświeżanie pojedyncze/zbiorcze z wyborem pól, domyślnie żadne. Aktualizuje podstawę porównania odpowiednich pól. Nie jest dialogiem towarzyszącym wyborowi A5. Sam odczyt niczego nie aktualizuje.
8. Hierarchia jawny wybór → produkt → użytkownik w firmie → firma → system. Produkt bez VAT dziedziczy. Niedostępny VAT produktu wymaga jawnego wyboru, bez cichego fallbacku. None podstawy zatrzymuje dziedziczenie.
9. Metoda VAT wspólna dla dokumentu. Bez metody VAT produktu wybierającej metodę pozycji/dokumentu. PriceBasis per cena/pozycja.
10. Techniczne katalogi, sales-v4/FA(3), skale i algorytmy finansowe bez zmian. Bez interpretacji prawa, datowych ograniczeń VAT i odłożonych rabatów globalnych.

Historyczny wymóg kartoteki przed formularzem został zrealizowany w innej kolejności przez odebrane 4C/5. Nie uzasadnia wymiany formularza ani cofania odbiorów.

## 4. Zaakceptowane decyzje A1–A6 — 2026-12-15

| ID | Obowiązująca decyzja | Konsekwencja planistyczna |
|---|---|---|
| **A1** | Indeks opcjonalny; usuwamy skrajne białe znaki, pusty zapisujemy jako null. Niepusty unikalny per tenant, także nieaktywny, bez rozróżniania wielkości liter. Zmienny/usuwalny. Nazwy/GTIN powtarzalne. Techniczne ID obowiązkowe i niezmienne. Bez generowania indeksów | Backend oraz unikalny indeks SQL chronią współbieżne zapisy; ID nie jest kodem produktu |
| **A2** | Products.Read, Products.Write, Products.ChangeActiveStatus; istniejące Inherit/Allow/Deny. Admin domyślnie wszystkie, User tylko Read. Administrator może nadać i odebrać prawa. Wybór na fakturze wymaga też prawa edycji faktury | Trzy oddzielne prawa; dawne Products.Manage zastąpione. Katalog niezależny od praw do faktur |
| **A3** | Jeden formularz nowego produktu, kopii i zapisu z pozycji faktury. Kopia bez indeksu, domyślnie aktywna. Prefill z faktury edytowalny. Produkt zapisany niezależnie od faktury; anulowanie/usunięcie Draft go nie usuwa. Zmiany formularza nie zmieniają pozycji; po zapisie tylko powiązanie z nowym technicznym ID, bez nadpisania danych pozycji | Oddzielna intencja powiązania; nie wykonywać A5 po sukcesie dodawania z faktury |
| **A4** | Ręczna pusta pozycja: null. Nowa z katalogu: 1. Istniejąca zachowuje ilość, null zmienia się na 1. Duplikat pozycji zachowuje ilość. Produkt nie przechowuje domyślnej ilości | 0 i ujemna ilość nie są null; nie zastępować przez 1. Późniejsze wpisanie ilości jest zwykłą edycją |
| **A5** | Wybór w pustej i wypełnionej pozycji automatycznie nadpisuje odpowiadające dane katalogowe, bez porównania, selektywnego nadpisywania, ostrzeżeń i potwierdzeń. Ilość według A4; rabat, metoda VAT i data sprzedaży bez zmian. Cena i netto/brutto spójne. Następna edycja ręczna dozwolona. Obustronna autonomia katalogu i faktur, także Draft. Można wystawiać wyłącznie ręcznie | Nowy wybór zastępuje dawne wartości katalogowe, również ręczne. Brak ceny usuwa dawną cenę do null. Brak automatycznej synchronizacji |
| **A6** | Na fakturę nazwa bez opisu. Opis opcjonalny wyłącznie w katalogu. Nazwa na fakturze edytowalna | Product.Name → line.Description; Product.Description nie trafia do treści pozycji ani eksportu |

A5 zastępuje pierwotną rekomendację porównania podczas przypisania i zachowania wcześniej wpisanej ceny. A2 zastępuje propozycję Products.Manage. A4 zastępuje rozważania o domyślnej ilości produktu i ilości startowej. A1–A6 nie są ponownie przedstawiane do wyboru. Pozostałe propozycje wykonawcze doprecyzowano w planie.

## 5. Rekomendowany zakres danych i UI

Jeden agregat Product: Id, TenantId, Name, Kind, Code, Unit, klasyfikacje, Description, IsActive, domyślności VAT/podstawy z rzeczywistymi źródłami, Prices, audyt utworzenia/zmiany i RowVersion. Osobna ProductPrices z jednym wpisem per `(TenantId, ProductId, Currency)`; zapis cen zmienia wersję całego produktu. Bez historii każdego wydania produktu, event sourcing i temporal tables.

Proponowane granice zgodne z pozycją: nazwa 512, indeks 50, jednostka 256, GTIN 20, PKWiU/CN/PKOB 50, GTU 6, podstawa 256 znaków. Opis katalogowy do 4000, bez ucinania do nazwy faktury. Cena decimal(22,8), nieujemna, bez float i cichego zaokrąglania. Typ nie wyznacza VAT/procedur. GTIN jako tekst zachowuje zera. Brak metody VAT i ilości domyślnej produktu. Annex15 nie przenosi potwierdzenia konkretnej faktury.

Lista `/app/products`, Kartoteki → Produkty i usługi, obok Kontrahentów; bez zmiany Ustawienia → VAT. Nazwa, indeks, typ, jednostka, VAT, aktywność; cena dla jawnej waluty, oznaczenie netto/brutto albo brak ceny. Serwerowe wyszukiwanie, filtry, sortowanie i paginacja; domyślnie aktywne. Odczyt i reaktywacja nieaktywnych. Edycja dwuklikiem/przyciskiem, wspólny formularz dodania/kopii/z faktury. Bez DELETE.

Obecny DataTable operuje na pełnych rows klienta. Nie udawać jego lokalnymi filtrami przeszukania całej firmy. Użyć obecnego AG Grid Community z zewnętrznymi zapytaniami i kontrolowanym sortowaniem w module produktów, bez przebudowy innych tabel. Priorytet dokładnego indeksu/GTIN, potem prefiks nazwy/kodu/GTIN; escape LIKE, stabilny tie-breaker Id, limity stron/podpowiedzi/paczek. Bez nowego silnika wyszukiwania. Pomiary 100 tys. produktów dużego tenanta i wielu małych tenantów są scenariuszem technicznym, nie uzgodnionym SLA.

## 6. Integracja z fakturą, etapem 5 i historią

Pozycja otrzyma nullable SourceProductId i ProductSourceSnapshot: wersja formatu, kanoniczne wartości źródłowe, cena dla waluty faktury, PriceBasis, rzeczywiste źródła VAT/podstawy i wersje źródła odpowiednich grup pól. Edytowalne pola pozycji pozostają autonomicznym stanem faktury. Rozróżniać źródło przy przypisaniu, lokalną edycję i aktualny produkt. Częściowe odświeżenie zmienia podstawę tylko wybranych grup.

Wybór A5 przenosi nazwę, indeks, jednostkę, klasyfikacje, parametry VAT i cenę dla waluty wraz z Net/Gross; katalogowe null także czyści dawne wartości. Brak ceny ustawia UnitPrice=null; zachowuje PriceBasis, ponieważ produkt nie dostarcza wówczas pary cena/podstawa. Opis nie jest kopiowany. Rabat, data, ilość poza A4 i metoda VAT pozostają. Nowe wiersze mają nowe GUID, do 10000 pozycji. Zakończyć edycję aktywnej komórki i kontrolować revision/kontekst przed zastosowaniem odpowiedzi.

A3 jest inną operacją: prefill formularza z kopii danych wiersza, niezależny zapis produktu, następnie tylko powiązanie i kanoniczna podstawa porównania, bez zmiany żadnych wartości wiersza, także ilości/ceny/VAT. Nie zapisuje Draft automatycznie. Spóźniona odpowiedź nie trafia do innego wiersza/tenanta/sesji; produkt pozostaje zapisany przy nieudanym powiązaniu.

Rozszerzyć istniejący VatSettingsService/VatPreferenceResolver o poziom produktu, bez drugiego resolvera VAT w React. Inherit/None/Explicit i przejścia zw/inny kod zachowane. Nowe nieznane ID podstawy odrzucane; niezwiązana edycja zachowuje historyczny tekst i źródło także po zmianie/usunięciu ID. Nowa faktura nie dostaje fikcyjnej bieżącej wersji historycznej podstawy.

Nowe przypisanie wymaga aktywnego produktu, bieżącej kontroli praw, wersji i konfiguracji technicznej, także przed COMMIT. Zwykła edycja zachowanego powiązania nie wymaga aktywności ani aktualnej wersji produktu. Nieaktywny produkt nie blokuje historycznej faktury/Draft. Ponowne otwarcie może pokazać różnice/dezaktywację, bez zapisu lub odświeżenia. Bez prawa Products.Read nie pobierać aktualnego katalogu; istniejący snapshot faktury nadal dostępny zgodnie z jej prawami.

Zmiana waluty zachowuje obecny jawny dialog i atomowość; propozycje cen tylko w nowej walucie, brakujące wymagają uzupełnienia. Anulowanie bez zmian. Kurs i rabaty kwotowe według obecnego mechanizmu; bez cichej konwersji. Szczegóły w 6D planu.

## 7. Persystencja, bezpieczeństwo i idempotencja

Zachować Domain → Application → repository/EF → controller. Tenant/użytkownik wyłącznie z uwierzytelnionego kontekstu. TenantPermissionService i nadpisania pozostają wspólne. Products.Write i ChangeActiveStatus wymagają Products.Read, ale nie prawa odczytu faktur; zapis z faktury dodatkowo wymaga jej edycji. Zmiany praw przez istniejący protokół administracji, CSRF i generacje sesji bez zmian.

Addytywne migracje: produkty/ceny oraz nullable metadane linii. Bez backfill, przepisywania starych faktur i modyfikacji 23 zastosowanych migracji. Composite FK uniemożliwiają obcy tenant; brak kaskady na faktury. Down odmawia utraty używanych danych. Migracji jeszcze nie przygotowano.

PUT produktu wymaga RowVersion; konkurencyjna zmiana daje 409 i zachowuje formularz. Osobny endpoint aktywności, bez możliwości przemycenia jej przez zwykły PUT. Unikalność indeksu wymuszana SQL, konflikt jako błąd pola. Chronione transakcje, ponowna autoryzacja przed COMMIT, spójna kolejność blokad produktów, bez wyłącznej blokady całego tenanta dla edycji ceny.

Tworzenie: stabilny klientowski GUID oraz niezmienny fingerprint pierwotnego żądania z wersją normalizacji. Retry tej samej treści/inicjatora zwraca referencję i jawnie bieżący stan, bez nadpisania późniejszej edycji. Zmieniona treść daje konflikt. Nie porównywać retry z obecnymi zmiennymi polami produktu. Bez kopiowania całego rejestru operacji faktur.

Nowe faktury i operacje połączone zachowują OperationId/replay; zwykły PUT Draft nadal używa RowVersion. Resolve/compare i lokalny wybór nie zapisują operacji. Nowy hash obejmuje ProductId/snapshot/intencje; bajty v1/v2/v3 zamrożone. Rozszerzyć DTO, mapper, freeze/ToInput, SQL, historię i zatwierdzone snapshoty, z odczytem starych formatów. Nullable pola pomijane w dawnych zapisach, bez fałszywych źródeł i bez I/O katalogowego w odczycie historii.

## 8. Plan realizacji i testów do akceptacji

Pierwotne dwa przekroje uszczegółowiono w [osobnym planie](Stage6ProductCatalogImplementationPlan.md): **6A — zarządzanie katalogiem**, **6B — powiązania, resolver i historia**, **6C — wybór i tworzenie z faktury**, **6D — jawne odświeżanie i zmiana waluty**, **6E — regresja, audyt i przygotowanie odbioru**. 6A pozostaje kompletnym przekrojem użytkowym. Nie wdrażać prowizorycznego selektora bez snapshotów/autoryzacji.

Historyczna estymata analizy 22–35 osobodni nie jest zobowiązaniem ani zaakceptowanym harmonogramem. Szczegółowy plan zastępuje dawny podział; nie przenosić automatycznie estymaty na nowe pakiety. Nie ustalać liczby nowych testów jako substytutu pokrycia.

Obowiązkowe scenariusze:

- Domain: wymagane/opcjonalne pola, ceny/skale, trzy stany podstawy, ilość A4, A3 wobec A5, brak fizycznego usuwania.
- SQL/API: dwa tenanty, obce ID/FK, komplet Inherit/Allow/Deny, cofnięcie praw/członkostwa, CSRF, brak zależności katalogu od faktur, RowVersion, atomowość cen, wyścigi unikalności kodu, retry tworzenia, rollback i bezpieczne migracje.
- Integralność przypisania: podszyty snapshot/wersja/pochodzenie, zmiana źródła/konfiguracji przed COMMIT, zachowany historyczny zapis, brak N+1.
- Etap 5: hierarchia z produktem, wyłączony VAT bez fallbacku, None/Inherit, historyczna podstawa po zmianie/usunięciu ID, nieznane nowe ID, rzeczywiste typy DTO i źródła.
- Historia: źródło a lokalne wartości, częściowe odświeżenie i następne porównanie, stare hashe/snapshoty, approve/unapprove/replay/restart, brak refresh odczytu.
- React/Playwright: aktywny edytor, klawiatura, debounce i spóźnione odpowiedzi, A1–A6, wielokrotny wybór, duplikaty, siedem pól szczegółów, dirty/revision/raw, konflikt 409, tenant/session switch, brak ceny i dezaktywacja.
- Rzeczywiste React → API → izolowany SQL: produkt/ceny, powiązanie i zapis faktury, zmiana źródła i autonomia, ponowne otwarcie, jawne odświeżenie, A3 i utrata odpowiedzi. Widoczność/używalność pól, nie tylko obecność DOM.
- Pełna regresja .NET bez dokładnego namespace `xKsef.Tests.Wpf.`, GUS offline, React i Playwright + rzeczywiste API/SQL, build, TypeScript, model/migracje i diff --check. Rozliczenie nowych/zmienionych/przemianowanych/usuniętych przypadków względem 5760, bez sumowania powtórzeń. Nie wyłączać współdzielonych testów ani całego targetu Windows.

## 9. Ryzyka i granice

Największe ryzyka: pomieszanie A3 z A5, utrata autonomii przy sprawdzaniu świeżości, fałszywe źródło VAT/podstawy, częściowy snapshot, stare hashe, wyścigi UI, domyślne uzależnienie produktów od praw faktur oraz zapis cen omijający RowVersion korzenia. Ograniczenia: oddzielne intencje, wspólny resolver, wersje/grupy źródeł, SQL/FK/unikalność, chronione transakcje i testy negatywne.

Wyszukiwanie i porównania paczkowe mają limity i pomiary. Bez uzgodnionego SLA nie deklarować czasu dla każdego rozmiaru firmy. Zmiana zapytań objętych OPT1 wymaga oceny OPT1-AUD-R01, bez automatycznego zamknięcia ustalenia.

Poza etapem 6: magazyn, zakupy/dostawcy, warianty/konfigurator, poziomy cenników/promocje/ceny kontrahentów, import/synchronizacja kartoteki, przeliczniki opakowań, nowa wyszukiwarka jako serwis, interpretacja prawa, klasyfikacja podatkowa, WPF, rabaty globalne, automatyczne kursy, pełne kopiowanie dokumentów, autosave/lease, pozostałe sekcje faktury, generator XML/PDF i wysyłka. Późniejsze wymagania pozostają w planie.

4B-B Deferred; 4C-REAUD-R01 otwarte Low do jego wznowienia; OPT1-AUD-R01 otwarte w dotychczasowych warunkach. Etapy 3–5 nie są ponownie otwierane. Rozszerzane punkty integracji otrzymają testy kompatybilności.

## 10. Historyczny wynik przygotowania dokumentacji

Zaktualizowano analizę i przygotowano szczegółowy plan. Zmieniono wyłącznie te dwa dokumenty etapu 6. Bez kodu, testów, zależności, migracji, bazy, uruchamiania regresji, commita i push. Baseline 5760/5760 pozostaje historycznym formalnym wynikiem, nie nowym pomiarem.

**Ówczesny punkt zatrzymania: przegląd planu przed implementacją. Został zastąpiony akceptacją planu i zleceniem wyłącznie 6A, opisanymi poniżej. 6A i etap 6 nie są formalnie odebrane; po raporcie implementacji i weryfikacji kolejnym krokiem jest niezależny audyt 6A.** A1–A6 są już decyzjami właściciela i nie wymagają ponownego zatwierdzania.

## Akceptacja planu i uwagi przeglądu — 2026-12-15

Właściciel formalnie zaakceptował plan 6A–6E z PLAN-R01–R05 i zlecił wyłącznie implementację 6A. A1–A6 pozostają zaakceptowane. Akceptacja planu nie jest odbiorem 6A ani etapu 6. 6B–6D nie rozpoczynać; po 6A i pełnej obowiązkowej regresji kolejnym krokiem jest niezależny audyt. Bez migracji bazy roboczej, commita i push.

| Uwaga | Ustalenie wiążące |
|---|---|
| PLAN-R01 Medium — 6B | Resolve wiąże wszystkie istotne źródła VAT/podstawy: produkt, publikację i ustawienia firmy/użytkownika, także brak rekordu. Właściwy zapis porównuje cały kontekst oraz kanoniczny wynik. Zmiana daje konflikt, nigdy ciche zastąpienie rozstrzygnięcia. ExpectedProductVersion sam nie wystarcza |
| PLAN-R02 Medium — 6A/6B | Weryfikacja rzeczywistej kolejności TenantAuthorizationTransactions, VatSettingsService i SqlReferenceCatalog przed chronionym zapisem. Nie przestawiać poziomów 1–7 ani gwarancji 3F. Udokumentować ścieżkę i testy cofnięcia praw/wyścigów |
| PLAN-R03 Medium — 6B | Zaprojektować składanie Select/LinkCreated/Refresh/zmiany waluty/kopii/ręcznej edycji jednej pozycji przed zapisem. Kanonizacja grup zachowuje faktyczne źródła i wartości, bez zasady ostatnia intencja zastępuje całość |
| PLAN-R04 Low — 6B | CreateSource z faktury wymaga jej rzeczywistych praw odczytu i odpowiednich praw edycji operacji kontekstowej, tenant i wersja sprawdzane na backendzie. Retry ukończonego create nie tworzy ponownie na podstawie zmienionego źródła; ponownie kontroluje bieżące prawa do źródła, bez ujawniania niedostępnej faktury. W 6A CreateSource z faktury nie jest udostępniane; kopiowanie wyłącznie produktu z Products.Read/Write |
| PLAN-R05 Low — 6B/6E | Pierwsze pomiary rozmiaru kontraktu/snapshotów i dużego Draft w 6B, przed integracją React; końcowe pomiary i regresja nadal w 6E |

Szczegóły R01/R03/R04/R05 pozostają zadaniami 6B; zapisanie wymagań nie oznacza rozpoczęcia integracji z fakturą.
