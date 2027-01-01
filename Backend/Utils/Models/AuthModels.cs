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

public record ForgotPasswordRequest(
    string Email
);

public record ResetPasswordRequest(
    string Email,
    string Token,
    string NewPassword
);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);

public record PasswordResponse(
    string Message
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
    string[] Permissions,
    DateTimeOffset? ExpiresAt
);