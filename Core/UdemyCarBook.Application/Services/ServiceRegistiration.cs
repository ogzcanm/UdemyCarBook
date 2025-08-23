using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdemyCarBook.Application.Services
{
    public static class ServiceRegistiration
    {
        //Application katmanındaki gerekli handler sınıflarını Presentation katmanında program.cs üzerinden IoC katmanına eklememizi sağlacak registiration sınıfı.
        public static void AddAplicationService(this IServiceCollection services,IConfiguration configuration )
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceRegistiration).Assembly));
        }
    }
}
