# JWT Authentication

The API issues signed JWT bearer access tokens from the existing email/password login endpoint.

## Configuration

Do not commit the JWT signing key. Configure it locally with .NET User Secrets:

```bash
dotnet user-secrets init --project SchoolCollegeBackend/SchoolCollegeBackend.csproj
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_A_RANDOM_SECRET_AT_LEAST_32_BYTES_LONG" --project SchoolCollegeBackend/SchoolCollegeBackend.csproj
dotnet user-secrets set "Jwt:Issuer" "SchoolCollegeBackend" --project SchoolCollegeBackend/SchoolCollegeBackend.csproj
dotnet user-secrets set "Jwt:Audience" "SchoolCollegeFrontend" --project SchoolCollegeBackend/SchoolCollegeBackend.csproj
```

For deployment, provide the same settings through the hosting platform's secret/environment configuration. The signing key must be at least 32 UTF-8 bytes and must be kept private.

Jwt:AccessTokenMinutes is configured in appsettings and defaults to 30 minutes.

## Endpoints

- POST /api/User/CreateUser — public registration. New accounts are assigned the Student role by the server.
- POST /api/User/Login — public login. A successful response includes accessToken, tokenType and expiresAtUtc.
- Other UserController endpoints require a valid bearer token.

Send the token on protected requests:

```http
Authorization: Bearer <accessToken>
```

## Notes

- Passwords continue to be stored as BCrypt hashes; raw passwords are never returned.
- Tokens are signed with HMAC-SHA256 and validate issuer, audience, signature and lifetime.
- This implementation issues short-lived access tokens only. Refresh-token rotation, revocation and email verification are not included.
- Create an administrator account through a trusted administrative process; public registration cannot choose its role.
