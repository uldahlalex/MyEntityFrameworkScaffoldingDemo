using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEntityFrameworkScaffoldingDemo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MyDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetValue<string>("Db"));
});

var app = builder.Build();

app.MapGet("/", ([FromServices] MyDbContext ctx) =>
{
    var Id = Guid.NewGuid().ToString();
    var newSeller = new Seller()
    {
        Id = Id,
        Name = "Bob",
 
    };
    ctx.Sellers.Add(newSeller);
    ctx.SaveChanges();
    var pet = new Pet("desc")
    {
        Seller = Id
    };
    ctx.SaveChanges();
    return ctx.Sellers.ToList();
});

app.Run();
