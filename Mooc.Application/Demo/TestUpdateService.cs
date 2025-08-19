namespace Mooc.Application.Demo;

public class TestUpdateService : UpdateService<Test, TestDto, long, UpdateTestDto>, ITestUpdateService, ITransientDependency
{
    public TestUpdateService()
    {
    }
}

