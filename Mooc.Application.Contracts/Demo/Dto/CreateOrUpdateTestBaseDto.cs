namespace Mooc.Application.Contracts.Demo.Dto;

public class CreateOrUpdateTestBaseDto : BaseEntityDto
{
    [Required]
    public virtual string Title { get; set; }
    public int Count { get; set; }

}
