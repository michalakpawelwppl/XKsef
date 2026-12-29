# Etap 7.0 — rejestr decyzji i kontrakty do niezależnego audytu planu

Data: **2026-12-29**. Kod referencyjny: **`60bc44f125b059121e09c78606b840e013ef1853`**, master. Formalny baseline: **6507/6507**, bez zmian.

**Status po decyzji GUS-01: wszystkie 18 decyzji D01–D10/U01–U07/GUS-01 zaakceptowane; R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu. Plan niezaakceptowany, 7.0 formalnie niezamknięte.** Nie zamyka się formalnie ustaleń ani nie rozpoczyna 7A/implementacji. [Raport poprawek](Stage7PlanRemediation20261229.md) rozlicza zmiany względem [niezmienionego audytu](Stage7IndependentPlanAudit20261229.md). Nowe DTO/trasy/kody pozostają projektem technicznym do przeglądu.

Powiązane aktualne dokumenty: [analiza](Stage7SalesInvoiceFormAnalysisUpdated.md) i [szczegółowy plan 7.0–7J](Stage7SalesInvoiceFormImplementationPlan.md). Historyczne [pierwsza analiza](Stage7SalesInvoiceFormAnalysis.md), [przegląd](Stage7SalesInvoiceFormAnalysisReview20261228.md), raporty audytowe i odbiory etapów 1–6 pozostają bez zmian. Niniejszy dokument utrwala decyzje z bieżącego zlecenia; nie zastępuje formalnej akceptacji całego planu lub rezultatów przyszłego wykonania.

## 1. Pełny rejestr 18/18 zaakceptowanych decyzji

| ID / wybór właściciela | Obowiązujący kontrakt |
|---|---|
| **S7-D01 — A+A1+L1** | Wersjonowany profil sprzedawcy **per tenant**, osobna sekcja ustawień. NIP z TaxEntity, tylko odczyt. Nazwa, adres i właściwe pozostałe dane z profilu. Osobne granularne delegowalne prawo: Admin domyślnie tak, User nie, grant/deny przez administratora; EditDraft nie uprawnia do zmiany profilu. Brak ręcznej edycji sprzedawcy na fakturze. Stare snapshoty zachowane, bez aktualizacji GET/zwykłym zapisem, backfill i fikcyjnego pochodzenia. Refresh tylko jawnie w edytowalnym Draft. Brak profilu dopuszcza niekompletny Draft i jest sygnalizowany przy gotowości. Izolacja tenantów wspólnego TaxEntity |
| **S7-D02 — C** | Podstawowe dane stron, daty sprzedaży, identyfikatory, status i nienadany numer, walidacja, poprawka „Inna”=8; ponadto IssuePlace, Contacts, GLN, EORI, korespondencja i dane akcyzowe z granicą U01. Nie obejmuje wszystkich pozostałych DTO |
| **S7-D03 — B** | Aktualne źródło na żądanie, porównanie dokument–źródło, wybór spójnych grup i domyślnie nic zaznaczonego. Wersja/aktualność i backendowa weryfikacja intencji. Niewybrane pola, lokalne zmiany i pola nieposiadane przez źródło zachowane; usunięcia widoczne. Brak auto-refresh/rebase. Cancel bez mutacji. Zmiana tenanta/źródła/rewizji unieważnia propozycję. Bez transakcji przez czas dialogu i bez uniwersalnego silnika snapshotów. Uwzględnić wszystkie dodatkowe pola |
| **S7-D04 — B** | Wpisany nabywca może zostać zapisany przez istniejący formularz kontrahenta z jednoznacznym prefill i korektą. Bez zgadywania akronimu/adresu i obcinania wartości. Osobny zapis kartoteki i faktury. Trwała idempotencja, bezpieczny retry tej samej operacji po utracie odpowiedzi i brak duplikatu tej operacji. Po potwierdzonym sukcesie opcjonalny link przy aktualnym kontekście, bez podmiany Party. Późniejszy refresh D03. Niepowodzenie faktury nie cofa kontrahenta. Aktualne prawa, tenant i współbieżność także przy replay |
| **S7-D05 — A** | Jawna zmiana trybu dat atomowo usuwa wartości nieaktywnej gałęzi. Potwierdzenie tylko rzeczywistej utraty niepustych danych, z zakresem usunięć; cancel zachowuje stan, bez utraty brak potwierdzenia. SameAsIssueDate synchronizuje z datą wystawienia. Sześć trybów, wszystkie 36 przejść, częściowy Draft dopuszczony. GET nie sprząta historii |
| **S7-D06 — B** | Walidacja bieżącego payloadu nowego/niezapisanego Draft wspólnymi regułami backendu, bez zapisu/statusu/wersji/numeracji. Lokalny feedback, backend na żądanie „Sprawdź fakturę”, bez API per klawisz. Wynik powiązany z rewizją, stare unieważniane. Techniczne błędy, dopuszczalne braki Draft i wymagania późniejszych etapów rozróżnione; cele pól/pozycji/sekcji. Bez osłabiania reguł, porad/kwalifikacji podatkowych, approve i wystawiania |
| **S7-D07 — B** | Katalog: zero dostępnych identyfikatorów → None, jeden → automatyczny wybór, dwa lub więcej → świadomy wybór. Ręczna zmiana kind/number/country na fakturze, Other country, usuwanie nieaktywnych wartości z czytelnym skutkiem. Bez kraju z adresu i doboru VAT. Wybór w snapshocie i D03, wszystkie 16 przejść czterech rodzajów |
| **S7-D08 — B** | Góra/dół i klawiatura z fokusem, tylko edytowalny Draft, stałe GUID, zmiana Ordinal, dane/snapshoty/produkty/panele/finanse zachowane, trwały save/reopen. Bez Drag & Drop |
| **S7-D09 — A** | Oba istniejące sposoby zamykania szczegółów i wiele otwartych paneli pozostają. Potwierdzenie w nowej dokumentacji, bez otwierania odbioru 4C i zbędnej zmiany implementacji |
| **S7-D10 — B** | Odrębne konflikty wersji dokumentu, źródła i OperationId; trwa/trwale odrzucona/zakończona/nieznany wynik rozróżnione. Lokalne dane i frozen create zachowane, retry tego samego OperationId z identycznym payloadem, interfejs ustalenia wyniku create. Niepewny PUT: osobny GET/diff, bez auto-PUT/merge/nadpisania. Równość danych nie dowodzi konkretnego COMMIT, brak odpowiedzi nie dowodzi rollbacku. Autosave/lease/blokada między edytorami pozostają 9 |
| **U01 — A** | Opcjonalne Line.ExciseAmount w szczegółach, exact/null/zero, kwota zawarta w cenie bez drugiego doliczenia do netto/VAT/brutto. Bez kalkulatora akcyzy. ExciseRefund zachowane, edytor w 10 |
| **U02 — A** | ExciseAmount w walucie faktury. Jawna zmiana waluty czyści **wszystkie nie-null**, również 0. Informacja i wskazanie dotkniętych pozycji w **istniejącym** dialogu waluty, bez osobnego dialogu akcyzy. Cancel zachowuje cały stan. Bez konwersji; GET/zwykły zapis nic nie czyszczą |
| **U03 — B** | Obowiązkowo rozszerzyć katalog o opcjonalne: kraj Other, GLN siedziby, adres korespondencyjny z GLN, do trzech uporządkowanych par email/phone, EORI. Pełna domena/SQL/DTO/API/UI/walidacja/mapowanie/select/refresh/prefill/create/link. Stare pola/funkcje zachowane. Starszy PUT pomijający nowe pola ich nie usuwa; rozróżnić missing/null/jawne wyczyszczenie. Cały agregat wersjonowany. Bez kraju identyfikatora z adresu i bez synchronizacji kartoteka↔faktura |
| **U04 — A** | Ograniczone wspólne jądro koordynacji faktur i kontrahentów. Istniejący rejestr faktur, klucze, kontrakty, historyczne wyniki i hashe v1–v4 zachowane. Kontrahenci: osobny typowany rejestr PK `(TenantId,OperationId)`. Aktualne prawa, trwała idempotencja, savepoint/replay/niepewny COMMIT. Bez uniwersalnego silnika komend i przebudowy produktów tylko dla ujednolicenia. Szczególnie dokładny niezależny audyt 7B i regresja fakturowa |
| **U05 — A+A** | SellerProfile.Manage niezależne od SalesInvoices.Read; odczyt przez właściwe Manage lub Read. Domyślności/delegowanie z D01. Status/replay create kontrahenta wyłącznie inicjator z aktualnym dostępem/prawami. Inni mogą korzystać z kontrahenta według istniejących zasad, bez dostępu do cudzej operacji. Bez Contractors.Write i zmiany polityki operacji faktur |
| **U06 — A** | Nowe przyjęcie/refresh źródła wymaga jawnego aktualnego protokołu. Stare GET/snapshoty/replay zachowane, zwykły zapis istniejącego Draft z niezmienionym sprzedawcą dopuszczony. Zakaz ręcznej podmiany nowych danych sprzedawcy bez protokołu i fikcyjnego pochodzenia. Brak profilu dopuszcza częściowy Draft; dla kompletnego historycznego snapshotu to nieblokująca informacja, gotowość według danych/pozostałych reguł, bez wymogu rebind. Kontrolowany rollout, zgodne formaty/migracje, brak writerów omijających ochronę |
| **U07 — A** | Wybór innego kontrahenta całkowicie zastępuje nabywcę nowym snapshotem; bez kontaktów/adresów/EORI/innych danych poprzedniej strony. Przy rzeczywistej utracie niepustych wartości zakres i potwierdzenie; cancel zachowuje całość. Ten sam linkowany kontrahent → D03. LinkCreated nie zmienia danych, detach zachowuje wszystkie. Bez automatycznego potwierdzenia kwalifikacji podatkowych |
| **GUS-01 — A + UX** | Pusty Buyer: uzupełnienie bez dodatkowego celu. Zgodny NIP: domyślnie aktualizacja, zachowane poza-GUS dane/link. Inny NIP: wyłącznie pełne zastąpienie, usunięcie starego linku i niewnoszonych danych. Niejednoznaczność: jawny cel, bez aktualizacji przy sprzecznych identyfikatorach. Realna utrata niepustych wartości: diff/potwierdzenie; cancel wszystko zachowuje. Missing GUS nie jest clear w Update, brak auto-create/PUT katalogu, kwalifikowania VAT i fikcyjnej wersji; snapshot autonomiczny, D03/D04/D07/U03-B/U07 zachowane |

W rejestrze nie ma otwartych wariantów D/U/GUS-01. Pozostałe kroki to niezależny przegląd projektu technicznego, ewentualne korekty dokumentacji i odrębna decyzja o planie/7.0 oraz zleceniu implementacji.

## 2. Stan rzeczywistego kodu i konsekwencje

| Zweryfikowany punkt w referencji | Konieczny rezultat przyszłej zmiany |
|---|---|
| TaxEntity ma Id/Nip/Name; TenantService ponownie używa tego samego podmiotu dla NIP | Osobny profil tenanta, bez edycji wspólnej nazwy/adresu TaxEntity przez administratora pojedynczego tenanta |
| ContractorDto/Request/Commands/FormModel nie mają pól U03-B; AddressType obsługuje tylko RegisteredOffice | Addytywne pola i jawne mapowania; korespondencja jako odrębny typowany obiekt, bez zmiany znaczenia starego Addresses i dodawania kolejnych ról adresu przy okazji |
| ContractorService.Update tworzy dane z command od nowa; repozytorium przepisuje scalars i usuwa brakujące adresy | Merge według obecności nowych pól **wewnątrz chronionej transakcji**, nie z nieaktualnego DTO odczytanego przed blokadą |
| Repozytorium kontrahenta samo otwiera BeginTransaction; korzeń nie ma RowVersion | Rozdzielić właściciela transakcji od stagingu, wprowadzić wersję całego agregatu i ochronę wszystkich writerów/odczytów źródła |
| Executor faktur i SQL CHECK/FK wymagają InvoiceId/wyniku faktury; produkt ma własny fingerprint | Małe współdzielone jądro z typowanymi adapterami; nie podstawiać ContractorId jako InvoiceId i nie przebudowywać produktu |
| Polityka większość praw biznesowych uzależnia od Read | Jawna niezależna gałąź SellerProfile.Manage; brak implikacji EditDraft. Tylko status/replay kontrahenta otrzymuje ograniczenie do inicjatora |
| Party/IssuePlace/ExciseAmount już są w DTO/mapowaniu/persystencji/snapshotach; UI nie ma wszystkich edytorów | Nowy profil i katalog potrzebują nowej persystencji, ale nie dublować istniejących pól faktury. ExciseRefund nie otrzymuje edytora |
| Refresh stron używa listy z otwarcia i zastępuje cały Party; validation po ID sprawdza ostatni zapis | Typowane Select/Refresh/LinkCreated i read-only validation bieżącego payloadu; oba przepływy bez automatycznego zapisu |

Podstawy kodowe i konkretne asercje wskazuje analiza (§3 i §10); wykaz nie jest nowym wynikiem testów. Nie wykryto sprzeczności wymagającej ponownego wyboru przyjętych D/U.

## 3. Zamknięty model pól

### 3.1. Profil sprzedawcy i faktura

| Pole | Kontrakt |
|---|---|
| Profile.Name | Opcjonalne technicznie do 512; brak nazwy jest brakiem gotowości. Profil może być niekompletny. TaxEntity.Name może być propozycją w ustawieniach, nie automatyczną nową nazwą źródłową na fakturze |
| Seller.Identifier | NIP odczytany przez tenantowe powiązanie TaxEntity; nie zapisuje się go dowolnym inputem profilu lub faktury. Istniejący historyczny NIP pozostaje w starym snapshocie |
| Profile.Address / CorrespondenceAddress | Oddzielne optional InvoiceAddress: CountryCode, Line1 do 512, Line2 do 512, Gln do 13. Kraj strukturalnie dwie wielkie litery, przy gotowości istniejący słownik FA(3). Dla nowego obiektu wymagany poprawny technicznie kraj; pustych obiektów nie tworzy samo otwarcie sekcji |
| Profile.Contacts | 0..3 uporządkowanych par Email?/Phone?, 255/16. Brak właściwości osoby kontaktowej. Puste kontrolki nie dodają same danych; jawne elementy zachowane bez sortowania/deduplikacji |
| Profile.Eori | Optional tekst do 256. Bez zapytań do rejestru i bez użycia jako alternatywy NIP/VAT UE/Other |
| Draft.IssuePlace | Optional 256, pole nagłówka faktury, bez domyślania z adresu i bez katalogu miejscowości |
| Line.ExciseAmount | Optional ExactDecimal, 2 miejsca, `0..9999999999999999.99`, waluta faktury; null i 0 różne. Nie zmienia finansowych sum, nie jest ceną jednostkową ani domyślną produktu |
| Fa3.Qualifications.ExciseRefund | Tylko zachowanie istniejącej wartości/pochodzenia; edytor 10. Żadnego automatycznego No/Yes z kwoty akcyzy |
| Details.PaymentMethod | „Inna” = 8 + opis do 256 zgodnie z obecnym walidatorem; pozostałe pola płatności zachowane |

GLN pozostaje **tekstem do 13**, bez nowego wymogu 13 cyfr/checksum. Istniejący test dopuszcza ABC. E-mail: wspólna gotowość/feedback według zamrożonego typu (min. 3, max. 255, niepuste części wokół @), bez DNS i bez zmiany możliwości przechowania technicznie dopuszczalnego Draft samym tym formatem. To nie jest pełna walidacja XSD ani ocena podatkowa.

Brak profilu w nowym formularzu oznacza kontrolowany niekompletny Seller z NIP i brakami danych profilu; nie można przyjąć ręcznie podanego adresu jako rzekomo źródłowego. Nowy profil później utworzony nie wypełnia takiego Draft bez jawnego refresh. Istniejące kompletne snapshoty bez profilu są zachowane i otrzymują nieblokującą informację źródłową zgodnie z U06.

### 3.2. Kartoteka kontrahentów — U03-B

| Pole kontraktu | Typ / limit / umiejscowienie |
|---|---|
| `otherTaxCountryCode` | Optional kod kraju Other, dwie wielkie litery, odrębny od RegisteredOffice.CountryCode. Nie tworzy dostępnej alternatywy D07 bez numeru Other; nie jest krajem VAT UE |
| `addresses[RegisteredOffice].gln` | Optional tekst do 13, należący do siedziby. Pozostały istniejący strukturalny adres i jego ograniczenia pozostają |
| `correspondenceAddress` | Optional odrębny InvoiceAddress: countryCode/line1/line2/gln, limity 2/512/512/13. Format swobodnych linii zgodny z fakturą, bez wymuszania odwracania linii na street/building/city |
| `contacts` | Optional na wejściu, semantycznie lista 0..3 uporządkowanych par email/phone, 255/16, bez null elementu. Brak sortowania, wycinania i deduplikacji |
| `eori` | Optional tekst do 256; bez automatycznego wyboru jako TaxIdentity |

To cały przyrost biznesowych pól katalogu. Zachować FullName 500, wymagany ShortName 100, Nip/Regon/Krs/EuVatNumber/OtherTaxNumber, IsEuVatRegistered, IsActive, CreatedAt i RegisteredOffice (street 200, building/apartment/postal po 20, city 200, country 2) oraz obecne funkcje GUS. Profil sprzedawcy nie jest rekordem kontrahenta. Techniczne Version/RowVersion/presence/idempotency metadata nie dodają nowej funkcji biznesowej.

## 4. Kontrakt starszego PUT: missing, null i świadome wyczyszczenie

Przyszły transport nowych pól musi zachować **obecność właściwości** aż do Application/chronionego merge; samo `string?` lub domyślne `contacts=[]` nie wystarcza. Stare pola zachowują ich dotychczasowe wymagania; reguły poniżej dotyczą nowych pól i ich rodziców. Parse przed mutacją, merge z aktualnym agregatem po uzyskaniu ochrony i sprawdzeniu wersji (dla requestu z wersją), walidacja wyniku, jedno atomowe DML+root update.

| Wejście do aktualizacji | Efekt |
|---|---|
| Nowa właściwość pominięta | Zachowaj jej zapisaną wartość; nie zastępuj null/defaultem i nie odtwarzaj ze starego odczytu klienta |
| Nowy nullable scalar jawnie null | Jawne wyczyszczenie tego pola. Ewentualna normalizacja pustki dotyczy tylko pól z osobno opisanym takim kontraktem, bez obcinania niepustej wartości; **nie obejmuje automatycznego przepisywania Email** (§6.3). Jawny pusty e-mail zachowuje znaczenie odrębne od null, a nowy input źródła jest walidowany zamiast cicho poprawiany |
| `contacts` pominięte | Zachowaj pełną listę i kolejność |
| `contacts: []` lub `contacts: null` | Jawne wyczyszczenie kolekcji, kanoniczny wynik `[]`. Null jest rozpoznanym żądaniem usunięcia, nie brakiem właściwości |
| `contacts: [{...}, ...]` | Jawna zamiana całej uporządkowanej kolekcji; element jest parą email/phone z nullable składowymi. Bez niejawnego merge po indeksie i bez usuwania innych powtórzeń. Niepoprawny typ, >3 lub null element → 400 bez skutków |
| `correspondenceAddress` pominięte / jawnie null | Odpowiednio zachowanie całego obiektu / świadome usunięcie całości wraz z GLN |
| `correspondenceAddress` jako obiekt | Obecność jego poszczególnych nowych liści jest zachowana: pominięty gln/line2 pozostaje, jawne null czyści. Dla pierwszego utworzenia brak wymaganego technicznie kraju daje 400; nie wymyślać kraju |
| RegisteredOffice w starej tablicy Addresses bez nowej właściwości gln | Zachowaj GLN siedziby przy merge adresu według jego roli. Nie zerować go przez utworzenie nowego AddressesData bez pola |
| Usunięcie RegisteredOffice, gdy ma GLN, bez deklaracji obejmującej nowe dane | Odmowa całego zapisu `409/ExtendedDataWouldBeLost`, zachowanie starego agregatu i wersji. Brak nowego pola nie może usunąć go pośrednio przez rodzica |
| Świadome usunięcie siedziby zawierającej GLN | Nowy request zawiera `addresses:[]` i jawny znacznik `clearFields:["registeredOffice"]`; znacznik obejmuje adres i jego GLN. Jest to zamknięta metadana protokołu, nie uniwersalny JSON Patch. Stary klient jej nie emituje. Nieznana ścieżka lub sprzeczne żądanie zachowania tego samego rodzica → 400. Przy braku GLN dotychczasowa jawna operacja usunięcia pustej siedziby pozostaje dostępna |

Ta ochrona usunięcia rodzica wynika z zaakceptowanego zachowania nowych danych przez legacy PUT. Nie dodaje kolejnej decyzji właścicielskiej ani automatycznego czyszczenia. Nowy UI wskazuje utratę i emituje jej jawny zakres; bez znaczników możliwe jest także wyczyszczenie gln:null w zachowywanym adresie.

Create przy braku nowych opcjonalnych danych zapisuje null/[]; nie zachowuje nieistniejącej historii. Pełny GET nowego serwera zwraca kanoniczne dodatkowe pola i wersję. Parsowanie musi obsłużyć również starszy GET bez nowych właściwości jako brak danych, nie jako dowód pochodzenia. Nowy klient nie może wysłać tak zdekodowanych defaultów jako wyczyszczenia przy legacy edycji bez rzeczywistej intencji użytkownika. Nie uruchamia się nowego klienta przeciw staremu writerowi ignorującemu te pola.

## 5. Własność pól i grupy refresh

| Grupa | Źródło sprzedawcy | Źródło nabywcy po U03-B |
|---|---|---|
| Name | Profile.Name | Contractor.FullName |
| TaxIdentity | NIP z tenantowego TaxEntity, tylko odczyt i sprawdzenie tożsamości; brak checkboxa zmiany podatnika | Jawnie wybrany zestaw Nip albo EuVat(country+number), Other(country+number), albo None przy braku numerów. Nie obejmuje REGON/KRS/EORI ani statusu rejestracji |
| MainAddress | Pełny Address z GLN | Mapowanie istniejącego strukturalnego RegisteredOffice do country/line1/line2 **oraz jego GLN** |
| CorrespondenceAddress | Pełny opcjonalny adres korespondencyjny z GLN | Pełny nowy opcjonalny correspondenceAddress z GLN |
| Contacts | Cała uporządkowana lista | Cała nowa uporządkowana lista |
| Eori | Profile.Eori | Nowy Contractor.Eori |

Nabywca ma sześć wybieralnych grup, sprzedawca pięć zmiennych grup plus nieedytowalną kontrolę NIP. Zbadać wszystkie 64/32 maski, w tym pustą: UI nie pozwala zastosować pustej maski, backend odmawia `400/NoGroupsSelected` bez mutacji. Nie dotyczy to odrębnego LinkCreated, który nie aktualizuje pól.

Oba źródła posiadają wszystkie pola rozszerzonych adresów/kontaktów/EORI w tabeli. Pozostałe pola faktury (CustomerNumber, BuyerLinkKey, statusy podatkowe, PlPrefix, inne kwalifikacje) nie stają się własnością katalogu. **Refresh zachowuje niewybrane i nieposiadane pola**, nawet jeśli mają nowsze lokalne zmiany; wybrana grupa pokazuje jawnie nadpisanie lokalnych wartości i źródłowe null/[] jako usunięcie. Brak właściwości w niekompletnej odpowiedzi API to błąd kontraktu lub jawna informacja o nieposiadaniu, nie propozycja null.

Bazowe wartości i wersje utrzymuje się per grupa. Stare utrwalone grupy mogą mieć różne wersje i nie są odświeżane zwykłym PUT. Efektywne nowe intencje jeszcze niezapisanej faktury muszą przejść kontrolę aktualności przy zapisie; nieaktualna wcześniejsza intencja powoduje atomową odmowę, zachowanie wszystkich lokalnych danych i jawne ponowne rozstrzygnięcie. Nie nadaje się klientowym snapshotom lub checkedAt mocy dowodu serwera.

### 5.1. Select, Refresh, LinkCreated i detach

| Intencja | Kontrakt |
|---|---|
| Select innego kontrahenta | Świeży kontrolowany odczyt i wybór 0/1/wiele identyfikatorów. Całkowity nowy Party ze źródła i neutralnymi nieustalonymi wartościami pozostałych pól. Nie przenosi żadnych kontaktów, adresów, EORI lub innych danych poprzedniej strony. Lista rzeczywiście traconych niepustych danych, potwierdzenie przed zmianą, cancel bez mutacji. Potwierdzenie nie jest kwalifikacją podatkową |
| Select tego samego SourceContractorId | Otwiera Refresh D03 z pustą maską; nie resetuje lokalnych danych, także ręcznie zmienionego identyfikatora |
| Refresh | Aktualne źródło, diff, maska, kontrola wersji i intencji backendu, lokalne atomowe apply. Nie zmienia źródła. Anulowanie/zmiana rewizji/tenanta/źródła unieważnia propozycję i zachowuje dane. Dialog bez otwartej transakcji |
| LinkCreated | Po potwierdzonym create kontrahenta: weryfikacja tenantowego wyniku operacji, inicjatora/uprawnień, kontekstu dokumentu i lokalnej rewizji. Wiąże ID bez podmiany jakiegokolwiek pola Party; nie przypisuje źródłowego baseline wartościom, których nie pobrano. Odmienny prefill dialogu nie wraca na fakturę. Późniejszy refresh tylko jawnie |
| Detach | Usuwa wyłącznie powiązanie i właściwą intencję linku, zachowuje dane nabywcy; nie zmienia kartoteki |

Nowa propozycja niesie typ operacji, tenant/aktora z kontekstu serwera, rolę, documentKey/InvoiceId, wersję bazową dokumentu, clientRevision, ID/wersję źródła, maskę, wybraną alternatywę i kontrolowany baseline. Payload zapisu zawiera typowane efektywne intencje; server odczytuje i sprawdza źródło pod ochroną, rekonstruuje pochodzenie. Lokalne edycje nabywcy są odrębne od source baseline i pozostają dozwolone. Dla sprzedawcy zmiana danych wymaga protokołu; zwykły zapis nie odświeża go do bieżącego profilu.

### 5.2. Prefill/create/link po rozszerzeniu katalogu

Mapować nazwę, wybrany numer z właściwym krajem, EORI, listę kontaktów nabywcy, GLN i odrębną korespondencję do odpowiadających pól katalogu. Kontakty sprzedawcy nigdy nie trafiają do tworzonego kontrahenta. Korespondencja w tym samym formacie linii jest mapowalna bez parsowania. **Adres siedziby nadal jest strukturalny**: swobodne line1/line2 faktury to pomoc widoczna w dialogu, nie automatyczny podział na street/building/postal/city. GLN i kod kraju siedziby można przenieść jednoznacznie, bez zgadywania reszty.

Nie obcinać nazwy 512 do 500 i nie wymyślać ShortName. Użytkownik uzupełnia wymagane istniejące pola oraz potwierdza rzeczywiste pola kartoteki, w tym IsEuVatRegistered; numer VAT UE nie jest automatycznym dowodem rejestracji. Nie przenosić automatycznie pozostałych kwalifikacji. Snapshot na fakturze nie jest ograniczony krótszym limitem nazwy katalogu i po sukcesie nadal zachowuje pierwotne dane aż do jawnego refresh.

### 5.3. R02 — zamknięty wykaz wejść zmiany nabywcy

Inwentaryzacja obejmuje rzeczywiste SalesInvoiceForm.selectContractor, createdContractor, callback GusResultsDialog, ręczne patch pól, przycisk refresh i buyer.detachBuyer, load/newDraft/saved reducera, backendowe PrepareParty (ID-only), istniejący dialog katalogu wraz z jego własnym GUS oraz projektowane D03/D04/D07/D10. Samo naprawienie selectContractor nie zabezpiecza pozostałych wejść. Każda nowa późniejsza trasa musi zostać dopisana do tej macierzy przed dopuszczeniem jej implementacji.

**Wspólne reguły utraty:** przed grupową zmianą obliczyć propozycję i różnicę całego dotychczasowego Buyer oraz bieżącego linku/provenance/pending intents. Utrata oznacza zmianę lub usunięcie **niepustej** wartości, nie samo istnienie obiektu. Puste to null, pusty tekst/lista oraz neutralne Unknown bez pochodzenia/potwierdzenia; sam domyślny kind przy braku numeru nie jest utraconą tożsamością. Zero, jawne false, tekst z zerami oraz Unknown z zachowanym audytem nie mogą być zgubione przez JavaScript truthiness. Takie same wartości nie są utratą. Dialog wskazuje trasę/cel operacji, starego i nowego nabywcę (ID i rodzaj/numer, jeśli znane), ścieżki i wartości przed→po, osobno dane usuwane, zastępowane oraz link/metadane, których ważność wygasa. Obejmuje także niewidoczne BuyerLinkKey/CustomerNumber/statusy/PlPrefix, oba GLN, kontakty/ich kolejność i pełne adresy. Nie ukrywać utraty pod komunikatem "zaktualizowano z rejestru". Brak realnej utraty → bez zbędnego potwierdzenia, ale kontekst zawsze sprawdzany.

Porównanie i zgoda dotyczą documentKey/InvoiceVersion/clientRevision/tenanta/sesji i wskazanej propozycji. Sprawdzić po pobraniu, przed otwarciem dialogu i tuż przed atomowym apply po editorBarrier. Zmiana kontekstu lub rewizji unieważnia propozycję/zgodę, bez automatycznego rebase. Cancel, zamknięcie dialogu, odmowa i błąd transportu zachowują cały Draft, Buyer, raw/invalid/dirty, link, baseline i wcześniejsze intencje. Odrzucenie propozycji może zamknąć sam widok propozycji, nie czyści danych dokumentu. Bez otwartej transakcji przez czas dialogu.

**Kwalifikacje:** katalog i GUS nie są właścicielami TaxpayerStatus, PlPrefix/ich audytu ani globalnych Fa3.Qualifications; IsEuVatRegistered nie jest automatycznym potwierdzeniem. Pełny Select **innego** kontrahenta tworzy nowy Buyer z neutralnymi nieustalonymi wartościami pozostałych pól (także dawnych kwalifikacji tej strony) zgodnie z U07; ich utratę pokazuje dialog. Refresh, miejscowa edycja, LinkCreated i detach nie potwierdzają ani nie czyszczą automatycznie pozostałych kwalifikacji. Globalne kwalifikacje dokumentu nie są częścią Buyer i pozostają bez zmian; aplikacja nie ocenia ich podatkowej adekwatności do nowego podmiotu.

| ID / rzeczywista lub planowana trasa | Tożsamość / charakter zmiany | Własność źródła i dane lokalne | Utrata / potwierdzenie | Link i metadane po zaakceptowaniu |
|---|---|---|---|---|
| R02-P01: lookup innego ContractorId, także z jednorazowego Buyer | Nowy wybór strony; pełne zastąpienie U07 nawet przy takim samym numerze lub nazwie dwóch rekordów katalogu | Pełne sześć grup U03-B z nowego źródła; pozostałe pola nowego Buyer neutralne, bez dziedziczenia danych poprzedniej strony | Cały dotychczasowy Buyer kontra pełna propozycja; potwierdzić realną utratę. Pusty Buyer bez zbędnej zgody | Nowy link i kontrolowany source baseline; stare intencje/grupy źródła unieważnione w ramach tej jednej zmiany. Reszta faktury bez zmian |
| R02-P02: lookup tego samego SourceContractorId, również po ręcznej zmianie nazwy/NIP | Nie jest nowym wyborem; otwiera D03 | Nic jeszcze nie aktualizuje. Dopiero maska D03 wybiera grupy | Otwarcie nie zmienia danych i nie wymaga zgody utraty; później P03 | Dotychczasowy link/baseline/intencje zachowane do skutecznego apply |
| R02-P03: jawny Refresh D03 | Aktualizacja wskazanych grup tej samej strony; wybrana TaxIdentity może zmienić numer/rodzaj | Tylko wybrane posiadane grupy; niewybrane i pozostałe lokalne liście zachowane, source null/[] jawnie widoczne | Diff wszystkich zmienianych wartości, pusta maska bez apply. Potwierdzenie zastosowania z widoczną utratą należy do tego samego dialogu D03, bez drugiego dialogu | Link bez zmian, baseline/wersje wyłącznie zaakceptowanych grup; pozostałe wersje/historyczne pochodzenie pozostają |
| R02-P04: istniejące "Dodaj i wstaw" → createdContractor → odczyt nowego rekordu | Po sukcesie utworzenia osobny Select nowego ContractorId, pełne zastąpienie jak P01 | Po odczycie pełne sześć grup katalogu; nie używać okrojonego partyFromContractor ani callbacku LinkCreated | P01 także gdy dialog create jest już zamknięty. Cancel/stale przy wstawianiu zachowuje fakturę; utworzony kontrahent pozostaje, bez rollback create | Nowy link wyłącznie po świadomym skutecznym Select. Sam sukces katalogu lub późny response nie zmienia linku |
| R02-P05: pobranie/lista wyników GUS bez zastosowania | Brak zmiany tożsamości lub danych | Wynik jest zewnętrzną propozycją, nie wersjonowanym kontrahentem | Bez zmiany faktury; cancel/search error zachowuje wszystko. Samo pobranie nie jest zgodą na utratę | Brak zmiany linku/baseline/intencji |
| R02-P06: zastosowanie wyniku GUS w formularzu faktury | Zaakceptowane GUS-01 A: pusty → Fill, zgodny NIP → domyślnie Update, sprzeczny → tylko Replace, niejednoznaczny → jawny cel | Zamknięte pola/presence i matryce I/K/F/U/N w §5.5; Update zachowuje poza-GUS wartości, Replace buduje nową stronę bez dziedziczenia | Realna utrata lub zastąpienie niepustej wartości wymaga diff/zgody; cancel/close/stale bez mutacji | Update zachowuje link/dawne baseline, Replace odłącza link/Buyer-binding i właściwe intencje. Bez fikcyjnej wersji GUS lub zapisu katalogu |
| R02-P07: GUS wewnątrz ContractorDialog, także z D04 | Tylko jawny prefill roboczego formularza, nie Buyer faktury | Supplied fullName/nip/regon/krs i składniki siedziby; missing/null/blank nie kasuje. Pozostałe core i C01–C06 spoza GUS, w tym GLN, zachowane | Widoczna realna zmiana z potwierdzeniem utraty; brak automatycznego create/PUT. Dawny test clear przy null otrzymuje jawne nowe oczekiwanie preserve w gałęzi aktualizacji | Brak mutacji linku/meta faktury; przyszłe P04 Select i D04-LinkCreated nadal oddzielne. User save katalogu dopiero z prawami/wersją/walidacją |
| R02-P08: ręczna edycja pojedynczego liścia nazwy, numeru, kraju, adresu, kontaktu, EORI | Lokalna zmiana; kind/number/country może zmienić deklarowaną tożsamość, bez Select podmiotu | Tylko wskazany liść. Pozostałe wartości, link i źródłowy baseline pozostają; aktualna wartość lokalna nie staje się baseline źródła | Bez dodatkowego dialogu dla każdego klawisza w bezpośrednio edytowanym polu. Nie wolno przy tej okazji rekonstruować Party/adresu z pominięciem innych pól | Lokalne divergence od kontrolowanego baseline, bez zapisu katalogu lub automatycznego przepięcia do innego rekordu |
| R02-P09: zmiana rodzaju identyfikatora D07 lub alternatywy w D03 | Atomowa zmiana kind/number/country, możliwa zmiana deklarowanej tożsamości | Spójna TaxIdentity; nie kopiować numeru pomiędzy gałęziami, nie wyprowadzać kraju/VAT. Inne grupy lokalne zachowane | 16 przejść, self no-op; utrata nieaktywnych niepustych wartości pokazana/potwierdzana. W ramach D03 ten sam dialog wyboru/diff | Ręcznie: baseline/link zachowane, wartość lokalna odmienna. Źródłowo: tylko jawnie zaakceptowana grupa ma nowy baseline |
| R02-P10: usunięcie obiektu adresu/kontaktu lub wyczyszczenie grupy w nowym UI | Miejscowa destrukcyjna edycja, bez zmiany tożsamości całej strony | Tylko nazwany obiekt/grupa; np. usunięcie adresu obejmuje jego GLN, nie korespondencję | Grupowa utrata niepustych liści wymaga wykazu/zgody; pojedynczy świadomie edytowany liść jak P08. Cancel przywraca również kolejność i indeksy kontaktów | Link i bazowe wartości źródła zachowane jako punkt porównania, brak aktualizacji katalogu |
| R02-P11: odłączenie kontrahenta / zaznaczenie "jednorazowy" | Nie zmienia danych/tożsamości Buyer; tylko związek | Żadne pole biznesowe Party nie jest zastępowane ani czyszczone | Brak potwierdzenia utraty danych, bo wartości nie giną; czynność jasno nazywa odłączenie | Czyści bieżący link/aktywne powiązanie i unieważnia pending katalogowe intencje w sposób jawny Detach; dawna utrwalona historia nieprzepisywana. Odznaczenie "jednorazowy" tylko fokus lookupu, bez domyślnego linku |
| R02-P12: D04 Prefill i edycja dialogu/create kontrahenta | Brak zmiany Buyer; nowy katalogowy agregat jest niezależny | Prefill jest kopią jednoznacznych danych, korekty dotyczą wyłącznie dialogu | Cancel dialogu/odmowa/create success same nie zmieniają faktury. Unknown zachowuje frozen create; nie resetuje Buyer | Bez linku do chwili osobnego potwierdzonego P13; sukces create nie zależy od dalszego istnienia faktury |
| R02-P13: D04 LinkCreated | Wiąże aktualnego Buyer bez zastąpienia danych/tożsamości | Żadnych grup Party nie kopiuje z utworzonego rekordu, także po korektach dialogu | Bez dialogu utraty wartości; wymagana znana operacja i bieżący kontekst, stale odmowa bez mutacji | Ustawia tylko zweryfikowany link, bez fikcyjnego baseline wartości. Ewentualny dalszy refresh tylko P03 |
| R02-P14: backend PrepareParty, ID-only / inny SourceContractorId w POST/PUT | Nowy wybór źródła, a nie ukryte uzupełnienie w tle | Nowe przyjęcie wymaga Select/resolve i pełnego kontrolowanego źródła; nie wywoływać dawnego okrojonego automappera poza protokołem | UI wybór jak P01; surowy request bez protokołu odrzucić zgodnie z U06. Zwykły zapis zachowanego snapshotu nie staje się nowym Select | Zweryfikowany link i typowane intencje albo brak mutacji; nie ufać przesłanym metadanym |
| R02-P15: newDraft, pierwszy GET/load, zwykła odpowiedź save | Inicjalizacja/odtworzenie, bez nowego wyboru źródła | newDraft Buyer=null. GET ładuje pełny zapisany Party ze wszystkimi polami. save nie odtwarza go z katalogu | Nowy load do otwartego dirty formularza wymaga istniejącej ochrony opuszczenia pracy; późny save nie usuwa nowszej lokalnej rewizji | Wczytuje zapisane metadane, saved konsumuje tylko wysłane intencje i zachowuje nowsze lokalne. Brak auto-refresh lub rebind |
| R02-P16: D10 odczyt serwera i jawne przyjęcie po unknown PUT | Odczyt do osobnego bufora nic nie zmienia; przyjęcie zastępuje cały lokalny dokument zapisanym | Źródłem jest zapisany dokument, nie GUS/katalog. Pełne Party i metadane z serwera, bez uzupełniania | Diff wysłany/lokalny/serwer i świadoma zgoda na rzeczywistą utratę lokalnej pracy; cancel wszystko zachowuje. Brak automatycznego retry/merge/Version bump | Po przyjęciu dokładny link/metadane wersji serwera, bez tworzenia nowej historii przy samym porównaniu |

### 5.4. Macierz obowiązkowych prób utraty i zachowania

Każda trasa P01–P16 ma jawne testy właściwych gałęzi, bez fikcyjnej zgody na stratę w operacji niezapisującej danych. T7-C4/C5/D3/D5/E4/H2/I2/I5/J3 obejmują wspólne L01–L09 i zaakceptowane GUS-01 z §5.5; oczekiwania apply są rozstrzygnięte.

| ID | Stan / zdarzenie | Oczekiwany wynik |
|---|---|---|
| R02-L01 | Buyer pusty lub wszystkie właściwe wartości faktycznie identyczne | Brak zbędnej zgody; właściwy dla trasy apply, brak dopisywania brakujących pól spoza źródła |
| R02-L02 | Pełny Buyer: oba GLN, 3 kontakty, korespondencja, EORI, CustomerNumber/BuyerLinkKey i jawne kwalifikacje; źródło ich nie wnosi | Dla P01/P04 pełny wykaz utraty i po akceptacji brak danych poprzedniej strony. Dla P03/P08/P11–P13 zachowanie według własności/wybranej grupy, bez cichej pełnej podmiany |
| R02-L03 | Akceptacja i osobno cancel/close dla każdego grupowego zastąpienia/refresh | Accept zmienia dokładnie propozycję i jej metadane w jednej akcji; cancel/close zachowuje pełny pre-state, nie tylko sumy/imię nabywcy |
| R02-L04 | Edycja/revision, inny dokument/tenant/sesja lub cofnięte prawo podczas fetch/wyboru/zgody | Późna odpowiedź/zgoda nie działa w nowym kontekście. Dane aktualnego dokumentu zachowane; nie zastosować starego linku lub provenance |
| R02-L05 | To samo ContractorId z lokalnie innym NIP/kontaktem, dwa różne ID o tym samym NIP | Pierwsze otwiera D03 bez resetu; drugie jest P01 zgodnie z U07. Brak dopasowania rekordów po podobieństwie nazwy/adresu |
| R02-L06 | GUS pomija Contacts/Gln/Eori/korespondencję; NIP null albo częściowa siedziba | Update zachowuje nieposiadane/niedostarczone dane. Replace usuwa poprzednie niewnoszone dane tylko jako jawna wymiana całej strony z realną stratą/zgodą. Fill wyłącznie dla zdefiniowanego pustego Buyer; brak fikcyjnego baseline, przypadki §5.5 |
| R02-L07 | "Dodaj i wstaw" stworzył rekord, po czym cancel/stale przy Select; D04 create zakończone po usunięciu faktury | Kontrahent pozostaje, Buyer/link bez zmiany. W D04 LinkCreated nie jest zamiennikiem Select i nie kopiuje skorygowanych pól |
| R02-L08 | Ręczna zmiana liścia, rodzaju identyfikatora, usunięcie adresu z GLN lub kontaktu z telefonem | Tylko wskazane liście/grupa; D07 i grupowe usunięcie mają wykaz niepustych strat/cancel. Pozostałe dane i kwalifikacje nie są automatycznie odtwarzane/potwierdzane |
| R02-L09 | Zapis/GET/SQL po accept, po cancel i po zwykłej niepowiązanej zmianie | Pełne wartości, link, JSON i grupowe baseline zgodne z trasą; zero niezamierzonego biznesowego DML przy pobraniu/propozycji/cancel. Deterministyczny fixture GUS, rzeczywisty zapis faktury, bez live GUS |

### 5.5. GUS-01 — zaakceptowane A, kontrakt R02

**Decyzja właściciela: A wraz z UX pusty / ten sam NIP / inny NIP / niejednoznaczność. Jest osiemnastą zaakceptowaną decyzją.** Zastępuje wcześniejszy oczekujący wybór i rekomendację ograniczającą aktualizację wyłącznie do wspólnego NIP: w niejednoznaczności właściciel dopuścił jawny wybór aktualizacji, gdy identyfikatory nie są sprzeczne. D01–D10/U01–U07 pozostają wiążące. Nie wymaga się ponownego wyboru wariantu i nie zamyka formalnie R02, planu lub 7.0.

#### 5.5.1. Pustka i rozpoznawanie tożsamości

**Pusty Buyer** to Buyer=null albo neutralny szkielet spełniający łącznie: Name/Identifier/IdentifierCountryCode/Eori/BuyerLinkKey/CustomerNumber null lub pusty tekst; Address i CorrespondenceAddress null albo wszystkie liście null/puste; Contacts ma zero elementów; SourceContractorId i SellerStatus null; TaxpayerStatus=Unknown; PlPrefix cały domyślny Unknown/Unresolved, bez SuggestedValue/Reason i bez jakiegokolwiek audytu. Sam domyślny Nip lub None z całkowicie pustym numerem/krajem nie jest danymi; świadomie wybrany inny kind nie jest neutralnym szkieletem. Nie ma nieobojętnych Buyer-source metadata, oczekujących intencji Buyer ani nieskonsumowanego raw/invalid tej strony. Dane innych sekcji nie przeszkadzają tej definicji.

Same spacje, countryCode=PL w istniejącym adresie, GLN="0", choćby jeden jawny kontakt null/null, status, link, audyt lub nieznany nieobojętny człon odczytanego Party oznacza **niepusty** stan. Model nie udowadnia, że istniejący kraj PL był tylko domyślną kontrolką. Nie używać truthiness lub samego braku nazwy/NIP. Definicja służy wyłącznie UX, niczego nie normalizuje ani nie zapisuje.

Porównuje się kopię bieżącej trójki Buyer.Kind/Identifier/Country z wybranym wynikiem GUS, po editorBarrier. **NipKey**: poprawny NIP według istniejącego ContractorIdentifierValidator — Trim kopii, dopuszczalne ASCII cyfry/spacje/myślniki, usunięcie tylko spacji i myślników, 10 cyfr oraz istniejąca suma kontrolna. Nie usuwać dowolnych znaków, nie dopisywać/nie odcinać PL, nie sprowadzać do liczby. Porównanie nie poprawia zapisanej wartości.

Wyłącznie poprawna bieżąca gałąź EuVat z country=PL i numerem będącym poprawnym NipKey daje porównywalny polski identyfikator. To alias **tylko do porównania**, bez zmiany kind/number/country, rejestracji lub VAT. Numer z powtórzonym PL w Identifier nie jest naprawiany. Pozostałe VAT UE i Other, także Other/PL lub cyfry przypominające NIP, są odrębnymi przestrzeniami. REGON, KRS, nazwa, adres i kryterium szukania nie zastępują brakującego NIP.

**Zgodna** tożsamość: dwa niepuste poprawne porównywalne NipKey równe. **Sprzeczna**: takie dwa klucze różne. **Niejednoznaczna**: brak porównywalnego klucza po dowolnej stronie, zagraniczny VAT UE, Other, None, niepełna lub lokalnie błędna trójka. Nieporównywalność nie jest dowodem sprzeczności ani zgodności. Błędne lokalne dane nie stają się poprawne przez GUS; przy aktualizacji pozostają do korekty D07 poza przypadkiem uzupełnienia całkowicie pustej trójki. Niepusty **błędny NIP wyniku GUS** lub zły typ wymaganych danych to błąd odpowiedzi bez apply, nie cichy None.

| ID | Snapshot Buyer / odpowiedź GUS | Klasa i cel | Skutek dla identyfikacji |
|---|---|---|---|
| GUS-I01 | Buyer pusty, poprawny NIP GUS | Uzupełnienie, bez dodatkowego wyboru celu | Nowy jednorazowy Buyer z NipKey, bez linku/kwalifikowania podatkowego |
| GUS-I02 | Buyer pusty, NIP niedostarczony/null/pusty | Uzupełnienie, bez dodatkowego wyboru celu | Name/adres według danych, None/null/null; częściowy Draft dozwolony |
| GUS-I03 | Buyer.Nip=A, GUS.Nip=A, również różne dozwolone separatory | Zgodna; domyślnie Aktualizuj | Zachować istniejącą trójkę i link. Można jawnie wybrać pełne Zastąp z jego skutkami |
| GUS-I04 | Buyer.Nip=A, GUS.Nip=B, A różne od B | Sprzeczna; tylko Zastąp albo anuluj | Aktualizuj niedopuszczalne także w handlerze apply; nowy Buyer bez dawnego linku |
| GUS-I05 | Buyer.EuVat(PL,A), poprawny numer będący NipKey A; GUS.Nip=A | Zgodna; domyślnie Aktualizuj | Zachować EuVat/PL/A, bez automatycznej zmiany na Nip |
| GUS-I06 | Jak I05, ale GUS.Nip=B, A różne od B | Sprzeczna; tylko Zastąp albo anuluj | Bez obejścia przez nazwanie gałęzi VAT UE |
| GUS-I07 | Inny kraj VAT UE lub EuVat/PL bez poprawnego porównywalnego NipKey | Niejednoznaczna; jawny cel | Aktualizacja zachowuje trójkę, nie wpisuje NIP do zagranicznej gałęzi |
| GUS-I08 | Other dowolnego kraju, także taki sam ciąg cyfr jak GUS.Nip | Niejednoznaczna; jawny cel | Other zachowane przy aktualizacji; zmiana gałęzi osobno D07 lub świadome pełne zastąpienie |
| GUS-I09 | Niepusty Buyer bez numeru/None albo GUS bez NIP | Niejednoznaczna; jawny cel | Przy aktualizacji zachować posiadaną identyfikację. Całkowicie pustą neutralną trójkę można uzupełnić jedynym poprawnym NIP GUS z podglądem trójki; brak NIP niczego nie czyści |
| GUS-I10 | Lokalnie błędny NIP, None z numerem, resztki kraju lub raw | Niejednoznaczna z lokalnym błędem; bez domyślnego celu | Nie naprawiać/nie usuwać resztek przy aktualizacji. Uzupełnienie I09 tylko gdy cała trójka i jej raw/invalid neutralne; dotychczasowe techniczne reguły zapisu obowiązują |
| GUS-I11 | NIP GUS niepusty, ale błędny; zły typ, brak wymaganej nazwy/REGON lub niepoprawny envelope | Błąd odpowiedzi/projekcji, bez apply | Nie degradować do None i nie podmieniać Buyer; wymagany poprawny wynik |
| GUS-I12 | Brak widocznych danych, lecz istnieje link/provenance/intencja/raw lub niepusty element z definicji | Buyer niepusty; bez porównywalnych NIP — niejednoznaczność | Bez automatycznego Fill usuwającego ukryty stan |
| GUS-I13 | Szukanie po poprawnym NIP Q, wynik zawiera inny poprawny NIP | Niespójna odpowiedź do żądania, bez apply | Nie mylić z prawidłowym szukaniem B przy Buyer A. Przy REGON/KRS nie uzupełniać NIP kryterium szukania |

#### 5.5.2. Snapshot, kartoteka i wynik GUS

**Autorytetem operacji jest bieżący snapshot faktury.** Link nie dowodzi identyczności wartości. Katalog może być zmieniony po wyborze, a snapshot mieć lokalne korekty; nadrzędność katalogu naruszałaby D03 i autonomię dokumentu. Różnice pokazuje się jako informację o źródle, bez wniosków podatkowych i automatycznej korekty/linkowania. GUS nie wymaga nowego GET kartoteki w celu klasyfikacji. Jej dostępny tenantowy stan można pokazać oddzielnie, nie kopiować do propozycji GUS.

| ID | Snapshot B / powiązany katalog K / GUS G | Obowiązujące zachowanie |
|---|---|---|
| GUS-K01 | B=A, K=A, G=A | Aktualizuj domyślne; link i dawne wersje/baseline zachowane, bez zapisu K |
| GUS-K02 | B=A, K=B, G=A | Porównać B z G. Aktualizuj domyślne i link zachowany; ujawnić rozbieżność kartoteki. To rozbieżność źródła, nie sprzeczność dwóch identyfikatorów porównywanych w operacji GUS |
| GUS-K03 | B=A, K=B, G=B | Sprzeczność B/G: tylko Zastąp mimo zgodności G/K. Usuń dawny link bez automatycznego ponownego podpięcia tego samego K |
| GUS-K04 | B=Other/obcy VAT/brak NIP, K=A, G=A | K nie rozstrzyga tożsamości lokalnej strony. Niejednoznaczność i jawny cel zgodnie z I07–I10 |
| GUS-K05 | B=A, K niepobrany/niedostępny/nieaktywny lub zmieniona wersja, G=A | Nie zerować linku/danych; zmienić tylko snapshot. Bez odnowienia ważności K; autoryzacja/Version i kontrole rzeczywistych niezapisanych intencji przy save bez ulg |
| GUS-K06 | K ma kilka alternatyw lub inne REGON/KRS/nazwę/adres | Nie wybierać innego numeru z K i nie uznawać podobieństwa za dowód. D03/D07 zachowują własne wybory; obcy tenant nie jest źródłem |

#### 5.5.3. Pola GUS, presence i własność

GusContractorDto zawiera fullName, nip, regon, krs, shortName oraz address (street/buildingNumber/apartmentNumber/postalCode/city i administracyjne/pocztowe dodatki). **Zamknięta projekcja do Buyer:** Name z fullName, NIP z nip oraz linie/kraj siedziby opisane poniżej. REGON/KRS/shortName, voivodeship/county/municipality/postOfficeCity nie stają się nowymi polami Party/Other ani zastępczą miejscowością. Innych danych nie dopisuje się tylko dlatego, że pojawiły się w odpowiedzi.

| Stan właściwości opcjonalnej | Reprezentacja propozycji / aktualizacja |
|---|---|
| Brak właściwości JSON | Missing, bez dostarczonej wartości, bez clear |
| Jawne null | Unavailable, bez clear; nie jest intencją usunięcia |
| Pusty tekst lub wyłącznie białe znaki | Blank, bez clear; brak nowej wartości nie nadpisuje starej pustką |
| Niepusty tekst poprawnego typu | Supplied, kandydat w zakresie mapowania. Dopuszczone Trim nowych tekstów GUS według istniejącego mappera; bez normalizacji starych pól lub e-mail |
| Zły typ, błędny NIP lub nowo projektowana wartość ponad limit | Błąd odpowiedzi/projekcji bez obcinania i apply. Błędy istniejących niezmienianych pól nadal widoczne, bez cichej naprawy |

Nowy reader/model propozycji zachowuje te stany opcjonalnych znanych członów aż do mapowania. Obecne readGusContractor/readAddress wymagają części nullable właściwości i nie mają presence; należy je dostosować, bez rozszerzenia wymaganego fullName/REGON/envelope o fikcyjne defaulty. Brak lub pustka pola wymaganego pozostaje błędem kontraktu. GUS nie zwraca polecenia clear. Dopiero jawny cel **Zastąp** usuwa całą poprzednią stronę po zgodzie na realną stratę; to skutek wyboru użytkownika, nie null z rejestru.

| ID / pole | Uzupełnienie pustego / pełne Zastąp | Aktualizuj tę samą stronę |
|---|---|---|
| GUS-F01 Name | Nowa supplied fullName, max 512 na fakturze | Zmienić tylko Name po zgodzie na realną stratę; bez wnioskowania tożsamości z nazwy |
| GUS-F02 TaxIdentity | Poprawny supplied NipKey → Nip/number/country=null; brak NIP → None/null/null | Równe numery pozostają we własnej gałęzi, bez zmiany Nip/EuVat lub formatowania samym porównaniem. Pustą trójkę uzupełnić według I09. Zajęte Other/VAT/niepełna trójka zachowane; inny porównywalny NIP blokuje Aktualizuj |
| GUS-F03 MainAddress.Line1 | Wyłącznie supplied street/buildingNumber/apartmentNumber w tej kolejności, z pojedynczą spacją jak w istniejącym callbacku faktury | Kandydat gdy co najmniej jeden składnik supplied. Zmienia **całą linię**, bez parsowania/mieszania starego tekstu. Diff całej starej/nowej linii oraz brakujących składników; częściowy wynik nie jest cichym poleceniem usunięcia fragmentu |
| GUS-F04 MainAddress.Line2 | Supplied postalCode/city połączone pojedynczą spacją, bez postOfficeCity jako fallback | Jak F03: niepusta nowa linia jest kandydatem; brak obu składników zachowuje starą linię. Zmiana niepustej linii wymaga zgody |
| GUS-F05 MainAddress.CountryCode/obiekt | Jeżeli jakakolwiek linia supplied, adres CountryCode=PL zgodnie z obecnym źródłem BIR, Line1 może pozostać pusta w częściowym Draft; bez danych Address=null | Bez nowej linii nie tworzyć/nie zmieniać adresu lub kraju. Przy dostarczonym adresie PL jest częścią widocznej propozycji, zmiana niepustego kraju wymaga zgody; niedostarczone linie zachowane. Nie przenosić PL do kraju Other/VAT UE |
| GUS-F06 MainAddress.Gln | Null, bez kopiowania poprzedniego adresu | Zachować dokładnie również przy zmianie linii/kraju; GUS go nie posiada |
| GUS-F07 CorrespondenceAddress i jego Gln | Null | Zachować cały obiekt i wartości |
| GUS-F08 Contacts | Nowa pusta lista | Zachować uporządkowaną listę i raw; bez usuwania e-mail niezgodnego z gotowością R03 |
| GUS-F09 Eori | Null | Zachować dokładnie |
| GUS-F10 BuyerLinkKey/CustomerNumber/SellerStatus i inne niewnoszone liście Buyer | Neutralne wartości nowej strony, bez dziedziczenia | Zachować, bez rekonstrukcji Party z widocznych pól |
| GUS-F11 TaxpayerStatus/PlPrefix i audyt | Unknown/Unresolved, bez rzekomego potwierdzenia GUS | Zachować bez zmiany/potwierdzenia. Globalne Fa3.Qualifications w obu celach pozostają poza Buyer i bez zmian |
| GUS-F12 SourceContractorId i katalogowe metadata | Null/odłączone, bez szukania zgodnego rekordu lub tworzenia kontrahenta | Zachować link i dawne baseline/wersje grup z ich rzeczywistego źródła; obecne wartości to lokalna zmiana snapshotu, nie nowy katalogowy baseline |

F03/F04 operują na istniejących niepodzielnych liniach InvoiceAddress. Przykład: GUS dostarczył tylko buildingNumber=2 — kandydat Line1 to 2, dialog pokazuje pełne stare Line1→2 oraz niedostarczenie ulicy/lokalu. Użytkownik może anulować całą propozycję; nie wolno w tle rozcinać starej linii, dorabiać składników lub zamieniać braku całej nowej linii na pusty tekst. Nie dodaje się parsera adresów lub per-field refresh GUS. Częściowy adres nadal ma dotychczasowe braki gotowości, bez nowej oceny podatkowej.

#### 5.5.4. UX zastosowania, zgoda i cancel

| ID | Cel widoczny użytkownikowi | Warunek zastosowania |
|---|---|---|
| GUS-U01 Pusty Buyer | Uzupełnij wybranym wynikiem, bez dodatkowego pytania o cel | Poprawna aktualna propozycja, brak strat z definicji pustki. Wybór konkretnego wyniku z wielu nadal konieczny |
| GUS-U02 Zgodny NIP | Domyślnie Aktualizuj, jawnie dostępne pełne Zastąp | Bez osobnego modalnego pytania o cel aktualizacji. Realna zmiana/usunięcie niepustej wartości pokazana i potwierdzona przed mutacją |
| GUS-U03 Różne NIP | Tylko Zastąp albo anuluj | Aktualizuj wyłączone w UI i odrzucone przez typowany handler apply (GusIdentityConflict); zgoda nie legalizuje zakazanej aktualizacji |
| GUS-U04 Niejednoznaczność | Jawny wybór Aktualizuj albo Zastąp, bez domyślnego celu | Bez wyboru brak apply (GusPurposeRequired). Jeżeli przed apply ujawni się sprzeczność, odrzucić starą propozycję i zgodę |

Diff z §5.3 zawiera klasę tożsamości, porównane numery, cel, przed→po zmienianych wartości i raw, dane usuwane, poza-GUS wartości zachowywane w aktualizacji lub tracone w zastąpieniu, zachowanie/usunięcie linku i metadanych. Różnica z kartoteką pokazana oddzielnie. Brak komunikatu, że GUS zatwierdził podatkowo dokument. Zmiana celu unieważnia poprzedni diff/zgodę. Jedno potwierdzenie w ramach propozycji wystarcza, bez osobnych zgód każdego pola. Bez realnej straty dodatkowe potwierdzenie nie jest wymagane.

Cancel/close/błąd/odmowa zachowują dokładny pre-state całego Draft, raw/invalid/dirty, link, metadata i pending intents. Accept jest jedną akcją reducera po editorBarrier: aktualizacja zmienia tylko kandydatów i ich lokalny raw/feedback, zastąpienie wymienia całego Buyer i usuwa tylko stan edycji tej poprzedniej strony. Dane/raw innych sekcji pozostają. Aktualizacja bez materialnej zmiany jest no-op biznesowym, bez nowej wersji/dirty lub timestampu "świeżości GUS"; propozycja mimo to konsumowana przeciw double click.

#### 5.5.5. Metadane, D03/D04/D07 i granice serwera

Aktualizacja zachowuje SourceContractorId, tożsamość/wersje/kontrolowane baseline katalogowych grup. Nie stempluje ich datą/danymi GUS; lokalne różnice pozostają widoczne w D03. Nie zmienia katalogu ani wersji jego agregatu. Niezapisane rzeczywiste Select/Refresh/LinkCreated, pozostające przy tym samym linku, nadal przechodzą swoje kontrole przy save — GUS nie odnawia ich ważności ani nie wykonuje rebase.

Zastąpienie usuwa aktualny link i aktywne Buyer-source binding/baseline oraz anuluje niezapisane intencje tej poprzedniej strony, nie intencje Seller/produktów. Jeżeli względem zapisanego kontekstu wymagana jest Detach, stosuje istniejący protokół z bazową InvoiceVersion; bez fikcyjnego Select/Refresh GUS. Dawna historia nieprzepisywana. Nie podpinać automatycznie zgodnego rekordu, nawet gdy to poprzedni link. Dalszy Select/Refresh albo D04-create/link wymaga osobnego świadomego działania i istniejących praw.

Cel, lokalny identyfikator propozycji i numer żądania są stanem interakcji. **GUS nie ma tu aggregate RowVersion, źródłowego snapshotu katalogu, nowego rejestru operacji ani nowej intencji serwerowej GusApply.** Wynik to jawne lokalne uzupełnienie/edycja Buyer. Backend nadal autoryzuje, waliduje strukturę/Version i prawdziwe katalogowe intencje; R01 obejmuje dotychczasowe pola Party i ewentualny rzeczywisty Detach. Flaga klienta "z GUS" nie jest dowodem źródła. Nie obiecuje się odróżnienia przez backend takiego samego dopuszczalnego payloadu wpisanego ręcznie — edycja Buyer jest już uprawnioną funkcją. Idempotencja/frozen input i R03 bez zmian.

**P07 — GUS w dialogu kartoteki:** jawny prefill roboczego formularza, bez mutacji faktury lub automatycznego create/PUT. Mapuje tylko supplied fullName/nip/regon/krs i supplied składniki strukturalnej siedziby; missing/null/blank nie kasuje wartości podczas aktualizacji formularza. Brakujący KRS zachowany; ShortName, VAT UE/Other, IsEuVatRegistered, aktywność i C01–C06 spoza GUS pozostają, także GLN siedziby przy rekonstrukcji adresu. Nie powstaje funkcja automatycznej wymiany całego agregatu kartoteki. Świadoma korekta roboczego numeru/nazwy/adresu jest widoczną zmianą z potwierdzeniem straty, późniejszy save wymaga istniejącej walidacji/praw/wersji. P04 po create nadal pełnym Select, D04 po create nadal tylko LinkCreated; żaden callback P07 nie omija klasyfikacji P06 faktury. Dotychczasowy test GusContractorMapping oczekujący clear przy null musi w realizacji jawnie zmienić oczekiwanie dla gałęzi aktualizacji, zachowując cel: brak mutacji wejścia, pola mapowane/niemappowane, częściowe adresy i nowe GLN. Bez usuwania/skip tego przypadku lub cięcia nazw 512→500. Także pojedynczy wynik pozostaje propozycją do jawnego zastosowania; obecnego if(results.length===1) applyGus nie można zachować jako automatycznej zmiany formularza po fetch. Brak dodatkowego wyboru celu dla pustego Buyer nie oznacza automatycznego apply pobranej odpowiedzi.

#### 5.5.6. Aktualność, awarie i żądania równoległe

Przed rozpoczęciem fetch wykonać editorBarrier i zakończyć istotne konwersje, następnie przechwycić stabilny kontekst. Pobranie ma lokalny requestGeneration i token: tenant/session/documentKey/InvoiceVersion/clientRevision, bieżący Buyer/link/pending-source context oraz rodzaj i wartość kryterium szukania. Zmiana tych danych, nowy fetch, zmiana kryterium, cancel lub unmount unieważnia generację/propozycję/zgodę. Buyer A→B→A także zmienia rewizję, nie przywraca ważności odpowiedzi. Sam Abort nie wystarcza, gdy poprzednia obietnica już się zakończyła.

Dla P07 celem jest aktualny ContractorDialog: token obejmuje jego instance key, rewizję formularza, tenant/session i query. Samodzielna kartoteka nie dostaje fikcyjnego InvoiceVersion. Przy otwarciu z D04 zachować osobno kontekst faktury dla późniejszego LinkCreated/P04; zmiana faktury nie uprawnia do podmiany jej danych wynikiem z dialogu. Życie roboczego wpisu/create pozostaje niezależne zgodnie z D04, natomiast zamknięcie/unmount lub zmiana kontekstu samego dialogu unieważnia jego propozycję GUS.

Tylko najnowsza nieanulowana generacja zmienia results/loading/error. Sprawdzać token po odpowiedzi, przy wyborze wyniku/celu i przed apply po editorBarrier; zgoda związana także z celem/propozycją. Stary sukces, błąd lub finally nie nadpisuje nowszej listy, nie zamyka jej i nie wyłącza loading nowego żądania. Timeout/403/429/5xx/niepoprawny response nie zmienia faktury; stara propozycja nie odżywa jako fallback po błędzie nowego pobrania. Po apply propozycja consumed. Stale apply kończy się GusProposalStale bez lokalnej mutacji, wymagając nowego odczytu/wyboru.

Wyłącznie editable Draft i bieżące prawa; bez obejścia barier operacji/zapisu lub unknown frozen create/PUT. Nie zmieniać frozen requestu ani tworzyć nowego OperationId dla rozstrzygnięcia unknown. Niewidoczna zmiana faktury w bazie nadal wykrywana przez Version przy save; lokalny apply nie jest COMMIT ani lease z etapu 9. RequestGeneration nie jest wersją źródła i nie trafia do snapshotu jako fikcyjny dowód aktualności.

Fetch/propozycja/cancel nie zapisuje faktury, kartoteki lub rejestru biznesowej operacji. Dotychczasowe serwerowe sesje/limity GUS i ich techniczne liczniki nie są częścią tej gwarancji; nie zmienia się ich przy projekcie formularza. W tym zadaniu żadnych pobrań live lub operacji bazowych.

#### 5.5.7. Macierz negatywnych i przekrojowych dowodów

Każda komórka I01–I13, K01–K06, F01–F12 i U01–U04 ma wejście i oczekiwany wynik; N01–N18 dodają okna utraty/cancel/współbieżności. To przyszłe T7-C5/E4/I5/J3, bez ustalania przyrostu baseline.

| ID | Scenariusz | Oczekiwany skutek / przyszły dowód |
|---|---|---|
| GUS-N01 | Pusty Buyer, z poprawnym NIP i osobno bez NIP GUS | Bez pytania o cel/zbędnej zgody; właściwy nowy Party, bez linku/create katalogu |
| GUS-N02 | Ten sam NipKey, dozwolone separatory i rozbieżny/niepobrany K | Aktualizuj domyślne, poza-GUS wartości i link/baseline zachowane; B nie zastępowane przez K |
| GUS-N03 | Różne NIP, także PL VAT alias; wymuszony handler Aktualizuj | Tylko Zastąp; wymuszenie zwraca GusIdentityConflict bez zmiany pre-state. Zgoda nie legalizuje zakazanej aktualizacji |
| GUS-N04 | None/brak numeru/Other/zagraniczny VAT/błędna lokalna trójka | Brak celu domyślnego; jawne obie dozwolone gałęzie I07–I10, zajęta trójka bez ukrytej konwersji |
| GUS-N05 | Pozorna pustka z country PL, kontaktem null/null, audytem/raw/linkiem/intencją | Niepusty według definicji, bez automatycznego Fill usuwającego ukryty stan |
| GUS-N06 | Każde opcjonalne pole osobno missing/null/empty/whitespace/supplied/wrong type | Brak nowej wartości nie czyści; błędna struktura/projekcja bez apply. Name/REGON wymagane bez sztucznych defaultów |
| GUS-N07 | Adres niedostarczony, częściowy Line1/Line2, building-only, postOfficeCity bez city | Brak danych nie zmienia adresu/kraju/GLN. Nowa linia tylko z dostarczonych składników, pełny diff/zgoda, bez parsowania starej lub fikcyjnej miejscowości |
| GUS-N08 | Pełny stary Buyer i jawne Zastąp | Stare niewnoszone wartości/kwalifikacje Buyer i link usunięte; Seller/globalne kwalifikacje/produkty/raw innych sekcji bez zmian. SQL/GET pełnych danych |
| GUS-N09 | Aktualizuj/Zastąp, zmiana celu, osobno cancel i close | Dokładny pre-state przy cancel/close; nowy cel wymaga nowego diff/zgody, bez użycia poprzedniej akceptacji |
| GUS-N10 | Buyer/doc/tenant/session/Version/revision zmienione podczas fetch/wyboru/zgody; A→B→A | GusProposalStale, żadnej częściowej mutacji danych/linku/metadanych lub zastosowania w nowym kontekście |
| GUS-N11 | R1/R2 równolegle, R2 przed R1, stary sukces/błąd/finally mimo Abort | Tylko R2 zasila aktualny widok; stare finally nie kończy loading R2; tylko aktualna propozycja applied |
| GUS-N12 | Sieć/timeout/403/429/5xx albo unmount/cancel po wysłaniu | Faktura/katalog/metadane/dirty bez zmian, brak auto-create/link lub odżywienia starego wyniku |
| GUS-N13 | GUS w dialogu katalogu, także z D04, jeden oraz wiele wyników | Sam fetch także pojedynczego wyniku nie zmienia roboczego formularza. Dopiero jawne apply robi prefill, C01–C06/niemappowane pola zachowane, brak clear przy missing/null i mutacji faktury. Późniejsze P04 i LinkCreated rozdzielone |
| GUS-N14 | Pending frozen create, unknown PUT lub utrata editable prawa | Bez obejścia blokady kontekstu, zmiany frozen input, automatycznego retry lub nowego klucza |
| GUS-N15 | Błędny NIP wyniku, query Nip Q kontra wynik B, double apply | Błąd bez cichego None, niespójny wynik bez apply, consumed proposal nie wykonuje się ponownie; no-op Update nie zwiększa dirty |
| GUS-N16 | Rzeczywiste update/replace → save/GET/SQL, GUS przez deterministyczny fixture | Dokładne wartości/link/meta; liczba/RowVersion kontrahentów i ich rejestry biznesowe niezmienione. Bez live GUS/KSeF i przypisywania mockowi dowodu SQL |
| GUS-N17 | GUS przy niezapisanym Select/Refresh/LinkCreated i po zmianie K | Update nie odnawia wersji; save odmawia stale rzeczywistych intencji atomowo. Replace anuluje tylko Buyer-intents i odłącza zapisany baseline, zachowując Seller/produkty |
| GUS-N18 | Stare kontakty niezgodne z issuance-v3, dawne snapshots/replay | Update nie normalizuje/nie usuwa kontaktu; gotowość może zgłosić R03. Stary replay i v1–v4 według R01, snapshoty bez nowego capture/rewalidacji |

#### 5.5.8. Rozliczenie i gotowość dokumentacji

**S7-PLAN-AUD-R02 → osobne callbacki i niejawna utrata Buyer → zaakceptowane GUS-01 A z UX → P01–P16/L01–L09 oraz I/K/F/U/N → 7C/7D/7E/7H/7I/7J → T7-C4/C5/D5/E4/H2/I5/J3 → K7-01/03/04/05/08/10/12/13/16/18/19/20 i A7-C/D/E/H/I/J → C §5.3–5.5, A §5.1, P §3.5/5.3/6 i raport §4/6/8/9.** Kontrakt ma domknięty cel i oczekiwane wyniki wszystkich tras, z zachowaniem U03-B/U07/D03/D04/D07.

R02 **poprawione dokumentacyjnie i przekazane do niezależnego reaudytu**, podobnie jak R01/R03. Bez deklaracji wykonania testu, formalnego zamknięcia ustaleń lub akceptacji planu/7.0. Nie wykryto nowej koniecznej decyzji właściciela poza zaakceptowanymi 18.

## 6. API, wersjonowanie, idempotencja i błędy

| Operacja projektowana | Kontrakt techniczny |
|---|---|
| GET/PUT `/api/tenant/seller-profile` | Read model danych, NIP z TaxEntity, source status, token i canManage. PUT expectedVersion=null wyłącznie przy create; później wymagany token Base64. 200 wynik, 400 struktura, 403 prawo, 409 create/version. Bez DELETE i bez wejściowego NIP do ręcznej zmiany |
| GET/POST/PUT istniejącej kartoteki | Addytywne pola U03-B, kanoniczny GET z wersją. Stary PUT z zachowanymi wymaganymi polami stosuje obecność nowych pól i ochronę całego agregatu; nowy klient wysyła także expectedVersion. Stary PUT bez tokenu wykonuje bezpieczny merge z bieżącym stanem pod blokadą, bez fikcyjnej ochrony przed wszystkimi konfliktami edycji core |
| POST `/api/contractors/operations/create` | OperationId, requestedContractorId i zamrożone Data ze wszystkimi polami. 201 pierwszy sukces, 200 replay, 202 trwa/oczekuje na klucz; znana trwała odmowa z kodem, np. 400/409. Bieżące dane kontrahenta odrębne od oryginalnego rezultatu. Stary POST pozostaje bez obietnicy idempotencji, nowy dialog używa chronionej ścieżki |
| GET `/api/contractors/operations/{id}` | Wyłącznie inicjator z aktualnym dostępem/prawami, kompaktowy wynik i stan, bez pełnego archiwum danych wejściowych. Brak wpisu nie dowodzi rollbacku; obcy/inna osoba bez ujawniania cudzej operacji |
| POST `party-sources/compare` / `party-selections/resolve` w module sprzedaży | Świeży read model wszystkich grup i dostępnych identyfikatorów, następnie weryfikowana intencja Select/Refresh/LinkCreated. SourceVersion, bazowa InvoiceVersion i clientRevision; brak rebase/side effect. 400 maska/struktura, 403 dostęp, 404 niedostępne źródło zgodnie ze scope, 409 nieaktualność |
| Istniejące POST/PUT faktury | Pełny Draft + Version dla aktualizacji, nowe intencje/metadane tylko w jawnym protokole. Stare zachowane snapshoty bez wymuszania profilu/rebind; nowa podmiana sprzedawcy bez intencji odrzucona. Replay starych zakończonych create przed ponownym rozwiązywaniem aktualnych źródeł |
| POST `/api/sales-invoices/validate-draft` | Bieżący Draft, documentKey/clientRevision i opcjonalne ID/expectedInvoiceVersion. Wspólna walidacja/obliczenia na kopii bez SaveChanges, identity, rejestru operacji, historii, zmiany RowVersion/statusu/numeracji. 200 diagnozy i echoed revision, 400 nieczytelny request, 403 dostęp, 409 wersja/kontekst. Stare validate-issuance po ID zachowane |
| Istniejące GET statusu operacji/dokumentu faktury | Dotychczasowa polityka Read, bez ograniczenia faktur do inicjatora. D10 pokazuje Original vs Current. PUT unknown: osobny bufor wysłany/lokalny/serwer i świadomy wybór, bez automatycznego PUT/merge lub podbijania Version |

Wszystkie operacje tenantowe, cookie CSRF jak dotychczas, brak zaufania do TenantId/ActorId wejścia. Rozdzielić kody konfliktu dokumentu, źródła, OperationId i ochrony nowych danych; starszy ConcurrencyConflict ma fallback. HTTP 202 nie jest sukcesem. Timeout/5xx/404 statusu podczas niezacommitowanej transakcji nie dowodzi odmowy. Unknown jest stanem wiedzy klienta; nie zapisywać fikcyjnego rollbacku w rejestrze. Retry create zawsze ten sam identyfikator i zamrożone wejście; nowy klucz dopiero dla świadomie nowej operacji po ustaleniu losu poprzedniej.

### 6.1. Zakres wspólnego jądra U04-A

Wspólne wyłącznie: czysta własna jednostka pracy, aktualna autoryzacja przed odczytem klucza/po oczekiwaniu/przed COMMIT, blokada klucza, weryfikacja tożsamości i wersjonowanej projekcji wejścia, savepoint dla znanych odmów, atomowy biznes+rezultat, replay i obsługa nieznanego COMMIT. Typowane adaptery dostarczają odczyt/staging/wynik; nie jest to nowa platforma uniwersalnych komend.

Faktury zachowują SalesInvoiceOperations, namespace blokad, PK, FK/CHECK, historię rezerwacji i hashe v1–v4. Nowa semantyka źródeł stron wymaga projekcji wejścia **sales-invoice/v5** i bramki reprezentowalności z §6.2; samo dodanie nowej gałęzi VersionFor nie wystarcza. Nowy reader/capture nie zmienia starych projekcji. Produktów i ich creation fingerprint nie przenosi się do wspólnego jądra tylko dla jednolitości.

Kontrahenci: odrębny typowany rejestr PK `(TenantId,OperationId)`, osobna przestrzeń zasobów `contractor-operation`; requested/result ContractorId, inicjator, hashVersion/fingerprint, status/code/timestamps i wersja. Brak FK do faktury. Zakończona tożsamość/wejście/wynik niemodyfikowalne, bez TTL znoszącego ochronę retry. Rejestr nie jest archiwum PII. Obecność nowych pól/intencje wyczyszczeń muszą mieć jawne ujęcie w projekcji; nie porównywać wejścia z później zmienionymi danymi kontrahenta.

Identyczny create po utracie odpowiedzi/restartach zwraca oryginalny rezultat, także gdy kontrahenta już zmieniono. Inne wejście/ID pod tym samym kluczem → konflikt, inny inicjator → odmowa dostępu bez odczytu wyniku. Nie gwarantuje to biznesowej deduplikacji różnych operacji zakładających podobnych kontrahentów. Znana odmowa po rozpoczęciu operacji może mieć trwały wynik po rollback do savepoint; malformed/auth przed uruchomieniem nie tworzą fikcyjnej operacji.

### 6.2. R01 — granica semantyki żądania i replay

Podstawa poprawki: [audyt, R01](Stage7IndependentPlanAudit20261229.md#s7-plan-aud-r01--nowa-treść-wejścia-nie-ma-jawnej-granicy-replay-pod-v1v4). Obecny executor używa Compute(command, operation.HashVersion); stare jawne projekcje nie znają przyszłych członów. Istniejące HasReferences/HasProducts już odmawiają wejściom niewyrażalnym pod starszą wersją. Nowa bramka stron **rozszerza tę zasadę**, bez zmiany serializacji/digestów dawnych projekcji, bez ich przeliczania, dopisywania danych do receipt lub osłabiania kontroli 3D–3F. Jest to zgodność kontraktu wejścia, nie analiza własności kryptograficznych.

#### 6.2.1. Zamknięte człony nowego protokołu i presence

Techniczne nazwy w projektowanym Draft: `partySourceProtocolVersion` (nullable int, wspierane 1), `partySourceIntents` (nullable lista typowanych intencji) oraz `partySourceMetadata` (nullable typowany obiekt grup Seller/Buyer i ich pochodzenia). Te trzy człony zbierają wszystkie nowe informacje stron; nie rozpraszać kolejnych nowych liści poza rejestrem reprezentowalności bez rozszerzenia tej bramki i projekcji. Wewnątrz są m.in. rodzaj/rola intencji, ID/wersja źródła, bazowa wersja dokumentu i kontekst rozstrzygnięcia, wybrana alternatywa, maska, baseline i pochodzenie grup; LinkCreated obejmuje identyfikator potwierdzonej operacji. Dane aktora/tenanta pozostają kontrolowane przez serwer. To nazwy do implementacji po akceptacji planu, nie istniejące DTO.

| Reprezentacja nowych członów | Znaczenie na granicy wejścia |
|---|---|
| Wszystkie pominięte | Brak nowej semantyki stron, klasa Z |
| protocolVersion pominięte/null, intents pominięte/null/[], metadata pominięte/null, w dowolnej kombinacji | Również Z: neutralne reprezentacje **wyłącznie tych nowych członów**. Nie oznaczają Detach, wyczyszczenia Party lub skasowania istniejącego provenance |
| protocolVersion=1, intents puste/null/pominięte, metadata null/pominięte | Jawnie wybrany nowy protokół, klasa N; sam znacznik ma znaczenie. Nie dopisywać go podczas retry starej operacji |
| protocolVersion=1 i niepusta poprawna lista intencji albo poprawne nie-null metadata | N. Wszystkie semantyczne człony są w v5, także source versions, maski i baseline. Takie same końcowe pola Party nie czynią dwóch różnych intencji tym samym żądaniem |
| Intencje/metadata bez protocolVersion=1, np. pełny Select przy pominiętej wersji | Nie wolno zdegradować do Z; 400 InvalidPartySourceProtocol. Bez odczytania wyniku jako zgodnego i bez DML |
| Intents zawiera null, nieznany kind/rolę/pole; metadata={} lub niepoprawne obiekty grup; zły typ lub zduplikowane właściwości JSON | 400 InvalidPartySourceProtocol/InvalidRequest, nie neutralny brak danych. Parse/typowanie przed utratą presence w mapperze |
| Poprawny składniowo, ale nieobsługiwany numer protokołu | 409 UnsupportedPartySourceProtocol; bez fallback do znanej wersji lub ignorowania członów |

Z nie scala null/[]/pustego tekstu w **istniejących polach biznesowych**: dotychczasowe różnice Participants, Contacts, Amount, Notes, ID, Revision/ExpectedVersion i kolejność tablic nadal mają dawne znaczenie. W szczególności nie zmienia istniejącej klasyfikacji pustych nie-null kolekcji produktów/referencji. Wyczyszczenie provenance/linku jest jawną intencją Detach lub skutkiem zaakceptowanego zastąpienia, nigdy samym metadata:null. Dla zwykłego legacy PUT brak nowych danych nie kasuje utrwalonych metadanych. ID-only wybór w backendowym PrepareParty także nie może obejść nowego protokołu przy nowym przyjęciu źródła (U06).

**Miejsca transportu:** nowe człony występują wewnątrz Draft: CreateSalesInvoiceRequest.Data, SaveAndApproveSalesInvoiceRequest.Data, UpdateSalesInvoiceRequest.Draft i odpowiednich Draft operacji preview/validate; w Application bezpośrednio w SalesInvoiceDraft lub SalesInvoiceSaveApproveInput.Data. Nie wolno ich zgubić podczas odpakowania wrappera. SaveApprove zachowuje Kind, Revision i ExpectedVersion jako część semantyki, nie samo Data. Nowe człony umieszczone w niepoprawnym miejscu, np. zamiast Data lub w Approve/Unapprove/Online input bez Draft, są odrzucane jako 400, także gdy mają neutralny wygląd — nie osłabiać obecnego JsonUnmappedMemberHandling.Disallow. Nie dodawać globalnego "ignore unknown". Direct API/Application także sprawdza poprawny typ Parameters, bez anonimowego wrappera obcinającego nowe człony.

Klasyfikacja wejścia obejmuje zarówno dozwolone typowane Parameters, jak i obsługiwaną reprezentację JsonElement w jej jawnym grafie wejścia. Nie wolno przyjąć Z tylko dlatego, że rzutowanie do CLR Draft się nie powiodło. Nowe zastrzeżone człony wykryte w nieobsługiwanym wrapperze JSON muszą prowadzić do odmowy kontraktu, nie do obcięcia albo starego replay; zwykły tekst Notes zawierający taką nazwę nie jest nowym członem JSON. Zachować dawny kontrakt hashowalnych danych JSON bez nowych członów i testy ich formatowania/kolejności/wartości. T7-B5/M10 ma rozróżniać typed, JsonElement i HTTP oraz właściwe/niewłaściwe miejsce członu.

SourceContractorId, Contacts/Eori/Gln i pozostałe dawne pola Party **już** należą do historycznego wejścia; samo ich występowanie nie oznacza N. Nowa kontrolka UI istniejącego pola nie zmienia wersji protokołu. Bramkę wyzwalają zamknięte nowe człony źródłowości, nie dowolne niepuste Party. V5 musi być dozwolone także w istniejących bramkach referencji/produktów bez usunięcia ich ochrony przed v1–v3; obecnego warunku "products tylko v4" nie można pozostawić bez rozszerzenia o v5.

V5 obejmuje pełną semantykę obsługiwaną przez v4 oraz powyższe trzy człony, w tym jawną wersję protokołu. Dopuszczone neutralne reprezentacje Z są kanonicznie równoważne tylko według tej tabeli. Typowana maska jest zbiorem grup w ustalonym porządku, kolejność list intencji/kontaktów/linii pozostaje znacząca według kontraktu. Nie normalizować przez Domain.Normalize, nie przycinać tekstu, nie używać aktualnego stanu źródła zamiast wejścia i nie odtwarzać utraconych intencji z końcowego Party. Frozen payload obejmuje pełne wejście sprzed konsumpcji intencji przez odpowiedź save. RequestId nagłówka i czas odczytu statusu nie zmieniają tego wejścia.

#### 6.2.2. Wybór wersji i kolejność rozstrzygnięcia

1. Zachować auth przed kluczem, czystą własną transakcję, authorization Shared, blokadę tenant–OperationId i ponowne prawa po wait. Parse nowych członów nie może po cichu usuwać ich przed koordynatorem. Kontrola struktury tych członów nie normalizuje dawnych błędnych danych biznesowych, dla których 3D wymaga rozróżnialnej trwałej odmowy.
2. Jeśli receipt istnieje: najpierw zgodność Kind/InvoiceId, następnie obsługiwana zapisana HashVersion i **reprezentowalność całej semantyki requestu pod tą wersją**, a dopiero potem Compute według zapisanej wersji i porównanie. Nigdy nie wybierać najnowszej wersji zamiast zapisanej, nie usuwać nowych pól, aby stary hash się zgodził.
3. Różne Kind/InvoiceId albo różne reprezentowalne wejście → 409 OperationKeyReused. N lub nowsze istniejące referencje/produkty niewyrażalne pod zapisanym v1–v4 → 409 UnsupportedHashVersion, szczegół klasyfikacji PersistedProjectionCannotRepresentInput. Nieznana zapisana wersja → ten sam zachowany kod UnsupportedHashVersion, klasyfikacja UnknownStoredProjection. Żaden z tych konfliktów nie jest konfliktem RowVersion dokumentu lub sourceVersion i nie zmienia zakończonego receipt.
4. Dopiero zgodność pełnego wejścia pozwala zwrócić oryginalny Succeeded/Failed lub istniejący InProgress + osobny Current. Replay nie rozwiązuje ponownie bieżących źródeł, nie uruchamia nowych reguł gotowości, nie przelicza i nie wykonuje akcji biznesowej. Bieżące prawa nadal sprawdzane przed odpowiedzią/COMMIT odczytu. Zmiana/usunięcie dokumentu lub źródła nie przepisuje Original.
5. Jeśli receipt nie istnieje: nadal najpierw dawna ochrona klucza rezerwacji, następnie VersionFor. N → sales-invoice/v5; Z+produkty → v4; Z+same referencje → v3; Z bez tych cech → dotychczasowe v2. V1 nie jest wyborem nowego writera, choć pozostaje obsługiwane przy replay. Klient nie wybiera HashVersion ani nie może wymusić starszej projekcji. Nowa operacja przechodzi pełne U06/D03 i bieżące reguły przed biznesowym DML; wybór starej projekcji sam nie legalizuje nowego przyjęcia źródła bez dowodu.

Odmowy bramki istniejącego klucza nie tworzą nowego Failed pod tym kluczem i nie kasują/nie nadpisują oryginalnego wyniku, hasha, rezerwacji ani historii. Zachować LegacyReservationKeyRequiresReconciliation dla klucza tylko w rezerwacjach. 403/odmowa dostępu ma pierwszeństwo przed ujawnieniem wyniku. 202 po timeout blokady nie jest replay sukcesu i nie daje informacji, czy właściciel klucza wykona COMMIT; brak dirty read.

#### 6.2.3. Macierz reprezentowalności i wyników

Klasy requestu są rozłączne: **L** = Z bez referencji/produktów, **R** = Z z referencjami bez produktów, **P** = Z z produktami (także z referencjami), **N** = nowa semantyka stron z dowolnymi istniejącymi referencjami/produktami. Składnia i warunki Kind/InvoiceId oraz auth z punktów 1–3 mają pierwszeństwo. **C(v)** oznacza obliczenie pod zapisaną v i porównanie całego reprezentowanego wejścia: identyczne → oryginalny wynik; różne → OperationKeyReused. **U** = UnsupportedHashVersion bez DML/zmiany receipt. Żadna komórka C nie gwarantuje replay dowolnego requestu z tej klasy.

| Zapisana operacja / HashVersion | L (Z; brak R/P) | R (Z+references) | P (Z+products, z R lub bez) | N (protocol=1, z R/P lub bez) |
|---|---|---|---|---|
| v1 | C(v1), tylko dotychczasowe Kind 0–3; inne U | U | U | U |
| v2 | C(v2) | U | U | U |
| v3 | C(v3) | C(v3) | U | U |
| v4 | C(v4) | C(v4) | C(v4) | U |
| v5 utworzona dla N | OperationKeyReused: brak zapisanej jawnej semantyki N | OperationKeyReused | OperationKeyReused | C(v5), pełne R/P i nowe człony |
| Nieznana/nieobsługiwana zapisana wersja | U (UnknownStoredProjection) | U | U | U |
| Brak receipt, ale istnieje dawna rezerwacja klucza | LegacyReservationKeyRequiresReconciliation | Tak samo | Tak samo | Tak samo |
| Brak receipt i rezerwacji | Nowa v2, pełne bieżące warunki zapisu | Nowa v3, pełne warunki | Nowa v4, pełne warunki | Nowa v5, pełne warunki |

| ID scenariusza | Rozróżniające wejście / stan | Oczekiwany skutek i przyszły dowód |
| R01-M01 | Osobno v1/v2/v3/v4, niezmieniony dawny request; stan Succeeded i osobno Failed | Oryginalny wynik bez ponownego action/validation/source resolve, identyczny receipt/hash/historia; Current odrębny |
| R01-M02 | Każde v1–v4, dawne pola identyczne, dodane N: Select, Refresh, LinkCreated, Detach, jawna wersja 1 bez intencji lub metadata | Każdy przypadek U, także gdy końcowe Party nie zmienia wartości. Nie wolno uznać intencji za wykonaną dawnym sukcesem ani zwrócić dawnego Failed jako wyniku nowego wejścia |
| R01-M03 | Każde v1–v4, wszystkie kombinacje neutralnych missing/null/[] z §6.2.1 | C właściwej zapisanej wersji, bez fikcyjnego podniesienia do v5. Zmiana dawnego pola biznesowego nadal OperationKeyReused |
| R01-M04 | Receipt v5, to samo frozen N i osobno zmiana każdego semantycznego członu, usunięcie intencji lub przejście do Z | To samo → replay; zmiana/usunięcie → OperationKeyReused. Bez automatycznego dodania protocol=1 ze starego receipt do requestu Z |
| R01-M05 | Nowy klucz: N bez R/P, N+R, N+P, N+R+P; produkty/kopie i referencje z etapów 5–6; bezpośredni Draft i SaveApproveInput.Data | Zawsze v5, każdy nowy i stary istotny człon oraz Kind/Revision/ExpectedVersion wrappera ma rozróżniający przypadek; zachowane dosłowne wektory v1–v4 i dotychczasowe bramki |
| R01-M06 | Utrata odpowiedzi po pierwotnym COMMIT, źródło potem zmienione/usunięte; to samo wejście vs to samo OperationId+N | Identyczne historyczne wejście → Original bez aktualizacji źródła; stare receipt+N → U; ten sam v5 z innym N → OperationKeyReused. SQL potwierdza brak nowej akcji |
| R01-M07 | Równoległy ten sam klucz: Z/Z, N/N identyczne, Z/N i dwa różne N; bariera przed/po nabyciu blokady | Jeden zatwierdzony receipt i co najwyżej jeden skutek. Pierwszy skuteczny właściciel ustala zapisaną wersję/treść; drugi stosuje powyższą tabelę albo 202 przy timeout. Auth po wait, bez cichej zmiany klucza |
| R01-M08 | Kill/restart backendu i utracone potwierdzenie COMMIT przed/po commit; zachowane żądanie klienta | Ten sam OperationId i frozen input; przy braku commit działa ścieżka nowa, po commit właściwy replay. Żaden timeout/404 nie jest dowodem rollbacku. Końcowy SQL/receipt/replay wszystkich operacji |
| R01-M09 | Nieznana wersja, inne Kind/InvoiceId, klucz tylko rezerwacji, cofnięte prawa, niedostępny Current lub InProgress online | Zachowane istniejące odmowy i pierwszeństwo auth; oryginalna rezerwacja i wynik nietknięte. InProgress zwracany jako trwanie, nie sukces |
| R01-M10 | Malformed nowe człony, duplicate JSON, przyszły protocolVersion i próba jawnego wyboru HashVersion klienta | 400/409 jak §6.2.1, żadnego fallback lub usuwania pól. Niezależne próby typed i HTTP wykrywają zgubienie pola w mapperze przed bramką |

Macierz jest iloczynem tabel reprezentowalności, presence, statusów i scenariuszy, z wykluczeniem nieistniejących kombinacji (np. v1 z nowym Kind). Rodziny **T7-B5/C3/H1/I3/I5/J3** obejmują wszystkie rozróżnienia, nie tylko VersionFor. Negatywne próby HTTP mają sprawdzać SQL biznesu, receipt, rezerwacje i historię przed/po. Nie zwiększa to automatycznie liczby rejestracji baseline.

### 6.3. R03 — reguły gotowości, snapshoty i e-mail

Oddzielne osie wersji: **HashVersion sales-invoice/v1–v5** opisuje semantyczne wejście operacji; **ProjectionVersion fa3-model-v1–v3**, a dla nowo utrwalanych metadanych stron **fa3-model-v4**, opisuje zamrożone dane/capture/disclosure; **RulesVersion issuance-v3** opisuje nowy zestaw reguł gotowości z kontrolą e-mail. CalculationVersion pozostaje sales-v4, a istniejący ModelVersion nie jest zastępowany żadną z tych etykiet. Nowy hash lub nowa projekcja danych nie podnosi sam wersji reguł. Snapshot z nowego zatwierdzenia może mieć dawną projekcję danych i issuance-v3, jeżeli nie zawiera nowych metadanych stron.

**Reguła EmailFormat-v1 w issuance-v3:** dla nie-null Email ocenić na kopii wartość według lokalnego [TAdresEmail](analysis/fa3-sources/ElementarneTypyDanych_v10-0E.xsd): semantyka xsd:token (XML whitespace collapse wyłącznie w widoku walidacji), min 3/max 255 i zamrożony wzorzec `(.)+@(.)+`. Nie zastępować go arbitralnym RFC/DNS/MX, liczbą znaków @ lub wymogiem domeny z kropką. Dotychczasowy limit strukturalny surowego pola 255 i kontrola znaków XML nadal obowiązują. Null oznacza brak opcjonalnego e-mail, jawny pusty tekst nie jest automatycznie null. Przykłady rozróżniające: a@b poprawne, abc/a@/@b/pusty tekst niepoprawne; telefon, GLN i EORI bez nowych reguł. Nic nie przycina, nie zmienia wielkości liter, nie sortuje kontaktów i nie przepisuje zapisanego tekstu; widok walidacji nie jest normalizacją danych.

| ID / sytuacja | Zapis/odczyt danych | Diagnoza gotowości i wersja |
|---|---|---|
| R03-V01: dawny snapshot zatwierdzenia, także historyczny e-mail niespełniający EmailFormat-v1 | Nie zmieniać bajtów, kontaktów, RulesVersion, aktora/czasu; reader zachowuje dotychczasowy zamrożony kontrakt. Null/inna historycznie odczytywana etykieta nie staje się issuance-v3 i nie otrzymuje fikcyjnej historii | Nie uruchamiać bieżącego walidatora podczas GET/historii/compare, nie cofać zatwierdzenia i nie blokować już wydanego dokumentu z powodu nowej reguły |
| R03-V02: zwykły GET/PUT starego Draft z niezmienionymi kontaktami, w tym invalid e-mail | GET zachowuje; PUT w dotychczasowych technicznych granicach dopuszczony. Sam nowy format e-mail nie wymusza korekty, null ani usunięcia. Brak automatycznej migracji kontaktów | Jawne sprawdzenie bieżącej gotowości używa issuance-v3 i może wskazać InvalidEmailFormat. Nie jest to odmowa dozwolonego save Draft |
| R03-V03: świadoma edycja kontaktów w Draft, także na niepoprawny format | Zachować raw/invalid i kolejność; save dopuszczony przy dotychczasowej poprawności strukturalnej. Dopiero jawne wyczyszczenie przez użytkownika zmienia Email na null; brak obcinania wartości przy granicy | Lokalne wskazanie i backendowa gotowość issuance-v3, cel party.contacts[index].email. InvalidEmailFormat jest błędem technicznego formatu dla gotowości, bez wniosków podatkowych |
| R03-V04: Select/Refresh źródła wnosi kontakty | Jawnie wybrana grupa, diff/utrata/cancel według D03/U07; kopiować dokładne wartości, bez "naprawy" e-mail. Nie zaznaczać Contacts automatycznie dla usunięcia problemu | Taka sama bieżąca reguła w validate-draft; niewybrane stare kontakty nadal podlegają ocenie gotowości, ale nie są modyfikowane |
| R03-V05: nowe dane profilu/katalogu C05 lub świadomie przesłana nowa lista Contacts | Jako nowe opcjonalne dane źródła: struktura 0..3, 255/16 i EmailFormat-v1 dla podanych e-mail; błędna nowa wartość → 400 InvalidEmailFormat, atomowo bez zapisu. Brak pola w legacy PUT zachowuje całą listę bez ponownej walidacji niezmienionego historycznego tekstu jako nowego inputu; present lista zastępuje całość i jest walidowana | Source form/API wspólna czysta reguła formatu, bez podatkowej gotowości/approval źródła. Nie dodawać obowiązkowego e-mail; null dozwolone, []/null kolekcji jawnie czyści według §4 |
| R03-V06: walidacja nowego/niezapisanego/zmienionego formularza | Brak SaveChanges/nowego snapshotu/historii/receipt/wersji dokumentu, dane z requestu i bieżąca rewizja | Response identyfikuje issuance-v3; każdy kontakt wszystkich obsługiwanych ról ma indeksowany cel. Stara odpowiedź nie oznacza nowej rewizji jako sprawdzonej |
| R03-V07: nowe zatwierdzenie, także po unapprove starego dokumentu | Nowy snapshot tylko po rzeczywistym przejściu nowego wspólnego walidatora; stary approval pozostaje. Writer bez dostarczonego wyniku także waliduje, a supplied result musi pochodzić z tego samego zestawu reguł/payloadu | Każdy nowy approval capture ma issuance-v3, nawet bez kontaktów; e-mail niepoprawny → gotowość false/ValidationFailed bez nowego approval, poprawny lub null nie blokuje. Bez wyjątku grandfather dla nowego zatwierdzenia |
| R03-V08: replay zakończonego sukcesu lub trwałej odmowy sprzed nowej reguły | Najpierw pełna tożsamość wejścia z R01; identyczny request zwraca Original bez ponownej walidacji i bez zamiany RulesVersion. Zmieniony kontakt pod tym samym kluczem nie jest identycznym requestem | Historyczny wynik nie staje się nowym approval issuance-v3. Nowy świadomy klucz przechodzi bieżące reguły, z zachowaniem tożsamości/rezerwacji 3D |
| R03-V09: Approved/Issued i odczyt używany przez numerację/istniejący proces | Historyczny snapshot/porównanie pozostają w swoim kontrakcie, nie odświeżać źródeł i nie przeliczać/regulować danych. Brak implementacji procesu issue w 7 | Nie żądać spełnienia issuance-v3 jako warunku samego odczytu ważnego starego zatwierdzenia; przyszłe procesy respektują zachowany zatwierdzony stan |

Reader nadal sprawdza zamrożoną strukturę, tożsamość i zależności arytmetyczne, bez wywołania aktualnego IssuanceValidator. Dla nowo oznaczonego issuance-v3 dodatkowo sprawdza EmailFormat-v1 wyłącznie zamrożoną czystą regułą tej wersji, nigdy zestawem "latest"; nie wolno pod jej pozorem reinterpretować v1/v2 lub dotychczas odczytywanego null/nieznanego oznaczenia. Przyszłe RulesVersion wymagają własnej gałęzi i dowodów. Nie tworzyć uniwersalnego silnika wersjonowanej walidacji.

| Kombinacja projekcji i reguł | Zgodność odczytu / nowy writer |
|---|---|
| Historyczna fa3-model-v1/v2/v3 + dawna RulesVersion, również dotychczas odczytywane null/inna etykieta | Dawny odczyt struktury/arytmetyki bez EmailFormat-v1; zachować nieznane oznaczenie jako informację, nie dowód najnowszej gotowości. Nowy writer nie nadaje takich etykiet |
| fa3-model-v1/v2/v3 + issuance-v3 | Dopuszczone dla nowego approval bez nowych metadanych stron, po faktycznej walidacji v3; zamrożona reguła v3 nie jest latest |
| Nowa fa3-model-v4 + issuance-v3 | Dopuszczona nowa projekcja danych z jawnym capture/readerem/disclosure metadanych; pozostałe niezmienne struktury zachowane |
| Nowa fa3-model-v4 + stara/null/nieobsługiwana RulesVersion albo nieobsługiwana nowa projekcja | Nie generować przez writer; czytnik odmawia niezgodnego **nowego** formatu zgodnie z kontraktem SnapshotInvalid/SnapshotIncomplete. Nie rozszerzać tej odmowy na wcześniej odczytywane historyczne kombinacje |

Porównanie zatwierdzonego snapshotu z agregatem nadal porównuje dane/wyniki we właściwym zamrożonym kontrakcie, nie bieżącą gotowość. Jeśli stary format nie obejmuje nowych metadanych stron, nie wolno uznać aktywnych nowych metadanych bieżącego agregatu za neutralne przez samo usunięcie ich z porównania. Historyczny brak pozostaje brakiem; nowa semantyczna zmiana nie może podszyć się pod niezmienny zatwierdzony stan. Wymagać osobnej asercji reader/capture/comparison, analogicznie do bramki R01, bez przepisywania starego JSON.

W **7A** dostarczyć zamrożony helper EmailFormat-v1 dla nowych kontaktów; **7B** współdzieli go dla C05 (krawędź 7A→7B). **7G** wiąże go z nowym identyfikatorem issuance-v3, wspólną gotowością/capture i odpowiedzią rulesVersion, bez odwróconej zależności źródeł od UI 7G. **7I** sprawdza stare snapshoty i nowy approval w realnym SQL. Rozwinąć **T7-G5/I3/I5/J3**, a istniejącą asercję stałej issuance-v2 w SalesInvoiceSnapshotTests rozdzielić: nowe capture oczekuje issuance-v3, zamrożony dawny fixture nadal issuance-v2. Zachować pozostałe cele/asercje i liczbę dotychczasowych rejestracji; nie wystarczy podmiana tekstu stałej w teście. To techniczne doprecyzowanie przyjętej walidacji gotowości, bez nowej decyzji o retroaktywnej zmianie historii.

## 7. Macierz uprawnień

| Operacja | Warunek aktualny | Szczególna granica |
|---|---|---|
| Odczyt profilu | Członkostwo/aktywny tenant i SellerProfile.Manage **lub** SalesInvoices.Read | Manage bez Read pozwala na profil, nie na faktury |
| Zapis profilu | SellerProfile.Manage | Admin domyślnie Allow, User domyślnie nie; delegowanie/nadpisania jak istniejący model. EditDraft nie daje Manage |
| Zarządzanie grantami | Dotychczasowe Tenant.PermissionsManage / administrator | Nie wynika z samego Manage profilu |
| Ręczna praca i walidacja Draft | SalesInvoices.Read + EditDraft i dozwolony Draft; GET read-only według Read | Brak profilu lub Products.Read nie blokuje zachowanych danych i ręcznej pracy |
| Select/Refresh/LinkCreated na fakturze | Read+EditDraft, źródło w tym tenancie; LinkCreated z potwierdzonym rezultatem i aktualnym kontekstem | Brak uprawnienia zarządzania profilem do samego użycia źródła; bez zapisu źródła |
| Katalog kontrahentów i jego create/update | Bieżący dostęp do tenanta, dotychczasowe zasady kartoteki | Bez Contractors.Write; nowe pola nie zmieniają tej polityki |
| Status/replay create kontrahenta | Inicjator + bieżący dostęp i wymagania operacji | Inna osoba może czytać/użyć kontrahenta, nie cudzy rekord operacji |
| Status/replay operacji faktur | Dotychczasowe prawa Read/komendy | Bez nowego ograniczenia faktur do inicjatora |
| Produkty | Dotychczasowe niezależne Products.Read/Write/ChangeActiveStatus | Nowe pola stron/akcyza nie nadają praw produktów |

Każda odmowa i revocation w kontrolowanych oknach są w macierzy testów; disabled przycisku nie zastępuje kontroli serwera. Utrata sesji/członkostwa respektuje istniejące zasady bezpieczeństwa mimo dirty.

## 8. Persystencja i migracje planowane

| Obszar | Projekt techniczny do realizacji po osobnym zleceniu |
|---|---|
| M7-A: profil | TenantSellerProfiles: PK/FK TenantId, typowany Data w wersjonowanym formacie, RowVersion 8B, audit aktora/czasu. NIP odczytywany z TaxEntity, nie dowolnie zapisywana kopia. Brak profili/adresów tworzonych przez migrację |
| M7-B1: pełny katalog | RowVersion korzenia Contractor; ContractorsData: nullable otherTaxCountryCode/Eori, nullable typowane CorrespondenceAddress i Contacts w wersjonowanym JSON; AddressesData: nullable Gln dla RegisteredOffice. Kanoniczny odczyt Contacts null → [] jako brak danych, bez przypisywania historycznego pochodzenia. Każda rzeczywista zmiana części agregatu wymusza UPDATE korzenia w tej samej transakcji |
| M7-B2: operacje | ContractorCreateOperations, typowany wynik/klucz/inicjator/projekcja; tenantowy związek rezultatu z kontrahentem, nie z fakturą. Unique i CHECK wyników, niezmienność po zakończeniu. W razie potrzeby tenantowy klucz alternatywny Contractor(TenantId,Id) dla FK |
| M7-C: źródła stron | Nullable typowane metadane per rola/grupa, ID/wersja źródła i kontrolowany baseline, nowe dopuszczalne formaty historii/capture. Stare null metadanych i stare treści snapshotów bez backfill |

To logiczne zmiany, nie utworzone klasy EF ani ustalona liczba plików. Zachować istniejące 25 metadanych migracji AppDbContext i ich pliki. Nowe kolumny/JSON opcjonalne, bez usuwania dotychczasowych danych, resetu liczników lub nadpisania archiwów. Nie dublować istniejących Party/IssuePlace/ExciseAmount faktury. Down po użyciu nowych danych/rezultatów/formatów musi odmówić ich utraty; rollback wymaga sprawdzonego restore/roll-forward i zgodnych binariów, nie samego usunięcia kolumn.

### 8.1. Kolejność zasobów i granice transakcji

| Ścieżka | Kolejność i właściciel transakcji |
|---|---|
| Komenda faktury | Tenant authorization Shared → istniejący invoice-operation key → invoice/header → wymagane serie/liczniki → istniejące źródła VAT/katalog/produkty → źródła stron w ustalonej kolejności typu/ID → DML. Nowe źródła zadeklarować przed DML, istniejąca kolejność faktur/serii zachowana |
| Zwykły PUT faktury | Taka sama ochrona dokumentu/źródeł, bez fikcyjnego rejestru replay PUT. Weryfikacja intencji i Version przed stagingiem; źródła utrwalonych niezmienionych grup nie stają się nowym refreshem |
| Create kontrahenta | Własna czysta chroniona transakcja: authorization Shared → contractor-operation key → właściwy contractor source key Exclusive → savepoint → staging całego agregatu i wyniku → ponowna autoryzacja → jeden COMMIT. Bez blokady faktury |
| Legacy/create/update kontrahenta | Własna chroniona transakcja lub staging w rozpoznanej transakcji koordynatora; authorization → contractor key Exclusive → odczyt aktualnego agregatu/merge presence → DML/root touch → prawa/COMMIT. Bez niekontrolowanego rodzica i zagnieżdżonego BeginTransaction |
| Profil | Authorization Shared → źródło tożsamości/tenantowego profilu w stałej kolejności → profile key Exclusive → expectedVersion → DML/COMMIT. Nie przechodzi potem do blokady faktury. Brak wiersza profilu również chroniony przed wyścigiem create |
| Compare/resolve/validation | Krótki chroniony read, źródła Shared w kolejności profilu/kontrahenta i ID, bez DML. Powrót response kończy transakcję; dialog nie utrzymuje ochrony. Odczyt źródła tożsamości NIP musi być spójny z kontrolowanym źródłem profilu |

Kolejność profilu przed kontrahentem i GUID w porządku ustalonym przez istniejące OrderIds; żaden writer źródła po jego blokadzie nie sięga po fakturę. Bez globalnego Exclusive całego tenanta, konwersji Shared→Exclusive lub dopisywania źródeł po pierwszym DML. Ochrona fizycznego root/token i spójnego odczytu dzieci obejmuje wszystkie normalne ścieżki, również legacy bez expectedVersion. Samo odczytanie i ponowne wysłanie Version przez klienta nie chroni dwóch osobnych zapytań do danych/adresów.

## 9. Migracja, rollout i historia

1. Przyszłe wykonanie utrwala kandydata, stare formaty i jawne oczekiwania testów; nie rusza bazy roboczej w ramach tej sesji.
2. Na własnych syntetycznych bazach: świeża instalacja i upgrade z referencji, stare Draft/Approved/kartoteki/rejestry, mapowanie null nowych pól i kontrola model↔migracje. Nowy techniczny token korzenia nie tworzy historii źródeł faktur.
3. Przed rzeczywistym rollout zaplanować zatrzymanie/odcięcie wszystkich starych writerów: API/instancji/zadań korzystających ze starego protokołu; nowe UI i serwer wdrażane jako zgodny zestaw. Nie zakładać rolling deployment ze starym writerem ignorującym nowe pola i locki.
4. Po osobnej autoryzacji przyszłego wdrożenia zastosować nowe migracje i zgodne binaria; kontrolowane smoke/stan bazy według procedury. Ten dokument nie upoważnia do wykonania tych działań teraz.
5. Starszy **request do nowego serwera** pozostaje obsługiwany zgodnie z presence/ochroną; starszy **serwer** nie jest dopuszczalnym writerem. Nie obiecywać pełnej zgodności dowolnych ręcznych legacy podmian sprzedawcy z U06.
6. Stare GET/approval/replay bez przeliczeń i dopisywania profilu. Kompletna stara strona bez profilu: informacja nieblokująca; niekompletna nadal ma dotychczasowe braki. Nowe intencje → sales-invoice/v5, ale dopiero po bramce reprezentowalności przy istniejącym kluczu (§6.2); stare hashe/capture dispatch według zapisanej wersji. Nowe reguły mają odrębne issuance-v3 (§6.3), nie zmieniają RulesVersion starego approval.
7. Restore/roll-forward sprawdzić przed dopuszczeniem rollout; po zapisaniu nowych danych stary program lub Down mogą być niebezpieczne. Brak deklaracji wykonanej kopii zewnętrznej lub migracji live.

## 10. Zależności i materiał 7.0–7J

7.0 przygotowuje ten rejestr i kontrakty. **7A** profil/prawo; **7B** pełne U03-B, tokeny i wspólne jądro/rejestr kontrahenta; **7C** wszystkie grupy źródeł/legacy/presence; **7D** pola, akcyza, daty i identyfikacja; **7E** pełny prefill/create/link; **7F** kolejność/panele; **7G** walidacja current; **7H** ustalanie wyników; **7I** integracja/regresja/upgrade/pomiary; **7J** niezależny audyt/reaudyt i osobna decyzja właściciela.

Zależności: 7.0→7A/7D/7F; 7A→7B (zamrożona reguła nowych kontaktów); 7A+7B→7C; 7B+7C+7D→7E; 7A+7C+7D→7G; 7B+7C+7E→7H; wszystkie 7A–7H→7I→7J. U03-B jest obowiązkową zależnością każdego nowego mapowania i testów przekrojowych, a nie rozszerzeniem do późniejszego wyboru.

Plan utrzymuje K7-01–K7-20 i macierz decyzja–pakiet–T7–A7/K7. W szczególności obowiązkowe: kompletne round-trip nowych danych, starszy PUT pomijający wszystkie/podzbiór nowych pól, explicit null/[]/rodzic usuwany, wszystkie 64/32 maski, 36/16 przejść, wybór 0/1/wiele numerów, null/0 akcyzy w jednym dialogu waluty, 10 000 linii, concurrency/CSRF/revoke i dwa okna niepewnego COMMIT. Nie ma implementacji tych prób w zadaniu dokumentacyjnym.

## 11. Kryteria niezależnej weryfikacji dokumentacji 7.0

- 18/18 decyzji D01–D10/U01–U07/GUS-01 ma wiążący wybór i odwzorowanie w A/P/C/raporcie. Brak dawnych otwartych wariantów lub założeń o nieposiadaniu U03-B.
- Zamknięte listy pól, limity, własność grup, Select/Refresh/LinkCreated i ochrona legacy są wzajemnie zgodne. Rozróżnienie missing/null/pustej kolekcji i usunięcia rodzica jest jednoznaczne, także na granicy API→command→repository.
- Macierz uprawnień dowodzi niezależności Manage/Read, ograniczenia nowych operacji kontrahenta do inicjatora i braku zmiany polityki faktur. Nie powstaje Contractors.Write.
- 7B ma osobny, szczegółowy zakres audytu jądra: stare storage/hash/FK, autoryzacja przed replay, namespace kluczy, savepoint, known failure, restart/kill, COMMIT przed/po utracie odpowiedzi, foreign transaction i guardy kolejności. Produkt pozostaje poza ekstrakcją.
- R01: każda komórka §6.2, osobno v1/v2/v3/v4+N i replay starych Success/Failed, neutralne missing/null/[], v5+produkty/referencje, ingress bez zgubionych członów i zachowany receipt. Nie wystarczy dodatni VersionFor lub zachowane stare wektory.
- R02: P01–P16/L01–L09 oraz GUS-I/K/F/U/N mają jednoznaczne skutki, w tym same/different/ambiguous, presence, link/meta, cancel i najnowsza generacja żądania. GUS-01 A zaakceptowane z UX; AddAndInsert nie staje się LinkCreated. Wymagać samodzielnych kontrprzykładów T7-C5 i rzeczywistego SQL, nie tylko disabled przycisku.
- R03: odrębne osie HashVersion/ProjectionVersion/RulesVersion i R03-V01–V09, stary frozen fixture v2 oraz nowy approval v3 po rzeczywistym sprawdzeniu; zwykły save Draft i odczyt starego snapshotu bez retroaktywności. O01: źródłowość zapisu Seller wykazywana 7C/7I, nie samym profilem 7A.
- Migracje/rollout nie wymagają backfill historii, mieszanych starych writerów lub automatycznego rebind. Nowe formaty są jawne; Down nie usuwa użytych danych.
- Wszystkie K7 i wymagania testów mają przyszły dowód w planie, bez przedstawiania obecnych kontroli dokumentacji jako regresji/aplikacji lub niezależnego audytu.

To lista do odrębnego audytu planu, nie wykonany raport niezależnego audytora i nie formalny protokół odbioru 7.0.

## 12. Ryzyka, dług i punkt zatrzymania

Największe ryzyka: wspólny TaxEntity, utrata nowych pól przez legacy DTO/defaulty/usunięcie adresu, pozorna wersja niewykrywająca zmian dzieci, regresja wspólnego jądra i historycznego replay, fałszywy wynik PUT po timeout, akcyza doliczona do ceny lub pominięte zero przy zmianie waluty, przepisanie kontaktów poprzedniego nabywcy. Plan ma przypisane negatywne próby, końcowe kontrole SQL/replay i niezależne audyty; statyczna dokumentacja nie dowodzi poprawności przyszłego wykonania ani produkcyjnego SLA.

**S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają Low otwarte**, z niezmienionymi warunkami wznowienia w [OpenFindings](OpenFindings.md). **4B-B Deferred; WPF poza rozwojem i obowiązkową regresją.** Nie zamykać ich na podstawie planu. Pierwsze 402/409, dodatkowe E9 26/38 i ograniczenia archiwizacji pozostają; czysty klon nie zawiera surowych dowodów, zewnętrznej kopii nie wykonano.

Etap 10 nie otrzyma do ponownego wykonania pól świadomie przeniesionych do 7; ExciseRefund i pozostałe kwalifikacje nadal w 10. Etapy 8/9/11–17 zachowują kursy/banki/rozrachunki, autosave/lease/auto-merge, XML/PDF i procesy wystawiania/tryby. Aplikacja nie interpretuje prawa podatkowego ani nie podejmuje wyborów VAT za użytkownika.

**Stan przekazania po GUS-01:** R01–R03 poprawione dokumentacyjnie i przekazane do niezależnego reaudytu; 18/18 decyzji wiążących, bez nowej nierozstrzygniętej decyzji. Nie ogłasza się formalnego zamknięcia ustaleń lub akceptacji planu/7.0. Zaktualizowano wyłącznie A/P/C i raport poprawek; audyt/historia bez zmian. Bez kodu/testów/migracji/bazy/buildów/regresji, zmiany baseline, commita/push. Praca zatrzymana do decyzji właściciela.
