# Trzecia runda remediation 7A — S7A-REAUD-R01 — 2027-01-01

**S7A-REAUD-R01 poprawione wykonawczo w zbadanym zakresie. Końcowa obowiązkowa regresja 6747/6747: +32 do kandydata 6715/6715, +240 do formalnego baseline 6507/6507, który pozostaje bez zmian.** Powtórzenie niezmienionych 13 prób HTTP drugiego reaudytu: **13/13 dodatnich asercji**, z rozróżnieniem zgodności nowej trasy i charakterystyki odziedziczonego długu. Cztery przepełnienia chunk-size dają teraz **400 InvalidRequest**; timeout odczytu i limit trailerów zachowują **408/431** zamiast 500.

To **wykonanie remediation i weryfikacja wykonawcy**, nie niezależny reaudyt lub formalne zamknięcie ustalenia. **7A i cały etap 7 pozostają nieodebrane, odbiór wstrzymany do decyzji właściciela, 7B–7J nierozpoczęte.** S7A-REAUD-R01 wymaga osobno zleconego niezależnego reaudytu. Ograniczenia odpowiedzi przed wejściem do aplikacji i po zerwaniu transportu przedstawiono do decyzji właściciela w §8.

## 1. Podstawa, rola i identyfikacja

Właściciel zlecił trzecią ukierunkowaną rundę po [drugim reaudycie](Stage7ASecondReaudit20270101.md). Podstawa obejmuje również [R2](Stage7AReauditRemediation20261231.md), [pierwszy reaudyt](Stage7AReaudit20261231.md), [pierwsze poprawki](Stage7ARemediation20261231.md), [implementację](Stage7AImplementation20261231.md), [przygotowanie](Stage7AImplementationPreparation.md), [kontrakty 7.0](Stage7ContractDecisions20261229.md), zaakceptowany plan i [odbiór 7.0](Stage7PlanAcceptance20261229.md). Nie zmieniano tych dokumentów, migracji lub zależności. Bieżące polecenie ustanawia rolę wykonawczą; nie przypisuje się tej poprawce niezależnego potwierdzenia przez jej wykonawcę.

| Element | Stan |
|---|---|
| Wejście | **2027-01-01T07:04:55.176Z** |
| HEAD / gałąź | **f237f7030f897c4f74f7b14de630ea918037d3da**, master |
| Staging / indeks | Pusty; SHA-256 **7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9** |
| Kandydat wejściowy | **1344 pliki** HEAD wraz z utrwalonym katalogiem roboczym i plikami nieśledzonymi |
| Archiwum wejścia | **1344/1344** zgodnych wpisów; SHA-256 **19DB70AEB3331E2A35C34B03F4601D0A20FF45C27FB61C1E644C1B5E0C0F083E** |
| Chronione wcześniejsze dowody | **13184/13184** unikalnych obiektów manifestów/pieczęci wcześniejszych wykonań, bez rozbieżności na wejściu i na końcu |
| Kontrakty / wcześniejsze migracje | **8/8** zaakceptowanych dokumentów i **50/50** plików 25 dawnych migracji bez zmian |
| Własne dossier | [artifacts/stage7a-remediation3-20270101](../artifacts/stage7a-remediation3-20270101/) |

Kandydatem nie jest sam czysty checkout HEAD. Kod jest **celowo zmieniony** w autoryzowanym zakresie; nie deklaruje się niezmienności audytowanego kandydata 6715 po remediation. Zachowano jego źródła, biblioteki i historyczne dowody. Ostateczne **1269 plików kodu/zasobów/testów innych niż Markdown** oraz sześć bibliotek zestawu końcowego zamrożono i ponownie zweryfikowano. Pięć własnych bibliotek produkcyjnych jest bajtowo zgodnych z uruchamianym końcowym API; **30/30 plików frontendu** pozostaje zgodnych z wcześniejszym buildem.

Dowody: [entry.json](../artifacts/stage7a-remediation3-20270101/entry.json), [archiwum](../artifacts/stage7a-remediation3-20270101/archive-verification.json), [zamrożenie końcowych źródeł i bibliotek](../artifacts/stage7a-remediation3-20270101/verification-freeze.json), kontrola po regresji i końcowy manifest w dossier. Sumy są kontrolą lokalnych bajtów, nie dowodem zewnętrznej archiwizacji lub automatycznej kompletności każdej asercji.

## 2. Analiza całej ścieżki ingressu i przyczyny

Przejrzano parser i pump Kestrel dla HTTP/1 chunked, Content-Length, wspólny MessageBody, HTTP/2, strumień żądania, EnableBuffering, filtry MVC, CSRF, model binding i handler profilu. W aplikacji nie ma RequestDecompression ani własnego parsera ramek. Produkcyjny filtr czyta z Request.Body; pomocniki testowe wysyłają surowe ramki i dekodują odpowiedź wyłącznie do asercji.

1. **TLS / linia żądania / nagłówki / wybór body:** mogą zostać odrzucone przez Kestrel przed pipeline’em aplikacji. Kontroler nie otrzymuje takiego żądania.
2. **Autoryzacja:** sesja, tenant i prawa są sprawdzane przed resource filter. Natywny RequestSizeLimit ustawia budżet transportu PUT.
3. **Filtr ingressu:** osobno sprawdza 32000 B payloadu, buforuje najwyżej 32001 B i dopiero po całym poprawnym body przewija strumień. W tym miejscu dostępny jest błąd parsera lub odczytu; akcja jeszcze nie działa.
4. **CSRF i model binding:** następują po filtrze body. Niepoprawny JSON trafia do istniejącej odpowiedzi walidacji modelu 400 InvalidRequest, walidacja do istniejących reguł. Nie używa się błędu składni jako potwierdzenia zapisu.
5. **Application / transakcja / COMMIT / odpowiedź:** pozostają poza zakresem przechwytywania ingressu. Awaria w tej fazie nadal może oznaczać nieznany wynik.

### 2.1. Dlaczego poprzednia poprawka była niekompletna

W Kestrel 10.0.16 błędy prefiksu, separatora, rozszerzeń i trailerów nie zawsze mają ten sam typ. Błędy składni dają BadHttpRequestException; arytmetyka chunk-size opiera się na checked int, a jej przepełnienie jest opakowane w **IOException z wewnętrznym OverflowException**. Pump przekazuje ten sam błąd przez pipe do odczytu aplikacji. Zmiana Stream na BodyReader nie usuwa tej przyczyny. [Źródło parsera i pump 10.0.16](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1ChunkedEncodingMessageBody.cs).

R2 przechwytywała wyłącznie BadHttpRequestException 400/413. Słusznie pozostawiła ogólne I/O jako unknown, lecz nie rozróżniła **znanego parserowego IOException od awarii I/O serwera**. Testy obejmowały tylko dwa zwykłe błędy ramek, a ujemny test I/O miał syntetyczny błąd magazynu. Nie pokrywało to rodziny przepełnień dla cyfr i obu wielkości liter hex. Analogicznie poza mapowaniem pozostawały **408 odczytu body i 431 trailerów**; rzeczywiste dodatkowe red tej rundy potwierdziły 500 także dla tych trzech transmisji.

### 2.2. Rozdzielone klasy błędów

| Klasa / faza | Rozstrzygnięcie |
|---|---|
| Zwykła wadliwa składnia prefix/extension/suffix/trailer w odczycie | **400 InvalidRequest**, sanitowane ProblemDetails |
| Parserowe przepełnienie rozmiaru chunku | **400 InvalidRequest**, rozpoznanie opisane w §3 |
| Payload >32000 B lub nadmierny framing | **413 PayloadTooLarge**; limity niezmienione |
| Kestrel BadHttpRequestException 408 w odczycie | Zachowany **408**, odrębny sanitowany tytuł timeoutu i istniejący kod InvalidRequest |
| Kestrel BadHttpRequestException 431 w odczycie trailerów | Zachowany **431**, sanitowany tytuł limitu nagłówków i istniejący kod InvalidRequest |
| Reset/abort połączenia, OperationCanceled/TaskCanceled | Nie są zmieniane w pewną odmowę 400; możliwe zakończenie bez odpowiedzi |
| Zwykłe I/O, brak pliku, błąd współdzielenia, fałszywy podobny komunikat, zwykłe przepełnienie aplikacji | Oryginalny wyjątek; dalej sanitowane **500 UnexpectedError**, bez fałszywej klasyfikacji klienta |
| Wyjątek po wejściu do dalszego pipeline’u | Nie jest przejmowany przez catch ingressu, także przy identycznym pochodzeniu parserowym |
| Odrzucenie nagłówków przed aplikacją | Natywny status Kestrel; brak możliwości dodania kontrolerowego ProblemDetails, §8 |

408 i 431 zachowują rozróżnienie platformy; nie utworzono nowego kodu błędu biznesowego ani mechanizmu retry. UI i kontrakt nieznanego wyniku pozostają bez zmian. Nie dodano globalnego przejmowania innych tras lub dowolnych wyjątków 4xx/5xx.

## 3. Wybrane rozwiązanie

Jedyna zmiana produkcyjna dotyczy [SellerProfileController.cs](../xKsef.Api/Controllers/SellerProfileController.cs), filtra SellerProfileBodyLimitAttribute. Nowy catch jest nadal **przed bindingiem i akcją**. Uznaje IOException za potwierdzone przepełnienie parsera tylko przy łącznym spełnieniu:

- HTTP/1.1; dokładny typ IOException i dokładny wewnętrzny OverflowException;
- TargetSite wskazuje statyczne CalculateChunkSize w Http1ChunkedEncodingMessageBody;
- deklarujący typ należy do **tego samego załadowanego assembly co publiczny KestrelServerOptions**, z oczekiwaną pełną nazwą typu;
- token RequestAborted nie jest anulowany, a odpowiedź jeszcze się nie rozpoczęła.

To inspekcja standardowych metadanych wyjątku. Aplikacja **nie wywołuje prywatnych metod Kestrel, nie parsuje hex lub HTTP i nie dopasowuje treści komunikatu**. Dopasowanie samego napisu lub InnerException byłoby zbyt szerokie. Użycie prywatnej metody platformy w testach służy wyłącznie wytworzeniu rzeczywistego wyjątku; dodatkowe próby HTTP weryfikują jego rzeczywistą drogę przez serwer.

Nie ma bezwarunkowego IOException→400. Brak rozpoznawalnego pochodzenia, inny protokół, anulowanie, rozpoczęta odpowiedź lub inny etap zachowują istniejącą ścieżkę unknown. Rozpoznane przepełnienie jest logowane jako warning **z wyjątkiem i traceId**; klient otrzymuje sanitowany problem bez parsera/stosu/danych. Rzeczywiste błędy serwera zachowują diagnostykę i 500. Nie wyłączono limitowania, nie zmieniono Kestrel/insecure parsing, TLS, zależności, tenantów, praw, finansów, modelu lub migracji.

Zachowano dokładnie **32000 B całego payloadu UTF-8**, odczyt/bufor najwyżej **32001 B**, pojedynczy odczyt do 4096 B i skończony budżet transportu **416025 B**. Filtr nadal działa po autoryzacji i przed CSRF; dopiero w pełni przeczytane poprawne body trafia dalej. Wspólna fabryka ProblemDetails zachowuje code/traceId i MIME.

Wybór jest ograniczonym adapterem zgodności ze zweryfikowaną platformą, zamiast nowego parsera lub zmiany pakietów. **Zależność od tożsamości metody/typu jest jawnym ryzykiem utrzymaniowym:** zmiana Kestrel, obfuskacja, trimming/AOT lub usunięcie metadanych wymagają ponowienia tych prób. Przy braku rozpoznawalnego źródła nie nastąpi automatyczne poszerzenie klasyfikacji; pozostaje unknown. Nie deklaruje się obsługi takich niezweryfikowanych wariantów hostingu.

## 4. Trwałe testy i red/green

Dodano wyłącznie dwa nowe pliki testowe; dawnych testów, asercji i timeoutów nie zmieniano.

| Nowy plik | Pokrycie |
|---|---|
| [SellerProfileIngressTests.cs](../xKsef.Tests/Integration/SellerProfileIngressTests.cs) — **16 .NET** | 4 rzeczywiste wyjątki platformowego mnożenia/dodawania chunk-size; 2 statusy 408/431; 5 podobnych/transportowych wyjątków; wyjątek parsera downstream; 3 negatywne konteksty (abort/started/HTTP2); rzeczywiste oczekiwanie ReadAsync na token i jego anulowanie |
| [seller-profile-ingress.spec.ts](../xKsef.Web/tests/stage7a/seller-profile-ingress.spec.ts) — **16 HTTP/SQL** | 4 przepełnienia w podzielonych zapisach TLS; 6 błędów składni; 431 trailerów; 408 dla CL/chunked; 2 przypadki transportu HTTP1 z reset/EOF; HTTP2 RST_STREAM |

Próby malformed tworzą profil i porównują przed/po pełne rekordy profili z audytem i RowVersion, faktury/Party oraz liczniki biznesowe. Testy przepełnień wykonują później jawny skorygowany zapis, a rozłączenia kontrolny odczyt. Nie deklaruje się braku technicznych aktualizacji sesji/CSRF. Timeouty i rozłączenia nie są testami utraty wyniku po COMMIT. Dawne pełne testy unknown, awarii COMMIT i utraty odpowiedzi pozostały w regresji.

| Wykonanie | Wynik / znaczenie |
|---|---|
| Red HTTP na niezmienionym wejściowym API | **0/4, cztery failed:** 80000000, ffffffff, 100000000, FFFFFFFFF → 500 zamiast 400; pełny SQL identyczny |
| Red nowych testów .NET | **7 passed /4 failed** z 11 przypadków; cztery błędy są rzeczywistym platformowym IOException przed klasyfikacją, nie zasymulowanym komunikatem |
| Pierwszy celowany green .NET | **14/14** po dodaniu rozpoznania pochodzenia; przed późniejszymi dwoma przypadkami 408/431 |
| Pośrednie pełne realne 7A, pierwsza poprawka bez 408/431 | **43 passed /3 failed** z 46; failed to nadmierne trailery i dwa timeouty, każde 500 zamiast 431/408. Pozostałe klasy, w tym cztery przepełnienia, przechodzą |
| Końcowe realne 7A na ostatecznym API | **46/46**, w tym wszystkie nowe 16; brak failed/skipped/flaky/retry |
| Końcowy .NET | **4917/4917**, w tym wszystkie nowe 16 oraz wszystkie dawne 4901 |

Dowody: red.json, red-dotnet/ingress.trx, target/ingress.trx, real-stage7a.json/log/exit i osobne [final-real-stage7a.json](../artifacts/stage7a-remediation3-20270101/final-real-stage7a.json). Przechowano screenshoty/trace, surowe odpowiedzi i porównania SQL. Green nie zastępuje wcześniejszego red.

## 5. Powtórzenie 13 prób drugiego reaudytu i dodatkowe I/O

Skopiowany replay13.spec.ts ma **identyczne bajty** jak independent.spec.ts drugiego reaudytu: SHA-256 **17CED78D2EA2743EBCC1A7B9FB89B80FF541DFCEF1AADFECFF7AE660B041CAB2**. Zachowano wszystkie 13 tytułów, oczekiwań i porównań stanu. To wykonawcze powtórzenie materiału audytowego, nie nowy niezależny audyt.

**Końcowo 13/13 dodatnich asercji**, bez retry, na osobnym świeżym hoście po buildzie końcowego API. W tym **12/12 zgodności nowej trasy**: pięć odmian malformed, cztery warianty granic 31999/32000/32001, skrajny framing, ochrona sesji/tenanta/CSRF/Manage i HTTP2. Pierwotne failed nineDigits daje teraz 400 InvalidRequest z traceId i bez zmiany danych. Pośrednie 13/13 na pierwszym wariancie poprawki również zachowano, bez liczenia 26 jako nowych przypadków.

Trzynasty SA06 pozostaje **charakterystyką odziedziczonego długu**: cztery stare +1 B Products/create/resolve/compare nadal dają 500 zamiast 413, bez mutacji. To normatywnie **0/4 zgodnych odpowiedzi 413**, mimo dodatniej asercji charakterystyki. Nie naprawiono S6B-AUD-R03 i nie zwiększono sumy obowiązkowej o te próby.

Dodatkowy [program rzeczywistych błędów OS I/O](../artifacts/stage7a-remediation3-20270101/server-io-src/Program.cs) wykonał **2/2**: odczyt nieistniejącego własnego pliku i naruszenie współdzielenia własnego otwartego pliku. Filtr zachował oryginalną tożsamość wyjątków (także dokładne IOException), a produkcyjny handler zwrócił sanitowane 500 UnexpectedError bez ścieżki w odpowiedzi. Tymczasowy plik usunięto. Nie wymuszano awarii dysku/bazy właściciela. [Wynik](../artifacts/stage7a-remediation3-20270101/server-io/server-io-results.json).

## 6. Pełna obowiązkowa regresja

| Zestaw | Formalny 6507 | Wejściowy 6715 | Ostateczne wykonanie | Przyrost |
|---|---:|---:|---:|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. |4794|4901|**4917/4917**|+16|
| GUS offline |13|13|**13/13**|0|
| React |1223|1269|**1269/1269**|0|
| Standardowy Playwright |409|434|**434/434**|0|
| Rzeczywiste React–API–SQL |68|98|**114/114**|+16|
| **Razem** |**6507**|**6715**|**6747/6747**|**+32**|

Wybrano całe końcowe zestawy. **0 failed/skipped/flaky/aborted w końcowej regresji.** Standardowy Playwright to **jeden pełny przebieg, workers=1, retries=0**, 22,41 min; frontend bez zmian funkcjonalnych. .NET ma jeden pełny **końcowy** przebieg na ostatecznej bibliotece, poprawny układ final-candidate/bin/Debug/net10.0-windows oraz GusQuota.Sql.runsettings z SQL quota. Zachowano wcześniejszy pełny przebieg pośredni, a nie scalono go z podzbiorem powtórzeń. GUS to wyłącznie 13 testów bezpieczeństwa offline.

Sześć końcowych zestawów realnych: **VAT 4/4, produkty 13/13, sources 5/5, 6C 17/17, 6D 29/29, 7A 46/46**. Każdy miał świeżą własną bazę, host i keyring, guard PID/ścieżki/rzeczywistego celu SQL oraz blokadę outbound. Obejmują 100000 produktów, do 10000 linii, równoległe zapisy i replay. TypeScript, Vite, licencje i diagnostyki npm test przeszły; zastane ostrzeżenia kompilatora/NuGet pozostają w logach, bez aktualizacji pakietów.

Multizbiory nazw potwierdzają zachowanie wszystkich przypadków **6715, 6706, 6656 i 6507** w ich zestawach. Nie usunięto ani nie przemianowano dawnych rejestracji. **Formalny baseline 6507 bez zmian**, przyrost 240 do niego jest wynikiem wykonania, nie decyzją odbiorową. [Statystyki, nazwy, porównania, wszystkie wykonania](../artifacts/stage7a-remediation3-20270101/regression-summary.json).

## 7. Wszystkie bieżące wykonania i skutki uboczne

| Próba | Rozliczenie |
|---|---|
| Zamrożenie/archiwum |1344/1344 wejścia i 13184 historycznych obiektów zgodne; staging pusty |
| Red HTTP / .NET |Cztery rzeczywiste 500 i cztery odpowiednie failed .NET; zachowane raw/trace/TRX |
| Pierwsza kompilacja poprawki |Failed: niejednoznaczny import BadHttpRequestException po dodaniu namespace Kestrel. Poprawiono alias publicznego KestrelServerOptions, bez zmiany asercji; pierwszy log/exit zachowany |
| Pierwszy runner Web |React 1269/1269 i licencje dodatnie; TypeScript zatrzymał build z powodu typu alpnProtocol na Socket/TLSSocket w nowym teście. Poprawiono wyłącznie jawny typ TLS. Standard nie wystartował w tym runnerze; później osobny udany build i jeden pełny standard |
| Celowany green |14/14; dodatkowy przebieg poza 6747 |
| Pośredni pełny .NET/GUS |**4914/4915, jeden failed**, GUS 13/13; biblioteka przed dodatkiem 408/431 i dwóch testów. Błąd starego testu blokad omówiono poniżej; wyniku nie wybrano jako końcowego |
| Pośrednie sześć realnych konfiguracji |Dawne 5 zestawów dodatnie, 7A 43/46 z trzema wymienionymi failed. W czasie pracy dodano dalsze przypadki, więc nie przypisuje się jednego końcowego snapshotu całej tej serii. Pełne sześć zestawów powtórzono na końcowych źródłach/API |
| Pośrednie i końcowe replay13 |Po 13/13 asercji; zachowane osobne hosty/JSON/exit/output. Końcowy po wszystkich końcowych realnych zestawach |
| Ostateczna regresja |6747/6747 z §6; bez automatycznych retry i bez sklejania podzbiorów |
| Platforma i OS I/O |Osobno 3/3 dodatkowe próby platformy (cztery natywne odmowy, największy obsługiwany prefiks/puste body i izolacja drugiego zapisu na tym samym połączeniu po overflow) oraz 2/2 rzeczywistych awarii I/O; poza sumą |
| Pierwszy próbnik platformy |**2 passed /1 failed**: błędne własne oczekiwanie 501 dla samego Transfer-Encoding:gzip zamiast rzeczywistego 400. Czwarty wariant nagłówków nie został w tej próbie osiągnięty. Zachowano źródło próbnika, JSON/log/exit i kontekst failed. Skorygowano wyłącznie orakl własnego narzędzia; pełne 3/3 powtórzono na nowym hoście, z surową odpowiedzią zapisywaną przed asercją |
| Dodatkowa obserwacja starego testu produktu |Osobno **1/1** na bibliotece wejściowej i **1/1** na końcowej, po zakończeniu pozostałych runnerów; bez zmian testu lub timeoutów |

Przebiegi .NET miały osobne biblioteki, katalogi wyników, korzenie dowodów i własne bazy. Nie zatrzymywano ich ani nie usuwano niekorzystnych wyników. Pośrednie pomiary zachowano bajtowo w intermediate-measurements z [manifestem kopii](../artifacts/stage7a-remediation3-20270101/intermediate-measurement-archive.json) przed zapisami końcowej serii. Wszystkie wcześniejsze failed/interrupted/red oraz ograniczenia dwóch audytów i dwóch remediation pozostają zachowane; nie odtwarzano ich jako nowych dodatnich wykonań. W tej rundzie nie było przerwanych wykonań testów.

**REM3-O01 — otwarta obserwacja wykonawcy poza poprawką ingressu.** Pośredni pełny .NET zawiera failed ProductBatchPreservesPerProductWaitsBeyondDefaultCommandTimeout: ProductVersionConflict po około 39 s. Źródło ProductWriteGuard wskazuje wynik **-1 sp_getapplock**, czyli wyczerpanie istniejącego **10 s budżetu jednej blokady**, a nie 30 s command timeout; cały command ma 70 s dla czterech produktów. Stary test obserwuje cztery oczekiwania i planuje rollback holderów po 8 s każdego. Wystąpiło to przy równoległych runnerach, lecz nie zebrano śladu pozwalającego ustalić dokładny udział harmonogramu/obserwatora/SQL w przekroczeniu danego budżetu. Nie nazywa się tej przyczyny rozstrzygniętą ani naprawioną późniejszym sukcesem.

Test, repozytorium i guard są bajtowo niezmienione względem wejścia; wywołują bezpośrednio produkty, bez poprawianego kontrolera/filtra HTTP. Ostateczny pełny 4917/4917 oraz dwie osobne próby po zakończeniu pozostałych runnerów (stara biblioteka 1/1 i końcowa 1/1) nie odtworzyły problemu. **Nie zmieniono asercji, 8 s opóźnień, 10 s budżetu lub testu dla uzyskania sukcesu.** Obserwacja pozostaje jawna dla właściciela/reaudytora, bez automatycznego przypisania wcześniejszej akceptacji ryzyka i bez naprawy produktów poza zakresem. Dowody: pośredni dotnet/regression.trx i log, observation-{baseline,final}/observation.trx, odpowiadające logi/exit.

Poprawki S7A-AUD-R01–R05 pozostają skuteczne w końcowych zestawach: kanoniczny profil 22176 B CL/chunked i progi, kontrolowane 409 blokady, poprawna diagnoza UI/jawny retry, Missing w historii bez ponownego powiązania, powiązania błędów i fokus. Backend transakcyjny, SQL/EF, źródło, UI, finanse i limity starszych tras nie zmieniły się w tej rundzie. Dodatkowe błędy 408/431 i overflow są zatrzymywane przed biznesowym zapisem; nie ustanawiają gwarancji otrzymania odpowiedzi po COMMIT.

## 8. Ograniczenia platformy — dowody i kwestia do decyzji właściciela

W [końcowej próbie platformowej](../artifacts/stage7a-remediation3-20270101/platform-final.json) pasywny startup filter zapisywał wejście do aplikacji dla trasy profilu, bez modyfikowania zachowania żądania. Poprawny kontrolny PUT/GET był widoczny; podczas czterech natywnych odmów licznik wejść nie zmienił się, a SQL pozostał identyczny:

| Natywne wejście | Odpowiedź Kestrel |
|---|---|
| Dwa sprzeczne Content-Length |400|
| Ujemny Content-Length |400|
| Nieobsługiwane Transfer-Encoding:gzip |400|
| Nadmierny nagłówek |431|

Nie są to kontrolerowe ProblemDetails i nie przedstawia się ich jako czterech aplikacyjnych 400 InvalidRequest. Ta faza występuje przed wywołaniem pipeline’u; kontroler i jego filtry nie mogą zmienić odpowiedzi. [Mechanizm przetwarzania Kestrel](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/HttpProtocol.cs), [dobór body i transfer coding](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1MessageBody.cs).

Trwałe próby reset/EOF HTTP1 porównują SQL i kończą kontrolnym poprawnym odczytem; zamknięty peer nie ma gwarancji odpowiedzi. Kestrel celowo zamyka połączenie przy nieoczekiwanym końcu contentu przed zgłoszeniem błędu. HTTP2 RST_STREAM kończy strumień kodem CANCEL (8), bez odpowiedzi HTTP i bez mutacji; nie można dosłać mu ProblemDetails. Nie utożsamia się tego z kontrolowanym 400 ani z dowodem rollbacku dowolnej już rozpoczętej operacji. [Zakończenie contentu HTTP1](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1MessageBody.cs), [anulowanie odczytu HTTP2](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http2/Http2MessageBody.cs).

408 od minimalnego tempa odczytu jest inną sytuacją: Kestrel budzi oczekujący read, a połączenie może jeszcze przenieść odpowiedź 408; oba rzeczywiste warianty CL/chunked to potwierdziły. Osobna próba największego obsługiwanego prefiksu 7fffffff bez danych również daje 408, a nie fałszywe 400 za przepełnienie; poprawny końcowy pusty chunk bez JSON daje istniejące 400 walidacji wejścia. Po obu profil pozostaje identyczny i jawny skorygowany PUT działa. Nie wyłączono ochrony tempa odczytu. [Timeout HTTP1](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1Connection.cs).

Osobny test keep-alive z przepełnieniem i dopisanym do tego samego połączenia poprawnie uwierzytelnionym PUT potwierdził 400, brak wejścia drugiego PUT do aplikacji i brak mutacji. Odrzucenie nie pozwala potraktować kolejnych bajtów uszkodzonej transmisji jako nowego zapisu profilu.

**Do decyzji właściciela i osobnego reaudytu:** uznanie granicy normalizacji na poziomie aplikacji — jednolite 400 InvalidRequest dla rozpoznanego wadliwego body odczytywanego przez aplikację, zachowane 408/431/413 oraz natywne odrzucenia przed aplikacją i zakończenie bez odpowiedzi po zerwaniu transportu. Wykonawca nie rozszerza kontraktu na dostarczenie JSON po zamknięciu połączenia lub przed przekazaniem żądania do pipeline’u aplikacji. Nie wprowadzano parsera, liberalnego proxy lub obchodzenia limitów, aby uzyskać pozorną jednolitość.

## 9. Zakres plików, dziedziczone Low i przekazanie

| Plik | Zmiana |
|---|---|
| xKsef.Api/Controllers/SellerProfileController.cs |Jedyna produkcyjna: ograniczona klasyfikacja znanego błędu parsera, statusy 408/431, fabryka sanitowanego problemu i warning z traceId|
| xKsef.Tests/Integration/SellerProfileIngressTests.cs |Nowy: 16 trwałych przypadków .NET|
| xKsef.Web/tests/stage7a/seller-profile-ingress.spec.ts |Nowy: 16 rzeczywistych przypadków HTTP/SQL|
| xKsef.Web/tests/stage7a/README.md |Aktualny opis 46 przypadków i ograniczeń transportu|
| docs/Stage7ASecondReauditRemediation20270101.md |Niniejszy raport wykonawczy|

Pozostałe pliki wejścia nie zmieniły się. Dodatkowe narzędzia i wyniki są w ignorowanym dossier. **S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte Low**, bez zmiany severity lub warunków. Nie powtarzano całej kampanii E9 z korelacją wszystkich operacji i nie uzupełniono historycznych luk; jeden dodatni standard nie wyjaśnia dawnych timeoutów. Parser guardu SQL nie stał się pełnym parserem, finanse/rabaty bez zmian. **4B-B Deferred; WPF poza rozwojem i obowiązkową regresją, problemy zachowane.**

Cleanup potwierdza **17/17 własnych hostów/baz/keyringów**, w tym red, obie serie realne, oba replay13 i oba próbniki platformy. Fixture obu pełnych przebiegów .NET i dwóch dodatkowych prób produktu zakończyły disposal; plik OS I/O nie istnieje. Końcowy katalog zawiera te same **11 historycznych baz testowych**, z niezmienionymi nazwami, datami i stanem. Nie modyfikowano bazy właściciela lub live KSeF/GUS. Nie wykonywano stagingu, commita lub push. [Cleanup](../artifacts/stage7a-remediation3-20270101/owned-cleanup.json), końcowa weryfikacja kandydata, manifest i pieczęć w dossier wiążą dowody z wynikiem.

Ograniczenia: Windows/Chromium, LocalDB, runtime .NET 10.0.16 i lokalne Kestrel; bez HTTP3, produkcyjnego proxy/IIS, wielu węzłów, całego RSS lub SLA. Adapter wyjątków wymaga retestu przy zmianie platformy. Surowe dowody pozostają lokalne i ignorowane przez Git; **zewnętrznej kopii nie wykonano**, czysty klon ich nie zawiera. Zachowano wszystkie wcześniejsze artefakty i jawne ograniczenia dowodowe.

**Przekazanie do osobno zleconego niezależnego reaudytu S7A-REAUD-R01 oraz decyzji właściciela, w tym ograniczeń §8.** Nie zamyka się formalnie ustalenia lub 7A, nie aktualizuje formalnego baseline i nie rozpoczyna 7B–7J. Po raporcie praca zatrzymana w oczekiwaniu na właściciela.
