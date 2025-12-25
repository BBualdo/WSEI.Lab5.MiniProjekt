using RabatNaLoty.Services;

var userInputService = new UserInputService();

DateOnly birthDate = userInputService.GetBirthDate();
DateOnly flightDate = userInputService.GetFlightDate();
bool isDomestic = userInputService.GetBoolInput("Czy lot jest krajowy (T/N)? ");
bool isConstant = userInputService.GetBoolInput("Czy jesteś stałym klientem (T/N)? ");

Console.WriteLine($"Data urodzenia: {birthDate}");
Console.WriteLine($"Data lotu: {flightDate}");
Console.WriteLine($"Krajowy: {isDomestic}");
Console.WriteLine($"Stały klient: {isConstant}");