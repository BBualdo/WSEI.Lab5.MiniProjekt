namespace RabatNaLoty.Helpers;

public class BoolInputParser
{
    public bool Parse(string input)
    {
        return input.ToUpper() == "T";
    }
}