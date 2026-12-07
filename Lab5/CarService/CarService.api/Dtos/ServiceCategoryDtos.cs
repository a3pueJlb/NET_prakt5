namespace CarService.Api.Dtos;

public record ServiceCategoryDto(int Id, string Name, string? Description);

public record SaveServiceCategoryDto(string Name, string? Description);