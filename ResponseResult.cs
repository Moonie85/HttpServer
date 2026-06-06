namespace HttpServer;

// Класс для стандартизированного ответа сервера
public class ResponseResult<T>
{
    public bool IsSuccess { get; set; }           // Успешен ли запрос
    public DictionaryResponse Status { get; set; } // Статус из перечисления
    public T? Data { get; set; }                   // Данные (если успех)
    public string? ErrorMessage { get; set; }      // Сообщение об ошибке
    public List<string>? ValidationErrors { get; set; } // Список ошибок валидации

    // Успешный ответ с данными
    public static ResponseResult<T> Success(T data)
    {
        return new ResponseResult<T>
        {
            IsSuccess = true,
            Status = DictionaryResponse.OK,
            Data = data,
            ErrorMessage = null,
            ValidationErrors = null
        };
    }

    // Ошибка BadRequest с сообщением
    public static ResponseResult<T> BadRequest(string message, List<string>? errors = null)
    {
        return new ResponseResult<T>
        {
            IsSuccess = false,
            Status = DictionaryResponse.BadRequest,
            Data = default,
            ErrorMessage = message,
            ValidationErrors = errors
        };
    }

    // Ошибка NotFound с сообщением
    public static ResponseResult<T> NotFound(string message)
    {
        return new ResponseResult<T>
        {
            IsSuccess = false,
            Status = DictionaryResponse.NotFoundResource,
            Data = default,
            ErrorMessage = message,
            ValidationErrors = null
        };
    }
}