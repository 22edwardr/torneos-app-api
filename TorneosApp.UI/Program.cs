using System.Text;
using IdentityEntities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Repositories;
using RepositoryContracts;
using ServiceContracts;
using Services;
using ServicesContracts;
using ServicesUtils;

var builder = WebApplication.CreateBuilder(args);


// Register the IHttpClientFactory infrastructure for web service consumption
builder.Services.AddHttpClient();

//Add db connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

//Add ServicesUtils
builder.Services.AddTransient<RestApiConsumer>();
//Add Services
builder.Services.AddTransient<ICargueCompeticionService, CargueCompeticionService>();
builder.Services.AddTransient<ICompeticionService, CompeticionService>();
builder.Services.AddTransient<IJwtService, JwtService>();
builder.Services.AddTransient<IPartidoCompeticionService, PartidoCompeticionService>();
builder.Services.AddTransient<IUsuarioCompeticionService, UsuarioCompeticionService>();
builder.Services.AddTransient<IUsuarioPartidoCompeticionPrediccionService, UsuarioPartidoCompeticionPrediccionService>();
//Add Repositories
builder.Services.AddTransient<IEquipoRepository, EquipoRepository>();
builder.Services.AddTransient<ICompeticionRepository, CompeticionRepository>();
builder.Services.AddTransient<IEquipoCompeticionRepository, EquipoCompeticionRepository>();
builder.Services.AddTransient<IUsuarioCompeticionRepository, UsuarioCompeticionRepository>();
builder.Services.AddTransient<IPartidoCompeticionRepository, PartidoCompeticionRepository>();
builder.Services.AddTransient<IUsuarioPartidoCompeticionPrediccionRepository, UsuarioPartidoCompeticionPrediccionRepository>();

//Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>())
        .WithHeaders("Authorization", "origin", "accept", "content-type")
        .WithMethods("GET", "POST", "PUT", "DELETE")
        .AllowCredentials();
    });
});

//Add identity
builder.Services.AddIdentity<Usuario, Rol>(options =>
{
    options.Password.RequiredLength = 5;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddUserStore<UserStore<Usuario, Rol, ApplicationDbContext, Guid>>()
    .AddRoleStore<RoleStore<Rol, ApplicationDbContext, Guid>>();

//Add authentication and JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.TryGetValue("accessToken", out var token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        }
    };
});
//Add authorization
builder.Services.AddAuthorization(options => { });


// Add services to the container.
builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

//Add Swagger documentation
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




var app = builder.Build();

// Configure the HTTP request pipeline.



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
    app.UseHsts();


app.UseHttpsRedirection();
app.UseStaticFiles();

//Enrutado
app.UseRouting();

//Middleware posterior al enrutado
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

//Mapeo controlador
app.MapControllers();

app.Run();
