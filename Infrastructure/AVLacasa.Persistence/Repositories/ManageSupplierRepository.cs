using AVLacasa.Application.Helpers;
using AVLacasa.Application.Interfaces;
using AVLacasa.Application.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Persistence.Repositories
{
    public class ManageSupplierRepository : GenericRepository, IManageSupplierRepository
    {
        private IConfiguration _configuration;
        private readonly SessionManager _sessionManager;

        public ManageSupplierRepository(IConfiguration configuration, SessionManager sessionManager) : base(configuration)
        {
            _configuration = configuration;
            _sessionManager = sessionManager;
        }

        #region Supplier
        public async Task<int> SaveSupplier(Supplier_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierName", parameters.SupplierName);
            queryParameters.Add("@RegistrationDate", parameters.RegistrationDate);
            queryParameters.Add("@MobileNumber", parameters.MobileNumber);
            queryParameters.Add("@AlternatePhone", parameters.AlternatePhone);
            queryParameters.Add("@EmailId", parameters.EmailId);
            queryParameters.Add("@SupplierTypeId", parameters.SupplierTypeId);
            queryParameters.Add("@SupplierGSTNo", parameters.SupplierGSTNo);
            queryParameters.Add("@CompanyWebsite", parameters.CompanyWebsite);
            queryParameters.Add("@SupplierGSTOriginalFileName", parameters.SupplierGSTOriginalFileName);
            queryParameters.Add("@SupplierGSTFileName", parameters.SupplierGSTFileName);
            queryParameters.Add("@IsShippingSameBilling", parameters.IsShippingSameBilling);
            queryParameters.Add("@IsMicro", parameters.IsMicro);
            queryParameters.Add("@IsSmallScale", parameters.IsSmallScale);
            queryParameters.Add("@IsMediumScale", parameters.IsMediumScale);
            queryParameters.Add("@IsLargeScale", parameters.IsLargeScale);
            queryParameters.Add("@IsMSME", parameters.IsMSME);
            queryParameters.Add("@NatureBusinessId", parameters.NatureBusinessId);
            queryParameters.Add("@AgentValidity", parameters.AgentValidity);
            queryParameters.Add("@AnnualTurnOver", parameters.AnnualTurnOver);
            queryParameters.Add("@ProductDesc", parameters.ProductDesc);
            queryParameters.Add("@PaymentClearancePeriod", parameters.PaymentClearancePeriod);
            queryParameters.Add("@PaymentModeId", parameters.PaymentModeId);
            queryParameters.Add("@IsGSTRegister", parameters.IsGSTRegister);
            queryParameters.Add("@GSTNumber", parameters.GSTNumber);
            queryParameters.Add("@GSTOriginalFileName", parameters.GSTOriginalFileName);
            queryParameters.Add("@GSTFileName", parameters.GSTFileName);
            queryParameters.Add("@IsPanAvailable", parameters.IsPanAvailable);
            queryParameters.Add("@PanNumber", parameters.PanNumber);
            queryParameters.Add("@PanOriginalFileName", parameters.PanOriginalFileName);
            queryParameters.Add("@PanFileName", parameters.PanFileName);
            queryParameters.Add("@TanNo", parameters.TanNo);
            queryParameters.Add("@IECNo", parameters.IECNo);
            queryParameters.Add("@ServiceTaxNo", parameters.ServiceTaxNo);
            queryParameters.Add("@AuthorizedSignatoryName", parameters.AuthorizedSignatoryName);
            queryParameters.Add("@Designation", parameters.Designation);
            queryParameters.Add("@DeclarationDate", parameters.DeclarationDate);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplier", queryParameters);
        }
        public async Task<IEnumerable<SupplierList_Response>> GetSupplierList(Supplier_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierList_Response>("GetSupplierList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<Supplier_Response?> GetSupplierById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<Supplier_Response>("GetSupplierById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SaveSupplierImage(SupplierImage_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@RefType", parameters.RefType);
            queryParameters.Add("@ImageFileName", parameters.ImageFileName);
            queryParameters.Add("@ImageOriginalFileName", parameters.ImageOriginalFileName);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplierImage", queryParameters);
        }
        public async Task<IEnumerable<SupplierImage_Response>> GetSupplierImageList(SupplierImage_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@RefType", parameters.RefType);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierImage_Response>("GetSupplierImageList", queryParameters);

            return result;
        }

        public async Task<int> SaveSupplierDirectors(SupplierDirectors_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@DirectorName", parameters.DirectorName);
            queryParameters.Add("@RoleId", parameters.RoleId);
            queryParameters.Add("@DINNumber", parameters.DINNumber);
            queryParameters.Add("@EmailAddress", parameters.EmailAddress);
            queryParameters.Add("@ContactNo", parameters.ContactNo);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplierDirectors", queryParameters);
        }
        public async Task<IEnumerable<SupplierDirectors_Response>> GetSupplierDirectorsList(SupplierDirectors_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierDirectors_Response>("GetSupplierDirectorsList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<SupplierDirectors_Response?> GetSupplierDirectorsById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<SupplierDirectors_Response>("GetSupplierDirectorsById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SaveSupplierBank(SupplierBank_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@AccountHolderName", parameters.AccountHolderName);
            queryParameters.Add("@BankName", parameters.BankName);
            queryParameters.Add("@AccountTypeId", parameters.AccountTypeId);
            queryParameters.Add("@AccountNo", parameters.AccountNo);
            queryParameters.Add("@IFSCCode", parameters.IFSCCode);
            queryParameters.Add("@ImageOriginalFileName", parameters.ImageOriginalFileName);
            queryParameters.Add("@ImageFileName", parameters.ImageFileName);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveSupplierBank", queryParameters);
        }
        public async Task<IEnumerable<SupplierBank_Response>> GetSupplierBankList(SupplierBank_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<SupplierBank_Response>("GetSupplierBankList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<SupplierBank_Response?> GetSupplierBankById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<SupplierBank_Response>("GetSupplierBankById", queryParameters)).FirstOrDefault();
        }
        #endregion

        #region Purchase Enquiry
        public async Task<int> SavePurchaseEnquiry(PurchaseEnquiry_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@EnquiryDate", parameters.EnquiryDate);
            queryParameters.Add("@TargetDeliveryDate", parameters.TargetDeliveryDate);
            queryParameters.Add("@SubTotal", parameters.SubTotal);
            queryParameters.Add("@IsFreight", parameters.IsFreight);
            queryParameters.Add("@FreightCharge", parameters.FreightCharge);
            queryParameters.Add("@IsInsurance", parameters.IsInsurance);
            queryParameters.Add("@InsuranceAmt", parameters.InsuranceAmt);
            queryParameters.Add("@Tax1Id", parameters.Tax1Id);
            queryParameters.Add("@TaxValue1", parameters.TaxValue1);
            queryParameters.Add("@Tax2Id", parameters.Tax2Id);
            queryParameters.Add("@TaxValue2", parameters.TaxValue2);
            queryParameters.Add("@TotalTaxAmount", parameters.TotalTaxAmount);
            queryParameters.Add("@Total", parameters.Total);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePurchaseEnquiry", queryParameters);
        }
        public async Task<IEnumerable<PurchaseEnquiryList_Response>> GetPurchaseEnquiryList(PurchaseEnquiry_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PurchaseEnquiryList_Response>("GetPurchaseEnquiryList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<PurchaseEnquiry_Response?> GetPurchaseEnquiryById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<PurchaseEnquiry_Response>("GetPurchaseEnquiryById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SavePurchaseEnquiryProduct(PurchaseEnquiryProduct_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PurchaseEnquiryId", parameters.PurchaseEnquiryId);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@Quantity", parameters.Quantity);
            queryParameters.Add("@UnitPrice", parameters.UnitPrice);
            queryParameters.Add("@Unit", parameters.Unit);
            queryParameters.Add("@Amount", parameters.Amount);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePurchaseEnquiryProduct", queryParameters);
        }
        public async Task<IEnumerable<PurchaseEnquiryProduct_Response>> GetPurchaseEnquiryProductById(int PurchaseEnquiryId)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@PurchaseEnquiryId", PurchaseEnquiryId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PurchaseEnquiryProduct_Response>("GetPurchaseEnquiryProductById", queryParameters);

            return result;
        }

        public async Task<int> PurchaseEnquiryApproveNReject(PurchaseEnquiry_ApproveNReject parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("PurchaseEnquiryApproveNReject", queryParameters);
        }
        public async Task<IEnumerable<PurchaseEnquiryApprovalHistory_Response>> GetPurchaseEnquiryApprovalHistoryById(PurchaseEnquiryApprovalHistory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@PurchaseEnquiryId", parameters.PurchaseEnquiryId);

            var result = await ListByStoredProcedure<PurchaseEnquiryApprovalHistory_Response>("GetPurchaseEnquiryApprovalHistoryById", queryParameters);
            return result;
        }
        #endregion

        #region Purchase Order
        public async Task<int> SavePurchaseOrder(PurchaseOrder_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@PODate", parameters.PODate);
            queryParameters.Add("@SubTotal", parameters.SubTotal);
            queryParameters.Add("@IsFreight", parameters.IsFreight);
            queryParameters.Add("@FreightCharge", parameters.FreightCharge);
            queryParameters.Add("@IsInsurance", parameters.IsInsurance);
            queryParameters.Add("@InsuranceAmt", parameters.InsuranceAmt);
            queryParameters.Add("@Tax1Id", parameters.Tax1Id);
            queryParameters.Add("@TaxValue1", parameters.TaxValue1);
            queryParameters.Add("@Tax2Id", parameters.Tax2Id);
            queryParameters.Add("@TaxValue2", parameters.TaxValue2);
            queryParameters.Add("@TotalTaxAmount", parameters.TotalTaxAmount);
            queryParameters.Add("@Total", parameters.Total);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePurchaseOrder", queryParameters);
        }
        public async Task<IEnumerable<PurchaseOrderList_Response>> GetPurchaseOrderList(PurchaseOrder_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PurchaseOrderList_Response>("GetPurchaseOrderList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<PurchaseOrder_Response?> GetPurchaseOrderById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<PurchaseOrder_Response>("GetPurchaseOrderById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SavePurchaseOrderProduct(PurchaseOrderProduct_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@PurchaseOrderId", parameters.PurchaseOrderId);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@Quantity", parameters.Quantity);
            queryParameters.Add("@UnitPrice", parameters.UnitPrice);
            queryParameters.Add("@Unit", parameters.Unit);
            queryParameters.Add("@Amount", parameters.Amount);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SavePurchaseOrderProduct", queryParameters);
        }
        public async Task<IEnumerable<PurchaseOrderProduct_Response>> GetPurchaseOrderProductById(int PurchaseOrderId)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@PurchaseOrderId", PurchaseOrderId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<PurchaseOrderProduct_Response>("GetPurchaseOrderProductById", queryParameters);

            return result;
        }

        public async Task<int> PurchaseOrderApproveNReject(PurchaseOrder_ApproveNReject parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("PurchaseOrderApproveNReject", queryParameters);
        }
        public async Task<IEnumerable<PurchaseOrderApprovalHistory_Response>> GetPurchaseOrderApprovalHistoryById(PurchaseOrderApprovalHistory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@PurchaseOrderId", parameters.PurchaseOrderId);

            var result = await ListByStoredProcedure<PurchaseOrderApprovalHistory_Response>("GetPurchaseOrderApprovalHistoryById", queryParameters);
            return result;
        }

        #endregion
    }
}
