using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using Dapper;
using Microsoft.Extensions.Configuration;


namespace AVLacasa.Persistence.Repositories
{
    public class AdminMasterRepository : GenericRepository, IAdminMasterRepository
    {

        private IConfiguration _configuration;
        private readonly SessionManager _sessionManager;

        public AdminMasterRepository(IConfiguration configuration, SessionManager sessionManager) : base(configuration)
        {
            _configuration = configuration;
            _sessionManager = sessionManager;
        }

        #region Blood Group

        public async Task<int> SaveBloodGroup(BloodGroup_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@BloodGroup", parameters.BloodGroup);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveBloodGroup", queryParameters);
        }

        public async Task<IEnumerable<BloodGroup_Response>> GetBloodGroupList(BloodGroup_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<BloodGroup_Response>("GetBloodGroupList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<BloodGroup_Response?> GetBloodGroupById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<BloodGroup_Response>("GetBloodGroupById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Company Type

        public async Task<int> SaveCompanyType(CompanyType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@CompanyType", parameters.CompanyType.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveCompanyType", queryParameters);
        }

        public async Task<IEnumerable<CompanyType_Response>> GetCompanyTypeList(CompanyType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<CompanyType_Response>("GetCompanyTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<CompanyType_Response?> GetCompanyTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<CompanyType_Response>("GetCompanyTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Gender

        public async Task<int> SaveGender(Gender_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@GenderName", parameters.GenderName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveGender", queryParameters);
        }

        public async Task<IEnumerable<Gender_Response>> GetGenderList(Gender_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Gender_Response>("GetGenderList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Gender_Response?> GetGenderById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Gender_Response>("GetGenderById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Marital Status

        public async Task<int> SaveMaritalStatus(MaritalStatus_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@MaritalStatus", parameters.MaritalStatus.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveMaritalStatus", queryParameters);
        }

        public async Task<IEnumerable<MaritalStatus_Response>> GetMaritalStatusList(MaritalStatus_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<MaritalStatus_Response>("GetMaritalStatusList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<MaritalStatus_Response?> GetMaritalStatusById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<MaritalStatus_Response>("GetMaritalStatusById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region UOM

        public async Task<int> SaveUOM(UOM_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@UOMName", parameters.UOMName.SanitizeValue());
            queryParameters.Add("@UOMDesc", parameters.UOMDesc);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveUOM", queryParameters);
        }

        public async Task<IEnumerable<UOM_Response>> GetUOMList(UOM_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<UOM_Response>("GetUOMList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<UOM_Response?> GetUOMById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<UOM_Response>("GetUOMById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Tax And Gst

        public async Task<int> SaveTaxAndGst(TaxAndGst_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@TaxSlabName", parameters.TaxSlabName.SanitizeValue());
            queryParameters.Add("@GSTRate", parameters.GSTRate);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveTaxAndGst", queryParameters);
        }

        public async Task<IEnumerable<TaxAndGst_Response>> GetTaxAndGstList(TaxAndGst_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<TaxAndGst_Response>("GetTaxAndGstList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<TaxAndGst_Response?> GetTaxAndGstById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<TaxAndGst_Response>("GetTaxAndGstById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Payment Mode

        public async Task<int> SavePaymentMode(PaymentMode_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PaymentModeName", parameters.PaymentModeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePaymentMode", queryParameters);
        }

        public async Task<IEnumerable<PaymentMode_Response>> GetPaymentModeList(PaymentMode_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PaymentMode_Response>("GetPaymentModeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<PaymentMode_Response?> GetPaymentModeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<PaymentMode_Response>("GetPaymentModeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Payment Terms

        public async Task<int> SavePaymentTerms(PaymentTerms_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PaymentTermsName", parameters.PaymentTermsName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePaymentTerms", queryParameters);
        }

        public async Task<IEnumerable<PaymentTerms_Response>> GetPaymentTermsList(PaymentTerms_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PaymentTerms_Response>("GetPaymentTermsList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<PaymentTerms_Response?> GetPaymentTermsById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<PaymentTerms_Response>("GetPaymentTermsById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Customer Categories
        public async Task<int> SaveCustomerCategories(CustomerCategories_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@CategoryTierName", parameters.CategoryTierName.SanitizeValue());
            queryParameters.Add("@DiscountPerct", parameters.DiscountPerct);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveCustomerCategories", queryParameters);
        }

        public async Task<IEnumerable<CustomerCategories_Response>> GetCustomerCategoriesList(CustomerCategories_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<CustomerCategories_Response>("GetCustomerCategoriesList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<CustomerCategories_Response?> GetCustomerCategoriesById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<CustomerCategories_Response>("GetCustomerCategoriesById", queryParameters)).FirstOrDefault();
        }
        #endregion

        #region Customer Grade
        public async Task<int> SaveCustomerGrade(CustomerGrade_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@GradeName", parameters.GradeName.SanitizeValue());
            queryParameters.Add("@FromCreditLimit", parameters.FromCreditLimit);
            queryParameters.Add("@ToCreditLimit", parameters.ToCreditLimit);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveCustomerGrade", queryParameters);
        }

        public async Task<IEnumerable<CustomerGrade_Response>> GetCustomerGradeList(CustomerGrade_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<CustomerGrade_Response>("GetCustomerGradeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<CustomerGrade_Response?> GetCustomerGradeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<CustomerGrade_Response>("GetCustomerGradeById", queryParameters)).FirstOrDefault();
        }
        #endregion

        #region Product Category

        public async Task<int> SaveProductCategory(ProductCategory_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ProductCategoryName", parameters.ProductCategoryName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveProductCategory", queryParameters);
        }

        public async Task<IEnumerable<ProductCategory_Response>> GetProductCategoryList(ProductCategory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ProductCategory_Response>("GetProductCategoryList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<ProductCategory_Response?> GetProductCategoryById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<ProductCategory_Response>("GetProductCategoryById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Discount Configure

        public async Task<int> SaveDiscountConfig(DiscountConfig_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@DiscountType", parameters.DiscountType.SanitizeValue());
            queryParameters.Add("@TradeDiscPerct", parameters.TradeDiscPerct);
            queryParameters.Add("@ProgressiveDiscPerct", parameters.ProgressiveDiscPerct);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveDiscountConfig", queryParameters);
        }

        public async Task<IEnumerable<DiscountConfig_Response>> GetDiscountConfigList(DiscountConfig_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<DiscountConfig_Response>("GetDiscountConfigList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<DiscountConfig_Response?> GetDiscountConfigById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<DiscountConfig_Response>("GetDiscountConfigById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Warehouse

        public async Task<int> SaveWarehouse(Warehouse_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@WarehouseName", parameters.WarehouseName.SanitizeValue());
            queryParameters.Add("@LocationName", parameters.LocationName);
            queryParameters.Add("@SubLocationName", parameters.SubLocationName);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveWarehouse", queryParameters);
        }

        public async Task<IEnumerable<Warehouse_Response>> GetWarehouseList(Warehouse_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Warehouse_Response>("GetWarehouseList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Warehouse_Response?> GetWarehouseById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Warehouse_Response>("GetWarehouseById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Accessory

        public async Task<int> SaveAccessory(Accessory_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@AccessoryName", parameters.AccessoryName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveAccessory", queryParameters);
        }

        public async Task<IEnumerable<Accessory_Response>> GetAccessoryList(Accessory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Accessory_Response>("GetAccessoryList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Accessory_Response?> GetAccessoryById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Accessory_Response>("GetAccessoryById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Priority

        public async Task<int> SavePriority(Priority_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PriorityName", parameters.PriorityName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePriority", queryParameters);
        }

        public async Task<IEnumerable<Priority_Response>> GetPriorityList(Priority_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Priority_Response>("GetPriorityList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Priority_Response?> GetPriorityById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Priority_Response>("GetPriorityById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Product Type

        public async Task<int> SaveProductType(ProductType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ProductTypeName", parameters.ProductTypeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveProductType", queryParameters);
        }

        public async Task<IEnumerable<ProductType_Response>> GetProductTypeList(ProductType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ProductType_Response>("GetProductTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<ProductType_Response?> GetProductTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<ProductType_Response>("GetProductTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Thickness   

        public async Task<int> SaveThickness(Thickness_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ThicknessName", parameters.ThicknessName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveThickness", queryParameters);
        }

        public async Task<IEnumerable<Thickness_Response>> GetThicknessList(Thickness_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Thickness_Response>("GetThicknessList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Thickness_Response?> GetThicknessById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Thickness_Response>("GetThicknessById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Packaging Type   

        public async Task<int> SavePackagingType(PackagingType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PackagingTypeName", parameters.PackagingTypeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePackagingType", queryParameters);
        }

        public async Task<IEnumerable<PackagingType_Response>> GetPackagingTypeList(PackagingType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PackagingType_Response>("GetPackagingTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<PackagingType_Response?> GetPackagingTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<PackagingType_Response>("GetPackagingTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Product   

        public async Task<int> SaveProduct(Product_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ModelNumber", parameters.ModelNumber.SanitizeValue());
            queryParameters.Add("@ProductCategoryId", parameters.ProductCategoryId);
            queryParameters.Add("@ProductTypeId", parameters.ProductTypeId);
            queryParameters.Add("@ThicknessId", parameters.ThicknessId);
            queryParameters.Add("@OverAllSize", parameters.OverAllSize);
            queryParameters.Add("@BowlSize", parameters.BowlSize);
            queryParameters.Add("@HSNCode", parameters.HSNCode);
            queryParameters.Add("@MRP", parameters.MRP);
            queryParameters.Add("@StandardSellPrice", parameters.StandardSellPrice);
            queryParameters.Add("@WeightBox", parameters.WeightBox);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveProduct", queryParameters);
        }

        public async Task<IEnumerable<ProductList_Response>> GetProductList(Product_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ProductList_Response>("GetProductList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<Product_Response?> GetProductById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<Product_Response>("GetProductById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SaveProductAccessory(ProductAccessory_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@AccessoryId", parameters.AccessoryId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveProductAccessory", queryParameters);
        }

        public async Task<IEnumerable<ProductAccessory_Response>> GetProductAccessoryList(ProductAccessory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@ProductId", parameters.ProductId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ProductAccessory_Response>("GetProductAccessoryList", queryParameters);

            return result;
        }

        public async Task<int> SaveProductImage(ProductImage_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@ProductImageFileName", parameters.ProductImageFileName);
            queryParameters.Add("@ProductImageOriginalFileName", parameters.ProductImageOriginalFileName);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveProductImage", queryParameters);
        }

        public async Task<IEnumerable<ProductImage_Response>> GetProductImageList(ProductImage_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@ProductId", parameters.ProductId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ProductImage_Response>("GetProductImageList", queryParameters);

            return result;
        }

        #endregion

        #region Required Qty   

        public async Task<int> SaveRequiredQty(RequiredQty_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@PackagingTypeId", parameters.PackagingTypeId);
            queryParameters.Add("@MinQty", parameters.MinQty);
            queryParameters.Add("@MaxQty", parameters.MaxQty);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveRequiredQty", queryParameters);
        }

        public async Task<IEnumerable<RequiredQty_Response>> GetRequiredQtyList(RequiredQty_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<RequiredQty_Response>("GetRequiredQtyList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<RequiredQty_Response?> GetRequiredQtyById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<RequiredQty_Response>("GetRequiredQtyById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Supplier Type   

        public async Task<int> SaveSupplierType(SupplierType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierTypeName", parameters.SupplierTypeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplierType", queryParameters);
        }

        public async Task<IEnumerable<SupplierType_Response>> GetSupplierTypeList(SupplierType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierType_Response>("GetSupplierTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<SupplierType_Response?> GetSupplierTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<SupplierType_Response>("GetSupplierTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Account Type   

        public async Task<int> SaveAccountType(AccountType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@AccountTypeName", parameters.AccountTypeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveAccountType", queryParameters);
        }

        public async Task<IEnumerable<AccountType_Response>> GetAccountTypeList(AccountType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<AccountType_Response>("GetAccountTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<AccountType_Response?> GetAccountTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<AccountType_Response>("GetAccountTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Nature Business   

        public async Task<int> SaveNatureBusiness(NatureBusiness_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@NatureBusinessName", parameters.NatureBusinessName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveNatureBusiness", queryParameters);
        }

        public async Task<IEnumerable<NatureBusiness_Response>> GetNatureBusinessList(NatureBusiness_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<NatureBusiness_Response>("GetNatureBusinessList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<NatureBusiness_Response?> GetNatureBusinessById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<NatureBusiness_Response>("GetNatureBusinessById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Supplier Material   

        public async Task<int> SaveSupplierMaterial(SupplierMaterial_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@MaterialNumber", parameters.MaterialNumber.SanitizeValue());
            queryParameters.Add("@MaterialName", parameters.MaterialName);
            queryParameters.Add("@ProductCategoryId", parameters.ProductCategoryId);
            queryParameters.Add("@HSNCode", parameters.HSNCode);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplierMaterial", queryParameters);
        }

        public async Task<IEnumerable<SupplierMaterial_Response>> GetSupplierMaterialList(SupplierMaterial_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierMaterial_Response>("GetSupplierMaterialList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<SupplierMaterial_Response?> GetSupplierMaterialById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<SupplierMaterial_Response>("GetSupplierMaterialById", queryParameters)).FirstOrDefault();
        }

        #endregion

        #region Order Type   

        public async Task<int> SaveOrderType(OrderType_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@OrderTypeName", parameters.OrderTypeName.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveOrderType", queryParameters);
        }

        public async Task<IEnumerable<OrderType_Response>> GetOrderTypeList(OrderType_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<OrderType_Response>("GetOrderTypeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<OrderType_Response?> GetOrderTypeById(long Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);
            return (await ListByStoredProcedure<OrderType_Response>("GetOrderTypeById", queryParameters)).FirstOrDefault();
        }

        #endregion
    }
}
