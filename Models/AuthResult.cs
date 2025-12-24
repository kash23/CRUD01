namespace CRUD01.Models
{
    public class AuthResult
    {
        public bool IsSuccess { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? Token { get; init; }

        public static AuthResult Success(string token) =>
            new AuthResult { IsSuccess = true, Token = token };

        public static AuthResult Fail(string message) =>
            new AuthResult { IsSuccess = false, Message = message };
    }

}
