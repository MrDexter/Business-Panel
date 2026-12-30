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
    string Message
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

public record RegisterCompanyRequest(
    string CompanyName,
    string FirstName,
    string LastName,
    string Email,
    string Password
);

public record AuthUserResponse(
    string Id,
    string FirstName,
    string LastName,
    string Email,
    Guid CompanyId,
    string CompanyName,
    bool IsOwner,
    string[] Permissions
);