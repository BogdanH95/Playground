using System.Reflection;

namespace Library.API.Endpoints.Internal;

public static class EndpointExtensions
{
    public static void AddEndpoints<TMarker>(this IServiceCollection services,
         IConfiguration configuration)
    {
        AddEndpoints(services, typeof(TMarker), configuration);
    }
    public static void AddEndpoints(this IServiceCollection services,
        Type typeMarker, IConfiguration configuration)
    {
        var endpointsTypes = GetEndpointTypesFromAssemblyContaining(typeMarker);
        
        foreach (var endpointsType in endpointsTypes)
        {
            endpointsType.GetMethod(nameof(IEndpoints.AddServices))!
                .Invoke(null, [services, configuration]);
        }
    }

  

    public static void UseEndpoints<TMarker>(this IApplicationBuilder app)
    {
        UseEndpoints(app, typeof(TMarker));
    }
    public static void UseEndpoints(this IApplicationBuilder app, Type typeMarker)
    {
        var endpointsTypes = GetEndpointTypesFromAssemblyContaining(typeMarker);
        
        foreach (var endpointsType in endpointsTypes)
        {
            endpointsType.GetMethod(nameof(IEndpoints.DefineEndpoints))!
                .Invoke(null, [app]);
        }
    }
    
    private static IEnumerable<TypeInfo> GetEndpointTypesFromAssemblyContaining(Type typeMarker)
    {
        var endpointsTypes = typeMarker.Assembly.DefinedTypes
            .Where(x => !x.IsAbstract && !x.IsInterface 
                                      && typeof(IEndpoints).IsAssignableFrom(x));
        return endpointsTypes;
    }

    
}