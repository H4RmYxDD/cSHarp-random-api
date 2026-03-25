using apigyaki;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CandyDbContext>(options => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Candy;Trusted_Connection=True;MultipleActiveResultSets=true"));

var app = builder.Build();



app.MapGet("/getall", (CandyDbContext dbContext) => dbContext.Products.ToList());
app.MapGet("/get/{id:int}", (CandyDbContext dbContext, int id) => dbContext.Products.Single(p=>p.Id==id));
app.MapPost("/add", (CandyDbContext dbContext, Product product) =>
{
    dbContext.Products.Add(product);
    dbContext.SaveChanges();
});
app.MapPut("/update/{id:int}", (CandyDbContext dbContext, int id, Product product) =>
{
    dbContext.Products.Where(p=>p.Id==product.Id).ExecuteUpdate(setters => setters
            .SetProperty(p => p.Name, product.Name)
            .SetProperty(p => p.Price, product.Price)
            .SetProperty(p => p.Stock, product.Stock)
        );
});
app.MapDelete("/delete/{id:int}", (CandyDbContext dbContext, int id) =>
{
    dbContext.Products.Where(p=>p.Id==id).ExecuteDelete();
});


app.Run();
