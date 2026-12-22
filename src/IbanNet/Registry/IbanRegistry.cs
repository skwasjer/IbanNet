using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using IbanNet.Registry.Swift;
#if NET10_0_OR_GREATER
using System.Collections.Frozen;
#endif

namespace IbanNet.Registry;

/// <summary>
/// Represents a registry of IBAN countries.
/// </summary>
public class IbanRegistry : IIbanRegistry
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private IReadOnlyDictionary<string, IbanCountry>? _dictionary;
    private readonly IReadOnlyList<IIbanRegistryProvider> _providers;
    private readonly Func<IbanCountry, bool>? _filter;
    private readonly object _syncObject = new();

    /// <summary>
    /// Gets the default IBAN registry initialized with all the built-in countries.
    /// </summary>
    public static IbanRegistry Default { get; } = new([new SwiftRegistryProvider()]);

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private static IIbanRegistry _current = Default;

    /// <summary>
    /// Gets or sets the current IBAN registry used by static parsing and conversion fallbacks.
    /// </summary>
    /// <remarks>This is process-wide state. Use an explicitly injected registry for per-request or multi-tenant scenarios.</remarks>
    [AllowNull]
    public static IIbanRegistry Current
    {
        get => _current;
        set => _current = value ?? Default;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="IbanRegistry" />.
    /// </summary>
    // ReSharper disable once EmptyConstructor
    public IbanRegistry()
        : this([])
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="IbanRegistry" /> using the specified registry providers.
    /// </summary>
    /// <param name="providers">The registry providers to use. The sequence is copied and cannot be modified through the registry.</param>
    public IbanRegistry(IEnumerable<IIbanRegistryProvider> providers)
    {
        _providers = CreateReadOnlyProviders(providers);
    }

    internal IbanRegistry(Func<IbanCountry, bool> filter, IEnumerable<IIbanRegistryProvider> providers)
        : this(providers)
    {
        _filter = filter ?? throw new ArgumentNullException(nameof(filter));
    }

    /// <inheritdoc />
    public IEnumerator<IbanCountry> GetEnumerator()
    {
        return Dictionary.Values.OrderBy(c => c.TwoLetterISORegionName, StringComparer.OrdinalIgnoreCase).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <inheritdoc />
    public int Count => Dictionary.Count;

    /// <summary>
    /// Gets a read-only snapshot of the registry providers.
    /// </summary>
    /// <remarks>The returned list cannot be modified. Supply providers through the constructor that accepts a provider sequence.</remarks>
    public IReadOnlyList<IIbanRegistryProvider> Providers => _providers;

    /// <inheritdoc />
    // ReSharper disable once InconsistentNaming
    public bool TryGetValue(string twoLetterISORegionName, [NotNullWhen(true)] out IbanCountry? country) => Dictionary.TryGetValue(twoLetterISORegionName, out country);

    /// <inheritdoc />
    // ReSharper disable once InconsistentNaming
    public IbanCountry this[string twoLetterISORegionName] => Dictionary[twoLetterISORegionName];

    /// <summary>
    /// Gets the registry mapped as dictionary by country code.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private IReadOnlyDictionary<string, IbanCountry> Dictionary
    {
        get
        {
            if (_dictionary is not null)
            {
                return _dictionary;
            }

            lock (_syncObject)
            {
                if (_dictionary is not null)
                {
                    return _dictionary;
                }

                IEnumerable<KeyValuePair<string, IbanCountry>> countries = Providers
                    .SelectMany(p => _filter is null ? p : p.Where(_filter))
                    // In case of duplicate country codes, select the first.
                    .GroupBy(c => c.TwoLetterISORegionName)
                    .Select(g => new KeyValuePair<string, IbanCountry>(g.Key, g.First()));
                return _dictionary = Freeze(countries);
            }
        }
    }

    private static ReadOnlyCollection<IIbanRegistryProvider> CreateReadOnlyProviders(IEnumerable<IIbanRegistryProvider> providers)
    {
        return new ReadOnlyCollection<IIbanRegistryProvider>(providers?.ToList() ?? throw new ArgumentNullException(nameof(providers)));
    }

#if NET10_0_OR_GREATER
    private static FrozenDictionary<string, IbanCountry> Freeze(IEnumerable<KeyValuePair<string, IbanCountry>> dictionary)
    {
        return dictionary.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
#else
    private static ReadOnlyDictionary<string, IbanCountry> Freeze(IEnumerable<KeyValuePair<string, IbanCountry>> dictionary)
    {
        return new ReadOnlyDictionary<string, IbanCountry>(dictionary
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value,
                StringComparer.OrdinalIgnoreCase
            )
        );
#endif
    }
}
