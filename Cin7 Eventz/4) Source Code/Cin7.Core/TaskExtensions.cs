using System.Threading.Tasks;

namespace Cin7
{
    public static class TaskExtentions
    {
        public static T RunAsSync<T>(this Task<T> Task)
        {
            return Task.ConfigureAwait(false).GetAwaiter().GetResult();
        }
    }
}