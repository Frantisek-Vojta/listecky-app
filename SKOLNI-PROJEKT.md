# Lístečky pro Windows

Tento projekt je upravený fork existující aplikace [Pinny Notes](https://github.com/63BeetleSmurf/PinnyNotes), nikoli aplikace vytvořená na zelené louce. Původní historie je zachována. Úprava z 8. 12. 2026 překládá hlavní nabídku a tlačítka lístečku do češtiny; ostatní části aplikace zůstávají převážně anglické. Projekt je nezávislý na původním autorovi a řídí se licencí GPL-2.0 v souboru `LICENSE.txt`.

## Sestavení a spuštění

Na Windows nainstalujte [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). V kořeni tohoto repozitáře spusťte:

```powershell
dotnet run --project .\PinnyNotes.WpfUi\PinnyNotes.WpfUi.csproj -c Release
```

Pro sestavení samostatné složky aplikace:

```powershell
dotnet publish .\PinnyNotes.WpfUi\PinnyNotes.WpfUi.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

Ve složce `publish` spusťte `Pinny Notes.exe`. Obnovení balíčků při sestavení vyžaduje internet. Projekt používá mimo jiné knihovny H.NotifyIcon.Wpf a Microsoft.Data.Sqlite / SQLitePCLRaw.

## Ovládání

- Tlačítkem `+` vytvořte lísteček a text zapisujte přímo do něj.
- Ikonou připínáčku zapněte nebo vypněte zobrazení nad ostatními okny.
- Pravým tlačítkem na horní lištu otevřete nabídku barvy, uložení a správy lístečků. Lísteček lze přes horní lištu přesouvat a za okraje měnit jeho velikost.
- Text se automaticky ukládá. Po zavření okna jsou lístečky dostupné přes správu nebo ikonu aplikace v oznamovací oblasti.
- V běžném režimu jsou data v `%APPDATA%\Pinny Notes\pinny_notes.sqlite`; v přenosném režimu a při sestavení Debug jsou vedle aplikace.

## Video k odevzdání

Nahrajte vlastní ukázku: vytvoření dvou lístečků, úpravu textu a barvy, připnutí nad jiné okno a opětovné otevření uloženého lístečku. Video nahrajte na YouTube jako neveřejné a jeho odkaz přiložte k odevzdání. Odkaz zde není, protože video je nutné samostatně natočit a nahrát.