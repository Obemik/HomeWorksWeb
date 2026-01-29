using System.ComponentModel.DataAnnotations;

public class PlayerRegistration
{
    [Required(ErrorMessage = "Логін є обов'язковим")]
    [Display(Prompt = "Login")]
    public string Login { get; set; }

    [Required(ErrorMessage = "Дата народження є обов'язковою")]
    [DataType(DataType.Date)]
    [Display(Prompt = "yyyy-MM-dd")]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Пароль є обов'язковим")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
        ErrorMessage = "Пароль повинен містити великі і малі англійські літери та цифри")]
    [Display(Prompt = "Password")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Підтвердження паролю є обов'язковим")]
    [Compare("Password", ErrorMessage = "Підтвердження паролю не співпадає з паролем")]
    [Display(Prompt = "Confirm Password")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Повторне підтвердження паролю є обов'язковим")]
    [Compare("ConfirmPassword", ErrorMessage = "Повторне підтвердження паролю не співпадає з підтвердженням паролю")]
    [Display(Prompt = "Re-confirm Password")]
    public string ReconfirmPassword { get; set; }

    [Required(ErrorMessage = "Номер телефону є обов'язковим")]
    [Phone(ErrorMessage = "Невірний формат номеру телефону")]
    [Display(Prompt = "+380991234567")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Посилання на профіль є обов'язковим")]
    [Url(ErrorMessage = "Невірний формат URL")]
    [Display(Prompt = "https://example.com/profile")]
    public string ProfileUrl { get; set; }
}