using EasyNetQ.ChannelDispatcher;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Services.Database
{
    public class TransakcijaLog
    {
        [Key]
        public int LogId { get; set; }
        public string StaraVrijednost { get; set; }
        public string NovaVrijednost { get; set; } = null!;
        public DateTime VrijemePromjene { get; set; }
        public virtual User User { get; set; } = null!;
        public int UserId { get; set; }
    }
}
