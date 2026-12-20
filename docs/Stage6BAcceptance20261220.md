# Formalny odbiór pakietu 6B — decyzja właściciela 2026-12-20

Właściciel formalnie akceptuje i zamyka **6B — powiązania produktów z pozycjami faktur, resolver i snapshoty**, z datą **2026-12-20**. Zakres B1–B6 i wszystkie dziewięć kryteriów §14 przygotowania 6B spełniono zgodnie z końcowym werdyktem reaudytu. **S6B-AUD-R01 i S6B-AUD-R02 są formalnie zamknięte.** Ponowny audyt nie wykazał nowych ustaleń. Rekomendację „gotowy do formalnego odbioru” przyjęto. Wcześniejsze statusy „niezaakceptowany” pozostają historią, zastąpioną tą decyzją; oryginalnych raportów i manifestów nie przepisano.

**S6B-AUD-R03 pozostaje OTWARTE, Low, nieblokujące:** przekroczenie limitu body może dawać HTTP 500 zamiast 413. Dług jest poza zakresem 6B zgodnie z decyzją właściciela; nie został naprawiony ani zamknięty. Limity nadal obowiązują.

## Zweryfikowana podstawa i chronologia

| Etap | Wynik i status | Dowód |
|---|---|---|
| Formalny odbiór 6A, 2026-12-17 | 5994/5994; zaakceptowany commit `3deff56b2ea3a1e7fb85e098b6ffd9d49555df35` | [Odbiór 6A](Stage6AAcceptance20261217.md) |
| Pierwotna implementacja 6B | 6106/6106, +112 do 5994; oczekiwanie na audyt | [Raport](../artifacts/stage6b-implementation/Stage6BImplementation20261218.md) |
| Pierwszy audyt, wykonany 2026-12-19, historyczna nazwa pliku z 2026-12-18 | Odtworzone 6106/6106; dwa blokujące Medium R01/R02, odziedziczone Low R03; wymaga poprawek | [Audyt](../artifacts/stage6b-audit/Stage6BIndependentAudit20261218.md) |
| Poprawki R01/R02, 2026-12-19 | 6139/6139, +33 do 6106; trwałe red/green, bez formalnego zamknięcia ustaleń na tym etapie | [Raport poprawek](../artifacts/stage6b-remediation/Stage6BRemediation20261219.md) |
| Ponowny niezależny audyt, 2026-12-19 | 6139/6139; dodatkowe 27/27; R01/R02 zamknięte audytowo, 0 nowych ustaleń; gotowy do odbioru | [Końcowy raport](../artifacts/stage6b-reaudit/Stage6BIndependentReaudit20261219.md) |
| Decyzja właściciela, 2026-12-20 | Formalne zamknięcie 6B i R01/R02; nowy baseline 6139/6139 | Niniejszy rejestr |

Przed aktualizacją dokumentacji ponownie sprawdzono **1219 źródeł i ich kopie**, cały manifest reaudytu **3411/3411** oraz cały manifest poprawek **11227/11227**. Brak niezweryfikowanych zmian implementacyjnych po audycie. Staging był pusty; zastane 45 M / 22 N należały wyłącznie do zaakceptowanego pakietu. HEAD, lokalny master, lokalna referencja origin/master i **rzeczywisty origin/master odczytany przez git ls-remote** były zgodne z commitem 6A podanym wyżej. [Kontrola przed odbiorem](../artifacts/stage6b-acceptance/preclosure-verification.json).

Nie powtarzano regresji ani audytu: aktualny stan implementacji jest bajtowo zgodny ze zweryfikowanym stanem reaudytu. Zmiany niniejszego zamknięcia obejmują dokumentację i opisaną poniżej konfigurację publikacji audytowanego pomocnika testowego. Nie wprowadzano dodatkowych zmian implementacji, testów, migracji, zależności ani konfiguracji lokalnej.

## Nowy formalny baseline

**6139/6139**, 0 błędów, pominięć i flaky w końcowych zestawach. Poprzedni formalny baseline **5994/5994** staje się historyczny; przyrost **+145**.

| Zestaw | Poprzedni baseline | Nowy baseline | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4650 | 4771 | +121 |
| GUS offline | 13 | 13 | 0 |
| React | 983 | 1002 | +19 |
| Standardowy Playwright | 331 | 331 | 0 |
| Rzeczywiste React–API–SQL | 17 | 22 | +5 |
| **Razem** | **5994** | **6139** | **+145** |

13 testów quota SQL jest zawartych w .NET (istniejący opt-in runsettings); osobne GUS offline stanowi odrębne 13 przypadków. Rzeczywiste 22 to VAT 4 + produkty 13 + źródła/kopie 5. WPF ma 0 wykonań; wyłączenie dotyczy dokładnie namespace, nie projektu ani targetu Windows. Kod/testy WPF oraz jego nierozwiązane problemy pozostają zachowane.

**Dodatkowe 27/27 scenariuszy audytowych (4050 asercji, 255 żądań) nie zwiększa baseline.** Ponowne wykonania i dodatkowa migracja również nie są doliczane. [Regresja i rozliczenie prób pośrednich](../artifacts/stage6b-reaudit/regression-summary.json), [inwentarz przypadków](../artifacts/stage6b-reaudit/case-inventory.json).

## Zakres przyjętego rozwiązania

Przyjęto kontrakty i kompatybilność B1, model/migrację B2, resolver i transakcje B3, serwisy/API B4, historię i minimalny klient B5 oraz pomiary i bramkę regresji B6. Przyjęto dziewięć kryteriów z [§14 przygotowania](Stage6BImplementationPreparation.md): mapowanie/Link/Refresh/kopie/ręczny dokument; serwerowe źródła i PLAN-R01–R04; tenant/prawa; autonomia/round-trip; dawne formaty i replay; migracja i dane; R05/finanse; pełna regresja; granice zakresu.

R01 zamknięto po potwierdzeniu niezależnej, zamrożonej receptury kopii i zachowania stanu chwili kopiowania mimo późniejszej edycji oryginału. R02 zamknięto po potwierdzeniu prawidłowej osiągalności i cyklu życia receptur, z zachowaniem walidacji nieprawidłowych deklaracji oraz wymagań dla nadal potrzebnych źródeł. Szczegółowe macierze B1–B6, dziewięciu kryteriów, A1–A6 i PLAN-R01–R05 pozostają w końcowym raporcie reaudytu.

A1–A6 i PLAN-R01–R05 pozostają wiążące. Użytkownik wybiera VAT; brak interpretacji prawa podatkowego pozostaje nadrzędną zasadą. Finanse sales-v4/B2, skale, waluty i statusy bez dodatkowych zmian. Limit 8 000 000 B dotyczy wyłącznie create/PUT/save-and-approve, pozostałe limity 4 000 000 B oraz produkt 256 000 B pozostają. Maksimum 10 000 pozycji bez zmian. Migracja 25 była sprawdzana wyłącznie na izolowanych syntetycznych bazach. Odbiór nie oznacza wdrożenia do bazy roboczej; w tej sesji nie wykonywano operacji bazy roboczej ani produkcyjnej.

## Ograniczenia przyjętych dowodów

- Pierwszy audyt jawnie nie zapewniał odrębności autora: implementacja i audyt powstały w tej samej rozmowie. Jego negatywne ustalenia pozostają historycznym dowodem, a nie samodzielną podstawą pozytywnego odbioru.
- Ponowny audyt wykonano w osobnej rozmowie bez implementacji, ze świeżą regresją, własnym modelem sekwencji i SQL. Nie jest to poświadczenie organizacyjnej niezależności zewnętrznej firmy; użyto tych samych bibliotek/LocalDB, fixture i przejrzanych wcześniejszych pomocników. Historyczny red zweryfikowano z zachowanych artefaktów (5714 identycznych bajtów dwóch scenariuszy), bez ponownego uruchomienia starego backendu.
- Własne 27 prób wywołuje funkcje klienta i API/SQL przez fetch; nie renderuje przyszłego UI. Osobne rzeczywiste 22/22 obejmuje istniejący React. Nie wykonano live KSeF/GUS, pełnego nowego audytu wcześniejszych etapów ani wszystkich możliwych harmonogramów współbieżności.
- Zachowano pierwsze 26/27 własnych prób z błędnym wrapperem PUT w skrypcie audytu oraz 12/13 produktów z HTTP 429 po współdzielonym limicie logowania. Po korekcie wyłącznie skryptu i zwykłym odnowieniu okna limitu końcowe pełne zestawy przeszły. Nie ukryto prób pośrednich, nie osłabiono testów ani limiterów.
- R05: 8 świeżych profili SQL, 32 zgodne próbki bajtów/SHA i 16 profili kopii; maksimum 7 942 096 B. Nie jest to gwarancja dla dowolnych maksymalnych pól. Koszty dużych dokumentów (około 29,9 MB odpowiedzi i 3,33 GB łącznych alokacji w dużym profilu) pozostają jawne. Lifetime peak wspólnego testhost nie jest niezależnym szczytem każdego profilu; bez SLA, produkcyjnego benchmarku i pomiarów gotowego UI 6E.
- NuGetAudit=false w buildzie kopii nie stanowi świeżego audytu podatności zależności. Istniejące ostrzeżenia kompilacji/zależności oraz ograniczenie guardu do zbadanych kształtów SQL pozostają zachowane.

4B-B pozostaje Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące na dotychczasowych warunkach. Odbiór 6B nie zamyka tych ustaleń ani R03.

## Przechowywanie dowodów i publikacja

Zachowano oryginalne raporty, surowe logi, TRX/JSON/trace, kopie źródeł, binaria i manifesty w `artifacts/`. Przed odbiorem cały katalog był ignorowany i żaden plik artifacts/ nie był śledzony. Kontrola publikacji ujawniła, że trwałe testy R05 wymagają istniejącego źródła `artifacts/stage6b-implementation/measure-react-transport.mjs`. Dodano wąski wyjątek `.gitignore` wyłącznie dla tego źródła testowego; jego treść jest identyczna z manifestem poprawek (SHA-256 `6ea112034fcc080bb20f2069a7fa37070bd99eab3aa4fba311933dd0f161be27`). Nie zmieniono implementacji ani testów; uzupełniono jedynie zawartość publikowanego pakietu o audytowaną zależność. Wszystkie pozostałe artefakty nadal są ignorowane. Nie wymuszano dodania surowych wyników, baz, key-ringów, sekretów, zależności ani plików tymczasowych. Rejestr formalnego odbioru, stan etapu i kontekst są wersjonowane w Git; surowe dowody pozostają lokalne i nie będą dostępne z samego klonu repozytorium. Do ich archiwizacji należy zachować istniejące katalogi; nie usuwano ich.

Manifest reaudytu SHA-256: `7b49ce836a857aa1e7eb2e35040d23f8a0a2334298f558f2c5bbaee28c26f47c` (3411 wpisów).
Manifest poprawek SHA-256: `8c1a1831518235936e7f9f1a8a8c05839687d09f28318dc500c4de20b928f981` (11227 wpisów).

Po aktualizacji dokumentacji historyczne manifesty nadal opisują stan audytowany sprzed formalnego odbioru. Zamierzone różnice dokumentacyjne nie są nową implementacją; nie aktualizuje się wstecz ich hashy ani statusów. Kontrola odbiorowa oddzielnie porównuje implementację z tym stanem. Końcowy inwentarz stagingu, hash commita, wynik zwykłego push i odczyt rzeczywistego master są zachowywane w `artifacts/stage6b-acceptance/` oraz przekazywane właścicielowi w podsumowaniu. Właściciel jawnie upoważnił jeden commit i push bez force.

## Punkt zatrzymania

**6A i 6B formalnie zamknięte. Cały etap 6 pozostaje nieodebrany. Następny punkt wznowienia: 6C — użycie produktów na fakturze w React, status: NIEROZPOCZĘTY.** Oczekiwanie na osobne zlecenie właściciela; w tej sesji nie rozpoczyna się analizy, przygotowania ani implementacji 6C–6E.

## Sumy kontrolne oryginalnych raportów

| Plik oryginalny | SHA-256 przed odbiorem |
|---|---|
| `artifacts/stage6b-implementation/Stage6BImplementation20261218.md` | `886cfe0e0e83342f1bf64c1784ea6dc34434e208842513156f073eee9efe34ac` |
| `artifacts/stage6b-audit/Stage6BIndependentAudit20261218.md` | `9f0986f14274888f7d3d2d24d2cde87d6d70ef2edd6577c07920b58da499b005` |
| `artifacts/stage6b-remediation/Stage6BRemediation20261219.md` | `325134ceac0c6dae9bc08105d0ebaf0b6d26c47acc3e34fc2ab6fde54f7ef036` |
| `artifacts/stage6b-reaudit/Stage6BIndependentReaudit20261219.md` | `3b0af8af3c0b1aff12a3fa63d7f07d260ad3f1bfe03cf8577c749f98def77046` |
