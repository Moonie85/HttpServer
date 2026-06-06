using System.Text.RegularExpressions;

namespace HttpServer;

public static class UserValidator
{
    // Метод для валидации имени
    public static bool IsValidName(string? name, out string errorMessage)
    {
        errorMessage = string.Empty;

        // Проверка на null или пустоту
        if (string.IsNullOrWhiteSpace(name))
        {
            errorMessage = "Имя не может быть пустым";
            return false;
        }

        // Проверка длины (от 2 до 50 символов)
        if (name.Length < 2)
        {
            errorMessage = "Имя должно содержать минимум 2 символа";
            return false;
        }

        if (name.Length > 50)
        {
            errorMessage = "Имя не может быть длиннее 50 символов";
            return false;
        }

        // Проверка на допустимые символы (только буквы, пробел и дефис)
        if (!Regex.IsMatch(name, @"^[а-яА-Яa-zA-Z\s\-]+$"))
        {
            errorMessage = "Имя может содержать только буквы, пробелы и дефисы";
            return false;
        }

        return true;
    }

    // Метод для валидации пользователя при создании
    public static List<string> ValidateCreateUser(CreateUserDto user)
    {
        var errors = new List<string>();

        if (!IsValidName(user.FirstName, out string firstNameError))
        {
            errors.Add($"FirstName: {firstNameError}");
        }

        if (!IsValidName(user.LastName, out string lastNameError))
        {
            errors.Add($"LastName: {lastNameError}");
        }

        return errors;
    }

    // Метод для валидации пользователя при обновлении
    public static List<string> ValidateUpdateUser(UpdateUserDto user)
    {
        var errors = new List<string>();

        if (!IsValidName(user.FirstName, out string firstNameError))
        {
            errors.Add($"FirstName: {firstNameError}");
        }

        if (!IsValidName(user.LastName, out string lastNameError))
        {
            errors.Add($"LastName: {lastNameError}");
        }

        return errors;
    }
}