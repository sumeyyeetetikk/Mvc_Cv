using Mvc_Cv.Models.Entity;
using Mvc_Cv.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace Mvc_Cv.Controllers
{
    public class YetenekController : Controller
    {
        // GET: Yetenek
        GenericRepository<TblYetenenklerim> repo = new GenericRepository<TblYetenenklerim>();

    
        public ActionResult Index()
        {
            var yetenekler = repo.List();
            return View(yetenekler);

        }
        [HttpGet]
        public ActionResult YeniYetenek()

            {
            return View(); 
        }
        [HttpPost]
        public ActionResult YeniYetenek(TblYetenenklerim p)

        {
            repo.Add(p);
            return RedirectToAction("Index");
        }
        public ActionResult YetenekSil(int id)

        {
            var yetenek = repo.Find(x => x.ID == id);
            repo.Delete(yetenek);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult YetenekDüzenle(int id)
        {
            var yetenek = repo.Find(x => x.ID == id);
            return View(yetenek);
        }
        [HttpPost]
        public ActionResult YetenekDüzenle(TblYetenenklerim t)
        {
            var y = repo.Find(x => x.ID == t.ID);
            y.Yetenek = t.Yetenek;
            y.Oran = t.Oran;
            repo.Update(y);
            return RedirectToAction("Index");
        }
    }
}