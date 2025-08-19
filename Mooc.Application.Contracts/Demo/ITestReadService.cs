namespace Mooc.Application.Contracts.Demo;

public interface ITestReadService : IReadOnlyService<TestDto, TestDto, long, FilterPagedResultRequestDto>
{
}
