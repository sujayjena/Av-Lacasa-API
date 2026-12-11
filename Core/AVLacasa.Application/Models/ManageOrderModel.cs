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
    #region Order
    public class Order_Search : BaseSearchEntity
    {
        public int? StatusId { get; set; }
    }
    public class Order_Request : BaseEntity
    {
        public Order_Request()
        {
            OrderProducts = new List<OrderProduct_Request>();
        }
        public int? SupplierId { get; set; }
        public string? SalesExecutive { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? ReferenceNo { get; set; }
        public int? OrderTypeId { get; set; }
        public decimal? SubTotal { get; set; }

        [DefaultValue(false)]
        public bool? IsFreight { get; set; }
        public decimal? FreightCharge { get; set; }

        [DefaultValue(false)]
        public bool? IsInsurance { get; set; }
        public decimal? InsuranceAmt { get; set; }
        public int? Tax1Id { get; set; }
        public decimal? TaxValue1 { get; set; }
        public int? Tax2Id { get; set; }
        public decimal? TaxValue2 { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? Total { get; set; }

        [DefaultValue("")]
        public string? AttachmentOriginalFileName { get; set; }

        [JsonIgnore]
        public string? AttachmentFileName { get; set; }

        [DefaultValue("")]
        public string? Attachment_Base64 { get; set; }

        [DefaultValue(1)]
        public int? StatusId { get; set; }
        public List<OrderProduct_Request> OrderProducts { get; set; }
    }
    public class OrderList_Response : BaseResponseEntity
    {
        public string? OrderNo { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? ReferenceNo { get; set; }
        public decimal? TotalQty { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }
    public class Order_Response : BaseResponseEntity
    {
        public Order_Response()
        {
            OrderProducts = new List<OrderProduct_Response>();
        }
        public string? SalesExecutive { get; set; }
        public string? OrderNo { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string? MobileNumber { get; set; }
        public string? BillingAddress { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }
        public int? StateId { get; set; }
        public string? StateName { get; set; }
        public int? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public string? PinCode { get; set; }
        public string? ReferenceNo { get; set; }
        public int? OrderTypeId { get; set; }
        public string? OrderTypeName { get; set; }
        public decimal? SubTotal { get; set; }
        public bool? IsFreight { get; set; }
        public decimal? FreightCharge { get; set; }
        public bool? IsInsurance { get; set; }
        public decimal? InsuranceAmt { get; set; }
        public int? Tax1Id { get; set; }
        public string? TaxName1 { get; set; }
        public decimal? TaxValue1 { get; set; }
        public int? Tax2Id { get; set; }
        public string? TaxName2 { get; set; }
        public decimal? TaxValue2 { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? Total { get; set; }
        public string? AttachmentOriginalFileName { get; set; }
        public string? AttachmentFileName { get; set; }
        public string? AttachmentURL { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public List<OrderProduct_Response> OrderProducts { get; set; }
    }

    public class OrderProduct_Request : BaseEntity
    {
        [JsonIgnore]
        public int? OrderId { get; set; }
        public int? ProductCategoryId { get; set; }
        public int? ProductId { get; set; }
        public int? PackagingTypeId { get; set; }
        public decimal? OrderQty { get; set; }

        [DefaultValue(false)]
        public bool? IsPriority { get; set; }
        public decimal? PriorityQty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public int? StatusId { get; set; }
    }
    public class OrderProduct_Response : BaseResponseEntity
    {
        [JsonIgnore]
        public int? OrderId { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public int? ProductId { get; set; }
        public string? ModelNumber { get; set; }
        public string? BowlSize { get; set; }
        public int? ThicknessId { get; set; }
        public string? ThicknessName { get; set; }
        public int? PackagingTypeId { get; set; }
        public string? PackagingTypeName { get; set; }
        public decimal? OrderQty { get; set; }
        public bool? IsPriority { get; set; }
        public decimal? PriorityQty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }
    #endregion
}
