using AVLacasa.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Application.Interfaces
{
    public interface IManageSupplierRepository
    {
        #region Supplier
        Task<int> SaveSupplier(Supplier_Request parameters);
        Task<IEnumerable<SupplierList_Response>> GetSupplierList(Supplier_Search parameters);
        Task<Supplier_Response?> GetSupplierById(int Id);

        Task<int> SaveSupplierImage(SupplierImage_Request parameters);
        Task<IEnumerable<SupplierImage_Response>> GetSupplierImageList(SupplierImage_Search  parameters);

        Task<int> SaveSupplierDirectors(SupplierDirectors_Request parameters);
        Task<IEnumerable<SupplierDirectors_Response>> GetSupplierDirectorsList(SupplierDirectors_Search parameters);
        Task<SupplierDirectors_Response?> GetSupplierDirectorsById(int Id);

        Task<int> SaveSupplierBank(SupplierBank_Request parameters);
        Task<IEnumerable<SupplierBank_Response>> GetSupplierBankList(SupplierBank_Search parameters);
        Task<SupplierBank_Response?> GetSupplierBankById(int Id);
        #endregion

        #region Purchase Enquiry
        Task<int> SavePurchaseEnquiry(PurchaseEnquiry_Request parameters);
        Task<IEnumerable<PurchaseEnquiryList_Response>> GetPurchaseEnquiryList(PurchaseEnquiry_Search parameters);
        Task<PurchaseEnquiry_Response?> GetPurchaseEnquiryById(int Id);

        Task<int> SavePurchaseEnquiryProduct(PurchaseEnquiryProduct_Request parameters);
        Task<IEnumerable<PurchaseEnquiryProduct_Response>> GetPurchaseEnquiryProductById(int PurchaseEnquiryId);

        Task<int> PurchaseEnquiryApproveNReject(PurchaseEnquiry_ApproveNReject parameters);
        Task<IEnumerable<PurchaseEnquiryApprovalHistory_Response>> GetPurchaseEnquiryApprovalHistoryById(PurchaseEnquiryApprovalHistory_Search parameters);
        #endregion

        #region Purchase Order
        Task<int> SavePurchaseOrder(PurchaseOrder_Request parameters);
        Task<IEnumerable<PurchaseOrderList_Response>> GetPurchaseOrderList(PurchaseOrder_Search parameters);
        Task<PurchaseOrder_Response?> GetPurchaseOrderById(int Id);

        Task<int> SavePurchaseOrderProduct(PurchaseOrderProduct_Request parameters);
        Task<IEnumerable<PurchaseOrderProduct_Response>> GetPurchaseOrderProductById(int PurchaseOrderId);

        Task<int> PurchaseOrderApproveNReject(PurchaseOrder_ApproveNReject parameters);
        Task<IEnumerable<PurchaseOrderApprovalHistory_Response>> GetPurchaseOrderApprovalHistoryById(PurchaseOrderApprovalHistory_Search parameters);
        #endregion
    }
}
