namespace Tumakov_hw11.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class BuildingDeveloperInfoAttribure : Attribute
    {
        public string Developer { get; }
        public string Organization { get; }

        public BuildingDeveloperInfoAttribure(string developer, string organization)
        {
            Developer = developer;
            Organization = organization;
        }
    }
}
