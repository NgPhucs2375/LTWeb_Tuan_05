using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LTWeb_Tuan_05.Models
{
    public class DuLieu
    {
        //thuoc tinh
        static string strcon = "Data Source = A110PC12; database = QL_NhanSu;User ID = sa; Password = 123123";
        SqlConnection con = new SqlConnection(strcon);
        public List<Employee> dsNV = new List<Employee>();
        public List<Phong> dsPB = new List<Phong>();
        //pt khoi tao
        public DuLieu()
        {
            ThietLap_DSNV();
            ThietLap_DSPB();
        }
        public void ThietLap_DSPB()
        {
            // truy van ban phong ban 
            // // tao du lieu cho dnah sach phong ban 
            SqlDataAdapter da = new SqlDataAdapter("select * from PhongBan", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            // ket qua thuc hien
            foreach (DataRow dr in dt.Rows)
            {
                var pb = new Phong();
                pb.MaPhong = int.Parse(dr["DepId"].ToString());
                pb.TenPhong = dr["NamePhong"].ToString();

                dsPB.Add(pb);
            }
        }
        public void ThietLap_DSNV()
        {
            // cau truy van select
            // // tao du lieu cho danh sach nhan vien
            SqlDataAdapter da = new SqlDataAdapter("select * from Employee", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            //ket qua thuc hien
            foreach (DataRow dr in dt.Rows)
            {
                var em = new Employee();
                em.MaNV = int.Parse(dr["Id"].ToString());
                em.Ten = dr["Names"].ToString();
                em.Gioitinh = dr["Gender"].ToString();
                em.Tinh = dr["City"].ToString();
                em.Mapg = (int)dr["DepId"];

                dsNV.Add(em);
            }
        }

        public Phong ChiTietPhongBan(int maPhong)
        {
            Phong ctphong = new Phong();
            string loivao = String.Format("Select * from Phong where DepId = {0}", maPhong);
            SqlDataAdapter da = new SqlDataAdapter(loivao, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            ctphong.MaPhong = int.Parse(dt.Rows[0]["DepId"].ToString());
            ctphong.TenPhong = dt.Rows[0]["NamePhong"].ToString();

            return ctphong;
        }




    }
}