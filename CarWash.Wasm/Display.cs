using System.Globalization;
using CarWash.Contracts;

namespace CarWash.Wasm;

internal static class Display
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Money(decimal value) => value.ToString("#,0.##", Russian) + " ₽";

    public static string LocalTime(DateTime value) => value.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

    public static string CategoryName(CarCategoryDto category) => category switch
    {
        CarCategoryDto.Sedan => "Седан",
        CarCategoryDto.SUV => "Внедорожник",
        CarCategoryDto.Truck => "Грузовик",
        CarCategoryDto.Minibus => "Микроавтобус",
        CarCategoryDto.Motorcycle => "Мотоцикл",
        _ => category.ToString()
    };
}
