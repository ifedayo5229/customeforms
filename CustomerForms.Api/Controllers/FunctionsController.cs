using CustomerForms.API.RequestModels;
using CustomerForms.Core.Dtos;
using CustomerForms.Core.Interfaces.Managers;
using CustomerForms.Core.Managers;
using CustomerForms.Core.Models;
using CustomerForms.Core.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerForms.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FunctionsController : ControllerBase
    {
        private readonly IFunctionManager functionManager;
        public FunctionsController(IFunctionManager _functionManager)
        {
           this. functionManager = _functionManager;
        }
        [HttpGet()]
        public async Task<IActionResult> Get()
        {
            var result = await functionManager.GetFunctions();
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = result
            });
        }
        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] FunctionVM model)
        {
            model.Validate();

            var department = new FunctionDto().Assign(model);

            department = await functionManager.Create(department);
            return Ok(ResponseModel<FunctionDto>.IsSuccessful(department, "Successful"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            return Ok(new ResponseModel<object>
            {
                RequestSuccessful = true,
                ResponseCode = ResponseCodes.Successful,
                ResponseData = await functionManager.GetById(id)
            });
        }
    }
}
