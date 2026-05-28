using ParamLibrary.ValueObject;

namespace Demo.Entity.TestGeoSystem
{
    public class GeoSystem_01
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // ВСЕ параметры в JSON
        public ParameterCollection Params { get; set; }
    }
}
