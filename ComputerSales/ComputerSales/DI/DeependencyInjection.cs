using Microsoft.Extensions.DependencyInjection;
using ComputerSales.Repositories;
using System;
using ComputerSales.Repositories.IRepositories;

namespace ComputerSales
{
    public static class DependencyInjection
    {
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddTransient<ICategoryRepository, CategoryRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IClientRepository, ClientRepository>();
            services.AddTransient<ISaleRepository, SaleRepository>();
            services.AddTransient<ISaleProductRepository, SaleProductRepository>();
            services.AddTransient<MainForm>();

            return services.BuildServiceProvider();
        }
    }
}