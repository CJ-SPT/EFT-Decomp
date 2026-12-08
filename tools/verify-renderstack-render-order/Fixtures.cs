// Recording engine boundaries. These fixtures do not implement Unity or submit GPU work.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public class Object
    {
        public bool Destroyed;

        public static bool operator ==(Object a, Object b)
        {
            if (ReferenceEquals(a, null))
                return ReferenceEquals(b, null) || b.Destroyed;
            if (ReferenceEquals(b, null))
                return a.Destroyed;
            return ReferenceEquals(a, b);
        }

        public static bool operator !=(Object a, Object b) => !(a == b);

        public override bool Equals(object obj) => ReferenceEquals(this, obj);

        public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
    }

    public class ScriptableObject : Object
    {
        public static readonly List<Object> Created = new();
        public static Action<Type> Creating;

        public static T CreateInstance<T>()
            where T : ScriptableObject
        {
            Creating?.Invoke(typeof(T));
            T value = (T)Activator.CreateInstance(typeof(T));
            Created.Add(value);
            return value;
        }
    }

    public class Camera : Object
    {
        public readonly List<string> Calls = new();
        public Action<string> Calling;

        public void AddCommandBuffer(Rendering.CameraEvent evt, Rendering.CommandBuffer buffer)
        {
            string call = $"+{(int)evt}:{buffer?.Name ?? "null"}";
            Calls.Add(call);
            Calling?.Invoke(call);
        }

        public void RemoveCommandBuffer(Rendering.CameraEvent evt, Rendering.CommandBuffer buffer)
        {
            string call = $"-{(int)evt}:{buffer?.Name ?? "null"}";
            Calls.Add(call);
            Calling?.Invoke(call);
        }
    }
}

namespace UnityEngine.Rendering
{
    public enum CameraEvent
    {
        BeforeDepthTexture = 0,
        AfterDepthTexture = 1,
        BeforeGBuffer = 4,
    }

    public class CommandBuffer
    {
        public string Name;

        public override bool Equals(object obj) => obj is CommandBuffer other && other.Name == Name;

        public override int GetHashCode() => Name?.GetHashCode() ?? 0;
    }
}
