using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;


namespace SampleAppV2;

public class DatabaseService
{
    private static DatabaseService _instance;
    public static DatabaseService Instance => _instance ??= new DatabaseService();

    private SQLiteAsyncConnection _db;

    private DatabaseService()
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "socialposts.db3");

        _db = new SQLiteAsyncConnection(dbPath);
    }

    // Makes sure the table exists before any operation
    private async Task InitAsync()
    {
        await _db.CreateTableAsync<SocialFeed>();
    }

    // Save a post to the database
    public async Task InsertPostAsync(SocialFeed post)
    {
        await InitAsync();
        await _db.InsertAsync(post);
    }

    // Get all posts, newest first
    public async Task<List<SocialFeed>> GetAllPostsAsync()
    {
        await InitAsync();
        return await _db.Table<SocialFeed>()
                        .OrderByDescending(p => p.Id)
                        .ToListAsync();
    }
}
