namespace Feedback.BuildingBlocks.Domain.Column
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ColumnAttribute : Attribute
    {
        private readonly string name;
        private readonly string type;

        public ColumnAttribute(string name, string type)
        {
            this.name = name;
            this.type = type;     
        }

        public string GetName() 
        {
            return name;
        }

        public string GetColumnType() 
        {
            return type;
        }
    }
}