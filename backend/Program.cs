using Microsoft.EntityFrameworkCore;
using Eventra.Data;
using Eventra.Data.Interface;
using Eventra.Data.Implementation;
using Eventra.Services.Implementations;
using Eventra.Services.Interfaces;
using Eventra.Hubs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

namespace Eventra
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ── SignalR 
            builder.Services.AddSignalR();
            

            // ── Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
                ));

            // ── JWT Authentication
            var jwtKey = builder.Configuration["Jwt:Key"]!;
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    };

                    // Allow SignalR to read token from query string
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            var token = ctx.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(token) && ctx.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                                ctx.Token = token;
                            return Task.CompletedTask;
                        }
                    };
                });

            builder.Services.AddAuthorization();

            // ── CORS
            builder.Services.AddCors(options => {
                options.AddPolicy("ReactPolicy", policy => {
                    policy.WithOrigins("http://localhost:3000", "http://localhost:5173", "http://127.0.0.1:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });


           
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // ── Repository 
            builder.Services.AddScoped<IUserRepository,         UserRepository>();
            builder.Services.AddScoped<IOrganizerRepository,    OrganizerRepository>();
            builder.Services.AddScoped<IParticipantRepository,  ParticipantRepository>();
            builder.Services.AddScoped<IEventrapository,        Eventrapository>();
            builder.Services.AddScoped<ITicketRepository,       TicketRepository>();
            builder.Services.AddScoped<IReviewRepository,       ReviewRepository>();
            builder.Services.AddScoped<IFavoriteRepository,     FavoriteRepository>();
            builder.Services.AddScoped<ICategoryRepository,     CategoryRepository>();
            builder.Services.AddScoped<IAttachmentRepository,   AttachmentRepository>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

            // ── DI 
            builder.Services.AddScoped<IAuthService,         AuthService>();
            builder.Services.AddScoped<IAdminService,        AdminService>();
            builder.Services.AddScoped<IEventService,        EventService>();
            builder.Services.AddScoped<ITicketService,       TicketService>();
            builder.Services.AddScoped<IReviewService,       ReviewService>();
            builder.Services.AddScoped<IFavoriteService,     FavoriteService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IFileUploadService,   LocalFileUploadService>();
            builder.Services.AddHttpContextAccessor();

            // ── Controllers 
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Eventra EventHub API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token below.",
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
            });

            var app = builder.Build();

            // ── Middleware Pipeline 
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();          
            app.UseCors("ReactPolicy");
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<NotificationHub>("/hubs/notifications");

           
            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }

            app.Run();
        }
    }
}