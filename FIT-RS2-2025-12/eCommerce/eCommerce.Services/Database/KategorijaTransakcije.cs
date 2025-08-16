using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Services.Database
{
    public class KategorijaTransakcije
    {
        [Key]
        public int KategorijaId { get; set; }
        public string Tip { get; set; } = null!;
        public string ImeKategorije { get; set; } = null!;
    }
}
