using Microsoft.Extensions.DependencyInjection;
using NetMediate;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection;
using System.Text;

namespace FluxMediation;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFluxMediation(this IServiceCollection services)
    {
        var types = GetAllTypesWithAttribute<AutomationAttribute>();

        // must avaliate the automated handlers

        return services;
    }

    public static ImmutableArray<Type> GetAllTypesWithAttribute<TAttribute>() where TAttribute : Attribute
    {
        var result = new List<Type>();

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            IEnumerable<Type> types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).OfType<Type>();
            }
            catch
            {
                continue;
            }

            foreach (var type in types)
            {
                try
                {
                    if (type.GetCustomAttributes(typeof(TAttribute), inherit: true).Length != 0)
                        result.Add(type);
                }
                catch
                {
                    // Skip problematic types
                }
            }
        }

        return [.. result];
    }
}
