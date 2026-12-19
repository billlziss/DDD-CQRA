namespace AuthService.Application.Models.Password;

public sealed record ForgotPasswordRequestModel(string email);

public sealed record VerifyOneTimePasswordRequestModel(
    int user_id,
    string onetime_password);

public sealed record ResendOneTimePasswordRequestModel(int user_id);

public sealed record ResetPasswordRequestModel(
    int user_id,
    string password,
    string reenter_password,
    string? user_ip = null,
    string? user_agent = null);

public sealed record ChangePasswordRequestModel(
    string current_password,
    string new_password,
    string reenter_password);



