// Test-only dependency shapes. These do not implement or recover either original DLL.
namespace Microsoft.Extensions.ObjectPool
{
    public abstract class ObjectPool<T>
        where T : class
    {
        public abstract T Get();
        public abstract void Return(T value);
    }
}

namespace UnityEngine
{
    public static class Debug
    {
        public static readonly System.Collections.Generic.List<object> Errors = new();
        public static System.Exception Failure;

        public static void LogError(object message)
        {
            Errors.Add(message);
            if (Failure != null)
                throw Failure;
        }
    }
}
