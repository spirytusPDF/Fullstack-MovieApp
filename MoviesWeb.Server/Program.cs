using Domain;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MoviesWeb.Server.Contracts;
using MoviesWeb.Server.Contracts.Validators.CommentValidators;
using MoviesWeb.Server.Contracts.Validators.MovieValidators;
using MoviesWeb.Server.Contracts.Validators.SessionValidator;
using MoviesWeb.Server.Contracts.Validators.UserValidators;
using MoviesWeb.Server.MapperProfile;
using Repositories;
using Repositories.CommentsRepo;
using Repositories.Contexts;
using Repositories.MovieRepo;
using Repositories.RefreshTokenRepo;
using Repositories.RoleSeeding;
using Repositories.SessionsRepo;
using Services;
using Services.Helpers;
using Services.MapperProfile;
using System.Security.Claims;
using System.Text;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("def")));
//.AddInterceptors(new QueryTimingInterceptor())) in case we need to track the amount of time EACH DB query took
    

builder.Services.AddIdentityCore<User>(options =>
{
    options.Password.RequireDigit = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
})
.AddRoles<Role>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager(); 

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        RoleClaimType = ClaimTypes.Role,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization(option=>
{
    option.AddPolicy("UserPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("User");
        policy.RequireClaim(ClaimTypes.NameIdentifier);
    });
    option.AddPolicy("PublishPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Admin", "Manager");
        policy.RequireClaim(ClaimTypes.NameIdentifier);
        policy.RequireClaim(AppPermissions.ClaimType, AppPermissions.PublishMovie);
    });
});

builder.Services.AddTransient<IMovieRepository, MovieRepository>();
builder.Services.AddTransient<ICommentsRepository, CommentRepository>();
builder.Services.AddTransient<ISessionsRepository, SessionsRepository>();
builder.Services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddTransient<MovieService>();
builder.Services.AddTransient<IdentityAuthService>();
builder.Services.AddTransient<CommentService>();
builder.Services.AddTransient<SessionsService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenGenerator>();
builder.Services.AddTransient<UserService>();

builder.Services.AddHostedService<TokenCleanupService>();

builder.Services.AddValidatorsFromAssemblyContaining<AddCommentValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<MovieAddValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateMovieValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserLoginValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserRegisterValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<MovieParamsValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<SessionUpdateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<SessionCreateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<SessionParamsValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserUpdateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserParamsValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdatePasswordValidation>();
builder.Services.AddValidatorsFromAssemblyContaining<RefreshTokenRequestValidator>();


builder.Services.AddAutoMapper(opt => {
    opt.AddProfile<CommentMapperProfile>();
    opt.AddProfile<MovieMapperProfile>();
    opt.AddProfile<UserMapperProfile>();
    opt.AddProfile<SessionsMapperProfile>();

    opt.AddProfile<CommentMapperProfileService>();
    opt.AddProfile<MovieMapperProfileService>();
    opt.AddProfile<UserMapperProfileService>();
    opt.AddProfile<SessionMapperProfileService>();



});


builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        In = ParameterLocation.Header,
        Description = "Please enter valid token",
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
}
    
    
);

builder.Services.AddSingleton<ILogger>(sp =>
    sp.GetRequiredService<ILoggerFactory>().CreateLogger("Repositories.SessionsRepo"));

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

 
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();
    



app.UseHttpsRedirection();

app.UseAuthentication(); 
app.UseAuthorization();
app.UseCors("AllowAngularApp");
app.MapControllers();

app.MapFallbackToFile("/index.html");


app.Run();
