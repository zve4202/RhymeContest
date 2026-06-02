using System.ComponentModel.DataAnnotations;

namespace RhymeContest.Data.Entities;

public class ContestTopicType
{
    public int Id { get; set; }

    [Display(
        Name = "Название типа темы",
        Description = "Например: ТЕМА, СТРОКА, КАРТИНКА, ВОЛЬНИЦА, АКРОСТИХ")]
    public string Name { get; set; } = "";

    [Display(
        Name = "Описание",
        Description = "Краткое описание правил для этого типа темы.")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }
}