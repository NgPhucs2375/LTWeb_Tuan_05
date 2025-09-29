using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb_Tuan_05.Models;

namespace LTWeb_Tuan_05.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        DuLieu csdl = new DuLieu();
        public ActionResult HienThiNhanVien()
        {
            List<Employee> ds = csdl.dsNV;
            return View(ds);
        }

        public ActionResult HienThiPhongBan()
        {
            List<Phong> p = csdl.dsPB;
            return View(p);
        }

        public ActionResult HienThiDSNVtheoP(int maPhong)
        {
            //loc dsnv thuoc phong ban co ma = maphong 
            List<Employee> ds = csdl.dsNV.Where(nv => nv.Mapg == maPhong).ToList();
            // truyen ve View (có thẻ dùng lại view của HienThiNhanVien)
            return View("HienThiNhanVien",ds);
        }

        public ActionResult ChiTiet(int id)
        {
            var phong = csdl.dsPB.FirstOrDefault(p => p.MaPhong == id);
            
            // đếm số nhân viên thuộc phòng này
            int soNV = csdl.dsNV.Count(nv => nv.Mapg == id);

            ViewBag.SoNhanVien = soNV;
            return View(phong);

        }
    }
}