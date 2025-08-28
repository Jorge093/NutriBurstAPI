using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NutriBurstAPI.BLL;
using NutriBurstAPI.DAL;
using NutriBurstAPI.DTO;

namespace NutriBurstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsNbController : ControllerBase
    {
        private readonly IServiceProvider serviceProvider;
        public PatientsNbController(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        //****************************************************************************************

        //<<<< INSERT PATIENT >>>>


        [HttpPost]
        public async Task<IActionResult> Post(PatientsNb model)
        {
            var bll = serviceProvider.GetRequiredService<InsertPatientNbBLL>();
            return new JsonResult(await bll.InsertPatientNb(model));
        }
        //****************************************************************************************


        //****************************************************************************************
        
        //<<<< EDIT PATIENT >>>>


        [HttpPost, Route("Edit")]
        public async Task<IActionResult> Put(PatientsNb model)
        {
            var bll = serviceProvider.GetRequiredService<EditPatientNbBLL>();
            return new JsonResult(await bll.EditPatientNb(model));
        }
        //****************************************************************************************
    }
}
