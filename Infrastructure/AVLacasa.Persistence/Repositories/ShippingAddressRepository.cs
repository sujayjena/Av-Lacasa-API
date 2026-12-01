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
    public class ShippingAddressRepository : GenericRepository, IShippingAddressRepository
    {
        private IConfiguration _configuration;
        private readonly SessionManager _sessionManager;

        public ShippingAddressRepository(IConfiguration configuration, SessionManager sessionManager) : base(configuration)
        {
            _configuration = configuration;
            _sessionManager = sessionManager;
        }

        public async Task<int> SaveShippingAddress(ShippingAddress_Request parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", parameters.Id);
            queryParameters.Add("@RefId", parameters.RefId);
            queryParameters.Add("@RefType", parameters.RefType);
            queryParameters.Add("@ShippingAddress", parameters.ShippingAddress);
            queryParameters.Add("@CountryId", parameters.CountryId);
            queryParameters.Add("@StateId", parameters.StateId);
            queryParameters.Add("@DistrictId", parameters.DistrictId);
            queryParameters.Add("@PinCode", parameters.PinCode);
            queryParameters.Add("@IsDefault", parameters.IsDefault);
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            return await SaveByStoredProcedure<int>("SaveShippingAddress", queryParameters);
        }

        public async Task<IEnumerable<ShippingAddress_Response>> GetShippingAddressList(ShippingAddress_Search parameters)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@RefId", parameters.RefId);
            queryParameters.Add("@RefType", parameters.RefType);
            queryParameters.Add("@SearchText", parameters.SearchText.SanitizeValue());
            queryParameters.Add("@IsActive", parameters.IsActive);
            queryParameters.Add("@PageNo", parameters.PageNo);
            queryParameters.Add("@PageSize", parameters.PageSize);
            queryParameters.Add("@Total", parameters.Total, null, System.Data.ParameterDirection.Output);
            queryParameters.Add("@UserId", _sessionManager.GetLoggedInUserId());

            var result = await ListByStoredProcedure<ShippingAddress_Response>("GetShippingAddressList", queryParameters);
            parameters.Total = queryParameters.Get<int>("Total");

            return result;
        }

        public async Task<ShippingAddress_Response?> GetShippingAddressById(int Id)
        {
            DynamicParameters queryParameters = new DynamicParameters();

            queryParameters.Add("@Id", Id);

            return (await ListByStoredProcedure<ShippingAddress_Response>("GetShippingAddressById", queryParameters)).FirstOrDefault();
        }
    }
}
