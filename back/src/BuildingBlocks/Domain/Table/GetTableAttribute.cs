namespace Feedback.BuildingBlocks.Domain.Table
{
    public static class GetTableAttribute
    {
        public static string GetTable(Type t)
        {
            TableAttribute? attribute = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            
            if (attribute == null)
            {
                return "Attribute not found";
            }

            return attribute.GetTable();
        }

        public static string GetSchema(Type t)
        {
            TableAttribute? attribute = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            
            if (attribute == null)
            {
                return "Attribute not found";
            }

            return attribute.GetSchema();
        }

        public static string GetFullTable(Type t)
        {
            TableAttribute? attribute = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            
            if (attribute == null)
            {
                return "Attribute not found";
            }

            return $"{attribute.GetSchema()}.{attribute.GetTable()}";
        }
    }
}