using AVLacasa.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Application.Interfaces
{
    public interface IManageCustomerRepository
    {
        #region Customer
        Task<int> SaveCustomer(Customer_Request parameters);
        Task<IEnumerable<CustomerList_Response>> GetCustomerList(Customer_Search parameters);
        Task<CustomerDetail_Response?> GetCustomerById(int Id);
        #endregion

        #region Quotation
        Task<int> SaveQuotation(Quotation_Request parameters);
        Task<IEnumerable<QuotationList_Response>> GetQuotationList(Quotation_Search parameters);
        Task<Quotation_Response?> GetQuotationById(int Id);

        Task<int> SaveQuotationProduct(QuotationProduct_Request parameters);
        Task<IEnumerable<QuotationProduct_Response>> GetQuotationProductById(int QuotationId);

        Task<int> QuotationApproveNReject(Quotation_ApproveNReject parameters);
        Task<IEnumerable<QuotationApprovalHistory_Response>> GetQuotationApprovalHistoryById(QuotationApprovalHistory_Search parameters);
        #endregion

        #region Scheme
        Task<int> SaveScheme(Scheme_Request parameters);
        Task<IEnumerable<Scheme_Response>> GetSchemeList(Scheme_Search parameters);
        Task<Scheme_Response?> GetSchemeById(int Id);
        #endregion
    }
}
