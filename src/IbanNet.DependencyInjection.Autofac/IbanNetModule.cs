using Autofac;
using Autofac.Builder;
using Autofac.Core;
using Autofac.Core.Registration;
using Autofac.Core.Resolving.Pipeline;
using IbanNet.Registry;
using IbanNet.Validation.Rules;

#pragma warning disable CS0618

namespace IbanNet.DependencyInjection.Autofac;

internal class IbanNetModule : Module
{
    private const string RegistryFactoryMarker = "IbanNetRegistryFactory";
    private readonly bool _preserveStaticValidator;
    private readonly List<Action<IActivatingEventArgs<IbanValidatorOptions>>> _ibanValidatorOptionsHandlers;

    public IbanNetModule(bool preserveStaticValidator)
    {
        _preserveStaticValidator = preserveStaticValidator;
        _ibanValidatorOptionsHandlers = new List<Action<IActivatingEventArgs<IbanValidatorOptions>>>();
    }

    public void OnActivated(Action<IActivatingEventArgs<IbanValidatorOptions>> handler)
    {
        _ibanValidatorOptionsHandlers.Add(handler);
    }

    protected override void Load(ContainerBuilder builder)
    {
        base.Load(builder);

        builder.RegisterSource(new RuleRegistrationSource());

        IRegistrationBuilder<IbanValidatorOptions, ConcreteReflectionActivatorData, SingleRegistrationStyle> optionsRegistration = builder
            .RegisterType<IbanValidatorOptions>()
            .AsSelf()
            .SingleInstance();

        foreach (Action<IActivatingEventArgs<IbanValidatorOptions>> handler in _ibanValidatorOptionsHandlers)
        {
            optionsRegistration.OnActivating(handler);
        }

        builder
            .RegisterType<AutofacDependencyResolverAdapter>()
            .As<DependencyResolverAdapter>()
            .IfNotRegistered(typeof(DependencyResolverAdapter))
            .SingleInstance();

        builder
            .Register(context =>
                CreateConfiguredRegistry(context))
            .As<IIbanRegistry>()
            .WithMetadata(RegistryFactoryMarker, true)
            .IfNotRegistered(typeof(IIbanRegistry))
            .SingleInstance();

        builder
            .RegisterType<IbanParser>()
#pragma warning disable CS0618
            .UsingConstructor(() => new IbanParser((IIbanValidator)null!))
#pragma warning restore CS0618
            .As<IIbanParser>()
            .IfNotRegistered(typeof(IIbanParser))
            .SingleInstance();

        builder
            .RegisterType<IbanGenerator>()
            .As<IIbanGenerator>()
            .IfNotRegistered(typeof(IIbanGenerator))
            .SingleInstance();

        builder
            .Register(context =>
            {
                IbanValidatorOptions options = context.Resolve<IbanValidatorOptions>();
                IIbanRegistry registry = context.Resolve<IIbanRegistry>();
                IEnumerable<IIbanValidationRule> rules = options.Rules.Concat(context.Resolve<IEnumerable<IIbanValidationRule>>());
                var validator = new IbanValidator(registry, rules);
                if (!_preserveStaticValidator)
                {
                    Iban.Validator = validator;
                }

                return validator;
            })
            .As<IIbanValidator>()
            .IfNotRegistered(typeof(IIbanValidator))
            .SingleInstance();
    }

    protected override void AttachToComponentRegistration(IComponentRegistryBuilder componentRegistry, IComponentRegistration registration)
    {
        if (!HasRegistryService(registration))
        {
            return;
        }

        bool isIbanNetRegistryFactory = IsIbanNetRegistryFactory(registration);
        registration.PipelineBuilding += (_, pipeline) =>
        {
            pipeline.Use(PipelinePhase.Activation, MiddlewareInsertionMode.EndOfPhase, (context, next) =>
            {
                next(context);
                if (context.Instance is IIbanRegistry registry)
                {
                    OnRegistryActivated(context, registry, isIbanNetRegistryFactory);
                }
            });
        };
    }

    private static IIbanRegistry CreateConfiguredRegistry(IComponentContext context)
    {
        IbanValidatorOptions options = context.Resolve<IbanValidatorOptions>();
        IIbanRegistry configuredRegistry = options.Registry
            ?? throw new InvalidOperationException("The configured IIbanRegistry cannot be null.");
        IIbanRegistryProvider[] registeredProviders = context.Resolve<IEnumerable<IIbanRegistryProvider>>().ToArray();

        if (options.RegistryUsesProviderSource)
        {
            IIbanRegistryProvider[] configuredProviders = configuredRegistry.Providers.ToArray();
            return registeredProviders.Length == 0
                ? configuredRegistry
                : new IbanRegistry(configuredProviders.Concat(registeredProviders));
        }

        if (options.RegistryWasExplicitlyConfigured)
        {
            if (registeredProviders.Length > 0)
            {
                throw new InvalidOperationException("A directly configured IIbanRegistry cannot be combined with IIbanRegistryProvider services.");
            }

            return configuredRegistry;
        }

        return registeredProviders.Length == 0
            ? configuredRegistry
            : new IbanRegistry(registeredProviders);
    }

    private void OnRegistryActivated(ResolveRequestContext context, IIbanRegistry registry, bool isIbanNetRegistryFactory)
    {
        if (!isIbanNetRegistryFactory)
        {
            IbanValidatorOptions options = context.Resolve<IbanValidatorOptions>();
            bool hasProviderServices = context.Resolve<IEnumerable<IIbanRegistryProvider>>().Any();
            bool hasLegacyDirectRegistry = options.RegistryWasExplicitlyConfigured && !options.RegistryUsesProviderSource;
            int directRegistryCount = context.ComponentRegistry.Registrations.Count(registration =>
                HasRegistryService(registration) && !IsIbanNetRegistryFactory(registration));

            if (directRegistryCount != 1 || hasProviderServices || options.RegistryUsesProviderSource || hasLegacyDirectRegistry)
            {
                throw new InvalidOperationException("A directly registered IIbanRegistry cannot be combined with provider services, another direct registry, or a separately configured registry.");
            }
        }

        if (!_preserveStaticValidator)
        {
            IbanRegistry.Current = registry;
        }
    }

    private static bool HasRegistryService(IComponentRegistration registration)
    {
        return registration.Services.OfType<TypedService>().Any(service => service.ServiceType == typeof(IIbanRegistry));
    }

    private static bool IsIbanNetRegistryFactory(IComponentRegistration registration)
    {
        return registration.Metadata.TryGetValue(RegistryFactoryMarker, out object? value) && value is true;
    }
}

#pragma warning restore CS0618