using Microsoft.Extensions.DependencyInjection;
using ParamLibrary.Interfaces;
using ParamLibrary.Serialization.Handlers.Primitive;

namespace ParamLibrary.Serialization.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует все стандартные обработчики примитивных типов как синглтоны.
        /// </summary>
        public static IServiceCollection AddParamLibrarySerialization(this IServiceCollection services)
        {
            services.AddSingleton<IParameterHandler, StringParameterHandler>();
            services.AddSingleton<IParameterHandler, DoubleParameterHandler>();
            services.AddSingleton<IParameterHandler, IntegerParameterHandler>();
            return services;
        }
    }
}
