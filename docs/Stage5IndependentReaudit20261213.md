# Niezależny reaudyt poprawek etapu 5 — 2026-12-13

## Rekomendacja

**Etap 5 wymaga jeszcze poprawek przed formalnym odbiorem.** Pierwotne reprodukcje S5-AUD-01–04 po poprawkach przechodzą. Reaudyt potwierdził jednak **1 nowy problem Medium i 1 Low**: nieobsługiwane zachowanie historycznej preferencji po zmianie ID wpisu w kolejnym katalogu oraz niepełną kontrolę typów DTO. Nie potwierdzono Critical/High.

Rekomendację blokuje wykazane naruszenie zachowania historycznych preferencji (Medium), a nie opcjonalna rozbudowa ani nierozwiązane problemy WPF. Low jest osobnym pozostałym zakresem walidacji/R05. **Nie oznaczono etapu jako formalnie odebranego**; decyzja pozostaje po stronie właściciela.

Nie modyfikowano implementacji, istniejących testów, migracji, historycznych dokumentów ani roboczej bazy. Nie uruchamiano testów WPF, nie diagnozowano fokusu/schowka, nie wykonywano live KSeF/GUS, commita/push ani etapu 6. Jedyny trwały nowy plik tego reaudytu to niniejszy raport.

## 1. Stan i metoda

Podstawa: aktualne AGENTS i XKSEF_CONTEXT, Stage5IndependentAudit20261213, Stage5AuditFixes20261213, obowiązujące fragmenty specyfikacji/planu i późniejsze decyzje właściciela. Oceniono faktyczne źródła resolvera, persystencji JSON, snapshotów, hashy, klientów API, komponentu ustawień oraz trwałych testów.

HEAD `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`, gałąź master, pusty staging. Zastane niezacommitowane pliki zarejestrowano przed próbami w `%TEMP%/xksef-stage5-reaudit-20261213/input-status.txt` i `input-hashes.json`. Kod WPF nie różni się od HEAD. Zachowanie wszystkich plików wejściowych sprawdzono końcowo hashami.

Trwałe testy wykorzystano bez zmiany asercji. Dodatkowe testy zapisano **poza repozytorium**. Zewnętrzny projekt .NET linkuje rzeczywiste źródła testów i referencje projektu; pozwala użyć istniejącego fixture TestServer/LocalDB bez dopisywania kodu do repo. Nowe próby JS i konfiguracje Playwright także znajdują się w TEMP. Zmiany danych i publikacje syntetyczne dotyczą wyłącznie izolowanych `xKsef_Tests_<GUID>` chronionych istniejącym fixture. Robocza baza była przedmiotem tylko SELECT.

Nie powtarzano całej regresji. Przejrzano jej surowe TRX/JSON oraz wykonano własne celowane uruchomienia. Nie uznano liczb z raportu implementatora za dowód pokrycia dowolnego scenariusza.

## 2. Rozliczenie pierwotnych ustaleń

| Ustalenie | Wynik pierwotnej reprodukcji po poprawkach | Ocena |
|---|---|---|
| S5-AUD-01 | Trwały test publikacji tego samego ID ze zmienioną treścią przechodzi; sprawdza tekst, ID, wersję, sekwencję i zatwierdzenie. Własny dodatkowy test potwierdził tę krotkę także w ponownym GET, snapshotcie zatwierdzenia, replay create oraz replay approve. | Pierwotna niezgodność starej treści/nowej wersji usunięta. Nowy scenariusz zmiany ID wymaga S5-REAUD-01. |
| S5-AUD-02 | Obie pierwotne próby wymaganych pól snapshotu przechodzą. Wartości mają `Format: technical-v1`; VAT utrwala Code, Value, NumericRateValue, Treatment i Description; waluta Code, Name, Symbol i MinorUnits. Test publikacji zmienionych opisów/nazw i edycji niezwiązanej treści zachowuje wcześniejsze referencje. | Poprawka potwierdzona w ocenionym zakresie. Brak backfill, zmian kwot i algorytmów. |
| S5-AUD-03 | Pierwotne niezapisane zmiany firmy po zapisie użytkownika pozostają. Przeszły oba kierunki zapisu/resetu, 409, zachowanie starego RowVersion oraz spóźnione GET/PUT po zmianie firmy. | Pierwotna utrata edycji usunięta; potwierdzona także ochrona przed pożyczeniem nowej wersji dla niezapisanej edycji. |
| S5-AUD-04 | Pierwotne null, pusty obiekt, catalog:null i sprawdzane zagnieżdżone błędy są odrzucane przed stanem komponentu, dla GET/PUT. Pierwotna przeglądarkowa próba daje kontrolowany alert zamiast TypeError/router error page. | Pierwotna awaria usunięta, lecz walidacja typów nie jest kompletna: S5-REAUD-02. |
| R05 | Produkcyjny VatSettingsClient faktycznie wywołuje walidator osadzonego katalogu; nowe pola form-options są częściowo kontrolowane. Nie jest to już nieużywany walidator testowany osobno. | Nie rekomenduję pełnego rozliczenia R05 przed usunięciem wykazanej luki typów. |

### Kod, integralność i kompatybilność

`VatSettingsService.cs:64` zapisuje źródło katalogowej podstawy w istniejącym SettingsJson; zachowuje je przy tym samym ID. `:114` dziedziczy zapisany snapshot z właściwym Company/User. Starsza katalogowa preferencja bez ExemptionSource zachowuje wartość i nie dostaje domniemanej publikacji — trwały test potwierdza null referencji i replay. Istniejące próby własnej treści i świadomego braku nadal przechodzą; nie żądano ich utożsamiania z rzeczywistym wpisem katalogu.

Snapshoty nowych VAT/walut powstają w `VatSettingsService.cs:86,98`; wcześniejsze krótkie stringi nie są zamieniane na nowy format podczas zwykłego odczytu/edycji. Trwałe testy historii z krótkimi referencjami, legacy bez backfill oraz historycznych hashy przechodzą. V1/V2 pozostają zamrożone, V3 obejmuje nowe metadane; replay wybiera zapisaną wersję. Nie znaleziono zmiany arytmetyki sales-v4 w pakiecie poprawek.

Nowy test zatwierdzenia po edycji notatki zawiera ponowne potwierdzenie istniejących kwalifikacji FA(3). To właściwe przygotowanie scenariusza wobec niezmienionej reguły unieważnienia potwierdzeń; asercji zatwierdzenia nie zastąpiono oczekiwaniem błędu ani nie wyłączono walidacji.

`VatSettingsPage.tsx:19` oddziela bazowy wynik odpowiedzi od zachowywanej lokalnej edycji i pinuje wersję niezapisanego panelu. Dostępność panelu użytkownika wynika z zapisanej konfiguracji firmy, a jego niezatwierdzony wybór pozostaje lokalny; backend nadal rozstrzyga efektywny fallback. Zmiana firmy unmountuje poprzedni Outlet, a ApiClient sprawdza generacje także po odpowiedzi. Nie znaleziono wycieku konfiguracji w wykonanych próbach. Nowe próby nie wykazały obejścia CSRF, cudzej firmy, uprawnień lub kontroli współbieżności.

## 3. Nowe potwierdzone ustalenia

### S5-REAUD-01 — Medium: poprawna historyczna preferencja blokuje ekran i niezwiązany zapis po zmianie ID w kolejnym wydaniu

**Lokalizacje:**

- `xKsef.Web/src/features/referenceData/VatSettingsClient.ts:26` — odczyt preferencji wymaga, aby jej ExemptionId należał do **bieżącego** `catalog.exemptions`.
- `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs:62–64` — przed sprawdzeniem zachowania starego ID/ExemptionSource wykonywane jest wyszukanie ID w bieżącym katalogu i odrzucenie przy braku.

**Naruszone wymaganie:** zachowanie wcześniej wybranej podstawy i jej rzeczywistego źródła po publikacji kolejnego katalogu; możliwość normalnego odczytu, edycji i resetu ustawień. Historyczny wybór jest przypięty do starej wersji i nie musi być nowym wyborem z aktualnej listy. Nie jest to ocena treści podatkowej.

**Reprodukcja:**

1. Wybrać katalogową podstawę w ustawieniach firmy, zapisując jej źródło.
2. W izolowanej bazie opublikować kolejne poprawne wydanie, zastępując ID tego wpisu przez `stare-id-new`. Zachować siedem podstaw i poprawność całego pakietu. Publikator przyjmuje takie wydanie; nie usuwa się żadnej historycznej publikacji ani jej wierszy.
3. GET `/api/vat-settings` zwraca **200**, aktualny katalog i poprawnie zachowaną starą preferencję: stare ID, rodzaj/tekst i wersję w SettingsJson.
4. Rzeczywisty VatSettingsClient odrzuca tę poprawną odpowiedź jako 502. Ekran pokazuje „Nieprawidłowa odpowiedź ustawień VAT.”, a panele, w tym reset, nie są dostępne.
5. Niezależny bezpośredni PUT zmieniający tylko domyślną stawkę i zachowujący zamrożoną podstawę zwraca **400 InvalidExemptionReference** zamiast zachować jej źródło.

**Dowody:**

- `Reaudit_StoredCatalogBasisRemainsEditableWhenEntryIdLeavesCurrentEdition`: GET 200, zachowany tekst, brak starego ID w nowym katalogu, później PUT 400 — `reaudit.trx`.
- `historical-settings.json` to rzeczywista odpowiedź API z tej izolowanej bazy, nie ręcznie skonstruowany niezgodny payload. Przekazanie jej do produkcyjnego klienta daje odrzucenie — `client-independent.json`.
- `historical.reaudit.spec.ts` używa tej samej odpowiedzi w rzeczywistym komponencie. Oczekiwanie widocznego panelu firmy zawodzi; snapshot pokazuje kontrolowany alert i brak paneli — `pw-independent.json` oraz `pw-independent-artifacts/.../error-context.md`.

**Konsekwencja:** po prawidłowej aktualizacji katalogu ustawienia wybranych firm/użytkowników mogą stać się niedostępne w UI, a zwykły zapis preferencji wymusza porzucenie zachowanej podstawy. Nie wykazano zmiany kwot lub uszkodzenia już zapisanych faktur; błąd dotyczy prawidłowej konfiguracji i jej obsługi.

**Minimalny zakres poprawki:** odróżnić odczyt/zachowanie istniejącej, historycznej referencji od nowego wyboru. Na serwerze rozpoznać ten sam zapisany ID i zachować jego istniejący tekst/źródło przed wymaganiem aktualnego wpisu. Nadal wymagać aktualnego poprawnego wpisu przy nowym wyborze. Klient nie może odrzucać utrwalonej preferencji wyłącznie przez brak ID w aktualnej liście; powinien umożliwić pokazanie jej istniejącej treści i reset bez fikcyjnego podmieniania źródła. Dodać regresję zmiany/usunięcia ID z nowego wydania. Nie modyfikować migracji ani historycznych wierszy, nie dodawać nowego systemu konfiguracji.

**Dlaczego trwałe testy tego nie wykrywają:** używają kolejnego wydania z **tym samym ID** i zmienioną treścią. Nie obejmują ważnego przypadku poprawnego wydania, w którym poprzednie ID przestaje występować. Zamrożony snapshot rozwiązał zmianę tekstu, lecz walidacja klienta i kolejność walidacji serwera nadal traktują zapisany wybór jak nowy.

### S5-REAUD-02 — Low: kontrakt przyjmuje tablice zamiast napisów enumów i nie sprawdza nowego pola pochodzenia form-options

**Lokalizacje:**

- `xKsef.Web/src/features/referenceData/VatSettingsClient.ts:14,25,28` — `String(...)` zamiast sprawdzenia rzeczywistego typu.
- `xKsef.Web/src/features/salesInvoices/SalesApiClient.ts:36–38` — kontrola katalogu/defaultTaxCode/defaultExemption nie sprawdza `defaultTaxOrigin`.

**Naruszone wymaganie:** rzeczywista walidacja pełnego VatSettings i nowych danych form-options przed stanem komponentu, w tym błędnych struktur zagnieżdżonych; zakres S5-AUD-04/R05.

**Reprodukcja:** do poprawnego DTO podstawić kolejno:

```json
{"defaultOrigin":["System"]}
{"exemptionOrigin":["System"]}
{"defaultExemption":{"kind":["PolishLaw"],"text":"test"}}
{"company":{"exemptionMode":["None"]}}
```

Produkcja `String(["System"])` daje `"System"`, podobnie dla pozostałych pól. Zarówno GET, jak i odpowiedź PUT przechodzą przez klienta ze strukturą sprzeczną z interfejsem. Przykładowo porównanie trybu w komponencie `p.exemptionMode === 'None'` nie jest już prawdziwe dla przyjętej tablicy. Odrębnie form-options akceptuje `defaultTaxOrigin: {unexpected:true}` razem z poprawnym osadzonym katalogiem.

**Dowód:** osiem własnych prób GET/PUT oczekujących odrzucenia wymienionych tablic otrzymało spełnioną obietnicę; dziewiąta próba błędnego pochodzenia form-options także została przyjęta. `client-independent.json` i `client-probes.test.ts` (pozostała, dziesiąta próba tego pliku potwierdza S5-REAUD-01).

**Konsekwencja i klasyfikacja:** niepoprawne DTO może trafić do stanu i mieć inne znaczenie w dalszych porównaniach/żądaniach. Nie wykazano, że prawidłowy serwer sam generuje takie odpowiedzi, obejścia autoryzacji lub zmiany obliczeń. Dlatego **Low**, nie samodzielny powód blokowania odbioru. Jest to potwierdzone naruszenie wymaganego kontraktu, nie sugestia opcjonalnej biblioteki lub nowej architektury.

**Minimalna poprawka:** wymagać `typeof value === 'string'` dla enumów tekstowych i dopiero porównywać słownik; sprawdzić nowe pole pochodzenia form-options przy zachowaniu wymaganej kompatybilności. Dodać tablice/obiekty w miejscach skalarów do trwałych prób GET/PUT/options. Zachować kontrolowaną obsługę błędu przed aktualizacją stanu.

**Dlaczego istniejące testy przechodzą:** sprawdzają nieznany napis `kind:'Invalid'`, złą listę kodów, null oraz uszkodzony katalog, lecz nie prawidłowo brzmiący enum opakowany w nieprawidłowy typ. Nowe testy options obejmują katalog, nie defaultTaxOrigin.

## 4. Wyniki celowane

Wszystkie źródła nowych prób i wyniki są w `%TEMP%/xksef-stage5-reaudit-20261213/`.

| Uruchomienie | Wynik | Znaczenie |
|---|---:|---|
| .NET trwałe regresje poprawek, VAT, preferencje, historia i hashe + nowy scenariusz zmiany ID | **90/91**, 0 skip | Wszystkie istniejące wybrane przypadki, w tym 11/11 nowych trwałych regresji, przeszły. Jedyna porażka odtwarza S5-REAUD-01. `reaudit.trx`. |
| Dodatkowy pełny przepływ źródła: create → approve → replay create → replay approve → GET → odczyt zatwierdzonego snapshotu | **1/1**, 0 skip | Własny test porównuje dokładnie ID, tekst, wersję, sekwencję, pochodzenie i utrwaloną wartość. `source-replay.trx`. |
| Trwałe testy klienta katalogu, domyślności, VatSettingsClient i ApiClient | **86/86** | Pierwotne malformed DTO i poprawne GET/PUT przechodzą. `react-existing.json`. |
| Własne próby klienta | **0/10** wobec oczekiwanych wymagań | 1 poprawna historyczna odpowiedź niesłusznie odrzucona; 9 błędnych typów niesłusznie zaakceptowanych. Dwie przyczyny opisano powyżej, nie dziesięć odrębnych usterek. `client-independent.json`. |
| Trwałe Playwright poprawek i nawigacji | **15/15**, bez retry/skip | Pierwotne reprodukcje UI, oba zapisy/reset, 409, wersje, zmiana firmy i uprawnienia. `pw-existing.json`. |
| Własny historyczny payload na ekranie | **0/1** wobec wymaganej dostępności | S5-REAUD-01; kontrolowany błąd zamiast panelu dla poprawnej odpowiedzi. `pw-independent.json`. |
| Model EF i historia bazy | Poprawne | Brak zmian modelu od migracji, 23/23 nazwy i niezmieniona publikacja. |

Nowe testy negatywne celowo oczekują prawidłowego zachowania i dlatego kończą się błędem tam, gdzie dowodzą usterki. Nie wyciszano wyjątków, nie zamieniano oczekiwania sukcesu na oczekiwanie istniejącego błędu i nie zmieniano asercji repozytorium. Zestawów nakładających się nie sumuje się jako nowego baseline.

Początkowa konfiguracja Vitest zebrała wyłącznie 86 istniejących testów z powodu różnicy krótkiej/długiej ścieżki TEMP; własne próby wykonano następnie w ich osobnym poprawnie ustawionym root. Wstępne błędy przygotowania zewnętrznego projektu dotyczyły ścieżek wildcard; nie były wynikami produktu. Wnioski opierają się na rzeczywiście odkrytych przypadkach i surowych wynikach, nie na samym kodzie zakończenia procesu.

## 5. Asercje i wiarygodność regresji

Pierwotne asercje nie zostały osłabione:

- test źródła nadal porównuje treść z edycją, a dodatkowo wymaga zapisanej wcześniejszej wersji, sekwencji i ID;
- próby kompletności nadal wymagają konkretnego pola, którego nie zawierało dawne `Value=PLN/23`; nowy format przechodzi;
- test UI nadal wymaga, aby niezapisany checkbox pozostał odznaczony po zapisie użytkownika;
- pierwotny malformed payload nadal musi dać kontrolowany alert, nie stronę routera.

Są wystarczające do wykrycia **pierwotnych** reprodukcji: stary resolver łączyłby nową wersję ze starym tekstem, stare krótkie referencje nie mają wskazanych pól, bezwarunkowe setCompany/setOwn odwróciłoby checkbox, a stary klient dopuściłby catalog:null do renderowania. Dodatkowe próby reaudytu pokazują rzeczywiste granice ich pokrycia. Nie uznano równości samych liczników za dowód poprawności wszystkich warunków publikacji i kontraktów.

Surowe artefakty implementatora w `%TEMP%/xksef-stage5-fixes-20261213/` potwierdzają:

| Zestaw | Przed poprawkami bez WPF | Po poprawkach bez WPF | Nowe |
|---|---:|---:|---:|
| .NET | 4514/4514 | 4525/4525 | 11 |
| GUS offline | 13/13 | 13/13 | 0 |
| React | 813/813 | 835/835 | 22 |
| Playwright standardowy | 276/276 | 286/286 | 10 |
| Playwright API/SQL | 4/4 | 4/4 | 0 |
| Razem | **5620/5620** | **5663/5663** | **43** |

Liczby zweryfikowano z `dotnet-final.trx`, `gus.trx`, `react.json`, `playwright-final.json` i `playwright-real.json`. Porównanie tożsamości .NET jako multizbioru testId + testName daje +11, bez utraty poprzednich przypadków poza świadomym wyłączeniem WPF. Pełne nazwy React/Playwright dają odpowiednio +22 i +10, po 0 usuniętych. Istniejące scenariusze nawigacji zachowały asercje i dostały pełniejszy fixture. Zgodność czterech wcześniejszych scenariuszy Kestrel/SQL oceniono ze źródeł i artefaktów; nie powtarzano ich jako nowej pełnej regresji.

Te wyniki są wiarygodne dla wykonanych przypadków, lecz nie zamykają S5-REAUD-01/02, których nie obejmowały. Nie podwyższają formalnego baseline ani nie zastępują decyzji właściciela.

## 6. Wyłączenie WPF

Potwierdzono dokładnie **249** zachowanych przypadków:

- `xKsef.Tests.Wpf.InvoiceContextIsolationTests` — 149;
- `xKsef.Tests.Wpf.TenantUsersTests` — 16;
- `xKsef.Tests.Wpf.NewUserTests` — 47;
- `xKsef.Tests.Wpf.NewTenantTests` — 37.

Są to cztery klasy konkretnego klienta WPF. Filtr wyłącza namespace `xKsef.Tests.Wpf.`, nie projekt testowy `net10.0-windows`, foldery Infrastructure/Application ani słowo WPF w dowolnej zależności. W surowym końcowym TRX jest 4525 wybranych testów, **0** z tego namespace, **0 skipów**. Poprzednie 4514 przypadków współdzielonych pozostało i dodano 11. Profil uruchomienia nadal włącza testy SQL quota; nie stwierdzono przypadkowego wyłączenia domeny/API/SQL/bezpieczeństwa.

Formalny historyczny 5739/5745 zawierał 243 zaliczone i 6 niezaliczonych testów WPF; jego porównywalny odpowiednik wynosi **5496/5496**. Wynik przed poprawkami 5863/5869 daje **5620/5620** bez WPF. Rachunek jest poprawny; wyłączenia nie nazwano naprawą. **Nie uruchamiano i nie diagnozowano WPF.** Nierozwiązane problemy tego klienta nie stanowią warunku ani przeszkody odbioru etapu 5 zgodnie z nowszą decyzją właściciela, zastępującą ten fragment poprzedniego audytu.

## 7. Migracje, bezpieczeństwo i ograniczenia

`dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build` zwróciło brak zmian modelu. SELECT z roboczej `xKsef` potwierdził te same **23 migracje**, sekwencję publikacji **2**, `central-technical-2026-12-13`, hash `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Nazwy porównano z kodem: 0 różnic. Nie wykonywano migracji ani publikacji tej bazy. Źródła migracji i stany wejściowe pozostały nietknięte.

Własne modyfikacje testowych danych wykorzystywały istniejącą ochronę `SqlServerTestDatabase.VerifyAsync` i izolowane bazy. TestServer blokuje zewnętrzne wywołania. Próby UI korzystały z kontrolowanych lokalnych odpowiedzi, w tym rzeczywistego JSON z izolowanego API. Żadne z tych żądań nie zapisywało danych roboczych ani nie uruchamiało live KSeF/GUS. Nie przywracano interpretacji prawa, nie zgłaszano jej braku jako usterki i nie rozszerzano funkcji/UX etapu.

Reaudyt jest celowany, nie stanowi dowodu braku dowolnych innych usterek. Badanie kodu snapshotów i historycznych hashy połączono z ich trwałymi testami, bez powtarzania wszystkich wielominutowych zestawów finansowych. Rzeczywistą dostępność historycznej preferencji odtworzono przy jednym wybranym ID; kod obu odmów jest wspólny dla pozostałych ID. Dla luki typów wykazano akceptację niepoprawnego DTO, nie twierdzi się, że prawidłowy serwer sam wysyła tablice zamiast enumów.

**Następny wymagany krok:** poprawić S5-REAUD-01 i odtworzyć publikację zmieniającą ID → odczyt → zapis niezwiązanego ustawienia/reset bez utraty zachowanego źródła. R05/S5-REAUD-02 poprawić w wąskim zakresie kontroli typów albo jawnie rozstrzygnąć ryzyko Low przez właściciela. Nie wymagamy nowych warstw, migracji ani napraw WPF. Formalny odbiór etapu pozostaje decyzją właściciela po rozstrzygnięciu Medium.
