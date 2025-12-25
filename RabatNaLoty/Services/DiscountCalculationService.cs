using System.Globalization;

namespace RabatNaLoty.Services;

public class DiscountCalculationService
{
    private readonly UserInputService _userInputService;

    private DateOnly _birthDate;
    private DateOnly _flightDate;
    private bool _isDomestic;
    private bool _isConstantClient;
    private bool _isFlightSeasonal;
    private DateTime _raportDate;

    public DiscountCalculationService()
    {
        _userInputService = new UserInputService();
        CollectData();
    }

    public void PrintRaport()
    {
        var raport = $"""
                      === Do obliczeń przyjęto:
                      * Data urodzenia: {_birthDate}
                      * Data lotu: {_flightDate.ToString("dddd, d MMMM yyyy", new CultureInfo("pl-PL"))}. {GetSeasonFlightStatus()}
                      * {GetFlightTypeMessage()}
                      * Stały klient: {(_isConstantClient ? "Tak" : "Nie")}
                      """;

        Console.WriteLine();
        Console.WriteLine(raport);
        Console.WriteLine();
    }

    public void PrintDiscount()
    {
        Console.WriteLine($"Przysługuje Ci rabat w wysokości: {CalculateDiscount()}%");
    }

    public void PrintDate()
    {
        Console.WriteLine($"Data wygenerowania raportu: {_raportDate:yyyy-MM-dd HH:mm:ss}");
    }

    private void CollectData()
    {
        _birthDate = _userInputService.GetBirthDate();
        _flightDate = _userInputService.GetFlightDate();
        _isDomestic = _userInputService.GetBoolInput("Czy lot jest krajowy (T/N)? ");
        _isConstantClient = _userInputService.GetBoolInput("Czy jesteś stałym klientem (T/N)? ");
        _isFlightSeasonal = IsFlightSeasonal();
        _raportDate = _userInputService.GetRaportDate();
    }

    private bool IsFlightSeasonal()
    {
        var year = _flightDate.Year;
        var month = _flightDate.Month;

        if (month == 7 || month == 8) return true;

        DateOnly easterStart = new DateOnly(year, 3, 20);
        DateOnly easterEnd = new DateOnly(year, 4, 10);

        if (_flightDate >= easterStart && _flightDate <= easterEnd) return true;
        
        DateOnly christmasStart = new DateOnly(year, 12, 20);
        DateOnly christmasEnd = new DateOnly(year + 1, 1, 10);
        
        if (_flightDate >= christmasStart && _flightDate <= christmasEnd) return true;

        return false;
    }

    private string GetSeasonFlightStatus()
    {
        return _isFlightSeasonal ? "Lot w sezonie" : "Lot poza sezonem";
    }

    private string GetFlightTypeMessage()
    {
        return _isDomestic ? "Lot krajowy" : "Lot międzynarodowy";
    }

    private int CalculateDiscount()
    {
        int discount = 0;

        int age = (_raportDate - _birthDate.ToDateTime(TimeOnly.MinValue)).Days / 365;

        if (age < 2)
        {
            if (_isDomestic)
                discount += 80;
            else
                discount += 70;
        }

        if (age >= 2 && age <= 16)
        {
            discount += 10;
        }

        int daysToFlight = (_flightDate.ToDateTime(TimeOnly.MinValue) - _raportDate).Days;
        int fiveMonthsInDays = 180;
        if (daysToFlight >= fiveMonthsInDays)
        {
            discount += 10;
        }

        if (!_isFlightSeasonal && !_isDomestic)
        {
            discount += 15;
        }
        
        if (age >= 18 && _isConstantClient)
        {
            discount += 15;
        }

        if (age < 2)
        {
            if (discount > 80)
            {
                discount = 80;
            }
        }
        else
        {
            if (discount > 30)
            {
                discount = 30;
            }
        }
        
        return discount;
    }
}