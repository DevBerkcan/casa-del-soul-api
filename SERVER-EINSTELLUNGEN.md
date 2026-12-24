# Server-Einstellungen: casa-del-soul-api

Zugangsdaten stehen nicht im Repository. Der Server bekommt sie zur Laufzeit, entweder als
**Umgebungsvariable** oder über eine Datei **`appsettings.Production.json`** im Programmordner auf dem Server
(neben der DLL). Umgebungsvariablen haben Vorrang. Als Vorlage dient `appsettings.example.json`.

| Einstellung | Umgebungsvariable | Pflicht | Bedeutung |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | ja | Datenbank-Verbindung |

- **Pflicht = ja:** Fehlt der Wert, startet die Anwendung nicht. Der Grund steht im Log, ohne den Wert selbst.
- **Pflicht = nein:** Die Anwendung startet und meldet die fehlende Einstellung als Fehler im Log.
- Der Platzhalter `BITTE_SETZEN` zählt als nicht gesetzt.
- In `Development` wird nicht geprüft.

## Reihenfolge

1. Datenbank-Passwort neu vergeben.
2. **Vor dem Veröffentlichen** die Verbindung auf dem Server eintragen. Die neue `appsettings.json` enthält keine
   Zugangsdaten mehr und überschreibt die alte. Ohne die neue Einstellung startet die Anwendung nicht.
3. Neue Version veröffentlichen, dann `/api/services` prüfen.

## Hinweise

- `Email:BrevoApiKey` und die `Cloudinary`-Werte sind leer und werden vom Code bisher nicht benutzt.
- `bin/`, `obj/` und `publish/` gehören nicht mehr zum Repository. `dotnet publish -c Release` erzeugt sie neu.
- Alte `publish`-Ordner auf dem Rechner und auf dem Server können frühere Zugangsdaten enthalten. Bitte löschen.
- Lokal wird LocalDB genutzt, keine entfernte Datenbank.
- Vergib alle Zugangsdaten neu und übernimm keine früher verwendeten Werte.
- Trag echte Werte nie in eine Datei ein, die Git verfolgt. `appsettings.Production.json` ist in `.gitignore` eingetragen.
