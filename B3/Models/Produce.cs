using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace B3.Models
{
    public class Produce
    {
        public int IdProduce {  get; set; }
        public string NameProduce { get; set; }
        public string LinkProduce { get; set; }
        public int Gia {  get; set; }
        public string MTProduce { get; set; }

        public string MaLoaiPr { get; set; }
    }
}