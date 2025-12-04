namespace DeveloperInfoAttributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct |
                AttributeTargets.Interface | AttributeTargets.Method |
                AttributeTargets.Property, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string DevelopmentDate { get; }

        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
            DevelopmentDate = DateTime.Now.ToString("dd.MM.yyyy");
        }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            DeveloperName = developerName;
            DevelopmentDate = developmentDate;
        }

        public override string ToString()
        {
            return $"Разработчик: {DeveloperName}, Дата: {DevelopmentDate}";
        }
    }

}
