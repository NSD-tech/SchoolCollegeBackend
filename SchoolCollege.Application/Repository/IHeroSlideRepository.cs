using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Repository
{
    public interface IHeroSlideRepository
    {
        Task AddAsync(HeroSlide slide);
        Task<(List<HeroSlide> Items, int TotalCount)> GetAllAsync(string? search, bool? isActiveSlide, bool? isActive, int pageNumber, int pageSize);
        Task<HeroSlide?> GetByIdAsync(string id);
        Task UpdateAsync(HeroSlide slide);
        Task<bool> DeleteAsync(string id);
    }
}