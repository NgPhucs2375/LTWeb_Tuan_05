using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using B3.Models;

namespace B3.Controllers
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

        Data db = new Data();
        public ActionResult ShowListItemProduce() 
        { 
            List<ItemProduce> lp = db.dsLoai;
            return View(lp);
        }

           public ActionResult ShowListProduce(int maLoai)
        {
            // lọc sản phẩm theo loại được chọn
            List<Produce> ds = db.dsProduce.Where(p => p.MaLoaiPr == maLoai.ToString()).ToList();
            return View(ds);
        }

        public ActionResult ShowListDepenProduce(int maLoai)
        {
            // lọc sản phẩm theo loại được chọn
            List<Produce> ds = db.dsProduce.Where(p => p.MaLoaiPr == maLoai.ToString()).ToList();
            return View(ds);
        }

        public ActionResult Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                ViewBag.Total = 0;
                return View(new List<Produce>());
            }

            var key = db.dsProduce.Where(pr => pr.NameProduce.Contains(keyword)).ToList();
            ViewBag.Total = key.Count;
            return View(key);
        } 
    }
}