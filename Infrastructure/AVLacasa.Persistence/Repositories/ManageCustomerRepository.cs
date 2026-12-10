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
    public class ManageCustomerRepository : GenericRepository, IManageCustomerRepository
    {
        private IConfiguration _configuration;
        private readonly SessionManager _sessionManager;

        public ManageCustomerRepository(IConfiguration configuration, SessionManager sessionManager ) : base(configuration)
        {
            _configuration = configuration;
            _sessionManager = sessionManager;
        }

        #region Customer
        public async Task<int> SaveCustomer(Customer_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@CustomerName", parameters.CustomerName);
            queryParameters.Add("@CustomerCode", parameters.CustomerCode);
            queryParameters.Add("@EmailId", parameters.EmailId);
            queryParameters.Add("@MobileNumber", parameters.MobileNumber);
            queryParameters.Add("@Refference", parameters.Refference);
            queryParameters.Add("@BloodGroupId", parameters.BloodGroupId);
            queryParameters.Add("@GenderId", parameters.GenderId);
            queryParameters.Add("@MaritalStatusId", parameters.MaritalStatusId);
            queryParameters.Add("@PortalPassword", parameters.PortalPassword);
            queryParameters.Add("@IsIndivisual", parameters.IsIndivisual);
            queryParameters.Add("@IsPan", parameters.IsPan);
            queryParameters.Add("@PanNumber", parameters.PanNumber);
            queryParameters.Add("@PanCardImageFileName", parameters.PanCardImageFileName);
            queryParameters.Add("@PanCardOriginalFileName", parameters.PanCardOriginalFileName);
            queryParameters.Add("@IsGST", parameters.IsGST);
            queryParameters.Add("@GSTNumber", parameters.GSTNumber);
            queryParameters.Add("@GSTImageFileName", parameters.GSTImageFileName);
            queryParameters.Add("@GSTImageOriginalFileName", parameters.GSTImageOriginalFileName);
            
            queryParameters.Add("@IsShippingSameBilling", parameters.IsShippingSameBilling);
            queryParameters.Add("@CustomerGradeId", parameters.CustomerGradeId);
            queryParameters.Add("@StandardDiscPerct", parameters.StandardDiscPerct);
            queryParameters.Add("@SpecialDiscPerct", parameters.SpecialDiscPerct);
            queryParameters.Add("@AssignedCreditLimit", parameters.AssignedCreditLimit);
            queryParameters.Add("@GradeAllowedLimitRange", parameters.GradeAllowedLimitRange);
            queryParameters.Add("@CreditDays", parameters.CreditDays);
            queryParameters.Add("@PaymentTermsId", parameters.PaymentTermsId);
            queryParameters.Add("@SalesExecutiveAssigned", parameters.SalesExecutiveAssigned);
            queryParameters.Add("@AnnualSalesTarget", parameters.AnnualSalesTarget);
            queryParameters.Add("@MonthlyTarget", parameters.MonthlyTarget);
            queryParameters.Add("@BankName", parameters.BankName);
            queryParameters.Add("@BranchLocation", parameters.BranchLocation);
            queryParameters.Add("@BankAccountNo", parameters.BankAccountNo);
            queryParameters.Add("@AccountHolderName", parameters.AccountHolderName);
            queryParameters.Add("@IFSCCode", parameters.IFSCCode);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveCustomer", queryParameters);
        }
        public async Task<IEnumerable<CustomerList_Response>> GetCustomerList(Customer_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<CustomerList_Response>("GetCustomerList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<CustomerDetail_Response?> GetCustomerById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<CustomerDetail_Response>("GetCustomerById", queryParameters)).FirstOrDefault();
        }
        #endregion

        #region Quotation
        public async Task<int> SaveQuotation(Quotation_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@CustomerId", parameters.CustomerId);
            queryParameters.Add("@QuotationDate", parameters.QuotationDate);
            queryParameters.Add("@SubTotal", parameters.SubTotal);
            queryParameters.Add("@Tax1Id", parameters.Tax1Id);
            queryParameters.Add("@TaxValue1", parameters.TaxValue1);
            queryParameters.Add("@Tax2Id", parameters.Tax2Id);
            queryParameters.Add("@TaxValue2", parameters.TaxValue2);
            queryParameters.Add("@TotalTaxAmount", parameters.TotalTaxAmount);
            queryParameters.Add("@FreightCharge", parameters.FreightCharge);
            queryParameters.Add("@Total", parameters.Total);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveQuotation", queryParameters);
        }
        public async Task<IEnumerable<QuotationList_Response>> GetQuotationList(Quotation_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<QuotationList_Response>("GetQuotationList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<Quotation_Response?> GetQuotationById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<Quotation_Response>("GetQuotationById", queryParameters)).FirstOrDefault();
        }
        public async Task<int> SaveQuotationProduct(QuotationProduct_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@QuotationId", parameters.QuotationId);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@ProductCategoryId", parameters.ProductCategoryId);
            queryParameters.Add("@Quantity", parameters.Quantity);
            queryParameters.Add("@Rate", parameters.Rate);
            queryParameters.Add("@Amount", parameters.Amount);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveQuotationProduct", queryParameters);
        }
        public async Task<IEnumerable<QuotationProduct_Response>> GetQuotationProductById(int QuotationId)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@QuotationId", QuotationId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<QuotationProduct_Response>("GetQuotationProductById", queryParameters);

            return result;
        }

        public async Task<int> QuotationApproveNReject(Quotation_ApproveNReject parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@Remarks", parameters.Remarks);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("QuotationApproveNReject", queryParameters);
        }
        public async Task<IEnumerable<QuotationApprovalHistory_Response>> GetQuotationApprovalHistoryById(QuotationApprovalHistory_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@QuotationId", parameters.QuotationId);

            var result = await ListByStoredProcedure<QuotationApprovalHistory_Response>("GetQuotationApprovalHistoryById", queryParameters);
            return result;
        }
        #endregion

        #region Scheme
        public async Task<int> SaveScheme(Scheme_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SchemeName", parameters.SchemeName);
            queryParameters.Add("@SchemeCategory", parameters.SchemeCategory);
            queryParameters.Add("@TargetValue", parameters.TargetValue);
            queryParameters.Add("@RewardPayout", parameters.RewardPayout);
            queryParameters.Add("@ValidityStartDate", parameters.ValidityStartDate);
            queryParameters.Add("@ValidityEndDate", parameters.ValidityEndDate);
            queryParameters.Add("@ValidityPeriod", parameters.ValidityPeriod);
            queryParameters.Add("@MinOrderValue", parameters.MinOrderValue);
            queryParameters.Add("@CustomerGradeId", parameters.CustomerGradeId);
            queryParameters.Add("@SchemeTerms", parameters.SchemeTerms);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveScheme", queryParameters);
        }
        public async Task<IEnumerable<Scheme_Response>> GetSchemeList(Scheme_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@SchemeCategory", parameters.SchemeCategory);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<Scheme_Response>("GetSchemeList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<Scheme_Response?> GetSchemeById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<Scheme_Response>("GetSchemeById", queryParameters)).FirstOrDefault();
        }
        #endregion
    }
}
