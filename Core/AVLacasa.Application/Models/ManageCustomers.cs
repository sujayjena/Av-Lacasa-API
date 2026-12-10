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
    #region Customer
    public class Customer_Search : BaseSearchEntity
    {
    }
    public class Customer_Request : BaseEntity
    {
        public string? CustomerName { get; set; }
        public string? CustomerCode { get; set; }
        public string? EmailId { get; set; }
        public string? MobileNumber { get; set; }
        public string? Refference { get; set; }
        public int? BloodGroupId { get; set; }
        public int? GenderId { get; set; }
        public int? MaritalStatusId { get; set; }
        public string? PortalPassword { get; set; }

        [DefaultValue(false)]
        public bool? IsIndivisual { get; set; }

        [DefaultValue(false)]
        public bool? IsPan { get; set; }
        public string? PanNumber { get; set; }

        [JsonIgnore]
        public string? PanCardImageFileName { get; set; }
        public string? PanCardOriginalFileName { get; set; }
        public string? PanCardImage_Base64 { get; set; }

        [DefaultValue(false)]
        public bool? IsGST { get; set; }
        public string? GSTNumber { get; set; }

        [JsonIgnore]
        public string? GSTImageFileName { get; set; }
        public string? GSTImageOriginalFileName { get; set; }
        public string? GSTImage_Base64 { get; set; }

        [DefaultValue(false)]
        public bool? IsShippingSameBilling { get; set; }
        public int? CustomerGradeId { get; set; }
        public decimal? StandardDiscPerct { get; set; }
        public decimal? SpecialDiscPerct { get; set; }
        public decimal? AssignedCreditLimit { get; set; }
        public string? GradeAllowedLimitRange { get; set; }
        public int? CreditDays { get; set; }
        public int? PaymentTermsId { get; set; }
        public string? SalesExecutiveAssigned { get; set; }
        public decimal? AnnualSalesTarget { get; set; }
        public decimal? MonthlyTarget { get; set; }
        public string? BankName { get; set; }
        public string? BranchLocation { get; set; }
        public string? BankAccountNo { get; set; }
        public string? AccountHolderName { get; set; }
        public string? IFSCCode { get; set; }
        public bool? IsActive { get; set; }

        public ContactDetail_Request ContactDetail { get; set; }
        public BillingAddress_Request BillingDetail { get; set; }
        public List<ShippingAddress_Request> ShippingDetail { get; set; }
    }
    public class CustomerList_Response : BaseResponseEntity
    {
        public string? CustomerName { get; set; }
        public string? CustomerCode { get; set; }
        public string? GradeName { get; set; }
        public decimal? FromCreditLimit { get; set; }
        public decimal? ToCreditLimit { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactMobileNo { get; set; }
        public bool? IsActive { get; set; }
    }
    public class CustomerDetail_Response : BaseResponseEntity
    {
        public string? CustomerName { get; set; }
        public string? CustomerCode { get; set; }
        public string? EmailId { get; set; }
        public string? MobileNumber { get; set; }
        public string? Refference { get; set; }
        public int? BloodGroupId { get; set; }
        public string? BloodGroup { get; set; }
        public int? GenderId { get; set; }
        public string? GenderName { get; set; }
        public int? MaritalStatusId { get; set; }
        public string? MaritalStatus { get; set; }
        public string? PortalPassword { get; set; }
        public bool? IsIndivisual { get; set; }
        public bool? IsPan { get; set; }
        public string? PanNumber { get; set; }
        public string? PanCardImageFileName { get; set; }
        public string? PanCardOriginalFileName { get; set; }
        public string? PanCardImageURL { get; set; }
        public bool? IsGST { get; set; }
        public string? GSTNumber { get; set; }
        public string? GSTImageFileName { get; set; }
        public string? GSTImageOriginalFileName { get; set; }
        public string? GSTImageURL { get; set; }
        public bool? IsShippingSameBilling { get; set; }
        public int? CustomerGradeId { get; set; }
        public string? GradeName { get; set; }
        public decimal? FromCreditLimit { get; set; }
        public decimal? ToCreditLimit { get; set; }
        public decimal? StandardDiscPerct { get; set; }
        public decimal? SpecialDiscPerct { get; set; }
        public decimal? AssignedCreditLimit { get; set; }
        public string? GradeAllowedLimitRange { get; set; }
        public int? CreditDays { get; set; }
        public int? PaymentTermsId { get; set; }
        public string? PaymentTermsName { get; set; }
        public string? SalesExecutiveAssigned { get; set; }
        public decimal? AnnualSalesTarget { get; set; }
        public decimal? MonthlyTarget { get; set; }
        public string? BankName { get; set; }
        public string? BranchLocation { get; set; }
        public string? BankAccountNo { get; set; }
        public string? AccountHolderName { get; set; }
        public string? IFSCCode { get; set; }
        public bool? IsActive { get; set; }
    }
    #endregion

    #region Quotation
    public class Quotation_Search : BaseSearchEntity
    {
        public int? StatusId { get; set; }
    }
    public class Quotation_Request : BaseEntity
    {
        public Quotation_Request()
        {
            QuotationProducts = new List<QuotationProduct_Request>();
        }
        public int? CustomerId { get; set; }
        public DateTime? QuotationDate { get; set; }
        public decimal? SubTotal { get; set; }
        public int? Tax1Id { get; set; }
        public decimal? TaxValue1 { get; set; }
        public int? Tax2Id { get; set; }
        public decimal? TaxValue2 { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? FreightCharge { get; set; }
        public decimal? Total { get; set; }

        [DefaultValue(1)]
        public int? StatusId { get; set; }
        public List<QuotationProduct_Request> QuotationProducts { get; set; }
    }
    public class QuotationList_Response : BaseResponseEntity
    {
        public string? QuotationNo { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? MobileNumber { get; set; }
        public DateTime? QuotationDate { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }
    public class Quotation_Response : BaseResponseEntity
    {
        public Quotation_Response()
        {
            QuotationProducts = new List<QuotationProduct_Response>();
        }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? MobileNumber { get; set; }
        public string? QuotationNo { get; set; }
        public DateTime? QuotationDate { get; set; }
        public decimal? SubTotal { get; set; }
        public int? Tax1Id { get; set; }
        public string? TaxName1 { get; set; }
        public decimal? TaxValue1 { get; set; }
        public int? Tax2Id { get; set; }
        public string? TaxName2 { get; set; }
        public decimal? TaxValue2 { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public decimal? FreightCharge { get; set; }
        public decimal? Total { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public List<QuotationProduct_Response> QuotationProducts { get; set; }
    }
    public class QuotationProduct_Request : BaseEntity
    {
        [JsonIgnore]
        public int? QuotationId { get; set; }
        public int? ProductId { get; set; }
        public int? ProductCategoryId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
    }
    public class QuotationProduct_Response : BaseResponseEntity
    {
        [JsonIgnore]
        public int? QuotationId { get; set; }
        public int? ProductId { get; set; }
        public string? ModelNumber { get; set; }
        public int? ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public int? ThicknessId { get; set; }
        public string? ThicknessName { get; set; }
        public string? BowlSize { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
    }
    public class Quotation_ApproveNReject
    {
        public int? Id { get; set; }
        public int? StatusId { get; set; }
        public string? Remarks { get; set; }
    }
    public class QuotationApprovalHistory_Search : BaseSearchEntity
    {
        public int QuotationId { get; set; }
    }

    public class QuotationApprovalHistory_Response
    {
        public int? Id { get; set; }
        public string? Remarks { get; set; }
        public string? ApproveOrReject { get; set; }
        public string? CreatorName { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
    #endregion

    #region Scheme
    public class Scheme_Search : BaseSearchEntity
    {
        public int? SchemeCategory { get; set; }
    }
    public class Scheme_Request : BaseEntity
    {
        public string? SchemeName { get; set; }
        public int? SchemeCategory { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? RewardPayout { get; set; }
        public DateTime? ValidityStartDate { get; set; }
        public DateTime? ValidityEndDate { get; set; }
        public string? ValidityPeriod { get; set; }
        public decimal? MinOrderValue { get; set; }
        public int? CustomerGradeId { get; set; }
        public string? SchemeTerms { get; set; }
        public bool? IsActive { get; set; }
    }
    public class Scheme_Response : BaseEntity
    {
        public string? SchemeCode { get; set; }
        public string? SchemeName { get; set; }
        public int? SchemeCategory { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? RewardPayout { get; set; }
        public DateTime? ValidityStartDate { get; set; }
        public DateTime? ValidityEndDate { get; set; }
        public string? ValidityPeriod { get; set; }
        public decimal? MinOrderValue { get; set; }
        public int? CustomerGradeId { get; set; }
        public string? GradeName { get; set; }
        public string? SchemeTerms { get; set; }
        public bool? IsActive { get; set; }
    }
    #endregion
}
