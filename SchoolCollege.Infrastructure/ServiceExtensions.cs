using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolCollege.Application.Repository;
using SchoolCollege.Infrastructure.Context;
using SchoolCollege.Infrastructure.Repository;

namespace SchoolCollege.Infrastructure
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database registration
            services.AddDbContext<SchoolCollegeDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // Repository registration
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAdmissionRepository, AdmissionRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IFacultyRepository, FacultyRepository>();
            services.AddScoped<IGalleryRepository, GalleryRepository>();
            services.AddScoped<IHeroSlideRepository, HeroSlideRepository>();
            services.AddScoped<INewsletterRepository, NewsletterRepository>();
            services.AddScoped<INewsEventRepository, NewsEventRepository>();

            return services;
        }
    }
}