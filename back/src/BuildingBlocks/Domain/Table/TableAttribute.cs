namespace Feedback.BuildingBlocks.Domain.Table
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute : Attribute
    {
        private readonly string schema;
        private readonly string table;

        public TableAttribute(string schema, string table)
        {
            this.schema = schema;
            this.table = table;
        }

        public string GetSchema() 
        {
            return schema;
        }
        
        public string GetTable() 
        {
            return table;
        }
    }
}