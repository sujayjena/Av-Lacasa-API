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
    public class ManageOrderRepository : GenericRepository, IManageOrderRepository
    {
        private IConfiguration _configuration;
        private readonly SessionManager _sessionManager;

        public ManageOrderRepository(IConfiguration configuration, SessionManager sessionManager) : base(configuration)
        {
            _configuration = configuration;
            _sessionManager = sessionManager;
        }

        #region Order
        public async Task<int> SaveOrder(Order_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@SupplierId", parameters.SupplierId);
            queryParameters.Add("@SalesExecutive", parameters.SalesExecutive);
            queryParameters.Add("@OrderDate", parameters.OrderDate);
            queryParameters.Add("@ReferenceNo", parameters.ReferenceNo);
            queryParameters.Add("@OrderTypeId", parameters.OrderTypeId);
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
            queryParameters.Add("@AttachmentOriginalFileName", parameters.AttachmentOriginalFileName);
            queryParameters.Add("@AttachmentFileName", parameters.AttachmentFileName);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveOrder", queryParameters);
        }
        public async Task<IEnumerable<OrderList_Response>> GetOrderList(Order_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<OrderList_Response>("GetOrderList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }
        public async Task<Order_Response?> GetOrderById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<Order_Response>("GetOrderById", queryParameters)).FirstOrDefault();
        }

        public async Task<int> SaveOrderProduct(OrderProduct_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@OrderId", parameters.OrderId);
            queryParameters.Add("@ProductCategoryId", parameters.ProductCategoryId);
            queryParameters.Add("@ProductId", parameters.ProductId);
            queryParameters.Add("@PackagingTypeId", parameters.PackagingTypeId);
            queryParameters.Add("@OrderQty", parameters.OrderQty);
            queryParameters.Add("@IsPriority", parameters.IsPriority);
            queryParameters.Add("@PriorityQty", parameters.PriorityQty);
            queryParameters.Add("@Rate", parameters.Rate);
            queryParameters.Add("@Amount", parameters.Amount);
            queryParameters.Add("@StatusId", parameters.StatusId);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveOrderProduct", queryParameters);
        }
        public async Task<IEnumerable<OrderProduct_Response>> GetOrderProductById(int OrderId)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@OrderId", OrderId);
            //queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<OrderProduct_Response>("GetOrderProductById", queryParameters);

            return result;
        }
        #endregion
    }
}
