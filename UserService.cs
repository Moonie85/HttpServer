namespace HttpServer;

public class UserService
{
    private int maxId = 0;
    private readonly List<User> _users;

    public UserService(List<User> users)
    {
        _users = users;

        // Добавляем тестовых пользователей
        _users.Add(new User
        {
            Id = ++maxId,
            FirstName = "Иван",
            LastName = "Иванов"
        });

        _users.Add(new User
        {
            Id = ++maxId,
            FirstName = "Артём",
            LastName = "Красов"
        });
    }

    public ResponseResult<List<User>> GetAll()
    {
        return ResponseResult<List<User>>.Success(_users);
    }

    public ResponseResult<User> GetById(int id)
    {
        var user = _users.FirstOrDefault(x => x.Id == id);

        if (user == null)
        {
            return ResponseResult<User>.NotFound($"Пользователь с ID {id} не найден");
        }

        return ResponseResult<User>.Success(user);
    }

    public ResponseResult<User> Create(CreateUserDto createUserDto)
    {
        // Валидация данных
        var errors = UserValidator.ValidateCreateUser(createUserDto);

        if (errors.Any())
        {
            return ResponseResult<User>.BadRequest(
                "Ошибка валидации данных пользователя",
                errors
            );
        }

        // Создание пользователя
        var user = new User
        {
            Id = ++maxId,
            FirstName = createUserDto.FirstName.Trim(),
            LastName = createUserDto.LastName.Trim()
        };

        _users.Add(user);

        return ResponseResult<User>.Success(user);
    }

    public ResponseResult<User> Update(int id, UpdateUserDto updateUserDto)
    {
        // Проверка существования пользователя
        var existingUser = _users.FirstOrDefault(x => x.Id == id);

        if (existingUser == null)
        {
            return ResponseResult<User>.NotFound($"Пользователь с ID {id} не найден");
        }

        // Валидация данных
        var errors = UserValidator.ValidateUpdateUser(updateUserDto);

        if (errors.Any())
        {
            return ResponseResult<User>.BadRequest(
                "Ошибка валидации данных пользователя",
                errors
            );
        }

        // Обновление данных
        existingUser.FirstName = updateUserDto.FirstName.Trim();
        existingUser.LastName = updateUserDto.LastName.Trim();

        return ResponseResult<User>.Success(existingUser);
    }

    public ResponseResult<bool> Delete(int id)
    {
        var user = _users.FirstOrDefault(x => x.Id == id);

        if (user == null)
        {
            return ResponseResult<bool>.NotFound($"Пользователь с ID {id} не найден");
        }

        _users.Remove(user);

        return ResponseResult<bool>.Success(true);
    }
}