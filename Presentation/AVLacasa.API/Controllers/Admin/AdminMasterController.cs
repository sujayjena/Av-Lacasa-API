using AVLacasa.Application.Enums;
using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using AVLacasa.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AVLacasa.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminMasterController : CustomBaseController
    {
        private ResponseModel _response;
        private readonly IAdminMasterRepository _adminMasterRepository;
        private IFileManager _fileManager;
        private readonly IConfigRefRepository _configRefRepository;

        public AdminMasterController(IAdminMasterRepository adminMasterRepository, IFileManager fileManager)
        {
            _adminMasterRepository = adminMasterRepository;
            _fileManager = fileManager;

            _response = new ResponseModel();
            _response.IsSuccess = true;
        }

        #region Blood Group

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveBloodGroup(BloodGroup_Request parameters)
        {
            int result = await _adminMasterRepository.SaveBloodGroup(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetBloodGroupList(BloodGroup_Search parameters)
        {
            IEnumerable<BloodGroup_Response> lstObj = await _adminMasterRepository.GetBloodGroupList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetBloodGroupById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetBloodGroupById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Company Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveCompanyType(CompanyType_Request parameters)
        {
            int result = await _adminMasterRepository.SaveCompanyType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCompanyTypeList(CompanyType_Search parameters)
        {
            IEnumerable<CompanyType_Response> lstObj = await _adminMasterRepository.GetCompanyTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCompanyTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetCompanyTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Gender

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveGender(Gender_Request parameters)
        {
            int result = await _adminMasterRepository.SaveGender(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetGenderList(Gender_Search parameters)
        {
            IEnumerable<Gender_Response> lstObj = await _adminMasterRepository.GetGenderList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetGenderById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetGenderById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Marital Status

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveMaritalStatus(MaritalStatus_Request parameters)
        {
            int result = await _adminMasterRepository.SaveMaritalStatus(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetMaritalStatusList(MaritalStatus_Search parameters)
        {
            IEnumerable<MaritalStatus_Response> lstObj = await _adminMasterRepository.GetMaritalStatusList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetMaritalStatusById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetMaritalStatusById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region UOM

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveUOM(UOM_Request parameters)
        {
            int result = await _adminMasterRepository.SaveUOM(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetUOMList(UOM_Search parameters)
        {
            IEnumerable<UOM_Response> lstObj = await _adminMasterRepository.GetUOMList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetUOMById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetUOMById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Tax And Gst

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveTaxAndGst(TaxAndGst_Request parameters)
        {
            int result = await _adminMasterRepository.SaveTaxAndGst(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetTaxAndGstList(TaxAndGst_Search parameters)
        {
            IEnumerable<TaxAndGst_Response> lstObj = await _adminMasterRepository.GetTaxAndGstList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetTaxAndGstById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetTaxAndGstById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Payment Mode

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePaymentMode(PaymentMode_Request parameters)
        {
            int result = await _adminMasterRepository.SavePaymentMode(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPaymentModeList(PaymentMode_Search parameters)
        {
            IEnumerable<PaymentMode_Response> lstObj = await _adminMasterRepository.GetPaymentModeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPaymentModeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetPaymentModeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Payment Terms

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePaymentTerms(PaymentTerms_Request parameters)
        {
            int result = await _adminMasterRepository.SavePaymentTerms(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPaymentTermsList(PaymentTerms_Search parameters)
        {
            IEnumerable<PaymentTerms_Response> lstObj = await _adminMasterRepository.GetPaymentTermsList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPaymentTermsById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetPaymentTermsById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Customer Categories
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveCustomerCategories(CustomerCategories_Request parameters)
        {
            int result = await _adminMasterRepository.SaveCustomerCategories(parameters);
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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCustomerCategoriesList(CustomerCategories_Search parameters)
        {
            IEnumerable<CustomerCategories_Response> lstObj = await _adminMasterRepository.GetCustomerCategoriesList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCustomerCategoriesById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetCustomerCategoriesById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion

        #region Customer Grade
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveCustomerGrade(CustomerGrade_Request parameters)
        {
            int result = await _adminMasterRepository.SaveCustomerGrade(parameters);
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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCustomerGradeList(CustomerGrade_Search parameters)
        {
            IEnumerable<CustomerGrade_Response> lstObj = await _adminMasterRepository.GetCustomerGradeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetCustomerGradeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetCustomerGradeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion

        #region Product Category
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveProductCategory(ProductCategory_Request parameters)
        {
            int result = await _adminMasterRepository.SaveProductCategory(parameters);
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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductCategoryList(ProductCategory_Search parameters)
        {
            IEnumerable<ProductCategory_Response> lstObj = await _adminMasterRepository.GetProductCategoryList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductCategoryById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetProductCategoryById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion

        #region Discount Configure
        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveDiscountConfig(DiscountConfig_Request parameters)
        {
            int result = await _adminMasterRepository.SaveDiscountConfig(parameters);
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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetDiscountConfigList(DiscountConfig_Search parameters)
        {
            IEnumerable<DiscountConfig_Response> lstObj = await _adminMasterRepository.GetDiscountConfigList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetDiscountConfigById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetDiscountConfigById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }
        #endregion

        #region Warehouse

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveWarehouse(Warehouse_Request parameters)
        {
            int result = await _adminMasterRepository.SaveWarehouse(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetWarehouseList(Warehouse_Search parameters)
        {
            IEnumerable<Warehouse_Response> lstObj = await _adminMasterRepository.GetWarehouseList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetWarehouseById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetWarehouseById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Accessory

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveAccessory(Accessory_Request parameters)
        {
            int result = await _adminMasterRepository.SaveAccessory(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetAccessoryList(Accessory_Search parameters)
        {
            IEnumerable<Accessory_Response> lstObj = await _adminMasterRepository.GetAccessoryList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetAccessoryById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetAccessoryById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Priority

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePriority(Priority_Request parameters)
        {
            int result = await _adminMasterRepository.SavePriority(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPriorityList(Priority_Search parameters)
        {
            IEnumerable<Priority_Response> lstObj = await _adminMasterRepository.GetPriorityList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPriorityById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetPriorityById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Product Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveProductType(ProductType_Request parameters)
        {
            int result = await _adminMasterRepository.SaveProductType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductTypeList(ProductType_Search parameters)
        {
            IEnumerable<ProductType_Response> lstObj = await _adminMasterRepository.GetProductTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetProductTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Thickness

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveThickness(Thickness_Request parameters)
        {
            int result = await _adminMasterRepository.SaveThickness(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetThicknessList(Thickness_Search parameters)
        {
            IEnumerable<Thickness_Response> lstObj = await _adminMasterRepository.GetThicknessList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetThicknessById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetThicknessById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Packaging Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SavePackagingType(PackagingType_Request parameters)
        {
            int result = await _adminMasterRepository.SavePackagingType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPackagingTypeList(PackagingType_Search parameters)
        {
            IEnumerable<PackagingType_Response> lstObj = await _adminMasterRepository.GetPackagingTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetPackagingTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetPackagingTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Product

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveProduct(Product_Request parameters)
        {
            int result = await _adminMasterRepository.SaveProduct(parameters);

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
                //Product accessories saving
                if (parameters.productAccessories != null && parameters.productAccessories.Count > 0)
                {
                    foreach (var item in parameters.productAccessories)
                    {
                        item.ProductId = result;
                        await _adminMasterRepository.SaveProductAccessory(item);
                    }
                }

                //Product images saving
                if (parameters.productImages != null && parameters.productImages.Count > 0)
                {
                    foreach (var item in parameters.productImages)
                    {
                        item.ProductId = result;
                        if (item != null && !string.IsNullOrWhiteSpace(item.ProductImage_Base64))
                        {
                            var vUploadFile = _fileManager.UploadDocumentsBase64ToFile(item.ProductImage_Base64, "\\Uploads\\Product\\", item.ProductImageOriginalFileName);

                            if (!string.IsNullOrWhiteSpace(vUploadFile))
                            {
                                item.ProductImageFileName = vUploadFile;
                            }

                            await _adminMasterRepository.SaveProductImage(item);
                        }
                    }
                }

                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductList(Product_Search parameters)
        {
            IEnumerable<ProductList_Response> lstObj = await _adminMasterRepository.GetProductList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetProductById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetProductById(Id);
                if (vResultObj != null)
                {
                    //Get product accessories
                    var vProductAccessories = await _adminMasterRepository.GetProductAccessoryList(new ProductAccessory_Search { ProductId = vResultObj.Id });
                    vResultObj.productAccessories = vProductAccessories.ToList();

                    //Get product images
                    var vProductImages = await _adminMasterRepository.GetProductImageList(new ProductImage_Search { ProductId = vResultObj.Id });
                    vResultObj.productImages = vProductImages.ToList();
                }
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Required Qty

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveRequiredQty(RequiredQty_Request parameters)
        {
            int result = await _adminMasterRepository.SaveRequiredQty(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetRequiredQtyList(RequiredQty_Search parameters)
        {
            IEnumerable<RequiredQty_Response> lstObj = await _adminMasterRepository.GetRequiredQtyList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetRequiredQtyById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetRequiredQtyById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Supplier Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveSupplierType(SupplierType_Request parameters)
        {
            int result = await _adminMasterRepository.SaveSupplierType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierTypeList(SupplierType_Search parameters)
        {
            IEnumerable<SupplierType_Response> lstObj = await _adminMasterRepository.GetSupplierTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetSupplierTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Account Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveAccountType(AccountType_Request parameters)
        {
            int result = await _adminMasterRepository.SaveAccountType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetAccountTypeList(AccountType_Search parameters)
        {
            IEnumerable<AccountType_Response> lstObj = await _adminMasterRepository.GetAccountTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetAccountTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetAccountTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Nature Business

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveNatureBusiness(NatureBusiness_Request parameters)
        {
            int result = await _adminMasterRepository.SaveNatureBusiness(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetNatureBusinessList(NatureBusiness_Search parameters)
        {
            IEnumerable<NatureBusiness_Response> lstObj = await _adminMasterRepository.GetNatureBusinessList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetNatureBusinessById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetNatureBusinessById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Supplier Material

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveSupplierMaterial(SupplierMaterial_Request parameters)
        {
            int result = await _adminMasterRepository.SaveSupplierMaterial(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierMaterialList(SupplierMaterial_Search parameters)
        {
            IEnumerable<SupplierMaterial_Response> lstObj = await _adminMasterRepository.GetSupplierMaterialList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetSupplierMaterialById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetSupplierMaterialById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion

        #region Order Type

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> SaveOrderType(OrderType_Request parameters)
        {
            int result = await _adminMasterRepository.SaveOrderType(parameters);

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
                if (parameters.Id > 0)
                {
                    _response.Message = "Record updated successfully";
                }
                else
                {
                    _response.Message = "Record details saved successfully";
                }
            }

            _response.Id = result;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetOrderTypeList(OrderType_Search parameters)
        {
            IEnumerable<OrderType_Response> lstObj = await _adminMasterRepository.GetOrderTypeList(parameters);
            _response.Data = lstObj.ToList();
            _response.Total = parameters.Total;
            return _response;
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ResponseModel> GetOrderTypeById(long Id)
        {
            if (Id <= 0)
            {
                _response.Message = "Id is required";
            }
            else
            {
                var vResultObj = await _adminMasterRepository.GetOrderTypeById(Id);
                _response.Data = vResultObj;
            }
            return _response;
        }

        #endregion
    }
}
