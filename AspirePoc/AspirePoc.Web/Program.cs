using AspirePoc.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorPages();

// Register HttpClient for API calls
builder.Services.AddHttpClient<ClienteService>(client =>
{
    // 'api' is resolved via Aspire service discovery
    client.BaseAddress = new Uri("http://api");
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
