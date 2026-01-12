using Microsoft.Extensions.DependencyInjection;
using SalesTracker.DataAccess.Interfaces;

namespace SalesTracker.DataAccess
{
    public static class DIExtensions
    {
        public static IServiceCollection AddDataAccessDependencies(this IServiceCollection services)
        {
            services.AddScoped<IProductDataAccess, ProductDataAccess>();
            services.AddScoped<ISaleDataAccess, SaleDataAccess>();
            services.AddScoped<ISalespersonDataAccess, SalespersonDataAccess>();
            services.AddScoped<IUserDataAccess, UserDataAccess>();
            services.AddScoped<ICustomerDataAccess, CustomerDataAccess>();
            services.AddScoped<ICustomerAddressDataAccess, CustomerAddressDataAccess>();
            services.AddScoped<ICustomerPhoneDataAccess, CustomerPhoneDataAccess>();
            services.AddScoped<ISalespersonAddressDataAccess, SalespersonAddressDataAccess>();
            services.AddScoped<ISalespersonPhoneDataAccess, SalespersonPhoneDataAccess>();
            services.AddScoped<IManufacturerDataAccess, ManufacturerDataAccess>();
            services.AddScoped<IDiscountDataAccess, DiscountDataAccess>();
            services.AddScoped<IRefreshTokenDataAccess, RefreshTokenDataAccess>();
            return services;
        }
    }
}
