using EndPoint_API.Constraints.Routing;
using Microsoft.EntityFrameworkCore;
using TODO_Application.Interfaces.Contexts;
using TODO_Application.Services.Task.Command.Create;
using TODO_Application.Services.Task.Command.Delete;
using TODO_Application.Services.Task.Command.Update;
using TODO_Application.Services.Task.Query.GetList;
using TODO_Persistence.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddCors(options =>
//{
//    options.AddDefaultPolicy(policy =>
//    {
//        policy
//            .WithOrigins(
//                "http://localhost:64308",  // React dev server
//                "https://localhost:64308", // اگه React با HTTPS بالا بیاد
//                "http://localhost:5175",   // API با HTTP
//                "https://localhost:7012"   // API با HTTPS (redirect target)
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseSqlite(connectionString)
);

builder.Services.AddScoped<IDataBaseContext, DataBaseContext>();

builder.Services.AddScoped<ICreateTaskService, CreateTaskService>();
builder.Services.AddScoped<IUpdateTaskService, UpdateTaskService>();
builder.Services.AddScoped<IDeleteTaskService, DeleteTaskService>();
builder.Services.AddScoped<IGetTasksService, GetTasksService>();

// Route constraint
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("ulong", typeof(ULongRouteConstraint));
});

var app = builder.Build();

// Automatically apply database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DataBaseContext>();
    dbContext.Database.Migrate();
}

app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
