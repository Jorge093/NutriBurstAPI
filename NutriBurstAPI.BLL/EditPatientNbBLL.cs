using NutriBurstAPI.DAL.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NutriBurstAPI.DTO;
using System.Xml.XPath;

namespace NutriBurstAPI.BLL
{
    public class EditPatientNbBLL
    {
        private readonly NutriBurstDBContext context;
        public EditPatientNbBLL(NutriBurstDBContext context)
        {
            this.context = context;
        }

        public async Task<ResultadoLLamada> EditPatientNb(PatientsNb request)
        {
            try
            {
                var patient = context.PatientsNb.Where(x => x.PatientsId== request.PatientsId).FirstOrDefault();
                if (patient!=null)
                {
                    patient.FirstName = request.FirstName;
                    patient.LastName = request.LastName;
                    patient.Phone = request.Phone;
                    patient.Email = request.Email;
                    patient.Age = request.Age;
                    patient.Weight = request.Weight;
                    patient.Height = request.Height;
                    patient.BodyMassIndex = request.BodyMassIndex;
                    context.SaveChanges();

                    return new ResultadoLLamada()
                    {
                        Ok = true,
                        RedirectUrl = "/PatientsNb/List"
                    };
                }
                
                return new ResultadoLLamada()
                {
                    Ok = false, ErrorMessage = "No existe un paciente con ese ID",
                };
            }
            catch (Exception ex)
            {
                return new ResultadoLLamada()
                {
                    Ok = false,
                    ErrorMessage = "Ocurrio un error al tratar de guardar el paciente",
                    Exception = $"{ex.Message} - {ex.StackTrace}"
                };
            }
        }
    }
}