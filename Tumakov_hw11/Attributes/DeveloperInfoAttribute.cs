namespace Tumakov_hw11.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string Developer { get; }
        public DateTime? DevelopmentDate { get; set; }

        public DeveloperInfoAttribute(string developer)
        {
            Developer = developer;
        }
        public DeveloperInfoAttribute(string developer, string date)
        {
            Developer = developer;
            DateTime.TryParse(date, out DateTime DevelopmentDate);
        }
    }
}
