// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027D4")]
public sealed class BaseTripwire : ISynchronizableLogic
{
    [Token(Token = "0x400DED4")]
    [FieldOffset(Offset = "0x10")]
    private TripwireSynchronizableObject _tripwireSyncObject;

    [Token(Token = "0x400DED5")]
    [FieldOffset(Offset = "0x18")]
    private SynchronizableObjectType _objectType;

    [Token(Token = "0x400DED6")]
    [FieldOffset(Offset = "0x1C")]
    private bool _lastContactState;

    [Token(Token = "0x400DED7")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ETripwireState? _lastState__BackingField;

    [Token(Token = "0x1700244A")]
    private ISyncEnvironment GameWorld
    {
        [Token(Token = "0x600F887")]
        [Address(RVA = "0xE4E2F0", Offset = "0xE4CCF0", VA = "0x180E4E2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F887 token=0x600F887 RVA=0xE4E2F0"); }
    }

    [Token(Token = "0x1700244B")]
    private ETripwireState? _lastState
    {
        [Token(Token = "0x600F888")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F888 token=0x600F888 RVA=0x710A10"); }
        [Token(Token = "0x600F889")]
        [Address(RVA = "0xE4E350", Offset = "0xE4CD50", VA = "0x180E4E350")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F889 token=0x600F889 RVA=0xE4E350"); }
    }

    [Token(Token = "0x1700244C")]
    private Transform SyncObjectTransform
    {
        [Token(Token = "0x600F88A")]
        [Address(RVA = "0xE4E360", Offset = "0xE4CD60", VA = "0x180E4E360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88A token=0x600F88A RVA=0xE4E360"); }
    }

    [Token(Token = "0x1700244D")]
    private Rigidbody SyncObjectRigidbody
    {
        [Token(Token = "0x600F88B")]
        [Address(RVA = "0xE4E380", Offset = "0xE4CD80", VA = "0x180E4E380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88B token=0x600F88B RVA=0xE4E380"); }
    }

    [Token(Token = "0x600F88C")]
    [Address(RVA = "0xE4E3D0", Offset = "0xE4CDD0", VA = "0x180E4E3D0", Slot = "6")]
    public void SetSyncObject(SynchronizableObject syncObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88C token=0x600F88C RVA=0xE4E3D0");
    }

    [Token(Token = "0x600F88D")]
    [Address(RVA = "0xE4E480", Offset = "0xE4CE80", VA = "0x180E4E480", Slot = "4")]
    public void Init(int objectId, Vector3 position, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88D token=0x600F88D RVA=0xE4E480");
    }

    [Token(Token = "0x600F88E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88E token=0x600F88E RVA=0x6C2000");
    }

    [Token(Token = "0x600F88F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F88F token=0x600F88F RVA=0x6C2000");
    }

    [Token(Token = "0x600F890")]
    [Address(RVA = "0xE4E800", Offset = "0xE4D200", VA = "0x180E4E800", Slot = "8")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F890 token=0x600F890 RVA=0xE4E800");
    }

    [Token(Token = "0x600F891")]
    [Address(RVA = "0xE4F030", Offset = "0xE4DA30", VA = "0x180E4F030")]
    private void ProcessSpawnTripwire(string itemId, string templateId, int playerRaidId, Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F891 token=0x600F891 RVA=0xE4F030");
    }

    [Token(Token = "0x600F892")]
    [Address(RVA = "0xE4F200", Offset = "0xE4DC00", VA = "0x180E4F200")]
    public void TriggerTripwire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F892 token=0x600F892 RVA=0xE4F200");
    }

    [Token(Token = "0x600F893")]
    [Address(RVA = "0xE4F230", Offset = "0xE4DC30", VA = "0x180E4F230", Slot = "11")]
    public void CollisionEnter(Collider colliderComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F893 token=0x600F893 RVA=0xE4F230");
    }

    [Token(Token = "0x600F894")]
    [Address(RVA = "0xE4F510", Offset = "0xE4DF10", VA = "0x180E4F510", Slot = "9")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F894 token=0x600F894 RVA=0xE4F510");
    }

    [Token(Token = "0x600F895")]
    [Address(RVA = "0xE4F560", Offset = "0xE4DF60", VA = "0x180E4F560", Slot = "10")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F895 token=0x600F895 RVA=0xE4F560");
    }

    [Token(Token = "0x600F896")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BaseTripwire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F896 token=0x600F896 RVA=0x6C2000");
    }
}
