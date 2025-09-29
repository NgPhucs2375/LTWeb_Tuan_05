using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace B3.Models
{
    public class Data
    {
        static string strcon = "Data Source = MSI; database = QL_DTDD1;User ID = sa; Password = 123123";
        SqlConnection con = new SqlConnection(strcon);
        public List<Produce> dsProduce = new List<Produce>();
        public List<ItemProduce> dsLoai = new List<ItemProduce>();
        //pt khoi tao

        public Data()
        {
            ThietLap_DSProduce();
            ThietLap_DSItemProduce();
        }
        public void ThietLap_DSProduce()
        {
            // truy van ban phong ban 
            // // tao du lieu cho dnah sach phong ban 
            SqlDataAdapter da = new SqlDataAdapter("select * from SanPham", con);
            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);
            // ket qua thuc hien
            foreach (System.Data.DataRow dr in dt.Rows)
            {
                var pr = new Produce();
                pr.IdProduce = int.Parse(dr["MaSP"].ToString());
                pr.NameProduce = dr["TenSP"].ToString();
                pr.LinkProduce = dr["DuongDan"].ToString();
                pr.Gia = int.Parse(dr["Gia"].ToString());
                pr.MTProduce = dr["Mota"].ToString();
                pr.MaLoaiPr = dr["MaLoai"].ToString();

                dsProduce.Add(pr);
            }
        }

        public void ThietLap_DSItemProduce()
        {
            // truy van ban phong ban 
            // // tao du lieu cho dnah sach phong ban 
            SqlDataAdapter da = new SqlDataAdapter("select * from Loai", con);
            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);
            // ket qua thuc hien
            foreach (System.Data.DataRow dr in dt.Rows)
            {
                var lp = new ItemProduce();
                lp.MaItemProduce = int.Parse(dr["MaLoai"].ToString());
                lp.TenItemProduce = dr["TenLoai"].ToString();
                dsLoai.Add(lp);
            }
        }
    }
}