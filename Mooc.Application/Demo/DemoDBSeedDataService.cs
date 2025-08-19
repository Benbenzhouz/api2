using Mooc.Application.Contracts;
using Mooc.Core.Attributes;

namespace Mooc.Application.Demo
{

    [DBSeedDataOrder(Order = 1)]
    public class DemoDBSeedDataService : IDBSeedDataService, ITransientDependency
    {

        private readonly MoocDBContext _dbContext;
        public DemoDBSeedDataService(MoocDBContext dbContext)
        {
            this._dbContext = dbContext;
        }

        private List<Test> tests = new List<Test>()
        {
            new Test() { Id = 1, Title = "test01", Count = 1 },
            new Test() { Id = 2, Title = "test01", Count = 1 },
        };

        public async Task<bool> InitAsync()
        {


            if (!this._dbContext.Tests.Any())
            {
                await this._dbContext.Tests.AddRangeAsync(tests);
                await this._dbContext.SaveChangesAsync();
            }

            return true;
        }
    }
}

