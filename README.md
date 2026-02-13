# Search API Solution

## Setup
1. Run the `DatabaseScript.sql` to create the DB.
2. Run the `DataSeeder` console app to generate 500k rows.
3. Run the `SearchApi` project to start the server.

## Architecture
* **Tech:** .NET 8, Dapper, SQL Server.
* **Performance:** Used `SqlBulkCopy` for fast seeding. Used Non-Clustered indexes on `Name` and `Category+CreatedAt` for fast searching.
* **Pagination:** Used `OFFSET-FETCH` for efficient paging.
* 