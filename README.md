# Maui Game Collection

Aplikacja do zarządzania kolekcją gier komputerowych wykonana w .NET MAUI 9.0 dla grupy 1 (Windows + Android).

## Wymagania

- Visual Studio 2022 z obciążeniem **.NET Multi-platform App UI development**
- .NET 9 SDK oraz workloady MAUI dla Androida i Windows
- Android Emulator (do testów Android)

## Uruchomienie

1. Otwórz `GameCollection.sln` w Visual Studio.
2. Poczekaj na przywrócenie pakietów NuGet.
3. Wybierz `Windows Machine` albo emulator Androida jako cel uruchomienia.
4. Uruchom projekt.

Baza `games.db3` jest automatycznie tworzona w katalogu danych aplikacji przy pierwszym uruchomieniu.

## Funkcje

- dodawanie i edycja gier,
- usuwanie z potwierdzeniem,
- czyszczenie formularza,
- wyszukiwanie po fragmencie tytułu,
- walidacja pól,
- trwały zapis w SQLite.

## Dane testowe

Wprowadź przez formularz: Wiedźmin 3, Minecraft, The Sims 4, Civilization VI i Tomb Raider zgodnie z treścią zadania.

## Dokumentacja

Folder `screenshots` zawiera listę wymaganych zrzutów. Zrzuty wykonaj samodzielnie podczas testowania działającej aplikacji i zapisz pod dokładnymi nazwami z instrukcji.

## Ważne

Projekt jest przygotowany dla .NET 9.0. Nie zmieniaj docelowych frameworków na .NET 10.0.
