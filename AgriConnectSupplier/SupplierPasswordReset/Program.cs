using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

Console.Write("Enter Supplier ID: "); if (!int.TryParse(Console.ReadLine(), out int supplierId) || supplierId <= 0) { Console.WriteLine("Invalid Supplier ID."); return; }

Console.WriteLine("=================================");
Console.WriteLine("     SUPPLIER PASSWORD RESET");
Console.WriteLine("=================================");

// Read database connection string
string? connectionString =
    Environment.GetEnvironmentVariable(
        "SUPPLIER_DB_CONNECTION");

// Validate connection string
if (string.IsNullOrWhiteSpace(connectionString) ||
    connectionString.Equals(
        "SupplierConnection",
        StringComparison.OrdinalIgnoreCase) ||
    connectionString.Equals(
        "SupploerConnection",
        StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine(
        "ERROR: Valid database connection string not found.");
    Console.WriteLine(
        "Please configure SUPPLIER_DB_CONNECTION.");
    return;
}

// Enter new password
Console.Write("Enter new test password: ");
string password = ReadPassword();

if (password.Length < 8)
{
    Console.WriteLine(
        "ERROR: Password must contain at least 8 characters.");
    return;
}

// Confirm password
Console.Write("Confirm new test password: ");
string confirmPassword = ReadPassword();

if (password != confirmPassword)
{
    Console.WriteLine(
        "ERROR: Passwords do not match.");
    return;
}

try
{
    // Generate ASP.NET Core Identity password hash
    var passwordHasher = new PasswordHasher<object>();

    string passwordHash = passwordHasher.HashPassword(
        new object(),
        password
    );

    // Connect to SQL Server
    await using var connection =
        new SqlConnection(connectionString);

    await connection.OpenAsync();

    // Update only supplier ID 4
    const string sql = @"
        UPDATE Suppliers
        SET PasswordHash = @PasswordHash
        WHERE SupplierId = @SupplierId";

    await using var command =
        new SqlCommand(sql, connection);

    command.Parameters.AddWithValue(
        "@PasswordHash", passwordHash);

    command.Parameters.AddWithValue(
        "@SupplierId", supplierId);

    int rowsAffected =
        await command.ExecuteNonQueryAsync();

    if (rowsAffected == 1)
    {
        Console.WriteLine();
        Console.WriteLine(
            "SUCCESS: Test supplier password reset successfully.");
    }
    else
    {
        Console.WriteLine(
            "ERROR: Selected supplier was not found.");
    }
}
catch (SqlException)
{
    Console.WriteLine(
        "ERROR: SQL Server connection or update failed.");
    Console.WriteLine(
        "Check database connection and table details.");
}
catch (ArgumentException)
{
    Console.WriteLine(
        "ERROR: Invalid SQL Server connection string.");
}

// Read password without displaying characters
static string ReadPassword()
{
    var characters = new List<char>();

    while (true)
    {
        ConsoleKeyInfo key =
            Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (characters.Count > 0)
            {
                characters.RemoveAt(
                    characters.Count - 1);
            }

            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            characters.Add(key.KeyChar);
        }
    }

    return new string(characters.ToArray());
}
