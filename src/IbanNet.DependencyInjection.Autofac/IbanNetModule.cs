using Autofac;
using Autofac.Builder;
using Autofac.Core;
using Autofac.Core.Registration;
using Autofac.Core.Resolving.Pipeline;
using IbanNet.Registry;
using IbanNet.Validation.Rules;

namespace IbanNet.DependencyInjection.Autofac;

internal class IbanNetModule : Module
{
    private const string RegistryFactoryMarker = "IbanNetRegistryFactory";
    private readonly bool _preserveCurrentRegistry;

    public IbanNetModule(bool preserveCurrentRegistry)
    {
        _preserveCurrentRegistry = preserveCurrentRegistry;
    }

    protected override void Load(ContainerBuilder builder)
    {
        base.Load(builder);

        builder
            .Register(context =>
                CreateConfiguredRegistry(context)
            )
            .As<IIbanRegistry>()
            .WithMetadata(RegistryFactoryMarker, true)
            .IfNotRegistered(typeof(IIbanRegistry))
            .SingleInstance();

        builder
            .RegisterType<IbanParser>()
            .AsSelf()
            .IfNotRegistered(typeof(IbanParser))
            .SingleInstance();

        builder
            .Register(context => context.Resolve<IbanParser>())
            .As<IIbanParser>()
            .IfNotRegistered(typeof(IIbanParser))
            .SingleInstance();

#if USE_SPANS
        builder
            .Register(context => context.Resolve<IbanParser>())
            .As<IIbanSpanParser>()
            .IfNotRegistered(typeof(IIbanSpanParser))
            .SingleInstance();
#endif

        builder
            .RegisterType<IbanGenerator>()
            .As<IIbanGenerator>()
            .IfNotRegistered(typeof(IIbanGenerator))
            .SingleInstance();

        builder
            .Register(context =>
            {
                IIbanRegistry registry = context.Resolve<IIbanRegistry>();
                IEnumerable<IIbanValidationRule> rules = context.Resolve<IEnumerable<IIbanValidationRule>>();
                return new IbanValidator(registry, rules);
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

    private static IbanRegistry CreateConfiguredRegistry(IComponentContext context)
    {
        IIbanRegistryProvider[] registeredProviders = context.Resolve<IEnumerable<IIbanRegistryProvider>>().ToArray();
        return registeredProviders.Length == 0
            ? IbanRegistry.Default
            : new IbanRegistry(registeredProviders);
    }

    private void OnRegistryActivated(ResolveRequestContext context, IIbanRegistry registry, bool isIbanNetRegistryFactory)
    {
        if (!isIbanNetRegistryFactory)
        {
            bool hasProviderServices = context.Resolve<IEnumerable<IIbanRegistryProvider>>().Any();
            int directRegistryCount = context.ComponentRegistry.Registrations.Count(registration =>
                HasRegistryService(registration) && !IsIbanNetRegistryFactory(registration));

            if (directRegistryCount != 1 || hasProviderServices)
            {
                throw new InvalidOperationException("A directly registered IIbanRegistry cannot be combined with provider services or another direct registry.");
            }
        }

        if (!_preserveCurrentRegistry)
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