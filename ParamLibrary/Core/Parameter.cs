namespace ParamLibrary.Core
{
    public class Parameter
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string ParameterType { get; set; } = string.Empty;
        public List<ParamValue> Values { get; set; } = [];
    }
}
