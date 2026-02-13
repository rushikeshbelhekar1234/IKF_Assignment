using Dapper;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ---------------------------------------------------------
// THE API ENDPOINT
// ---------------------------------------------------------
app.MapGet("/api/search", async (
    string? q,
    string? category,
    DateTime? fromDate,
    DateTime? toDate,
    string? sort,
    int page = 1,
    int pageSize = 20
    ) =>
{
    if (page < 1) page = 1;
    if (pageSize < 1 || pageSize > 100) pageSize = 20;

    var sortMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "name", "Name" },
        { "date", "CreatedAt" },
        { "category", "Category" }
    };
    string orderBy = sort != null && sortMap.ContainsKey(sort) ? sortMap[sort] : "Id";

    var sql = "SELECT Id, Name, Description, Category, CreatedAt FROM Items WHERE 1=1";
    var countSql = "SELECT COUNT(*) FROM Items WHERE 1=1";
    var dbParams = new DynamicParameters();

    if (!string.IsNullOrWhiteSpace(q))
    {
        sql += " AND Name LIKE @Name";
        countSql += " AND Name LIKE @Name";
        dbParams.Add("Name", $"{q}%");
    }

    if (!string.IsNullOrWhiteSpace(category))
    {
        sql += " AND Category = @Category";
        countSql += " AND Category = @Category";
        dbParams.Add("Category", category);
    }

    if (fromDate.HasValue)
    {
        sql += " AND CreatedAt >= @From";
        countSql += " AND CreatedAt >= @From";
        dbParams.Add("From", fromDate);
    }

    if (toDate.HasValue)
    {
        sql += " AND CreatedAt <= @To";
        countSql += " AND CreatedAt <= @To";
        dbParams.Add("To", toDate);
    }

    sql += $" ORDER BY {orderBy} OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
    dbParams.Add("Offset", (page - 1) * pageSize);
    dbParams.Add("PageSize", pageSize);

    string connString = "Server=localhost\\MSSQLSERVER01;Database=IKF_Assignment_DB;Trusted_Connection=True;TrustServerCertificate=True;";

    using (var db = new SqlConnection(connString))
    {
        var total = await db.ExecuteScalarAsync<int>(countSql, dbParams);
        var data = await db.QueryAsync<Item>(sql, dbParams);

        return Results.Ok(new
        {
            TotalCount = total,
            Page = page,
            PageSize = pageSize,
            Data = data
        });
    }
})
.WithName("SearchItems")
.WithOpenApi();

app.Run();

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public DateTime CreatedAt { get; set; }
}