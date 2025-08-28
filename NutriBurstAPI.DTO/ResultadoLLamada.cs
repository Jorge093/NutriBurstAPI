using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NutriBurstAPI.DTO
{
    public class ResultadoLLamada
    {
        public bool Ok { get; set; }
        public string ErrorMessage { get; set; }
        public string Exception { get; set; }

        public string RedirectUrl { get; set; }
    }
}
