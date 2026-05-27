using TarantinoMovies.Api.Repositories;
using TarantinoMovies.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddSingleton<IMovieRepository, InMemoryMovieRepository>();

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAngular");


app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
