namespace ParamLibrary.Interfaces
{
    public interface IParameterHandler
    {

        /// <summary>
        /// Уникальное имя типа
        /// </summary>
        string TypeName { get; }

        /// <summary>
        /// Сериализация объекта в JSON
        /// </summary>
        string Serialize(object value);

        /// <summary>
        /// Десериализация JSON в объект
        /// </summary>
        object Deserialize(string json);

        /// <summary>
        /// Проверка значения
        /// </summary>
        bool Validate(object value);
    }
}
