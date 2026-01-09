using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.Models
{
    public class TreninkClenaKlubu
    {
        public int TreninkId { get; set; }
        public int ClenKlubuId { get; set; }
        public int Body { get; set; }

        public TreninkClenaKlubu(int treninkId, int clenKlubuId, int body)
        {
            TreninkId = treninkId;
            ClenKlubuId = clenKlubuId;
            Body = body;
        }
    }
}
