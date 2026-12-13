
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
Etap 5 (5A–5D) formalnie zaakceptowany i zamknięty przez właściciela 2026-12-13, wraz ze wszystkimi poprawkami i reaudytami. Formalny baseline **5760/5760** bez WPF: .NET 4539, GUS offline 13, React 908, Playwright 296 + 4 API/SQL; 0 błędów i pominięć. 23 zastosowane migracje; katalog central-technical-2026-12-13, sequence 2, 14 VAT / 7 podstaw / 307 walut. Interpretacja prawa podatkowego ostatecznie wycofana; WPF definitywnie poza rozwojem i obowiązkową regresją, kod/testy zachowane, problemy nienaprawione. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące w dotychczasowym zakresie. Następny punkt wznowienia: osobno zlecona analiza etapu 6 „Kartoteka produktów i usług”, następnie plan/decyzje przed implementacją; ani analizy, ani implementacji etapu 6 nie rozpoczęto.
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