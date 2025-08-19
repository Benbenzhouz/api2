namespace Mooc.Application.Demo
{
    public class TestReadService : ReadOnlyService<Test, TestDto, long, FilterPagedResultRequestDto>, ITestReadService, ITransientDependency
    {
        public TestReadService()
        {
        }
    }
}
