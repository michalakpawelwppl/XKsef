# Etap 5 — regresja po akceptacji funkcjonalnej i UX, 2026-12-13

Właściciel zaakceptował funkcjonalność i interfejs etapu 5. Zlecona zmiana nawigacji to koło zębate **Ustawienia** → kategoria **VAT** → `/app/settings/vat`. Osobna pozycja VAT zniknęła z menu głównego. `settingsCategories` pozwala dopisać kolejne kategorie bez przebudowy nawigacji. Zachowano uprawnienia, natywne przyciski/linki, Enter, Spację, Tab i Shift+Tab; Escape zamyka podmenu i przywraca fokus. Przetestowano także zwinięcie całego panelu oraz ponowne użycie ikony.

To raport regresji, nie niezależny audyt. Etap 5 nie jest formalnie zamknięty; etap 6 nie został rozpoczęty. Bez commita/push, live KSeF/GUS i zmian zależności. Wcześniejsze niezacommitowane zmiany zachowano.

## Końcowy wynik i porównanie z formalnym baseline

| Zestaw | Baseline: przeszło / razem | Bieżący wynik | Zmiana liczby przypadków |
|---|---:|---:|---:|
| .NET, w tym cały WPF | 4673/4679 | **4757/4763** | +84 |
| GUS offline | 13/13 | **13/13** | 0 |
| React | 784/784 | **813/813** | +29 |
| Playwright standardowy i rzeczywisty VAT | 269/269 | **276/276 + 4/4 = 280/280** | +11 |
| Razem | **5739/5745** | **5863/5869** | **+124** |

0 pominiętych w zestawach końcowych. Sześć błędów .NET to identyczne przypadki schowka WPF z baseline, opisane poniżej; bez nowych niepowodzeń. WPF uruchomiono w całości: 243/249. Końcowy pełny standardowy Playwright: 8.8 min, bez retry. Cztery rzeczywiste scenariusze API/SQL: 18,7 s.

Formalnego baseline nie zmieniono. Akceptacja funkcjonalna i UX właściciela jest odnotowana; etap 5 nie jest formalnie zamknięty. Niezależnego audytu nie wykonano, etap 6 nie został rozpoczęty.

## Poprawki ujawnione pełną regresją

Pierwszy pełny przebieg .NET: **4735/4761, 26 niepowodzeń**, bez pominięć. Jeden błąd dotyczył schowka WPF; pozostałe zdiagnozowano i poprawiono:

- Czytnik snapshotów wersji 1 refleksyjnie wymagał nowego `CurrencyReference`, mimo że zapis pomija null i historyczne dokumenty tego pola nie mają. Nowe pole jest opcjonalne przy odczycie; walidacja istniejących wymaganych pól i nieznanych danych pozostała. Dwa nowe testy sprawdzają stary format, odrzucenie brakującej waluty i zachowanie nowych metadanych.
- Resolver katalogu wywoływał pełne `Normalize()` przed walidacją domenową, co podnosiło niepoprawne `ModelVersion = 0` do 2 i zmieniało rezultat operacji/replay. Normalizuje teraz tylko kod waluty; wersję nadal sprawdza istniejąca domena. Zachowano wcześniejsze testy niepoprawnego modelu i konfliktu skorygowanej operacji.
- Przy braku nowego `ExemptionMode` resolver traktował jawnie przesłaną podstawę zwolnienia jak dziedziczenie i zastępował ją domyślną. Teraz istniejąca jawna podstawa oznacza `Explicit`, a brak podstawy `Inherit`. Stary test zatwierdzenia faktury z dwiema różnymi podstawami pozostał bez osłabiania asercji.
- Dwa istniejące testy modelu/migracji miały nieaktualną ostatnią migrację i listę tabel. Uzupełniono oczekiwany model, zachowując kontrole kolejności, precyzji i kluczy obcych.
- Test współbieżności tworzył repozytorium i uprawnienia na osobnym kontekście `worker`, ale nowy resolver pobierał z innego scope. Weryfikacja zapisu otwierała drugą transakcję, gdy oczekiwała już blokada administratora. Test wstrzykuje resolver z tym samym kontekstem co repozytorium, zgodnie z rzeczywistym produkcyjnym DI. Asercje oczekiwania, zatwierdzenia i odmowy po cofnięciu uprawnienia pozostały.

Nie modyfikowano zastosowanych migracji, nie wyłączano walidacji historii, autoryzacji ani istniejących testów.
## Uruchomione polecenia i granice środowiska

- `dotnet build XKsef.slnx --no-restore -v minimal`.
- `dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --settings xKsef.Tests/GusQuota.Sql.runsettings ...` — bez filtra wyłączającego WPF; włączone testy SQL limitów GUS.
- `dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-build --no-restore --filter Category!=ManualGusBirLive ...` — tylko offline, bez rzeczywistych żądań GUS.
- `npm run security:diagnostics`, `npx --no-install vitest run --reporter=json ...`, `npm run build` (TypeScript i Vite).
- Pełny standardowy Playwright: tymczasowa konfiguracja dziedziczy `playwright.config.ts`, w końcowej próbie zachowuje port 4173, używa zweryfikowanego istniejącego preview i wyłącza trace ze względu na dostępne miejsce. Wszystkie pliki `tests/e2e`, jeden worker, zero retries i wyłączeń przypadków.
- Osobny Playwright `playwright.vat.config.ts`: rzeczywisty React/API/SQL na portach 5183/7183, syntetyczna baza `xKsef_Tests_<GUID>`. Preflight potwierdza faktyczny proces API i bazę jego sesji SQL. Baza robocza nie służy tym testom.
- `dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build` i porównanie nazw migracji z odczytem `xKsef.__EFMigrationsHistory`.
- `git diff --check`.

Formalny punkt odniesienia: HEAD `4aebe6b`, **5739/5745**. To baseline właściciela, a nie liczba pośrednich celowanych przebiegów. Tożsamości .NET, GUS i Playwright odtworzono z `%TEMP%/xksef-4c-fixes-20261211/`; pełną listę React odtworzono uruchamiając 784 testy z tego HEAD w osobnym katalogu. Kopia źródeł nie zmieniała roboczego drzewa. Powtórne uruchomienia nie powiększają liczby unikalnych przypadków.

Artefakty bieżące: `%TEMP%/xksef-stage5-regression-20261213/` — TRX, JSON, logi, lista migracji i szczegółowe inwentarze. Pliki połączenia i własne procesy/testowa baza są sprzątane po weryfikacji.
## Zakres zmian w testach

Względem formalnego baseline .NET dodano 84 przypadki: `ReferenceCatalogTests` 19, `TechnicalReferenceCatalogTests` 19, `VatPreferenceTests` 7, `ReferenceCatalogSqlTests` 25, `BrowserAuthenticationTests` 11 (1 katalogu i 10 konfiguracji VAT), hash operacji 1 i zgodność historii 2. Żadnej tożsamości .NET nie usunięto ani nie przemianowano.

React: **29 nowych**, **0 usuniętych** — `ReferenceCatalogClient.test.ts` 22, `vatFormDefaults.test.ts` 6, `ApiClient.test.ts` 1. GUS offline: 13 istniejących przypadków, bez zmian.

Standardowy Playwright: 269 → 276, **8 nowych nazw / 1 usunięta nazwa**, w tym jedno przemianowanie istniejącego przypadku. Rzeczywista nowa zawartość to dwa scenariusze szczegółów pozycji i pięć nawigacji ustawień. Cztery dodatkowe scenariusze React→API→SQL nie istniały w formalnym baseline i są liczone osobno od standardowych 276. Łącznie 280 unikalnych przypadków Playwright; powtórzenia i próby pośrednie nie są dodawane.

Zmodyfikowane istniejące przypadki i wspólne przygotowanie:

| Plik | Zakres zmiany |
|---|---|
| `StoredInvoiceModelAndMigrationTests.cs` | `MigrationOrderAndCurrentTablesIncludeTheContractorCatalog`: trzy nowe migracje, pięć tabel katalogu i preferencje, jawna kontrola pojedynczego seeda `ReferenceCatalogHead`; dotychczasowe asercje FK i operacji pozostały. |
| `SalesInvoiceTests.cs` | `SalesInvoiceMigrationPrecisionAndCompositeTenantForeignKeysAreRealSqlConstraints`: potwierdzenie obecności starszej migracji i nowej ostatniej migracji zamiast wymagania, aby 4A było ostatnie. |
| `SalesInvoiceApi3ETests.cs` | Teoria `SalesInvoice3ERevocationBeforeScopeRejectsAndAfterSqlWaitsForCommit` (2 istniejące przypadki): nowy resolver związany z kontekstem `worker`; zachowano asercje autoryzacji i transakcji. |
| `SalesInvoiceApprovalTests.cs`, `TenantAuthorizationAuditTests.cs` | Dostosowanie pomocniczych konstruktorów do nowej obowiązkowej zależności serwisu; bez zmiany asercji. |
| `BrowserAuthenticationFixture.cs`, `xKsef.Tests.csproj` | Publikacja katalogu w izolowanej bazie fixture, sprzątanie preferencji i kopiowanie technicznych danych testowych; bez wyłączania przypadków. |
| `sales-form.spec.ts` — `line grid fits content, grows with details and keeps the scrollbar next to rows` | Rozróżnienie przycisku zamykania w wierszu od przycisku w szczegółach. |
| `sales-form.spec.ts` — `per-line date uses the native date picker and supports commit cancel clear and save` | Dwuklik edytowalnej komórki otwiera też szczegóły; zachowano testowanie edycji daty. |
| `sales-form.spec.ts` — `line details double-click opens from an editable cell` | Rzeczywista osiągalność siedmiu pól i zamykanie przyciskiem panelu. |
| `sales-form.spec.ts` — `inline details leave workspace scroll unchanged and preserve typing focus across updates` | Uzupełnienie sekwencji Tab o nowy przycisk zamykania. |
| `sales-form.spec.ts` — `inline line details expand independently between their own rows and preserve separate data` | Uzupełnienie sekwencji Tab o nowy przycisk zamykania. |
| `sales-form.spec.ts` — `line operations preserve detail edits and remove the selected row and its descriptions` | Sprawdzenie widocznego przycisku zamykania zamiast braku przycisków w panelu. |
| `sales-form.spec.ts` — `inline detail columns and height follow container width without overlapping the next line` → `inline details keep two columns without overlapping the next line` | Przemianowanie i wymagana stała liczba dwóch kolumn zamiast historycznego adaptacyjnego 4/2/1. Nie usunięto scenariusza; zachowano kontrolę braku nakładania i dostępności pól. |
| `tests/stage5/vat-settings.spec.ts` | W scenariuszu formularza wejście do VAT przez ikonę Ustawienia → VAT; cztery scenariusze nadal obejmują rzeczywiste API i SQL. |

Powyższe zmiany szczegółów pozycji pochodziły z wcześniejszego zlecenia i zostały zachowane. Bieżąca korekta nawigacji dodaje pięć scenariuszy w `settings-navigation.spec.ts`, zmienia wejście do ustawień w jednym rzeczywistym scenariuszu i uzupełnia dwa testy historii po błędzie wykrytym w pełnej regresji.
## Zmienione pliki bieżącej korekty

- Nawigacja: `xKsef.Web/src/app/AppShell.tsx`, `xKsef.Web/src/app/styles.css`.
- Testy nawigacji: nowy `xKsef.Web/tests/e2e/settings-navigation.spec.ts`, istniejący `xKsef.Web/tests/stage5/vat-settings.spec.ts`.
- Naprawy po pełnej regresji: `XKsef.Domain/SalesInvoices/History/SalesInvoiceHistory.cs`, `xKsef.Infrastructure/ReferenceData/VatSettingsService.cs`.
- Testy napraw: `xKsef.Tests/Domain/SalesInvoiceHistoryTests.cs`, `xKsef.Tests/Infrastructure/StoredInvoiceModelAndMigrationTests.cs`, `xKsef.Tests/Integration/SalesInvoiceTests.cs`, `xKsef.Tests/Integration/SalesInvoiceApi3ETests.cs`.
- Dokumentacja: `AGENTS.md`, `docs/VatConfigurationStage5.md`, niniejszy raport, `docs/XKSEF_CONTEXT.md`, `docs/SalesInvoiceImplementationPlan.md`, `docs/SalesInvoiceFunctionalSpecification.md`.

Nie modyfikowano pozostałych zaakceptowanych ekranów, modelu EF, migracji, zależności ani konfiguracji Visual Studio w ramach tej korekty. Szersze wcześniej niezacommitowane zmiany etapu 5 pozostają w drzewie; ich manifest opisuje `VatConfigurationStage5.md`.

## Pełny inwentarz dodanych i usuniętych nazw

.NET porównano jako multizbiór `testId + testName` w TRX: 84 dodane, 0 usuniętych. Powtarzające się nazwy i identyfikatory w danych teorii nie są deduplikowane przy liczeniu wyników. React i Playwright porównano z pełnymi nazwami scenariuszy.

### .NET — 84 nowe przypadki

```text
xKsef.Tests.Application.SalesInvoiceOperationHashTests.ReferenceSelectionUsesV3AndCannotReplayUnderAFrozenOlderHash
xKsef.Tests.Domain.ReferenceCatalogTests.BundleIsStructurallyCompleteAndDeterministicWithoutChangingCalculatorCapabilities
xKsef.Tests.Domain.ReferenceCatalogTests.CurrencyDataMatchesIndependentOfficialXmlIncludingUnknownHistoricalPrecision
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 0)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 1)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 10)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 11)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 12)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 13)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 14)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 15)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 2)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 3)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 4)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 5)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 6)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 7)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 8)
xKsef.Tests.Domain.ReferenceCatalogTests.InvalidPackagesAreRejectedBeforeAnySql(mutation: 9)
xKsef.Tests.Domain.ReferenceCatalogTests.SourceHashesAndVerificationDatesMatchFrozenOfficialFiles
xKsef.Tests.Domain.SalesInvoiceHistoryTests.HistoryRetainsReferenceMetadataWhenPresent
xKsef.Tests.Domain.SalesInvoiceHistoryTests.VersionOneHistoryWithoutReferenceMetadataRemainsReadable
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.ActiveContractsAndPackageDoNotContainTaxEvaluation
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.CatalogHasNoDateInputAndAlwaysProvidesAllCodes(documentDate: "1900-01-01")
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.CatalogHasNoDateInputAndAlwaysProvidesAllCodes(documentDate: "2010-12-31")
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.CatalogHasNoDateInputAndAlwaysProvidesAllCodes(documentDate: "2026-01-01")
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.CatalogHasNoDateInputAndAlwaysProvidesAllCodes(documentDate: "2100-01-01")
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "0 EX", value: 0, treatment: 3)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "0 KR", value: 0, treatment: 1)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "0 WDT", value: 0, treatment: 2)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "22", value: 22, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "23", value: 23, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "3", value: 3, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "4", value: 4, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "5", value: 5, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "7", value: 7, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "8", value: 8, treatment: 0)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "np I", value: 0, treatment: 5)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "np II", value: 0, treatment: 6)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "oo", value: 0, treatment: 7)
xKsef.Tests.Domain.TechnicalReferenceCatalogTests.EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(code: "zw", value: 0, treatment: 4)
xKsef.Tests.Domain.VatPreferenceTests.AllFourteenCodesHaveNoInvoiceDateDependency(date: "2000-01-01")
xKsef.Tests.Domain.VatPreferenceTests.AllFourteenCodesHaveNoInvoiceDateDependency(date: "2026-12-13")
xKsef.Tests.Domain.VatPreferenceTests.AllFourteenCodesHaveNoInvoiceDateDependency(date: "2099-12-31")
xKsef.Tests.Domain.VatPreferenceTests.DisabledSystemDefaultDoesNotInventAnotherDefault
xKsef.Tests.Domain.VatPreferenceTests.ExplicitNoExemptionStopsInheritance
xKsef.Tests.Domain.VatPreferenceTests.InheritanceOrderAndDefaultsRespectCompanyAvailability
xKsef.Tests.Domain.VatPreferenceTests.UserCannotEnableRatesAndDuplicatesAreRejected
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5AReferenceCatalogReadRequiresTenantAndPermissionAndHasNoWriteRoutes
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatAllFourteenCodesPersistForEveryInvoiceDate(date: "2017-01-01")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatAllFourteenCodesPersistForEveryInvoiceDate(date: "2026-12-13")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatAllFourteenCodesPersistForEveryInvoiceDate(date: "2049-12-31")
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatApprovalCapturesReferenceMetadataAndOldHashVersionsStayFrozen
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatCompanyUserPersistenceResetIsolationAndConcurrency
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatDocumentPreservesSelectionsSnapshotsAndIdempotentReplay
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatExemptionResolutionFreezesInheritedValuesAndRecordsExplicitOmission
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatLegacyMetadataRemainsUnknownOnAnOrdinaryEdit
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatPreferencesArePrivateAndCompanyWriteRequiresAdministrator
xKsef.Tests.Integration.BrowserAuthenticationTests.Stage5VatPublicationDoesNotRefreshExistingReferenceSnapshots
xKsef.Tests.Integration.ReferenceCatalogSqlTests.ActualTechnicalReleasePublishesOnIsolatedDatabaseWithoutSyntheticApproval
xKsef.Tests.Integration.ReferenceCatalogSqlTests.AdditiveMigrationPreservesExistingInvoiceBytesAndDoesNotPublish
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CancellationAfterPartialInsertLeavesNoPublicationAndAllowsRetry
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceCurrencies", operation: "DELETE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceCurrencies", operation: "INSERT")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceCurrencies", operation: "UPDATE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceExemptionBases", operation: "DELETE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceExemptionBases", operation: "INSERT")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceExemptionBases", operation: "UPDATE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferencePublications", operation: "DELETE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferencePublications", operation: "INSERT")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferencePublications", operation: "UPDATE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceVatRates", operation: "DELETE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceVatRates", operation: "INSERT")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(table: "ReferenceVatRates", operation: "UPDATE")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.ConcurrentPublishersSerializeAndReaderGetsOneWholeEdition
xKsef.Tests.Integration.ReferenceCatalogSqlTests.EditionsRetainTheirOwnMetadata
xKsef.Tests.Integration.ReferenceCatalogSqlTests.FailedPublicationRollsBackEveryTableAndHead
xKsef.Tests.Integration.ReferenceCatalogSqlTests.InvalidTechnicalPackageIsRejectedBeforeOpeningSql
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublicationRefusesCallerTransactionAndUnrelatedPendingChanges
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublicationRetryConflictHistoryAndDowngradeAreSafe
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublishedRowsCannotBeModifiedOrRemoved(table: "ReferenceCurrencies")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublishedRowsCannotBeModifiedOrRemoved(table: "ReferenceExemptionBases")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublishedRowsCannotBeModifiedOrRemoved(table: "ReferencePublications")
xKsef.Tests.Integration.ReferenceCatalogSqlTests.PublishedRowsCannotBeModifiedOrRemoved(table: "ReferenceVatRates")
```

### React — 29 nowych przypadków

```text
API transport and CSRF keeps tenant membership when company VAT administration is denied
does not vary VAT choices or defaults with date 2017-01-01
does not vary VAT choices or defaults with date 2026-12-13
does not vary VAT choices or defaults with date 2049-12-31
keeps the active tenant after SalesInvoices.Read denial
preserves an existing disabled code when loading with different settings
preserves precision, versions and separate capabilities in tenant scope
rejects late reference responses across tenant generations
rejects malformed technical catalog 0
rejects malformed technical catalog 1
rejects malformed technical catalog 10
rejects malformed technical catalog 11
rejects malformed technical catalog 12
rejects malformed technical catalog 13
rejects malformed technical catalog 14
rejects malformed technical catalog 15
rejects malformed technical catalog 16
rejects malformed technical catalog 17
rejects malformed technical catalog 2
rejects malformed technical catalog 3
rejects malformed technical catalog 4
rejects malformed technical catalog 5
rejects malformed technical catalog 6
rejects malformed technical catalog 7
rejects malformed technical catalog 8
rejects malformed technical catalog 9
reports unpublished data without substituting a local catalog
requires a choice when the server has no available default
uses the server default on the initial line and on manual and automatic additions
```

### Playwright standardowy — 8 nowych nazw

```text
sales-form.spec.ts > double-click inside an already active editor opens details without losing the edit
sales-form.spec.ts > inline details keep two columns without overlapping the next line
sales-form.spec.ts > opening details at the bottom of a long invoice exposes the correct fields without extra scrolling
settings-navigation.spec.ts > denied VAT settings read preserves the selected tenant
settings-navigation.spec.ts > settings disclosure supports Enter Space Tab and Escape at width 1600
settings-navigation.spec.ts > settings disclosure supports Enter Space Tab and Escape at width 800
settings-navigation.spec.ts > settings gear opens VAT category with mouse at width 1600
settings-navigation.spec.ts > settings gear opens VAT category with mouse at width 800
```

### Playwright standardowy — 1 nazwa zastąpiona opisanym wyżej przemianowaniem

```text
sales-form.spec.ts > inline detail columns and height follow container width without overlapping the next line
```

### Playwright React–API–SQL — 4 nowe przypadki względem baseline

```text
vat-settings.spec.ts > administrator configures availability order and default, persisted after login
vat-settings.spec.ts > exemption catalog, custom text and explicit omission work in the invoice
vat-settings.spec.ts > invoice uses configured defaults and preserves stored rates after settings change
vat-settings.spec.ts > user preferences stay private, cannot enable a disabled rate and reset to company settings
```
## Wynik pełnej regresji .NET i ograniczenie WPF

Końcowy .NET: **4757/4763**, 6 błędów, 0 pominiętych; 19 min 13 s. Wszystkie **4514/4514** testów spoza WPF przeszły. WPF uruchomiono w całości: **243/249**. Zbiór sześciu niepowodzeń jest identyczny ze zbiorem formalnego baseline; każde zgłasza `CLIPBRD_E_CANT_OPEN (0x800401D0)`:

```text
InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests(purchase: False)
InvoiceGridNativeCopyPreservesCellLayoutWithoutHeadersOrExtraPdfRequests(purchase: True)
InvoiceGridNativeCopyKeepsLocalDatePolishNumbersNullsAndZeros(purchase: False)
InvoiceGridNativeCopyKeepsLocalDatePolishNumbersNullsAndZeros(purchase: True)
TrimmedInvoiceCellsKeepTheirFullTooltipAndNativeClipboardValues(purchase: False)
TrimmedInvoiceCellsKeepTheirFullTooltipAndNativeClipboardValues(purchase: True)
```

Wszystkie należą do `xKsef.Tests.Wpf.InvoiceContextIsolationTests`. Nie zmieniano WPF ani asercji kopiowania, nie dodano skipów ani filtra wyłączającego testy. Testy Playwright uruchomiono dopiero po zakończeniu pełnego .NET. Nie stosowano uznanego wyjątku do żadnego innego testu WPF ani żadnego błędu poza sześcioma wskazanymi przypadkami. Wynik nie jest deklaracją 100% powodzenia całego projektu.

Model EF: **brak zmian względem ostatniej migracji**. Historia roboczej `xKsef`: **23 oczekiwane / 23 zastosowane / 0 różnic**. W ramach tej korekty nie wykonano migracji ani publikacji roboczej bazy. Dane scenariuszy UI utworzono wyłącznie w oddzielnej bazie, usuniętej po 4/4 testach wraz z własnym procesem API i tymczasowym plikiem połączenia.

Kompilacja końcowa rozwiązania: **0 błędów**, dwa istniejące NU1510 w przebiegu przyrostowym. Wcześniejszy pełniejszy build pokazał również dwa istniejące ostrzeżenia nullable. TypeScript i Vite: poprawne; ostrzeżenie rozmiaru pakietu pozostaje. GUS offline: **13/13**, React: **813/813**, kontrola diagnostyki sekretów: bez wykryć. Bibliotek ani ustawień VS nie zmieniano.
## Przebiegi Playwright i port preview

Pierwszy pełny przebieg: **275/276**, 8,8 min. Wszystkie pięć nowych testów ustawień przeszło. Jedno niepowodzenie pochodziło ze zmiany portu preview na 4183 w tymczasowej konfiguracji: istniejący `invoices.spec.ts` wymaga w asercji adresu `http://127.0.0.1:4173/`. To błąd konfiguracji przebiegu, nie zachowania aplikacji. Asercji ani testu nie zmieniono. Zachowano JSON/log tej próby jako `playwright-port4183.*`.

Przed końcowym pełnym przebiegiem potwierdzono, że port 4173 obsługuje istniejący Vite preview tego workspace. Porównanie SHA-256 pobranego HTML i JS z aktualnym `dist` wykazało zgodność obu plików. Użyto tymczasowo `reuseExistingServer: true`, bez zatrzymywania ani zmieniania istniejącego procesu. Zachowano oryginalny adres, jeden worker, zero retries i pełen zestaw testów. Wyłączony trace ogranicza wykorzystanie dysku; screenshots i raport JSON pozostały. Cztery rzeczywiste scenariusze VAT wykonano oddzielnie: **4/4**, 18,7 s.
