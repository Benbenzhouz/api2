
namespace Mooc.Application.Demo
{
    public class TestReadService : ReadOnlyService<Test, TestDto, long, FilterPagedResultRequestDto>, ITestReadService, ITransientDependency
    {
        public TestReadService()
        {
        }

        protected override IQueryable<Test> CreateFilteredQuery(FilterPagedResultRequestDto input)
        {
            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                return base.GetQueryable().Where(x => x.Title.Contains(input.Filter));
            }
            return base.CreateFilteredQuery(input);
        }
    }
}
