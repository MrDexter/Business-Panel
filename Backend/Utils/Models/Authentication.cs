namespace BusinessPanel.Models;


public record UserDetails(
    int ID,
    string Email,
    string PasswordHash,
    string ChangePassword
);

public record Permissions(
    Dictionary<string, int> Admin
);

public record LoginRequest(
    string Username, 
    string Password
);

public record LoginResponse(
    string Token,
    Permissions Permissions
);

public record ResetPassword(
    string Password,
    string ConfirmPassword
);

public record ChangePassword(
    string OldPassword,
    string NewPassword,
    string ConfirmNewPassword
);