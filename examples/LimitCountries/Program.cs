using IbanNet;
using IbanNet.Registry;
using IbanNet.Validation.Rules;

var validator = new IbanValidator(IbanRegistry.Default, [new AcceptCountryRule(["NL", "DE"])]);

TryValidate("NL91ABNA0417164300");
TryValidate("BE68539007547034"); // Not allowed
TryValidate("FR1420041010050500013M02606"); // Not allowed
TryValidate("DE89370400440532013000");

void TryValidate(string iban)
{
    ValidationResult result = validator.Validate(iban);
    Console.WriteLine($"{result.Country!.TwoLetterISORegionName}: {result.Error?.ErrorMessage ?? "Success"}");
}
