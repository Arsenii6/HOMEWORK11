namespace DeveloperInfoAttributes1
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public class DeveloperInfoAttribute1 : Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }
        public DateTime CreationDate { get; }

        public DeveloperInfoAttribute1(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
            CreationDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Разработчик: {DeveloperName}, Организация: {Organization}, Дата создания: {CreationDate:dd.MM.yyyy}";
        }
    }
}
