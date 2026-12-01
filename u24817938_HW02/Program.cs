var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//Layer 1: Creating the basic MVC layout 
//L1.4 Make 'Home' view the default webpage when program runs
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=FoodBridge}/{action=Home}/{id?}"); //Replace 'Home' controller with 'FoodBridge' controller 
                                                             //In action, refer to 'Listing' IActionResult
                                                             //change nav bar location of home page to the home controller in view/shared/_layout 
app.Run();
