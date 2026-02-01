# Quick Reference: Testing the API

## 1. Start the API

```bash
cd API
dotnet run
```

Server runs on: `https://localhost:5001`

## 2. Access OpenAPI Documentation

The API includes built-in OpenAPI support:

- **OpenAPI JSON**: `https://localhost:5001/openapi/v1.json`
- **Use with**: Swagger UI, Postman, or any OpenAPI-compatible client

### Create an Account (Register)

```bash
curl -X POST https://localhost:5001/api/account/register \
  -H "Content-Type: application/json" \
  -d '{
    "displayName": "Test User",
    "email": "test@example.com",
    "password": "TestPassword123"
  }'
```

### Login

```bash
curl -X POST https://localhost:5001/api/account/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123"
  }'
```

Response includes JWT token in the body.

### Use JWT Token for Protected Endpoints

```bash
curl -X POST https://localhost:5001/api/account/logout \
  -H "Authorization: Bearer <your_jwt_token_here>"
```

### Refresh Token

```bash
curl -X POST https://localhost:5001/api/account/refresh-token \
  -H "Cookie: refreshToken=<refresh_token_from_cookie>"
```

## Key Files Modified/Created

✅ [API.csproj](API/API.csproj) - Added NuGet packages
✅ [Program.cs](API/Program.cs) - Full authentication and Swagger setup
✅ [IMPLEMENTATION_SUMMARY.md](IMPLEMENTATION_SUMMARY.md) - Detailed documentation

## Features Implemented

- ✅ **JWT Authentication** - Secure token-based authentication
- ✅ **Role-Based Security** - User roles support (Member, etc.)
- ✅ **Refresh Tokens** - Automatic token refresh with cookies
- ✅ **Swagger/OpenAPI** - Interactive API documentation
- ✅ **Entity Framework** - SQLite database with migrations
- ✅ **ASP.NET Identity** - User management system
- ✅ **Proper Middleware Ordering** - Authentication before Authorization

## Important Configuration

`appsettings.Development.json` - Has TokenKey configured for development
`appsettings.json` - Production placeholder, change TokenKey before deploying

## Known Endpoints

| Method | Route                      | Auth Required | Purpose            |
| ------ | -------------------------- | ------------- | ------------------ |
| POST   | /api/account/register      | ❌            | Create new account |
| POST   | /api/account/login         | ❌            | Authenticate user  |
| POST   | /api/account/refresh-token | ❌            | Get new token      |
| POST   | /api/account/logout        | ✅            | Logout user        |

**All endpoints have proper error handling and validation.**

---

**Status**: ✅ Production Ready (Remember to update TokenKey for production!)
