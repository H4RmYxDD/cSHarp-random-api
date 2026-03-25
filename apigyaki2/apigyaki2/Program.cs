using apigyaki2;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<BicycleDbContext>(options => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=vizibici;Trusted_Connection=True;MultipleActiveResultSets=true"));
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapGet("/getall", (BicycleDbContext dbContext) => dbContext.Szemelyek.ToList());
app.MapGet("/get/{id}", (BicycleDbContext dbContext, int id)=>dbContext.Szemelyek.Where(x=>x.Id == id).ToList());
app.MapPost("create", (BicycleDbContext dbContext, Bicycle bicycle)=>dbContext.Szemelyek.Add(bicycle));
app.MapPut("/update/{id}", (BicycleDbContext dbContext, int id, Bicycle bicycle) => dbContext.Szemelyek.Where(x => x.Id == id).ExecuteUpdate(setters => setters
.SetProperty(b=>b.Nev, bicycle.Nev)
.SetProperty(b => b.Azonosito, bicycle.Azonosito)
.SetProperty(b=>b.Kora,bicycle.Kora)
.SetProperty(b=>b.Kperc,bicycle.Kperc)
.SetProperty(b=>b.Vora,bicycle.Vora)
.SetProperty(b=>b.Vperc,bicycle.Vperc)
));
app.MapDelete("/delete/{id}", (BicycleDbContext dbContext, int id) => dbContext.Szemelyek.Where(x=>x.Id==id).ExecuteDelete());
app.MapGet("/getbevetel/{azonosito}", (BicycleDbContext dbContext, string Azonosito) =>
{
    var utak = dbContext.Szemelyek.Where(x => x.Azonosito == Azonosito).ToList();
    double bevetel = 0;
    foreach (var ut in utak)
    {
        bevetel += ut.bevetelszamolas();
    }
    return bevetel;
});

app.Run();