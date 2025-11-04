using Feedback.BuildingBlocks.Domain.Column;
using Feedback.BuildingBlocks.Domain.Table;

namespace Feedback.BuildingBlocks.Domain
{
    public abstract class IProvider
    {
        public string GetColumn<T>(string fieldName)
        {
            return GetColumnAttribute.GetName(typeof(T), fieldName);
        }              
        
        public string GetFullTable<T>()
        {
            return GetTableAttribute.GetFullTable(typeof(T));
        }       
    }
}