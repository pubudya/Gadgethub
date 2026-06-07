using GadgetHubAPI.Services;
using GadgetHubAPI.Data;

var builder = WebApplication.CreateBuilder(args);

try
{
    Console.WriteLine("Starting GadgetHub API initialization...");
    
    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    // Removed Swagger configuration

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll",
            builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
    });

    // Add database connection
    builder.Services.AddScoped<DatabaseService>();
    builder.Services.AddScoped<DatabaseInitializer>();
    Console.WriteLine("Database service registered.");

    // Add business services
    builder.Services.AddScoped<QuotationService>();
    builder.Services.AddScoped<CustomerService>();
    builder.Services.AddScoped<DistributorService>();
    builder.Services.AddScoped<OrderService>();
    builder.Services.AddScoped<NotificationService>();
    builder.Services.AddScoped<ProductService>();
    builder.Services.AddScoped<CartService>();
    builder.Services.AddScoped<FileUploadService>();
    Console.WriteLine("Business services registered.");

    var app = builder.Build();
    Console.WriteLine("Application built successfully.");

    // Test database connection
    using (var scope = app.Services.CreateScope())
    {
        var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        var dbInitialized = await databaseInitializer.InitializeDatabaseAsync();
        
        if (!dbInitialized)
        {
            Console.WriteLine("WARNING: Database connection failed or tables not found.");
            Console.WriteLine("Please ensure:");
            Console.WriteLine("1. SQL Server is running");
            Console.WriteLine("2. Database 'GadgetHubDB' exists");
            Console.WriteLine("3. Database tables are created using the script in Database/GadgetHub_Database.sql");
        }
    }

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // Removed Swagger configuration
        Console.WriteLine("Development environment configured.");
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowAll");
    app.UseAuthorization();

    // Enable static files only for wwwroot directory
    app.UseStaticFiles();

    // Map controllers
    app.MapControllers();
    Console.WriteLine("Controllers mapped.");

    // Add a root endpoint for the API
    app.MapGet("/", () => new
    {
        message = "GadgetHub API is running",
        version = "1.0.0",
        endpoints = new
        {
            health = "/api/health",
            auth = "/api/auth",
            customer = "/api/customer",
            distributor = "/api/distributor",
            product = "/api/product",
            cart = "/api/cart",
            order = "/api/order",
            quotation = "/api/quotation",
            notification = "/api/notification"
        },
        documentation = "Use /api/health to check API status"
    });

    // Add error handling middleware
    app.Use(async (context, next) =>
    {
        try
        {
            await next();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("An error occurred.");
        }
    });

    Console.WriteLine("Starting GadgetHub API...");
    Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
    Console.WriteLine($"URLs: {string.Join(", ", app.Urls)}");

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to start application: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
} 