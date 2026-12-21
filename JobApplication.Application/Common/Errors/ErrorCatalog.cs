using System.Globalization;
using System.Resources;

namespace JobApplication.Application.Common.Errors;

public static class ErrorCatalog
{
    private static readonly ResourceManager Resources =
        new("JobApplication.Application.Resources.ErrorMessages", typeof(ErrorCatalog).Assembly);

    private static string Text(string key) =>
        Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    public static Error ValidationFailed(IReadOnlyDictionary<string, string[]>? errors = null) =>
        new("Validation.Failed", Text("ValidationFailed"), ErrorType.Validation, errors);

    public static Error InvalidRequest(string? detail = null) =>
        new("Request.Invalid", detail ?? Text("InvalidRequest"), ErrorType.BadRequest);

    public static Error Unexpected(string? detail = null) =>
        new("Server.Unexpected", detail ?? Text("UnexpectedError"), ErrorType.Unexpected);

    public static Error RateLimitExceeded =>
        new("RateLimit.Exceeded", Text("RateLimitExceeded"), ErrorType.BadRequest);

    public static Error NotFound(string? detail = null) =>
        new("Resource.NotFound", detail ?? Text("ResourceNotFound"), ErrorType.NotFound);

    public static Error Forbidden(string? detail = null) =>
        new("Resource.Forbidden", detail ?? Text("Forbidden"), ErrorType.Forbidden);

    public static Error Unauthorized(string? detail = null) =>
        new("Resource.Unauthorized", detail ?? Text("Unauthorized"), ErrorType.Unauthorized);

    public static Error OperationFailed(string? detail = null) =>
        new("Operation.Failed", detail ?? Text("OperationFailed"), ErrorType.Failure);

    public static Error Failure(string? message) =>
        new("Operation.Failed",
            string.IsNullOrWhiteSpace(message) ? Text("OperationFailed") : message!,
            ErrorType.Failure);

    public static Error FromIdentityErrors(string code, IEnumerable<string> descriptions) =>
        new(code, string.Join(";", descriptions), ErrorType.Validation);

    public static class Auth
    {
        public static Error InvalidCredentials =>
            new("Auth.InvalidCredentials", Text("Auth.InvalidCredentials"), ErrorType.Unauthorized);

        public static Error EmailAlreadyRegistered =>
            new("Auth.EmailAlreadyRegistered", Text("Auth.EmailAlreadyRegistered"), ErrorType.Conflict);

        public static Error RoleNotConfigured(string roleName) =>
            new("Auth.RoleNotConfigured",
                string.Format(Text("Auth.RoleNotConfigured"), roleName), ErrorType.Failure);

        public static Error UserNotFound =>
            new("Auth.UserNotFound", Text("Auth.UserNotFound"), ErrorType.NotFound);

        public static Error UserNotVerified =>
            new("Auth.UserNotVerified", Text("Auth.UserNotVerified"), ErrorType.Forbidden);

        public static Error UserRevoked =>
            new("Auth.UserRevoked", Text("Auth.UserRevoked"), ErrorType.Forbidden);

        public static Error AuthenticationRequired =>
            new("Auth.AuthenticationRequired", Text("Auth.AuthenticationRequired"), ErrorType.Unauthorized);

        public static Error VerificationCodeNotFound =>
            new("Auth.VerificationCodeNotFound", Text("Auth.VerificationCodeNotFound"), ErrorType.NotFound);

        public static Error VerificationCodeExpired =>
            new("Auth.VerificationCodeExpired", Text("Auth.VerificationCodeExpired"), ErrorType.BadRequest);

        public static Error VerificationCodeInvalid =>
            new("Auth.VerificationCodeInvalid", Text("Auth.VerificationCodeInvalid"), ErrorType.BadRequest);

        public static Error RefreshTokenInvalid =>
            new("Auth.RefreshTokenInvalid", Text("Auth.RefreshTokenInvalid"), ErrorType.Unauthorized);

        public static Error PasswordSameAsCurrent =>
            new("Auth.PasswordSameAsCurrent", Text("Auth.PasswordSameAsCurrent"), ErrorType.BadRequest);

        public static Error CodeAlreadySent =>
            new("Auth.CodeAlreadySent", Text("Auth.CodeAlreadySent"), ErrorType.Conflict);

        public static Error RegistrationFailed(string details) =>
            new("Auth.RegistrationFailed", details, ErrorType.BadRequest);
    }

    public static class Messages
    {
        public static string EmailVerified => Text("Auth.EmailVerified");
        public static string EmailExistsNeutral => Text("Auth.EmailExistsNeutral");
        public static string ResetCodeSent => Text("Auth.ResetCodeSent");
        public static string PasswordChanged => Text("Auth.PasswordChanged");
        public static string PasswordReset => Text("Auth.PasswordReset");
        public static string Revoked => Text("Auth.Revoked");
        public static string UnRevoked => Text("Auth.UnRevoked");
        public static string LoggedOut => Text("Auth.LoggedOut");
    }
}
