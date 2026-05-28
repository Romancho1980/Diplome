using ParamLibrary.Interfaces;
using System.Text.Json;

namespace ParamLibrary.ParameterSystem.Handlers.Primitive
{
    public class DoubleParameterHandler : IParameterHandler
    {
        public string TypeName => "double";

        public string Serialize(object value)
        {
            return JsonSerializer.Serialize(value);
        }

        public object Deserialize(string json)
        {
            return JsonSerializer.Deserialize<double>(json)!;
        }

        public bool Validate(object value)
        {
            return value is double;
        }
    }
}
