
# BeFit

BeFit to aplikacja internetowa do zapisywania treningów i kontrolowania postępów. Projekt powstał w ramach studiów na kierunku informatyka.

# Co potrafi aplikacja?

Rejestracja i logowanie użytkowników.

Tworzenie własnych treningów.

Dodawanie ćwiczeń do wybranych treningów.

Edytowanie i usuwanie treningów oraz ćwiczeń.

Przeglądanie katalogu dostępnych ćwiczeń.

Zarządzanie katalogiem ćwiczeń przez administratora.

Wyświetlanie statystyk z ostatnich 4 tygodni.

Obliczanie liczby wykonanych ćwiczeń i powtórzeń.

Sprawdzanie średniego i maksymalnego obciążenia.

Każdy użytkownik ma dostęp tylko do swoich treningów i statystyk.

# Wykorzystane technologie

C#

.NET 8

ASP.NET Core MVC

Entity Framework Core

ASP.NET Core Identity

SQLite

HTML, CSS i Bootstrap

# Jak uruchomić projekt?

Pobrać lub sklonować repozytorium z GitHuba.

Otworzyć plik BeFit.sln w Visual Studio.

Przy pierwszym uruchomieniu utworzyć bazę danych. W tym celu wejść w Narzędzia → Menedżer pakietów NuGet → Konsola Menedżera pakietów.

W polu projektu domyślnego wybrać BeFit, a następnie wpisać:

Update-Database

Uruchomić aplikację za pomocą F5.

Zarejestrować nowe konto i zalogować się.

# Konto administratora

Aby uzyskać uprawnienia administratora, należy zarejestrować konto z adresem e-mail:

befit.test@example.com

Hasło można ustawić samodzielnie podczas rejestracji.

Ważne: jeżeli konto zostało utworzone po uruchomieniu aplikacji, należy ją zatrzymać i uruchomić ponownie. Podczas startu aplikacja sprawdza wskazany adres e-mail i przypisuje mu rolę administratora. Następnie należy wylogować sie i zalogować się ponownie.

Administrator może dodawać, edytować i usuwać typy ćwiczeń.

# Kilka informacji

Po utworzeniu nowej bazy katalog ćwiczeń jest pusty. Administrator powinien najpierw dodać dostępne ćwiczenia, np. Bieganie, Pompki czy Przysiady. Dopiero wtedy zwykli użytkownicy mogą wybierać je podczas dodawania ćwiczeń do treningów.

Każdy użytkownik może założyć własne konto i tworzyć swoje treningi. Dane poszczególnych użytkowników są od siebie oddzielone.

Aplikacja była tworzona i testowana w Visual Studio. Podczas pracy nad projektem sprawdzane było między innymi logowanie, rejestracja, uprawnienia administratora, zapisywanie treningów oraz poprawność wyświetlanych statystyk.

# Autor

Karol Kosakowski – projekt studencki BeFit.
