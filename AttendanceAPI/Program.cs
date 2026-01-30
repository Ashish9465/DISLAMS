using MediatR;
using AttendanceAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AttendanceAPI.Models;
using FluentValidation;
using AttendanceAPI.Application.Behaviors;

var builder = WebApplication.CreateBuilder(args);


    // Configure database
builder.Services.AddDbContext<AttendanceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSingleton<AttendanceAPI.Services.IGovernanceService, AttendanceAPI.Services.GovernanceService>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining(typeof(Program));

// Add MediatR
builder.Services.AddMediatR(typeof(Program));

// Register validation behavior
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

var app = builder.Build();

app.UseMiddleware<AttendanceAPI.Middleware.ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// Ensure database is migrated and seeded on startup (useful for development)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<AttendanceDbContext>();
        logger.LogInformation("Applying pending migrations (if any)...");
        db.Database.Migrate();

        // Seed minimal actors if none exist
        if (!db.Actors.Any())
        {
            logger.LogInformation("Seeding default actors with IDs 1 and 2...");
            // Insert explicit identity values for Actors table (IDs 1 and 2)
            db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Actors ON;");
            db.Actors.Add(new Actor { Id = 1, Name = "Teacher", Role = Role.Teacher });
            db.Actors.Add(new Actor { Id = 2, Name = "Admin", Role = Role.Admin });
            db.SaveChanges();
            db.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Actors OFF;");
        }
    }
    catch (Exception ex)
    {
        var logger2 = services.GetRequiredService<ILogger<Program>>();
        logger2.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}

app.MapControllers();

await app.RunAsync();
 