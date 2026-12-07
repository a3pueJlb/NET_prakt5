using CarService.DAL.Entities;

namespace CarService.Api.Dtos;

public static class MappingExtensions
{
    public static ServiceCategoryDto ToDto(this ServiceCategory category) =>
        new(category.Id, category.Name, category.Description);

    public static ServiceDto ToDto(this Service service) =>
        new(
            service.Id,
            service.ServiceCategoryId,
            service.Code,
            service.Name,
            service.Price,
            service.NormHours);
}