using System.Globalization;
using RabatNaLoty.Helpers;

namespace RabatNaLoty.Services;

public class UserInputService
{
    private readonly UserInputValidator _validator;
    private readonly BoolInputParser _boolParser;
    private readonly string _dateFormat = "yyyy-MM-dd";
    private readonly DateTime _now = DateTime.Now;

    public UserInputService()
    {
        _validator = new UserInputValidator();
        _boolParser = new BoolInputParser();
    }
    
    public DateOnly GetBirthDate()
    {
        Console.WriteLine($"Podaj swoją datę urodzenia w formacie {_dateFormat.ToUpper()}: ");
        
        var input = Console.ReadLine();
        var isValid = _validator.ValidateDate(input, _dateFormat, out DateOnly result);

        if (!isValid)
        {
            Console.WriteLine("\nNieprawidłowy format daty.\n");
            GetBirthDate();
        }

        if (DateOnly.FromDateTime(_now) <= result)
        {
            Console.WriteLine("\nDostaniesz rabat dopiero jak się urodzisz :)\n");
            GetBirthDate();
        }
        
        return result;
    }

    public DateOnly GetFlightDate()
    {
        Console.WriteLine($"Podaj datę lotu w formacie {_dateFormat.ToUpper()}: ");
        
        var input = Console.ReadLine();
        var isValid = _validator.ValidateDate(input, _dateFormat, out DateOnly result);

        if (!isValid)
        {
            Console.WriteLine("\nNieprawidłowy format daty.\n");
            GetFlightDate();
        }

        return result;
    }

    public bool GetBoolInput(string message)
    {
        Console.WriteLine(message);

        var input = Console.ReadLine();
        var isValid = _validator.ValidateBoolInput(input);

        if (!isValid)
        {
            Console.WriteLine("\nNieprawidłowy format danych.\n");
            GetBoolInput(message);
        }

        return _boolParser.Parse(input!);
    }

    public DateTime GetRaportDate()
    {
        return _now;
    }
}