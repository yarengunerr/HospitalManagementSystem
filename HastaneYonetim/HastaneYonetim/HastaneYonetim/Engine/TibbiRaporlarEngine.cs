using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine
{
    public class TibbiRaporlarEngine
    {
        public int RaporId { get; set; }
        public int HastaId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string RaporIcerigi { get; set; }
        public DateTime RaporTarihi { get; set; }
    }
}
