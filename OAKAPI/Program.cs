using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddCors(options =>
    options.AddPolicy("OAKPolicy", policy =>
    {
        policy.WithOrigins("https://oakacademy.uk") //Just allow access from this domain. 
            .AllowAnyHeader() //Accept any header 
            .AllowAnyMethod(); //Accept GET, POST, PUT, DELETE, etc., use WithMethods("GET", "POST") to restriction.
    })
);

builder.Services.AddControllers();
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

app.UseAuthorization();

app.UseStaticFiles(); //Enable static files. 

//Enable policy, only when it's one single policy, for multiple policy enable directly in Controller or Action: 
//[HttpGet]
//[EnableCors("PolicyGet")]
//public IActionResult GetExample()
app.UseCors("OAKPolicy"); 

app.MapControllers();

app.Run();
