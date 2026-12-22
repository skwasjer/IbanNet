using System.Diagnostics;
using System.Runtime.InteropServices;
using IbanNet.Registry;
using IbanNet.Validation;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;

namespace IbanNet;

/// <summary>
/// Represents the default IBAN validator.
/// </summary>
public sealed class IbanValidator : IIbanValidator
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly List<IIbanValidationRule> _rules;

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanValidator" /> class.
    /// </summary>
    public IbanValidator()
        : this(IbanRegistry.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanValidator" /> class using specified <paramref name="registry" />.
    /// </summary>
    /// <param name="registry">The IBAN registry to use.</param>
    public IbanValidator(IIbanRegistry registry)
        : this(registry, [])
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanValidator" /> class using specified <paramref name="registry" /> and <paramref name="rules" />.
    /// </summary>
    /// <param name="registry">The IBAN registry to use.</param>
    /// <param name="rules">A list of additional (custom) rules to run after the built-in validation.</param>
    public IbanValidator(IIbanRegistry registry, IEnumerable<IIbanValidationRule> rules)
    {
        if (registry is null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        if (rules is null)
        {
            throw new ArgumentNullException(nameof(rules));
        }

        SupportedCountries = registry;
        _rules = new DefaultValidationRuleResolver(registry, rules).GetRules().ToList();
    }

    /// <summary>
    /// Gets the supported countries.
    /// </summary>
    public IIbanRegistry SupportedCountries { get; }

    /// <summary>
    /// Validates the specified IBAN for correctness.
    /// </summary>
    /// <param name="iban">The IBAN value.</param>
    /// <returns>a validation result, indicating if the IBAN is valid or not</returns>
    public ValidationResult Validate(string? iban)
    {
        var context = new ValidationRuleContext(iban ?? string.Empty);
        ErrorResult? error = null;

#if NET10_0_OR_GREATER
        foreach (ref readonly IIbanValidationRule rule in CollectionsMarshal.AsSpan(_rules))
#else
        foreach (IIbanValidationRule rule in _rules)
#endif
        {
            try
            {
                ValidationRuleResult result = rule.Validate(context);
                error = result as ErrorResult;
                if (result is CountryResolvedResult cr)
                {
                    context = context with { Country = cr.Country };
                }
            }
            catch (Exception ex)
            {
                error = new ExceptionResult(ex);
            }

            if (error is not null)
            {
                break;
            }
        }

        return new ValidationResult
        {
            AttemptedValue = iban,
            Country = context.Country,
            Error = error
        };
    }
}
