// REVIEWED HOST INTERFACES. Original abstract contracts and native-backed default collection.
// Evidence: evidence/renderstack-object-observer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AC")]
public interface IRenderStackObjectHost : IFeature
{
    [Token(Token = "0x60018B0")]
    void Collect();

    [Token(Token = "0x60018B1")]
    void Flush();
}

[Token(Token = "0x20003AD")]
public interface IRenderStackObjectHost<T> : IRenderStackObjectHost, IFeature
    where T : RenderStackObject
{
    [Token(Token = "0x60018B2")]
    void Register(T item);

    [Token(Token = "0x60018B3")]
    void Unregister(T item);

    [Token(Token = "0x60018B4")]
    void Changed(T item);

    [Token(Token = "0x60018B5")]
    void IRenderStackObjectHost.Collect()
    {
        // Reimplemented token=0x060018B5; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        foreach (T item in UnityEngine.Object.FindObjectsByType<T>())
        {
            Register(item);
        }
    }
}
