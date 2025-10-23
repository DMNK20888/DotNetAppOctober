using Microsoft.VisualBasic;

var builder = WebApplication.CreateBuilder(args);

// const string MyAllowedOrigins = "_myAllowedOrigins";
var allowedOrigins = builder.Configuration.GetValue<string>("allowedOrigins")!.Split(",");

// Add services to the container.
builder.Services.AddRazorPages(); //might not want this

// Added to add the controllers to the builder services
builder.Services.AddControllers();

// Cors setup for specific allowed origins
builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(
            policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCors();

// Commented out, because HTTPS is not required currently
// app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// Required line to link the controller and API endpoints to the running code in Program.cs
app.MapControllers();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
