using AVLacasa.Application.Enums;
using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using AVLacasa.Persistence.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AVLacasa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageSupplierController : CustomBaseController
    {
        private ResponseModel _response;
        private IFileManager _fileManager;

        private readonly IManageSupplierRepository _manageSupplierRepository;
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IBillingAddressRepository _billingAddressRepository;
        private readonly IShippingAddressRepository _shippingAddressRepository;

        public ManageSupplierController(IFileManager fileManager, IManageSupplierRepository manageSupplierRepository, IContactDetailRepository contactDetailRepository, IBillingAddressRepository billingAddressRepository, IShippingAddressRepository shippingAddressRepository)
        {
            _fileManager = fileManager;
            _manageSupplierRepository = manageSupplierRepository;
            _contactDetailRepository = contactDetailRepository;
            _billingAddressRepository = billingAddressRepository;
            _shippingAddressRepository = shippingAddressRepository;

            _response = new ResponseModel();
            _response.IsSuccess = true;

        }

        #region Supplier 

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveSupplier(Supplier_Request parameters)
        {
            //Supplier - GST Image Upload
            if (parameters != null && !string.IsNullOrWhiteSpace(parameters.SupplierGST_Base64))
            {
                var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.SupplierGST_Base64, "\\Uploads\\Supplier\\", parameters.GSTOriginalFileName);

                if (!string.IsNullOrWhiteSpace(vUploadFile))
                {
                    parameters.GSTFileName = vUploadFile;
                }
            }

            //Valid Taxation - Pan Image Upload
            if (parameters.IsPanAvailable == true)
            {
                if (parameters != null && !string.IsNullOrWhiteSpace(parameters.Pan_Base64))
                {
                    var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.Pan_Base64, "\\Uploads\\Supplier\\", parameters.PanOriginalFileName);
                    if (!string.IsNullOrWhiteSpace(vUploadFile))
                    {
                        parameters.PanFileName = vUploadFile;
                    }
                }
            }

            //Valid Taxation - GST Image Upload
            if (parameters.IsGSTRegister == true)
            {
                if (parameters != null && !string.IsNullOrWhiteSpace(parameters.GST_Base64))
                {
                    var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.GST_Base64, "\\Uploads\\Supplier\\", parameters.GSTOriginalFileName);

                    if (!string.IsNullOrWhiteSpace(vUploadFile))
                    {
                        parameters.GSTFileName = vUploadFile;
                    }
                }
            }

            int result = await _manageSupplierRepository.SaveSupplier(parameters);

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
                //Billing Detail
                if (!string.IsNullOrWhiteSpace(parameters.BillingDetail.BillingAddress))
                {
                    parameters.BillingDetail.RefId = result;
                    parameters.BillingDetail.RefType = "Supplier";
                    parameters.BillingDetail.IsDefault = true;

                    int resultAddressDetail = await _billingAddressRepository.SaveBillingAddress(parameters.BillingDetail);
                }

                //Shipping Detail
                if (!string.IsNullOrWhiteSpace(parameters.ShippingDetail.ShippingAddress))
                {
                    parameters.BillingDetail.RefId = result;
                    parameters.BillingDetail.RefType = "Supplier";
                    parameters.BillingDetail.IsDefault = true;

                    int resultAddressDetail = await _shippingAddressRepository.SaveShippingAddress(parameters.ShippingDetail);
                }

                //IncorporationImage
                if (parameters.IncorporationImage.Count > 0)
                {
                    foreach (var item in parameters.IncorporationImage)
                    {
                        item.SupplierId = result;
                        item.RefType = "Incorporation";

                        if (item != null && !string.IsNullOrWhiteSpace(item.Image_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.Image_Base64, "\\Uploads\\Supplier\\", item.ImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ImageFileName = vUploadFile;
                            }

                            await _manageSupplierRepository.SaveSupplierImage(item);
                        }
                    }
                }

                //UdyamImage
                if (parameters.UdyamImage.Count > 0)
                {
                    foreach (var item in parameters.UdyamImage)
                    {
                        item.SupplierId = result;
                        item.RefType = "Udyam";

                        if (item != null && !string.IsNullOrWhiteSpace(item.Image_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.Image_Base64, "\\Uploads\\Supplier\\", item.ImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ImageFileName = vUploadFile;
                            }

                            await _manageSupplierRepository.SaveSupplierImage(item);
                        }
                    }
                }

                //AuthorizationCertImage
                if (parameters.AuthorizationCertImage.Count > 0)
                {
                    foreach (var item in parameters.AuthorizationCertImage)
                    {
                        item.SupplierId = result;
                        item.RefType = "AuthorizationCert";

                        if (item != null && !string.IsNullOrWhiteSpace(item.Image_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.Image_Base64, "\\Uploads\\Supplier\\", item.ImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ImageFileName = vUploadFile;
                            }

                            await _manageSupplierRepository.SaveSupplierImage(item);
                        }
                    }
                }

                //Directors
                if (!string.IsNullOrWhiteSpace(parameters.Directors.DirectorName))
                {
                    parameters.Directors.SupplierId = result;

                    int resultDirectors = await _manageSupplierRepository.SaveSupplierDirectors(parameters.Directors);
                }

                //OtherTaxImage
                if (parameters.OtherTaxImage.Count > 0)
                {
                    foreach (var item in parameters.OtherTaxImage)
                    {
                        item.SupplierId = result;
                        item.RefType = "OtherTax";

                        if (item != null && !string.IsNullOrWhiteSpace(item.Image_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.Image_Base64, "\\Uploads\\Supplier\\", item.ImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ImageFileName = vUploadFile;
                            }

                            await _manageSupplierRepository.SaveSupplierImage(item);
                        }
                    }
                }

                //Bank
                if (!string.IsNullOrWhiteSpace(parameters.BankDetails.AccountHolderName))
                {
                    parameters.BankDetails.SupplierId = result;
                    if (parameters.BankDetails != null && !string.IsNullOrWhiteSpace(parameters.BankDetails.Image_Base64))
                    {
                        var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.BankDetails.Image_Base64, "\\Uploads\\Supplier\\BankDetails\\", parameters.BankDetails.ImageOriginalFileName);

                        if (!string.IsNullOrWhiteSpace(vUploadFile))
                        {
                            parameters.BankDetails.ImageFileName = vUploadFile;
                        }
                    }

                    int resultBank = await _manageSupplierRepository.SaveSupplierBank(parameters.BankDetails);
                }

                //HandwrittenImage
                if (parameters.HandwrittenImage.Count > 0)
                {
                    foreach (var item in parameters.HandwrittenImage)
                    {
                        item.SupplierId = result;
                        item.RefType = "Handwritten";

                        if (item != null && !string.IsNullOrWhiteSpace(item.Image_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.Image_Base64, "\\Uploads\\Supplier\\", item.ImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ImageFileName = vUploadFile;
                            }

                            await _manageSupplierRepository.SaveSupplierImage(item);
                        }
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
        public async Task<ResponseModel> GetSupplierList(Supplier_Search parameters)
        {
            var objList = await _manageSupplierRepository.GetSupplierList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageSupplierRepository.GetSupplierById(Id);
                if ((vResultObj != null))
                {
                    //Get IncorporationImage
                    var vIncorporationImage = await _manageSupplierRepository.GetSupplierImageList(new SupplierImage_Search { SupplierId = vResultObj.Id, RefType = "Incorporation" });
                    vResultObj.IncorporationImage = vIncorporationImage.ToList();

                    //Get UdyamImage
                    var vUdyamImage = await _manageSupplierRepository.GetSupplierImageList(new SupplierImage_Search { SupplierId = vResultObj.Id, RefType = "Udyam" });
                    vResultObj.UdyamImage = vUdyamImage.ToList();

                    //Get AuthorizationCertImage
                    var vAuthorizationCertImage = await _manageSupplierRepository.GetSupplierImageList(new SupplierImage_Search { SupplierId = vResultObj.Id, RefType = "AuthorizationCert" });
                    vResultObj.AuthorizationCertImage = vAuthorizationCertImage.ToList();

                    //Get OtherTaxImage
                    var vOtherTaxImage = await _manageSupplierRepository.GetSupplierImageList(new SupplierImage_Search { SupplierId = vResultObj.Id, RefType = "OtherTax" });
                    vResultObj.OtherTaxImage = vOtherTaxImage.ToList();

                    //Get HandwrittenImage
                    var vHandwrittenImage = await _manageSupplierRepository.GetSupplierImageList(new SupplierImage_Search { SupplierId = vResultObj.Id, RefType = "Handwritten" });
                    vResultObj.HandwrittenImage = vHandwrittenImage.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }

        //Supplier Directors
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveSupplierDirectors(SupplierDirectors_Request parameters)
        {
            int result = await _manageSupplierRepository.SaveSupplierDirectors(parameters);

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
        public async Task<ResponseModel> GetSupplierDirectorsList(SupplierDirectors_Search parameters)
        {
            var objList = await _manageSupplierRepository.GetSupplierDirectorsList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierDirectorsById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageSupplierRepository.GetSupplierDirectorsById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        //Supplier Bank
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveSupplierBank(SupplierBank_Request parameters)
        {
            //Bank - Passbook/cheque Image Upload
            if (parameters != null && !string.IsNullOrWhiteSpace(parameters.Image_Base64))
            {
                var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(parameters.Image_Base64, "\\Uploads\\Supplier\\BankDetails\\", parameters.ImageOriginalFileName);

                if (!string.IsNullOrWhiteSpace(vUploadFile))
                {
                    parameters.ImageFileName = vUploadFile;
                }
            }

            int result = await _manageSupplierRepository.SaveSupplierBank(parameters);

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
        public async Task<ResponseModel> GetSupplierBankList(SupplierBank_Search parameters)
        {
            var objList = await _manageSupplierRepository.GetSupplierBankList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierBankById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageSupplierRepository.GetSupplierBankById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion

        #region Purchase Enquiry 
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePurchaseEnquiry(PurchaseEnquiry_Request parameters)
        {
            int result = await _manageSupplierRepository.SavePurchaseEnquiry(parameters);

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
                if (parameters.PurchaseEnquiryProducts != null && parameters.PurchaseEnquiryProducts.Count > 0)
                {
                    foreach (var product in parameters.PurchaseEnquiryProducts)
                    {
                        product.PurchaseEnquiryId = result;
                        int resultProduct = await _manageSupplierRepository.SavePurchaseEnquiryProduct(product);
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
        public async Task<ResponseModel> GetPurchaseEnquiryList(PurchaseEnquiry_Search parameters)
        {
            var objList = await _manageSupplierRepository.GetPurchaseEnquiryList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPurchaseEnquiryById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageSupplierRepository.GetPurchaseEnquiryById(Id);
                if (vResultObj != null)
                {
                    var vPurchaseEnquiryProducts = await _manageSupplierRepository.GetPurchaseEnquiryProductById(vResultObj.Id);
                    vResultObj.PurchaseEnquiryProducts = vPurchaseEnquiryProducts.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> PurchaseEnquiryApproveNReject(PurchaseEnquiry_ApproveNReject parameters)
        {
            if (parameters.Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                int results = await _manageSupplierRepository.PurchaseEnquiryApproveNReject(parameters);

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
                    if (parameters.StatusId == 3)
                    {
                        _response.Message = "Purchase Enquiry Rejected successfully";
                    }
                    else if (parameters.StatusId == 2)
                    {
                        _response.Message = "Purchase Enquiry Approved successfully";
                    }
                }
            }

            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPurchaseEnquiryApprovalHistoryById(PurchaseEnquiryApprovalHistory_Search parameters)
        {
            IEnumerable<PurchaseEnquiryApprovalHistory_Response> lstPurchaseEnquirys = await _manageSupplierRepository.GetPurchaseEnquiryApprovalHistoryById(parameters);
            _response.Data = lstPurchaseEnquirys.ToList();
            _response.Total = parameters.Total;
            return _response;
        }
        #endregion

        #region Purchase Order 
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePurchaseOrder(PurchaseOrder_Request parameters)
        {
            int result = await _manageSupplierRepository.SavePurchaseOrder(parameters);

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
                if (parameters.PurchaseOrderProducts != null && parameters.PurchaseOrderProducts.Count > 0)
                {
                    foreach (var product in parameters.PurchaseOrderProducts)
                    {
                        product.PurchaseOrderId = result;
                        int resultProduct = await _manageSupplierRepository.SavePurchaseOrderProduct(product);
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
        public async Task<ResponseModel> GetPurchaseOrderList(PurchaseOrder_Search parameters)
        {
            var objList = await _manageSupplierRepository.GetPurchaseOrderList(parameters);
            _response.Data = objList.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPurchaseOrderById(int Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _manageSupplierRepository.GetPurchaseOrderById(Id);
                if (vResultObj != null)
                {
                    var vPurchaseOrderProducts = await _manageSupplierRepository.GetPurchaseOrderProductById(vResultObj.Id);
                    vResultObj.PurchaseOrderProducts = vPurchaseOrderProducts.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion
    }
}
