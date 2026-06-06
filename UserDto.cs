namespace HttpServer;

// для создания нового пользователя
public class CreateUserDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}

// для обновления пользователя
public class UpdateUserDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}