# Niezależny audyt końcowy etapu 5 — 2026-12-13

## Rekomendacja

**Etap 5 wymaga poprawek i obecnie nie jest gotowy do formalnego odbioru.**

Potwierdzono **0 Critical, 0 High, 3 Medium i 1 Low**. Dwa problemy dotyczą kontraktu historycznych snapshotów, jeden utraty niezapisanych zmian ustawień, a jeden walidacji odpowiedzi API w rzeczywistej ścieżce React. Akceptacja funkcjonalna i UX właściciela pozostaje odnotowanym faktem; nie zastępuje technicznego usunięcia wykazanych usterek.

Osobno ujawniono powtarzalne niepowodzenie testu natywnego fokusu WPF, **nieobjęte wyjątkiem sześciu testów schowka**. Nie ustalono związku z kodem etapu 5 ani przyczyny środowiskowej. Nie rozszerzam zaakceptowanego wyjątku i nie deklaruję ponownego potwierdzenia wszystkich 243 pozostałych testów WPF.

Nie implementowano poprawek. Nie wykonano commita/push, migracji ani publikacji roboczej bazy, wywołań live KSeF/GUS ani prac etapu 6. Jedynym trwałym plikiem dodanym przez audyt jest niniejszy raport. Tymczasowe testy audytowe usunięto z drzewa po zachowaniu źródeł i wyników poza repozytorium.

## 1. Stan i zakres repozytorium

- Gałąź `master`, HEAD **4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d**, formalnie zaakceptowany etap 4. Staging pusty; HEAD nie zmieniono.
- Na wejściu **44 zmodyfikowane pliki śledzone i 45 nieśledzonych plików**, łącznie 89. Rozpatrzono również nieśledzone źródła: samo `git diff` nie obejmuje większości implementacji katalogu i trzech nowych migracji.
- Zakres: domena i kontrakty referencji; publikator/czytnik/SQL; resolver i preferencje; migracje/konfiguracja EF; create/update/hash/replay/snapshoty zatwierdzenia i historii; API/uprawnienia; formularz React, szczegóły i nawigacja; dane/generator offline; testy i dokumentacja.
- Dodatkowe zastane zmiany: `.gitattributes` utrwala bajty oficjalnych XML/XSD na potrzeby SHA-256; `XKsef.slnLaunch` usuwa automatyczny start WPF z jednego profilu. Nie zmieniono ich podczas audytu. Rozwój WPF pozostaje wstrzymany, co nie zwalnia z oceny jego testów.
- Nie ma zmian algorytmów kalkulatorów ani wersji pakietów npm/.NET w tym zakresie. Dodane zasoby i zależności DI oceniono razem z faktycznymi ścieżkami ich użycia.
- Manifest wejściowy z hashami wszystkich 89 plików: `%TEMP%/xksef-stage5-audit-20261213/input-hashes.json`; pełna lista wejściowa: `input-status.txt`, diff śledzonych: `input.diff`. Końcowa kontrola porównuje pierwotne pliki bajtowo, niezależnie od testów.

Przeczytano AGENTS, aktualny kontekst i obowiązujące fragmenty specyfikacji/planu, ReferenceData5A, VatConfigurationStage5 oraz Stage5Regression20261213. Starsze opisy silnika prawnego i nierozpoczętych 5B–5D rozpoznano jako historię, zgodnie z późniejszym zleceniem zintegrowanego etapu 5. Podział na pakiety pozostaje techniczny.

## 2. Potwierdzone ustalenia

### S5-AUD-01 — Medium: odziedziczona podstawa otrzymuje wersję katalogu, z którego nie pochodzi jej treść

**Lokalizacja:** `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs:63`, `:80`, `:102`, `:111`; model preferencji `XKsef.Domain/ReferenceData/VatPreferences.cs:6`.

**Naruszone wymaganie:** B2 — prawdziwe pochodzenie i wersja utrwalonej podstawy, bez odtwarzania historycznych danych z aktualnej konfiguracji. Nie dotyczy oceny prawnej treści.

**Scenariusz i reprodukcja:**

1. Administrator wybiera firmową domyślną podstawę z katalogu, przez jej `ExemptionId`.
2. Zapis preferencji rozwiązuje ID do rodzaju/tekstu i zapisuje je w `SettingsJson`, lecz nie zachowuje wersji źródłowego wpisu.
3. W izolowanej bazie publikowane jest kolejne poprawne wydanie z tym samym ID podstawy i inną treścią.
4. Powstaje **nowa** faktura z `zw` i `ExemptionMode = Inherit`.
5. Resolver bierze treść z zapisanych preferencji, ale funkcja `Snapshot` zawsze wpisuje bieżące `p.Sequence/p.Version`. Wartość nie odpowiada definicji wskazanej wersją i ID.

**Dowód:** własny test API/SQL `IndependentStage5Audit_CatalogBasisSnapshotNamesTheEditionContainingItsText` zakończył się niepowodzeniem: wydanie wskazuje `AUDIT updated catalog basis`, a nowa faktura przechowuje wcześniejsze `Art. 113 ust. 1 ...`. Test dopuszczał zarówno rzeczywiste przypięcie starej wersji, jak i zgodne rozstrzygnięcie nowej; wykrył niespójne połączenie. Create/SQL i ponowny odczyt zwróciły sukces, czyli błąd nie ogranicza się do prezentacji. Artefakt: `audit-targeted.trx`.

**Konsekwencja:** nie da się wiarygodnie odtworzyć pochodzenia podstawy z utrwalonego `Version + EntryId + Value`. Zatwierdzenie może utrwalić tę sprzeczność. Nie wykazano zmiany kwot ani nadpisania starej faktury.

**Minimalna poprawka:** utrwalać źródłową wersję/sekwencję przy wyborze katalogowej podstawy w ustawieniach i używać jej przy dziedziczeniu, albo konsekwentnie rozstrzygać aktualną definicję dla nowego wyboru. Nie łączyć starej treści z nowym źródłem. Dodać regresję publikacja → dziedziczenie → zapis/odczyt/approve/replay. Można wykorzystać istniejące `SettingsJson`; nie wymaga to nowej warstwy architektonicznej ani modyfikacji zastosowanej migracji. Zachować stare dokumenty i nie uzupełniać domyślnie nieznanej historii.

### S5-AUD-02 — Medium: snapshoty VAT i waluty nie zawierają wymaganych technicznych wartości

**Lokalizacja:** `XKsef.Domain/ReferenceData/VatPreferences.cs:5`; `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs:85`, `:97`; `xKsef.Contracts/ReferenceData/VatSettingsContracts.cs:6`.

**Naruszone wymaganie:** specyfikacja §28 B2, `docs/SalesInvoiceFunctionalSpecification.md:2097`, oraz 5B planu: niezależny snapshot wartości, a nie sam kod i referencja do wydania. Późniejsze uproszczenie usuwa okresy/rewalidację prawa; nie usuwa nazwy, symbolu i minor units waluty ani technicznego opisu/znaczenia VAT. Nie żądam przywrócenia żadnych danych interpretacji prawa.

**Scenariusz:** nowa zwykła faktura w PLN z VAT 23. `CurrencyReference.Value` wynosi tylko `PLN`, a `VatReference.Value` tylko `23`. Pozostałe pola referencji to Sequence, Version, EntryId i Origin. Nie utrwalono nazwy/symbolu/minor units waluty ani opisu i kwalifikacji VAT w samym snapshotcie. Zmiana opisu/nazwy w kolejnym wydaniu nie daje dokumentowi niezależnej starej treści; konieczne byłoby ponowne sięganie do katalogu historycznego lub stałych programu.

**Dowód:** dwa własne testy API/SQL `IndependentStage5Audit_SnapshotsContainRequiredTechnicalFields`: `Missing required MinorUnits; persisted Value=PLN` oraz `Missing required Description; persisted Value=23`. Artefakt: `audit-snapshot-completeness.trx`. Rekordy domenowe, DTO i zapis potwierdzają brak tych pól; mapper nie przenosi ich w inne pola snapshotu referencyjnego.

**Konsekwencja:** niepełne wykonanie B2 i zależność metadanych historycznych od dodatkowego odczytu. Kwoty, kod VAT i kod waluty pozostają zachowane; nie wykazano błędu arytmetycznego. Niezmienność tabel katalogu ogranicza skutki, ale nie zastępuje zaakceptowanego wymogu niezależnego snapshotu.

**Minimalna poprawka:** kopiować wymagane techniczne wartości wybranej definicji VAT/waluty do istniejącego zapisu snapshotu, z rozpoznawalnym formatem i zachowaniem odczytu dotychczasowych krótkich referencji. Dodać test zmiany opisu/nazwy w nowej publikacji i samodzielnego odczytu starego dokumentu. Bez dopisywania okresów prawa, backfill istniejących danych, zmiany algorytmów czy edycji zastosowanych migracji.

### S5-AUD-03 — Medium: zapis jednego panelu kasuje niezapisane zmiany w drugim

**Lokalizacja:** `xKsef.Web/src/features/referenceData/VatSettingsPage.tsx:19`.

**Naruszone wymaganie:** bezpieczna edycja ustawień firmy/użytkownika i ochrona edycji przed utratą; zaakceptowanie układu dwóch paneli nie oznacza zatwierdzenia milczącego odrzucania zmian.

**Reprodukcja w UI:**

1. Administrator otwiera Ustawienia → VAT.
2. W panelu firmy odznacza dostępność VAT 8, lecz jeszcze nie zapisuje firmy.
3. W swoim panelu wybiera domyślny VAT 5 i naciska „Zapisz moje preferencje”.
4. Po udanym zapisie checkbox VAT 8 w panelu firmy wraca do zaznaczenia, bez ostrzeżenia i bez zapisu tej zmiany.

**Dowód:** własny Playwright `independent audit: saving own preferences retains unsaved company settings`: `Expected: not checked; Received: checked`. Odpowiedź PUT odpowiada kontraktowi rzeczywistego API: zaktualizowany użytkownik i niezmieniona konfiguracja firmy. Funkcja `save` bezwarunkowo wykonuje zarówno `setCompany(d.company ?? {})`, jak i `setOwn(d.user ?? {})`, niezależnie od zapisywanego panelu. To samo źródło problemu dotyczy przeciwnego kierunku; niezależnie odtworzono zapis preferencji użytkownika. Artefakty: `playwright-audit-final.json`, `pw-artifacts/...40cc5.../error-context.md`.

**Konsekwencja:** utrata niezapisanej konfiguracji i możliwość błędnego przekonania, że zmiana dostępności pozostała przygotowana do zapisu. Nie jest to nadpisanie już zatwierdzonej konfiguracji SQL ani wyciek między firmami.

**Minimalna poprawka:** aktualizować po odpowiedzi stan zapisanego panelu, a stan drugiego zachowywać, jeśli jest edytowany; oddzielić bazowe dane/version od lokalnej edycji w istniejącym komponencie. Ewentualne odrzucenie wymaga jawnego działania. Testować oba kierunki, reset i konflikt 409. Nie przebudowywać ekranu ani globalnej architektury stanu.

### S5-AUD-04 — Low: rzeczywisty klient ustawień omija walidację kontraktu katalogu

**Lokalizacja:** `xKsef.Web/src/features/referenceData/VatSettingsClient.ts:8`, `:9`; `VatSettingsPage.tsx:14`, `:25`. Dla porównania: `ReferenceCatalogClient.ts:43` posiada walidację, ale w kodzie produkcyjnym pozostałych modułów jest importowany wyłącznie jego typ, nie jest wywoływany ten czytnik.

**Naruszone wymaganie:** techniczna walidacja DTO, bezpieczna obsługa błędnego/niedostępnego katalogu i kontrolowany stan błędu React.

**Reprodukcja:** zwrócić dla GET `/api/vat-settings` HTTP 200 z poprawnym JSON-em i `catalog: null`. `ApiClient` sprawdza typ odpowiedzi JSON, ale nie kształt tej domeny. Typ generyczny TypeScript nie weryfikuje runtime. Komponent przyjmuje dane i próbuje wykonać `data.catalog.vatRates.map(...)`.

**Dowód:** trzy własne Vitest dla `null`, `{}` i `{catalog:null}` oczekiwały odrzucenia; wszystkie ujawniły spełnioną obietnicę. Własny Playwright `independent audit: malformed settings JSON produces a controlled error` pokazał domyślny ekran błędu routera z `TypeError: Cannot read properties of null (reading 'vatRates')`, bez oczekiwanego kontrolowanego `role=alert`. Artefakty: `react-audit.json`, `playwright-audit-final.json`, `pw-artifacts/...52e30.../error-context.md`.

**Konsekwencja:** przy niezgodnej odpowiedzi API ekran aplikacji jest zastępowany stroną błędu zamiast czytelnej odmowy. Nie wykazano, że prawidłowy serwer obecnie sam generuje taki payload; dlatego Low, nie luka autoryzacji lub uszkodzenie finansów. Obsługa nie-JSON/niepowodzeń HTTP w bazowym kliencie działa i nie jest przedmiotem ustalenia.

**Minimalna poprawka:** zweryfikować pełny `VatSettings` oraz osadzony katalog przed zmianą stanu, przy GET i odpowiedziach PUT, wykorzystując istniejącą techniczną walidację. Zwracać rozpoznawalny błąd kontraktu do obecnej obsługi błędów. Sprawdzić również nowe pola katalogowe `form-options`; nie dodawać osobnego systemu schematów ani interpretera prawa.

## 3. Ocena 5A–5D

| Pakiet | Potwierdzony zakres | Ocena |
|---|---|---|
| 5A | 14 VAT, 7 podstaw, 307 walut; deterministyczne przygotowanie offline; hash, walidacja, historia, transakcyjna publikacja, insert/update/delete i bezpieczny odczyt | Rdzeń serwerowy potwierdzony. Klient produkcyjnej ścieżki wymaga S5-AUD-04. |
| 5B | Zachowanie wybranych kodów, legacy bez backfill, spoofing ignorowany przez resolver, hash v3 przy nowych metadanych, stare v1/v2, historia i zatwierdzenia | Niekompletne: S5-AUD-01 i S5-AUD-02. |
| 5C | Dostępność firmy, kolejność i domyślność, dziedziczenie/reset, własne preferencje, odmowa admin-write, tenant/user isolation, CAS, menu i klawiatura | Wymaga S5-AUD-03 oraz S5-AUD-04. Poziom produktu prawidłowo pozostaje poza etapem 5. |
| 5D | Sales-v4, waluty aktywne/FA(3)/obsługa kalkulatora, techniczna gotowość, istniejące ograniczenia FA(3), zachowanie 4C i rabatu globalnego | W sprawdzonym zakresie bez nowej rozbieżności finansowej; odbiór całego etapu blokują powyższe luki. |

### Katalogi i wycofanie interpretacji prawa

Nie znaleziono aktywnego interpretera, jego wyników, warunków prawnych ani bramki LegalMatrix w Domain/Application/Infrastructure/API/React lub generatorze. Wyszukiwanie obejmowało m.in. `LegalMatrix`, `InterpretVat`, `VatInterpret`, `VerifiedRule`, `LegalRule`, `RequiredFacts`, `VatLegal`, `ReferenceOutcome`, `RequiresResolution`. Kod źródłowy domeny referencyjnej i kontrakt czytnika przejrzano również bez polegania na nazwach wyszukiwania. `ReferencePeriod` dotyczy technicznych danych walut, a `VerifiedThrough` danych wydania — nie filtrują wyboru VAT według dat faktury.

Kody 22/7/3/oo pozostają dostępne. Wykonane testy API tworzą faktury ze wszystkimi 14 kodami dla dat 2017, 2026 i 2049. Braku reguł podatkowych ani kompletnych propozycji wszystkich zwolnień nie uznano za usterkę. Siedem podstaw to propozycje tekstowe; użytkownik zachowuje własną treść A/B/C.

Generator uruchomiony na kopii źródeł poza repo odtworzył **identyczne bajty** pakietu: plik SHA-256 `4FA3D0C1E8EA472DC64DBF262E11E2CB9484AE68072FCDF32833D823E3362815`. Kanoniczny hash publikacji, odrębny od hasha pliku, wynosi `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Sprawdzono zamrożone ISO/XSD i niezmienione możliwości sales-v4; nie przeprowadzano aktualizacji źródeł przez sieć ani przeglądu prawa.

### SQL, migracje i autoryzacja

Sprawdzono Up/Down wszystkich trzech migracji i zgodność modelu docelowego:

- `20261212100132_AddCentralReferenceCatalog` — pięć tabel, pusty head, klucze i cztery triggery UPDATE/DELETE; bez backfill faktur.
- `20261213090000_SealPublishedReferenceCatalogs` — cztery triggery INSERT wymagające Exclusive applock i odrzucające dopisywanie do zakończonych wydań; Down odmawia osłabienia ochrony przy historii.
- `20261213100000_AddVatPreferencesAndReferenceSnapshots` — preferencje tenant/user, RowVersion, sześć nullable kolumn, bez aktualizacji istniejących kwot. Down ma bramkę dla preferencji i zapisanych snapshotów.

Read-only SELECT na roboczej `(LocalDb)\MSSQLLocalDB/xKsef` potwierdził **23 migracje**, head **2**, `central-technical-2026-12-13`, wskazany hash, **14/7/307**, **8 aktywnych triggerów**. Nazwy migracji porównano z kodem. EF: `No changes have been made to the model since the last migration.` Nie uruchomiono na tej bazie migratora, publikatora ani testów modyfikujących dane.

Testy SQL uruchomiono na `xKsef_Tests_<GUID>` z ochroną `SqlServerTestDatabase.VerifyAsync`. Obejmowały realny COMMIT, rollback po częściowych insertach, anulowanie, idempotencję, konflikt tożsamości/sekwencji, dwa publikatory, czytelnika czekającego na applock (obserwacja DMV), niezmienność i ochronę Down. Własna próba dwóch równoległych HTTP PUT z tą samą wersją dała dokładnie jeden sukces i jeden 409.

API wyznacza użytkownika z claims; nie przyjmuje cudzej tożsamości do preferencji. Zapis firmy wymaga `Tenant.PermissionsManage`, pozostałe działania `SalesInvoices.Read` oraz członkostwa. Chronione transakcje tenantowe obejmują zmianę preferencji i ponowną weryfikację dokumentu. Własne negatywne próby CSRF, obcego tenanta, nieznanych/zdublowanych stawek i niewłaściwego trybu podstawy nie zmieniły danych. Zwykła odmowa administracyjna/read nie usuwa prawidłowego aktywnego tenanta.

Dwa własne Playwright z celowo ignorowanym AbortSignal potwierdziły, że spóźniony GET i PUT z firmy A nie zmieniają widoku B. `AppShell` unmountuje Outlet według generacji sesji/tenanta, a `ApiClient` kontroluje generacje po odebraniu odpowiedzi. Nie znaleziono wycieku konfiguracji między tenantami w tych próbach.

### Zabezpieczenia etapów 3 i 4

Wykonano ponownie celowane testy cofnięcia uprawnienia przed zapisem i po rozpoczęciu SQL, konfliktu poprawionego nieprawidłowego modelu/operacji, snapshotów, istniejących ograniczeń gotowości oraz modelu EF. Nie osłabiono ich asercji. Ostatnie poprawki odczytu historii bez CurrencyReference i walidacji ModelVersion przed normalizacją przeszły własny przebieg; brak automatycznego uzupełniania legacy potwierdzają testy i kod.

Dla sales-v4 porównano kwoty i diagnostyki z zamrożonymi 375 wektorami po obu stronach .NET/React. Wyniki celowanych kalkulatorów i technicznego FA(3) poprawne. Nie zmieniono arytmetyki, skal ani wersji obliczeń.

Playwright 4C sprawdził rzeczywistą osiągalność pól, edytowalność i trafienie `elementFromPoint`, wielopozycyjne szczegóły, dwuklik aktywnego edytora, klawiaturę, zamykanie, dwie kolumny oraz zachowanie istniejącego rabatu globalnego. Formularz nadal nie daje edytora rabatu globalnego; zachowany dodatni rabat blokuje zatwierdzenie. Nie odblokowano generatora XML, produktów ani wysyłki do KSeF. Odłożone 4B-B, 4C-REAUD-R01 i OPT1-AUD-R01 nie zostały rozwiązane ani rozszerzone tym audytem.

## 4. Indywidualne rozliczenie wcześniejszych R01–R08

Rozliczenie odnosi się do rejestru utrwalonego w ReferenceData5A/VatConfigurationStage5 i decyzji wycofania interpretacji prawa. Pełny pierwotny raport z odrębnymi opisami R01/R02/R06/R07/R08 nie jest osobnym plikiem w repozytorium; nie rekonstruuję jego brakujących szczegółów jako nowych wymagań. Przejrzano również zachowane `domain-probes.txt` wcześniejszego audytu. Poniższe to ocena techniczna, nie formalne zamknięcie ustaleń przez właściciela.

| ID | Rozliczenie | Dowód i status |
|---|---|---|
| R01 | Ustalenie związane z wycofanym interpreterem/macierzą nie dotyczy aktualnego zakresu | Brak aktywnego mechanizmu; schema 3 i API wyborów technicznych; wszystkie 14 kodów niezależne od dat. Rozliczone przez usunięcie funkcji. |
| R02 | Jak wyżej: nie poprawiano dawnych reguł | Nie ma bramki prawnej ani wyników oceny prawa. Źródła służą metadanym katalogu. Rozliczone przez usunięcie funkcji. |
| R03 | Ochrona opublikowanych danych potwierdzona | Cztery INSERT i cztery UPDATE/DELETE triggery, protokół applock, hash; wykonane negatywne SQL oraz konkurencja/rollback. Techniczna poprawka potwierdzona. |
| R04 | Odmowa autoryzacji nie niszczy poprawnego kontekstu firmy | 403 z `permission`/`code`, kontrola na API i wyjątek w ApiClient dla uprawnienia modułu/admina; testy API i pięć nawigacyjnych Playwright. Techniczna poprawka potwierdzona. |
| R05 | Nie uznaję za rozliczone w całej aktualnej ścieżce | Walidator ReferenceCatalogClient i jego 22 testy działają, lecz faktyczny VatSettingsClient go omija. S5-AUD-04 potwierdza pozostałą lukę kontraktu w produkcyjnej integracji. |
| R06 | Wycofany zakres prawny/interpretacyjny | Brak mechanizmu i jego danych sterujących w aktywnym wydaniu/kodzie. Pozostałe dane techniczne i FA(3) oceniono osobno, bez przywracania prawa. Rozliczone przez usunięcie funkcji. |
| R07 | Wycofany zakres prawny/interpretacyjny | Nie ma macierzy, dowodów kwalifikacji ani prawnego warunkowania wyborów. Stare opisy są archiwum, a nie ukrytą flagą wykonawczą. Rozliczone przez usunięcie funkcji. |
| R08 | Wycofany zakres prawny/interpretacyjny | Aktualny kontrakt nie generuje rozstrzygnięć podatkowych ani żądań potwierdzeń prawnych. Rozliczone przez usunięcie funkcji. |

Nowe S5-AUD-01–04 nie przywracają wymagań interpretacji prawa. Dotyczą integralności metadanych, kompletności technicznego snapshotu, zachowania edycji i transportu.

## 5. Niezależne testy i wiarygodność wcześniejszej regresji

Artefakty wszystkich własnych prób: `%TEMP%/xksef-stage5-audit-20261213/`. Źródła nowych prób: `Stage5IndependentAuditTests.cs`, `Stage5IndependentAudit.test.ts`, `stage5-independent-audit.spec.ts`. Testy uruchomiono z bieżącym kodem, nie z kopią HEAD. Próby negatywne celowo oczekują wymaganej poprawnej odpowiedzi; ich niepowodzenia potwierdzają ustalenia, nie zostały wyciszone.

| Własny przebieg | Wynik | Znaczenie |
|---|---:|---|
| .NET katalog/resolver/API/SQL/historia/hash + 7 nowych prób | **149/150**, 1 błąd, 0 skip | S5-AUD-01. Wszystkie 143 wcześniej istniejące przypadki oraz 6 pozostałych nowych prób przeszły. `audit-targeted.trx`. |
| .NET finanse/snapshoty/uprawnienia/model i SQL quota — profil włączony | **153/153**, 0 skip | `audit-financial-security-final.trx`. |
| .NET wektory zgodności 4C + 2 nowe próby kompletności | **22/24**, 2 błędy, 0 skip | Wektory poprawne; oba negatywne przypadki snapshotu potwierdzają S5-AUD-02. `audit-snapshot-completeness.trx`. |
| .NET techniczne FA(3)/gotowość/model | **62/62**, 0 skip | `audit-fa3.trx`. |
| React katalog/defaults/ApiClient + 3 nowe próby DTO | **64/67**, 3 błędy, 0 skip | Wszystkie istniejące przypadki poprawne; trzy potwierdzenia S5-AUD-04. `react-audit.json`. |
| React kalkulator i zamrożone wektory | **355/355**, 0 skip | `react-financial.json`. |
| Playwright nawigacja + edycja + tenant-switch + uszkodzony DTO | **7/9**, 2 błędy, 0 skip | 5 nawigacji i 2 spóźnione odpowiedzi poprawne; S5-AUD-03 i S5-AUD-04. `playwright-audit-final.json`. |
| Playwright celowany 4C | **18/18**, 0 skip | `playwright-4c.json`; rzeczywiste pola i edytory, zachowanie rabatu globalnego. |
| WPF fokus, osobno bez Playwright | **1/2**, następnie zakupowy **0/1** | Obserwacja opisana poniżej; bez wyciszenia i bez zaliczenia do wyjątku schowka. |
| Generator na kopii źródeł, model EF, historia/pakiet bazy | Poprawne | Identyczne bajty bundle, zgodny model, 23 migracje, 14/7/307 i osiem triggerów. |

Nie sumuję nakładających się przebiegów ani powtórzeń jako nowych testów i nie zmieniam formalnego baseline.

**Dlaczego poprzednia regresja nie wykryła usterek:**

- Test publikacji i snapshotów sprawdzał zachowanie starej referencji i nadanie nowej wersji nowemu dokumentowi, ale nie wiązał odziedziczonego tekstu podstawy ze wskazanym wydaniem i ID po zmianie definicji.
- Testy snapshotów uznawały niepustą referencję, jej wersję/kod i równość przed/po za sukces; nie sprawdzały obecności wymaganych opisowych/technicznych pól VAT i waluty.
- Rzeczywiste cztery scenariusze UI zapisują panele po kolei; nie przygotowują niezapisanych zmian w obu naraz przed zapisem jednego.
- 22 testy walidatora ReferenceCatalogClient mogą być poprawne, mimo że produkcyjny ekran ustawień używa innego klienta bez tego walidatora. Test nawigacyjny używa poprawnego, uproszczonego payloadu; sprawdza działanie menu, a nie niezgodność kontraktu.

Sprawdzono rzeczywiste liczniki wcześniejszych TRX/JSON: .NET 4757/4763, GUS 13/13, React 813/813, standardowy Playwright 276/276 oraz cztery rzeczywiste scenariusze 4/4. Sumy 5863/5869 i przyrost +124 względem 5739/5745 są arytmetycznie spójne. Sześć wcześniejszych błędów to wskazane testy schowka. To wiarygodny zapis wykonanych scenariuszy, nie dowód pokrycia powyższych luk. Nie powtarzano całej wielominutowej regresji.

### Przebiegi pośrednie i ograniczenie WPF

Pierwsze dwa wywołania nowych testów przeglądarkowych nie aktywowały wymaganego fixture `sessionApi` i zatrzymywały się na testowym logowaniu. Poprawiono wyłącznie tymczasowe testy i powtórzono komplet: ustalenia opierają się na `playwright-audit-final.json`, gdzie logowanie i wykonanie właściwych asercji są potwierdzone.

Pierwszy filtr dodatkowej kontroli .NET zawierał zbyt szerokie `Current`, przez co objął m.in. `Concurrent...` oraz test WPF. Wynik **222/226**, 1 błąd i 3 pominięte SQL quota (`audit-financial-security.trx`). W końcowym poprawionym filtrze jawnie włączono profil SQL; **153/153, bez skipów**, obejmując również te trzy przypadki. Nie przedstawiam pierwszego przebiegu jako zielonego.

Dodatkowe niepowodzenie WPF: `xKsef.Tests.Wpf.InvoiceContextIsolationTests.InvoiceGridNativeKeyboardNavigationKeepsPdfForTheCurrentRow(purchase: True)`, `xKsef.Tests/Wpf/InvoiceContextIsolationTests.cs:1074`. Asercja `Assert.True(cell.Focus())` zawodzi **przed** kontrolą nawigacji/PDF. Okno testowe jest poza ekranem i ma `ShowActivated=false` (`:1067`). Osobno, bez działającego Playwright, dwa warianty dały 1/2; sam wariant zakupowy nadal 0/1. Kod WPF i ta asercja nie różnią się od formalnego HEAD; nie wykazano przyczyny ani regresji funkcji aplikacji. Obserwacja wymaga rozstrzygnięcia w kontrolowanej sesji WPF, bez osłabiania asercji. Nie jest to `CLIPBRD_E_CANT_OPEN`, nie mieści się w zaakceptowanych sześciu wyjątkach i nie zostaje pominięta na ich podstawie. Wiarygodność wcześniejszego 243/243 nie upoważnia do ukrycia obecnego wyniku.

## 6. Ograniczenia i warunki ponownego odbioru

- Audyt jest celowany, nie stanowi ponownego wykonania wszystkich 5869 przypadków ani dowodu braku dowolnych innych usterek. Nowe próby odnoszą się do rzeczywistych ryzyk, nie do wszystkich możliwych sekwencji UI.
- API/SQL w nowych próbach korzysta z istniejącego TestServer i rzeczywistego LocalDB; nie powtarzano czterech wcześniejszych scenariuszy Kestrel/SQL. Ich źródła i artefakty oceniono, nie uznano samych deklaracji za dowód pokrycia nowych scenariuszy.
- Nie konsultowano ani nie weryfikowano prawa podatkowego. Źródła ISO/XSD porównano offline z utrwalonymi plikami, bez sprawdzania ich dzisiejszych aktualizacji w sieci.
- Brak pełnego pierwotnego tekstu ustaleń R01/R02/R06/R07/R08 ogranicza rekonstrukcję ich dawnych podprzypadków; nie ogranicza potwierdzenia rzeczywistego usunięcia mechanizmu, do którego odnoszą je aktualne dokumenty.
- Dodatkowy wynik fokusu WPF pozostaje nierozstrzygniętą obserwacją weryfikacyjną, odrębną od usterek produktu i od wyjątku schowka.

**Przed formalnym odbiorem:** usunąć S5-AUD-01–03 i domknąć S5-AUD-04, potwierdzić ich negatywne przypadki oraz właściwe testy legacy/replay/tenantów. Wyjaśnić wynik fokusu WPF albo przedstawić stabilne niezależne wykonanie bez rozszerzania wyjątku. Zakres ewentualnego ponowienia pełnej regresji dobrać do rzeczywistych poprawek; nie zmieniać applied migrations ani historycznych dokumentów w ramach obejścia. Produkty, silnik prawa i etap 6 pozostają poza zakresem.

## 7. Kontrola końcowa drzewa

Po usunięciu czterech tymczasowych plików prób wykonano ponowną kompilację rozwiązania: **0 błędów**, dwa istniejące NU1510. TypeScript `tsc --noEmit`: poprawny. Odkrywanie testów po rekompilacji nie zawiera żadnego `IndependentStage5Audit`. Nie pozostawiono rozszerzonego zestawu audytowego w bibliotece używanej przez `--no-build`.

Końcowe porównanie SHA-256 wszystkich **89 wejściowych plików** wykazało **0 zmian i 0 usunięć**. Różnica `git status` względem wejścia zawiera wyłącznie `?? docs/Stage5IndependentAudit20261213.md`. Staging pusty, HEAD bez zmian. `git diff --check`: kod 0. Żaden zastany plik kodu, testów, migracji, konfiguracji ani dokumentacji nie został trwale zmodyfikowany przez audyt.
