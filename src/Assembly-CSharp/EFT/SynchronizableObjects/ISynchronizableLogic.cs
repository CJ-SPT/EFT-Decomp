// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027D6")]
public interface ISynchronizableLogic
{
    [Token(Token = "0x600F89B")]
    void Init(int objectId, Vector3 position, Vector3 rotation);

    [Token(Token = "0x600F89C")]
    void InitStaticObject();

    [Token(Token = "0x600F89D")]
    void SetSyncObject(SynchronizableObject syncObject);

    [Token(Token = "0x600F89E")]
    void ManualUpdate(float deltaTime);

    [Token(Token = "0x600F89F")]
    void UpdateSyncObjectData(ref SynchronizableObjectPacket packet);

    [Token(Token = "0x600F8A0")]
    void TakeFromPool();

    [Token(Token = "0x600F8A1")]
    void ReturnToPool();

    [Token(Token = "0x600F8A2")]
    void CollisionEnter(Collider colliderComponent);
}
