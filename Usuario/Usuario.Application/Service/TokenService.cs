using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Usuario.Domain.Interface.Service;
using domain = Usuario.Domain.Entity;

namespace Usuario.Application.Service;

public sealed class TokenService : ITokenService, IDisposable
{
    private readonly RSA _rsa;
    private readonly SigningCredentials _credentials;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();

    public TokenService(IConfiguration configuration)
    {
        var chave = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Configuração 'Jwt:Secret' não encontrada");

        _rsa = RSA.Create();
        ImportarChavePrivada(_rsa, chave);
        _credentials = new SigningCredentials(new RsaSecurityKey(_rsa), SecurityAlgorithms.RsaSha256);
    }

    private static void ImportarChavePrivada(RSA rsa, string chave)
    {
        if (File.Exists(chave))
            chave = File.ReadAllText(chave);

        if (chave.Contains("-----BEGIN"))
            rsa.ImportFromPem(chave);
        else
            rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(chave), out _);
    }

    public string GerarToken(domain.Usuario usuario)
    {
        var claims = new[]
        {
            new Claim("userId", usuario.Id.ToString()),
            new Claim("email", usuario.DS_EMAIL),
            new Claim(JwtRegisteredClaimNames.Iss, "escola_key")
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: _credentials);

        return _tokenHandler.WriteToken(token);
    }

    public void Dispose() => _rsa.Dispose();
}
