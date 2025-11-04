using System.Reflection;
using Feedback.Modules.Messages.Application.Contracts;

namespace Feedback.Modules.Messages.Infrastructure.Configuration
{
    internal static class Assemblies
    {
        public static  readonly Assembly Application = typeof(IMessagesModule).Assembly;
    }
}