using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Model
{
    internal class TransakcijaModel
    {
        public int TransakcijaID { get; set; }
        public int UserID { get; set; }
        public decimal Iznos { get; set; }
        public DateTime DatumTransakcije { get; set; }
        public string Opis { get; set; }
        public int KategorijaId { get; set; }
    }
}
