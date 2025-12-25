using RabatNaLoty.Helpers;

namespace RabatNaLoty.Services;

public class UserInputService {
    private readonly BoolInputParser _boolParser;
    private readonly string _dateFormat = "yyyy-MM-dd";
    private readonly DateTime _now = DateTime.Now;
    private readonly UserInputValidator _validator;

    public UserInputService() {
        _validator = new UserInputValidator();
        _boolParser = new BoolInputParser();
    }

    public DateOnly GetBirthDate() {
        while (true) {
            Console.WriteLine($"Podaj swoją datę urodzenia w formacie {_dateFormat.ToUpper()}: ");
            var input = Console.ReadLine();
        
            if (!_validator.ValidateDate(input, _dateFormat, out var result)) {
                Console.WriteLine("\nNieprawidłowy format daty.\n");
                continue;
            }

            if (DateOnly.FromDateTime(_now) <= result) {
                Console.WriteLine("\nDostaniesz rabat dopiero jak się urodzisz :)\n");
                continue;
            }

            return result;
        }
    }

    public DateOnly GetFlightDate() {
        while (true) {
            Console.WriteLine($"Podaj datę lotu w formacie {_dateFormat.ToUpper()}: ");

            var input = Console.ReadLine();
            var isValid = _validator.ValidateDate(input, _dateFormat, out var result);

            if (!isValid) {
                Console.WriteLine("\nNieprawidłowy format daty.\n");
                continue;
            }

            return result;
        }
    }

    public bool GetBoolInput(string message) {
        while (true) {
            Console.WriteLine(message);

            var input = Console.ReadLine();
            var isValid = _validator.ValidateBoolInput(input);

            if (!isValid) {
                Console.WriteLine("\nNieprawidłowy format danych.\n");
                continue;
            }

            return _boolParser.Parse(input!);
        }
    }

    public DateTime GetRaportDate() {
        return _now;
    }
}