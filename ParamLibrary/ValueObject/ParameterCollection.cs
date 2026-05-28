using ParamLibrary.Model;

namespace ParamLibrary.ValueObject
{
    // ParameterCollection — это DTO-контейнер.

    public class ParameterCollection
    {
        public List<Parameter> Parameters { get; set; } = [];
    }
}
