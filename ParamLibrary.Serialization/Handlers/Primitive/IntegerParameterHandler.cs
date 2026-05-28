using ParamLibrary.Interfaces;
using System.Text.Json;

namespace ParamLibrary.ParameterSystem.Handlers.Primitive
{
    public class IntegerParameterHandler : IParameterHandler
    {
        public string TypeName => "integer";

        public string Serialize(object value)
        {
            return JsonSerializer.Serialize(value);
        }

        public object Deserialize(string json)
        {
            return JsonSerializer.Deserialize<int>(json)!;
        }

        public bool Validate(object value)
        {
            return value is int;
        }
    }
}
