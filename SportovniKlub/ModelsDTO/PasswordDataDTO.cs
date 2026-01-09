using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportovniKlub.ModelsDTO
{
    public class PasswordDataDTO
    {
        public string Hash { get; set; }
        public string Salt { get; set; }
    }
}
