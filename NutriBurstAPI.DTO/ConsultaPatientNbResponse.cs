using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NutriBurstAPI.DTO
{
    public class ConsultaPatientNbResponse : ResultadoLLamada
    {
        public ConsultaPatientNbResponse()
        {
            patients = new List<PatientsNb>();
        }
        public List<PatientsNb> patients { get; set; }
    }
}
