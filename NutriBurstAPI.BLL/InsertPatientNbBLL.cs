using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NutriBurstAPI.DAL.DBContext;
using NutriBurstAPI.DTO;

namespace NutriBurstAPI.BLL
{
    public class InsertPatientNbBLL
    {
        private readonly NutriBurstDBContext context;
        public InsertPatientNbBLL(NutriBurstDBContext context)
        {
            this.context = context;
        }

        public async Task<ResultadoLLamada> InsertPatientNb(PatientsNb request)
        {
            try
            {
                await context.PatientsNb.AddAsync(request);
                context.SaveChanges();
                return new ResultadoLLamada()
                {
                    Ok = true
                };
            }
            catch(Exception ex)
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
