using TwitchBotAnalytics.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();  // MOVER AQUÍ

// Add MongoDB services
builder.Services.AddSingleton<MongoDbService>();
builder.Services.AddScoped<KpiService>();

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build(); // DESPUÉS DE ESTO NO SE PUEDEN AGREGAR MÁS SERVICIOS

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        Console.WriteLine("=== GLOBAL EXCEPTION HANDLER ===");
        Console.WriteLine($"Unhandled exception occurred at: {DateTime.Now}");

        context.Response.StatusCode = 500;
        context.Response.ContentType = "text/html";

        await context.Response.WriteAsync("<h1>Application Error</h1><p>The application encountered an error. Please try again.</p>");
    });
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.MapGet("/", context =>
{
    context.Response.Redirect("/dashboard");
    return Task.CompletedTask;
});

app.Run();