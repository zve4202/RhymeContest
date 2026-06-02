// Add profile data for application users by adding properties to the ApplicationUser class
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RhymeContest.Data;

public class ApplicationUser : IdentityUser
{
    [Display(
        Name = "ID пользователя старой системы",
        Description = "Используется только для импорта данных из старой базы конкурсов.")]
    public int? LegacyPersonId { get; set; }

    [Display(
        Name = "ID на внешнем сайте",
        Description = "Идентификатор пользователя на внешней площадке (например Одноклассники).")]
    public string? ExternalSiteId { get; set; }

    [Display(
        Name = "Отображаемое имя",
        Description = "Имя пользователя, отображаемое в конкурсах, комментариях и результатах.")]
    public string? DisplayName { get; set; }

    [Display(
        Name = "Псевдоним",
        Description = "Литературный псевдоним автора.")]
    public string? NickName { get; set; }

    [Display(
        Name = "Получать уведомления",
        Description = "Разрешает отправку уведомлений о конкурсах, голосованиях и результатах.")]
    public bool NotificationsEnabled { get; set; }

    [Display(
        Name = "Активный пользователь",
        Description = "Признак активности пользователя в старой системе.")]
    public bool IsLegacyActive { get; set; }

    [Display(
        Name = "Ведущий конкурсов",
        Description = "Пользователь имеет право создавать конкурсы, публиковать работы, открывать голосование и подводить итоги.")]
    public bool IsContestModerator { get; set; }
}

