using HttpServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Регистрируем сервисы
builder.Services.AddSingleton<List<User>>();
builder.Services.AddSingleton<UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// GET: /users - получить всех пользователей
app.MapGet("/users", (UserService userService) =>
{
    var result = userService.GetAll();

    if (result.IsSuccess)
    {
        return Results.Ok(result.Data);
    }

    return Results.Problem(
        title: result.ErrorMessage,
        statusCode: GetStatusCode(result.Status)
    );
});

// GET: /users/{id} - получить пользователя по ID
app.MapGet("/users/{id}", (int id, UserService userService) =>
{
    var result = userService.GetById(id);

    if (result.IsSuccess)
    {
        return Results.Ok(result.Data);
    }

    if (result.Status == DictionaryResponse.NotFoundResource)
    {
        return Results.NotFound(new { error = result.ErrorMessage });
    }

    return Results.BadRequest(new { error = result.ErrorMessage });
});

// POST: /users - создать пользователя
app.MapPost("/users", (CreateUserDto createUserDto, UserService userService) =>
{
    var result = userService.Create(createUserDto);

    if (result.IsSuccess)
    {
        return Results.Created($"/users/{result.Data.Id}", result.Data);
    }

    if (result.Status == DictionaryResponse.BadRequest)
    {
        return Results.BadRequest(new
        {
            error = result.ErrorMessage,
            validationErrors = result.ValidationErrors
        });
    }

    return Results.BadRequest(new { error = result.ErrorMessage });
});

// PUT: /users/{id} - обновить пользователя
app.MapPut("/users/{id}", (int id, UpdateUserDto updateUserDto, UserService userService) =>
{
    var result = userService.Update(id, updateUserDto);

    if (result.IsSuccess)
    {
        return Results.Ok(result.Data);
    }

    if (result.Status == DictionaryResponse.NotFoundResource)
    {
        return Results.NotFound(new { error = result.ErrorMessage });
    }

    if (result.Status == DictionaryResponse.BadRequest)
    {
        return Results.BadRequest(new
        {
            error = result.ErrorMessage,
            validationErrors = result.ValidationErrors
        });
    }

    return Results.BadRequest(new { error = result.ErrorMessage });
});

// DELETE: /users/{id} - удалить пользователя
app.MapDelete("/users/{id}", (int id, UserService userService) =>
{
    var result = userService.Delete(id);

    if (result.IsSuccess)
    {
        return Results.Ok(new { message = "Пользователь успешно удален" });
    }

    if (result.Status == DictionaryResponse.NotFoundResource)
    {
        return Results.NotFound(new { error = result.ErrorMessage });
    }

    return Results.BadRequest(new { error = result.ErrorMessage });
});

// Вспомогательная функция для получения HTTP статус кода
static int GetStatusCode(DictionaryResponse response)
{
    return response switch
    {
        DictionaryResponse.OK => 200,
        DictionaryResponse.BadRequest => 400,
        DictionaryResponse.NotFoundResource => 404,
        _ => 500
    };
}

app.Run();