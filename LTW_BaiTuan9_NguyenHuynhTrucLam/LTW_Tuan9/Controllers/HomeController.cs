using LTW_Tuan9.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW_Tuan9.Controllers
{
    public class HomeController : Controller
    {
        QL_BanSachEntities db = new QL_BanSachEntities();
        public ActionResult Index()
        {
            var model = db.Sach.ToList();
            return View(model);
        }
        public PartialViewResult DSMenu_ChuDe()
        {
            List<ChuDe> dsCD = db.ChuDe.Take(10).ToList();
            return PartialView(dsCD);
        }
        public PartialViewResult DSMenu_NXB()
        {
            List<NhaXuatBan> dsNXB = db.NhaXuatBan.Take(10).ToList();
            return PartialView(dsNXB);
        }
    
        public ActionResult DetailsSach(int id)
        {
            var sach = db.Sach.FirstOrDefault(s => s.MaSach == id);
            if (sach == null)
                return HttpNotFound();

            var cungChuDe = db.Sach.Where(s => s.MaChuDe == sach.MaChuDe && s.MaSach != id).ToList();

           
            var cungNXB = db.Sach.Where(s => s.MaNXB == sach.MaNXB && s.MaSach != id).ToList();

     
            ViewBag.CungChuDe = cungChuDe;
            ViewBag.CungNXB = cungNXB;

            return View(sach);
        }
    }
}