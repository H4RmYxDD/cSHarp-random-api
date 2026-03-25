using allatorvosos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<TreatmentDbContext>(options => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=allatorvos;Trusted_Connection=True;MultipleActiveResultSets=true"));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapGet("/getall", (TreatmentDbContext dbContext) => dbContext.Treatments.ToList());
app.MapGet("/getone/{id}", (TreatmentDbContext dbContext, int id)=>dbContext.Treatments.Where(x => x.Id == id).ToList());
app.MapPost("/new-treatment", (TreatmentDbContext dbContext, Treatment treatment) =>dbContext.Treatments.Add(treatment));
app.MapPut("/treatments/{id}", (TreatmentDbContext dbContext, int id, Treatment treatment) => dbContext.Treatments.Where(x => x.Id.Equals(id)).ExecuteUpdate(setter =>

    setter.SetProperty(e => e.Name, treatment.Name).
    SetProperty(e => e.Type, treatment.Type).
    SetProperty(e => e.StartDate, treatment.StartDate).
    SetProperty(e => e.EndDate, treatment.EndDate).
    SetProperty(e => e.Price, treatment.Price)
));
app.MapDelete("/delete/{id}", (TreatmentDbContext dbContext, int id) => dbContext.Treatments.Where(x => x.Id == id).ExecuteDelete());
app.MapGet("bevetel/{tipus}", (TreatmentDbContext dbContext, AnimalType tipus) =>
{
    var kezelesek=dbContext.Treatments.Where(x => x.Type==tipus).ToList();
    double bevetel = 0;
    foreach(var kezeles in kezelesek)
    {
        bevetel += kezeles.Price;
    }
    return bevetel;
});
app.MapGet("/gyakorisagok", (TreatmentDbContext dbContext) =>
{
    var gyakorisagok = dbContext.Treatments
        .GroupBy(t => t.Type)
        .Select(g => new
        {
            Type = g.Key,
            Count = g.Count()
        })
        .ToList();

    return gyakorisagok;
});
app.Run();
