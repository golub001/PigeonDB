# PigeonDB

A small SQLite-like database written from scratch in C# (.NET 9), following cstack's
["Let's Build a Simple Database"](https://cstack.github.io/db_tutorial/).

It has a single table with a fixed schema: `id`, `username` (up to 32 bytes) and
`email` (up to 255 bytes).

## Commands

| Command | What it does |
| --- | --- |
| `insert <id> <username> <email>` | Adds a row. Ids are unique and not negative. |
| `select` | Prints all rows. |
| `select <id>` | Prints the row with that id. |
| `delete <id>` | Deletes the row with that id. |
| `.exit` | Saves everything to disk and quits. |

```
db > insert 1 ana ana@mail.com
Operation successful!
db > insert 2 marko marko@mail.com
Operation successful!
db > select 2
id:2 username:marko email:marko@mail.com
db > delete 1
Successfully deleted 1 row
db > select
id:2 username:marko email:marko@mail.com
db > .exit
```

## Running it

Requires the .NET 9 SDK.

```
dotnet run --project PigeonDB
dotnet test
```

Data is stored in `PigeonDB/Databases/pigeondb.bin`.

## How it works

- Every row takes exactly 291 bytes, so 14 rows fit in a 4096-byte page.
- The first page of the file holds the row count. Up to 100 pages of rows follow it.
- Pages are read from disk only when they are needed and kept in memory. Changes are
  written back on `.exit`, so closing the window without it loses them.

| File | Role |
| --- | --- |
| `Statement` | Parses and validates user input. |
| `Table` | Inserts, finds and deletes rows. |
| `Pager` | Reads and writes pages. |
| `Row` | Converts a row to bytes and back. |
| `LeafPage` | A B+ tree leaf that keeps its rows sorted by id (not used by `Table` yet). |

## Status

- [x] Insert, select, delete and saving to disk
- [x] B+ tree leaf page: sorted insert, binary search, delete, split
- [ ] Page directory, so `Table` can go straight to the right page
- [ ] `Table` running on top of the B+ tree
