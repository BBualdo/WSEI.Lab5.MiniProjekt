using System.Globalization;

namespace RabatNaLoty.Helpers;

public class UserInputValidator
{
    public bool ValidateDate(string? input, string format, out DateOnly result)
    {
        var isValid = DateOnly.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None,
            out result);
        
        return isValid;
    }
    
    public bool ValidateBoolInput(string? input)
    {
        if (input == null)
            return false;
        
        if (input.ToUpper() != "T" && input.ToUpper() != "N")
            return false;

        return true;
    }
}