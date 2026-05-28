namespace ParamLibrary.Model
{
    public class Parameter
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public List<ParamValue> Values { get; set; } = [];
    }
}
