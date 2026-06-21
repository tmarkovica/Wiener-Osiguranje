namespace PartnerManagement.API.Application.Interfaces
{
    /// <summary>
    /// Database connection interface
    /// </summary>
    public interface IDatabase
    {
        System.Data.IDbConnection GetConnection();
    }
}
