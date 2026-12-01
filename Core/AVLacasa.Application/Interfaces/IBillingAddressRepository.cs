using AVLacasa.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AVLacasa.Application.Interfaces
{
    public interface IBillingAddressRepository
    {
        Task<int> SaveBillingAddress(BillingAddress_Request parameters);
        Task<IEnumerable<BillingAddress_Response>> GetBillingAddressList(BillingAddress_Search parameters);
        Task<BillingAddress_Response?> GetBillingAddressById(int Id);
    }
}
