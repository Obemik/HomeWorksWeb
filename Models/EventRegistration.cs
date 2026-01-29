using System.ComponentModel.DataAnnotations;

public class EventRegistration
{
    [Required(ErrorMessage = "Повне ім'я є обов'язковим")]
    [RegularExpression(@"^[^\d]+$", ErrorMessage = "Ім'я не повинно містити цифр")]
    [Display(Name = "Повне ім'я")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email є обов'язковим")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Номер телефону є обов'язковим")]
    [Phone(ErrorMessage = "Невірний формат телефону")]
    [Display(Name = "Номер телефону")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Вік є обов'язковим")]
    [Range(0, 150, ErrorMessage = "Вік має бути від 0 до 150")]
    [Display(Name = "Вік")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Кількість квитків є обов'язковою")]
    [Range(0, int.MaxValue, ErrorMessage = "Кількість квитків має бути більше або дорівнювати 0")]
    [Display(Name = "Кількість квитків")]
    public int TicketCount { get; set; }

    [Required(ErrorMessage = "Тип квитка є обов'язковим")]
    [Display(Name = "Тип квитка")]
    public TicketType TicketType { get; set; }

    [Required(ErrorMessage = "Формат участі є обов'язковим")]
    [Display(Name = "Формат участі")]
    public ParticipationFormat ParticipationFormat { get; set; }

    [Display(Name = "Обід включено")]
    public bool LunchIncluded { get; set; }

    [Display(Name = "Потрібен сертифікат")]
    public bool CertificateRequired { get; set; }

    [Display(Name = "Коментар")]
    public string Comment { get; set; }
}

public enum TicketType
{
    Standard,
    VIP,
    Student
}

public enum ParticipationFormat
{
    Online,
    Offline
}