// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Mirror;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027DA")]
public class SynchronizableObject : SerializedMonoBehaviour
{
    [Token(Token = "0x400DEDD")]
    [FieldOffset(Offset = "0x60")]
    private ISynchronizableLogic _syncLogic;

    [Token(Token = "0x400DEDE")]
    [FieldOffset(Offset = "0x68")]
    public SynchronizableObjectType Type;

    [Token(Token = "0x400DEDF")]
    [FieldOffset(Offset = "0x6C")]
    public int ObjectId;

    [Token(Token = "0x400DEE0")]
    [FieldOffset(Offset = "0x70")]
    public int UniqueId;

    [Token(Token = "0x400DEE1")]
    [FieldOffset(Offset = "0x74")]
    public bool IsActive;

    [Token(Token = "0x400DEE2")]
    [FieldOffset(Offset = "0x75")]
    public bool IsInited;

    [Token(Token = "0x400DEE3")]
    [FieldOffset(Offset = "0x76")]
    public bool IsStatic;

    [Token(Token = "0x400DEE4")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private ESynchronizableObjectState? ObjectState__BackingField;

    [Token(Token = "0x400DEE5")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<SynchronizableObject> m_OnUpdateRequired;

    [Token(Token = "0x1700244E")]
    public ESynchronizableObjectState? ObjectState
    {
        [Token(Token = "0x600F8A8")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8A8 token=0x600F8A8 RVA=0x722900"); }
        [Token(Token = "0x600F8A9")]
        [Address(RVA = "0xE50250", Offset = "0xE4EC50", VA = "0x180E50250")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8A9 token=0x600F8A9 RVA=0xE50250"); }
    }

    [Token(Token = "0x1700244F")]
    public ISynchronizableLogic Logic
    {
        [Token(Token = "0x600F8AC")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x0600F8AC nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._syncLogic;
        }
    }

    [Token(Token = "0x140002EC")]
    public event Action<SynchronizableObject> OnUpdateRequired
    {
        [Token(Token = "0x600F8AA")]
        [Address(RVA = "0xE50260", Offset = "0xE4EC60", VA = "0x180E50260")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8AA token=0x600F8AA RVA=0xE50260"); }
        [Token(Token = "0x600F8AB")]
        [Address(RVA = "0xE50380", Offset = "0xE4ED80", VA = "0x180E50380")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8AB token=0x600F8AB RVA=0xE50380"); }
    }

    [Token(Token = "0x600F8AD")]
    [Address(RVA = "0xE504A0", Offset = "0xE4EEA0", VA = "0x180E504A0")]
    public void Init(int objectId, Vector3 position, Vector3 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8AD token=0x600F8AD RVA=0xE504A0");
    }

    [Token(Token = "0x600F8AE")]
    [Address(RVA = "0xE505B0", Offset = "0xE4EFB0", VA = "0x180E505B0")]
    public void InitStaticObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8AE token=0x600F8AE RVA=0xE505B0");
    }

    [Token(Token = "0x600F8AF")]
    [Address(RVA = "0xE50600", Offset = "0xE4F000", VA = "0x180E50600")]
    public void SetLogic(ISynchronizableLogic synchronizableLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8AF token=0x600F8AF RVA=0xE50600");
    }

    [Token(Token = "0x600F8B0")]
    [Address(RVA = "0xE50720", Offset = "0xE4F120", VA = "0x180E50720")]
    public void UpdateSyncObjectData(ref SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B0 token=0x600F8B0 RVA=0xE50720");
    }

    [Token(Token = "0x600F8B1")]
    [Address(RVA = "0xE507F0", Offset = "0xE4F1F0", VA = "0x180E507F0")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B1 token=0x600F8B1 RVA=0xE507F0");
    }

    [Token(Token = "0x600F8B2")]
    [Address(RVA = "0xE50850", Offset = "0xE4F250", VA = "0x180E50850", Slot = "10")]
    public virtual void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B2 token=0x600F8B2 RVA=0xE50850");
    }

    [Token(Token = "0x600F8B3")]
    [Address(RVA = "0xE50B50", Offset = "0xE4F550", VA = "0x180E50B50")]
    public void CollisionEnter(Collider colliderComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B3 token=0x600F8B3 RVA=0xE50B50");
    }

    [Token(Token = "0x600F8B4")]
    [Address(RVA = "0xE50BB0", Offset = "0xE4F5B0", VA = "0x180E50BB0")]
    public void TakeFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B4 token=0x600F8B4 RVA=0xE50BB0");
    }

    [Token(Token = "0x600F8B5")]
    [Address(RVA = "0xE50C00", Offset = "0xE4F600", VA = "0x180E50C00")]
    public void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B5 token=0x600F8B5 RVA=0xE50C00");
    }

    [Token(Token = "0x600F8B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected void UpdateRequired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B6 token=0x600F8B6 RVA=0x6C2000");
    }

    [Token(Token = "0x600F8B7")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SynchronizableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8B7 token=0x600F8B7 RVA=0x6C3700");
    }
}
