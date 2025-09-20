using InvoiceSystem.Web.Services;
using InvoiceSystem.Web.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpClient<IInvoiceService, InvoiceService>(client =>
{
    // Configure base address - this should point to your API Gateway
    client.BaseAddress = new Uri("https://localhost:5000/"); // API Gateway URL
    client.Timeout = TimeSpan.FromSeconds(30);
});

//builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddLogging();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
