
# BeFit

BeFit to aplikacja internetowa do zapisywania treningów i kontrolowania postępów. Projekt powstał w ramach studiów na kierunku informatyka.

## Co potrafi aplikacja?

- Rejestracja i logowanie użytkowników.
- Tworzenie własnych treningów.
- Dodawanie ćwiczeń do wybranych treningów.
- Edytowanie i usuwanie treningów oraz ćwiczeń.
- Przeglądanie katalogu dostępnych ćwiczeń.
- Zarządzanie katalogiem ćwiczeń przez administratora.
- Wyświetlanie statystyk z ostatnich 4 tygodni.
- Obliczanie liczby wykonanych ćwiczeń i powtórzeń.
- Sprawdzanie średniego i maksymalnego obciążenia.
- Każdy użytkownik ma dostęp tylko do swoich treningów i statystyk.

## Wykorzystane technologie

- C#
- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- ASP.NET Core Identity
- SQLite
- HTML, CSS i Bootstrap

## Kilka informacji

Aplikacja była tworzona i testowana w Visual Studio.

Podczas pracy nad projektem sprawdzałem między innymi logowanie, rejestrację, działanie administratora, zapisywanie treningów oraz poprawność wyświetlanych statystyk.

Aby wejść na konto admina, trzeba zarejestrować nowe konto z emailem: befit.test@example.com, hasło dowolne.

Jeśli pojawią się błędy przy pierwszym uruchomieniu, najprawdopodobniej należy zaktualizować Menadżer pakietów NuGet:
W Visual Studio wejść w Narzędzia -> Menadżer pakietów NuGet -> Konsola menadżera pakietów i w terminalu wpisać "Update-Database"

## Autor

Karol Kosakowski
Projekt studencki – BeFit.
