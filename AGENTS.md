> **Formalny odbiór 6B — decyzja właściciela 2026-12-20:** pakiet B1–B6 i dziewięć kryteriów zakończenia zaakceptowane; **6B formalnie zamknięty**, S6B-AUD-R01/R02 formalnie zamknięte po pozytywnym ponownym audycie, 0 nowych ustaleń. Nowy formalny baseline **6139/6139** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22), **+145 do 5994/5994**; dodatkowe **27/27** scenariuszy audytowych poza baseline. Pierwotna implementacja i pierwszy audyt 6106/6106; poprawki i reaudyt 6139/6139. Manifest poprawek 11227/11227, reaudytu 3411/3411 zgodne przed odbiorem; kod bez zmian po audycie. **S6B-AUD-R03 pozostaje otwarte Low, nieblokujące, poza zakresem 6B (500/413), bez naprawy.** 6A pozostaje zamknięte, cały etap 6 nieodebrany. **Punkt wznowienia: 6C, nierozpoczęty; oczekiwanie na osobne zlecenie, bez analizy/przygotowania/implementacji 6C–6E.** A1–A6, PLAN-R01–R05 i rzeczywiste ograniczenia audytów zachowane; WPF poza rozwojem i obowiązkową regresją. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące. Odbiór bez ponawiania regresji/audytu i bez operacji bazy roboczej; jeden końcowy commit i zwykły push jawnie zlecone przez właściciela. [Rejestr odbioru i ograniczenia](docs/Stage6BAcceptance20261220.md). Wcześniejsze statusy poniżej są historią, zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-19 — poprawki po audycie 6B:** S6B-AUD-R01 i S6B-AUD-R02 poprawione implementacyjnie i pokryte trwałą regresją red/green. **6B pozostaje niezaakceptowany, oczekuje na ponowny niezależny audyt i decyzję właściciela; ustaleń audytowych nie zamknięto formalnie.** Pełna świeża regresja **6139/6139** (.NET bez dokładnego namespace xKsef.Tests.Wpf. 4771, GUS offline 13, React 1002, standardowy Playwright 331, rzeczywiste React–API–SQL 22), 0 błędów/pominięć/flaky; **+33 względem 6106**, **+145 względem formalnego baseline 5994/5994**, który pozostaje bez zmian. S6B-AUD-R03 (Low: HTTP 500 zamiast 413 po przekroczeniu body) decyzją właściciela pozostaje **otwartym, nieblokującym długiem technicznym poza zakresem poprawek 6B**, bez zmiany kodu obsługi błędów. A1–A6 i PLAN-R01–R05 zachowane; bez nowych migracji, zmian finansowych, zależności i limitów: create/PUT/save-and-approve nadal 8 000 000 B, maksimum 10 000 pozycji. Wyłącznie własne izolowane bazy syntetyczne; zasoby posprzątane, historyczne raporty i artefakty zachowane. **6C–6E nierozpoczęte**, WPF poza rozwojem, 6A pozostaje formalnie zamknięte, etap 6 nieodebrany. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 nadal otwarte nieblokujące. Bez operacji bazy roboczej/produkcyjnej, commita/push. [Raport, surowe wyniki i manifesty](artifacts/stage6b-remediation/Stage6BRemediation20261219.md). Po raporcie praca zatrzymana; oczekiwanie na decyzję właściciela. Wcześniejsze statusy poniżej są historią.

> **Status wykonawcy 2026-12-18 — implementacja 6B:** B1–B6 oraz dziewięć kryteriów implementacyjnych §14 wykonane. **6B zaimplementowany, oczekuje na niezależny audyt i formalny odbiór.** Końcowa regresja **6106/6106** (.NET bez dokładnego namespace WPF 4750, GUS offline 13, React 993, standardowy Playwright 331, rzeczywiste React–API–SQL 19), **+112** względem formalnego baseline **5994/5994**, który pozostaje bez zmian; 0 błędów/pominięć/flaky w końcowych zestawach. Zachowano A1–A6 i PLAN-R01–R05. Po pomiarach R05 właściciel zatwierdził **8 000 000 B wyłącznie create/PUT/save-and-approve**, z pomijaniem odtwarzalnych snapshotów w żądaniu; maksimum 10 000 pozycji bez zmian. Migracja 25 zweryfikowana wyłącznie na izolowanych syntetycznych bazach, własne zasoby posprzątane. Bez wdrożenia do bazy roboczej, commita/push i rozwoju WPF. **6C–6E nierozpoczęte**, etap 6 nieodebrany; 6A pozostaje formalnie zamknięte. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 nadal otwarte nieblokujące. Punkt zatrzymania: decyzja właściciela o niezależnym audycie 6B. [Raport, wyniki i manifesty](artifacts/stage6b-implementation/Stage6BImplementation20261218.md). Wcześniejsze statusy poniżej zachowano jako historię.

> **Formalny odbiór 6A — decyzja właściciela 2026-12-17:** pakiet 6A, S6A-AUD-R01–R06 i S6A-REAUD-R01/R02 zaakceptowane i zamknięte na podstawie końcowej niezależnej weryfikacji i jej manifestu. Nowy formalny baseline **5994/5994** (.NET bez WPF 4650, GUS offline 13, React 983, standardowy Playwright 331, rzeczywiste React–API–SQL 17), **+234** względem 5760/5760; 1128 dodatkowych niezależnych wykonań bez doliczania. A1–A6, PLAN-R01–R05 i jawne ograniczenia zachowane. Cały etap 6 nieodebrany; 6B–6E nierozpoczęte. **Punkt wznowienia: 6B — powiązania produktów z pozycjami faktur, resolver i snapshoty. Status: nierozpoczęty.** 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące; WPF definitywnie poza rozwojem i obowiązkową regresją, problemy zachowane. Bez operacji bazy roboczej i ponawiania regresji/audytu. [Rejestr odbioru i ograniczenia](docs/Stage6AAcceptance20261217.md). Poniższe wcześniejsze statusy są historią, zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-17 — poprawki po reaudycie 6A:** S6A-REAUD-R01 i S6A-REAUD-R02 poprawione implementacyjnie, **oczekują na niezależną weryfikację**. Pełna świeża regresja **5994/5994** (.NET bez WPF 4650, GUS offline 13, React 983, standardowy Playwright 331, rzeczywiste API/SQL 17), 0 błędów/pominięć/flaky, **+63** względem 5931. Zachowano techniczne zamknięcie pierwotnych R02/R04/R05/R06 z reaudytu. 6A/etap 6 nieodebrane, 6B–6E nierozpoczęte; formalny baseline nadal **5760/5760**. Wyłącznie izolowane syntetyczne bazy, własne zasoby testowe posprzątane; bez nowych/zmienionych migracji, operacji bazy roboczej, commita/push i kolejnego niezależnego reaudytu. Raport: [docs/Stage6AReauditFixes20261217.md](docs/Stage6AReauditFixes20261217.md). Wcześniejsze aktualizacje poniżej zachowano jako historię.

> **Status wykonawcy 2026-12-17 — pakiet naprawczy 6A:** na zlecenie właściciela zaimplementowano S6A-AUD-R01–R06. Pełna świeża regresja **5931/5931** (.NET bez WPF 4626, GUS offline 13, React 959, standardowy Playwright 322, rzeczywiste API/SQL 11), 0 błędów/pominięć; **+107** względem 5824/5824. SQL dla stron 1/50/100: 8/8/8 rund protokołu i 24/24/24 z rzeczywistą autoryzacją repozytorium. Gotowe do osobno zleconego niezależnego reaudytu. Ustalenia nie są formalnie zamknięte, 6A/etap 6 pozostają nieodebrane; 6B–6E nierozpoczęte. Formalny baseline etapu 5 nadal **5760/5760**. Wyłącznie izolowane bazy testowe; bez operacji bazy roboczej, nowych migracji, commita/push. Raport: [docs/Stage6AAuditFixes20261217.md](docs/Stage6AAuditFixes20261217.md). Poniższe wcześniejsze aktualizacje zachowano jako historię.



> **Aktualizacja właściciela 2026-12-15:** plan etapu 6 (6A–6E) zaakceptowany z PLAN-R01–R05; A1–A6 obowiązują. Zlecono wyłącznie implementację 6A. 6A zaimplementowany i zweryfikowany: 5824/5824 (+64 względem 5760/5760), 0 błędów/pominięć w końcowych zestawach. Gotowy do niezależnego audytu; bez formalnego odbioru 6A/etapu 6 i bez rozpoczęcia 6B. Migracje tylko izolowane testowe bazy, brak operacji bazy roboczej, commita/push. Kolejny krok po raporcie: niezależny audyt 6A. Plan: docs/Stage6ProductCatalogImplementationPlan.md; raport: docs/Stage6AImplementation20261215.md. Formalny baseline etapu 5 nadal 5760/5760.

# xKsef — instrukcje dla Codex

## Projekt
xKsef to aplikacja .NET 10 do integracji z Krajowym Systemem e-Faktur (KSeF).

Rozwiązanie zawiera aplikację WPF, ASP.NET Core Web API, warstwę Infrastructure, Domain oraz osobny CredentialService.

## Zasady współpracy
1. Nie pytaj o zgodę na standardowe operacje programistyczne, diagnostyczne i testowe.
2. Samodzielnie analizuj kod, wybieraj rozwiązania, implementuj je i uruchamiaj testy.
3. Jeśli wystąpi błąd, zdiagnozuj go, popraw i ponownie zweryfikuj rozwiązanie.
4. Nie zatrzymuj się po każdym kroku. Kontynuuj pracę aż do zakończenia zleconego zadania.
5. Możesz samodzielnie tworzyć i modyfikować pliki, klasy, testy, konfiguracje i migracje EF Core.
6. Możesz wykonywać kompilacje, testy, polecenia Git, operacje na lokalnych bazach developerskich oraz uruchamiać aplikacje.
7. Możesz korzystać z dokumentacji i Internetu, gdy jest to potrzebne.
8. Podejmuj samodzielnie typowe decyzje techniczne, zachowując istniejącą architekturę i standardy projektu.
9. Nie wprowadzaj niepowiązanych zmian ani nie rozszerzaj samodzielnie zakresu funkcjonalnego zadania.
10. Nie pytaj o zgodę na kolejne etapy realizacji tego samego zadania.
11. Nie zmieniaj architektury bez wyraźnej zgody.
12. Nie usuwaj istniejących metod, klas ani właściwości bez sprawdzenia ich użycia.
13. Zachowuj dotychczasowe nazewnictwo i konwencje projektu.
14. W kodzie C# i XAML unikaj niepotrzebnego zawijania linii.
15. W WPF stosuj MVVM. Nie dodawaj logiki aplikacyjnej do code-behind.
16. Zachowuj izolację danych tenantów oraz istniejące mechanizmy autoryzacji.
17. Nie modyfikuj mechanizmów szyfrowania i przechowywania poświadczeń bez osobnej zgody.
18. Po zmianach przedstaw listę zmodyfikowanych plików i wyniki dostępnych testów.
19. Nie wykonuj automatycznie commitów ani push do Git.

## Nadrzędna zasada projektu — decyzja właściciela 2026-12-13
xKsef jest programem do wystawiania i obsługi faktur, nie systemem interpretacji prawa podatkowego. Użytkownik samodzielnie wybiera VAT i odpowiada za decyzje podatkowe. W całym projekcie, także w przyszłych etapach, aplikacja nie analizuje przepisów i nie wykorzystuje ich do ograniczania wyborów, blokowania dokumentów, ostrzegania, wymuszania potwierdzeń ani zmiany danych. Nadal obowiązują techniczna poprawność danych i obliczeń, obsługiwany format FA(3), rzeczywiste możliwości funkcji i autoryzacja. Ograniczeń technicznych nie przedstawiamy jako oceny podatkowej.

## Aktualny etap
6A i **6B formalnie zaakceptowane i zamknięte**; odbiór 6B 2026-12-20. Formalny baseline **6139/6139** (+145 do 5994), dodatkowe 27/27 poza baseline. S6B-AUD-R01/R02 zamknięte; S6B-AUD-R03 otwarte Low, nieblokujące, poza 6B, bez naprawy. Cały etap 6 nieodebrany. **Punkt wznowienia: 6C — nierozpoczęty, oczekiwanie na osobne zlecenie; bez rozpoczynania analizy/przygotowania/implementacji 6C–6E.** Szczegóły: [rejestr odbioru 6B](docs/Stage6BAcceptance20261220.md) i [stan etapu 6](docs/Stage6Acceptance.md).

## Kontekst projektu
Przed analizą lub modyfikacją projektu przeczytaj docs/XKSEF_CONTEXT.md.

## Decyzja właściciela 2026-12-13 — zakończenie rozwoju WPF

Rozwój klienta WPF został definitywnie zakończony. React jest docelowym klientem. Nie rozwijamy, nie naprawiamy ani nie dostosowujemy WPF; jego kod i testy pozostają w repozytorium. Nierozwiązane problemy schowka oraz fokusu z audytu są pozostawione poza dalszym zakresem decyzją właściciela, nie zostały naprawione. Testy specyficzne dla WPF nie są obowiązkową częścią dalszej regresji i nie warunkują odbioru. Obowiązkowe pozostają wszystkie testy współdzielone Domain/Application/Infrastructure/API/SQL/bezpieczeństwa, także historycznie używane przez WPF. Wyłączenie dotyczy dokładnie namespace `xKsef.Tests.Wpf.` (249 przypadków w dotychczasowym zestawie), a nie całego projektu testowego ani jego targetu Windows.

Trwa jeden pakiet naprawczy S5-AUD-01–04, bez reaudytu i formalnego odbioru, bez etapu 6. Migracje i historyczne dokumenty nie są modyfikowane. Raport pakietu: docs/Stage5AuditFixes20261213.md.

## Pakiet poprawek audytu etapu 5 — zakończenie implementacji

S5-AUD-01–04 oraz R05 poprawione implementacyjnie. Pełna regresja poza definitywnie wycofanym WPF: .NET 4525/4525, GUS offline 13/13, React 835/835, Playwright 286/286 + 4/4 rzeczywiste API/SQL; **5663/5663**, 0 błędów/pominięć. +43 nowe przypadki względem 5620/5620 przed pakietem bez WPF. 249 testów WPF zachowano, lecz wyłączono z dalszej obowiązkowej regresji decyzją właściciela; nierozwiązane problemy nie są naprawione. Historyczny baseline 5739/5745 ma porównywalny odpowiednik 5496/5496 bez WPF. Bez migracji/backfill/danych roboczych, zmiany algorytmów, reaudytu, commita/push i etapu 6. Gotowe do niezależnego reaudytu, bez formalnego odbioru. Szczegóły: docs/Stage5AuditFixes20261213.md.

## Drugi pakiet poprawek po reaudycie etapu 5 — 2026-12-13

S5-REAUD-01 i S5-REAUD-02 poprawione implementacyjnie: historyczna preferencja po zmianie/usunięciu ID zachowuje treść i pochodzenie, nowe nieznane ID są odrzucane; walidacja DTO wymaga rzeczywistych typów enumów i pochodzenia form-options. Pełna regresja bez WPF: .NET 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 + 4/4 API/SQL, razem **5760/5760** (+97 względem 5663/5663), 0 błędów/pominięć. Nowe: 14 .NET, 73 React, 10 Playwright; 0 zmodyfikowanych istniejących i 0 usuniętych testów. Zgodny model EF, 23/23 migracje, build .NET/TypeScript i git diff --check poprawne. 249 testów WPF zachowano poza obowiązkowym zakresem; ich nierozwiązanych problemów nie uznano za naprawione. Bez migracji/backfill/danych roboczych, live KSeF/GUS, zmian algorytmów, commita/push. Bez niezależnego reaudytu w tej sesji i bez formalnego odbioru etapu 5; etap 6 nierozpoczęty. Raport: [docs/Stage5ReauditFixes20261213.md](docs/Stage5ReauditFixes20261213.md).

## Formalny odbiór etapu 5 — decyzja właściciela 2026-12-13

Właściciel formalnie zaakceptował i zamknął cały etap 5 (5A–5D), wszystkie poprawki audytowe i poprawki reaudytów, na podstawie pozytywnego Stage5FinalReaudit20261213.md oraz regresji 5760/5760. R01/R02/R06/R07/R08 zamknięte przez wycofanie zakresu interpretacyjnego; R03/R04/R05, S5-AUD-01–04 oraz S5-REAUD-01/02 zamknięte po potwierdzonych poprawkach. Końcowy reaudyt przyjęty. Wcześniejsze rekomendacje „do poprawek” i „nieodebrany” pozostają historią, zastąpioną tą decyzją; ich dowody i ograniczenia nie są usuwane.

Nowy formalny baseline: **5760/5760**, .NET bez WPF 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 oraz 4/4 rzeczywiste API/SQL. 0 błędów/pominięć. Poprzedni formalny 5739/5745 zawierał 249 WPF (243 zaliczone, 6 niezaliczonych); jego porównywalny zakres bez WPF to 5496/5496. Przyrost **+264**: .NET +109, React +124, Playwright +31, GUS 0. Wyłączenie WPF nie jest naprawą ani dodatkowym zaliczeniem; zachowano jego kod/testy i nierozwiązane problemy.

Stan wdrożony lokalnie: **23 zgodne zastosowane migracje**, opublikowany **central-technical-2026-12-13**, sequence 2, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**. Odbiór nie wykonuje nowych operacji bazy ani migracji. Użytkownik odpowiada za wybór VAT; brak interpretera prawa pozostaje ostateczną zasadą projektu. Zabezpieczenia techniczne FA(3), autoryzacja i algorytmy finansowe bez zmian.

4B-B pozostaje Deferred; OPT1-AUD-R01 oraz 4C-REAUD-R01 pozostają otwarte, nieblokujące, w dotychczasowych warunkach wznowienia. Zachowano późniejsze przypisanie kursów, rat, autosave/lease, rozbudowy formularza i wystawiania; bez rozszerzenia odbioru. Ograniczenia reaudytu (w tym brak trace/screenshot pierwszego timeoutu, celowany zakres i współdzielony fixture) pozostają opisane w Stage5FinalReaudit20261213.md.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z istniejącym planem; potem plan i wymagane decyzje przed implementacją. Etap 6 pozostaje nierozpoczęty. W tej sesji odbioru nie powtarza się regresji/audytu i nie wykonuje jego analizy. Szczegółowy rejestr odbioru: Stage5Acceptance20261213.md.