namespace CarService.Api.Dtos;

public record ServiceDto(
    int Id,
    int ServiceCategoryId,
    string Code,
    string Name,
    decimal Price,
    decimal NormHours);

public record SaveServiceDto(
    int ServiceCategoryId,
    string Code,
    string Name,
    decimal Price,
    decimal NormHours);