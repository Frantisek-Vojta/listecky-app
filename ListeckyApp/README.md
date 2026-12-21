# Lístky

Jednoduchá desktopová aplikace ve WPF pro barevné poznámkové lístky.

## Spuštění

Aplikace vyžaduje Windows a .NET 10 SDK. Po naklonování repozitáře otevři PowerShell v jeho kořenové složce a spusť:

```powershell
cd .\ListeckyApp
dotnet run
```

Nebo otevři `ListeckyApp.csproj` ve Visual Studiu a stiskni **F5**.

Poznámky se ukládají do `%LOCALAPPDATA%\ListeckyApp\notes.json`.

## Funkce

- přidávání, úprava a mazání lístků
- šest barev; barvu změníš kliknutím na barevnou tečku
- automatické ukládání poznámek
