
using ParamLibrary.Interfaces;

namespace ParamLibrary.Core.Factories
{
    public class ParameterHandlerFactory
    {
        private readonly Dictionary<string, IParameterHandler> _handlers;

        public ParameterHandlerFactory(IEnumerable<IParameterHandler> handlers)
        {
            _handlers = handlers.ToDictionary(h => h.TypeName);
        }

        public IParameterHandler GetHandler(string typeName)
        {
            if (_handlers.TryGetValue(typeName, out var handler))
                return handler;

            throw new NotSupportedException($"Handler for type '{typeName}' is not registered.");
        }

        public bool TryGetHandler(string typeName, out IParameterHandler? handler)
        {
            return _handlers.TryGetValue(typeName, out handler);
        }
    }
}
