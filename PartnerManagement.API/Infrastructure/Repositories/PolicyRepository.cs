using Dapper;
using PartnerManagement.API.Application.Interfaces;
using PartnerManagement.API.Domain.Entities;

namespace PartnerManagement.API.Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly IDatabase _database;

        public PolicyRepository(IDatabase database)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public async Task<IEnumerable<Policy>> GetByPartnerIdAsync(int partnerId)
        {
            using var connection = _database.GetConnection();
            return await connection.QueryAsync<Policy>(
                @"SELECT Id, PartnerId, PolicyNumber, Amount, CreatedAtUtc
                  FROM Policies
                  WHERE PartnerId = @PartnerId
                  ORDER BY CreatedAtUtc DESC",
                new { PartnerId = partnerId });
        }

        public async Task<Dictionary<int, (int Count, decimal TotalAmount)>> GetPolicySummaryAsync()
        {
            using var connection = _database.GetConnection();
            var rows = await connection.QueryAsync(
                @"SELECT PartnerId, COUNT(*) AS Count, ISNULL(SUM(Amount), 0) AS TotalAmount
                  FROM Policies
                  GROUP BY PartnerId");

            return rows.ToDictionary(
                r => (int)r.PartnerId,
                r => ((int)r.Count, (decimal)r.TotalAmount));
        }

        public async Task AddAsync(Policy policy)
        {
            using var connection = _database.GetConnection();
            var id = await connection.QuerySingleAsync<int>(
                @"INSERT INTO Policies (PartnerId, PolicyNumber, Amount, CreatedAtUtc)
                  VALUES (@PartnerId, @PolicyNumber, @Amount, @CreatedAtUtc);
                  SELECT CAST(SCOPE_IDENTITY() as int);",
                new
                {
                    policy.PartnerId,
                    policy.PolicyNumber,
                    policy.Amount,
                    policy.CreatedAtUtc
                });
            policy.Id = id;
        }
    }
}
