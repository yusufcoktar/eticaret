using Microsoft.AspNetCore.Mvc;
using Eticaret.Models;

namespace Eticaret.Controllers
{
    public class HomeController : Controller
    {
        ////başlangıçta verilen
        //public IActionResult Index()
        //{
        //    return View();
        //}
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //public string Index()//metod olarak kullandım
        //{
        //    return "anasayfa";
        //}
        public IActionResult About()
        {
            return View();//bir html sayfası döndürüyor
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public IActionResult Index()
        {
            string filmBasligi = "Film Başlığı";
            string filmAciklamasi = "Film Açıklması";
            string filmYonetmeni = "Film Yönetmeni";
            string[] oyuncular = { "oyuncu 1", "oyuncu 2", "oyuncu 3" };

            //View üzeirdeki değişkenlere atadım bu sayede html sayfası üzerinden böyle şeylere erişebilrim //VİEW OLARAK KULLANDIM
            //ViewBag.FilmBasligi = filmBasligi;
            //ViewBag.FilmAciklamasi = filmAciklamasi;
            //ViewBag.FilmYonetmeni = filmYonetmeni;
            //ViewBag.Oyuncular = oyuncular;
            //return View();

             
            //MODEL OLARAK KULLANDIM
            var m = new Movie();
            m.Title = filmBasligi;
            m.Description = filmAciklamasi;
            m.Directory = filmYonetmeni;
            m.Players = oyuncular;

            return View(m);//parametre olarak m gönderdim bu sayede class üzerinden kullandı yani model olarak
        }
    }
}
