using Microsoft.EntityFrameworkCore;
using mod09API.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MeetingRoomContext>(
       options => options.UseSqlServer(
         builder.Configuration.GetConnectionString("MeetingDB")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
     using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<MeetingRoomContext>();
        DbInitializer.Initialize(context);
    }


    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();    
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
