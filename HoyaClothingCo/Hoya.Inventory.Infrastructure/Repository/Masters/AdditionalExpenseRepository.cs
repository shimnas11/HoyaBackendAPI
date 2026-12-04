using Hoya.Inventory.Domain.Configurations;
using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Entities.Misc;
using Hoya.Inventory.Domain.Interfaces.Masters;
using Hoya.Inventory.Infrastructure.Mongo;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Hoya.Inventory.Infrastructure.Repository.Masters
{
    public class AdditionalExpenseRepository : IAdditionalExpenseRepository
    {
        private readonly IMongoCollection<AdditionalExpense> _additionalExpense;
        public AdditionalExpenseRepository(MongoDbContext context, IOptions<MongoDbSettings> settings)
        {
            _additionalExpense = context.Database
                .GetCollection<AdditionalExpense>("AdditionalExpenses");
        }
        public async Task AddAsync(AdditionalExpense catagory)
        {
            await _additionalExpense.InsertOneAsync(catagory);
        }

      

        public async Task<List<AdditionalExpense>> GetAllAsync()
        {
            return await _additionalExpense.Find(x => x.IsActive && !x.IsDeleted)
                .ToListAsync();
        }
    }

}
