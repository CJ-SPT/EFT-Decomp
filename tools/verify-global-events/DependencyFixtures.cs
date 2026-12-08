// Test-only dependency shapes. No original DLL/plugin body is executed here.
using System;
using System.Collections.Generic;

namespace BitPacking
{
    public interface IBitWriterStream
    {
        void Write(bool value);
        void Write(int value);
    }

    public interface IBitReaderStream
    {
        bool ReadBool();
        int ReadInt32();
    }
}

namespace Newtonsoft.Json
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class JsonIgnoreAttribute : Attribute { }
}

namespace UnityEngine
{
    public static class Debug
    {
        public static readonly List<object> Errors = new();
        public static Exception Failure;

        public static void LogError(object value)
        {
            Errors.Add(value);
            if (Failure != null)
                throw Failure;
        }
    }
}

namespace EFT.DataProviding
{
    public interface IDataContainer : IDisposable { }

    public interface ISyncDataContainer : IDataContainer
    {
        bool IsUpdated { get; set; }
        void Serialize(ref BitPacking.IBitWriterStream writerStream, bool isFullUpdate = false);
        void Deserialize(ref BitPacking.IBitReaderStream readerStream, int sourcePlayerRaideId);
    }

    public enum EDataLifeTime
    {
        ApplicationLifecycle = 0,
        Raid = 1,
    }

    public static class DataProvider
    {
        public static readonly Dictionary<Type, object> Values = new();
        public static Action BeforeCreate;
        public static int Creates;
        public static EDataLifeTime LastLifetime;

        public static bool CreateData<T>(EDataLifeTime lifetime)
        {
            Creates++;
            LastLifetime = lifetime;
            BeforeCreate?.Invoke();
            if (Values.ContainsKey(typeof(T)))
                return false;
            Values.Add(typeof(T), Activator.CreateInstance(typeof(T)));
            return true;
        }

        public static T GetData<T>()
            where T : IDataContainer => Values.TryGetValue(typeof(T), out object value) ? (T)value : default;

        public static void Reset()
        {
            Values.Clear();
            BeforeCreate = null;
            Creates = 0;
        }
    }
}
