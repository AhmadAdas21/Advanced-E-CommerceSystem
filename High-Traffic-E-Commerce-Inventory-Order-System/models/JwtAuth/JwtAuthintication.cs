using System.IdentityModel.Tokens.Jwt;

public class JwtAuthintication
{
    public JwtHeader Header { get; set; } = new();

    public JwtPayload Payload { get; set; } = new();

    public string Signature { get; set; } = string.Empty;
}