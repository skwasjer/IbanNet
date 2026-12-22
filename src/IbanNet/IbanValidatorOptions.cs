using IbanNet.Registry;
using IbanNet.Validation.Rules;

namespace IbanNet;

/// <summary>
/// Options for <see cref="IbanValidator" />.
/// </summary>
#pragma warning disable S1133 // Retained for compatibility until the legacy options API is removed in vNext.
[Obsolete("Register IIbanRegistryProvider and IIbanValidationRule services, or construct IbanValidator with an IIbanRegistry and rules. This type will be removed in a future major release.")]
#pragma warning restore S1133
public class IbanValidatorOptions
{
    private IIbanRegistry _registry = IbanRegistry.Default;

    /// <summary>
    /// Gets or sets the IBAN country registry factory. Defaults to <see cref="IbanRegistry.Default" />.
    /// </summary>
    public IIbanRegistry Registry
    {
        get => _registry;
        set
        {
            _registry = value;
            RegistryUsesProviderSource = false;
            RegistryWasExplicitlyConfigured = true;
        }
    }

    internal bool RegistryUsesProviderSource { get; set; }
    internal bool RegistryWasExplicitlyConfigured { get; private set; }

    /// <summary>
    /// Gets custom rules to apply after built-in IBAN validation has taken place.
    /// </summary>
    public ICollection<IIbanValidationRule> Rules { get; internal init; } = new List<IIbanValidationRule>();
}
