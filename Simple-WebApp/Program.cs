using Microsoft.EntityFrameworkCore;
using Simple_WebApp.Database;
using Simple_WebApp.Dtos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{ }
app.MapOpenApi();


app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});

//app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/products",async (AppDbContext dbContext) =>
{
    var products = dbContext.Products.ToList();
    return Results.Ok(products);
})
.WithName("GetProducts");


app.MapGet("/product/{id}", async (int id, AppDbContext dbContext) =>
{
    var product = dbContext.Products.Where(x => x.Id == id).FirstOrDefault();
    return Results.Ok(product);
})
.WithName("GetProduct");

app.MapPost("/product", async (ProductDto product, AppDbContext dbContext) =>
{
    var prod = new Product { Name = product.Name, Price = product.Price };
    //var product = dbContext.Products.Where(x => x.Id == id).FirstOrDefault();
    dbContext.Products.Add(prod);
    await dbContext.SaveChangesAsync();
    return Results.Ok(StatusCodes.Status200OK);
})
.WithName("CreateProduct");

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 33 + (int)(TemperatureC / 0.5556);
}


/*
 1. docker build . -t weatherappk8s
 2. docker run -p 8083:8080 -e ASPNETCORE_URL://+:8080 weatherappk8s    || docker run -d -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development your-image-name
 3. To updated latest updates we need to run docker build . -t weatherappk8s and run docuker run commend
 4. Push Image to Docker hub --> push weatherappk8s
    4.1. docker build . -t newmancroos/weatherappk8s:v1   -> naming to docker.io/newmancroos/weatherappk8s:v1 
    4.2. docker push newmancroos/weatherappk8s:v1
 5. Enable Kubernetes in Docker
    -----Check Before running on Docker Kubernetes-----
    -Some time kubectl pointing to minikube or Azure K8s so
        -- run kubectl config current-context
        -- run kubectl config use-context docker-desktop
 6. kubectl get all     --> gives any running Container
 7. Now we can create our  deployment yaml and execute against Dock Kubernetes
 8.  kubectl apply -f deployment.yaml
 9. kubectl get all   --> Now display our cluster with 5 instance of our application
 10.  kubectl delete -f deployment.yaml   --> delete previously running cluster
 11. Add Service to yaml and run kubectl apply -f deployment.yaml
 11a. kubectl get all  -> displays an external IP in this case 8001
 12. Now we can see our running site in http://localhost:8001/swagger/index.html
 13. If update any code base we can do --> 
        - docker build . -t newmancroos/weatherappk8s:v2
        - docker push newmancroos/weatherappk8s:v2
        - Change the deployment yaml -- image: newmancroos/weatherappk8s:v2
        - kubectl apply -f deployment.yaml
14. To see a pods log kubectl logs <pod name>

Run Postgres on Docker 
docker compose -f prodct-postgres.yaml up -d

If database connection sis not working then create a network and bring bot app and db into same network
docker network create app-net
docker network connect app-net my-postgres
docker network connect app-net simple-webapp   ---app container name
docker restart simple-webapp   ---app container name

 */