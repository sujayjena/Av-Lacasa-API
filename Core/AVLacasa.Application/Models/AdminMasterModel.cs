using AVLacasa.Domain.Entities;
using AVLacasa.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AVLacasa.Application.Models
{
    #region Blood Group
    public class BloodGroup_Search : BaseSearchEntity
    {
    }

    public class BloodGroup_Request : BaseEntity
    {
        public string? BloodGroup { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BloodGroup_Response : BaseResponseEntity
    {
        public string? BloodGroup { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Company Type

    public class CompanyType_Search : BaseSearchEntity
    {
    }

    public class CompanyType_Request : BaseEntity
    {
        public string? CompanyType { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CompanyType_Response : BaseResponseEntity
    {
        public string? CompanyType { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Gender

    public class Gender_Search : BaseSearchEntity
    {
    }

    public class Gender_Request : BaseEntity
    {
        public string? GenderName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Gender_Response : BaseResponseEntity
    {
        public string? GenderName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Marital Status

    public class MaritalStatus_Search : BaseSearchEntity
    {
    }

    public class MaritalStatus_Request : BaseEntity
    {
        public string? MaritalStatus { get; set; }
        public bool? IsActive { get; set; }
    }

    public class MaritalStatus_Response : BaseResponseEntity
    {
        public string? MaritalStatus { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region UOM

    public class UOM_Search : BaseSearchEntity
    {
    }

    public class UOM_Request : BaseEntity
    {
        public string? UOMName { get; set; }
        public string? UOMDesc { get; set; }
        public bool? IsActive { get; set; }
    }

    public class UOM_Response : BaseResponseEntity
    {
        public string? UOMName { get; set; }
        public string? UOMDesc { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Tax And Gst

    public class TaxAndGst_Search : BaseSearchEntity
    {
    }

    public class TaxAndGst_Request : BaseEntity
    {
        public string? TaxSlabName { get; set; }
        public decimal? GSTRate { get; set; }
        public bool? IsActive { get; set; }
    }

    public class TaxAndGst_Response : BaseResponseEntity
    {
        public string? TaxSlabName { get; set; }
        public decimal? GSTRate { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Payment Mode

    public class PaymentMode_Search : BaseSearchEntity
    {
    }

    public class PaymentMode_Request : BaseEntity
    {
        public string? PaymentModeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class PaymentMode_Response : BaseResponseEntity
    {
        public string? PaymentModeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Payment Terms

    public class PaymentTerms_Search : BaseSearchEntity
    {
    }

    public class PaymentTerms_Request : BaseEntity
    {
        public string? PaymentTermsName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class PaymentTerms_Response : BaseResponseEntity
    {
        public string? PaymentTermsName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Customer Categories
    public class CustomerCategories_Search : BaseSearchEntity
    {
    }

    public class CustomerCategories_Request : BaseEntity
    {
        public string? CategoryTierName { get; set; }
        public decimal? DiscountPerct { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CustomerCategories_Response : BaseResponseEntity
    {
        public string? CategoryTierName { get; set; }
        public decimal? DiscountPerct { get; set; }
        public bool? IsActive { get; set; }
    }
    #endregion

    #region Customer Grade
    public class CustomerGrade_Search : BaseSearchEntity
    {
    }

    public class CustomerGrade_Request : BaseEntity
    {
        public string? GradeName { get; set; }
        public decimal? FromCreditLimit { get; set; }
        public decimal? ToCreditLimit { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CustomerGrade_Response : BaseResponseEntity
    {
        public string? GradeName { get; set; }
        public decimal? FromCreditLimit { get; set; }
        public decimal? ToCreditLimit { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }
    #endregion

    #region Product Category

    public class ProductCategory_Search : BaseSearchEntity
    {
    }

    public class ProductCategory_Request : BaseEntity
    {
        public string? ProductCategoryName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class ProductCategory_Response : BaseResponseEntity
    {
        public string? ProductCategoryName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Discount Configure

    public class DiscountConfig_Search : BaseSearchEntity
    {
    }

    public class DiscountConfig_Request : BaseEntity
    {
        public string? DiscountType { get; set; }
        public decimal? TradeDiscPerct { get; set; }
        public decimal? ProgressiveDiscPerct { get; set; }
        public bool? IsActive { get; set; }
    }

    public class DiscountConfig_Response : BaseResponseEntity
    {
        public string? DiscountType { get; set; }
        public decimal? TradeDiscPerct { get; set; }
        public decimal? ProgressiveDiscPerct { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Warehouse
    public class Warehouse_Search : BaseSearchEntity
    {
    }

    public class Warehouse_Request : BaseEntity
    {
        public string? WarehouseName { get; set; }
        public string? LocationName { get; set; }
        public string? SubLocationName { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Warehouse_Response : BaseResponseEntity
    {
        public string? WarehouseName { get; set; }
        public string? LocationName { get; set; }
        public string? SubLocationName { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }
    #endregion

    #region Accessory

    public class Accessory_Search : BaseSearchEntity
    {
    }

    public class Accessory_Request : BaseEntity
    {
        public string? AccessoryName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Accessory_Response : BaseResponseEntity
    {
        public string? AccessoryName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Priority

    public class Priority_Search : BaseSearchEntity
    {
    }

    public class Priority_Request : BaseEntity
    {
        public string? PriorityName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Priority_Response : BaseResponseEntity
    {
        public string? PriorityName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Product Type

    public class ProductType_Search : BaseSearchEntity
    {
    }

    public class ProductType_Request : BaseEntity
    {
        public string? ProductTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class ProductType_Response : BaseResponseEntity
    {
        public string? ProductTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Thickness

    public class Thickness_Search : BaseSearchEntity
    {
    }

    public class Thickness_Request : BaseEntity
    {
        public string? ThicknessName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Thickness_Response : BaseResponseEntity
    {
        public string? ThicknessName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Packaging Type

    public class PackagingType_Search : BaseSearchEntity
    {
    }

    public class PackagingType_Request : BaseEntity
    {
        public string? PackagingTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class PackagingType_Response : BaseResponseEntity
    {
        public string? PackagingTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Product

    public class Product_Search : BaseSearchEntity
    {
    }

    public class Product_Request : BaseEntity
    {
        public Product_Request()
        {
            productAccessories = new List<ProductAccessory_Request>();
            productImages = new List<ProductImage_Request>();
        }
        public string? ModelNumber{ get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? ThicknessId { get; set; }
        public string? OverAllSize { get; set; }
        public string? BowlSize { get; set; }
        public string? HSNCode { get; set; }
        public decimal? MRP { get; set; }
        public decimal? StandardSellPrice { get; set; }
        public string? WeightBox { get; set; }
        public bool? IsActive { get; set; }
        public List<ProductAccessory_Request>? productAccessories { get; set; }
        public List<ProductImage_Request>? productImages { get; set; }
    }

    public class ProductList_Response : BaseResponseEntity
    {
        public string? ModelNumber { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public int? ProductTypeId { get; set; }
        public string? ProductTypeName { get; set; }
        public int? ThicknessId { get; set; }
        public string? ThicknessName { get; set; }
        public string? OverAllSize { get; set; }
        public string? BowlSize { get; set; }
        public string? HSNCode { get; set; }
        public decimal? MRP { get; set; }
        public decimal? StandardSellPrice { get; set; }
        public string? WeightBox { get; set; }
        public bool? IsActive { get; set; }
    }

    public class Product_Response : BaseResponseEntity
    {
        public string? ModelNumber { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public int? ProductTypeId { get; set; }
        public string? ProductTypeName { get; set; }
        public int? ThicknessId { get; set; }
        public string? ThicknessName { get; set; }
        public string? OverAllSize { get; set; }
        public string? BowlSize { get; set; }
        public string? HSNCode { get; set; }
        public decimal? MRP { get; set; }
        public decimal? StandardSellPrice { get; set; }
        public string? WeightBox { get; set; }
        public bool? IsActive { get; set; }
        public List<ProductAccessory_Response>? productAccessories { get; set; }
        public List<ProductImage_Response>? productImages { get; set; }
    }

    public class ProductAccessory_Search
    {
        public int ProductId { get; set; }
    }

    public class ProductAccessory_Request : BaseEntity
    {
        [JsonIgnore]
        public int? ProductId { get; set; }
        public int? AccessoryId { get; set; }
    }

    public class ProductAccessory_Response : BaseEntity
    {
        public int? ProductId { get; set; }
        public int? AccessoryId { get; set; }
        public string? AccessoryName { get; set; }
    }

    public class ProductImage_Search
    {
        public int ProductId { get; set; }
    }

    public class ProductImage_Request : BaseEntity
    {
        [JsonIgnore]
        public int? ProductId { get; set; }
        public string? ProductImageOriginalFileName { get; set; }

        [JsonIgnore]
        public string? ProductImageFileName { get; set; }
        public string? ProductImage_Base64 { get; set; }
    }

    public class ProductImage_Response : BaseEntity
    {
        public int? ProductId { get; set; }
        public string? ProductImageOriginalFileName { get; set; }
        public string? ProductImageFileName { get; set; }
        public string? ProductImageURL { get; set; }
    }

    #endregion

    #region Required Qty

    public class RequiredQty_Search : BaseSearchEntity
    {
        public int? ProductId { get; set; }
    }

    public class RequiredQty_Request : BaseEntity
    {
        public int? ProductId { get; set; }
        public int? PackagingTypeId { get; set; }
        public decimal? MinQty { get; set; }
        public decimal? MaxQty { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }

    public class RequiredQty_Response : BaseResponseEntity
    {
        public int? ProductId { get; set; }
        public string? ModelNumber { get; set; }
        public int? ProductTypeId { get; set; }
        public string? ProductTypeName { get; set; }
        public int? ThicknessId { get; set; }
        public string? ThicknessName { get; set; }
        public int? PackagingTypeId { get; set; }
        public string? PackagingTypeName { get; set; }
        public decimal? MinQty { get; set; }
        public decimal? MaxQty { get; set; }
        public string? Remarks { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Supplier Type

    public class SupplierType_Search : BaseSearchEntity
    {
    }

    public class SupplierType_Request : BaseEntity
    {
        public string? SupplierTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SupplierType_Response : BaseResponseEntity
    {
        public string? SupplierTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Account Type

    public class AccountType_Search : BaseSearchEntity
    {
    }

    public class AccountType_Request : BaseEntity
    {
        public string? AccountTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class AccountType_Response : BaseResponseEntity
    {
        public string? AccountTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Nature Business

    public class NatureBusiness_Search : BaseSearchEntity
    {
    }

    public class NatureBusiness_Request : BaseEntity
    {
        public string? NatureBusinessName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class NatureBusiness_Response : BaseResponseEntity
    {
        public string? NatureBusinessName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Supplier Material

    public class SupplierMaterial_Search : BaseSearchEntity
    {
    }

    public class SupplierMaterial_Request : BaseEntity
    {
        public string? MaterialNumber { get; set; }
        public string? MaterialName { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? HSNCode { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SupplierMaterial_Response : BaseResponseEntity
    {
       public string? MaterialNumber { get; set; }
        public string? MaterialName { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public string? HSNCode { get; set; } 
        public bool? IsActive { get; set; }
    }
    #endregion

    #region Order Type

    public class OrderType_Search : BaseSearchEntity
    {
    }

    public class OrderType_Request : BaseEntity
    {
        public string? OrderTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    public class OrderType_Response : BaseResponseEntity
    {
        public string? OrderTypeName { get; set; }
        public bool? IsActive { get; set; }
    }

    #endregion
}
