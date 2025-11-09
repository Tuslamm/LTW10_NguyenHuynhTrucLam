using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using LTWeb10_Bai1.Models;

namespace LTWeb10_Bai1.Controllers
{
    public class SanPhamsController : Controller
    {
        private QL_BHEntities db = new QL_BHEntities();

        // GET: SanPhams
        public ActionResult Index()
        {
            return View(db.SanPham.ToList());
        }

        // GET: SanPhams/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham SanPham = db.SanPham.Find(id);
            if (SanPham == null)
            {
                return HttpNotFound();
            }
            return View(SanPham);
        }

        // GET: SanPhams/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SanPhams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSP,TenSP,DonGia,HinhAnh,MoTa,SoLuong")] SanPham SanPham)
        {
            if (ModelState.IsValid)
            {
                db.SanPham.Add(SanPham);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(SanPham);
        }

        // GET: SanPhams/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham SanPham = db.SanPham.Find(id);
            if (SanPham == null)
            {
                return HttpNotFound();
            }
            return View(SanPham);
        }

        // POST: SanPhams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSP,TenSP,DonGia,HinhAnh,MoTa,SoLuong")] SanPham SanPham)
        {
            if (ModelState.IsValid)
            {
                db.Entry(SanPham).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(SanPham);
        }

        // GET: SanPhams/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham SanPham = db.SanPham.Find(id);
            if (SanPham == null)
            {
                return HttpNotFound();
            }
            return View(SanPham);
        }

        // POST: SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SanPham SanPham = db.SanPham.Find(id);
            db.SanPham.Remove(SanPham);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
