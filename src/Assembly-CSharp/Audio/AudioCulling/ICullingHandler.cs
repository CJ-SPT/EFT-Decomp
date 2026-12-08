// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x2001230")]
public interface ICullingHandler<T>
{
    [Token(Token = "0x6007706")]
    Vector3 GetPosition(T obj);

    [Token(Token = "0x6007707")]
    float GetSqrMaxDistance(T obj, bool wasInRange);

    [Token(Token = "0x6007708")]
    void OnEnterRange(T obj);

    [Token(Token = "0x6007709")]
    void OnExitRange(T obj);

    [Token(Token = "0x600770A")]
    void UpdatePriority(T obj, float sqrDistance, float sqrMaxDistance);

    [Token(Token = "0x600770B")]
    bool IsValid(T obj);

    [Token(Token = "0x600770C")]
    void RegisterInHandler(T obj, bool restartSource = false);

    [Token(Token = "0x600770D")]
    void RemoveFromHandler(T obj);

    [Token(Token = "0x600770E")]
    void ClearCache();

    [Token(Token = "0x600770F")]
    void OnAfterRegister(T obj, Transform listenerTransform, bool wasAlreadyRegistered);

    [Token(Token = "0x6007710")]
    void TickCulled(T obj);
}
