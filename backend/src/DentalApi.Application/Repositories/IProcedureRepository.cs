using DentalApi.Domain.Entities;
using DentalApi.Application.Repositories;

namespace DentalApi.Application.Repositories;

public interface IProcedureRepository : IRepository<Procedure>
{
    Task<IEnumerable<Procedure>> GetActiveAsync();
    Task<IEnumerable<Procedure>> GetByCategoryAsync(string category);
    Task<IEnumerable<Procedure>> SearchAsync(string term);
    Task<Procedure?> GetByCodeAsync(string code);
    Task<IEnumerable<string>> GetCategoriesAsync();
    Task<Dictionary<string, int>> GetProcedureCountByCategoryAsync();
    Task<decimal> GetAveragePriceAsync();
}