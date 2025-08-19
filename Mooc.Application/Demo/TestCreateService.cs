namespace Mooc.Application.Demo;

public class TestCreateService : CreateService<Test, TestDto, CreateTestDto, long>, ITestCreateService, ITransientDependency
{
    public TestCreateService()
    {
    }
}
