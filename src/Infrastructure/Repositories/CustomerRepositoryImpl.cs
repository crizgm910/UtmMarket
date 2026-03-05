using System.Data;
using Microsoft.Data.SqlClient;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Data;

namespace UtmMarket.Infrastructure.Repositories;

/// <summary>
/// Native AOT compatible implementation of the Customer Repository.
/// Uses manual SqlDataReader mapping.
/// </summary>
public class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async Task<int> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            INSERT INTO Cliente (FullName, Email, IsActive)
            VALUES (@FullName, @Email, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return (int)(result ?? 0);
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ClienteID, FullName, Email, IsActive FROM Cliente WHERE Email = @Email";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return new Customer(
                reader.GetInt32(reader.GetOrdinal("ClienteID")),
                reader.GetString(reader.GetOrdinal("FullName")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetBoolean(reader.GetOrdinal("IsActive"))
            );
        }

        return null;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = new List<Customer>();
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT ClienteID, FullName, Email, IsActive FROM Cliente ORDER BY FullName";
        using var command = new SqlCommand(sql, connection);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            customers.Add(new Customer(
                reader.GetInt32(reader.GetOrdinal("ClienteID")),
                reader.GetString(reader.GetOrdinal("FullName")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetBoolean(reader.GetOrdinal("IsActive"))
            ));
        }

        return customers;
    }
}
