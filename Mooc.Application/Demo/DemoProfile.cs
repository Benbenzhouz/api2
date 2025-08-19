namespace Mooc.Application.Demo
{
    /// <summary>
    /// automapper configs
    /// </summary>
    public class DemoProfile : Profile
    {
        public DemoProfile()
        {
            CreateMap<Test, TestDto>();
            CreateMap<CreateTestDto, Test>();
            CreateMap<UpdateTestDto, Test>();
        }
       
    }
}
