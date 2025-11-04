using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ödevdiziekle.Models;
using ödevdiziekle.Utility;

namespace ödevdiziekle.Controllers
{
    public class DiziTuruController : Controller
    {
        private readonly UygulamaDbContext _uygulamaDbContext;

        public DiziTuruController(UygulamaDbContext context)
        {
            _uygulamaDbContext = context;
        }

        public IActionResult Index()
        {
            List<DiziTuru> objDiziTuruList = _uygulamaDbContext.DiziTurleri.ToList();
            return View(objDiziTuruList);
        }

        public IActionResult Ekle() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(DiziTuru diziTuru)
        {
            if (ModelState.IsValid) {
                _uygulamaDbContext.DiziTurleri.Add(diziTuru);
                _uygulamaDbContext.SaveChanges();
                return RedirectToAction("Index", "DiziTuru");
            }
            return View();
        }

        public IActionResult Guncelle(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            DiziTuru? diziTuruVt = _uygulamaDbContext.DiziTurleri.Find(id);
            if(diziTuruVt == null)
            {
                return NotFound();
            }
            return View();
        }

        [HttpPost]
        public IActionResult Guncelle(DiziTuru diziTuru)
        {
            if (ModelState.IsValid)
            {
                _uygulamaDbContext.DiziTurleri.Update(diziTuru);
                _uygulamaDbContext.SaveChanges();
                return RedirectToAction("Index", "DiziTuru");
            }
            return View();
        }

        public IActionResult Sil(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            DiziTuru? diziTuruVt = _uygulamaDbContext.DiziTurleri.Find(id);
            if (diziTuruVt == null)
            {
                return NotFound();
            }
            return View(diziTuruVt);
        }

        [HttpPost, ActionName("Sil")]
        public IActionResult SilPOST(int? id)
        {
            DiziTuru? diziTuru = _uygulamaDbContext.DiziTurleri.Find(id);
            if (diziTuru == null)
            {
                return NotFound();
            }
             _uygulamaDbContext.DiziTurleri.Remove(diziTuru);
             _uygulamaDbContext.SaveChanges();
             return RedirectToAction("Index", "DiziTuru");
            
        }
    }
}
