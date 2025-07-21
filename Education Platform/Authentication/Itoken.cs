using Education_Platform.Entity.User;

namespace Education_Platform.Authentication;

public interface Itoken
{
    (string token, int expiresIn) GenerateToken(UserRespones user, IEnumerable<string> roles);

    string? ValisationToken(string token);
}
