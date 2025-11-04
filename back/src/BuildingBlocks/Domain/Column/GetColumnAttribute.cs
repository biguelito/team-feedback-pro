using System.Reflection;

namespace Feedback.BuildingBlocks.Domain.Column
{
    public static class GetColumnAttribute
    {
        public static string GetName(Type t, string fieldName)
        {
            FieldInfo? field = t.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);

            if (field == null)
            {
                return "Field not found"; 
            }

            ColumnAttribute? attribute = field.GetCustomAttribute<ColumnAttribute>();
            if (attribute == null)
            {
                return "Attribute not found";
            }

            return attribute.GetName();
        }

        public static string GetColumnType(Type t, string fieldName)
        {
            FieldInfo? field = t.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);

            if (field == null)
            {
                return "Field not found"; 
            }

            ColumnAttribute? attribute = field.GetCustomAttribute<ColumnAttribute>();
            if (attribute == null)
            {
                return "Attribute not found";
            }

            return attribute.GetColumnType();
        }
    }
}