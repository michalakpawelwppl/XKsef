# Etap 7 — zaktualizowana analiza formularza faktury sprzedaży

Data: **2026-12-29**. Stan kodu: **master, `60bc44f125b059121e09c78606b840e013ef1853`**. Formalny baseline: **6507/6507**.

**Status po zaakceptowaniu GUS-01 A wraz z UX: wszystkie 18 decyzji D01–D10/U01–U07/GUS-01 wiążące. R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu. Plan niezaakceptowany, 7.0 formalnie niezamknięte.** Bez formalnego zamknięcia ustaleń lub rozpoczęcia 7A/implementacji. [Plan](Stage7SalesInvoiceFormImplementationPlan.md), [kontrakty](Stage7ContractDecisions20261229.md) i [raport poprawek](Stage7PlanRemediation20261229.md) podają kompletne macierze; [raport audytu](Stage7IndependentPlanAudit20261229.md) pozostaje niezmieniony.

## 1. Stan wejściowy, źródła i metoda

HEAD i lokalny origin/master wskazują commit referencyjny. Na wejściu domknięcia GUS siedem nieśledzonych dokumentów etapu 7, brak zmian śledzonych i pusty staging. Zlecenie pozwala aktualizować wyłącznie A/P/C i istniejący raport poprawek; dwie pierwotne analizy i audyt bez zmian. Nie wykonywano fetch/odczytu serwera Git, aplikacji/buildów/testów/regresji lub operacji bazowych. Integralność wejścia i kontrole końcowe rozlicza raport; stan serwera/wdrożenia nie jest nowym ustaleniem.

Zachowane oryginały:

| Dokument | SHA-256 na wejściu |
|---|---|
| [Analiza pierwotna](Stage7SalesInvoiceFormAnalysis.md) | `2C67389D4A02184B39B521DAE0B6C796E31F4740D9A5B545751E8883E78E7484` |
| [Przegląd 2026-12-28](Stage7SalesInvoiceFormAnalysisReview20261228.md) | `88E9347FBA637EE1C7307C1FA24E45C083F09E7BD07BF39E1F945B1282B0C255` |

Źródła wymagań: zlecenia właściciela z D01–D10 i przyjęciem U01–U07, w tym pełnego U03-B, przekazane 2026-12-29; [specyfikacja](SalesInvoiceFunctionalSpecification.md), [plan etapów 1–17](SalesInvoiceImplementationPlan.md), [kontekst](XKSEF_CONTEXT.md), odbiory [5](Stage5Acceptance20261213.md), [6A](Stage6AAcceptance20261217.md), [6B](Stage6BAcceptance20261220.md), [6C](Stage6CAcceptance20261222.md), [6D](Stage6DAcceptance20261226.md), [6E i całego 6](Stage6EAcceptance20261228.md) oraz [OpenFindings](OpenFindings.md). Późniejsze decyzje mają pierwszeństwo przed historycznymi rekomendacjami obu analiz. Wycofanie interpretacji prawa z 2026-12-13 pozostaje nadrzędne.

Wykonano analizę statyczną implementacji, istniejących konfiguracji EF/migracji i wybranych asercji. Nie potwierdzano stanu `__EFMigrationsHistory` bazy roboczej. W źródłach istnieje 25 metadanych migracji głównego AppDbContext, ostatnia `20261218080429_AddSalesInvoiceProductSources`; ich obecność nie oznacza wdrożenia. Nie zmieniano ani nie odtwarzano dowodów historycznych.

| Zaakceptowany, wcześniej wykonany zestaw | Baseline pozostający bez zmian |
|---|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794/4794 |
| GUS offline | 13/13 |
| React | 1223/1223 |
| Standardowy Playwright, jeden pełny przebieg, retries=0 | 409/409 |
| Rzeczywiste React–API–SQL | 68/68 |
| **Razem** | **6507/6507** |

To nie są testy tej sesji. Pierwsze 402/409 Playwright, dodatkowe 26/38 E9 i cztery testy indeksu pozostają poza baseline. WPF pozostaje poza rozwojem i obowiązkową regresją, z zachowaniem kodu, testów i problemów.

## 2. Wiążący zakres po decyzjach właściciela

| Decyzja | Wymaganie obowiązujące w planie |
|---|---|
| **S7-D01: A + A1 + L1** | Wersjonowany profil sprzedawcy per tenant, osobne ustawienia i granularne delegowalne prawo zarządzania: Admin domyślnie tak, User nie, nadanie/odebranie przez administratora. EditDraft nie daje zarządzania profilem. NIP pochodzi z TaxEntity, read-only; pozostałe właściwe dane sprzedawcy z profilu. Brak ręcznej edycji sprzedawcy na fakturze. Historyczne snapshoty pozostają; GET i zwykły zapis niczego nie odświeżają. Jawny refresh tylko w edytowalnym Draft. Brak profilu dopuszcza niekompletny Draft, lecz musi być widoczny w gotowości. Bez backfill i fikcyjnego pochodzenia; dwa tenanty wspólnego TaxEntity są izolowane |
| **S7-D02: C** | Podstawowe strony, daty, identyfikatory, status i nienadany numer, walidacja oraz „Inna” = 8; dodatkowo miejsce wystawienia, kontakty stron, GLN, EORI, korespondencja i dane akcyzowe. Nie obejmuje wszystkich pozostałych DTO. Dokładne pola i granica akcyzy w §4/U01–U02 |
| **S7-D03: B** | Odczyt aktualnego źródła na żądanie, porównanie, spójne grupy, domyślnie puste maski, kontrola wersji/aktualności i serwerowa weryfikacja intencji. Zachować niewybrane pola, lokalne zmiany i pola nieposiadane przez źródło; pokazać usuwane wartości. Zmiana tenanta/źródła/rewizji unieważnia propozycję; anulowanie nic nie zmienia. Bez automatycznej synchronizacji, cichego rebase i transakcji przez czas dialogu. Uwzględnić D02-C, bez uniwersalnego silnika snapshotów |
| **S7-D04: B** | Zapis wpisanego nabywcy do kartoteki przez istniejący formularz z jednoznacznym prefill i możliwością korekty. Bez zgadywania akronimu/adresu i obcinania wartości. Osobny zapis kontrahenta i faktury. Trwała idempotencja, bezpieczny retry identycznej operacji po utracie odpowiedzi, bez duplikatu tej operacji. Po znanym sukcesie opcjonalny link przy aktualnym kontekście; nie zastępuje Party danymi z dialogu. Późniejszy refresh według D03. Niepowodzenie faktury nie cofa kontrahenta; bieżące prawa, tenant i współbieżność obowiązują także przy replay |
| **S7-D05: A** | Jawna zmiana trybu dat usuwa przeciwstawne wartości atomowo. Potwierdzenie wyłącznie przy rzeczywistej utracie danych, z zakresem usunięcia; anulowanie zachowuje cały stan. Bez utraty — bez potwierdzenia. SameAsIssueDate synchronizuje z datą wystawienia. Wszystkie sześć trybów i 36 przejść, częściowy Draft dopuszczony, bez czyszczenia historii przy GET |
| **S7-D06: B** | „Sprawdź fakturę” waliduje aktualny, także nowy/niezapisany payload wspólnymi regułami backendu. Bez zapisu, numeracji, statusu i zmiany wersji. Lokalny feedback podczas edycji; backend tylko na żądanie. Wynik związany z rewizją, stare wyniki unieważniane. Rozdzielić błędy techniczne, braki dopuszczalne w Draft i wymagania przyszłych etapów; przejście do pola/pozycji/sekcji. D02-C w zakresie, bez osłabiania reguł, doradztwa podatkowego, zatwierdzania i wystawiania |
| **S7-D07: B** | W kartotece: 0 identyfikatorów → None bez dialogu; 1 → automatyczny wybór; co najmniej 2 → jawny wybór. Ręczna zmiana na fakturze, kraj Other, spójne kind/number/country, czytelna utrata nieaktywnych wartości. Nie wyprowadzać kraju z adresu ani VAT z identyfikatora. Wybrany identyfikator w snapshocie i D03. Wszystkie 16 przejść czterech rodzajów UI |
| **S7-D08: B** | Góra/dół i klawiatura z fokusem, tylko edytowalny Draft, bez Drag & Drop. Stałe GUID, zmiana Ordinal, zachowanie danych, źródeł, snapshotów, paneli i finansów; kolejność po save/reopen identyczna z zaakceptowaną |
| **S7-D09: A** | Oba sposoby zamykania szczegółów i wiele otwartych paneli pozostają. Nowa dokumentacja wyjaśnia różnicę wobec dawnego opisu 4C; odbioru 4C nie otwiera się ponownie i nie zmienia działającego kodu dla samego potwierdzenia |
| **S7-D10: B** | Odrębne konflikty wersji dokumentu, źródła i OperationId; stany trwa/trwale odrzucona/zakończona/nieznany wynik. Lokalne dane i zamrożony create zachowane, retry tego samego OperationId z identycznym payloadem. UI uzgadnia wynik create. Niepewny PUT pozwala pobrać i porównać aktualny dokument, bez automatycznego retry/scalania/nadpisania. Równość danych nie dowodzi konkretnego COMMIT; brak odpowiedzi nie dowodzi rollbacku. Autosave, lease/blokada edytora i auto-merge pozostają w 9 |

Wcześniejsze rekomendacje ograniczenia D02 do minimum oraz odłożenia D04-B/D07-B/D08-B/D10-B zostały zastąpione powyższymi wyborami. Nie są ponownie przedstawiane do rozstrzygnięcia.

## 3. Obecna implementacja i wymagany przyrost

| Obszar | Stan faktyczny | Rodzaj pracy w 7 |
|---|---|---|
| Formularz i sesja | `SalesInvoiceForm`, reducer, własny edytowalny AG Grid, trasy, GUID, ręczny POST/PUT/GET, read-only Approved i ochrona wyjścia istnieją | Rozszerzenie istniejących komponentów; zachować przyjęty układ i oba powroty zapisu do listy, także nowszą lokalną rewizję |
| Sprzedawca | `TaxEntity` ma tylko Id/Nip/Name; wiele tenantów może go współdzielić. Form-options zwraca nazwę/NIP, bez adresu; summary umie wyświetlić adres wstrzyknięty do starej faktury | **Nowa funkcja**: tenantowy profil, prawo, ustawienia, wersja i źródłowość danych. Sam React nie wystarczy |
| Kontrola sprzedawcy API | `PrepareAsync` chroni NIP/tenant, przyjmuje pozostałe dane klienta | **Poprawka zgodności** wymagania źródłowości; nowy protokół przyjęcia źródła i zachowania starego snapshotu, zgodnie z zaakceptowanym U06-A |
| Strony/snapshoty | Party jest wersjonowanym JSON faktury, niezależnym od kartoteki. Refresh obu stron zastępuje cały Party danymi z otwarcia; porównuje tylko część pól | **Nowa funkcja** kontrolowanego compare/resolve/apply + metadane pochodzenia; **poprawka** możliwości usunięcia szerszych danych |
| Kartoteka kontrahentów | Nazwy, wiele rodzajów identyfikatora i jeden RegisteredOffice. Brak kontaktów/EORI/GLN/korespondencji/kraju Other, RowVersion i trwałej operacji create. `CreateAsync` generuje nowe GUID, repozytorium samo otwiera transakcję | Wersjonowanie całego źródła i idempotentne create; pełny zakres opcjonalnych pól U03-B jest obowiązkowy. Obecnego braku w referencji nie wolno przenosić do docelowego katalogu |
| Nabywca | Ręczny, lookup aktywnych, GUS, odłączenie linku i pusty „Dodaj i wstaw” działają. Priorytet NIP > UE > Other bez wyboru, kraj UI tylko UE | Nowy prefill istniejącego nabywcy do katalogu i flow linku; wybór 0/1/wiele; korekty gałęzi identyfikacji |
| Daty | Sześć trybów ma kontrolki, ale zmiana pozostawia SaleDate/SalePeriod/daty linii przeciwstawnych gałęzi | **Poprawka** atomowych przejść i potwierdzania utraty; nie zmiana walidatora dla ukrycia konfliktu |
| Dodatkowe pola D02-C | Są w domenie/DTO/mapowaniu/SQL/snapshotach; nie mają kompletnych edytorów na fakturze. Typy React używają `[key:string]:unknown` | Głównie **rozszerzenie UI** faktury i typów używanych pól, walidacji i testów; profil oraz pełne U03-B katalogu wymagają nowej persystencji |
| Płatność „Inna” | UI zapisuje null + opis; gotowość backendu wymaga 8 dla opisu | Punktowa **poprawka** mapowania, bez rozbudowy płatności etapu 8 |
| Pozycje | Dodawanie, Tab, duplikowanie/usunięcie, szczegóły i obsługa produktów ukończone. Array order zapisuje Ordinal, brak ruchu góra/dół | **Rozszerzenie UI/reducera**; bez nowego endpointu kolejności i nowych ID |
| Walidacja | Preview dotyczy kalkulacji. `validate-issuance` odczytuje ostatni zapisany agregat po ID, bez bieżącego Draft w request i bez rewizji w response. `SalesInvoiceIssuanceValidator.Validate` przyjmuje agregat | **Nowa niezapisująca operacja** bieżącego formularza, wydzielenie wspólnego wejścia walidatora bez zmiany reguł i zapisu „tymczasowej faktury” |
| Cele błędów | GUID działa, ale fokus zawsze description. Walidator strukturalny używa m.in. wspólnego `address.*` dla adresu głównego/korespondencji i nieindeksowanego `contacts.email` | **Poprawka** dokładnych ścieżek/obsługi starszych aliasów; bez fałszywego wskazywania adresu głównego dla błędu korespondencji |
| Idempotencja/wersje | Trwały rejestr faktur, OperationId, savepoint, replay i hash v1–v4. Produkt ma osobny wzorzec stabilnego ID/fingerprint. PUT faktury ma RowVersion, bez rejestru komend PUT | Ponowne użycie istniejących gwarancji; zaakceptowane wspólne jądro i osobny rejestr kontrahenta U04-A. **Rozszerzenie UI** statusu create i porównania po niepewnym PUT |

Nie buduje się ponownie kalkulatora, katalogu produktów, preferencji VAT, selectorów produktów, kopii/receptur lub ich Refresh. Nie rozszerza się typów faktur tylko dlatego, że istnieją enumy.

## 4. Zamknięta lista pól D02-C i ich rzeczywiste znaczenie

Podane limity są odczytane z bieżących walidatorów/kontraktów i lokalnego zamrożonego mapowania. Nie jest to nowa weryfikacja aktualności prawa lub zewnętrznego FA(3). Długości runtime są liczone tak jak istniejący .NET, bez obcinania/zaokrąglania. Pustka UI i null muszą mieć jawne, zgodne mapowanie; odczyt nie normalizuje historii.

| ID / pole i miejsce w modelu | Reprezentacja i obowiązujące ograniczenie | Persystencja / brakujący przepływ |
|---|---|---|
| F01 `Draft.IssuePlace` | Opcjonalny tekst, maks. 256; przy gotowości także poprawne znaki XML. Miejsce wystawienia, nie adres sprzedawcy ani nowa data | Kolumna `SalesInvoices.IssuePlace`; DTO i snapshot już istnieją. Edytor nagłówka, bez domyślania z adresu |
| F02 `Seller/Buyer.Name` | Do 512; wymagane dla gotowości, nie dla każdego częściowego Draft. Nazwa sprzedawcy z profilu; nabywca edytowalny lokalnie | Party.Data JSON. Katalog FullName ma 500, ShortName 100 i wymagalność; D04 potrzebuje świadomego uzupełnienia |
| F03 `IdentifierKind/Identifier/IdentifierCountryCode` | NIP, EuVat, Other, None; InternalId nie jest gałęzią stron głównych. Identifier do 50, NIP checksum/normalizacja, UE do 12 znaków numeru i istniejące prefiksy. None bez numeru. Kraj identyfikatora odrębny od kraju adresu | DTO/JSON istnieją. Sprzedawca NIP z TaxEntity, nie z dowolnego request. D07 wybiera tożsamość z dostępnych w kartotece; Other ma jawne pole kraju, brak wnioskowania z adresu |
| F04 `Party.Address` | Opcjonalny obiekt CountryCode + Line1 + Line2 + Gln. Struktura: kod `[A-Z]{2}`, linie do 512. Gotowość: słownik krajów z obecnego lokalnego FA(3), nie dowolne dwa znaki; adres sprzedawcy wymagany, brak nabywcy ma istniejącą diagnozę | Party.Data JSON. Dla źródła sprzedawcy wszystkie pola z profilu. Katalog ma adres strukturalny, więc mapowanie do linii jest tylko w jedną stronę jednoznaczne |
| F05 `Party.CorrespondenceAddress` | Ten sam typ i limity co adres główny; osobny adres korespondencyjny, nie druga linia adresu głównego. Nie tworzyć obiektu tylko po to, aby wyświetlić puste pola | Party.Data JSON; profil sprzedawcy obejmuje tę sekcję, nabywca ma lokalny edytor. W referencji brak; U03-B obowiązkowo dodaje ten sam typowany adres do katalogu |
| F06 `Address.Gln`, `CorrespondenceAddress.Gln` obu stron | Opcjonalny tekst do 13. Nie zakładać równo 13 cyfr ani checksum: bieżący test jawnie dopuszcza `ABC`, a lokalny TGLN nie narzuca wymyślonego wzorca. GLN należy do konkretnego adresu, nie do osobnego pola Party | Zapis w JSON obu adresów; cztery możliwe kontrolki, każda związana z odpowiednim adresem. Zachować zera i tekst, bez `number` |
| F07 `Party.Contacts[]` | Lista do 3 nie-null elementów `Email?/Phone?`; email do 255, telefon do 16, znaki XML przy gotowości. Nie jest to nazwa osoby kontaktowej. Aktualny kod nie sprawdza pełnej składni e-mail; zamrożony typ TAdresEmail ma dodatkowy wzorzec tokenu z `@` | Uporządkowana kolekcja w JSON. Edytor dodaj/usuń do 3; puste kontrolki nie dopisują fikcyjnego kontaktu. Sposób sygnalizacji formatu e-mail zachowuje rozdział technicznego Draft i gotowości, bez globalnego zaostrzenia starych zapisów |
| F08 `Party.Eori` | Opcjonalny tekst do 256, XML przy gotowości. Nie jest NIP/VAT UE/Other; nie jest automatycznie czwartą alternatywą z D07. Bez zapytań do zewnętrznego rejestru i bez nowego algorytmu podatkowego | Party.Data JSON; profil sprzedawcy, lokalny nabywca; w referencji brak pola; U03-B dodaje je do katalogu |
| F09 `Line.ExciseAmount` | Opcjonalna kwota całej pozycji, do 2 miejsc, `0..9999999999999999.99`; ExactDecimal jako tekst w API, decimal w domenie/SQL. null i zero różne. Lokalne mapowanie: `FaWiersz/KwotaAkcyzy`, kwota zawarta w cenie, nie dodatkowe obciążenie sum | Istniejące DTO, `SalesInvoiceLines.ExciseAmount`, approval i hash wejścia. Brak edytora. `sales-v4` nie dodaje jej drugi raz do netto/VAT/brutto. Nie tworzyć automatycznej stawki ani kalkulatora akcyzy. U01-A: edytor kwoty. U02-A: wszystkie nie-null kwoty, także 0, czyszczone wyłącznie po akceptacji istniejącego dialogu zmiany waluty |
| F10 `Fa3.Qualifications.ExciseRefund` | Osobny `QualificationDecisionData`, nie kwota. Lokalne mapowanie `ZwrotAkcyzy`. Ma pochodzenie/potwierdzenie jak inne kwalifikacje. Nie wolno podstawić bool/No wywnioskowanego z F09 | Już w JSON FA(3) i snapshotach, bez pełnego UI kwalifikacji. U01-A rozstrzyga: bez nowego edytora w 7, pozostaje w etapie 10 |
| F11 `Details.PaymentMethod/OtherPaymentDescription` | Dla „Inna” kod aplikacyjny 8 + opis; pozostałe 1–7/null zgodnie z kontraktem. Pole opisu do 256 według walidatora płatności | Details.Data JSON; punktowa poprawka UI i walidacji gotowości, bez harmonogramów i banków |
| F12 `DocumentStatus/InvoiceNumber` | Stan serwera i read-only numer. Dla Draft „numer nienadany”; nie pole wejścia i nie numer roboczy zastępujący finalny | Dane GET już są; prezentacja w formularzu. Brak nowego przejścia stanu, zatwierdzania i wystawiania |

**Profil sprzedawcy i pełne rozszerzenie katalogu U03-B obejmują odpowiadające im dane F02, F04–F08. Tylko NIP sprzedawcy pochodzi z TaxEntity; identyfikatory nabywcy pochodzą z jego danych/katalogu.** F01 jest polem faktury, F09 polem linii; nie są automatycznie domyślnymi profilu firmy lub produktu. Pozostałe BuyerLinkKey, CustomerNumber, statusy podatkowe, PlPrefix, uczestnicy i inne kwalifikacje pozostają zachowywane, ale bez nowych edytorów tylko z powodu wyboru D02-C.

### 4.1. Zamknięte sześć elementów rozszerzenia kartoteki

| ID | Pole docelowe / reprezentacja | Zakres wymaganej realizacji |
|---|---|---|
| C01 | otherTaxCountryCode, optional kod kraju Other | Odrębny od kraju siedziby/prefiksu VAT UE. DTO/UI i alternatywa TaxIdentity wraz z OtherTaxNumber; bez numeru nie tworzy samodzielnej alternatywy |
| C02 | RegisteredOffice.Gln, optional tekst max 13 | W AddressesData i kontrakcie siedziby; stara struktura street/building/apartment/postal/city/country pozostaje |
| C03 | correspondenceAddress, optional country/line1/line2 | Odrębny obiekt zgodny z InvoiceAddress, bez dodawania nowej roli do starej tablicy Addresses. Limity 2/512/512, bez parsowania ulicy |
| C04 | correspondenceAddress.gln, optional max 13 | Liść opcjonalnego adresu; presence zachowane także wewnątrz obiektu |
| C05 | contacts, 0..3 uporządkowanych par email/phone | Limity 255/16, bez null elementu, sortowania/deduplikacji. Missing zachowuje listę, jawne null/[] czyści do [] |
| C06 | eori, optional tekst max 256 | Osobne pole, nie alternatywa NIP/UE/Other, bez zewnętrznej weryfikacji |

Każdy C01–C06 ma domenę/persystencję, request/command/DTO/readery, formularz katalogu i walidację, mapowanie źródła, selector, Refresh oraz prefill/create/link. Nowy token agregatu obejmuje każdą zmianę danych i kolejności kontaktów. Siedziba zachowuje istniejące limity 200/20/20/20/200/2 i wymagany akronim 100/nazwę 500. Nie wyprowadzać kraju identyfikatora z adresu. Nie ma automatycznej synchronizacji w żadną stronę.

Profil sprzedawcy ma zamknięte Name, Address, CorrespondenceAddress, Contacts i Eori z limitami F02/F04–F08; NIP jest read-only z TaxEntity. Przy braku profilu nowy częściowy Draft ma NIP i brakujące dane profilu, bez przedstawiania TaxEntity.Name jako gotowej nazwy źródłowej; może ona być propozycją w ustawieniach profilu. Powstanie profilu później nie odświeża istniejącego Draft bez jawnej intencji.

W bieżącym `SalesInvoiceFa3Validator` limit długości/kształt struktury to inna warstwa niż pełna gotowość i późniejszy generator XSD. Plan nie nazywa obecnej walidacji kompletną walidacją XSD. Dokładniejsze cele błędów i techniczna informacja o formacie pól nie mogą stać się interpretacją prawa lub wymaganiem podatkowej akceptacji.

## 5. Źródła stron, własność i zgodność snapshotów

Podział realizuje D03 i przyjęte pełne U03-B. Nie jest wspólnym silnikiem wszystkich kartotek. Grupa przenosi tylko zadeklarowane liście danych posiadane przez dany typ źródła; docelowy katalog posiada także nowe pola, których nie ma jeszcze w referencji.

| Grupa | Sprzedawca | Nabywca — docelowy pełny katalog U03-B |
|---|---|---|
| Name | Nazwa z profilu | FullName |
| TaxIdentity | NIP z TaxEntity, read-only; kontrola związania z tenantem. Zmiana podatnika nie jest ukrytym refreshem starej faktury | Wybrany dostępny NIP/UE/Other albo None jako spójny zestaw rodzaju/numeru/kraju, w tym zapisany nowy kraj Other; bez kraju z adresu |
| MainAddress | Kraj, obie linie i GLN profilu | Mapowane kraj/linie ze strukturalnego RegisteredOffice **wraz z jego nowym GLN** |
| CorrespondenceAddress | Cały opcjonalny adres korespondencyjny, łącznie z jego GLN | Cały nowy opcjonalny adres korespondencyjny z GLN |
| Contacts | Cała uporządkowana lista kontaktów z profilu | Cała nowa uporządkowana lista do trzech par email/phone |
| Eori | EORI z profilu | Nowe optional EORI katalogu |

U03-B obowiązkowo rozszerza katalog o zamknięte sześć elementów: kraj Other, GLN siedziby, korespondencję i jej GLN, kontakty oraz EORI. Wszystkie są opcjonalne, z pełnymi DTO/API/UI/mapowaniem/wersjonowaniem/migracją. Nabywca ma sześć wybieralnych grup (64 maski), sprzedawca pięć zmiennych grup plus read-only kontrolę NIP (32 maski). Pusta maska nie stosuje danych. Pola poza zakresem katalogu (np. CustomerNumber, BuyerLinkKey i kwalifikacje podatkowe) nadal nie są jego własnością. „Brak własności pola” jest inny od „posiada i proponuje null”; niekompletna odpowiedź API nie jest źródłowym null.

Przepływ wymagany: zakończenie aktywnego edytora → odczyt aktualnego źródła i wersji → diff danych dokumentu i źródła → jawna maska i podgląd wyczyszczeń → kontrola kontekstu/revision → serwerowe rozstrzygnięcie → lokalne atomowe apply → późniejszy osobny zapis faktury. Domyślna maska pusta; null może zastąpić wybraną posiadaną wartość dopiero jako widoczne wyczyszczenie. Anulowanie nie zmienia pól, dirty, raw/invalid ani metadanych.

Nowa własność GLN oznacza, że jawny Refresh wybranej MainAddress może obejmować również jego wyczyszczenie, widoczne w diff. Inny przypadek to legacy zapis katalogu: starszy PUT bez nowego gln zachowuje go, a niejawne usunięcie rodzica ze znanym GLN podlega atomowej odmowie zamiast utraty nowych danych. Nowy klient deklaruje świadome usunięcie całej siedziby wraz z GLN zamkniętą metadaną clearFields:["registeredOffice"]. Szczegółowa tabela presence/null/[]/rodzic jest w §4 kontraktów 7.0. Nie tworzy to uniwersalnego JSON Patch ani nowej decyzji biznesowej.

Presence nowych pól musi dotrwać od JSON przez request/command do merge po uzyskaniu ochrony i odczycie aktualnego agregatu. Pominięta właściwość zachowuje zapisane dane, jawne null czyści nullable scalar/obiekt, contacts:null lub [] świadomie czyści do [], obecna lista zastępuje kolejność. Korespondencja zachowuje także obecność liści, np. pominięty gln/line2 nie staje się null. Nowy klient używa expectedVersion; legacy request bez tokenu nie otrzymuje fikcyjnej ochrony wszystkich konfliktów starego core, ale nie może gubić pominiętych nowych pól.

Metadane powinny być typowane dla stron, z identyfikatorem źródła, wersją/kontraktem aktualności i bazowymi wartościami/pochodzeniem per grupa. Niewybrane grupy zachowują poprzednie wersje. Lokalne zmiany nabywcy po wyborze źródła nadal są dozwolone; baseline źródła i bieżąca wartość dokumentu nie są tym samym. Kilka częściowych refresh przed pierwszym zapisem wymaga zachowania ich zaakceptowanych intencji, a nie jednej wersji nadpisującej wszystkie grupy. Same metadane przesłane przez klienta nie są dowodem; backend weryfikuje je na podstawie kontrolowanego odczytu i kontraktu resolve, w tym dostępnych identyfikatorów.

Różne wersje w **już utrwalonych** grupach są prawidłowe; zwykły zapis nie sprawdza ich jak nowego wyboru. Dla nowych, jeszcze niezapisanych intencji wszystkie efektywne wybrane grupy muszą przejść kontrolę aktualności. Jeśli wcześniejszy wybór stał się nieaktualny po kolejnym odczycie źródła, końcowy zapis odmawia atomowo i wymaga jawnego ponownego rozstrzygnięcia, zachowując lokalne wartości. Test sekwencji wersji obejmuje także tę odmowę, nie obietnicę przyjęcia każdej kombinacji bez historii źródła. Nie tworzyć ukrytego archiwum wszystkich profili lub podpisywanych poświadczeń jako obejścia tego warunku.

Nowa propozycja jest związana z tenantem/aktorem, kluczem dokumentu, jego wersją bazową i rewizją UI oraz źródłem. Zmiana któregokolwiek kontekstu unieważnia **propozycję**, nie usuwa już zachowanego snapshotu. Akceptacja nie zapisuje faktury i nie utrzymuje transakcji w czasie dialogu. Przy końcowym zapisie backend sprawdza zaakceptowane intencje pod ochroną źródeł, nie odświeża każdego Party do aktualnego stanu.

Select innego nabywcy, Refresh tego samego źródła i LinkCreated po potwierdzonym create to różne intencje. LinkCreated nie podmienia pól i nie nadaje źródłowego baseline danym, których z katalogu nie pobrano; sprawdza rzeczywisty wynik operacji i tenant. U07-A rozstrzyga Select: całkowity nowy Party, bez kontaktów/adresów/EORI/innych danych poprzedniej strony, z listą utraty niepustych wartości i potwierdzeniem; cancel zachowuje całość. Ten sam powiązany kontrahent otwiera D03. Odłączenie linku nadal zachowuje cały snapshot.

Prefill D04 przenosi także C01–C06: kontakty nabywcy, EORI i korespondencję z GLN w tym samym formacie oraz jednoznaczne kraj/GLN siedziby. Swobodne linie siedziby faktury pozostają widoczną pomocą do ręcznego uzupełnienia struktury katalogu; brak automatycznego parsowania lub cięcia nazwy 512 do 500 i zgadywania ShortName. Numer VAT UE nie potwierdza automatycznie IsEuVatRegistered. Zmienione dane katalogowego dialogu nie wracają na fakturę przez LinkCreated; późniejszy refresh wymaga osobnego świadomego wyboru.

Każda ścieżka zmiany kontrahenta, także stary PUT, musi zmienić wersję całego agregatu i respektować ochronę odczytu źródła. RowVersion tylko na tabeli Contractors bez dotknięcia korzenia przy edycji adresu nie rozwiązuje problemu. Obecny dwufazowy odczyt danych i adresów wymaga spójnego odczytu/końcowej kontroli wersji. Zalecana implementacja: token agregatu, krótka ochrona Shared źródła i odpowiadający writer Exclusive; brak nowego globalnego Exclusive całego tenanta. Procesy starego i nowego serwera nie mogą równocześnie omijać tego protokołu — U06.

### 5.1. R02 — kompletność wejść zmiany nabywcy

Statyczny przegląd potwierdza przyczynę audytu: **GUS w SalesInvoiceForm ma osobny callback budujący krótki Buyer**, niezależny od selectContractor; createdContractor po istniejącym "Dodaj i wstaw" także kończy pełną podmianą. Sam katalogowy Select nie zabezpiecza tych wejść. Ponadto backend PrepareParty uzupełnia wybór ID-only, a GusContractorMapping w dialogu katalogu ma własną semantykę mapowanych null/pustych pól, potwierdzoną istniejącymi asercjami. Nie wolno przenosić tej semantyki na nieposiadane kontakty/GLN/EORI/korespondencję.

| Trasa / ID macierzy kontraktów | Obowiązujący skutek i ochrona |
|---|---|
| Lookup innego ContractorId P01 | Pełny nowy Buyer U07, z sześcioma grupami U03-B i neutralnymi pozostałymi polami. Wykaz rzeczywistej utraty całego starego Buyer i linku/metadanych, zgoda, cancel bez mutacji |
| Ten sam link P02 i Refresh P03 | Ten sam ID otwiera D03, bez resetu; dopiero wybrane posiadane grupy mogą się zmienić. Niewybrane i pozostałe lokalne zachowane, jawny diff/null, właściwe wersje grup |
| "Dodaj i wstaw" P04 | Po sukcesie katalogu pełny Select P01 z osobną ochroną. Cancel/stale przy wstawieniu zachowuje fakturę, utworzony kontrahent pozostaje. To nie jest D04-LinkCreated |
| Pobranie GUS P05, zastosowanie w fakturze P06, GUS w dialogu katalogu P07 | Sam fetch nie zmienia formularza. GUS-01 A: pusty → uzupełnij, zgodny NIP → domyślnie aktualizuj, sprzeczny → tylko zastąp, niejednoznaczny → jawny cel. Update zachowuje poza-GUS wartości/link, Replace usuwa dawną stronę/link po zgodzie na realną stratę. P07 tylko roboczy prefill z preserve missing/null/blank, bez auto-save katalogu lub mutacji faktury |
| Ręczny liść P08, identyfikacja P09, usunięcie grupy P10 | Miejscowa zmiana nie rekonstruuje całego Party. Bez zgody na każdy klawisz bezpośrednio edytowanego liścia; D07 i grupowe usunięcie mają zakres straty/zgodę/cancel. Dane innych grup, link i baseline źródła pozostają |
| Detach P11, D04 Prefill/Create P12, LinkCreated P13 | Detach usuwa tylko bieżący związek/aktywne intencje źródłowe, bez utraty wartości. Prefill/create nie zmieniają faktury. LinkCreated wyłącznie ID potwierdzonej operacji w aktualnym kontekście, bez kopiowania korekt lub fikcyjnego baseline |
| Backend ID-only P14 | Nowe źródło wymaga protokołu, nie dawnego cichego uzupełnienia. Zwykły zapis zachowanego snapshotu nie staje się nowym Select |
| New/load/saved P15, D10 przyjęcie serwera P16 | newDraft Buyer=null; GET odtwarza zapisane dane, nie źródła. Późny save nie usuwa nowszej edycji. Odczyt do diff bez zmian; przyjęcie całego serwera wyłącznie świadomie z ochroną realnej utraty i bieżącej rewizji |

Normatywna macierz **P01–P16** i **R02-L01–L09** w §5.3–5.4 kontraktów rozlicza dla każdej trasy tożsamość, własność, lokalne dane, utratę, dialog/cancel i provenance. Propozycja/zgoda związana z tenant/session/documentKey/InvoiceVersion/clientRevision; sprawdzana po fetch i tuż przed atomowym apply. Cancel/close/odmowa zachowują pełny Draft/raw/dirty/link/baseline/intents. Dialog obejmuje także niewidoczne CustomerNumber/BuyerLinkKey i kwalifikacje, nie tylko nazwę/adres. Żadne źródło nie potwierdza podatkowo VAT/PlPrefix/TaxpayerStatus; globalne Fa3.Qualifications nie są częścią Buyer i nie są automatycznie zmieniane.

**GUS-01 A + UX przyjęte przez właściciela.** Domknięcie obejmuje dokładny model z C §5.5: definicję pustki, normalizację identyfikatora tylko do porównania, pola/presence i skutki celu. Nie tworzy nowego provider snapshotu GUS, kalkulatora podatkowego lub automatycznego CRUD katalogu.

| Klasa / przykład | Wymagany UX i skutek |
|---|---|
| Pusty Buyer według wszystkich pól i kontekstu edycji | Uzupełnienie bez dodatkowego celu/zbędnej zgody. Nazwa/adres z dostarczonych danych, poprawny NIP albo None przy jego braku; nowy jednorazowy Buyer |
| Nip A/GUS A albo poprawny EuVat(PL,A)/GUS A | Domyślnie Update, dostępne jawne pełne Replace. Update zachowuje istniejącą gałąź identyfikacji, link, dawne wersje/baseline i pola spoza GUS |
| Dwa różne poprawne porównywalne NIP | Tylko Replace albo anuluj; Update zabronione także w handlerze. Replace usuwa wszystkie niewnoszone dane starego Buyer i link, po zgodzie na rzeczywistą stratę |
| Other, zagraniczny VAT, None/brak numeru lub lokalnie niepoprawna trójka | Niejednoznaczność, jawny wybór celu. Nie utożsamiać Other z NIP ani czerpać kraju z adresu. W Update zajęta/niepełna trójka zachowana, całkowicie pustą neutralną można uzupełnić jedynym NIP GUS z podglądem |
| NIP wyniku niepusty, ale błędny, albo wynik niezgodny z żądaniem Nip Q | Błąd odpowiedzi bez apply; brak cichego None lub zastąpienia innym wynikiem |

Pustka wymaga null/pustych tekstów we wszystkich tekstowych liściach, pustych adresów/kolekcji, braku linku/statusów/audytu i Buyer-source context/raw/invalid. Domyślne Nip/None bez numeru/kraju może być neutralne. Country PL, kontakt null/null, same spacje, kwalifikacja z audytem lub oczekująca intencja oznaczają niepusty stan. To konserwatywna definicja rzeczywiście dostępnych danych, bez ich normalizowania lub uznawania kraju za domyślny bez dowodu.

NipKey używa istniejącego ContractorIdentifierValidator (Trim kopii, cyfry/spacje/myślniki, usunięcie tylko dwóch separatorów, 10 cyfr i istniejąca suma kontrolna). Alias VAT UE tylko dla poprawnej gałęzi PL i numeru będącego NipKey; nie zmienia kind/number/country ani rejestracji VAT. Inne VAT UE/Other są nieporównywalne z GUS.Nip, REGON/KRS/nazwa/kryterium nie dowodzą NIP. Obecny snapshot jest punktem odniesienia: przy B=A/K=B/G=A Update zachowuje link i pokazuje odrębną rozbieżność kartoteki; przy B=A/K=B/G=B konflikt B/G dopuszcza tylko Replace i usuwa link mimo zgodności G/K. K nie ma nadrzędności i nie jest automatycznie odczytywany/odświeżany.

Zakres do Buyer to fullName→Name, nip→TaxIdentity w dozwolonych gałęziach i supplied składniki siedziby→Line1/Line2/kraj PL źródła BIR. Missing/null/blank opcjonalnego pola nie tworzy clear w Update, zły typ lub niepoprawna nowa projekcja daje brak apply. Nie dopisywać REGON/KRS/shortName/administracyjnych danych jako nowych pól faktury. Line1/Line2 są swobodnymi niepodzielnymi tekstami: nowa niepusta linia budowana tylko z nowych składników, bez parsowania/mieszania starej; pełne zastąpienie niepustej linii z widoczną stratą i zgodą. Brak wszystkich nowych składników danej linii zachowuje ją; brak adresu nie tworzy country PL. PostOfficeCity nie zastępuje city.

Update zachowuje GLN siedziby, całą korespondencję z GLN, EORI, kolejność i tekst kontaktów, lokalne liście i kwalifikacje Buyer, SourceContractorId i rzeczywiste baseline/wersje. GUS nie potwierdza ich aktualności. Replace po zgodzie buduje cały nowy Buyer bez starych danych/linku/aktywnego binding, neutralizuje kwalifikacje tej poprzedniej strony i anuluje tylko Buyer-intents; rzeczywisty Detach według istniejącego protokołu, bez fikcyjnego Select GUS. Seller, produkty, globalne Fa3.Qualifications i dawna historia pozostają. D04-create/link i D03/D07 zachowują odrębne świadome operacje.

Fetch nic nie stosuje. Zgoda związana z celem i pełną propozycją przed→po, także raw, link i metadane; cancel/close/odmowa zachowują pre-state. Lokalna generacja żądania i token tenant/session/documentKey/Version/revision/Buyer/query sprawdzane po fetch, przy wyborze i przed apply; A→B→A także stale. Tylko najnowsza generacja zmienia results/loading/error, stare finally lub sukces po Abort ignorowane. Zmiana celu wymaga nowego diff/zgody, double apply blokowane consumed proposal. RequestGeneration nie jest GUS RowVersion. Unknown create/PUT i prawa nadal respektowane, bez zmian frozen requestu lub nowego OperationId.

Normatywne macierze C §5.5: **GUS-I01–I13**, **K01–K06**, **F01–F12**, **U01–U04**, **N01–N18**. Powiązanie R02→przyczyna→GUS-01 A→kontrakt→7C/D/E/H/I/J→T7-C4/C5/D5/E4/H2/I5/J3→K7/A7 jest w C §5.5.8, P §6 i raporcie. R02 poprawione dokumentacyjnie do niezależnego reaudytu, bez formalnego zamknięcia. Kontrakty R01/R03 w C §6.2–6.3 zachowano bez zmian: GUS nie tworzy nowej intencji serwerowej/wersji hasha/reguł, a pozostawione kontakty mogą nadal mieć diagnozę bieżącej gotowości bez modyfikacji danych.

## 6. Idempotencja, zapis i walidacja bieżącego formularza

### 6.1. Co można ponownie wykorzystać

`SalesInvoiceOperationExecutor` realizuje użyteczne gwarancje: autoryzacja przed odczytem klucza, chroniona własna transakcja, blokada klucza, porównanie niezmiennego wejścia, savepoint, trwały wynik biznesowy, ponowne prawa przed COMMIT i replay. Jest jednak zależny od `SalesInvoiceOperationCommand.InvoiceId`, enumu sześciu operacji faktury, repozytorium faktur i wyniku ze statusem/numerem/rezerwacją. SQL ma FK do trwałej tożsamości faktury i CHECK wymagający rezultatu fakturowego. **Nie wolno podstawić ContractorId jako InvoiceId ani dopisać nowego kind bez zmiany modelu.**

`ProductRepository` pokazuje węższy, istniejący wzorzec: stabilny ID tworzenia, fingerprint pierwotnego wejścia, wersja projekcji i replay pod blokadą z bieżącymi prawami. Zapewnia ponowne uzyskanie sukcesu, lecz nie jest ogólnym rejestrem trwałych odmów ani wszystkich stanów operacji. Obecny `ContractorRepository.AddAsync` otwiera własną transakcję; nie może bez zmian wejść do kontrolowanej transakcji koordynatora.

**U04-A jest przyjęte:** ograniczone wspólne jądro koordynacji, adapter istniejącej faktury i osobny typowany rejestr kontrahenta z PK(TenantId,OperationId) i odrębnym namespace. Stare tabele, klucze, kontrakty, hashe v1–v4, historyczne wyniki i FK faktur pozostają. Nie tworzy się drugiej niezależnej implementacji reguł retry, uniwersalnego silnika komend ani przebudowy produktów. Wymagany szczególnie dokładny niezależny audyt 7B, w tym starego savepoint/replay/COMMIT po ograniczonej ekstrakcji.

Nowa operacja kontrahenta musi zachować identyczne wejście i OperationId podczas niepewności, wynik trwale powiązany z tenantem/aktorem i utworzonym ID oraz atomowy COMMIT kontrahenta z rezultatem. Timeout/utrata odpowiedzi nie oznacza odmowy. Powtórzenie nie tworzy duplikatu; inne wejście pod tym samym kluczem daje konflikt. Znana zakończona odmowa jest odróżniona od nieznanego wyniku. Nie przechowywać pełnego formularza/PII w rejestrze, jeśli wystarcza wersjonowany fingerprint i zwięzły rezultat.

### 6.2. D10 i semantyka zapisu faktury

Create faktury zachowuje InvoiceId, OperationId i zamrożony payload. UI odpytuje istniejący status operacji i potrafi jawnie ponowić identyczne create. Zarejestrowany sukces jest odczytywany przed ponownym rozwiązywaniem zmienionych źródeł. 202 i status InProgress nie są sukcesem; 404 statusu może oznaczać brak **zatwierdzonego wpisu** podczas trwającej transakcji, nie dowód rollbacku. Nowy OperationId dopiero dla świadomie nowej operacji po ustaleniu losu poprzedniej.

PUT pozostaje kontrolowany Version bez automatycznego retry. Po niepewnym wyniku UI pobiera aktualny dokument do osobnego porównania z lokalnym i zachowanym wysłanym stanem. Odczyt nie nadpisuje formularza. Można jawnie przyjąć wersję serwera lub wrócić do lokalnych danych; przy nowszej edycji potrzebna ochrona utraty. Samo odczytanie nowej Version lub identycznych wartości nie identyfikuje autora konkretnego COMMIT. Pełne scalanie i lease pozostają w 9.

Nowe źródła wymagają precyzyjnych kodów konfliktu źródła, dokumentu i klucza operacji z zachowaniem fallback dla starszego `ConcurrencyConflict`. Nie utożsamiać wszystkich 409 z przyjętym Low SQL. Zamrożony payload musi zawierać także nowe intencje stron; nowy odczyt profilu nie może go zmienić przed retry.

**R01 — zidentyfikowana przyczyna i kontrakt poprawki.** Executor porównuje pod zapisaną HashVersion, a V1 jawnie enumeruje pola. Dodanie v5 bez bramki nie gwarantuje objęcia nowych intencji przy odczycie receipt v1–v4. Nowe partySourceProtocolVersion/intents/metadata muszą przejść od HTTP przez mapper do kontroli **reprezentowalności przed porównaniem**. Nie wolno porównać okrojonego requestu i uznać intencji za wykonaną dawnym sukcesem/odmową. Istniejące HasReferences/HasProducts i przypadki 3D–3F pozostają.

| Zapisana wersja | Dawny request w swoim zakresie | Nowa semantyka stron N pod tym samym kluczem |
|---|---|---|
| v1 | Replay po zgodności całego wejścia, Kind 0–3 i bez R/P | 409 UnsupportedHashVersion, bez DML lub zmiany receipt |
| v2 | Jak dotąd, bez referencji/produktów | Ta sama odmowa |
| v3 | Z dopuszczonymi referencjami, bez produktów | Ta sama odmowa |
| v4 | Z dopuszczonymi referencjami/produktami | Ta sama odmowa |
| v5 | Legacy bez pierwotnego jawnego N nie jest tym samym wejściem | Identyczne frozen N→Original; zmienione/opuszczone człony→OperationKeyReused |

Z oznacza brak nowej semantyki: protocol pominięty/null, intents pominięte/null/[], metadata pominięte/null; nie kasuje provenance. Jawny protocol=1 jest N nawet z pustymi intencjami; intencja/metadane bez poprawnej wersji nie są Z, lecz błąd protokołu. Nie scalać null/[] istniejących pól biznesowych. Nowy klucz N→sales-invoice/v5, pozostałe według zachowanej selekcji v2/v3/v4. Pełny iloczyn wersji, L/R/P/N, presence, statusów, nieznanych wersji i starej rezerwacji oraz kody są w **C §6.2, R01-M01–M10**. Stary identyczny replay nie odpytuje bieżącego źródła ani nowej gotowości e-mail; hashe v1–v4/wyniki/rezerwacje bez przepisywania. T7-B5/H1/I3/I5/J3 obejmują równoległość, utratę odpowiedzi/COMMIT oraz asercje SQL i receipt, nie tylko VersionFor. To poprawka zgodności wejścia, bez zmiany mechanizmu kryptograficznego.

### 6.3. Niezapisująca walidacja D06

Nowa operacja przyjmuje bieżący Draft, kontekst nowego/istniejącego dokumentu, wersję bazową oraz klucz/revision UI. Używa wspólnych reguł integralności, kalkulatora, gotowości i aktywnej serii oraz niewprowadzających zapisów kontroli źródeł. Dane biznesowe pochodzą z request, nie są zastępowane ostatnim GET. Nie wywołuje `CreateAsync`, `UpdateAsync`, `SaveChanges`, numeracji, auto-potwierdzania kwalifikacji ani resolvera, który zapisuje intencję w bazie.

Obecny walidator przyjmuje agregat i jego zapisane wyniki. Należy wydzielić wspólne wejście walidacji danych/wyników z adapterem zachowującym dotychczasowe sprawdzanie realnego agregatu podczas approve. Utworzenie śledzonej „próbnej faktury” przez produkcyjny save nie spełnia D06. Normalizacja i obliczenie kopii w pamięci nie zmieniają formularza, historii lub pochodzenia.

Techniczny feedback nowych kontrolek i wspólna gotowość powinny objąć format e-mail z istniejącego zamrożonego typu (min. 3, max. 255, niepuste części wokół `@`), bez DNS lub walidacji zewnętrznej. To wskazana luka między limitem runtime a typem pola; nie nowy warunek podatkowy ani obowiązek pełnego XSD. Zachować technicznie dopuszczalny częściowy Draft i jego istniejące wartości, bez zaostrzania samego GET/PUT przez tę kontrolę gotowości. Dla GLN nie dodawać wzorca, którego typ nie posiada.

Odpowiedź rozdziela: techniczne naruszenia danych, biznesowe braki dopuszczalnego Draft, ostrzeżenia istniejącego walidatora i informacje, które pola mają edytory dopiero później. Ostatnia klasyfikacja jest opisem zakresu UI, nie usunięciem reguły lub nowym wnioskiem podatkowym. Przy technicznie nieczytelnym payloadzie nie deklarować kompletnej walidacji wszystkich gałęzi. Zachować stabilne Code/Path; nowe dokładne ścieżki kontaktów i korespondencji mają mapowanie także dla starych aliasów.

„Sprawdź fakturę” kończy aktywny edytor, czeka na konwersje i operacje źródeł zmieniające dane, przechwytuje konkretną rewizję. Nie musi czekać na niezapisujące preview starszej rewizji, ponieważ backend walidacji oblicza otrzymany payload. Zmiana danych od razu unieważnia wynik; późna odpowiedź jest odrzucana. Brak API per klawisz. Funkcja wymaga właściwego dostępu do edycji nowego lub bieżącego Draft; nie nadaje dodatkowych praw do katalogów. Nie wolno wyświetlać „gotowa do wystawienia” tylko na podstawie CalculationComplete.

### 6.4. Wiążące granice uprawnień i izolacji

SellerProfile.Manage jest niezależne od SalesInvoices.Read; odczyt profilu przez jedno z nich, zapis tylko Manage, default Admin tak/User nie i istniejące delegowanie. Manage nie daje odczytu faktur, EditDraft nie daje Manage. Katalog zachowuje obecne zasady, bez Contractors.Write; nowe status/replay create są wyłącznie dla inicjatora z aktualnym dostępem/prawami. Inna osoba może użyć utworzonego kontrahenta bez dostępu do operacji. Polityka operacji faktur pozostaje niezmieniona. Pełna macierz i negatywne próby są w §3.4 planu i §7 kontraktów, w tym tenant/CSRF/revoke przed replay/po oczekiwaniu/przed COMMIT.

### 6.5. R03 — historyczne reguły i nowe sprawdzenie e-mail

Obecny Capture.RulesVersion ma **issuance-v2**, a istniejący test wprost sprawdza tę etykietę. Dodanie EmailFormat-v1 do wspólnej gotowości wymaga **issuance-v3**, niezależnie od nowej projekcji wejścia sales-invoice/v5 i danych fa3-model-v4 dla metadanych stron. Kalkulator pozostaje sales-v4. Writer nowego approval musi rzeczywiście użyć wyniku nowych reguł i tego samego payloadu; nie wystarcza podmiana stałej/testu. Readery historii nie uruchamiają latest IssuanceValidator.

| Przypadek | Obowiązujące zachowanie |
|---|---|
| Stare snapshoty, Approved/Issued, stare RulesVersion lub brak etykiety | Zachowane bajty/wartości i dawny kontrakt odczytu; brak podniesienia do v3, cofania, przeliczania, rebind lub blokowania odczytu nową regułą |
| Zwykły GET/PUT Draft bez zmiany kontaktów i świadoma edycja kontaktów | Dotychczasowe granice struktury/limitów; sam nowy format e-mail nie blokuje save Draft i nie usuwa danych. Ręczne raw/null/pusty tekst rozróżniane, bez automatycznej normalizacji |
| Nowy Select/Refresh, także niepoprawne historyczne kontakty | Przeniesienie dokładnych wartości wyłącznie w zaakceptowanych grupach; brak cichej naprawy/odznaczenia/usunięcia. Bieżąca gotowość ocenia wszystkie właściwe kontakty według v3 |
| Nowy input Contacts profilu/katalogu; legacy pominięcie | EmailFormat-v1 dla jawnie nowych danych, niepoprawne → 400 InvalidEmailFormat atomowo; opcjonalny null dozwolony. Pominięta lista legacy zachowuje tekst bez uznawania go za nowy input, zgodnie z presence |
| "Sprawdź fakturę" / validate-issuance na żądanie | Bieżący payload i issuance-v3, InvalidEmailFormat z indeksowaną ścieżką i bez DML. Nowa diagnoza gotowości nie jest zmianą zapisanej historii |
| Nowe zatwierdzenie, także po unapprove | Nowa gotowość v3 może odmówić przy starym niepoprawnym kontakcie; poprawny/null nie blokuje. Sukces tworzy nowy approval issuance-v3, bez zmiany wcześniejszego |
| Identyczny historyczny replay | Zgodność z R01→Original bez ponownej walidacji e-mail/zmiany RulesVersion. Zmieniony kontakt pod tym samym OperationId to inne wejście |

Reguła jest zamrożonym lokalnym TAdresEmail: xsd:token na **kopii** do sprawdzenia, min 3/max 255, `(.)+@(.)+`, bez wymyślonych RFC/DNS/MX, bez zmiany przechowanego tekstu i bez pełnej walidacji XSD. Zachować limity surowego pola/XML i GLN=ABC. Szczegóły, osie wersji i macierz **R03-V01–V09** zawiera C §6.3; T7-G5/I3/I5/J3 rozdzielają stary fixture issuance-v2 i nowe capture issuance-v3. Zamrożony helper nowych kontaktów dostarcza 7A, 7B go używa, 7G wiąże go z regułami/capture; stąd krawędź 7A→7B w planie. Nie jest potrzebna decyzja o retroaktywnym poprawianiu historii, bo kontrakt tego zabrania.

## 7. Rejestr zaakceptowanych U01–U07/GUS-01 i materiał 7.0

Rejestr obejmuje **18/18 zaakceptowanych decyzji: D01–D10, U01–U07 i GUS-01 A wraz z UX**. Wcześniejsze D/U zachowane. Pełne kontrakty w [dokumencie 7.0](Stage7ContractDecisions20261229.md), poprawki R01–R03 do niezależnego reaudytu bez formalnej akceptacji planu/7.0 lub zlecenia implementacji.

| ID / przyjęty wybór | Wiążący rezultat |
|---|---|
| **U01 — A** | Optional Line.ExciseAmount w szczegółach, exact/null/0, zawarta w cenie bez drugiego doliczenia netto/VAT/brutto, bez kalkulatora akcyzy. ExciseRefund zachowane, edytor w 10 |
| **U02 — A** | Waluta faktury. Jawna zmiana waluty czyści wszystkie nie-null kwoty, również 0. Dotknięte pozycje i zakres utraty w istniejącym dialogu, bez osobnego dialogu akcyzy/konwersji. Cancel/GET/zwykły zapis zachowują dane |
| **U03 — B** | Pełne opcjonalne rozszerzenie kartoteki: kraj Other, GLN siedziby, korespondencja z GLN, maks. trzy uporządkowane pary email/phone, EORI. Wszystkie warstwy CRUD, źródła, selector, refresh i prefill/create/link. Dotychczasowe pola/funkcje zachowane. Presence missing/null/clear; starszy PUT nie usuwa pominiętych nowych pól. Cały agregat wersjonowany. Bez automatycznej synchronizacji i kraju identyfikatora z adresu |
| **U04 — A** | Ograniczone wspólne jądro koordynacji i typowane adaptery. Stary rejestr/klucze/kontrakty/wyniki/hash v1–v4 faktur zachowane. Odrębny rejestr kontrahenta PK(TenantId,OperationId), bieżące prawa/savepoint/replay/niepewny COMMIT. Bez uniwersalnego silnika komend i przebudowy produktów. Szczególnie dokładny niezależny audyt 7B i regresja fakturowa |
| **U05 — A+A** | SellerProfile.Manage niezależne od Read; odczyt przez właściwe Manage lub Read. Dotychczasowe przyjęte defaulty i delegacja. Status/replay kontrahenta tylko inicjator z aktualnym dostępem/prawami; inni korzystają z kontrahenta, nie cudzej operacji. Bez Contractors.Write i zmiany polityki operacji faktur |
| **U06 — A** | Nowe źródła/refresh tylko jawnym aktualnym protokołem. Stare GET/history/replay i PUT niezmienionego sprzedawcy zachowane. Zakaz ręcznej podmiany/fikcyjnego pochodzenia. Brak profilu dopuszcza Draft, kompletna historyczna strona ma informację nieblokującą przy gotowości według danych/reguł, bez rebind. Kontrolowany rollout bez starego writera |
| **U07 — A** | Inny kontrahent całkowicie zastępuje nabywcę nowym snapshotem bez danych poprzedniej strony. Lista rzeczywiście traconych niepustych danych/potwierdzenie, cancel bez zmian. Ten sam link → D03; LinkCreated i detach zachowują dane. Bez automatycznych potwierdzeń kwalifikacji |
| **GUS-01 — A + UX** | Pusty Buyer uzupełniany bez dodatkowego celu; zgodny NIP domyślnie Update z zachowaniem poza-GUS danych/linku; inny NIP tylko pełne Replace z usunięciem dawnych danych/linku; niejednoznaczność wymaga celu bez aktualizacji przy konflikcie. Realna strata pokazana/potwierdzana, cancel zachowuje całość; missing GUS nie jest clear w Update, bez auto-create/PUT katalogu, kwalifikowania VAT lub fikcyjnej wersji źródła |

D01–D10/U01–U07 zachowane; GUS-01 A i UX jawnie zaakceptowane. Niejednoznaczność ma własny świadomy wybór celu, nie starą rekomendację blokady aktualizacji bez wspólnego NIP. Nie wykryto nowej koniecznej decyzji właściciela poza przyjętymi 18; niezależny reaudyt i formalna akceptacja planu/7.0 nadal osobne.

## 8. Zmiany warstw, migracje i granice etapów

| Warstwa | Konieczny zakres przewidywanych zmian po akceptacji |
|---|---|
| Domain | Profil i pełne C01–C06 katalogu z regułami/presence; typowane metadane/intencje stron i wynik create kontrahenta; wspólne wejście walidacji. Bez zmian matematyki `sales-v4`, cen, VAT i rabatów |
| Application | Profil i prawo, kontrolowane compare/resolve stron, source ownership, idempotentne create kontrahenta i link; walidacja bieżącego payloadu. Współdzielone istniejące przypadki użycia i autoryzacja, nie nowy mediator |
| Infrastructure | Profil per tenant, pełne C01–C06/wersja korzenia, typowany magazyn rezultatu create U04-A, nullable metadane stron. Przyłączenie istniejącego CRUD kontrahentów do własnej/rozpoznanej chronionej transakcji i presence merge. Spójne odczyty i brak writerów omijających protokół |
| API/contracts | Pełne C01–C06 w CRUD/request/command/DTO/readerach, presence/clearFields/expectedVersion i legacy preserve; profil GET/PUT, compare/resolve, create/status kontrahenta, validate bieżącego Draft, intencje/pochodzenie. Zachować istniejące endpointy/statusy tej samej operacji; nowe konflikty ze stabilnym kodem i tenantowym scope |
| React | Nowa sekcja ustawień profilu, pełne opcjonalne C01–C06 w istniejącym formularzu katalogu/walidacji, kontrolki stron/nagłówka/akcyzy, identyfikatory, potwierdzane przejścia, prefill/create/link, ruch linii, validation/cele i status/reconciliation. Zachować ApiClient/RequestContext, reducer i stabilny renderer |
| Dokumentacja/testy | Nowe macierze, testy per pakiet i realne przekroje, instrukcje migracji i zależności; potwierdzić D09 w nowej dokumentacji. Oryginały, acceptance i OpenFindings bez przepisywania |

Plan przewiduje wyłącznie **nowe migracje w przyszłej implementacji**: profil, wersjonowanie i pełne obowiązkowe rozszerzenie kontrahenta U03-B, rejestr create U04 oraz nullable metadane stron i dozwolone nowe formaty historii. Dokładna liczba plików i timestampy dopiero podczas zatwierdzonego wykonania. Nie dublować już istniejących pól faktury IssuePlace/Contacts/Gln/Eori/ExciseAmount; katalog i profil potrzebują jednak nowej persystencji tych danych. Nie zmieniać zastosowanych migracji, nie backfillować profili/snapshotów fikcyjnymi wartościami. Techniczny token nowych wierszy wersjonowania nie jest historycznym pochodzeniem dokumentu.

Nowe formaty są addytywne i jawnie wybierane; starsze hashe, capture/readery strict, źródła produktów i approval pozostają odczytywalne. Zmiana struktury domain serializowanej przez strict capture wymaga jawnego rozszerzenia projekcji, nie automatycznego serializowania nowego członu do starego formatu. Nie uzupełniać Approved aktualnym profilem ani nie przeliczać odczytywanej historii.

Plan rollout odróżnia stary request do nowego serwera (legacy preserve i nowe guardy) od starego binarium writer (niedopuszczalne równolegle). Przed przyszłym wdrożeniem wymagane syntetyczne upgrade/restore, odcięcie starych instancji/API/zadań, zgodny zestaw schema/serwer/UI i kontrola po wdrożeniu. Down po użyciu nowych danych nie może ich usuwać; restore/roll-forward i zgodne binaria zamiast pozornej bezpiecznej degradacji. W tej sesji nie wykonuje się żadnego z tych działań ani operacji bazy roboczej. Kolejność zasobów i granice transakcji wyszczególniają §3.3 planu i §8.1 kontraktów.

| Późniejszy etap | Wpływ decyzji etapu 7 |
|---|---|
| **8** | Poprawka 8 „Inna” i jawne reguły akcyzy przy walucie nie przenoszą dostawców kursów, rat, wpłat, banków lub drugiej waluty. Odebrany dialog waluty z 6D jest zachowany poza świadomie wybranym U02 |
| **9** | Manual reconciliation D10 i ruch pozycji są teraz w 7. Autosave, lease/blokada między edytorami, auto-merge, pełne preferencje i kopiowanie całych dokumentów pozostają w 9. D09 nie zmienia ochrony niezapisanych zmian |
| **10** | IssuePlace, kontakty/GLN/EORI/korespondencja stron i kwota akcyzy są świadomie realizowane wcześniej w 7, nie do ponownego zlecenia. Pozostałe podmioty/role, adnotacje/kwalifikacje (bez edytora ExciseRefund, który U01-A pozostawia w 10), notatki/pliki/transport/dokumenty powiązane pozostają w 10 |
| **11** | Wspólna walidacja nie jest generatorem XML/PDF ani pełnym XSD. Mapowanie/export i język PDF pozostają 11; nie doklejać eksportu przy dodaniu kontrolek |
| **12–17** | Bez procesów wystawiania, numeracji wysyłkowej, kolejki/offline, marży, korekt, zaliczek i rozliczeniowych. Nie wystawiać funkcji z samego enumu |

## 9. Ryzyka i zależności przekrojowe

Zachować A1–A6 i PLAN-R01–R05 z etapu 6: autonomia dokumentu, ilość null/1, dokładne +1, pełny Select z null, LinkCreated bez nadpisywania linii, Product.Name zamiast opisu, grupowe snapshoty i niezmienne receptury kopii. Brak Products.Read nie blokuje ręcznej edycji lub zachowanych snapshotów. Nie wolno zastąpić pełnego Draft rekonstrukcją tylko z widocznych pól. Obsługiwane kwoty nadal wymagają Exact/BigInt/ExactDecimal i skal serwera; brak kursu nie zeruje VAT PLN ani wyników handlowych. B2 nie alokuje różnic na pozycje.

| Ryzyko | Ograniczenie wymagane w planie |
|---|---|
| Wspólny TaxEntity i nowa delegacja ujawniają/zmieniają dane innego tenanta | Profil wyłącznie tenantowy, NIP z kontrolowanego źródła; dwa tenanty jednego NIP w testach. U05 bez przypadkowego dziedziczenia Read/EditDraft |
| Pozorny token kontrahenta nie obejmuje adresu, aktywności lub starych writerów | Ochrona i aktualizacja wersji wszystkich ścieżek, spójny odczyt całego źródła i test zmiany każdej części pod koniec zapisu |
| Stary refresh usuwa nieposiadane nowe dane lub niewybrane wersje | Własność pól i maski, jawne null, niezależne metadane grup i testy pełnego round-trip/SQL |
| Starszy PUT lub usunięcie rodzica adresu gubi nowe dane katalogu | Pełne C01–C06 i presence przez wszystkie warstwy, merge z aktualnym agregatem pod ochroną; missing preserve, explicit null/[]/clearFields, atomowa odmowa niejawnej utraty GLN, T7-B4 i niezależny audyt 7B |
| Refaktoryzacja koordynatora narusza historię/replay faktur | U04-A: ograniczona ekstrakcja, adapter zachowujący stare storage/projekcje, testy savepoint, procesu kill i nieznanego COMMIT zarówno przed, jak i po ekstrakcji |
| Niezapisująca walidacja zaczyna zapisywać/proponować źródła, potwierdzać kwalifikacje lub ujawnia katalog bez prawa | Oddzielna ścieżka read-only, kontrola stanu bazy przed/po i bieżących praw, brak domyślania braków. Wynik związany z payloadem/revision |
| Ruch linii zmienia ID, metadane albo traci aktywny input/fokus | Jedna atomowa permutacja tablicy, bariery edytora, dane według GUID, panele według ID, stabilny typ renderera, porównanie finansów według ID/taxCode |
| Podobny odczyt po timeout zostaje opisany jako dowód COMMIT lub rollback | Osobne stany transportu i trwałego wyniku; brak auto-PUT/merge i zachowanie wysłanego oraz nowszego lokalnego stanu |
| Nowe UI akcyzy wywołuje dodatkową daninę albo zmienia finansowe sumy | F09 jest informacją zawartą w cenie, bez drugiego doliczania; U01-A/U02-A: brak drugiego doliczenia, 0 objęte jawną zmianą waluty w jednym istniejącym dialogu. Zachować algorytm |
| Rozrost body/CPU/SQL i blokad | 10 000 linii, wirtualizacja, Worker >200, brak API per klawisz. Obecne 8 000 000 B create/PUT/save-and-approve i 4 000 000 B domyślnie dla sprzedaży bez zmian; mierzyć bajty UTF-8 i pełne operacje. Brak SLA |

### 9.1. Pięć Low i 4B-B

| Pozycja | Obowiązujący status i wpływ |
|---|---|
| S6E-AUD-R02 | **Low, otwarte**, ryzyko zaakceptowane. Dwa odtworzone cykle poprawiono, kontrolowany 409 writera atomowy; wyniki dwóch historycznych operacji i czterech końcowych kontroli/replay dużej próby pozostają nieustalone. Nowe blokady wymagają celowanych prób integracji, ale nie zamykają Low i nie obiecują braku wszystkich deadlocków. Pełne badanie skali osobno |
| S6E-REAUD-R01 | **Low, otwarte**. Pięć niewyjaśnionych opóźnień i dwa timeouty skorelowane ze standby; zmiany UI nie usprawiedliwiają zwiększenia deadline lub zaliczenia retry jako naprawy. Zachować failed/trace i rozdzielenie wyników |
| S6B-AUD-R03 | **Low, otwarte**. 500 zamiast 413 ponad body; nie naprawiać ani nie podnosić limitów przy okazji nowych pól. Kontrolować granice i brak skutków SQL przy odmowie; nowy endpoint ma jawny limit w dotychczasowej klasie rozmiarów |
| OPT1-AUD-R01 | **Low, otwarte**. Rozpoznawanie kształtu SQL nie jest parserem; przy zmianie EF Core/objętego zapytania obowiązuje dotychczasowy warunek ponownej analizy i negatywnych prób. Nie omijać go w refaktoryzacji infrastruktury |
| 4C-REAUD-R01 | **Low, otwarte**. Lokalny mylący kod historycznego błędnego rabatu przy 503; kwoty/blokady zachowane. Powrót przy wznowieniu 4B-B, bez zmiany kalkulatora przy nowych celach błędów |
| 4B-B | **Deferred**; bez rabatu globalnego, solvera, propozycji lub operacji usuwania historycznego żądania. Nie jest zależnością ukończenia 7 |

Zamknięte REM-O01 / S6D-REAUD-R01, E8-UI-O02 i S6E-AUD-R01 pozostają zamknięte, a ich testy regresyjne pozostają obowiązujące. Nowego niepowodzenia nie wolno automatycznie przypisać do starego Low. Ograniczenia dowodowe 6E i brak zewnętrznej kopii surowych artefaktów pozostają; czysty klon ich nie zawiera.

## 10. Podział prac, ślady w kodzie i wynik analizy

Podział do niezależnego audytu planu: **7.0** dokumentacja 18 decyzji i kontraktów → **7A** profil i delegacja → **7B** pełne U03-B, wersjonowanie, wspólne jądro i osobna idempotencja kontrahentów → **7C** protokół stron/snapshotów → **7D** rozszerzone pola, daty i identyfikacja → **7E** pełne prefill/create/link → **7F** kolejność i szczegóły → **7G** walidacja bieżącego formularza → **7H** uzgadnianie wyniku create/PUT → **7I** integracja/regresja/pomiary → **7J** niezależny audyt/ewentualny reaudyt i odrębna decyzja właściciela. Plan określa rzeczywiste zależności; litery nie wymagają realizacji całkowicie sekwencyjnej. R03 dodaje 7A→7B dla wspólnej zamrożonej reguły kontaktów. O01 rozliczone: 7A odbiera profil/provider/prawa, pełna ochrona zapisu Seller i dowód U06 dopiero 7C/7I, bez przejściowego bypassu. GUS-01 A z UX jest zaakceptowane; R02 ma kompletny kontrakt do reaudytu, bez zmiany wcześniejszych D/U lub grafu pakietów.

Podstawy statyczne pozwalające odtworzyć wnioski:

| Źródło | Sprawdzony zakres |
|---|---|
| [SalesInvoiceForm](../xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx), [formState](../xKsef.Web/src/features/salesInvoices/formState.ts), [types](../xKsef.Web/src/features/salesInvoices/types.ts), [LineDetails](../xKsef.Web/src/features/salesInvoices/LineDetails.tsx), [LineActions](../xKsef.Web/src/features/salesInvoices/LineActions.tsx) | Obecne edytory, zapis, gałęzie dat/identyfikacji, refresh, „Inna”, raw/revision i stabilne akcje |
| [SalesInvoiceContracts](../xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs), [mapper](../xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs), [SalesInvoiceTypes](../XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs), [konfiguracja EF](../xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceConfiguration.cs) | F01–F12, mapowania i miejsca persystencji |
| [Fa3Validator](../XKsef.Domain/SalesInvoices/SalesInvoiceFa3Validator.cs), [IssuanceValidator](../xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs), [PaymentValidator](../XKsef.Domain/SalesInvoices/SalesInvoicePaymentValidator.cs), [lokalne mapowanie](analysis/FA3_ELEMENT_MAPPING.md), [zamrożony schemat](analysis/fa3-sources/schemat.xsd) | Rzeczywiste limity, różnica kwoty/kwalifikacji akcyzy i warstw walidacji; bez weryfikacji zewnętrznej aktualności |
| [ContractorDto](../xKsef.Contracts/Contractors/ContractorDto.cs), [ContractorService](../xKesf.Application/Contractors/ContractorService.cs), [ContractorRepository](../xKsef.Infrastructure/Persistance/Repositories/ContractorRepository.cs), [ContractorDialog](../xKsef.Web/src/features/contractors/ContractorDialog.tsx) | Brak pól/wersji/idempotencji, limity 500/100 i adres, własna transakcja, brak prefill |
| [Executor](../xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs), [OperationConfiguration](../xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs), [ProductRepository](../xKsef.Infrastructure/Products/ProductRepository.cs), [TenantAuthorizationTransactions](../xKsef.Infrastructure/Persistance/TenantAuthorizationTransactions.cs), [SourceLocks](../xKsef.Infrastructure/Persistance/SalesInvoiceSourceLocks.cs) | Rzeczywiste możliwości reuse, FK/CHECK i kontrola transakcji/zasobów |
| [PermissionPolicy](../xKesf.Application/Tenants/TenantPermissionPolicy.cs), [TenantService](../xKsef.Infrastructure/Tenants/TenantService.cs), [Service](../xKesf.Application/SalesInvoices/SalesInvoiceService.cs), [ReadService](../xKesf.Application/SalesInvoices/SalesInvoiceReadService.cs), [SalesApiClient](../xKsef.Web/src/features/salesInvoices/SalesApiClient.ts) | Związanie praw z Read, współdzielone TaxEntity, źródłowość sprzedawcy, walidacja zapisanej faktury, istniejące statusy operacji |
| [SalesInvoiceIssuanceValidatorTests](../xKsef.Tests/Application/SalesInvoiceIssuanceValidatorTests.cs), [SalesInvoiceFa3Tests domeny](../xKsef.Tests/Domain/SalesInvoiceFa3Tests.cs), [OperationAuditTests](../xKsef.Tests/Integration/SalesInvoiceOperationAuditTests.cs) | Konkretne asercje GLN=`ABC`, round-trip/detach kolekcji, trwała odmowa/inny payload, kill procesu i nieznany COMMIT; testów teraz nie wykonywano |

Zmiany względem poprzednich analiz: D01–D10 są już rozstrzygnięte; szersze pola nie są „opcją później”, D07/D08/D10 są obowiązkowe, D04 ma trwałą idempotencję, a D06 waliduje niezapisany payload na żądanie. Rozdzielono własność nowych pól i akcyzę, wykazano ograniczenia reuse rejestru faktur i polityki uprawnień. K7-01–K7-12 zachowano w planie wraz z nowymi kryteriami rozszerzeń.

**Wynik domknięcia GUS-01: 18/18 decyzji zaakceptowanych; R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu.** Bez formalnego zamknięcia ustaleń, akceptacji planu lub 7.0. Zaktualizowano tylko A/P/C i istniejący raport poprawek; audyt i historia bez zmian. Bez kodu/testów/migracji/bazy/buildów/regresji/commita/push/stagingu, baseline 6507/6507 bez zmian. Oczekiwanie na właściciela.
