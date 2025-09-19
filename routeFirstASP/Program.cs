namespace routeFirstASP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //builder.Services.AddControllers();
            builder.Services.AddControllersWithViews();
            var app = builder.Build();
            app.UseStaticFiles();

            ////you can not make 2 default segments%
            //app.MapGet("/", () => "Hello World!");//default

            //app.MapGet("/Dalia", () => "Hello Dalia!");//static segment

            //app.MapGet("/{name}/{age}", async (context) =>
            //{
            //    var Name = context.GetRouteValue("name");
            //    var Age = context.GetRouteValue("age");
            //    await context.Response.WriteAsync($"hello {Name}, your age {Age}");
            //});//dynamic segment

            //app.MapGet("/welcome{name}", async (context) =>
            //{
            //    //var Name = context.GetRouteValue("name");
            //    //await context.Response.WriteAsync($"hello {Name}, how are you?");

            //    await context.Response.WriteAsync($"hello {context.Request.RouteValues["name"]}, how are you?");
            //});//mixed segment

            //for controller
            //Movies/GetMovie/10
            //app.MapControllerRoute(name: "Default", pattern: "{controller}/{action}/{id?}",
            //    //constraints: new { id = new IntRouteConstraint() });
            //    defaults: new { controller = "Movies", Action = "Index" },
            //    //defaults: new { controller = "Movies", Action = "Index" }, //id=null
            //    constraints: new { id = @"\d{2}" });

            //app.MapControllerRoute(name: "Default", pattern: "{controller}/{action}/{id:regex(^\\d{{2}}$)?}",//exactlly 2 digits
            //    defaults: new { controller = "Movies", Action = "Index" });


            //app.MapControllerRoute(name: "Default", pattern: "{controller=Movies}/{action=Index}/{id:regex(^\\d{{2}}$)?}/{name:alpha?}",  //exactlly 2 digits
            //    defaults: new { controller = "Movies", Action = "Index" });
            ////it will take controller movies and action index by default if you don't provide it
            ////controller= Movies is different from controller=Movies

            //to send id and name as a query string 
            ///Movies/GetMovie?id=10&name=film
            app.MapControllerRoute(name: "Default", pattern: "{controller=Home}/{action=Index}",
                defaults: new { controller = "Home", Action = "Index" });

            //app.MapControllerRoute(name: "Default", pattern: "{Controller}/{Action}");

            app.Run();
        }
    }
}

/*
 *    baseUrl / Movies / GetMovies:
        1 - //app.MapGet("/{name}/{age}", async (context) =>
        {
                var Name = context.GetRouteValue("name");
                var Age = context.GetRouteValue("age");
                await context.Response.WriteAsync($"hello {Name}, your age {Age}");
            });//dynamic segment
            2 - app.MapControllerRoute(name: "Default", pattern: "{Controller}/{Action}");

            return 1
 * 
 *     1 - app.MapGet("/", () => "Hello World!");//default
            2 - app.MapControllerRoute(name: "Default", pattern: "{controller}/{action}/{id?}",
            constraints: new { id = new IntRouteConstraint() });
        defaults: new { controller = "Movies", Action = "Index" },
              constraints: new { id = @"\d{2}" });

            return 1 by defult
        else return 1 or 2 by defualt
 * 
 */