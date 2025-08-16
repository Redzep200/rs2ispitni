using EasyNetQ.ChannelDispatcher;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Services.Database
{
    public class Transakcija
    {
        [Key]
        public int TransakcijaID { get; set; }
        public virtual User User { get; set; } = null!;
        public int UserID { get; set; }
        public decimal Iznos { get; set; }
        public DateTime DatumTransakcije { get; set; }
        public string Opis { get; set; } = null!;
        public int KategorijaId { get; set; }
        public virtual KategorijaTransakcije KategorijaTransakcije { get; set; } = null!;
    }
}
