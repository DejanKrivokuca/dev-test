using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Ignyte.MOTB.LoadTests.Data;

public static class TestUserSeeder
{
    // Fixed GUID for Customer role from EntityConstants.DefaultUserRoles
    private static readonly Guid CustomerRoleId = Guid.Parse("ca196eef-4795-f011-891e-047f1e001ea6");

    public static async Task SeedUsersAsync(LoadTestSettings settings, int count)
    {
        Console.WriteLine($"Seeding {count} test users...");

        var hasher = new PasswordHasher<object>(
            Options.Create(new PasswordHasherOptions { IterationCount = 250_000 }));

        // Hash once — all users get the same password
        var passwordHash = hasher.HashPassword(new object(), settings.Password);

        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync();

        var created = 0;
        var skipped = 0;

        for (var i = 1; i <= count; i++)
        {
            var username = settings.GetUsername(i);
            var email = settings.GetEmail(i);

            if (await UserExistsAsync(connection, username))
            {
                skipped++;
                continue;
            }

            var userId = Guid.NewGuid();
            await InsertUserAsync(connection, userId, username, email, passwordHash);
            await AssignRoleAsync(connection, userId, CustomerRoleId);
            created++;

            if (i % 100 == 0)
                Console.WriteLine($"  Progress: {i}/{count} ({created} created, {skipped} skipped)");
        }

        Console.WriteLine($"Done. Created: {created}, Skipped (already exist): {skipped}");
    }

    public static async Task CleanupUsersAsync(LoadTestSettings settings)
    {
        Console.WriteLine($"Cleaning up test users with prefix '{settings.UserPrefix}'...");

        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync();

        // Delete user-role assignments first (FK constraint)
        var deleteRoles = """
            DELETE ur FROM TIdentityUserRole ur
            INNER JOIN TIdentityUser u ON ur.UserId = u.Id
            WHERE u.Username LIKE @prefix + '%'
            """;

        await using (var cmd = new SqlCommand(deleteRoles, connection))
        {
            cmd.Parameters.AddWithValue("@prefix", settings.UserPrefix);
            var rolesDeleted = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine($"  Deleted {rolesDeleted} role assignments.");
        }

        var deleteUsers = "DELETE FROM TIdentityUser WHERE Username LIKE @prefix + '%'";

        await using (var cmd = new SqlCommand(deleteUsers, connection))
        {
            cmd.Parameters.AddWithValue("@prefix", settings.UserPrefix);
            var usersDeleted = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine($"  Deleted {usersDeleted} users.");
        }

        Console.WriteLine("Cleanup complete.");
    }

    private static async Task<bool> UserExistsAsync(SqlConnection connection, string username)
    {
        var sql = "SELECT COUNT(1) FROM TIdentityUser WHERE Username = @username";
        await using var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@username", username);
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }

    private static async Task InsertUserAsync(
        SqlConnection connection, Guid userId, string username, string email, string passwordHash)
    {
        var sql = """
            INSERT INTO TIdentityUser (
                Id, TStateProvinceKey, TCountryKey,
                Username, Email, EmailConfirmed, TermsAccepted,
                FirstName, LastName, PasswordHash, SecurityStamp,
                PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled,
                LockoutEnd, LockoutEnabled, AccessFailedCount,
                StreetAddress1, StreetAddress2, City, ZipPostalCode,
                FakeUser, DateJoined, DateCreated, Source
            ) VALUES (
                @id, '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000',
                @username, @email, 1, 1,
                'Load', 'Test', @passwordHash, @securityStamp,
                NULL, 0, 0,
                NULL, 0, 0,
                '', '', '', '',
                0, GETDATE(), GETDATE(), 'LoadTestSeeder'
            )
            """;

        await using var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
        cmd.Parameters.AddWithValue("@securityStamp", Guid.NewGuid().ToString());
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task AssignRoleAsync(SqlConnection connection, Guid userId, Guid roleId)
    {
        var sql = """
            INSERT INTO TIdentityUserRole (Id, UserId, RoleId, DateCreated)
            VALUES (NEWID(), @userId, @roleId, GETDATE())
            """;

        await using var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@roleId", roleId);
        await cmd.ExecuteNonQueryAsync();
    }
}
