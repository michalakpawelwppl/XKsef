# Formalny odbiór i zamknięcie etapu 5 — 2026-12-13

Właściciel projektu formalnie zaakceptował i zamknął etap 5, pakiety 5A–5D, wszystkie poprawki audytowe i poprawki reaudytów. Podstawą decyzji są [pozytywny końcowy reaudyt](Stage5FinalReaudit20261213.md) oraz pełna regresja 5760/5760. Niniejszy wpis zastępuje wcześniejsze statusy oczekiwania na odbiór, zachowując historię i ograniczenia dowodów.

## Rozliczenie zakresu i ustaleń

| Zakres | Formalna decyzja właściciela |
|---|---|
| 5A | Odebrany: techniczne centralne katalogi, publikacja, integralność, historia i autoryzowany odczyt. |
| 5B | Odebrany: snapshoty, resolver, rzeczywiste pochodzenie, persystencja i zgodność historii/replay. |
| 5C | Odebrany: dostępność firmy, hierarchia i preferencje użytkownika, reset, uprawnienia, React i Ustawienia → VAT. |
| 5D | Odebrany: integracja formularza/kalkulatora i technicznego FA(3), regresja i poprawki. |
| R01, R02, R06, R07, R08 | Zamknięte przez ostateczne wycofanie zakresu interpretacji prawa, zgodnie z nadrzędną decyzją właściciela. |
| R03, R04 | Zamknięte po potwierdzeniu ochrony opublikowanych danych i prawidłowej obsługi odmowy uprawnień. |
| R05 | Zamknięte po końcowym potwierdzeniu walidacji rzeczywistej ścieżki DTO/katalogu/form-options. |
| S5-AUD-01–04 | Zamknięte: pochodzenie podstawy, kompletność technicznych snapshotów, zachowanie edycji obu paneli i kontrolowana walidacja odpowiedzi. |
| S5-REAUD-01 Medium | Zamknięte: historyczna preferencja działa po zmianie/usunięciu ID; nowe nieznane ID i próby obejścia są odrzucane. |
| S5-REAUD-02 Low | Zamknięte: rzeczywiste typy enumów, pochodzenie form-options i analogiczne przypadki konwersji typów. |
| Końcowy reaudyt | Pozytywny wynik przyjęty przez właściciela; brak potwierdzonych błędów blokujących odbiór. |

Zachowano raporty [pierwotnego audytu](Stage5IndependentAudit20261213.md), [pierwszych poprawek](Stage5AuditFixes20261213.md), [pierwszego reaudytu](Stage5IndependentReaudit20261213.md), [drugich poprawek](Stage5ReauditFixes20261213.md), [końcowego reaudytu](Stage5FinalReaudit20261213.md) i [regresji wcześniejszego stanu](Stage5Regression20261213.md). Ich dawne rekomendacje nie są przepisywane. Nadal widoczne są ograniczenia: celowany charakter reaudytów, brak szczegółowego pierwotnego tekstu części R01–R08, brak trace i niedostępne załączniki pierwszego timeoutu Playwright, a także współdzielenie katalogu przez fixture i odrębne ponowienia grup audytowych. Akceptacja nie zmienia tych faktów w pełniejszy dowód niż rzeczywiście wykonany.

## Nowy formalny baseline

| Zestaw | Poprzedni formalny zakres porównywalny bez WPF | Nowy formalny baseline | Przyrost netto |
|---|---:|---:|---:|
| .NET bez WPF | 4430/4430 | 4539/4539 | +109 |
| GUS offline | 13/13 | 13/13 | 0 |
| React | 784/784 | 908/908 | +124 |
| Playwright standardowy | 269/269 | 296/296 | +27 |
| Rzeczywiste API/SQL | 0 | 4/4 | +4 |
| Razem | **5496/5496** | **5760/5760** | **+264** |

W obowiązującym zakresie: **0 błędów i 0 pominięć**. Poprzedni formalny baseline etapu 4 wynosił **5739/5745**, w tym 249 specyficznych testów WPF: 243 zaliczone i 6 niezaliczonych. Rachunek zakresu: `5745 − 249 + 264 = 5760` przypadków; `5739 − 243 + 264 = 5760` zaliczeń. Wyłączenie WPF nie jest naprawieniem sześciu błędów ani dodatkowym zaliczeniem; zachowano kod, testy i informację o nierozwiązanym fokusie/schowku. WPF jest definitywnie poza dalszym rozwojem i obowiązkową regresją.

Przyrost +264 składa się z +124 pierwszej integracji/nawigacji, +43 pierwszych poprawek i +97 drugiego pakietu. Standardowy Playwright względem formalnego etapu 4 obejmuje jedno udokumentowane przemianowanie istniejącego przypadku: 28 nowych nazw i 1 usunięta nazwa, netto +27; nie oznacza to usunięcia pokrycia. Ostatnie dwa pakiety nie usuwały istniejących przypadków. Dodatkowe próby audytowe i ponowienia nie zwiększają baseline. Szczegóły identyfikatorów i asercji pozostają w raportach regresji/reaudytów.

## Stan techniczny i granice odbioru

Lokalna robocza xKsef ma **23 zgodne zastosowane migracje**. Trzy migracje etapu 5: `20261212100132_AddCentralReferenceCatalog`, `20261213090000_SealPublishedReferenceCatalogs`, `20261213100000_AddVatPreferencesAndReferenceSnapshots`. Odebrany katalog: **central-technical-2026-12-13**, sequence **2**, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**, hash publikacji `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Zgodność modelu i historii potwierdzona w końcowym reaudycie; w odbiorze nie wykonywano nowych operacji bazy, migracji ani publikacji i nie zmieniano zastosowanych plików.

Interpretacja prawa podatkowego jest ostatecznie wycofana: użytkownik wybiera VAT i odpowiada za decyzje podatkowe. Pozostają techniczna poprawność, możliwości sales-v4/FA(3), autoryzacja i izolacja tenantów. Akceptacja nie zmienia założeń biznesowych, algorytmów finansowych ani istniejących dokumentów.

4B-B nadal **Deferred**; **OPT1-AUD-R01** pozostaje otwarte nieblokujące Low do ponownej oceny przy zmianie EF Core/objętych zapytań; **4C-REAUD-R01** pozostaje otwarte Low do wznowienia 4B-B. Ocena wydajności/współbieżności BigInteger pozostaje otwarta bez deklaracji SLA. Rabaty globalne oraz późniejsze kursy, raty, autosave/lease, rozbudowa formularza i wystawianie zachowują dotychczasowe przypisanie do dalszych prac.

## Repozytorium i punkt wznowienia

Punktem porównania całego pakietu jest formalnie odebrany etap 4: `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`. Końcowy pojedynczy commit etapu 5 obejmuje implementację, trwałe testy, trzy przygotowane i zastosowane wcześniej migracje wraz z Designer/snapshotem, oficjalne zamrożone zasoby ISO/FA(3), generator offline i dokumentację. `.gitattributes` zachowuje bajty źródeł dla hashy; istniejąca zmiana profilu uruchamiania wyłącza automatyczny start wycofanego WPF. Nie dodaje się TEMP, wyników testów, sekretów ani lokalnych konfiguracji.

Odbiór nie powtarza pełnej regresji ani audytu; podstawą są zatwierdzone wyniki. Wykonuje się kontrolę zakresu i `git diff --check`, jeden commit oraz autoryzowany push do origin/master. Hash i wynik publikacji stanowią metadane tego commita i końcowy komunikat sesji, bez dodatkowego commita wpisującego własny hash.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z aktualnym planem implementacji, następnie plan/decyzje przed implementacją. **Analizy i implementacji etapu 6 nie rozpoczęto.**
