using AVLacasa.Application.Enums;
using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using AVLacasa.Persistence.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;

namespace AVLacasa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageCustomerController : CustomBaseController
    {
        private ResponseModel _response;
        private IFileManager _fileManager;

        private readonly IManageCustomerRepository _customerRepository;
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IBillingAddressRepository _billingAddressRepository;
        private readonly IShippingAddressRepository _shippingAddressRepository;

        public ManageCustomerController(IFileManager fileManager, IManageCustomerRepository customerRepository, IContactDetailRepository contactDetailRepository, IBillingAddressRepository billingAddressRepository, IShippingAddressRepository shippingAddressRepository)
        {
            _fileManager = fileManager;
            _customerRepository = customerRepository;
            _contactDetailRepository = contactDetailRepository;
            _billingAddressRepository = billingAddressRepository;
            _shippingAddressRepository = shippingAddressRepository;

            _response = new ResponseModel();
            _response.IsSuccess = true;

        }

        #region Customer 

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveCustomer(Customer_Request parameters)
        {
            //Pan Image Upload
            if(parameters.IsPan == true)
            {
                if (parameters != null && !string.IsNullOrWhiteSpace(parameters.PanCardImage_Base64))
                {
                    var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.PanCardImage_Base64, "\\Uploads\\Customer\\", parameters.PanCardOriginalFileName);

                    if (!string.IsNullOrWhiteSpace(vUploadFile))
                    {
                        parameters.PanCardImageFileName = vUploadFile;
                    }
                }
            }

            //GST Image Upload
            if (parameters.IsGST == true)
            {
                if (parameters != null && !string.IsNullOrWhiteSpace(parameters.GSTImage_Base64))
                {
                    var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.GSTImage_Base64, "\\Uploads\\Customer\\", parameters.GSTImageOriginalFileName);

                    if (!string.IsNullOrWhiteSpace(vUploadFile))
                    {
                        parameters.GSTImageFileName = vUploadFile;
                    }
                }
            }

            int result = await _customerRepository.SaveCustomer(parameters);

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
                parameters.ContactDetail.RefId = result;
                parameters.ContactDetail.RefType = "Customer";
                parameters.ContactDetail.IsDefault = true;

                parameters.BillingDetail.RefId = result;
                parameters.BillingDetail.RefType = "Customer";
                parameters.BillingDetail.IsDefault = true;

                //Contact Detail
                if (!string.IsNullOrWhiteSpace(parameters.ContactDetail.ContactPerson))
                {
                    // Pan Image Upload
                    if (parameters.ContactDetail.IsContactPan == true)
                    {
                        if (parameters! != null && !string.IsNullOrWhiteSpace(parameters.ContactDetail.PanCardImage_Base64))
                        {
                            var vUploadFile_PanCard = _fileManager.UploadDocumentsBase64ToFile(parameters.ContactDetail.PanCardImage_Base64, "\\Uploads\\Customer\\", parameters.ContactDetail.PanCardOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile_PanCard))
                            {
                                parameters.ContactDetail.PanCardImageFileName = vUploadFile_PanCard;
                            }
                        }
                    }

                    // Aadhar Card Image Upload
                    if (parameters.ContactDetail.IsContactAadhar == true)
                    {
                        if (parameters! != null && !string.IsNullOrWhiteSpace(parameters.ContactDetail.AadharCardImage_Base64))
                        {
                            var vUploadFile_AadharCardImage = _fileManager.UploadDocumentsBase64ToFile(parameters.ContactDetail.AadharCardImage_Base64, "\\Uploads\\Customer\\", parameters.ContactDetail.AadharCardOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile_AadharCardImage))
                            {
                                parameters.ContactDetail.AadharCardImageFileName = vUploadFile_AadharCardImage;
                            }
                        }
                    }

                    int resultContact = await _contactDetailRepository.SaveContactDetail(parameters.ContactDetail);
                }

                //Billing Detail
                if (!string.IsNullOrWhiteSpace(parameters.BillingDetail.BillingAddress))
                {
                    int resultAddressDetail = await _billingAddressRepository.SaveBillingAddress(parameters.BillingDetail);
                }

                //Shipping Detail
                foreach (var shippingDetail in parameters.ShippingDetail)
                {
                    if (!string.IsNullOrWhiteSpace(shippingDetail.ShippingAddress))
                    {
                        shippingDetail.RefId = result;
                        shippingDetail.RefType = "Customer";
                        shippingDetail.IsDefault = true;

                        int resultAddressDetail = await _shippingAddressRepository.SaveShippingAddress(shippingDetail);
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
        public async Task<ResponseModel> GetCustomerList(Customer_Search parameters)
        {
            var objList = await _customerRepository.GetCustomerList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCustomerById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _customerRepository.GetCustomerById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Quotation 
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveQuotation(Quotation_Request parameters)
        {
            int result = await _customerRepository.SaveQuotation(parameters);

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
                if (parameters.Id == 0)
                {
                    _response.Message = "Record Submitted successfully";
                }
                else
                {
                    _response.Message = "Record Updated successfully";
                }

                if(parameters.QuotationProducts != null && parameters.QuotationProducts.Count > 0)
                {
                    foreach (var product in parameters.QuotationProducts)
                    {
                        product.QuotationId = result;
                        int resultProduct = await _customerRepository.SaveQuotationProduct(product);
                    }
                }
            }

            _response.Id = result;
            return _response;

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetQuotationList(Quotation_Search parameters)
        {
            var objList = await _customerRepository.GetQuotationList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetQuotationById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _customerRepository.GetQuotationById(Id);
                if(vResultObj != null)
                {
                    var vQuotationProducts = await _customerRepository.GetQuotationProductById(vResultObj.Id);
                    vResultObj.QuotationProducts = vQuotationProducts.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> QuotationApproveNReject(Quotation_ApproveNReject parameters)
        {
            if (parameters.Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                int results = await _customerRepository.QuotationApproveNReject(parameters);

                if (results == (int)SaveOperationEnums.NoRecordExists)
                {
                    _response.Message = "No record exists";
                }
                else if (results == (int)SaveOperationEnums.ReocrdExists)
                {
                    _response.Message = "Record already exists";
                }
                else if (results == (int)SaveOperationEnums.NoResult)
                {
                    _response.Message = "Something went wrong, please try again";
                }
                else
                {
                    if(parameters.StatusId == 3)
                        _response.Message = "Quotation Rejected successfully";
                    else if (parameters.StatusId == 2)
                        _response.Message = "Quotation Approved successfully";
                }
            }

            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetQuotationApprovalHistoryById(QuotationApprovalHistory_Search parameters)
        {
            IEnumerable<QuotationApprovalHistory_Response> lstQuotations = await _customerRepository.GetQuotationApprovalHistoryById(parameters);
            _response.Data = lstQuotations.ToList();
            _response.Total = parameters.Total;
            return _response;
        }
        #endregion

        #region Scheme 
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveScheme(Scheme_Request parameters)
        {
            if (parameters.SchemeCategory == 0)
            {
                _response.IsSuccess = false;
                _response.Message = "Scheme Category is required.";
                return _response;
            }

            int result = await _customerRepository.SaveScheme(parameters);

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
        public async Task<ResponseModel> GetSchemeList(Scheme_Search parameters)
        {
            var objList = await _customerRepository.GetSchemeList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSchemeById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _customerRepository.GetSchemeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion
    }
}
