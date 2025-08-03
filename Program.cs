// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Text;

// var builder = WebApplication.CreateBuilder(args);

// // JWT settings
// var jwtKey = "super_secret_key_12345"; // For demo only
// var jwtIssuer = "ProductCatalogAPI";
// var jwtAudience = "ProductCatalogAPIUsers";
// var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = jwtIssuer,
//         ValidAudience = jwtAudience,
//         IssuerSigningKey = signingKey
//     };
// });

// builder.Services.AddAuthorization();

// var app = builder.Build();

// // In-memory users



// // In-memory users
// var users = new List<User>
// {
//     new("admin", "adminpass", "admin"),
//     new("support", "supportpass", "support"),
//     new("user", "userpass", "user")
// };

// // In-memory products
// var products = new List<Product>
// {
//     new(1, "Laptop", 1200.00m, 10),
//     new(2, "Phone", 800.00m, 25),
//     new(3, "Tablet", 500.00m, 15)
// };

// // JWT Login endpoint
// app.MapPost("/login", (LoginRequest login) =>
// {
//     var user = users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
//     if (user == null)
//         return Results.Unauthorized();

//     var claims = new[]
//     {
//         new Claim(ClaimTypes.Name, user.Username),
//         new Claim(ClaimTypes.Role, user.Role)
//     };
//     var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
//     var token = new JwtSecurityToken(
//         issuer: jwtIssuer,
//         audience: jwtAudience,
//         claims: claims,
//         expires: DateTime.UtcNow.AddHours(1),
//         signingCredentials: creds
//     );
//     var jwt = new JwtSecurityTokenHandler().WriteToken(token);
//     return Results.Ok(new { token });
// });

// app.UseAuthentication();
// app.UseAuthorization();

// // GET /products (any authenticated user)
// app.MapGet("/products", () => products)
//     .RequireAuthorization();

// // PUT /products/{id} (any authenticated user)
// app.MapPut("/products/{id}", (int id, Product updatedProduct) =>
// {
//     var index = products.FindIndex(p => p.Id == id);
//     if (index == -1) return Results.NotFound();
//     products[index] = updatedProduct with { Id = id };
//     return Results.Ok(products[index]);
// }).RequireAuthorization();

// // DELETE /products/{id} (admin only)
// app.MapDelete("/products/{id}", (int id, ClaimsPrincipal user) =>
// {
//     if (!user.IsInRole("admin")) return Results.Forbid();
//     var product = products.FirstOrDefault(p => p.Id == id);
//     if (product == null) return Results.NotFound();
//     products.Remove(product);
//     return Results.NoContent();
// }).RequireAuthorization("admin");

// // Add example Authorization headers for Postman
// app.MapGet("/auth-examples", () => new
// {
//     Example = "Authorization: Bearer {your_jwt_token}",
//     Note = "Replace {your_jwt_token} with the token received from /login."
// });



// app.Run();

// // Models (must be after all top-level statements)
// public record User(string Username, string Password, string Role);
// public record Product(int Id, string Name, decimal Price, int Stock);
// public record LoginRequest(string Username, string Password);



using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ✅ Swagger and Auth services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtKey = "super_secret_key_12345"; // For demo only
var jwtIssuer = "ProductCatalogAPI";
var jwtAudience = "ProductCatalogAPIUsers";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = signingKey
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// ✅ Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

// ✅ Redirect root to Swagger (handle both / and /swagger)
app.MapGet("/", () => Results.Redirect("/swagger/index.html"));

app.UseAuthentication();
app.UseAuthorization();

// In-memory users
var users = new List<User>
{
    new("admin", "adminpass", "admin"),
    new("support", "supportpass", "support"),
    new("user", "userpass", "user")
};

// In-memory products
var products = new List<Product>
{
    new(1, "Laptop", 1200.00m, 10),
    new(2, "Phone", 800.00m, 25),
    new(3, "Tablet", 500.00m, 15)
};

// JWT Login endpoint
app.MapPost("/login", (LoginRequest login) =>
{
    var user = users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
    if (user == null)
        return Results.Unauthorized();

    var claims = new[]
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    };
    var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: jwtIssuer,
        audience: jwtAudience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: creds
    );
    var jwt = new JwtSecurityTokenHandler().WriteToken(token);
    return Results.Ok(new { token });
});

// GET /products (authenticated)
app.MapGet("/products", () => products)
    .RequireAuthorization();

// PUT /products/{id} (admin only)
app.MapPut("/products/{id}", (int id, Product updatedProduct, ClaimsPrincipal user) =>
{
    if (!user.IsInRole("admin")) return Results.Forbid();

    var index = products.FindIndex(p => p.Id == id);
    if (index == -1) return Results.NotFound();
    products[index] = updatedProduct with { Id = id };
    return Results.Ok(products[index]);
}).RequireAuthorization();

// DELETE /products/{id} (admin only)
app.MapDelete("/products/{id}", (int id, ClaimsPrincipal user) =>
{
    if (!user.IsInRole("admin")) return Results.Forbid();

    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null) return Results.NotFound();
    products.Remove(product);
    return Results.NoContent();
}).RequireAuthorization();

// Example header
app.MapGet("/auth-examples", () => new
{
    Example = "Authorization: Bearer {your_jwt_token}",
    Note = "Replace {your_jwt_token} with the token received from /login."
});

app.Run();

// Models
public record User(string Username, string Password, string Role);
public record Product(int Id, string Name, decimal Price, int Stock);
public record LoginRequest(string Username, string Password);
