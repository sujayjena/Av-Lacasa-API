using AVLacasa.Application.Models;
using AVLacasa.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Application.Interfaces
{
    public interface IAdminMasterRepository
    {
        #region Blood Group

        Task<int> SaveBloodGroup(BloodGroup_Request parameters);
        Task<IEnumerable<BloodGroup_Response>> GetBloodGroupList(BloodGroup_Search parameters);
        Task<BloodGroup_Response?> GetBloodGroupById(long Id);

        #endregion

        #region Company Type

        Task<int> SaveCompanyType(CompanyType_Request parameters);
        Task<IEnumerable<CompanyType_Response>> GetCompanyTypeList(CompanyType_Search parameters);
        Task<CompanyType_Response?> GetCompanyTypeById(long Id);

        #endregion

        #region Gender

        Task<int> SaveGender(Gender_Request parameters);
        Task<IEnumerable<Gender_Response>> GetGenderList(Gender_Search parameters);
        Task<Gender_Response?> GetGenderById(long Id);

        #endregion

        #region Marital Status

        Task<int> SaveMaritalStatus(MaritalStatus_Request parameters);
        Task<IEnumerable<MaritalStatus_Response>> GetMaritalStatusList(MaritalStatus_Search parameters);
        Task<MaritalStatus_Response?> GetMaritalStatusById(long Id);

        #endregion

        #region UOM

        Task<int> SaveUOM(UOM_Request parameters);
        Task<IEnumerable<UOM_Response>> GetUOMList(UOM_Search parameters);
        Task<UOM_Response?> GetUOMById(long Id);
        #endregion

        #region Tax And Gst

        Task<int> SaveTaxAndGst(TaxAndGst_Request parameters);
        Task<IEnumerable<TaxAndGst_Response>> GetTaxAndGstList(TaxAndGst_Search parameters);
        Task<TaxAndGst_Response?> GetTaxAndGstById(long Id);
        #endregion

        #region Payment Mode

        Task<int> SavePaymentMode(PaymentMode_Request parameters);
        Task<IEnumerable<PaymentMode_Response>> GetPaymentModeList(PaymentMode_Search parameters);
        Task<PaymentMode_Response?> GetPaymentModeById(long Id);
        #endregion

        #region Payment Terms
        Task<int> SavePaymentTerms(PaymentTerms_Request parameters);
        Task<IEnumerable<PaymentTerms_Response>> GetPaymentTermsList(PaymentTerms_Search parameters);
        Task<PaymentTerms_Response?> GetPaymentTermsById(long Id);
        #endregion

        #region Customer Categories
        Task<int> SaveCustomerCategories(CustomerCategories_Request parameters);
        Task<IEnumerable<CustomerCategories_Response>> GetCustomerCategoriesList(CustomerCategories_Search parameters);
        Task<CustomerCategories_Response?> GetCustomerCategoriesById(long Id);
        #endregion

        #region Customer Grade
        Task<int> SaveCustomerGrade(CustomerGrade_Request parameters);
        Task<IEnumerable<CustomerGrade_Response>> GetCustomerGradeList(CustomerGrade_Search parameters);
        Task<CustomerGrade_Response?> GetCustomerGradeById(long Id);
        #endregion

        #region Product Category
        Task<int> SaveProductCategory(ProductCategory_Request parameters);
        Task<IEnumerable<ProductCategory_Response>> GetProductCategoryList(ProductCategory_Search parameters);
        Task<ProductCategory_Response?> GetProductCategoryById(long Id);
        #endregion

        #region Discount Configure
        Task<int> SaveDiscountConfig(DiscountConfig_Request parameters);
        Task<IEnumerable<DiscountConfig_Response>> GetDiscountConfigList(DiscountConfig_Search parameters);
        Task<DiscountConfig_Response?> GetDiscountConfigById(long Id);
        #endregion

        #region Warehouse
        Task<int> SaveWarehouse(Warehouse_Request parameters);
        Task<IEnumerable<Warehouse_Response>> GetWarehouseList(Warehouse_Search parameters);
        Task<Warehouse_Response?> GetWarehouseById(long Id);
        #endregion

        #region Accessory
        Task<int> SaveAccessory(Accessory_Request parameters);
        Task<IEnumerable<Accessory_Response>> GetAccessoryList(Accessory_Search parameters);
        Task<Accessory_Response?> GetAccessoryById(long Id);
        #endregion

        #region Priority
        Task<int> SavePriority(Priority_Request parameters);
        Task<IEnumerable<Priority_Response>> GetPriorityList(Priority_Search parameters);
        Task<Priority_Response?> GetPriorityById(long Id);
        #endregion

        #region Product Type
        Task<int> SaveProductType(ProductType_Request parameters);
        Task<IEnumerable<ProductType_Response>> GetProductTypeList(ProductType_Search parameters);
        Task<ProductType_Response?> GetProductTypeById(long Id);
        #endregion

        #region Thickness
        Task<int> SaveThickness(Thickness_Request parameters);
        Task<IEnumerable<Thickness_Response>> GetThicknessList(Thickness_Search parameters);
        Task<Thickness_Response?> GetThicknessById(long Id);
        #endregion

        #region Package Type
        Task<int> SavePackagingType(PackagingType_Request parameters);
        Task<IEnumerable<PackagingType_Response>> GetPackagingTypeList(PackagingType_Search parameters);
        Task<PackagingType_Response?> GetPackagingTypeById(long Id);
        #endregion

        #region Product
        Task<int> SaveProduct(Product_Request parameters);
        Task<IEnumerable<ProductList_Response>> GetProductList(Product_Search parameters);
        Task<Product_Response?> GetProductById(long Id);
        Task<int> SaveProductAccessory(ProductAccessory_Request parameters);
        Task<IEnumerable<ProductAccessory_Response>> GetProductAccessoryList(ProductAccessory_Search parameters);
        Task<int> SaveProductImage(ProductImage_Request parameters);
        Task<IEnumerable<ProductImage_Response>> GetProductImageList(ProductImage_Search parameters);
        #endregion

        #region Required Qty
        Task<int> SaveRequiredQty(RequiredQty_Request parameters);
        Task<IEnumerable<RequiredQty_Response>> GetRequiredQtyList(RequiredQty_Search parameters);
        Task<RequiredQty_Response?> GetRequiredQtyById(long Id);
        #endregion

        #region Supplier Type
        Task<int> SaveSupplierType(SupplierType_Request parameters);
        Task<IEnumerable<SupplierType_Response>> GetSupplierTypeList(SupplierType_Search parameters);
        Task<SupplierType_Response?> GetSupplierTypeById(long Id);
        #endregion

        #region Account Type
        Task<int> SaveAccountType(AccountType_Request parameters);
        Task<IEnumerable<AccountType_Response>> GetAccountTypeList(AccountType_Search parameters);
        Task<AccountType_Response?> GetAccountTypeById(long Id);
        #endregion

        #region Nature Business
        Task<int> SaveNatureBusiness(NatureBusiness_Request parameters);
        Task<IEnumerable<NatureBusiness_Response>> GetNatureBusinessList(NatureBusiness_Search parameters);
        Task<NatureBusiness_Response?> GetNatureBusinessById(long Id);
        #endregion

        #region Supplier Material
        Task<int> SaveSupplierMaterial(SupplierMaterial_Request parameters);
        Task<IEnumerable<SupplierMaterial_Response>> GetSupplierMaterialList(SupplierMaterial_Search parameters);
        Task<SupplierMaterial_Response?> GetSupplierMaterialById(long Id);
        #endregion

        #region Order Type
        Task<int> SaveOrderType(OrderType_Request parameters);
        Task<IEnumerable<OrderType_Response>> GetOrderTypeList(OrderType_Search parameters);
        Task<OrderType_Response?> GetOrderTypeById(long Id);
        #endregion
    }
}
