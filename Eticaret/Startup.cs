using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Eticaret
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();//bu sayede MVS mimarisi eklenmiþ olur 
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();//baþlangýçta vardý//gelen talepleri yönlendirmeye yarar 

            app.UseEndpoints(endpoints =>
            {
                //en baþta verilmiþ olan 
                //endpoints.MapGet("/", async context =>
                //{
                //    await context.Response.WriteAsync("Hello World!");
                //});
                

                /////////////////
                //kendi tanýmladýklarým//bu dayedde istek yollamýþ oluyoruz 
               // endpoints.MapControllerRoute
               // (name: "movieList",
               // pattern: "movies/list",//url nin sonun ekelenecek ki çalýþsýn
               // defaults: new { controller = "Movies", action = "List" });//hangi controllera gideceðini söylüyor, hangi metodu çalýþtýracaðýný söylüyor

               // endpoints.MapControllerRoute
               // (name: "movieDetails",
               // pattern: "movies/detalis",
               // defaults: new { controller = "Movies", action = "Detalis" });

               // endpoints.MapControllerRoute
               //(name: "home",
               //pattern: "",
               //defaults: new { controller = "Home", action = "Index" });

               // endpoints.MapControllerRoute
               //(name: "about",
               //pattern: "about",
               //defaults: new { controller = "Home", action = "About" });
                /////////üstekilerin yerine geçen genel bir tane yazmak istersem 
                endpoints.MapControllerRoute
                (name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"//bu sayede baþlatýnca urlnin yanýna önce controler sonra metodun adýný yazarsak çalýþýr// buradaki gibi baþlangýç deðeri verilebilir
                    );//id kýsmýný üç parametreli olsun diye yaptým iki olmasýný istorsam koymam yanýna ? koydum zorunlu olmasýn diye



            });
        }
    }
}
