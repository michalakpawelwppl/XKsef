# Końcowy celowany niezależny reaudyt etapu 5 — 2026-12-13

## Rekomendacja

**Rekomenduję formalny odbiór etapu 5 przez właściciela.** W celowanym reaudytowanym zakresie nie potwierdzono pozostałych błędów blokujących ani nowych usterek produktu. Oba ostatnie ustalenia, **S5-REAUD-01 Medium i S5-REAUD-02 Low, zostały usunięte**. Wcześniejsze S5-AUD-01–04 pozostają skutecznie poprawione; **S5-AUD-04 i R05 uznaję za technicznie rozliczone** w ocenionej ścieżce produkcyjnej.

To rekomendacja audytowa, **nie formalny odbiór ani zamknięcie etapu**. Decyzję podejmie właściciel. Nie rozpoczęto etapu 6. WPF pozostaje definitywnie poza zakresem decyzją właściciela; jego nierozwiązanych problemów nie uznano za naprawione ani za warunek odbioru.

## 1. Podstawa, metoda i zachowanie drzewa

Przeczytano Stage5IndependentAudit20261213, Stage5AuditFixes20261213, Stage5IndependentReaudit20261213, Stage5ReauditFixes20261213 oraz aktualne AGENTS i XKSEF_CONTEXT. Uwzględniono obowiązujące decyzje właściciela i techniczny zakres etapu 5. Nie przeprowadzano ponownego szerokiego audytu całego projektu.

Sprawdzono rzeczywisty kod zapisu/odczytu preferencji, resolvera, kontraktów, walidacji domenowej, VatSettingsClient, ReferenceCatalogClient, SalesApiClient, komponentu ustawień i obsługi błędów formularza. Przejrzano trwałe testy i ich asercje. Wyników raportu implementatora nie uznano samych w sobie za dowód: odczytano surowe TRX/JSON i wykonano dodatkowe własne próby.

HEAD: `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`, master, pusty staging. Zabezpieczono manifest **101 zastanych zmodyfikowanych/nieśledzonych plików**. Artefakty niniejszego reaudytu: `%TEMP%/xksef-stage5-final-reaudit-20261213/`, w szczególności `input-status.txt`, `input-hashes.json` i `source-preservation.json`.

Nowe testy i konfiguracje zapisano wyłącznie w TEMP. Zewnętrzny projekt .NET linkuje rzeczywiste źródła repozytorium i wykorzystuje istniejące TestServer oraz LocalDB z ochroną `SqlServerTestDatabase.VerifyAsync`. Nie dodawano prób do kodu ani głównej biblioteki testowej projektu. Wszystkie zapisy i syntetyczne publikacje dotyczą izolowanych `xKsef_Tests_<GUID>`. Roboczą bazę objęto tylko SELECT.

Jedynym trwałym plikiem dodanym przez reaudyt jest niniejszy raport. Nie zmieniono istniejącego kodu, testów, migracji, wcześniejszych raportów ani pozostałej dokumentacji.

## 2. S5-REAUD-01 — historyczna preferencja: poprawka potwierdzona

### Rzeczywisty mechanizm

`VatSettingsService.WriteAsync` najpierw autoryzuje użytkownika i firmę, uzyskuje chronioną transakcję/blokadę i sprawdza RowVersion. Następnie dla ID zgodnego z **tym samym wierszem** preferencji zachowuje jego istniejące Exemption oraz ExemptionSource. Dopiero nowy ID wymaga znalezienia w aktualnym katalogu. Po rozstrzygnięciu nadal wykonywana jest `VatPreferenceResolver.Validate` dla całej preferencji.

To zachowanie kanonicznej zapisanej wartości, nie zezwolenie na zapis dowolnej treści pod historycznym ID. Przesłany inny rodzaj/tekst jest ignorowany na rzecz rzeczywistej starej podstawy. Źródło nie jest polem klienta w VatPreferencesDto; próba dopisania ExemptionSource jest odrzucana dzięki Disallow. Dla wcześniejszego formatu bez źródła zachowywane jest null; nie powstaje domniemana wersja katalogu.

Odczyt React nie wymaga bieżącej przynależności historycznego ID. Nadal wymaga poprawnego stringowego ID do 80 znaków, Explicit i poprawnej zapisanej podstawy. Komponent dodaje widoczną opcję z rzeczywistą historyczną treścią. Walidacja odpowiedzi nie zastępuje walidacji nowych wyborów na serwerze. Resolver nowej faktury dziedziczy zapisany tekst/rodzaj i rzeczywistą referencję Company/User; nieuwierzytelnione metadane przysłane dla nowego dokumentu jej nie zastępują.

### Reprodukcje i próby obejścia

Oryginalna reprodukcja zastąpienia ID została odtworzona bez zmiany asercji: GET działa i niezwiązany PUT przechodzi. Przeszedł też oryginalny przepływ zachowania krotki źródła przez zatwierdzenie i oba replay — **2/2** (`original.trx`).

Własne cztery warianty sprawdzają firmę/użytkownika oraz pełne/legacy metadane. Użyto celowo syntetycznej podstawy **rodzaju B (EuDirective)**, następnie nowego wydania z nowym ID, inną treścią i rodzajem C, a potem wydania usuwającego zastępujący wpis. Po każdym kroku działa odczyt i zapis niezwiązanej stawki. SQL potwierdza niezmienione historyczne ID, rodzaj B, tekst oraz pełne źródło lub jego wcześniejszy brak. Zapis z podsuniętą inną treścią nie zmienia podstawy.

W tych samych próbach odrzucono: nieznany nowy ID, przeniesienie starego ID do drugiego panelu bez takiej zapisanej preferencji, nieznaną stawkę i kolejność, None z nadal podanym ID, nieznany tryb, wstrzyknięte ExemptionSource oraz nieaktualną wersję. Wersje danych po odmowach pozostają niezmienione. Nowa faktura może dziedziczyć starą podstawę, lecz nowy jawny wybór usuniętego ID jest odrzucany. Podszyta referencja dokumentu nie zastępuje źródła preferencji. Sprawdzono utworzenie, zatwierdzenie, replay create/approve i ponowny GET, z zachowaniem rodzaju, treści i referencji; legacy nadal ma null referencji.

Piąta własna próba potwierdza, że użytkownik z rolą User nie może zapisać ustawień firmy nawet z jej historycznym ID i prawidłowym RowVersion (403), skopiować tego ID do swojej nowej preferencji (400) ani zapisać w obcym tenancie (403). Nie zmienia to ustawień firmy. **Własne próby API: 5/5** (`independent.trx`).

Trwałe 14 regresji sprawdza dodatkowo osobne usunięcie/zastąpienie ID w ośmiu kombinacjach oraz sześć świadomych zmian obu paneli: aktualna propozycja, własna treść i None. Asercje obejmują rzeczywiste pola zatwierdzonego snapshotu, nie tylko status HTTP. Przeszły w zestawie **104/104** wraz z wcześniejszymi testami VAT, preferencji, historii i hashy (`permanent.trx`).

Z API własnych prób wyeksportowano cztery rzeczywiste JSON-y. Produkcyjny ApiClient i VatSettingsClient akceptują je dla GET/PUT, także z rodzajem B. Rzeczywisty ekran ustawień otwiera je, pokazuje starą treść i wybrane ID, pozwala użyć selecta i zapisać niezwiązaną zmianę oraz ponownie otworzyć ustawienia bez utraty podstawy. Sprawdzono widoczność, dostępność i trafienie `elementFromPoint`, a nie samo istnienie DOM. Cztery takie próby UI przeszły; piąta dotyczy błędnego form-options opisanego niżej.

**Rozstrzygnięcie:** S5-REAUD-01 usunięte. Nie wykazano obejścia walidacji nowych danych ani uprawnień przez mechanizm zachowania historycznej preferencji. Zgodność wcześniejszych preferencji, krótkich snapshotów i historycznych hashy potwierdzają kod oraz celowane trwałe regresje. Bez backfill i zmian dokumentów historycznych.

## 3. S5-REAUD-02, S5-AUD-04 i R05 — walidacja potwierdzona

Enumy w VatSettingsClient sprawdzają rzeczywisty typ string przed includes. Nie ma dawnych `String(...)` dla rodzaju, trybu i pochodzenia. `validVatOrigin` jest rzeczywiście używane także w produkcyjnym SalesApiClient.options. Niepoprawne obecne pochodzenie, w tym null/tablica/obiekt, powoduje ApiError 502. Brak opcjonalnego pola pozostaje obsługiwany dla wcześniejszych odpowiedzi. ExemptionOrigin nie dopuszcza None.

ReferenceCatalogClient wymaga stringów URL i SHA-256 przed konstruktorem URL/regexem. Pozostałe enumy katalogu już używają ścisłego includes/porównania, a wartości tekstowe mają kontrolę typu przed regexem. W sprawdzanych zmienionych walidatorach nie pozostała analogiczna akceptacja tablic przez konwersję do tekstu.

Własne **103/103** próby używają rzeczywistego ApiClient, Response JSON, dekodowania, zakresu tenanta oraz CSRF dla PUT; zastąpiono tylko najniższy transport fetch. Obejmują pierwotne tablice enumów, obiekty/liczby/boolean/null dla pochodzenia, rodzaju podstawy i trybu obu paneli, niepoprawne pochodzenie form-options, analogiczne źródła/enumy katalogu, null/pusty DTO/catalog:null oraz poprawne aktualne i wcześniejsze odpowiedzi. Osiem pozytywnych przypadków korzysta z rzeczywistych historycznych odpowiedzi API, nie wyłącznie z ręcznych fixture. Wyniki: `client-independent.json`, źródło `client-final.test.ts`.

Trwałe testy klientów/katalogu/ApiClient: **159/159** (`react-permanent.json`). Przejrzano nowe 73 testy: sprawdzają odrzucenie ApiError 502, a pozytywne przypadki zachowanie wartości; pętle kombinacji poprawnych enumów nie są liczone osobno. Są testami typu kontraktu; zgodność z rzeczywistą odpowiedzią serwera potwierdzają dodatkowo własne próby oparte na JSON z API.

Własny Playwright dla obiektowego defaultTaxOrigin na rzeczywistej trasie `/app/sales-drafts/new` otrzymał kontrolowany alert „Nieprawidłowe pochodzenie domyślnego VAT.”, bez błędu routera. Razem z czterema historycznymi przypadkami: **5/5** (`pw-independent.json`). Trwałe **25/25** obejmuje wcześniejsze catalog:null, błędne enumy GET/PUT, zachowanie edycji po błędnym PUT, oba panele/reset/409, wersję niezapisanej edycji, zmiany tenanta, nawigację i uprawnienia (`pw-permanent.json`).

**Rozstrzygnięcie:** S5-REAUD-02 usunięte; **S5-AUD-04 i wcześniejsze R05 technicznie rozliczone** dla ocenionej produkcyjnej ścieżki ustawień i form-options. Nie stwierdzono nowej awarii komponentu lub routera ani osłabienia poprawnych kontraktów.

## 4. Końcowe rozliczenie wcześniejszych ustaleń

| ID | Końcowa ocena techniczna i podstawa |
|---|---|
| S5-AUD-01 | Usunięte. Dawna treść nie otrzymuje nowego pochodzenia. Trwały scenariusz tego samego ID/nowej treści nadal przechodzi; oryginalny replay oraz własne próby zmiany/usunięcia ID potwierdzają tekst, rodzaj i krotkę źródła. |
| S5-AUD-02 | Usunięte w ocenionym zakresie. Nadal powstają pełne techniczne snapshoty VAT/waluty `technical-v1`; trwałe próby wymaganych pól, publikacji zmienionych definicji, edycji/replay i wcześniejszych formatów przechodzą w 104/104. Algorytmów finansowych nie zmieniono. |
| S5-AUD-03 | Usunięte. Trwałe Playwright potwierdzają zachowanie obu edycji, reset, 409, pierwotny RowVersion oraz odrzucenie spóźnionych odpowiedzi po zmianie firmy. Drugi pakiet nie przebudował tego mechanizmu. |
| S5-AUD-04 | Usunięte, łącznie z pozostałą luką typów. Rzeczywiste GET/PUT i osadzony katalog są walidowane przed stanem; kontrolowany błąd zamiast awarii strony. |
| R01 | Rozliczone przez wycofanie interpretacji prawa/macierzy decyzją właściciela; nie przywrócono mechanizmu w ocenianych poprawkach. |
| R02 | Jak wyżej: zakres dawnych reguł wycofany, nie naprawiany przez dodawanie nowych interpretacji. |
| R03 | Wcześniejsze potwierdzenie ochrony publikacji utrzymane. Publikator, zastosowane migracje i model są bajtowo zgodne ze stanem wcześniejszego audytu; 8 aktywnych triggerów. Własne próby publikacji korzystają z rzeczywistego protokołu i nie zmieniają historycznych wydań. Nie powtarzano szerokiej macierzy SQL. |
| R04 | Potwierdzone. Kontroler i ApiClient są zgodne hashami ze wcześniejszym audytem. Przeszły celowane 403/CSRF/tenant/private preferences i nawigacja; odmowa modułu/admina nie usuwa poprawnego kontekstu firmy. |
| R05 | Technicznie rozliczone po niniejszym reaudycie: produkcyjna walidacja ustawień, katalogu i pochodzenia form-options działa; potwierdzona odrzuceniem błędnych typów i kontrolowanym UI. |
| R06 | Rozliczone przez usunięcie wycofanego zakresu interpretacyjnego. Techniczny snapshot nie wprowadza oceny podatkowej. |
| R07 | Rozliczone przez wycofanie macierzy i prawnego warunkowania wyborów. Brak podstaw do żądania ich przywrócenia. |
| R08 | Rozliczone przez wycofanie wyników/żądań potwierdzeń prawnych. Techniczne wymagania FA(3) pozostają odrębnym, niezmienionym kontraktem. |

R03/R04 oraz ustalenia dotyczące wycofanego mechanizmu rozliczono przez utrzymanie wyników wcześniejszego audytu, kontrolę niezmienności właściwych źródeł i bezpośrednie próby związane z pakietem, nie przez deklarację ponownego szerokiego audytu. Jak w raporcie pierwotnym, repozytorium nie zawiera pełnego osobnego tekstu dawnych R01/R02/R06/R07/R08; ich rozliczenie odnosi się do rejestru projektu i nadrzędnej decyzji właściciela, bez rekonstruowania brakujących wymagań.

## 5. Wiarygodność regresji 5760/5760

Odczytano surowe artefakty drugiego pakietu w `%TEMP%/xksef-stage5-reaudit-fixes-20261213/` i porównano je z poprzednimi w `%TEMP%/xksef-stage5-fixes-20261213/`. Własne rozliczenie: `regression-dotnet.json` i `regression-web.json` niniejszego reaudytu.

| Zestaw | Poprzednio | Końcowy surowy wynik | Nowe / usunięte |
|---|---:|---:|---:|
| .NET bez WPF | 4525/4525 | **4539/4539** | **14 / 0** |
| GUS offline | 13/13 | **13/13** | **0 / 0** |
| React | 835/835 | **908/908** | **73 / 0** |
| Playwright standardowy | 286/286 | **296/296** | **10 / 0** |
| Playwright rzeczywisty API/SQL | 4/4 | **4/4** | **0 / 0** |
| Razem | **5663/5663** | **5760/5760** | **97 / 0** |

Końcowe liczniki mają 0 błędów/pominięć. Playwright ma 0 flaky i 0 rzeczywistych retry. Porównano multizbiory testId + testName .NET oraz pełnych nazw React/Playwright; nie sumowano samych unikalnych ID ani powtórzeń. Cztery rzeczywiste scenariusze są tymi samymi przypadkami co wcześniej i występują w osobnym zestawie, bez podwójnego doliczenia.

Nowe .NET to dokładnie osiem wariantów zachowania historii i sześć świadomych zmian; React +73 i Playwright +10 odpowiadają rzeczywistym plikom i asercjom. Testy istniejące w manifeście wejściowym drugiego pakietu są hashami niezmienione; porównanie tożsamości nie wykazało usuniętych przypadków. Nie stwierdzono osłabienia asercji. Przypadki wymagane do wykrycia obu pierwotnych błędów są obecnie trwałe. Dodatkowe własne próby wzmacniają kontrolę nowej walidacji, bez podnoszenia formalnego baseline.

Przejrzano źródło czterech rzeczywistych scenariuszy i ich preflight: jawny `xKsef_Tests_<GUID>`, kontrola procesu API i faktycznych sesji SQL, brak podstawienia odpowiedzi VAT API. Surowe wyniki potwierdzają 4/4. Nie uruchamiano ich ponownie w tym celowanym reaudytcie i nie powtarzano pełnej regresji.

W pełnym TRX jest 0 wykonań z `xKsef.Tests.Wpf.` i 0 skipów. Zachowano wszystkie 4525 poprzednich przypadków poza WPF. Nie wyłączono całego projektu Windows ani współdzielonych Domain/Application/Infrastructure/API/SQL/bezpieczeństwa. Kod i testy WPF pozostały nietknięte. Historyczny baseline 5739/5745 nie został przepisany; jego porównywalny odpowiednik bez WPF wynosi 5496/5496.

### Pierwszy timeout Playwright

`playwright-first.json` faktycznie zawiera **295 zaliczonych i 1 timeout**, a nie zielony zestaw. Jedyny błąd dotyczy wcześniejszego `contractor-edit.spec.ts:84`, przed logowaniem — oczekiwania na pole Login. Start przypadku: **18:45:52.252 UTC / 19:45:52.252 Warszawa**, czas 30048 ms. Zachowany plik logu końcowego builda ma mtime **18:45:52.624 UTC**. Potwierdza to zbieżność z równoległą przebudową preview.

Nie ma trace potwierdzającego konkretną odpowiedź HTTP zasobu. Ścieżki screenshot/error-context zapisane w pierwszym JSON obecnie nie istnieją po ponowieniu czyszczącym katalog wyników; **nie można niezależnie odtworzyć wizualnego stanu pierwszej strony**. Stanowi to ograniczenie zachowanych dowodów, a nie potwierdzony nowy błąd produktu. Uzasadnione jest opisanie możliwej kolizji build/preview, nie stwierdzenie udowodnionego 404 lub ostatecznej przyczyny awarii.

`playwright-focused.json` potwierdza osobny sukces tego samego przypadku. Ważniejsze: `playwright-final.json` potwierdza **pełne kolejne 296/296**, od 18:56:25.928 UTC, 568559 ms, bez skip/retry/flaky. Nie jest to złożenie 295 poprzednich sukcesów i pojedynczego ponowienia. Źródła istniejących testów nie zmieniły się; nie zwiększano timeoutów ani retry. Opis implementatora zachowuje właściwą granicę pewności. Nie ma podstaw do uznania tej obserwacji za blokadę odbioru.

## 6. Wyniki i ograniczenia własnych uruchomień

| Własny przebieg na aktualnym kodzie | Wynik |
|---|---:|
| Nowe niezależne próby API/SQL, historia i próby obejścia | **5/5** |
| Oryginalne reprodukcje reaudytu API | **2/2** |
| Trwałe celowane .NET obu pakietów, VAT, preferencje, historia i hashe | **104/104** |
| Niezależne próby rzeczywistego transportu i walidacji JSON | **103/103** |
| Trwałe React klientów/katalogu/ApiClient | **159/159** |
| Niezależne Playwright rzeczywistych historycznych odpowiedzi i błędnego form-options | **5/5** |
| Trwałe Playwright obu pakietów, nawigacji, kontekstu i błędów | **25/25** |

0 błędów i pominięć w końcowych grupach. Nie sumuje się tych nakładających się zakresów z regresją 5760. Nie uruchamiano WPF ani live KSeF/GUS. API testowe używa istniejących zastępników niedozwolonych usług zewnętrznych. Nowe próby JS zachowują kod produkcyjnego klienta i zastępują tylko fetch; UI używa kontrolowanego transportu z rzeczywistymi JSON-ami z izolowanego API. Nie jest to dodatkowy pełny scenariusz jednej przeglądarki z Kestrel/SQL; tę warstwę oceniono z zachowanych 4/4 oraz źródeł.

Pierwsze łączne uruchomienie dodatkowych i trwałych .NET dało **108/111** (`targeted.trx/log`). Zdiagnozowano przygotowanie audytu: BrowserAuthentication fixture współdzieli katalog w jednej testowej bazie procesu. Własne dodatkowe usunięcia wraz z trwałymi przypadkami wyczerpały początkowych siedem wpisów. Publikator prawidłowo odmówił pustego katalogu (`InvalidCollections`), zanim wykonywano właściwe asercje tych trzech prób. Grupy uruchomiono następnie w osobnych procesach, każdorazowo na świeżej izolowanej bazie: 5/5, 104/104, 2/2. Nie modyfikowano trwałych testów ani walidatora i nie osłabiano warunków publikacji. Jest to ograniczenie łączenia dodatkowych destrukcyjnych fixture w jednym procesie; nie wykazano błędu produktu lub nieprawdziwości raportowanego pełnego zestawu.

Pierwsza konfiguracja nowego Playwright miała import ESM fixture spoza pakietu i błędną trasę w tymczasowej próbie. Poprawiono wyłącznie skrypt audytu w TEMP, używając rzeczywistego katalogu z JSON API oraz istniejącej trasy formularza. Wnioski oparto na uruchomionych 5/5 i 25/25, nie na błędzie konfiguracji zbierającej 0 testów.

## 7. Model, migracje i kontrola końcowa

`dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build` potwierdziło brak zmian modelu od migracji. Kompilacja zależności w zewnętrznym projekcie i TypeScript/Vite przed próbami UI przeszły; pozostały zastane ostrzeżenia, bez zmiany zależności.

SELECT z roboczej `(LocalDb)\MSSQLLocalDB/xKsef`: **23 oczekiwane / 23 zastosowane / 0 różnic nazw**; head **2**, `central-technical-2026-12-13`, hash **8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28**, **8 aktywnych triggerów**. Nie wykonywano migracji/publikacji tej bazy ani nie wyłączano kontroli zgodności historii. Zastosowane migracje i snapshot modelu są zgodne hashami ze stanem wcześniejszego audytu.

Końcowa kontrola manifestu: **101/101 plików wejściowych zachowanych, 0 zmian, 0 usunięć**. Różnica statusu względem wejścia to wyłącznie `docs/Stage5FinalReaudit20261213.md`. Staging pusty, HEAD bez zmian, `git diff --check` poprawne. Nie zmieniano dokumentów historycznych, algorytmów finansowych, roboczych danych ani architektury, nie wykonano backfill, commita/push lub prac etapu 6.

**Końcowa rekomendacja: etap 5 można przedstawić właścicielowi do formalnego odbioru.** Dwa ostatnie ustalenia oraz wymagane bezpośrednie skutki ich poprawek zostały zweryfikowane. Brak nowego potwierdzonego błędu blokującego; opisane granice dowodów i konfiguracji prób nie są traktowane jako hipotetyczne blokady. Formalnego odbioru nie oznaczono.
