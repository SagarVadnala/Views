namespace Views
{
    public class Program
    {
        public static void Main(string[] args)
        {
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

            //if one middleware is dependent on another middleware, then the dependent middleware should be
            //                                                      registered 1st and then the dependent one

            app.UseHttpsRedirection(); // used to HHTP to HTTPS redirect
            app.UseRouting(); // register routing

            app.UseAuthorization(); // protect my rout from unauthorized access

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=employee}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run(); // always last line as it will skip all teh dependancy after it.
        }
    }
}
