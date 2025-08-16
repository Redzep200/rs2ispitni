using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Model
{
    public class TransakcijaLogModel
    {
        public int LogId { get; set; }
        public string StaraVrijednost { get; set; }
        public string NovaVrijednost { get; set; }
        public DateTime VrijemePromjene { get; set; }
        public int UserId { get; set; }
    }
}
