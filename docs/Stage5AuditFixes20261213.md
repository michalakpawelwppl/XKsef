# Etap 5 — pakiet poprawek S5-AUD-01–04, 2026-12-13

Pakiet realizuje decyzję właściciela po niezależnym audycie. Bez niezależnego reaudytu w tej sesji, formalnego odbioru i etapu 6. Wcześniejsze niezacommitowane zmiany zachowano. Nie modyfikowano WPF, zastosowanych migracji, danych historycznych, kwot, kalkulatorów ani ich wersji. Nie wykonano migracji/publikacji roboczej bazy, live KSeF/GUS, commita/push.

## Rozliczenie ustaleń

| Ustalenie | Poprawka |
|---|---|
| S5-AUD-01 Medium | `VatPreferences.ExemptionSource` w istniejącym SettingsJson zachowuje sekwencję, wersję, ID i pełny rodzaj/tekst wybranej podstawy. Resolver dziedziczy tę referencję z pochodzeniem Company/User. Zapis innych ustawień z tym samym ID nie rozwiązuje podstawy ponownie z bieżącego katalogu. Starsze katalogowe preferencje bez źródła zachowują tekst, ale referencja dokumentu pozostaje nieznana/null. Brak backfill. |
| S5-AUD-02 Medium | `ReferenceValueSnapshot.Value` nowych wyborów ma JSON z `Format: technical-v1`. VAT zawiera Code, Value, NumericRateValue, Treatment i Description; waluta Code, Name, Symbol i MinorUnits. Sequence/Version/EntryId/Origin pozostają rzeczywistą referencją publikacji. Stare krótkie wartości nadal są odczytywane jako string; nie są zamieniane ani uzupełniane. Format nie dodaje okresów prawa. |
| S5-AUD-03 Medium | W istniejącym komponencie rozróżniono bazowe dane odpowiedzi i lokalne edycje paneli. Odpowiedź zapisu/resetu aktualizuje zapisany panel; drugi panel zachowuje niezapisane zmiany oraz pierwotny RowVersion. Widok dostępności korzysta z nowej bazowej konfiguracji firmy, ale nie podmienia lokalnego wyboru użytkownika. 409 pozostawia obie edycje. Bez automatycznego zapisu drugiego panelu. |
| S5-AUD-04 Low / wcześniejsze R05 | VatSettingsClient sprawdza GET i odpowiedzi PUT przed przekazaniem do stanu: osadzony katalog istniejącym walidatorem ReferenceCatalogClient, preferencje, kody/listy, tryby, podstawy, wersje, domyślność i flagę uprawnienia. Form-options również sprawdza nowe dane katalogowe. Nieprawidłowy katalog nie trafia do renderowania. Bez nowej biblioteki i systemu schematów. |

Są to poprawki implementacyjne, nie formalne zamknięcie ustaleń audytowych. R05 jest objęte teraz również rzeczywistą ścieżką ustawień i inicjalizacji formularza, nie tylko odizolowanym klientem odczytu katalogu.

## Trwałe regresje

`xKsef.Tests/Integration/Stage5AuditFixTests.cs` przenosi próby audytu do stałego zestawu i dodaje zgodność starych preferencji oraz zachowanie kompletnych snapshotów po publikacji, edycji, zatwierdzeniu, historii i replay. Test dziedziczenia sprawdza tekst, ID, wersję, sekwencję i zatwierdzenie po publikacji zmienionej definicji. Dotychczasowe testy świadomego braku, własnej treści, legacy, starego hasha i odczytu krótkich referencji pozostały włączone.

`VatSettingsClient.test.ts` sprawdza poprawne GET/PUT, null, pusty obiekt, catalog:null, błędne listy, wersje, podstawy i struktury zagnieżdżone oraz nowe pola form-options. `tests/fixtures/referenceCatalog.ts` dostarcza kompletny kontrakt wyprowadzony z pakietu; zastąpił niepełny katalog w nawigacyjnym fixture bez osłabiania jego asercji.

`tests/e2e/stage5-audit-fixes.spec.ts` utrwala odtworzenia audytu: oba kierunki zapisu/resetu z niezapisanym drugim panelem, 409, zachowanie starej wersji lokalnej edycji po równoczesnej zmianie serwerowej, spóźnione GET/PUT po zmianie firmy i kontrolowany błąd niepoprawnego DTO. Wcześniejsze pięć testów menu Ustawienia → VAT pozostaje.

Testy SQL modyfikujące dane i publikacje syntetyczne wykonano wyłącznie na izolowanych `xKsef_Tests_<GUID>`. Rzeczywiste cztery scenariusze React/API/SQL działają na osobnym Kestrel/LocalDB z preflightem procesu i bazy. Własne API, testową bazę i plik połączenia posprzątano po weryfikacji.

## Zmiana zakresu WPF i punkty odniesienia

Właściciel definitywnie zakończył rozwój WPF. Nie naprawiano ani ponownie nie diagnozowano problemu fokusu i schowka. Pozostają nierozwiązane, poza dalszym zakresem decyzją właściciela. Nie usunięto żadnego kodu ani testu WPF. React jest docelowym klientem.

Wyłączono wyłącznie `FullyQualifiedName~xKsef.Tests.Wpf.`: **249** specyficznych przypadków. Nie wyłączono całego projektu `net10.0-windows` ani testów współdzielonych. Regresja .NET używa `FullyQualifiedName!~xKsef.Tests.Wpf.` oraz runsettings włączającego testy SQL quota. Wszystkie testy Domain, Application, Infrastructure, API, SQL, bezpieczeństwa i współdzielonych komponentów pozostają obowiązkowe.

| Punkt odniesienia | Historyczny wynik | Po wyłączeniu wyłącznie WPF |
|---|---:|---:|
| Formalny etap 4 | 5739/5745 | **5496/5496** (odjęto 243 zaliczone i 6 niezaliczonych) |
| Przed audytem etapu 5 | 5863/5869 | **5620/5620** (odjęto te same 249 przypadków) |

Wyłączenie WPF nie oznacza naprawienia sześciu niepowodzeń ani dodatkowego zaliczenia testów. Wyniku audytowej obserwacji fokusu także nie zmieniono na powodzenie. Formalny historyczny baseline nie został przepisany.

## Migracje i zgodność

Wykorzystano wyłącznie istniejące pola JSON; **brak nowej migracji**. Trzy zastosowane migracje etapu 5 nie zostały zmodyfikowane. Read-only historia roboczej xKsef: 23 wpisy, opublikowany `central-technical-2026-12-13`, sekwencja 2, hash `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Model EF: brak zmian od ostatniej migracji. Ustawień ani dokumentów roboczej bazy nie aktualizowano.

Nowy payload snapshotu pozostaje w dotychczasowym stringowym Value i tych samych nullable kolumnach. Hashe v1/v2 oraz mechanizm v3 nie zmieniły algorytmu; nowe metadane nadal są uwzględniane przez v3. Stare referencje nie są deserializowane jako nowy format ani wzbogacane z aktualnego katalogu. Domyślność i dostępność VAT nie zależą od dat faktury. Nie zmieniono zakresu walut sales-v4, skali, rabatu globalnego, produktów ani gotowości technicznej FA(3).

## Pliki pakietu

- `XKsef.Domain/ReferenceData/VatPreferences.cs`
- `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs`
- `xKsef.Web/src/features/referenceData/ReferenceCatalogClient.ts`
- `xKsef.Web/src/features/referenceData/VatSettingsClient.ts`
- `xKsef.Web/src/features/referenceData/VatSettingsPage.tsx`
- `xKsef.Web/src/features/salesInvoices/SalesApiClient.ts`
- nowy `xKsef.Tests/Integration/Stage5AuditFixTests.cs`
- nowy `xKsef.Web/src/features/referenceData/VatSettingsClient.test.ts`
- nowy `xKsef.Web/tests/fixtures/referenceCatalog.ts`
- nowy `xKsef.Web/tests/e2e/stage5-audit-fixes.spec.ts`
- `xKsef.Web/tests/e2e/settings-navigation.spec.ts` (wyłącznie kompletność fixture)
- `AGENTS.md`, `docs/XKSEF_CONTEXT.md`, `docs/SalesInvoiceImplementationPlan.md`, `docs/VatConfigurationStage5.md`, niniejszy raport.

Artefakty bieżące: `%TEMP%/xksef-stage5-fixes-20261213/`. Pośredni Playwright zatrzymano przed zakończeniem po dopracowaniu ochrony RowVersion niezapisanego panelu; nie jest liczony jako dodatkowy zestaw ani jako końcowy wynik. Końcowy pełny przebieg dotyczy finalnego builda. Pierwsze błędy TypeScript dotyczyły nowych fixture/tymczasowej konfiguracji i zostały poprawione; bez zmiany asercji.

## Rozliczenie testów względem stanu przed pakietem

Dodano **43 trwałe przypadki**: **11 .NET**, **22 React**, **10 Playwright**. Nie usunięto żadnego testu i nie przemianowano istniejących scenariuszy. W pięciu istniejących testach nawigacji zmienił się wyłącznie wspólny fixture katalogu; wszystkie asercje widoczności, klawiatury, routingu i uprawnień zachowano. Cztery rzeczywiste scenariusze API/SQL są tymi samymi przypadkami co wcześniej, nie są doliczane ponownie.

249 testów WPF wyłączono z selekcji zgodnie z decyzją właściciela, **nie usunięto**. Pełne nazwy: `excluded-wpf-tests.txt` w artefaktach. Porównanie .NET prowadzone jest z poprzednimi 4514 przypadkami poza WPF; w wybranym zestawie nie ma żadnego testu z namespace WPF.

Pośredni pełny .NET uzyskał 4524/4525: jedyny błąd nowej regresji dotyczył wymaganego ponownego potwierdzenia ręcznych kwalifikacji FA(3) po zmianie notatki. Do testu dodano poprawny krok potwierdzenia i zachowano asercję zatwierdzenia. Kod aplikacji ani walidacja nie zostały zmienione. Następnie nowe trwałe regresje przeszły 11/11. Zachowano `dotnet-first.trx`, `fixes-targeted-final.trx` i końcowy pełny przebieg jako odrębne artefakty; powtórzenia nie zwiększają liczby unikalnych przypadków.

### Nowe przypadki .NET

```text
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_TwoRealConcurrentPreferenceWritesHaveExactlyOneWinner
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_InvalidSettingsReturn400WithoutDataChange(fault: "duplicate")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_CompleteSnapshotsRemainIndependentAfterPublicationAndReplay
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_LegacyPreferenceDoesNotInventSourceVersion
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_InvalidSettingsReturn400WithoutDataChange(fault: "unknown")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_InvalidSettingsReturn400WithoutDataChange(fault: "null")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_SnapshotsContainRequiredTechnicalFields(kind: "vat")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_CatalogBasisSnapshotNamesTheEditionContainingItsText
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_CsrfAndCrossTenantWritesDoNotChangePreferences
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_SnapshotsContainRequiredTechnicalFields(kind: "currency")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AuditFix_InvalidSettingsReturn400WithoutDataChange(fault: "future-mode")
```

### Nowe przypadki React

```text
GET rejects malformed VAT settings: null
GET rejects malformed VAT settings: empty
GET rejects malformed VAT settings: catalogNull
GET rejects malformed VAT settings: nested
GET rejects malformed VAT settings: list
GET rejects malformed VAT settings: version
GET rejects malformed VAT settings: basis
GET rejects malformed VAT settings: rate
PUT rejects malformed VAT settings: null
PUT rejects malformed VAT settings: empty
PUT rejects malformed VAT settings: catalogNull
PUT rejects malformed VAT settings: nested
PUT rejects malformed VAT settings: list
PUT rejects malformed VAT settings: version
PUT rejects malformed VAT settings: basis
PUT rejects malformed VAT settings: rate
GET validates a complete response
PUT validates a complete response
form-options rejects malformed catalog null
form-options rejects malformed catalog {}
form-options rejects malformed catalog {"sequence":2,"versi
form-options accepts validated catalog fields
```

### Nowe przypadki Playwright

```text
stage5-audit-fixes.spec.ts > independent audit: saving own preferences retains unsaved company settings
stage5-audit-fixes.spec.ts > independent audit: tenant switch rejects late read from previous company
stage5-audit-fixes.spec.ts > independent audit: tenant switch rejects late write from previous company
stage5-audit-fixes.spec.ts > independent audit: malformed settings JSON produces a controlled error
stage5-audit-fixes.spec.ts > preserves other panel while user saves
stage5-audit-fixes.spec.ts > preserves other panel while user resets
stage5-audit-fixes.spec.ts > preserves other panel while company saves
stage5-audit-fixes.spec.ts > preserves other panel while company resets
stage5-audit-fixes.spec.ts > 409 preserves edits in both VAT panels
stage5-audit-fixes.spec.ts > dirty panel keeps its original version when the other save observes concurrent changes
```

## Końcowy wynik regresji

| Zestaw | Przed pakietem, bez WPF | Wynik końcowy | Przyrost |
|---|---:|---:|---:|
| .NET współdzielony, API, SQL, bezpieczeństwo | 4514/4514 | **4525/4525** | +11 |
| GUS offline | 13/13 | **13/13** | 0 |
| React | 813/813 | **835/835** | +22 |
| Playwright standardowy | 276/276 | **286/286** | +10 |
| Playwright rzeczywisty React/API/SQL | 4/4 | **4/4** | 0 |
| Razem, bez WPF | **5620/5620** | **5663/5663** | **+43** |

0 błędów i 0 pominięć w końcowych wybranych zestawach. Pełny .NET: 17 min 51 s; standardowy Playwright: 9,7 min; końcowe rzeczywiste scenariusze: 20,3 s. To **+167** przypadków względem porównywalnego formalnego baseline bez WPF 5496/5496. Formalny historyczny 5739/5745 pozostaje historią; wyłączenia WPF nie liczono jako napraw ani dodatkowych zaliczeń.

Nowe utrwalone reprodukcje audytowe przechodzą: .NET **11/11**, w tym pochodzenie po publikacji, dwie kompletności payloadu, legacy i snapshoty/replay; nowe Playwright **10/10**, w tym pierwotna utrata edycji i kontrolowany błąd DTO; nowe jednostkowe React **22/22** dla transportu GET/PUT i form-options. Zachowano wszystkie wcześniej istniejące asercje.

Kompilacja rozwiązania, Vite i TypeScript poprawne. Istniejące ostrzeżenia: NU1510 w dwóch projektach, xUnit2031 w niezmienionym GUS; ostrzeżenie rozmiaru pakietu Vite. Diagnostyka sekretów: 3 pliki, 0 wykryć. EF: zgodny model. Historia migracji: **23 oczekiwane / 23 zastosowane / 0 różnic**. Pliki zastosowanych migracji i snapshot modelu porównano z hashami wejściowymi audytu — bez zmian. `git diff --check`: kod 0.

Szczegóły: `dotnet-final.trx`, `dotnet-first.trx`, `fixes-targeted-final.trx`, `react.json`, `playwright-final.json`, `playwright-real.json`, `gus.trx`, `dotnet-inventory.json`, `web-test-inventory.json`, `excluded-wpf-tests.txt`, `migration-comparison.json`. Nie sumowano powtórzeń. Syntetyczną bazę i własne procesy API usunięto; istniejący preview użytkownika pozostawiono.

## Pozostałe ograniczenia i status

Wcześniejsze krótkie referencje oraz dokumenty bez metadanych pozostają zgodne, bez dopisywania brakujących opisów i domniemanych wersji. Nie podjęto napraw wycofanego WPF ani odłożonych pakietów 4B-B/otwartych wcześniejszych Low. Nie wykonywano niezależnego reaudytu. Poprawki są gotowe do niezależnego reaudytu i decyzji właściciela o formalnym odbiorze; **etap 5 nie został formalnie odebrany**, etap 6 nie rozpoczął się.
