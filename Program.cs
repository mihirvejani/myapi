var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
}

// ❌ REMOVE THIS (important)
// app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();

app.MapControllers();


// ✅ Add this magic line
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";

// ✅ Run app on dynamic port
app.Run($"http://0.0.0.0:{port}");