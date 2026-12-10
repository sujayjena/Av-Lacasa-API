using AVLacasa.Domain.Entities;
using AVLacasa.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AVLacasa.Application.Models
{
    #region Supplier
    public class Supplier_Request : BaseEntity
    {
        public Supplier_Request()
        {
            BillingDetail = new BillingAddress_Request();
            ShippingDetail = new ShippingAddress_Request();
            IncorporationImage = new List<SupplierImage_Request>();
            UdyamImage = new List<SupplierImage_Request>();
            AuthorizationCertImage = new List<SupplierImage_Request>();
            Directors = new SupplierDirectors_Request();
            OtherTaxImage = new List<SupplierImage_Request>();
            BankDetails = new SupplierBank_Request();
            HandwrittenImage = new List<SupplierImage_Request>();
        }
        public string? SupplierName { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? MobileNumber { get; set; }
        public string? AlternatePhone { get; set; }
        public string? EmailId { get; set; }
        public int? SupplierTypeId { get; set; }
        public string? SupplierGSTNo { get; set; }
        public string? CompanyWebsite { get; set; }

        [DefaultValue("")]
        public string? SupplierGSTOriginalFileName { get; set; }

        [JsonIgnore]
        public string? SupplierGSTFileName { get; set; }

        [DefaultValue("")]
        public string? SupplierGST_Base64 { get; set; }

        [DefaultValue(false)]
        public bool? IsShippingSameBilling { get; set; }

        [DefaultValue(false)]
        public bool? IsMicro { get; set; }

        [DefaultValue(false)]
        public bool? IsSmallScale { get; set; }

        [DefaultValue(false)]
        public bool? IsMediumScale { get; set; }

        [DefaultValue(false)]
        public bool? IsLargeScale { get; set; }

        [DefaultValue(false)]
        public bool? IsMSME { get; set; }
        public int? NatureBusinessId { get; set; }
        public DateTime? AgentValidity { get; set; }
        public string? AnnualTurnOver { get; set; }
        public string? ProductDesc { get; set; }
        public string? PaymentClearancePeriod { get; set; }
        public int? PaymentModeId { get; set; }

        [DefaultValue(false)]
        public bool? IsGSTRegister { get; set; }
        public string? GSTNumber { get; set; }

        [DefaultValue("")]
        public string? GSTOriginalFileName { get; set; }

        [JsonIgnore]
        public string? GSTFileName { get; set; }

        [DefaultValue("")]
        public string? GST_Base64 { get; set; }

        [DefaultValue(false)]
        public bool? IsPanAvailable { get; set; }
        public string? PanNumber { get; set; }

        [DefaultValue("")]
        public string? PanOriginalFileName { get; set; }

        [JsonIgnore]
        public string? PanFileName { get; set; }

        [DefaultValue("")]
        public string? Pan_Base64 { get; set; }
        public string? TanNo { get; set; }
        public string? IECNo { get; set; }
        public string? ServiceTaxNo { get; set; }
        public string? AuthorizedSignatoryName { get; set; }
        public string? Designation { get; set; }
        public DateTime? DeclarationDate { get; set; }
        public bool? IsActive { get; set; }

        public BillingAddress_Request BillingDetail { get; set; }
        public ShippingAddress_Request ShippingDetail { get; set; }
        public List<SupplierImage_Request> IncorporationImage { get; set; }
        public List<SupplierImage_Request> UdyamImage { get; set; }
        public List<SupplierImage_Request> AuthorizationCertImage { get; set; }
        public SupplierDirectors_Request Directors { get; set; }
        public List<SupplierImage_Request> OtherTaxImage { get; set; }
        public SupplierBank_Request BankDetails { get; set; }
        public List<SupplierImage_Request> HandwrittenImage { get; set; }
    }
    public class Supplier_Search : BaseSearchEntity
    {
    }
    public class SupplierList_Response : BaseResponseEntity
    {
        public string? SupplierCode { get; set; }
        public string? SupplierName { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailId { get; set; }
        public string? SupplierGSTNo { get; set; }
        public bool? IsActive { get; set; }
    }
    public class Supplier_Response : BaseResponseEntity
    {
        public Supplier_Response()
        {
            IncorporationImage = new List<SupplierImage_Response>();
            UdyamImage = new List<SupplierImage_Response>();
            AuthorizationCertImage = new List<SupplierImage_Response>();
            OtherTaxImage = new List<SupplierImage_Response>();
            HandwrittenImage = new List<SupplierImage_Response>();
        }
        public string? SupplierCode { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? MobileNumber { get; set; }
        public string? AlternatePhone { get; set; }
        public string? EmailId { get; set; }
        public int? SupplierTypeId { get; set; }
        public string? SupplierTypeName { get; set; }
        public string? SupplierGSTNo { get; set; }
        public string? CompanyWebsite { get; set; }
        public string? SupplierGSTOriginalFileName { get; set; }
        public string? SupplierGSTFileName { get; set; }
        public string? SupplierGSTURL { get; set; }
        public bool? IsShippingSameBilling { get; set; }
        public bool? IsMicro { get; set; }
        public bool? IsSmallScale { get; set; }
        public bool? IsMediumScale { get; set; }
        public bool? IsLargeScale { get; set; }
        public bool? IsMSME { get; set; }
        public int? NatureBusinessId { get; set; }
        public string? NatureBusinessName { get; set; }
        public DateTime? AgentValidity { get; set; }
        public string? AnnualTurnOver { get; set; }
        public string? ProductDesc { get; set; }
        public string? PaymentClearancePeriod { get; set; }
        public int? PaymentModeId { get; set; }
        public string? PaymentModeName { get; set; }
        public bool? IsGSTRegister { get; set; }
        public string? GSTNumber { get; set; }
        public string? GSTOriginalFileName { get; set; }
        public string? GSTFileName { get; set; }
        public string? GSTURL { get; set; }
        public bool? IsPanAvailable { get; set; }
        public string? PanNumber { get; set; }
        public string? PanOriginalFileName { get; set; }
        public string? PanFileName { get; set; }
        public string? PanURL { get; set; }
        public string? TanNo { get; set; }
        public string? IECNo { get; set; }
        public string? ServiceTaxNo { get; set; }
        public string? AuthorizedSignatoryName { get; set; }
        public string? Designation { get; set; }
        public DateTime? DeclarationDate { get; set; }
        public bool? IsActive { get; set; }

        public List<SupplierImage_Response> IncorporationImage { get; set; }
        public List<SupplierImage_Response> UdyamImage { get; set; }
        public List<SupplierImage_Response> AuthorizationCertImage { get; set; }
        public List<SupplierImage_Response> OtherTaxImage { get; set; }
        public List<SupplierImage_Response> HandwrittenImage { get; set; }
    }
    public class SupplierImage_Search
    {
        public int SupplierId { get; set; }

        [DefaultValue("")]
        public string? RefType { get; set; }
    }

    public class SupplierImage_Request : BaseEntity
    {
        [JsonIgnore]
        public int? SupplierId { get; set; }
        public string? RefType { get; set; }

        [DefaultValue("")]
        public string? ImageOriginalFileName { get; set; }

        [JsonIgnore]
        public string? ImageFileName { get; set; }

        [DefaultValue("")]
        public string? Image_Base64 { get; set; }
    }

    public class SupplierImage_Response : BaseEntity
    {
        public int? SupplierId { get; set; }
        public string? RefType { get; set; }
        public string? ImageOriginalFileName { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageURL { get; set; }
    }

    public class SupplierDirectors_Search : BaseSearchEntity
    {
        public int SupplierId { get; set; }
    }

    public class SupplierDirectors_Request : BaseEntity
    {
        public int? SupplierId { get; set; }
        public string? DirectorName { get; set; }
        public int? RoleId { get; set; }
        public string? DINNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? ContactNo { get; set; }
    }

    public class SupplierDirectors_Response : BaseResponseEntity
    {
        public int? SupplierId { get; set; }
        public string? DirectorName { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? DINNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? ContactNo { get; set; }
    }

    public class SupplierBank_Search : BaseSearchEntity
    {
        public int SupplierId { get; set; }

    }

    public class SupplierBank_Request : BaseEntity
    {
        public int? SupplierId { get; set; }
        public string? AccountHolderName { get; set; }
        public string? BankName { get; set; }
        public int? AccountTypeId { get; set; }
        public string? AccountNo { get; set; }
        public string? IFSCCode { get; set; }

        [DefaultValue("")]
        public string? ImageOriginalFileName { get; set; }

        [JsonIgnore]
        public string? ImageFileName { get; set; }

        [DefaultValue("")]
        public string? Image_Base64 { get; set; }
    }

    public class SupplierBank_Response : BaseResponseEntity
    {
        public int? SupplierId { get; set; }
        public string? AccountHolderName { get; set; }
        public string? BankName { get; set; }
        public int? AccountTypeId { get; set; }
        public string? AccountTypeName { get; set; }
        public string? AccountNo { get; set; }
        public string? IFSCCode { get; set; }
        public string? ImageOriginalFileName { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageURL { get; set; }
    }

    #endregion

    #region Purchase Enquiry
    public class PurchaseEnquiry_Search : BaseSearchEntity
    {
        public int? StatusId { get; set; }
    }
    public class PurchaseEnquiry_Request : BaseEntity
    {
        public PurchaseEnquiry_Request()
        {
            PurchaseEnquiryProducts = new List<PurchaseEnquiryProduct_Request>();
        }
        public int? SupplierId { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public DateTime? TargetDeliveryDate { get; set; }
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
        public string? Remarks { get; set; }

        [DefaultValue(1)]
        public int? StatusId { get; set; }
        public List<PurchaseEnquiryProduct_Request> PurchaseEnquiryProducts { get; set; }
    }
    public class PurchaseEnquiryList_Response : BaseResponseEntity
    {
        public string? EnquiryNo { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public DateTime? TargetDeliveryDate { get; set; }
        public string? Remarks { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }
    public class PurchaseEnquiry_Response : BaseResponseEntity
    {
        public PurchaseEnquiry_Response()
        {
            PurchaseEnquiryProducts = new List<PurchaseEnquiryProduct_Response>();
        }
        public string? EnquiryNo { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? EnquiryDate { get; set; }
        public DateTime? TargetDeliveryDate { get; set; }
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
        public string? Remarks { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public List<PurchaseEnquiryProduct_Response> PurchaseEnquiryProducts { get; set; }
    }
    public class PurchaseEnquiryProduct_Request : BaseEntity
    {
        [JsonIgnore]
        public int? PurchaseEnquiryId { get; set; }
        public int? ProductId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Unit { get; set; }
        public decimal? Amount { get; set; }
    }
    public class PurchaseEnquiryProduct_Response : BaseResponseEntity
    {
        [JsonIgnore]
        public int? PurchaseEnquiryId { get; set; }
        public int? ProductId { get; set; }
        public string? ModelNumber { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Unit { get; set; }
        public decimal? Amount { get; set; }
    }
    public class PurchaseEnquiry_ApproveNReject
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string? Remarks { get; set; }
    }
    public class PurchaseEnquiryApprovalHistory_Search : BaseSearchEntity
    {
        public int PurchaseEnquiryId { get; set; }
    }

    public class PurchaseEnquiryApprovalHistory_Response
    {
        public int? Id { get; set; }
        public string? Remarks { get; set; }
        public string? ApproveOrReject { get; set; }
        public string? CreatorName { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    #endregion

    #region Purchase Order
    public class PurchaseOrder_Search : BaseSearchEntity
    {
        public int? StatusId { get; set; }
    }
    public class PurchaseOrder_Request : BaseEntity
    {
        public PurchaseOrder_Request()
        {
            PurchaseOrderProducts = new List<PurchaseOrderProduct_Request>();
        }
        public int? SupplierId { get; set; }
        public DateTime? PODate { get; set; }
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
        public string? Remarks { get; set; }

        [DefaultValue(1)]
        public int? StatusId { get; set; }
        public List<PurchaseOrderProduct_Request> PurchaseOrderProducts { get; set; }
    }
    public class PurchaseOrderList_Response : BaseResponseEntity
    {
        public string? PONumber { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? PODate { get; set; }
        public string? Remarks { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }
    public class PurchaseOrder_Response : BaseResponseEntity
    {
        public PurchaseOrder_Response()
        {
            PurchaseOrderProducts = new List<PurchaseOrderProduct_Response>();
        }
        public string? PONumber { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? PODate { get; set; }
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
        public string? Remarks { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public List<PurchaseOrderProduct_Response> PurchaseOrderProducts { get; set; }
    }

    public class PurchaseOrderProduct_Request : BaseEntity
    {
        [JsonIgnore]
        public int? PurchaseOrderId { get; set; }
        public int? ProductId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Unit { get; set; }
        public decimal? Amount { get; set; }
    }
    public class PurchaseOrderProduct_Response : BaseResponseEntity
    {
        [JsonIgnore]
        public int? PurchaseOrderId { get; set; }
        public int? ProductId { get; set; }
        public string? ModelNumber { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? Unit { get; set; }
        public decimal? Amount { get; set; }
    }

    public class PurchaseOrder_ApproveNReject
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string? Remarks { get; set; }
    }
    public class PurchaseOrderApprovalHistory_Search : BaseSearchEntity
    {
        public int PurchaseOrderId { get; set; }
    }
    public class PurchaseOrderApprovalHistory_Response
    {
        public int? Id { get; set; }
        public string? Remarks { get; set; }
        public string? ApproveOrReject { get; set; }
        public string? CreatorName { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    #endregion
}
