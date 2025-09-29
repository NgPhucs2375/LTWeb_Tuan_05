using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Tuan_05.Models
{
    public class Employee
    {
        // thuoc tinh 
        public int MaNV { get; set; }
        public string Ten {  get; set; }
        public string Gioitinh { get; set; }
        public string Tinh { get; set; }
        public int Mapg { get; set; }
    }
}