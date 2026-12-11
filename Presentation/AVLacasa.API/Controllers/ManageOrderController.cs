using AVLacasa.Application.Enums;
using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AVLacasa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageOrderController : CustomBaseController
    {
        private ResponseModel _response;
        private IFileManager _fileManager;

        private readonly IManageOrderRepository _manageOrderRepository;
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IBillingAddressRepository _billingAddressRepository;
        private readonly IShippingAddressRepository _shippingAddressRepository;

        public ManageOrderController(IFileManager fileManager, IManageOrderRepository manageOrderRepository, IContactDetailRepository contactDetailRepository, IBillingAddressRepository billingAddressRepository, IShippingAddressRepository shippingAddressRepository)
        {
            _fileManager = fileManager;
            _manageOrderRepository = manageOrderRepository;
            _contactDetailRepository = contactDetailRepository;
            _billingAddressRepository = billingAddressRepository;
            _shippingAddressRepository = shippingAddressRepository;

            _response = new ResponseModel();
            _response.IsSuccess = true;

        }

        #region Order 
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveOrder(Order_Request parameters)
        {
            // Attachment Upload
            if (parameters! != null && !string.IsNullOrWhiteSpace(parameters.Attachment_Base64))
            {
                var vUploadFile_Attachment = _fileManager.UploadDocumentsBase64ToFile(parameters.Attachment_Base64, "\\Uploads\\Order\\", parameters.AttachmentOriginalFileName);

                if (!string.IsNullOrWhiteSpace(vUploadFile_Attachment))
                {
                    parameters.AttachmentFileName = vUploadFile_Attachment;
                }
            }

            int result = await _manageOrderRepository.SaveOrder(parameters);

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
                if (parameters.OrderProducts != null && parameters.OrderProducts.Count > 0)
                {
                    foreach (var product in parameters.OrderProducts)
                    {
                        product.OrderId = result;
                        int resultProduct = await _manageOrderRepository.SaveOrderProduct(product);
                    }
                }

                if (parameters.Id == 0)
                {
                    _response.Message = "Record Submitted successfully";
                }
                else
                {
                    _response.Message = "Record Updated successfully";
                }
            }

            _response.Id = result;
            return _response;

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetOrderList(Order_Search parameters)
        {
            var objList = await _manageOrderRepository.GetOrderList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetOrderById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageOrderRepository.GetOrderById(Id);
                if (vResultObj != null)
                {
                    var vOrderProducts = await _manageOrderRepository.GetOrderProductById(vResultObj.Id);
                    vResultObj.OrderProducts = vOrderProducts.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion
    }
}
