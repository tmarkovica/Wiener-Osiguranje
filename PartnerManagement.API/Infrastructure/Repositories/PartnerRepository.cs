using Dapper;
using PartnerManagement.API.Application.Interfaces;
using PartnerManagement.API.Domain.Entities;

namespace PartnerManagement.API.Infrastructure.Repositories
{
    /// <summary>
    /// SQL-based repository implementation for Partner aggregate
    /// </summary>
    public class PartnerRepository : IPartnerRepository
    {
        private readonly IDatabase _database;

        public PartnerRepository(IDatabase database)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public async Task<Partner?> GetByIdAsync(int id)
        {
            using var connection = _database.GetConnection();
            var partner = await connection.QueryFirstOrDefaultAsync<Partner>(
                @"SELECT p.Id, p.FirstName, p.LastName, p.Address, p.PartnerNumber,
                         p.CroatianPIN, p.PartnerTypeId AS PartnerType, p.CreatedAtUtc,
                         p.CreatedByUser, p.IsForeign, p.ExternalCode, p.Gender
                  FROM Partners p
                  WHERE p.Id = @Id",
                new { Id = id });

            return partner;
        }

        public async Task<IEnumerable<Partner>> GetAllAsync()
        {
            using var connection = _database.GetConnection();
            var partners = await connection.QueryAsync<Partner>(
                @"SELECT p.Id, p.FirstName, p.LastName, p.Address, p.PartnerNumber,
                         p.CroatianPIN, p.PartnerTypeId AS PartnerType, p.CreatedAtUtc,
                         p.CreatedByUser, p.IsForeign, p.ExternalCode, p.Gender
                  FROM [dbo].Partners p
                  ORDER BY p.CreatedAtUtc DESC");

            return partners;
        }

        public async Task<Partner?> GetByExternalCodeAsync(string externalCode)
        {
            using var connection = _database.GetConnection();
            var partner = await connection.QueryFirstOrDefaultAsync<Partner>(
                @"SELECT Id, FirstName, LastName, Address, PartnerNumber, CroatianPIN,
                         PartnerTypeId AS PartnerType, CreatedAtUtc, CreatedByUser,
                         IsForeign, ExternalCode, Gender
                  FROM Partners WHERE ExternalCode = @ExternalCode",
                new { ExternalCode = externalCode });

            return partner;
        }

        public async Task<Partner?> GetByPartnerNumberAsync(string partnerNumber)
        {
            using var connection = _database.GetConnection();
            var partner = await connection.QueryFirstOrDefaultAsync<Partner>(
                @"SELECT Id, FirstName, LastName, Address, PartnerNumber, CroatianPIN,
                         PartnerTypeId AS PartnerType, CreatedAtUtc, CreatedByUser,
                         IsForeign, ExternalCode, Gender
                  FROM Partners WHERE PartnerNumber = @PartnerNumber",
                new { PartnerNumber = partnerNumber });

            return partner;
        }

        public async Task AddAsync(Partner partner)
        {
            using var connection = _database.GetConnection();
            
            var query = @"INSERT INTO Partners 
                (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId, 
                 CreatedAtUtc, CreatedByUser, IsForeign, ExternalCode, Gender)
                VALUES 
                (@FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN, @PartnerTypeId,
                 @CreatedAtUtc, @CreatedByUser, @IsForeign, @ExternalCode, @Gender);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var id = await connection.QuerySingleAsync<int>(query, new
            {
                partner.FirstName,
                partner.LastName,
                partner.Address,
                partner.PartnerNumber,
                partner.CroatianPIN,
                PartnerTypeId = (int)partner.PartnerType,
                partner.CreatedAtUtc,
                partner.CreatedByUser,
                partner.IsForeign,
                partner.ExternalCode,
                partner.Gender
            });
        }

        public async Task UpdateAsync(Partner partner)
        {
            using var connection = _database.GetConnection();
            await connection.ExecuteAsync(
                @"UPDATE Partners SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Address = @Address,
                    PartnerNumber = @PartnerNumber,
                    CroatianPIN = @CroatianPIN,
                    PartnerTypeId = @PartnerTypeId,
                    IsForeign = @IsForeign,
                    ExternalCode = @ExternalCode,
                    Gender = @Gender
                  WHERE Id = @Id",
                new
                {
                    partner.Id,
                    partner.FirstName,
                    partner.LastName,
                    partner.Address,
                    partner.PartnerNumber,
                    partner.CroatianPIN,
                    PartnerTypeId = (int)partner.PartnerType,
                    partner.IsForeign,
                    partner.ExternalCode,
                    partner.Gender
                });
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = _database.GetConnection();
            await connection.ExecuteAsync("DELETE FROM Partners WHERE Id = @Id", new { Id = id });
        }
    }
}
