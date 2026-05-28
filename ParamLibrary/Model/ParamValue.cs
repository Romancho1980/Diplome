namespace ParamLibrary.Model
{
    public class ParamValue
    {
        public Guid Id { get; set; }

        //JSON 
        public string JsonValue { get; set; } = string.Empty;

        //Источник
        public string Source { get; set; } = string.Empty;

        //Версия
        public int Version { get; set; }

        //Время получения
        public DateTime TimeStamp { get; set; }

        //Флаг актуальности
        public bool IsActual { get; set; }

        //FK
        public Guid ParameterId { get; set; }
    }
}
