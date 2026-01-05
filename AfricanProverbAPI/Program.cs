using AfricanProverAPI.Services;
using Microsoft.EntityFrameworkCore;
using AfricanProverAPI.DataContext;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddTransient<IAfricanProverb, ProverbServices>();

builder.Services.AddDbContext<ProverDbcontext>(db =>
    db.UseSqlServer(builder.Configuration.GetConnectionString("AfricanProverbStrings")),
    ServiceLifetime.Singleton
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
Seeder.SeedData(app);

// Enable CORS **before** HTTPS Redirection
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
