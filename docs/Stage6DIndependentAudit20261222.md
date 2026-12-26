# Niezależny audyt implementacji 6D — xKsef

**Rekomendacja: nie akceptować 6D w obecnym stanie.** Odtworzono utratę ręcznie wpisanej nazwy pozycji, także pusty prefill produktu po wykonaniu bariery edytora. Ustalenie **S6D-AUD-R01, Medium, blokujące** pozostaje otwarte. Dodatkowo wykryto **S6D-AUD-R02, Low, nieblokujące** dotyczące walidacji niewybranych grup snapshotu.

Pełna obowiązkowa regresja audytora: **6416/6416**, bez błędów, pominięć i ponowień Playwright. Własne dodatkowe przypadki: **78 zgodnych / 81 wykonanych**, trzy niezgodne wykonania odpowiadają dwóm ustaleniom. Zielona regresja nie usuwa potwierdzonego problemu nazwy.

Raport ma nazwę z datą 2026-12-22 zgodnie ze zleceniem. Przegląd i wykonania testów odbyły się 2026-12-22; raport, końcowe kontrole i cleanup domknięto po wznowieniu **2026-12-23**. Formalny baseline **6295/6295 pozostaje bez zmian**. Nie dokonano formalnego odbioru 6D ani całego etapu 6. 6A–6C i ich formalne odbiory pozostają zamknięte; niniejszy raport nie przepisuje ich historii. 6E nie rozpoczęto.

## 1. Przedmiot, niezależność i stan źródeł

Audyt wykonano w osobnej sesji od implementacji: własny przegląd, własna regresja, dodatkowe scenariusze, analiza historycznego trace i próba porównawcza frontendu odbiorowego 6C. Nie wprowadzano poprawek aplikacji, istniejących testów ani kontraktów. Jest to niezależność sesji i oceny, bez poświadczenia niezależności organizacyjnej zewnętrznej firmy. Użyto tego samego komputera, LocalDB, bibliotek i części przejrzanych fixture projektu.

Źródła wymagań:

- [Kontekst projektu](XKSEF_CONTEXT.md), AGENTS.md i nadrzędna decyzja o braku interpretacji prawa podatkowego.
- [Zaakceptowany plan etapu 6](Stage6ProductCatalogImplementationPlan.md), [analiza i A1–A6](Stage6ProductCatalogAnalysis.md).
- [Przygotowanie wykonawcze 6D](Stage6DImplementationPreparation.md): D0–D7, D-F01–D-F20, PLAN6D-R01–R04 i dwanaście kryteriów.
- Formalne odbiory [6A](Stage6AAcceptance20261217.md), [6B](Stage6BAcceptance20261220.md), [6C i S6C-AUD-R01](Stage6CAcceptance20261222.md).
- [Raport wykonawcy 6D](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md), źródła, wyniki runnerów, manifesty i zachowane niepowodzenia pośrednie.

HEAD na wejściu: `4c70b60876508f112da557c39e58d79883213732`. Zastano **19 zmodyfikowanych i 14 nowych plików**, łącznie 33, pusty staging. To audyt niezatwierdzonego zestawu roboczego względem formalnie odebranego 6C. Nie wykonywano fetch, commita ani push.

Weryfikacja SHA-256 potwierdziła zgodność manifestów wykonawcy:

| Manifest | Wynik |
|---|---:|
| Wszystkie źródła i dokumentacja | 1269/1269 |
| Zamrożony kod i testy | 1178/1178 |
| Historyczne dowody implementacji | 3764/3764 |

Zgodność sprawdzono ponownie przy zakończeniu audytu. Nowy raport audytu i jego własne artefakty są osobnymi dokumentami; nie zmieniają historycznych manifestów. Dowody: [stan wejściowy](../artifacts/stage6d-audit/entry-manifest.json), [źródła](../artifacts/stage6d-audit/final-sources-manifest.json), [zamrożenie](../artifacts/stage6d-audit/final-sources-final-state.json), [dowody wykonawcy](../artifacts/stage6d-audit/final-evidence-manifest.json).

## 2. Metodyka

1. Porównano wszystkie 33 pliki z HEAD i prześledzono wywołania aż do istniejącego mapowania domenowego, resolvera VAT, kanonizacji, grafu kopii, transakcji i zwykłego zapisu.
2. Sprawdzono projekcje S/L/K, pięć grup UI, atomowe Vat+Exemption i Price+PriceBasis, null/zero/brak wpisu oraz selektywne czyszczenie raw/invalid.
3. Przejrzano guardy revision/version/documentKey/operationId i kontekstu sesji, buforowanie porcji, cancel, late saved i konflikty niezapisanych źródeł.
4. Uruchomiono wszystkie obowiązkowe zestawy na niezmienionym kodzie. Testy WPF wyłączono dokładnie po namespace, zachowując target Windows i testy współdzielone.
5. Własne próby objęły 31 masek grup, 24 literalne kombinacje finansowe, decimal/raw, błędy drugiej porcji 200+1, cancel i późną odpowiedź, rzeczywiste grupy/SQL, prawa i tenanty oraz wielokrotne próby epizodu nazwy.
6. Oryginalny trace nazwy przeanalizowano na poziomie akcji, snapshotów DOM i żądań. Przy nowych próbach zarejestrowano zdarzenie input, kolejną klatkę i zapis do właściwości value. Osobno zbudowano frontend z HEAD 6C w katalogu audytu.
7. Ponowiono pełne profile 6D do 10000 linii, odczyt na kartotece 100000 produktów, pomiary komend EF/rund SqlClient i narzędzie dużych grafów. Powtórzeń i asercji nie doliczano jako nowych przypadków.

Operacje UI korzystały z komórek AG Grid, przycisków, checkboxów i dialogów. API służyło również do setupu i kontrolowanych zmian źródła, SQL do niezależnego sprawdzenia persystencji. Własne próby czystych funkcji są tak oznaczone; nie zastępują dowodu kontrolki. Wymuszone niespójne DTO w R02 to próba odporności klienta, a nie odpowiedź zaobserwowana z rzeczywistego serwera.

## 3. Ustalenia

| ID | Klasa | Status | Wpływ na rekomendację |
|---|---|---|---|
| S6D-AUD-R01 | **Medium** | Otwarte; dwa niezależne odtworzenia na rzeczywistym 6D | **Blokuje akceptację** |
| S6D-AUD-R02 | **Low** | Otwarte; kontrolowana niespójna odpowiedź | Nieblokujące samodzielnie |

Nie wykazano nowych ustaleń Critical ani High w badanym zakresie. Nie jest to deklaracja kompletnego audytu bezpieczeństwa całego projektu.

### S6D-AUD-R01 — wpis nazwy może zniknąć przed zatwierdzeniem edytora

**Stan faktyczny.** Na zapisanej fakturze z ręczną pozycją dodanie kolejnej pozycji, wpisanie `Nowa lokalna pozycja` do automatycznie otwartego edytora i Enter może pozostawić pustą nazwę. Następne „Zapisz jako produkt” otwiera pusty prefill mimo wykonania editorBarrier. Nie jest to wyłącznie chwilowo nieodmalowana komórka.

Odtworzenia na aktualnym kodzie:

| Próba | Warunki | Wynik |
|---|---|---|
| AUD-N02, CPU 1, sekwencje 1–20 | Rzeczywisty React–API–SQL, bez spowolnienia CPU | **Sekwencja 20: pusty prefill**; 19 wcześniejszych zgodnych |
| AUD-N02, CPU 4, sekwencje 1–20 | Ten sam przepływ, diagnostyczne spowolnienie CPU | 20 zgodnych; nie oznacza naprawy |
| AUD-NDIAG current6d | Oddzielna próba z rejestratorem settera value | **Sekwencja 9: pusty prefill**; 8 wcześniejszych zgodnych |
| AUD-NDIAG reference6c | Frontend z commita odbiorowego 6C, ten sam kompatybilny backend audytowy | 40 zgodnych; ograniczenia porównania w §4 |

W pierwszym odtworzeniu input miał pełny tekst w chwili **623,7 ms** i w microtask, natomiast w kolejnej klatce **640,8 ms** ten sam podłączony element miał `value=""`. Pusty był również prefill produktu. W drugim odtworzeniu:

```text
600,8 ms  input:       "Nowa lokalna pozycja"
602,7 ms  value setter: pełny tekst → "", isConnected=true, controlled value=""
629,8 ms  Enter:       value=""
następnie             prefill produktu=""
```

Stos drugiego zapisu prowadzi do aktualizacji kontrolowanego inputu przez React w zbudowanym `assets/index-0Zhlh7Jk.js`, m.in. `9:7670` i `10:8718`. Sprawdzono odpowiadający fragment bundle: przypisuje DOM value z przekazanej kontrolowanej wartości. Ustalono miejsce i kolejność utraty, **nie ustalono ostatecznie, dlaczego bieżąca wartość kontrolowana pozostała pusta**.

Punkty przepływu do dalszej diagnostyki: [ProductLineEditor.tsx](../xKsef.Web/src/features/salesInvoices/ProductLineEditor.tsx), [LineGrid.tsx:83](../xKsef.Web/src/features/salesInvoices/LineGrid.tsx#L83), [LineGrid.tsx:119](../xKsef.Web/src/features/salesInvoices/LineGrid.tsx#L119), [LineGrid.tsx:145](../xKsef.Web/src/features/salesInvoices/LineGrid.tsx#L145), [fromLine](../xKsef.Web/src/features/salesInvoices/useInvoiceProducts.tsx#L118) i bariera w SalesInvoiceForm. Sam ProductLineEditor nie był zmieniany w 6D; nowe renderowania i koordynacja formularza wymagają uwzględnienia w analizie przyczyny.

**Wpływ.** Znika świadomie wpisana treść. Pusty prefill nie wynika z wyboru użytkownika; bariera nie odzyskuje tekstu już utraconego wcześniej. Natywne required poprawnie blokuje utworzenie produktu bez nazwy, lecz nie naprawia utraty wpisu. Nie wykazano zmiany istniejących danych SQL wskutek tego epizodu ani utworzenia produktu z pustą nazwą. Użytkownik może ponowić wpis, co ogranicza ciężar do Medium; gwarancja zachowania danych i zgodności z C-F06/C-F11 oraz kryterium edytora 6D pozostaje niespełniona.

**Pochodzenie.** Symptom był znany wykonawcy, ale nie został usunięty ani formalnie zaakceptowany jako dług. To nowe formalne ustalenie niniejszego audytu. Nie ma podstaw do automatycznego zakwalifikowania go jako zaakceptowanego problemu odziedziczonego z 6C. Próba porównawcza przemawia za regresją zależną od aktualnego formularza/harmonogramu, lecz nie dowodzi konkretnego commita wprowadzającego przyczynę.

**Oczekiwany warunek zamknięcia.** Osobno zlecona poprawka, wyjaśnienie przyczyny, trwały test czuły na utratę między input i Enter oraz niezależna weryfikacja prefillu i persystencji. Samo opóźnienie testu, ponowienie zielonej regresji albo uzupełnianie nazwy w ProductDialog nie zamyka ustalenia.

Dowody: [pierwsze odtworzenie i zdarzenia](../artifacts/stage6d-audit/name-real-cpu1.json), [wynik własnych rzeczywistych prób](../artifacts/stage6d-audit/audit-real-verified.json), [drugie odtworzenie i stos](../artifacts/stage6d-audit/name-diagnostic-current6d.json), [raport diagnostyczny](../artifacts/stage6d-audit/name-diagnostic.json). Trace i screenshoty są w odpowiadających katalogach `audit-real-verified-results` i `name-diagnostic-results`, wskazanych przez raporty runnerów.

### S6D-AUD-R02 — Refresh przyjmuje zmianę niewybranej grupy snapshotu

[readSelectionResponse](../xKsef.Web/src/features/salesInvoices/productSelection.ts#L41) sprawdza maskę, identyfikatory, wersje i kształt snapshotu, ale nie potwierdza zachowania niewybranych grup. Hook porównuje z pokazanym katalogiem jedynie grupy wybrane. Następnie [applyRefresh](../xKsef.Web/src/features/salesInvoices/productRefresh.ts#L112) przenosi **cały** `proposal.productSourceSnapshot` do linii.

W kontrolowanej próbie odpowiedź dla `groups=["Name"]` miała poprawną wybraną grupę Name, lecz zmieniony niewybrany `Price.Value.Amount`. Walidator przyjął odpowiedź, a apply zmienił cenowy baseline:

```text
Cena pozycji:      77   → 77
Baseline Price:   12.5 → 999
Wybrana maska:    Name
```

Jest to luka względem §8 przygotowania 6D, wymagającego sprawdzania zachowania nieobjętych pól. Może zafałszować lokalne kolejne porównanie przy niespójnej odpowiedzi. **Nie odtworzono takiej odpowiedzi na rzeczywistym API.** Istniejąca kanonizacja serwera chroni zapis; nie wykazano przyjęcia zmienionego cenowego baseline przez SQL ani naruszenia autoryzacji. Dlatego Low, nieblokujące samodzielnie, a nie ustalenie o utracie danych w prawidłowej ścieżce serwera.

Zalecane uzupełnienie: walidować niezmienniki odpowiedzi i zachowywać niewybrane grupy z bieżącego baseline, zamiast polegać na całym zwróconym obiekcie. W audycie niczego nie poprawiano. Dowody: [wynik próby](../artifacts/stage6d-audit/wire-observation.json), [AUD-U-WIRE](../artifacts/stage6d-audit/audit-unit-results.json), [źródło własnych prób](../artifacts/stage6d-audit/audit-unit.mjs).

## 4. Epizod pustej nazwy — fakty, hipotezy i granice odtworzenia

### 4.1. Historyczny epizod wykonawcy

Przejrzano oryginalny `real-baseline-stage6c-final-state.json`, screenshot i trace przypadku `E03 real fromLine new local line of saved invoice uses the actual CreateSource scope`.

- Trace rejestruje fill z zamierzonym tekstem, następnie Enter, otwarcie szczegółów i formularza produktu.
- Przed Enter snapshot pokazuje już pusty kontrolowany input. Po otwarciu pusty jest także input `name` w produkcie.
- Screenshot potwierdza natywne „Please fill out this field”. Nie wysłano POST produktu w oczekiwanym miejscu.
- W tej części przepływu nie wykonywano Refresh ani zmiany waluty. Dokument był ręczny; nie ma odczytu compare, który zwróciłby pustą nazwę katalogową.
- Wcześniejszy GET dokumentu 404 podczas odtwarzania aktywnego tenanta zakończył się później poprawnym GET 200. Sam 404 nie wyjaśnia utraty tekstu w nowym wierszu.

Dowód wyodrębnionej osi czasu: [name-episode-timeline.json](../artifacts/stage6d-audit/name-episode-timeline.json). Oryginały wykonawcy zachowano bajtowo. Nie uznano późniejszego 1/1 ani pełnego 17/17 za naprawę.

### 4.2. Zbadane ścieżki

| Ścieżka | Ocena |
|---|---|
| Rzeczywiście pusta ręczna pozycja, świadome usunięcie nazwy, Escape anulujący edycję | Poprawne możliwe źródło pustego prefillu; nie odpowiada odtworzeniom z pełnym input i Enter |
| Błędne mapowanie Product.Name / opisu katalogowego lub compare | Nie wyjaśnia epizodu; ręczna pozycja nie miała źródła produktu, nazwa zniknęła przed ProductDialog |
| ProductDialog czyści poprawny initial podczas pobierania form-options | Nie potwierdzono; własne ślady pokazują pustą wartość wcześniej, w edytorze pozycji |
| Zmiana edytora native → ProductLineEditor po uzyskaniu Products.Read | Dwie kontrolowane próby z opóźnionym prawem przeszły. Nie udowodniono tej przyczyny; w oryginalnym trace odpowiedź praw poprzedzała dodanie wiersza |
| Nieaktualny saved/load lub zamiana celu po indeksie | Przejrzano guardy i przepływ GUID. W odtworzeniach nie było oczekującego zapisu przy wpisywaniu nowej nazwy; nie wykazano tej przyczyny |
| Aktualizacja kontrolowanego inputu pustą wartością podczas renderowania formularza/AG Grid | **Bezpośrednio zaobserwowana** w drugim odtworzeniu. Dokładne źródło nieaktualnej wartości pozostaje hipotezą wymagającą dalszej diagnostyki |

Podejrzane współdziałanie obejmuje lokalną wartość custom editora, onValueChange, onInputCapture/touchLine, aktualizacje definicji kolumn i wyników obliczeń oraz renderowania po zmianach stanu. Nie wskazano jednej z tych czynności jako udowodnionej przyczyny pierwotnej. Nie przypisano problemu do SQL, limitera ani obciążenia wyłącznie na podstawie współwystępowania.

### 4.3. Próba porównawcza 6C

Z `git archive HEAD xKsef.Web` zbudowano osobny frontend 6C. Użyto niezmienionych zależności, zgodnych z HEAD; bieżących źródeł i dist aplikacji nie nadpisywano. HTML i assets referencyjne podstawiono wyłącznie w przeglądarce próby audytowej. Backend był bieżący, ze zgodnymi istniejącymi kontraktami i addytywnym compare; nie uruchomiono osobnego starego backendu.

Referencja 6C zachowała nazwę w **40/40** sekwencjach. Bieżące 6D w tej diagnostyce utraciło ją przy **9. sekwencji**. To istotny wynik porównawczy, ale różnice czasu ładowania assets i sam rejestrator mogą wpływać na rzadki wyścig. **40 zgodnych prób nie dowodzi nieistnienia problemu w całej historii 6C.** Ostateczna geneza pozostaje nieustalona; aktualny defekt 6D jest potwierdzony dwukrotnie.

Dowody: [referencja 6C](../artifacts/stage6d-audit/name-diagnostic-reference6c.json), [źródło diagnostyki](../artifacts/stage6d-audit/name-diagnostic.spec.ts), [build referencji](../artifacts/stage6d-audit/build-reference-6c.log). Sekwencje diagnostyczne kończą porównywany fragment na prefillu; skuteczne powtórzenia AUD-N02 dodatkowo tworzą produkt, zapisują fakturę i sprawdzają SQL.

## 5. Wyniki w dziewięciu obszarach zlecenia

| Obszar | Wniosek audytora |
|---|---|
| 1. Porównanie | Kanoniczny odczyt paczkowy, komplet żądanych ID, Active/Inactive/Unavailable, wspólny resolver VAT. Dokładne decimal, null≠0, wersja bez zmiany wartości nie udaje zmiany Name. Metadane publikacji/preferencji są porównywane między paczkami. R02 ogranicza ocenę odporności odpowiedzi Refresh |
| 2. Częściowy Refresh | Dla prawidłowych odpowiedzi wszystkie 31 niepustych kombinacji pięciu grup zachowuje niewybrane wartości. Puste maski domyślne, atomowe Vat+Exemption, brak zmiany ilości/rabatu/dat. Rzeczywiste Name, Price, VAT oraz dodatkowe Identity+Annex15 potwierdzone SQL. Niewybrane snapshoty wymagają uzupełnienia walidacji R02 |
| 3. Waluta | Jawne propozycje, 0/Gross/brak ceny/manualne/inactive/unavailable/brak Read rozróżnione. Potwierdzenie stosuje tylko Price, pozostałe ceny null; brak propozycji zachowuje stary cenowy snapshot i PriceBasis. Kurs i rabaty kwotowe czyszczone, Percent/raw zachowane; bez konwersji katalogowej ceny kursem |
| 4. Snapshoty, resolver i kopie | Nowy compare współdzieli Load/Snapshot. Refresh korzysta z istniejącego resolve, zachowuje graf kopii/receptury. Rzeczywista kopia odświeżonej kopii i dwie niezapisane waluty zapisują się; nieaktualne potrzebne źródło daje 409 bez rebase. Brak zmian formatów historii i hashy |
| 5. Zachowanie danych | Buforowanie wyników i jeden apply, błąd drugiej porcji, cancel, późna odpowiedź i nowsza edycja przeszły. Revision/version guardy i late saved przejrzane oraz objęte regresją. **Wyjątek blokujący: utrata nazwy R01** |
| 6. API, prawa, tenanty | Nowy POST jest addytywny, dziedziczy CSRF/NoStore/limit kontrolera. Auth i dokument sprawdzane przed zwrotem, źródła ładowane pod istniejącymi blokadami. Własne dwa tenanty: obcy produkt Unavailable bez danych; saved compare bez Edit/Write=200, nowy bez Edit=403, bez Products.Read=403. Nie wykazano zmiany SQL przez compare |
| 7. Brak regresji 6A–6C | Wszystkie istniejące przypadki zachowane i zaliczone, w tym kopie, +1/max i atomowa odmowa S6C-AUD-R01. Nie można jednak potwierdzić pełnego braku regresji funkcjonalnej edytora wobec R01. Formalnych odbiorów historycznych nie zmieniono |
| 8. Testy i +121 | Przyrost liczbowy potwierdzony bez brakujących przypadków baseline. Jest to przyrost rejestracji runnerów, nie 121 niezależnych scenariuszy biznesowych. Testy pozytywne nie wykrywały rzadkiej utraty nazwy ani luki R02; dodatkowe próby ujawniły oba problemy |
| 9. Zakres 33 plików | Wszystkie pliki mają związek z zaakceptowanym 6D lub jego weryfikacją. Brak zmian modelu, migracji, zależności, algorytmów finansowych i WPF. Szczegółowe rozliczenie w §9; nie stwierdzono nieuzasadnionego rozszerzenia o 6E |

### Wiążące decyzje i kryteria

A1: tożsamość po tenantowym ProductId, bez dopasowania po nazwie/kodzie. A2: istniejące trzy prawa i ich nadpisania zachowane. A3: niezależny create/Link nie zmienia faktury, lecz poprawność prefillu narusza R01. A4: Refresh/waluta nie zwiększają ilości; stare granice +1 pozostają sprawdzane. A5: pełny Select nadal osobny, bez dialogu nadpisania; Refresh jawny i maskowany. A6: mapowanie nazwy bez opisu katalogowego zachowane; R01 dotyczy utraty ręcznego wpisu, nie kopiowania opisu.

PLAN-R01–R04: nie osłabiono kontekstów źródłowych, kolejności blokad, złożonego pochodzenia i autoryzacji create/replay. PLAN-R05: pomiary lokalne nie są odbiorem 6E. PLAN6D-R01–R04 mają właściwe kontrolki i dowody: pełny podgląd grup, spójność między porcjami, rozróżnienie przyczyn braku propozycji, kontrolowany konflikt bez rebase. Własny błąd drugiej porcji uzupełnia dowód atomowości, którego nie zastępuje test z dwoma celami w jednej paczce.

| Kryterium przygotowania 6D | Ocena |
|---|---|
| 1. D-F01–20 i S/L/K | Szerokie pokrycie; niepełna gwarancja edytora/nieobjętych pól z R01/R02 |
| 2. Odczyt compare, świeżość i brak mutacji | Potwierdzone w badanych ścieżkach |
| 3. Dokładna maska i baseline | Prawidłowe rzeczywiste ścieżki; luka odporności R02 |
| 4. Atomowość porcji i niezależne linie | Potwierdzone, także własnym 200+1 i drugim błędem |
| 5. Dialog waluty | Potwierdzone macierzą, kontrolkami i SQL |
| 6. Edytor/raw/fokus/klawiatura | **Niespełnione w pełni: R01** |
| 7. Stare odpowiedzi, saved i retry | Potwierdzone w wykonanych przypadkach; nie wszystkie możliwe harmonogramy |
| 8. Kopie/receptury i S6C-AUD-R01 | Gwarancje zachowane w badanych sekwencjach |
| 9. Prawa, limity, finanse | Bez wykazanego osłabienia |
| 10. Persystencja i zgodność formatów | Potwierdzone w wykonanych ścieżkach |
| 11. Pełna regresja i pomiary | Wykonane; zielony zestaw nie znosi R01 |
| 12. Raport, manifesty, cleanup i granice | Wykonane; decyzja o odbiorze należy do właściciela |

D-F01–04 potwierdzają porównanie/odczyt; D-F05–09 maski, porcje, VAT i prawa; D-F10–13 kopie/konflikty/waluty; D-F14 finanse; D-F16–19 rewizje, izolację odpowiedzi, limity i zgodność historyczną. Oceny dotyczą wykonanych scenariuszy. **D-F15 i wspólna gwarancja zachowania ostatniego wpisu pozostają obciążone R01**, a walidację z §8 należy uzupełnić o R02. D-F20 ma lokalne pomiary z poniższymi ograniczeniami.

## 6. Pełna obowiązkowa regresja i wiarygodność +121

| Rozłączny zestaw | Baseline | Wykonanie audytora | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4771 | **4786/4786** | +15 |
| GUS offline | 13 | **13/13** | 0 |
| React/Vitest | 1110 | **1181/1181** | +71 |
| Standardowy Playwright, pojedynczy pełny przebieg, retries=0 | 362 | **375/375** | +13 |
| Rzeczywiste React–API–SQL | 39 | **61/61** | +22 |
| **Razem** | **6295** | **6416/6416** | **+121** |

W końcowych zestawach: 0 błędów, 0 pominięć, 0 ponowień Playwright i 0 przypadków oznaczonych flaky przez runner. Trzynaście testów GusQuotaSqlServerTests znajduje się **wewnątrz .NET**; osobne GUS offline to odrębne 13 przypadków bezpieczeństwa. WPF ma 0 wykonań; jego kod, 249 historycznych przypadków i nierozwiązane problemy pozostają zachowane.

Rzeczywiste 61: VAT **4**, produkty **13**, źródła/kopie 6B **5**, 6C **17**, 6D **22**. Nowe 6D to **14 funkcjonalnych przypadków i 8 profili pomiarowych**. Dwa powtórzenia profilu nadal stanowią jeden przypadek runnera. Nie doliczono 72 historycznych prób reaudytu 6C, własnych 81 przypadków, pomiarów narzędziowych ani powtórzeń.

Sprawdzono zachowanie wszystkich 6295 nazw/rejestracji baseline z uwzględnieniem krotności. Przy porównaniu opisów znormalizowano encje znakowe XML oraz usunięto prefiksy plików/describe z opisów Playwright; nie deduplikowano odrębnych wierszy danych przez sam tytuł. Brak brakujących przypadków we wszystkich pięciu grupach. Lista nowych ma dokładnie 121 identyfikatorów. Przegląd diff potwierdza brak usunięcia/skip/only starych testów; dwie stare zmiany oczekiwań to etykieta potwierdzenia waluty, a helper save dopasowuje teraz właściwy zapis zamiast odczytowego POST compare.

Dowody audytora: [podsumowanie](../artifacts/stage6d-audit/regression-summary.json), [inwentarz wykonań](../artifacts/stage6d-audit/official-cases.json), [porównanie baseline](../artifacts/stage6d-audit/baseline-inventory-verification.json), [.NET TRX](../artifacts/stage6d-audit/dotnet/regression.trx), [GUS TRX](../artifacts/stage6d-audit/gus-offline/offline.trx), [Vitest](../artifacts/stage6d-audit/react-regression-unrestricted.json), [standardowy Playwright](../artifacts/stage6d-audit/playwright-standard.json), [6C real](../artifacts/stage6d-audit/real-stage6c.json), [6D real](../artifacts/stage6d-audit/real-stage6d.json). Pozostałe trzy raporty real są wskazane w podsumowaniu.

Kompilacja rozwiązania .NET oraz TypeScript/Vite poprawna, model EF bez różnicy, istniejące **25 migracji** zachowane i zastosowane wyłącznie na własnych bazach syntetycznych. Licencje: **93 zależności lockfile, 16 runtime**. Diagnostyka sekretów poprawna. Zachowane ostrzeżenia NuGet/kompilatora, bundle Vite i Node nie zostały uznane za nowe naprawy ani świeży audyt zależności.

Podstawowe polecenia wykonania:

```text
dotnet build xKsef.slnx --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --settings xKsef.Tests/GusQuota.Sql.runsettings --filter "FullyQualifiedName!~xKsef.Tests.Wpf." --logger "trx;LogFileName=regression.trx" --results-directory artifacts/stage6d-audit/dotnet
dotnet test xKsef.GusBir.ManualTests/xKsef.GusBir.ManualTests.csproj --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false --filter "FullyQualifiedName~GusBirLoginOnlySafetyTests"
npm.cmd --prefix xKsef.Web test -- --reporter=json --outputFile=../artifacts/stage6d-audit/react-regression-unrestricted.json
npm.cmd --prefix xKsef.Web run build
npm.cmd --prefix xKsef.Web run licenses:check
```

Playwright wykonano osobno przez `playwright.config.ts`, `playwright.vat.config.ts`, `playwright.products.config.ts`, `playwright.productsources.config.ts`, `playwright.stage6c.config.ts` i `playwright.stage6d.config.ts`, reporter `line,json`, każdy z własnym plikiem JSON i katalogiem output. Konfiguracje real uruchamiano dopiero po bootstrapie, starcie oraz sprawdzeniu PID, ścieżki API i rzeczywistej bazy SQL przez istniejący guard. Nigdy nie użyto runsettings włączających live GUS.

## 7. Dodatkowe przypadki i jakość dowodów

| Rozłączny zestaw własny | Przypadki | Zgodne | Niezgodne |
|---|---:|---:|---:|
| Czyste moduły: 31 masek, 24 finanse, decimal, raw i odpowiedź | 64 | 63 | 1 — R02 |
| Dodatkowe kontrolki z kontrolowanym API | 6 | 6 | 0 |
| Dodatkowe rzeczywiste React–API–SQL | 9 | 8 | 1 — R01 |
| Diagnostyka porównawcza nazwy | 2 | 1 | 1 — R01 |
| **Razem, poza baseline** | **81** | **78** | **3** |

Nie jest to wynik „81/81”; dwóch odtworzeń R01 nie ukryto przez ponowienia. Pętle 20/40, próbki, asercje i profile narzędziowe nie są dodatkowymi rejestracjami. Pełny [inwentarz dodatkowy](../artifacts/stage6d-audit/additional-summary.json) zachowuje nazwy i wyniki.

Istotne rozszerzenia względem stałego zestawu:

- rzeczywisty błąd **drugiej** paczki resolve przy 201 liniach, także dla zmiany waluty; zachowane wszystkie stare dane i maski;
- cancel opóźnionego Refresh, późniejszy ręczny wpis i brak nadpisania po nadejściu starej odpowiedzi;
- brak wpisu Price zachowujący Gross oraz pozostałe ręczne pola;
- 31 kombinacji pięciu grup i kontrola wszystkich nieobjętych pól;
- 24 kombinacje czterech metod VAT × Net/Gross × trzech rabatów; literalne netto **180,00**, VAT **41,40**, brutto **221,40**, bez kursu VAT PLN null;
- cztery rzeczywiste ścieżki zmiany waluty i zapisu SQL dla tych samych literalnych sum;
- rzeczywisty Identity+Annex15 bez odświeżenia Name/Price/VAT/ilości/rabatu; źródło kwalifikacji sprawdzone niezależnie w SQL;
- powtarzany compare: niezmienny cały nagłówek/RowVersion, linie i liczby snapshotów historii, zdarzeń oraz operacji;
- dwa własne tenanty i rzeczywiste odmowy praw zgodne z kontraktem;
- dwie kontrolowane próby zmiany dostępności custom editora i właściwe wielokrotne odtworzenia nazwy.

Nowe trwałe testy 6D są przydatne, ale dominują w nich pojedyncze sekwencje i współdzielone fixture. Część 71 testów Vitest sprawdza proste deklaracje grup; nie należy przedstawiać liczby +121 jako wyczerpania przestrzeni zdarzeń UI. R01 pokazuje konkretną lukę: pojedynczy poprawny przebieg aktywnego edytora nie chroni przed utratą po świeżym dodaniu wiersza. R02 pokazuje brak niezależnego negatywnego testu niewybranych grup odpowiedzi.

### Próby pośrednie audytora

Zachowano wszystkie raporty, także nieudane. Pierwsze pomocniki UI nie odkryły testów z powodu ścieżki preview/trybu ES modules/importu; nie policzono ich jako wykonań przypadków. Sandbox blokował procesy potomne i serwer MSBuild; poprawny build wykonano z jednym węzłem, bez współdzielonego serwera. Nie zmieniano aplikacji w celu obejścia niepowodzeń.

Pierwszy własny zestaw real dał 2/8: jeden błąd wynikał ze zbyt wczesnego `innerText` przy poprawnym prefillu, cztery z oczekiwania `10.0000` zamiast poprawnego tekstu DTO `10`, jeden z oczekiwania Source w wejściowym DTO kwalifikacji, gdzie pole nie istnieje. Poprawiono **wyłącznie harness audytu**: ocenę nazwy oparto na prefillu, reprezentację rabatu na kontrakcie, źródło Annex15 na SQL. Literalnych oczekiwań finansowych nie zmieniono. Następny zestaw dziewięciu przypadków dał 8/9 z rzeczywistą utratą nazwy; osobna diagnostyka potwierdziła ją ponownie. Nie mylono pierwszego przejściowo pustego DOM z późniejszym potwierdzonym defektem.

## 8. Pomiary i granice techniczne

Niezależny M01 na własnej kartotece 100000 produktów, trzy próby każdego rozmiaru:

| Produkty | Paczki | Komendy EF | Rundy SqlClient | Czasy [ms] |
|---:|---:|---:|---:|---|
| 1 | 1 | 20 | 40 | 414,0 / 19,5 / 16,7 |
| 200 | 1 | 20 | 42 | 87,2 / 32,4 / 44,7 |
| 201 | 2 | 40 | 82 | 102,9 / 98,4 / 60,6 |
| 1000 | 5 | 100 | 210 | 225,5 / 218,7 / 273,3 |

[Pełny pomiar](../artifacts/stage6d-audit/M01-sql-catalog-profiles.json) potwierdza koszt zależny od paczek i brak N+1 na linię w tej ścieżce. Komendy EF nie są utożsamiane z rundami protokołu. Nie mierzono wszystkich fizycznych odczytów stron SQL ani zimnego cache OS.

Wszystkie osiem profili M02/M03, po dwa powtórzenia, wykonało **pełny Name Refresh oraz cenową zmianę waluty wszystkich linii** 1/100/1000/10000, dla jednego i różnych produktów. Niezależne agregaty SQL sprawdzały wszystkie linie. Maksymalnie **27 wierszy DOM**, maksymalny zapis **6245313 B**. [16 pomiarów](../artifacts/stage6d-audit/artifacts/stage6d-implementation/M02-M03-profiles.json) zachowuje czasy, bajty i próbki heap.

Ponowiono także narzędzie grafów: **15 pomiarów** 2/32/256/1000/10000 receptur. Przy 10000 zachowano pełny graf, resolve miał **12981138 B**, writeDraft **12981230 B**, odmowa nastąpiła przed HTTP, **0 wywołań sieci**. To graf z syntetycznymi tokenami, bez weryfikacji ich digestów przez serwer. Osobny rzeczywisty przypadek M03 potwierdził przyjęcie mniejszego grafu kopii odświeżonej kopii i dwóch niezapisanych walut. [Wynik narzędzia](../artifacts/stage6d-audit/M03-source-graphs.json).

Warunki: lokalny Windows/LocalDB, istniejące biblioteki i Debug. Część zestawów działała równolegle; M01 częściowo nakładał się na profile przeglądarkowe. Czasy obejmują różne warstwy zgodnie z helperami, a heap jest próbką. Brak pomiaru produkcyjnego, izolowanego peak/alokacji każdego scenariusza, SLA i deklaracji zakończenia 6E. Zachowane limity: 10000 linii, 200 celów/4000000 B resolve/compare, 8000000 B create/PUT/save-and-approve, 32 kroki, 2000 kontekstów, 10000 receptur, zakres ilości decimal(22,6).

## 9. Rozliczenie wszystkich 33 plików

Każdy plik przejrzano. „Zasadny” oznacza związek z zakresem; nie usuwa zastrzeżeń R01/R02 do zachowania całego rozwiązania.

| Nr | Plik | Uzasadnienie / ocena zakresu |
|---:|---|---|
| 1 | AGENTS.md | Status implementacji i punkt audytu; zasadny wpis wykonawczy, bez formalnego odbioru |
| 2 | docs/Stage6Acceptance.md | Bieżący rejestr etapu, zachowana historia i baseline |
| 3 | docs/Stage6ProductCatalogAnalysis.md | Aktualizacja statusu, zachowane A1–A6 |
| 4 | docs/Stage6ProductCatalogImplementationPlan.md | Aktualizacja statusu wykonania, bez rozpoczęcia 6E |
| 5 | docs/XKSEF_CONTEXT.md | Aktualny punkt wznowienia; stare opisy zachowane jako historia |
| 6 | docs/Stage6DImplementationPreparation.md | Zaakceptowany szczegółowy plan i decyzje wykonawcze; zasadny dokument nowy względem HEAD |
| 7 | xKesf.Application/SalesInvoices/ISalesInvoiceProductSources.cs | Addytywna metoda CompareAsync |
| 8 | xKsef.Api/Controllers/SalesInvoicesController.cs | Addytywna odczytowa akcja POST compare |
| 9 | xKsef.Contracts/SalesInvoices/ProductSourceContracts.cs | Odrębne DTO compare; stare formaty zachowane |
| 10 | xKsef.Infrastructure/Products/SalesInvoiceProductSources.cs | Compare używa istniejącego Load/Snapshot i autoryzacji; brak nowego zapisu |
| 11 | xKsef.Web/src/app/styles.css | Style panelu, tabeli różnic, postępu i podsumowania |
| 12 | xKsef.Web/src/features/salesInvoices/LineDetails.tsx | Status źródła i akcja pojedynczego Refresh |
| 13 | xKsef.Web/src/features/salesInvoices/LineGrid.tsx | Przekazanie narzędzi porównania do kontekstu; istotny kontekst diagnostyki R01 |
| 14 | xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx | Integracja hooka, dialogu waluty i oczekiwania zapisu; R01 wymaga dalszej diagnostyki renderowania |
| 15 | xKsef.Web/src/features/salesInvoices/formState.ts | Jedna maskowana transakcja stanu, guardy i selektywne raw |
| 16 | xKsef.Web/src/features/salesInvoices/productSelection.ts | Obsługa Refresh i historycznej waluty niewybranej Price; luka R02 |
| 17 | xKsef.Web/src/features/salesInvoices/useInvoiceProducts.tsx | Wspólna koordynacja operacji produktów; zachowany create/Link |
| 18 | xKsef.Web/src/features/salesInvoices/productRefresh.ts | Porównanie, klient, maskowany apply i waluta; luka R02 przy całym snapshotcie |
| 19 | xKsef.Web/src/features/salesInvoices/productRefresh.test.ts | 71 rejestracji Vitest; zasadny zakres, opisane luki pokrycia |
| 20 | xKsef.Web/src/features/salesInvoices/useInvoiceProductRefresh.tsx | Odczyty, porcje, cancel, VAT preview i kontrolki; zasadny zakres |
| 21 | xKsef.Web/tests/e2e/sales-form.spec.ts | Dwie etykiety nowego potwierdzenia waluty; stare asercje finansowe zachowane |
| 22 | xKsef.Web/tests/fixtures/productInvoiceApi.ts | Kontrolowane compare/Refresh i nullable defaults DTO; nie jest dowodem SQL |
| 23 | xKsef.Web/tests/stage6c/realFixture.ts | Ścisłe rozpoznanie odpowiedzi zapisu, aby compare POST nie udawał save |
| 24 | xKsef.Web/tests/e2e/stage6d-refresh.spec.ts | 13 standardowych przypadków kontrolek i błędów |
| 25 | xKsef.Web/playwright.stage6d.config.ts | Rozłączny zestaw real, odziedziczony guard własnego hosta |
| 26 | xKsef.Web/tests/stage6d/README.md | Procedura izolacji, dowodów, pomiarów i cleanup |
| 27 | xKsef.Web/tests/stage6d/product-refresh.spec.ts | 14 funkcjonalnych przypadków real, w tym graf M03 |
| 28 | xKsef.Web/tests/stage6d/performance.spec.ts | 8 pełnych profili, SQL wszystkich celów i jawne ograniczenia |
| 29 | xKsef.Web/tests/stage6d/measure-source-graphs.mjs | Reachability, serializacja i odmowa niepodzielnego dużego grafu |
| 30 | xKsef.Web/tests/stage6d/sql-probe/Program.cs | Pomiar EF i rzeczywistych rund SqlClient na własnej bazie |
| 31 | xKsef.Web/tests/stage6d/sql-probe/SqlProbe.csproj | Wyłącznie referencja do istniejącej Infrastructure; brak nowej zależności runtime |
| 32 | xKsef.Tests/Integration/Stage6DComparisonTests.cs | 13 nowych wykonań API/SQL dla compare |
| 33 | xKsef.Tests/Integration/Stage6DSqlMeasurements.cs | 2 nowe przypadki ograniczonego kosztu SQL; pomiary nie są SLA |

Nie znaleziono zmian migracji, modelu EF, bibliotek, algorytmów sales-v4/B2, magazynu poświadczeń, WPF ani funkcji późniejszych etapów. Pomocniki pomiarów należą do uzgodnionego D6/D7 i PLAN-R05. Ich stałe miejsca zapisu artefaktów wymagają ostrożności podczas ponowień, opisanej w cleanup; nie rozszerzają funkcji produktu.

## 10. Odziedziczone problemy i ograniczenia

- **S6B-AUD-R03** pozostaje otwarte Low, nieblokujące: 500 zamiast 413 po przekroczeniu body. Nie naprawiano ani nie zamykano; nie mylić z nowym R02 walidacji odpowiedzi.
- **OPT1-AUD-R01, 4C-REAUD-R01** pozostają otwarte nieblokujące, **4B-B Deferred**. Nierozwiązanych problemów WPF nie uznano za naprawione.
- Ostrzeżenia zależności, duży bundle i wcześniejsze koszty dużych dokumentów pozostają. Niniejsze pomiary nie likwidują wcześniejszych ograniczeń R05.
- R01 nazwy ma historyczny symptom w raporcie wykonawcy, ale nie status zaakceptowanego odziedziczonego długu. Jego dokładna geneza pozostaje do wyjaśnienia; nie wolno wyłączyć go z rekomendacji wyłącznie dlatego, że część edytora nie zmieniła się w diff.
- Poza zakresem pozostają wszystkie harmonogramy współbieżności, nowy audyt całego wcześniejszego systemu, niezależna maszyna/czysty klon, live KSeF/GUS i pełny benchmark produkcyjny. Poprawne wybrane próby nie ustanawiają gwarancji dla niezbadanych kombinacji maksymalnych pól.

## 11. Cleanup, zachowanie dowodów i końcowy stan

Użyto dwóch własnych hostów z dowodem losowej bazy przed migracją, oddzielnym keyringiem i guardem blokującym zewnętrzne wywołania. Obie bazy, PID i keyringi usunięto istniejącym helperem po weryfikacji tożsamości; brak zasobów potwierdzono w plikach cleanup. Drugi host posprzątano po wznowieniu 2026-12-23. Nie operowano na bazie roboczej ani produkcyjnej.

Dowody cleanup: [pierwszy host](../artifacts/stage6c-implementation/stage6d-audit-owned-20261222/cleanup.json), [host 6D](../artifacts/stage6c-implementation/stage6d-audit-owned-6d-20261222/cleanup.json). Baza zaobserwowana wyłącznie w sesji własnego testhosta .NET była nieobecna po zakończeniu. Nie jest to deklaracja początkowego/końcowego inwentarza każdej krótkotrwałej bazy testów migracyjnych; ich istniejące fixture zakończyły regresję bez błędów cleanup.

Usunięto 180 własnych bezczynnych workerów po pierwszym nieudanym starcie MSBuild, sprawdzając rodzica, komendę i czas utworzenia każdego procesu. Usunięto tylko własne dowiązanie do node_modules w referencji 6C, zachowując docelowe zależności i kopię źródeł. Nie usuwano cudzych procesów, baz ani historycznych trace. [Workery](../artifacts/stage6d-audit/msbuild-owned-cleanup.json), [dowiązanie](../artifacts/stage6d-audit/reference-junction-cleanup.json).

Testy kosztu SQL i niektóre narzędzia mają stałe ścieżki wyników pod stage6d-implementation. Przed ich wykonaniem zabezpieczono oryginalne pliki, własne wyniki skopiowano do stage6d-audit, a historyczne treści przywrócono bajtowo. Końcowe sprawdzenie **3764/3764** potwierdza zachowanie całego manifestu dowodów wykonawcy. Nie przeliczano jego hashy wstecz.

Jedyna nowa nieignorowana zmiana tej sesji to niniejszy raport. Wszystkie zastane 33 pliki implementacji pozostały niezmienione względem wejścia audytu. Własne skrypty, raporty runnerów, referencja, trace i manifesty pozostają w ignorowanym `artifacts/stage6d-audit/`; nie dodawano ich do Git. Końcowe kontrole: [weryfikacja](../artifacts/stage6d-audit/final-verification.json), [manifest dowodów audytu](../artifacts/stage6d-audit/evidence-manifest.json).

`git diff --check` zakończył się kodem 0; dodatkowa kontrola nowych plików i raportu nie wykazała końcowych spacji ani uszkodzonego kodowania. Odnotowano istniejący na wejściu brak końcowego znaku nowej linii w docs/XKSEF_CONTEXT.md. Plik jest identyczny z manifestem wykonawcy; pozostawiono go bez zmiany. To obserwacja formatowania, nie dodatkowe ustalenie funkcjonalne ani nowa poprawka audytu.

## 12. Decyzja dla właściciela

**6D wymaga poprawki przed akceptacją.** Blokadą jest S6D-AUD-R01: potwierdzona utrata ręcznego wpisu nazwy, nadal odtwarzalna mimo pełnej regresji 6416/6416. S6D-AUD-R02 jest osobnym otwartym Low; jego dalszy termin rozstrzyga właściciel.

Rekomenduję osobno zlecić usunięcie przyczyny R01 i trwałą regresję, następnie niezależną weryfikację poprawki oraz decyzję odbiorową. Nie wdrażano żadnej poprawki w audycie. **Baseline nadal 6295/6295, bez formalnego odbioru 6D/etapu 6, bez commita/push i bez rozpoczęcia 6E.**
