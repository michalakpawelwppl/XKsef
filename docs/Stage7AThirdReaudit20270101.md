# Trzeci niezależny reaudyt 7A — 2027-01-01

**Wynik częściowo pozytywny. Pełna obowiązkowa regresja: 6747/6747, bez failed/skipped/flaky/aborted w tych końcowych zestawach. S7A-REAUD-R01 pozostaje otwarte Low, poprawione częściowo: rozpoznany błąd parsera nadal daje 500 w HTTP/1.0. REM3-O01 rozstrzygnięte technicznie jako odziedziczony problem testowy zależny od czasu wykonania; nie jest regresją implementacji 7A ani samodzielną przeszkodą odbioru.**

**Rekomenduję nadal wstrzymać formalną akceptację całego 7A do rozliczenia pozostałego wariantu S7A-REAUD-R01.** Dodatnia regresja nie zastępuje wyniku własnych prób: **18 passed / 2 failed**. Nie stwierdzono nowego Critical/High/Medium; pozostaje jeden nierozliczony Low w zakresie 7A. Poprzednie pięć poprawek i runbook M7-A rekomendowane do formalnego zamknięcia przez właściciela. Pięć odziedziczonych Low pozostaje otwartych na dotychczasowych warunkach.

**Formalny baseline 6507/6507 bez zmian.** Nie dokonuję formalnej akceptacji lub zamknięcia ustaleń. 7A i etap 7 pozostają nieodebrane; 7B–7J nierozpoczęte. Raport nie jest zgodą na wdrożenie.

## 1. Rola, podstawa i utrwalony kandydat

Praca wyłącznie w roli niezależnego audytora, w odrębnej sesji od implementacji i trzech rund remediation. Nie poprawiano kodu aplikacji, istniejących testów, kontraktów, konfiguracji produktu, migracji lub zależności. Własne próbniki i testy są w ignorowanym [dossier trzeciego reaudytu](../artifacts/stage7a-third-reaudit-20270101/). Jedynym nowym dokumentem poza nim jest niniejszy raport. Nie używano podagentów ani nie wykonywano stagingu, commita lub push.

Podstawa: [trzecia remediation](Stage7ASecondReauditRemediation20270101.md), [drugi reaudyt](Stage7ASecondReaudit20270101.md), [druga remediation](Stage7AReauditRemediation20261231.md), [pierwszy reaudyt](Stage7AReaudit20261231.md), [pierwsze poprawki](Stage7ARemediation20261231.md), [pierwotny audyt](Stage7AIndependentAudit20261231.md), [implementacja](Stage7AImplementation20261231.md), [przygotowanie](Stage7AImplementationPreparation.md) i [runbook M7-A](Stage7AM7AOperatorRunbook.md). Wiążące pozostają zaakceptowane [kontrakty 7.0](Stage7ContractDecisions20261229.md), [plan](Stage7SalesInvoiceFormImplementationPlan.md), aktualna analiza, audyt/reaudyt planu i [formalny odbiór 7.0](Stage7PlanAcceptance20261229.md). Zachowano wszystkie 18 decyzji oraz granicę O01: pełne przyjmowanie/odświeżanie Seller i U06 nie są odbierane w 7A zamiast 7C/7I.

| Element | Potwierdzony stan |
|---|---|
| Utrwalenie wejścia | **2027-01-01T12:16:38.790Z** |
| HEAD / gałąź | **f237f7030f897c4f74f7b14de630ea918037d3da**, master |
| Lokalny origin/master | Taka sama referencja; bez fetch lub nowej kontroli zdalnego serwera |
| Indeks, SHA-256 | `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9` |
| Staging | Pusty na wejściu i na końcu |
| Przedmiot audytu | **1347 plików** HEAD wraz z utrwalonym katalogiem roboczym i plikami nieśledzonymi |
| Zgodność z końcowym kandydatem remediation R3 | **1347/1347**; kod/zasoby/testy inne niż Markdown **1269/1269** |
| Własne archiwum źródeł | **1347/1347** zgodnych wpisów; SHA-256 `AFBB9CB92EC7D311A41A5C4463B381054D2565329547F5D2C27949991DEDDB54` |
| Chronione wcześniejsze obiekty dowodowe | **15373/15373**, bez rozbieżności na wejściu, w trakcie i na końcu |
| Zaakceptowane dokumenty / stare migracje | **8/8** dokumentów i **50/50** plików 25 wcześniejszych migracji bez zmian |
| Niezależny build | **5/5** bibliotek produkcyjnych oraz xKsef.Tests.dll bajtowo identyczne z końcowym kandydatem R3; API używa tych samych bibliotek produkcyjnych |
| Frontend | **30/30** plików identycznych z wcześniejszym buildem |

Nie utożsamiam kandydata z czystym checkoutem HEAD. R3 zmieniła wyłącznie produkcyjny SellerProfileController.cs i opis testów README; dodała dwa pliki testowe oraz swój raport. Nie usunęła żadnego pliku wejścia ani nie zmieniła starych testów. Niezależnie potwierdzono ten zakres względem wejścia R3, zamiast przypisywać jej cały roboczy diff 7A.

Dowody: [wejście i pełne sumy](../artifacts/stage7a-third-reaudit-20270101/candidate-entry.json), [archiwum](../artifacts/stage7a-third-reaudit-20270101/archive-verification.json), [zakres R3, biblioteki i red/green](../artifacts/stage7a-third-reaudit-20270101/review-evidence.json), kontrola w trakcie oraz [kontrola końcowa](../artifacts/stage7a-third-reaudit-20270101/candidate-final-verification.json). Sumy potwierdzają lokalne bajty; nie oznaczają zewnętrznej archiwizacji ani automatycznej poprawności asercji.

## 2. S7A-REAUD-R01 — skuteczność i pozostała niezgodność

### 2.1. Co zostało skutecznie poprawione

[Filtr ingressu](../xKsef.Api/Controllers/SellerProfileController.cs) obejmuje odczyt przed bindingiem/akcją. `next` znajduje się poza jego catch. BadHttpRequestException 400/408/431 zachowuje właściwy status, a 413 daje PayloadTooLarge. Rozpoznanie parserowego IOException wymaga dokładnego typu z dokładnym OverflowException, statycznego CalculateChunkSize, oczekiwanej pełnej nazwy typu i **tego samego załadowanego assembly co KestrelServerOptions**. Dodatkowo wymagane są HTTP/1.1, brak anulowania oraz nierozpoczęta odpowiedź. To rozpoznanie pochodzenia wyjątku, nie dopasowanie komunikatu lub własny parser HTTP.

Przyczyna poprzednich 500 w HTTP/1.1 została usunięta: Kestrel opakowuje checked overflow rozmiaru chunku w IOException, podczas gdy inne rodzaje wadliwego framingu zgłasza jako BadHttpRequestException. R3 rozróżnia te ścieżki. Potwierdzają to rzeczywiste próby, granica wyjątków oraz [kod Kestrel 10.0.16](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1ChunkedEncodingMessageBody.cs).

Nie ma bezwarunkowego IOException→400. Własne **44 obserwacje** granicy obejmują statusy 400/401/403/404/408/413/415/422/431/499/500/503 w ingressie i downstream, rzeczywiste wyjątki platformowego parsera oraz błędy podobne, transportowe i anulowania. Obejmują również charakterystykę wyłączenia HTTP/1.0 — jej dodatnia asercja nie jest oceną zgodności tego wyłączenia. Dodatkowa **1/1** próba z identyczną pełną nazwą typu i statycznej metody w **innym assembly** zachowała oryginalny wyjątek. **2/2 rzeczywistych błędów OS I/O** — brak własnego pliku i naruszenie współdzielenia — pozostały sanitowanymi 500 UnexpectedError, bez ujawnienia ścieżki klientowi. Wyjątki dalszego pipeline’u, w tym parserowe IOException, nie są przejmowane jako odmowa ingressu.

Pozostały dokładnie: **32000 B całego payloadu UTF-8**, odczyt/bufor najwyżej **32001 B**, pojedynczy read najwyżej 4096 B oraz skończony budżet framingu **416025 B**. Autoryzacja nadal poprzedza licznik, licznik poprzedza CSRF. Zachowano kontrolę sesji/tenanta/Manage, bez dopisania praw. Dla poprawnego framingu 31999/32000/32001 daje **200/200/413** przy Content-Length, chunked w różnych podziałach oraz HTTP/2. Kanoniczny profil 22176 B, skrajne ośmiocyfrowe prefiksy i granica przed CSRF przechodzą trwałą regresję.

Rozpoznane przepełnienia HTTP/1.1 mają Warning z wyjątkiem i traceId, a odpowiedź nie zawiera szczegółów parsera. Nie zmieniono istniejącej konfiguracji obsługi rzeczywistych awarii serwera i ich ścieżki wyjątków. Nie poświadczam kompletności zewnętrznego monitoringu wszystkich 500. SQL/EF, migracje, finanse, dane profilu, frontend i poświadczenia nie zostały zmienione w R3.

Dowody: [44 obserwacje](../artifacts/stage7a-third-reaudit-20270101/boundary-result.json), [inny assembly](../artifacts/stage7a-third-reaudit-20270101/origin-spoof-result.json), [rzeczywiste I/O](../artifacts/stage7a-third-reaudit-20270101/server-io/server-io-results.json), pełne 7A i powtórzenie 13 prób.

### 2.2. Pozostały wariant: HTTP/1.0 dociera do aplikacji

**S7A-REAUD-R01: Low, nadal otwarte, poprawione częściowo.** Na świeżym, zwykłym hoście bez dodatkowego obserwatora wysłano uprawniony PUT z sesją, tenantem i CSRF, `HTTP/1.0`, Transfer-Encoding:chunked i wyłącznie prefiksem `80000000\r\n` albo `ffffffff\r\n`. Każdy dał **500 application/problem+json, UnexpectedError**, zamiast kontrolowanego błędu wejścia. Pełny porównywany stan SQL pozostał identyczny. To dwa rzeczywiste failed TA02 w zestawie **18/20**, nie błąd runnera.

Następnie na **drugiej świeżej bazie/hoście** pasywny observer wejścia i FirstChanceException potwierdził:

| Ten sam prefiks | HTTP/1.1 | HTTP/1.0 |
|---|---|---|
| Z | **400 InvalidRequest** | **400 InvalidRequest** |
| 80000000 | **400 InvalidRequest** | **500 UnexpectedError** |
| ffffffff | **400 InvalidRequest** | **500 UnexpectedError** |

Przy czterech transmisjach overflow wyjątek pochodzi z **CalculateChunkSize → Http 1ChunkedEncodingMessageBody w rzeczywistym Kestrel assembly**, ma dokładne IOException/OverflowException, a **RequestAborted=false i Response.HasStarted=false**. TraceId wiąże go z protokołem i odpowiedzią. Wielokrotne zdarzenia FirstChance są kolejnymi zgłoszeniami tego samego wyjątku, nie dodatkowymi żądaniami. Źródło różnicy jest jednoznaczne: `IsKestrelChunkSizeOverflow` odrzuca ten rzeczywisty kontekst przez **IsHttp 11(request.Protocol)**; handler następnie klasyfikuje wyjątek jako UnexpectedError.

HTTP/1.0 jest aktywnie przyjmowane przez ten host: kontrolne poprawne CL 32000 B daje 200. Własna charakterystyka wykazała także przyjęcie przez ten Kestrel tego samego body chunked z trailerem. **Nie wymagam przyjmowania Transfer-Encoding w HTTP/1.0**: [RFC 9112 §6.1](https://www.rfc-editor.org/rfc/rfc9112.html#name-transfer-encoding) traktuje taki framing jako wadliwy i wymaga zakończenia połączenia. Istotne jest, że w badanej platformie żądanie już dotarło do aplikacji, ta rozpoznała inne malformed tej wersji jako 400 i ma metadane tego samego parserowego błędu. Nie jest technicznie zmuszona do 500. [Dobór MessageBody w Kestrel](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.16/src/Servers/Kestrel/Core/src/Internal/Http/Http1MessageBody.cs) potwierdza tę drogę.

Dla odróżnienia, ujemny Content-Length na tym samym obserwowanym hoście dał **natywne 400 bez wejścia do aplikacji**: licznik entry **7→7**, bez JSON ProblemDetails i bez mutacji. Tego nie klasyfikuję jako błąd kontrolera. Pozostałe 500 są zatem **lokalną luką klasyfikacji implementacji**, a nie niemożnością dostarczenia odpowiedzi, zerwaniem transportu, rzeczywistą awarią serwera lub problemem środowiska.

Razem odtworzono **cztery niezgodne 500**: dwa w próbie normatywnej i dwa w odrębnej diagnostyce. TD01 ma **1/1 dodatnią asercję charakterystyki**, ponieważ świadomie potwierdza ten wynik; nie zastępuje failed ani nie dowodzi zgodności 500. Każda odmowa zachowała profile z audytem/RowVersion, faktury/Party/granty oraz kontrolowane liczniki. Późniejsze kontrolne poprawne CL działają.

Wpływ pozostaje Low: błędna diagnoza known malformed jako awarii/unknown; nie wykazano utraty danych, eskalacji praw, odsłonięcia surowego wyjątku lub obejścia 32000 B. Nie wykazano problemu poprawnych żądań HTTP/1.1/HTTP/2. To ten sam nierozliczony S7A-REAUD-R01, bez dublowania numeru i bez podnoszenia severity. Do zamknięcia potrzebne jest spójne rozliczenie tego aktywnego kontekstu parsera albo kontrolowane odrzucenie go przed operacją; nadal nie zalecam globalnego IOException→400 ani własnego parsera.

Dowody: [własne HTTP i SQL](../artifacts/stage7a-third-reaudit-20270101/independent-configured.json), zachowane trace/screenshoty, [wyodrębnione odpowiedzi i pochodzenie](../artifacts/stage7a-third-reaudit-20270101/http-evidence-final.json), [pasywny observer](../artifacts/stage7a-third-reaudit-20270101/diagnostic-hook/StartupHook.cs), [raw zdarzenia](../artifacts/stage7a-third-reaudit-20270101/diagnostic-parser.jsonl) i diagnostic.json.

## 3. REM3-O01 — przyczyna, odtwarzalność i klasyfikacja

**Rozstrzygnięcie: odziedziczony problem testowy — niegwarantowane założenie o czasie zwolnienia blokad, wrażliwe na planowanie i obciążenie środowiska. Nie jest błędem implementacji ingressu, nową niezgodnością danych lub awarią platformy.** Nie zamykam go samym późniejszym zielonym powtórzeniem; poniżej jest niezależna reprodukcja mechanizmu na starej i bieżącej bibliotece.

Historyczny ProductBatchPreservesPerProductWaitsBeyondDefaultCommandTimeout zakończył się ProductVersionConflict po **39,1116776 s**, 08:34:37.179–08:35:16.332 czasu +01:00. Stos wskazuje dokładnie gałąź `result == -1` w ProductWriteGuard.LockReadAsync. To wynik **sp_getapplock: przekroczony 10-sekundowy budżet jednej blokady**, nie 30-sekundowy CommandTimeout; komenda dla czterech produktów ma **70 s**. Znaczenie wyniku-1 i zwalnianie blokad transakcyjnych potwierdza [dokumentacja SQL Server](https://learn.microsoft.com/en-us/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql?view=sql-server-ver17).

Niezmieniony test obserwuje oczekiwanie SQL, następnie robi Task.Delay(8 s) i dopiero wysyła RollbackAsync holdera, powtarzając to cztery razy. Nie mierzy ani nie gwarantuje zmieszczenia obserwatora, wznowienia kontynuacji i rollbacku w pozostałych około 2 s. [Task.Delay](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.delay?view=net-10.0) nie jest gwarancją terminu wykonania kontynuacji. Platforma i SQL nie obiecują tego testowi.

Własny [ObservationProbe](../artifacts/stage7a-third-reaudit-20270101/observation-src/Program.cs) wywołuje **oryginalną, niezmienioną metodę testową**, obserwując wyłącznie jej własną bazę i sesje procesu. Zapisuje kolejne blokery i wait_time. Drugi tryb opóźnia o4 s jedną kontynuację własnego procesu, dopiero podczas **czwartego** oczekiwania. Nie zmienia kodu testu/aplikacji, 8 s, LockTimeout, CommandTimeout ani planowania innych procesów.

| Biblioteka / tryb | Wynik oryginalnej metody | Niezależna obserwacja |
|---|---|---|
| Sprzed R3, bez opóźnienia | **Passed** | Cztery oczekiwania około 8 s, poprawne ID/wersje/ceny |
| Bieżąca, bez opóźnienia | **Passed** | Cztery oczekiwania około 8 s, te same asercje |
| Sprzed R3, opóźniona czwarta kontynuacja | **ProductVersionConflict, odtworzony** | Ostatnia próbka SQL 9952 ms; holder zwalniany po około 12 s; cały stan produktów/cen identyczny przy odmowie |
| Bieżąca, opóźniona czwarta kontynuacja | **ProductVersionConflict, odtworzony** | Ostatnia próbka SQL 9986 ms; to samo miejsce stosu i identyczny stan produktów/cen |

To **2/2 kontrolowane reprodukcje negatywnego wyniku** oraz **2/2 dodatnie kontrole**, nie 4 nowe przypadki baseline ani cztery dodatnie wyniki oryginalnego testu. Cztery zewnętrzne asercje diagnostyczne przeszły. Test, ProductRepository i ProductWriteGuard mają identyczne bloby jak HEAD, a także identyczne sumy jak wejście R3. Wywołują produkty bez kontrolera HTTP profilu. Związek przyczynowy z nową klasyfikacją IOException wykluczono w tym przebiegu wykonania.

Historyczne znaczniki czasu pokazują nakładanie się failed z realną próbą **M01-M03 complete different products,10000 lines**, trwającą od 07:34:32.548Z przez 108358 ms. To udokumentowane współdzielenie środowiska. **Nie ma historycznego śladu pozwalającego przypisać brakujące opóźnienie konkretnemu wątkowi, CPU, schedulerowi SQL lub zdarzeniu zasilania.** Kontrolowana reprodukcja dowodzi mechanizmu i kruchości założenia, nie odtwarza brakującej telemetrii z przeszłości.

Wpływ: możliwy fałszywie czerwony wynik regresji przy spóźnionym zwolnieniu holdera. W działającej aplikacji rzeczywiste długie blokowanie może nadal dać istniejącą kontrolowaną odmowę ProductVersionConflict/409; nie ma gwarancji odczytu mimo przekroczonego budżetu. Nie wykazano utraty danych, uszkodzenia cen/tokenów, osłabienia autoryzacji lub nowego deadlocku. Negatywne próby porównały całe rekordy produktów i cen, a fixture zwolniły własne zasoby.

REM3-O01 jest nieblokującą obserwacją jakości odziedziczonego testu; jego poprawa wymaga osobnego zakresu i nie została wykonana. Nie dopisuję go automatycznie do pięciu formalnie zaakceptowanych Low. Ma wspólny kontekst czasu/obciążenia z wcześniejszym długiem, lecz **nie wyjaśnia ani nie zamyka S6E-AUD-R02 lub S6E-REAUD-R01**, ich deadlocków, dawnych timeoutów UI i luk wyników operacji.

Dowody: [przyczyna historyczna, korelacja i cztery przebiegi](../artifacts/stage7a-third-reaudit-20270101/observation-analysis.json), [zgodność z HEAD](../artifacts/stage7a-third-reaudit-20270101/inherited-test-proof.json), surowe observation-*/observation.json i zachowany historyczny TRX. W dwóch własnych przebiegach obserwator przy końcowym odczycie trafił na już usuniętą bazę fixture; zachowano komunikat logowania i potwierdzono jej nieobecność. Nie był to błąd badanej transakcji.

## 4. Ocena wszystkich 32 nowych trwałych przypadków i red/green

Niezależnie przeliczono **16 .NET +16 rzeczywistych HTTP/SQL**. Wszystkie są addytywne i obecne w świeżym pełnym wykonaniu. Poniższe identyfikatory D/H służą wyłącznie opisowi reaudytu; pełne nazwy i wektory są w review-evidence.json.

| Przypadki .NET | Liczba | Ocena asercji i ograniczenie |
|---|---:|---|
| D01–D04: ('0',134217728), ('f',134217728), ('F',268435455), ('0',268435456) |4| Rzeczywista arytmetyka metody Kestrel przez reflection; oczekiwane 400, MIME/code, brak wywołania bindingu. Silniejszy dowód niż sztuczny komunikat IOException; sprzężenie z prywatną metodą wymaga retestu platformy |
| D05–D06: BadHttp 408/431 |2| Zachowanie statusu i InvalidRequest oraz sanitacja; rzeczywistą drogę serwera sprawdzają H11–H13 |
| D07–D11: same-message, same-message-inner, reset, aborted, overflow |5| Oryginalna tożsamość wyjątku i brak Result, więc brak bezwarunkowej zamiany I/O/transportu/arytmetyki aplikacji na 400 |
| D12: rzeczywisty parserowy wyjątek downstream |1| Nieprzechwycenie po fazie ingressu; chroni rozróżnienie nieznanego wyniku |
| D13–D15: anulowany token, rozpoczęta odpowiedź, HTTP/2 |3| Poprawne wyłączenia kontekstu. **Luka:** HTTP/2 nie reprezentuje wszystkich wersji innych niż HTTP/1.1; brak HTTP/1.0 przyjmowanego przez ten sam parser |
| D16: anulowanie oczekującego ReadAsync |1| Sprawdza przekazanie rzeczywistego tokena i OperationCanceledException, bez fałszywego 400 |
| **Razem .NET** |**16**| Wszystkie przeszły w 4917/4917 |

| Przypadki rzeczywiste TLS/API/SQL | Liczba | Ocena asercji i ograniczenie |
|---|---:|---|
| H01–H04:80000000/ffffffff/100000000/FFFFFFFFF |4| Podzielone zapisy TLS,400/code/traceId/sanitacja, pełny stan SQL, późniejszy jawny poprawny PUT. Wielkość liter i różne prefiksy pokryte; wszystkie używają HTTP/1.1 |
| H05–H10: Z, -1, separator danych, LF i CR rozszerzenia, błędna linia trailera |6| Reprezentatywne etapy parsera,400/code i brak mutacji. Nie każdy przypadek osobno sprawdza MIME/traceId/brak stosu; uzupełniają to inne testy, kod fabryki i własne próby |
| H11: nadmierne trailery |1| Rzeczywiste 431 i brak mutacji; nie zmienia statusu platformy w ogólne 400 |
| H12–H13: timeout body CL/chunked |2| Rzeczywiste 408 i SQL; deadline próbnika nie jest SLA serwera |
| H14–H15: reset/EOF, osobno CL/chunked |2| Każda rejestracja wykonuje dwa rozłączenia; dopuszcza brak odpowiedzi lub 400, kontroluje SQL i późniejszy GET. Nie wymusza JSON na zamkniętym peerze |
| H16: HTTP/2 RST_STREAM CANCEL |1| Rzeczywiste ALPN h2 i kod 8, brak odpowiedzi i mutacji, kontrolny GET |
| **Razem HTTP/SQL** |**16**| Wszystkie przeszły w 46/46 |

Testy są wartościowe i sprawdzają skutki, nie tylko statusy. Nie są 32 niezależnymi mechanizmami ani pełną macierzą hostingu. Podział zapisów TLS nie gwarantuje konkretnych granic pojedynczych odczytów parsera. Próby rozłączeń dotyczą niekompletnego ingressu, nie utraty odpowiedzi po COMMIT; tę drugą klasę zachowują wcześniejsze testy. Istotna pozostaje luka HTTP/1.0 ujawniona przez TA02; zielone 32 nie wystarcza do zamknięcia R01.

Red/green zweryfikowano z raw, nie tylko deklaracji: **red HTTP 0/4**, cztery rzeczywiste 500 przy identycznym SQL; **red .NET 7 passed / 4 failed z 11**, z rzeczywistymi wyjątkami parsera. Zachowany `red-candidate/bin/Debug/net10.0-windows/xKsef.Api.dll` ma SHA-256 `ADE9B2DCC9D0128B1783BCF1C5121BD14237107AF4A25325D56D78A30888A285`, identyczny z API drugiego reaudytu. Obecny API ma inny, zgodny z R3 hash. Pośredni target 14/14 nie zawierał jeszcze dwóch statusów; pośrednie HTTP 43/46 ujawniło rzeczywiste 500 dla 431 i dwóch 408. Końcowe 46/46 i 4917/4917 są odrębnymi kompletnymi wykonaniami. Nie ma wymogu, aby wszystkie negatywne testy ochronne były czerwone na starym kandydacie; red właściwie wykazuje zmienianą usterkę.

## 5. Pełna obowiązkowa regresja i zachowanie przypadków

| Zestaw | Formalny 6507 | Implementacja 6656 | R1: 6706 | R2: 6715 | Kandydat R3 | Trzeci reaudyt |
|---|---:|---:|---:|---:|---:|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. |4794|4879|4894|4901|4917|**4917/4917**|
| GUS offline |13|13|13|13|13|**13/13**|
| React |1223|1262|1269|1269|1269|**1269/1269**|
| Standardowy Playwright |409|426|434|434|434|**434/434**|
| Rzeczywiste React–API–SQL |68|76|96|98|114|**114/114**|
| **Razem** |**6507**|**6656**|**6706**|**6715**|**6747**|**6747/6747**|

Jeden pełny .NET na świeżym własnym final-candidate/bin/Debug/net10.0-windows, z GusQuota.Sql.runsettings i SQL quota; zachowany prawidłowy układ dla dawnych OS replay/kill. GUS to wyłącznie 13 testów bezpieczeństwa offline. Standard to **jeden pełny przebieg, workers=1, retries=0**, 21.78 min. Każdy przypadek standardu i wszystkich konfiguracji rzeczywistych ma jeden wynik, bez retry. Nie składano pełnej regresji z pojedynczych powtórek.

Rzeczywiste zestawy: **VAT 4/4, produkty 13/13, sources 5/5, 6C 17/17, 6D 29/29, 7A 46/46**. Każdy miał świeżą własną bazę/host/keyring, guard PID i rzeczywistego SQL oraz blokadę outbound. Obejmują 100000 produktów, do 10000 linii, współbieżność i replay. Npm test z diagnostykami, licencje, TypeScript/Vite i buildy przeszły; zastane ostrzeżenia kompilatora/NuGet pozostają w logach, bez aktualizacji pakietów lub nowego pełnego audytu zależności.

Porównano **multizbiory nazw przypadków** w każdym zestawie: zachowane wszystkie **6747,6715,6706,6656 i6507**, bez brakujących lub przemianowanych dawnych rejestracji. Przyrost względem kandydata R3 wynosi **0**; względem odniesień odpowiednio **+32 do 6715, +41 do 6706, +91 do 6656, +240 do 6507**. To wyniki wykonania, bez zmiany formalnego baseline.

Raw i porównania: [regression-summary.json](../artifacts/stage7a-third-reaudit-20270101/regression-summary.json), dotnet-final/regression.trx, gus-final/gus.trx, react.json, standard.json, final-real-*.json oraz wszystkie odpowiadające log/exit. Zielony zestaw obowiązkowy nie obejmuje ani nie unieważnia dwóch failed dodatkowego audytu.

## 6. Dodatkowe próby audytowe i wszystkie bieżące wykonania

| Próba | Wynik i znaczenie |
|---|---|
| Dokładne powtórzenie 13 wcześniejszych prób | **13/13 asercji**, bez retry. Plik identyczny bajtowo z independent.spec.ts drugiego reaudytu: SHA-256 `17CED78D2EA2743EBCC1A7B9FB89B80FF541DFCEF1AADFECFF7AE660B041CAB2`. **12/12 zgodności nowej trasy**; SA06 jest charakterystyką starego długu |
| SA06 | Products 256001 B, create 8000001 B, resolve/compare po 4000001 B nadal **500 zamiast 413**, bez kontrolowanych mutacji. Normatywnie **0/4**, mimo dodatniej asercji charakterystyki |
| Własne TA01–TA09 | **18 passed / 2 failed z 20**, bez pominięć/flaky/retry. Failed to wyłącznie dwa opisane HTTP/1.0; zachowano raw, SQL, screenshoty i trace |
| TA01 | Pięć innych prefiksów overflow, także z rozszerzeniem i fragmentacją po bajcie:400 |
| TA03 | CL i body z poprawnym trailerem 32000 B:200, te same dane/token także jako no-op. HTTP/1.0 z TE badano jako charakterystykę platformy, bez wymagania, by serwer musiał je przyjmować |
| TA04 | Poprawny JSON/padding 100/32000/32001 B zakończony następnym wadliwym chunkiem:400 bez mutacji. Nie jest to obejście limitu: przy jednoczesnych błędach parser może odmówić wcześniej niż licznik; nie wymagam pierwszeństwa 413 nad 400. Poprawnie ramkowane 32001 nadal daje 413 |
| TA05/TA06 | Niepoprawny UTF-8/JSON CL i chunked:400; niekompletne body CL i największy obsługiwany prefiks chunku:408; SQL bez zmian |
| TA07/TA08 | Cztery natywne odmowy nagłówków 400/400/400/431, bez wymagania JSON; trailer X-Tenant-Id nie zmienia autoryzowanego tenanta ani drugiego profilu |
| TA09 | Po overflow na keep-alive dopisano kompletny, uprawniony PUT. Jedyna odpowiedź 400, brak jego mutacji; ten sam PUT na nowym połączeniu 200 |
| Odrębne TD01 | **1/1 charakterystyki**, sześć żądań porównania protokołów: cztery 400 i dwa 500; dodatkowo natywne 400 przed aplikacją i dwie poprawne kontrole CL200. Nie jest 1/1 zgodności obsługi malformed |
| Granica, pochodzenie i OS I/O | **44 obserwacje**, osobne **1/1** obcego assembly i **2/2** OS I/O; poza liczbą zarejestrowanych przypadków przeglądarkowych i baseline |
| REM3-O01 | Pierwsza własna próba nie osiągnęła SQL: portable SqlClient dał PlatformNotSupportedException. Poprawiono tylko runtime własnego próbnika na Windows; zachowano pierwszy JSON/log/exit. Następne cztery wywołania: dwie dodatnie kontrole i dwie oczekiwane reprodukcje ProductVersionConflict, §3 |
| Błędy narzędzi wejścia/builda | Node spawn Git EPERM przed entry; sandbox odmówił połączenia z pipe kompilatora pierwszego boundary builda. Odczyt/build wykonano ponownie z właściwym dostępem. Błąd CIM zastąpił odczyt Environment.OSVersion. Brak zmian aplikacji |
| Pierwsze replay 13 i independent | **Dwa nieuruchomienia testów**, własny brak package type=module; pełne logi/exit 1 i oba posprzątane hosty zachowane. Dodano wyłącznie package.json we własnym dossier; potem świeże configured hosty, nowe nazwy wyników. Nie było red/failed aplikacji w tych dwóch nieuruchomieniach |
| Właściwa pełna regresja | Po jednym kompletnym wykonaniu każdego zestawu, 6747/6747; brak nieudanego/przerwanego wykonania obowiązkowej regresji tej sesji |

Łącznie właściwe dodatkowe wykonania przeglądarkowe: **34 =32 passed + 2 failed**. Liczba 32 zawiera asercję starego długu i diagnostyczne potwierdzenie istniejących 500; nie jest liczbą 32 nowych zgodności funkcjonalnych. Nie dolicza się tu programowych obserwacji, czterech instrumentowanych wywołań starego testu, dwóch błędów konfiguracji bez discovery ani powtórzeń baseline. Nie było przerwanego wykonania testów tej sesji. Zachowano również początkową wersję pochodnego ekstraktu HTTP, w której pola a/b próby TA08 były mylnie opisane jako equivalence transportu; poprawiono wyłącznie metadane odrębnego final ekstraktu, bez zmiany surowych wyników lub asercji.

Dowody: `replay13-configured.json`, independent-configured.json, diagnostic.json, [rozliczenie narzędzi](../artifacts/stage7a-third-reaudit-20270101/tooling-attempts.json), wszystkie .exit i osobne wersje próbników. Żadnego failed nie zamieniono w sukces przez zastąpienie pliku.

## 7. Stan wcześniejszych ustaleń i odziedziczonych Low

| Ustalenie 7A | Stan po trzecim reaudycie |
|---|---|
| **S7A-AUD-R01 — historycznie Medium** | Poprawka zachowana: kanoniczne 22176 B i poprawne progi CL/chunked, skończony framing i kolejność przed CSRF. Rekomendowane formalne zamknięcie |
| **S7A-AUD-R02 — Low** | Kontrolowany 409 auth lock i brak mutacji potwierdzone; rzeczywiste awarie nadal unknown. Rekomendowane zamknięcie |
| **S7A-AUD-R03 — Low** | Osobny komunikat blokady/wersji, zachowanie danych i jawny retry zachowane w React/standard/SQL. Rekomendowane zamknięcie |
| **S7A-AUD-R04 — Low** | Missing w historycznym Draft/Approved bez wymuszania rebind i podmiany Party; regresja zachowana. Rekomendowane zamknięcie |
| **S7A-AUD-R05 — Low** | Powiązania błędów z polami, fokus i zachowanie edycji potwierdzone. Rekomendowane zamknięcie |
| **S7A-REAUD-R02 — Low** | Runbook bez zmian względem pozytywnego drugiego reaudytu; zgodny z projektem i zachowanym rehearsal. Rekomendacja zamknięcia utrzymana |
| **S7A-REAUD-R01 — Low** | **Otwarte, częściowa poprawa.** Pozostały wariant HTTP/1.0 ma niezależnie odtworzoną przyczynę, §2 |
| **REM3-O01** | Technicznie rozstrzygnięte jako odziedziczona kruchość testu; nie nowy błąd produktu 7A. Nieblokujące, bez poprawki testu w tej sesji |

Runbook nadal wymaga osobno zatwierdzonego celu, zatrzymania starych writerów, sprawdzonej kopii/restore, jawnej M7-A25→26, kontroli pełnych danych/historii i zgodnych API/UI. Nie obiecuje automatycznej migracji lub bezpiecznego Down po użyciu danych. Chronione dowody drugiego reaudytu obejmują pełny rehearsal, dwie kopie i trzy restore oraz odmowę 51171. **Nie wykonywano ponownie całego native rehearsal w tej sesji**: runbook, schemat i ścieżka startu nie zmieniły się w R3; pełna regresja obejmuje wcześniejsze testy migracji. Nie przedstawiam zachowanego rehearsal jako nowej operacji tego audytu.

| Odziedziczone ustalenie | Brak wykazanego pogorszenia i granica potwierdzenia |
|---|---|
| **S6E-AUD-R02** | **Low, otwarte.** Pełne 6D 29/29 z dużą współbieżnością i replay. R3 nie zmienia SQL/transakcji. REM3 nie dowodzi nowego deadlocku. Nie powtarzano całej kampanii E9 z korelacją wszystkich operacji/XE/OS ani nie wypełniono dawnych luk dwóch operacji/czterech dokumentów |
| **S6E-REAUD-R01** | **Low, otwarte.** Jeden pełny 434/434 bez zmiany deadline/retry. Nie wyjaśnia historycznych opóźnień UI,402/409 lub standby/hibernacji; analiza REM3 dotyczy innego testu |
| **S6B-AUD-R03** | **Low, otwarte.** Cztery własne+1 B nadal 500 zamiast 413, bez mutacji; wcześniejszej odmowy poprawnego dużego chunked produktu nie uznano za naprawioną. Lokalny adapter profilu nie zmienił starych tras |
| **OPT1-AUD-R01** | **Low, otwarte.** EF, objęte zapytania i guard ich kształtu bez zmian R3; brak deklaracji pełnego parsera SQL lub ochrony przed dowolnym DBA SQL. Warunek powrotu przy aktualizacji EF/zapytań zachowany |
| **4C-REAUD-R01** | **Low, otwarte.** Finanse/rabaty bez zmian, wcześniejsze przypadki zachowane; nie powtarzano wszystkich dawnych 16 różnic diagnostycznych. Powrót przy wznowieniu 4B-B |

**4B-B Deferred; WPF poza rozwojem i obowiązkową regresją, problemy zachowane.** Zakres „brak pogorszenia” wynika z niezmienności odpowiednich ścieżek i zbadanych przekrojów; nie oznacza zamknięcia tych pięciu ustaleń lub certyfikacji dowolnego obciążenia. Nie przenoszę ich wcześniejszej akceptacji na pozostały wariant R01.

## 8. Zachowana historia, ograniczenia i sprzątanie

Weryfikacja 15373 obiektów obejmuje wcześniejsze raw TRX/JSON, trace, biblioteki, źródła i pieczęcie. Nie odtwarzano wszystkich dawnych prototypów jako nowych wykonań. Rozliczenie historii pozostaje:

| Etap | Zachowane niekorzystne/dodatkowe wykonania |
|---|---|
| Implementacja i pierwotny audyt | Pakietowe failed, celowe red, dwa przerwane standardy, .NET 4763/4878 i4875/4879, standard 421/426, realne 6C 16/17 i7A7/8 przed późniejszymi kompletnymi zestawami. Pierwotne własne audytowe 6/16 z sześcioma niewykonanymi oraz 10/16, dodatkowe niezgodne ingressy i ograniczenie pierwszego restore pozostają |
| Pierwsza remediation | Red 0/5 i dodatkowy red CSRF0/1; pierwszy .NET 4891/4894 po błędnym płaskim OutDir, potem pełny 4894/4894. Przyczyna trzech failed probe jest udokumentowana ścieżką uruchomienia; zachowano błąd TypeScript narzędzia i wszystkie powtórzenia |
| Pierwszy reaudyt |20 dodatkowych wykonań=14 passed + 6 failed; cztery rzeczywiste 500, jedno błędne oczekiwanie zawsze 400 przy CL+TE i nierozstrzygnięta pierwsza obserwacja braku odpowiedzi TLS. Błędy narzędzi i niepełne/przerwane próby migracji/restore zachowane; dopiero końcowy upgrade/restore miał kompletne dane |
| Druga remediation | Dwa nieuruchomienia ESM/BOM; właściwy red 0/2, target 7/7 i pełny 6715/6715; odrębne rehearsal/restore bez zmiany wcześniejszych failed |
| Drugi reaudyt | Pełny 6715/6715; własne 12 passed / 1 failed i osobna 1/1 charakterystyka. Razem pięć niezgodnych 500 overflow,17 obserwacji granicy, rehearsal i ograniczenia bez przepisania na sukces |
| Trzecia remediation | Red HTTP 0/4 i .NET 7/11; target 14/14; pośredni .NET 4914/4915 z REM3; pośrednie realne 7A 43/46 z 431/408→500; późniejsza pełna 6747/6747. Dwa replay 13, obie dodatkowe obserwacje produktu,3/3 platformy i2/2 OS I/O oddzielnie. Pierwsza platforma 2/3 miała błędny własny orakl 501 zamiast 400; zachowany błąd kompilacji/importu i TypeScript TLS |

Pełniejsze zestawienia są w niezmienionych wcześniejszych raportach i historical-attempts.json poprzednich dossier. Późniejsze sukcesy nie zamykają nieustalonych przyczyn historycznych i nie unieważniają dwóch nowych failed HTTP/1.0.

Ograniczenia techniczne rozstrzygam odrębnie od R01:

- **Przed aplikacją:** błędna linia/nagłówki mogą dać natywny status Kestrel bez kontrolerowego JSON. Własny licznik entry to potwierdza; filtr nie może normalizować żądania, którego nie otrzymał.
- **Po zerwaniu transportu:** HTTP/1 reset/EOF i HTTP/2 RST_STREAM mogą zakończyć się bez odpowiedzi; nie wymagam dostarczenia ProblemDetails zamkniętemu peerowi. Nie oznacza to rollbacku dowolnej operacji po COMMIT.
- **Wiele wad jednocześnie:**400 może wyprzedzić 413, gdy parser odrzuci framing przed przekazaniem pierwszego nadmiarowego bajtu. Nie jest to przyjęcie nadmiernego profilu.
- **Framing:**413 po przekroczeniu 416025 B narzutu pozostaje jawnym, skończonym ograniczeniem. Równoważność poprawnych CL/chunked dotyczy transmisji w tych budżetach; nie obiecuje dowolnie długich rozszerzeń/trailerów.
- **Metadane platformy:** prywatna nazwa metody/typu nie jest stabilnym publicznym API. Aktualizacja Kestrel/runtime, trimming/AOT lub zmiana hostingu wymagają ponowienia prób; brak metadanych zachowuje unknown. Nie jest to gwarancja obsługi niezbadanego wariantu hostingu.

Środowisko: Windows/Chromium, LocalDB, runtime.NET 10.0.16, SDK 11.0.101, Node 22.15.0. Bez HTTP/3, produkcyjnego proxy/IIS, wielu węzłów, całego RSS, produkcyjnego obciążenia i SLA. Nie wykonywano nowego audytu kryptografii, CredentialService, prawa, live KSeF/GUS lub całego łańcucha zależności. Profil nie uzyskał autosave/receipt po utracie całej przeglądarki; pełny U06 pozostaje 7C/7I.

Cleanup potwierdza **11/11 własnych hostów/baz/keyringów**, w tym dwa hosty błędnej konfiguracji i odrębną diagnostykę. **4/4 własnych baz** instrumentowanych prób REM3 nie istnieje; pierwsze nieuruchomienie SqlClient nie tworzyło bazy. Fixture pełnego .NET zakończyły disposal. Końcowy katalog zawiera te same **11 historycznych baz testowych**, z tymi samymi nazwami/datami/stanem; ich zawartości nie badano ponownie. Własny plik OS I/O usunięto. Nie usuwano cudzych baz/procesów/keyringów, nie modyfikowano bazy właściciela lub live integracji. [Potwierdzenie cleanup](../artifacts/stage7a-third-reaudit-20270101/owned-cleanup.json).

Ponownie sprawdzono **1347/1347 plików audytowanego kandydata**, historyczne 15373/15373, biblioteki, frontend, HEAD i indeks. Jedyny nowy plik źródłowy poza ignorowanymi artefaktami to ten raport. **Kandydat nie został zmieniony przez audytora.** Końcowy manifest i third-reaudit-seal.json wiążą raport, źródła, wyniki i cleanup. Surowe dowody pozostają lokalne i ignorowane przez Git; **zewnętrznej kopii nie wykonano**, a czysty klon ich nie zawiera. Odtwarzanie wymaga nowych katalogów i własnych baz, bez nadpisywania ukończonych dossier.

## 9. Rekomendacja właścicielowi

**Wstrzymać formalną akceptację całego 7A do rozliczenia pozostałego S7A-REAUD-R01.** To otwarte Low blokuje pozytywną rekomendację przy obecnym zleceniu usunięcia przyczyny. Właściciel może osobno zlecić usunięcie i niezależną weryfikację albo jawnie przyjąć dokładnie opisane ryzyko HTTP/1.0; wcześniejsza akceptacja pięciu innych Low tego nie obejmuje.

**S7A-AUD-R01–R05 i S7A-REAUD-R02 rekomendowane do formalnego zamknięcia przez właściciela. REM3-O01 nie blokuje odbioru 7A:** mechanizm odziedziczonego testu został odtworzony niezależnie na obu bibliotekach, bez naprawy przez retry lub osłabienia asercji. Brak JSON przed aplikacją/po zerwaniu połączenia oraz opisane ograniczenia platformy są nieblokujące; pięć odziedziczonych Low nadal pozostaje otwartym długiem na dotychczasowych warunkach.

**Formalny baseline 6507/6507 bez zmian. Raport nie ogłasza formalnej akceptacji 7A lub etapu 7, nie aktualizuje centralnych rejestrów i nie rozpoczyna 7B–7J. Po przekazaniu oczekiwanie na decyzję właściciela.**
