using AVLacasa.Application.Enums;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AVLacasa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingAddressController : CustomBaseController
    {
        private ResponseModel _response;
        private readonly IBillingAddressRepository _billingAddressRepository;

        public BillingAddressController(IBillingAddressRepository billingAddressRepository)
        {
            _billingAddressRepository = billingAddressRepository;

            _response = new ResponseModel();
            _response.IsSuccess = true;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveBillingAddress(BillingAddress_Request parameters)
        {
            int result = await _billingAddressRepository.SaveBillingAddress(parameters);

            if (result == (int)SaveOperationEnums.NoRecordExists)
            {
                _response.Message = "No record exists";
            }
            else if (result == (int)SaveOperationEnums.ReocrdExists)
            {
                _response.Message = "Record already exists";
            }
            else if (result == (int)SaveOperationEnums.NoResult)
            {
                _response.Message = "Something went wrong, please try again";
            }
            else
            {
                _response.Message = "Record details saved sucessfully";
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetBillingAddressList(BillingAddress_Search parameters)
        {
            var objList = await _billingAddressRepository.GetBillingAddressList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetBillingAddressById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _billingAddressRepository.GetBillingAddressById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
    }
}
