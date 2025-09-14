# SocialnaPoistovnaProjekt
Pre spustenie projektu je potrebné mať nainštalované .NET 8 SDK.
Naklonovate repozitár a spustit v IDE (napr. Visual Studio alebo Visual Studio Code).
Databaza je typu InMemory, takže nie je potrebné žiadne ďalšie nastavenie.

Pre zjednodusenie UI aj funkcna cast sa nachadzaju v Home.razor subore.
Metody volaju prislusne API a nasledne data sa deserializuju z JSON a posielaju do UI.
Metody pouzivaju EntityFrameworkCore na ukladanie a nacitavanie dat z InMemory databazy.