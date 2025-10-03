namespace kioscoApi.Shared
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public T? Data { get; private set; }
        public string? UserMessage { get; private set; }       // mensaje pensado para mostrar al usuario
        public string? TechnicalMessage { get; private set; }  // mensaje para logs / debugging
        public List<string>? Errors { get; private set; }     // lista de errores (validación, etc.)
        public int? StatusCode { get; private set; }          // sugerencia de status HTTP

        private Result() { }

        // Factory methods
        public static Result<T> Success(T data, int? statusCode = 200)
        {
            return new Result<T> { IsSuccess = true, Data = data, StatusCode = statusCode };
        }

        public static Result<T> Fail(string userMessage,
                                     int statusCode = 400,
                                     string? technicalMessage = null,
                                     List<string>? errors = null)
        {
            return new Result<T>
            {
                IsSuccess = false,
                UserMessage = userMessage,
                TechnicalMessage = technicalMessage,
                Errors = errors,
                StatusCode = statusCode
            };
        }
           
    }

}
