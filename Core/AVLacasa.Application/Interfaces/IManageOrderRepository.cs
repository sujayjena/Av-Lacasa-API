using AVLacasa.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Application.Interfaces
{
    public interface IManageOrderRepository
    {
        #region Order
        Task<int> SaveOrder(Order_Request parameters);
        Task<IEnumerable<OrderList_Response>> GetOrderList(Order_Search parameters);
        Task<Order_Response?> GetOrderById(int Id);

        Task<int> SaveOrderProduct(OrderProduct_Request parameters);
        Task<IEnumerable<OrderProduct_Response>> GetOrderProductById(int OrderId);
        #endregion
    }
}
