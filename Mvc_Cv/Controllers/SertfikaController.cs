using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mvc_Cv.Models.Entity;
using Mvc_Cv.Repositories;

namespace Mvc_Cv.Controllers
{
    public class SertfikaController : Controller
    {
        // GET: Sertfika
        GenericRepository<TblSertfikalarım> repo = new GenericRepository<TblSertfikalarım>();
        public ActionResult Index()
        {
            var sertfika = repo.List();
            return View(sertfika);
        }
        [HttpGet]
        public ActionResult SerfikaGetir(int id)
        {
            var sertfika = repo.Find(x => x.ID == id);
            ViewBag.d = id;
            return View(sertfika);
        }
        [HttpPost]
        public ActionResult SerfikaGetir(TblSertfikalarım t)
        {
            var sertfika = repo.Find(x => x.ID == t.ID);
            sertfika.Aciklama = t.Aciklama;
            sertfika.Tarih = t.Tarih;
            repo.Update(sertfika);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult YeniSertfika()
        { 
        return View();        
        }
        [HttpPost]
        public ActionResult YeniSertfika (TblSertfikalarım p)
        {
            repo.Add(p);
          
            return RedirectToAction("Index");
        }
        public ActionResult SertfikaSil (int id)
        {
            var sertfika = repo.Find(x => x.ID == id);
            repo.Delete(sertfika);
            return RedirectToAction("Index");
        }
    }
}