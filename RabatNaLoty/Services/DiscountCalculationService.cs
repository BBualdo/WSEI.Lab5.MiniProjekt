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

    private void CollectData()
    {
        _birthDate = _userInputService.GetBirthDate();
        _flightDate = _userInputService.GetFlightDate();
        _isDomestic = _userInputService.GetBoolInput("Czy lot jest krajowy (T/N)? ");
        _isConstantClient = _userInputService.GetBoolInput("Czy jesteś stałym klientem (T/N)? ");
        _isFlightSeasonal = IsFlightSeasonal();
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
}