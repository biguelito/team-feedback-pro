using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Feedback.BuildingBlocks.Infrastructure
{
    public class DateTimeValueConverter: ValueConverter<DateTime?, DateTime?>
    {
        public DateTimeValueConverter(ConverterMappingHints? mappingHints = null)
        : base(
            dt => dt.HasValue ? (dt.Value.Kind == DateTimeKind.Utc ? dt : dt.Value.ToUniversalTime()) : null,
            dt => dt.HasValue ? DateTime.SpecifyKind(dt.Value, DateTimeKind.Utc) : null,
            mappingHints)
    {
        }
    }
}