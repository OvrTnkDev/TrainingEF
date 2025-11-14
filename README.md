# Training - Entity Framework Core

Questo progetto nasce come esercizio pratico per imparare ad utilizzare **Entity Framework Core** con C# e MySQL (o SQLite) su Linux.

## Obiettivi del progetto

- Comprendere il funzionamento dell'**ORM**: mappare le tabelle del database come oggetti C#.
- Eseguire operazioni CRUD (Create, Read, Update, Delete) su una tabella `Contatti`.
- Fare query avanzate con **LINQ**.
- Approfondire concetti di OOP, DbContext e gestione della connessione al database.

## Struttura del progetto

- `Training/Utils` → contiene `AppDbContext` e la classe `Contact`.
- `Program.cs` → console app per testare le operazioni CRUD.
- `README.md` → documentazione e spiegazioni.
- `.gitignore` → per escludere cartelle e file non necessari dal repository.

## Come usare il progetto

1. Clonare il repository.
2. Modificare la stringa di connessione nel `DbContext` (`AppDbContext.cs`) secondo il database locale.
3. Lanciare il progetto con:

```bash
dotnet run
