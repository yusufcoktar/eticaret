using Eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Eticaret.Controllers
{
    //controllers
    public class MoviesController : Controller
    {
        ////başta verilen action metodu
        //public IActionResult Index()
        //{
        //    return View();
        //}


        ////kendi oluştuduğum action metodları
        //public string List()
        //{
        //    return "Film listesi";
        //}
        //public string Detalis()
        //{
        //    return "Film Detayı";
        //}

        /////geri dönüş değeri html sayfası olan metodlara çeviriyorum
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult List()
        {
            var filmListesi = new List<Movie>()
            {
                new Movie { Title = "Film 1",Description="Açıklama 1",Directory="Yönetmen 1", Players=new string[] { "oyuncu 1","oyuncu 2" } },
                new Movie { Title = "Film 2",Description="Açıklama 2",Directory="Yönetmen 2", Players=new string[] { "oyuncu 1","oyuncu 2" } },
                new Movie { Title = "Film 3",Description="Açıklama 3",Directory="Yönetmen 3", Players=new string[] { "oyuncu 1","oyuncu 2" } }

            };



            return View("Movies",filmListesi);//viewe paranetre verdim bu sayede 'MoviesController' altında "Movies" adındaki dosyaya gider yani Movies.cshtml,ve filmListesnide verdim parametre olarak
        }
        public string Details()
        {
            return "Film detayı"; 
        }

    }
}
