using A1_BackEnd.Services;

var builder = WebApplication.CreateBuilder(args);


// 🔹 Register JsonFileService for users.json
builder.Services.AddSingleton<JsonFileService>(provider =>
{
    var filePath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Data",
        "users.json"
    );

    return new JsonFileService(filePath);
});


// 🔹 Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();


// 🔹 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


// 🔹 Enable CORS
app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();