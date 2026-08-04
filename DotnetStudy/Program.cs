using System.ComponentModel.DataAnnotations;
using System.IO.Abstractions.TestingHelpers;
using kDg.FileBaseContext.Extensions;
using kDg.FileBaseContext.Serializers;
using Microsoft.EntityFrameworkCore;

using var db = new CsvDbContext("csv_local_db");
// using var db = new JsonDbContext("json_local_db");

foreach(var user in db.Users)
{
    Console.WriteLine($"ID: {user.Id}, Name: {user.Name}");
}

var newId = (db.Users.Max(x => (int?)x.Id) ?? 0) + 1;
db.Users.Add(new User
{
    Id = newId,
    Name = $"東京 太郎{newId}"
});
db.SaveChanges();

foreach(var user in db.Users)
{
    Console.WriteLine($"ID: {user.Id}, Name: {user.Name}");
}

// ##################################################################################
class CsvDbContext : DbContext
{
    private readonly MockFileSystem? _fileSystem;
    public string DatabaseName { get; init; }

    public CsvDbContext(string databaseName, MockFileSystem? fileSystem = null)
    {
        _fileSystem = fileSystem;
        DatabaseName = databaseName;
    }

    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseFileBaseContextDatabase(DatabaseName, null, services =>
        {
            if (_fileSystem != null)
            {
                services.AddMockFileSystem(_fileSystem);
            }
            services.AddCsvRowDataSerializer();
        });
    }
}

class JsonDbContext : DbContext
{
    private readonly MockFileSystem? _fileSystem;
    public string DatabaseName { get; init; }

    public JsonDbContext(string databaseName, MockFileSystem? fileSystem = null)
    {
        _fileSystem = fileSystem;
        DatabaseName = databaseName;
    }

    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseFileBaseContextDatabase(DatabaseName, null, services =>
        {
            if (_fileSystem != null)
            {
                services.AddMockFileSystem(_fileSystem);
            }
            
            services.ConfigureJsonSerializerOptions(_ =>
            {
                // jsonOptions.Converters.Add(new GeoJsonConverterFactory());
            });
        });
    }
}

class User
{
    [Key]
    public int Id { get; set; }

    public string? Name { get; set; }
}