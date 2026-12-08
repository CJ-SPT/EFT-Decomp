// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000791")]
[DisallowMultipleComponent]
public class RigidbodySpawner : MonoBehaviour
{
    [Token(Token = "0x4002CC1")]
    [FieldOffset(Offset = "0x20")]
    public float mass;

    [Token(Token = "0x4002CC2")]
    [FieldOffset(Offset = "0x24")]
    public float drag;

    [Token(Token = "0x4002CC3")]
    [FieldOffset(Offset = "0x28")]
    public float angularDrag;

    [Token(Token = "0x4002CC4")]
    [FieldOffset(Offset = "0x2C")]
    public bool useGravity;

    [Token(Token = "0x4002CC5")]
    [FieldOffset(Offset = "0x2D")]
    public bool isKinematic;

    [Token(Token = "0x4002CC6")]
    [FieldOffset(Offset = "0x30")]
    public RigidbodyInterpolation interpolation;

    [Token(Token = "0x4002CC7")]
    [FieldOffset(Offset = "0x34")]
    public CollisionDetectionMode collisionDetectionMode;

    [Token(Token = "0x4002CC8")]
    [FieldOffset(Offset = "0x38")]
    [EnumBitMask(typeof(RigidbodyConstraints))]
    public RigidbodyConstraints constraints;

    [Token(Token = "0x4002CC9")]
    [FieldOffset(Offset = "0x40")]
    private Rigidbody _rigidbody;

    [Token(Token = "0x4002CCA")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<RigidbodySpawner, Rigidbody> m_SpawnEvent;

    [Token(Token = "0x4002CCB")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<RigidbodySpawner> m_RemoveEvent;

    [Token(Token = "0x17000908")]
    public Rigidbody Rigidbody
    {
        [Token(Token = "0x6003655")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06003655 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidbody;
        }
    }

    [Token(Token = "0x1400007C")]
    public event Action<RigidbodySpawner, Rigidbody> SpawnEvent
    {
        [Token(Token = "0x6003656")]
        [Address(RVA = "0x1C482E0", Offset = "0x1C46CE0", VA = "0x181C482E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003656 token=0x6003656 RVA=0x1C482E0"); }
        [Token(Token = "0x6003657")]
        [Address(RVA = "0x1C483F0", Offset = "0x1C46DF0", VA = "0x181C483F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003657 token=0x6003657 RVA=0x1C483F0"); }
    }

    [Token(Token = "0x1400007D")]
    public event Action<RigidbodySpawner> RemoveEvent
    {
        [Token(Token = "0x6003658")]
        [Address(RVA = "0x1C48500", Offset = "0x1C46F00", VA = "0x181C48500")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003658 token=0x6003658 RVA=0x1C48500"); }
        [Token(Token = "0x6003659")]
        [Address(RVA = "0x1C48610", Offset = "0x1C47010", VA = "0x181C48610")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003659 token=0x6003659 RVA=0x1C48610"); }
    }

    [Token(Token = "0x600365A")]
    [Address(RVA = "0x1C48720", Offset = "0x1C47120", VA = "0x181C48720")]
    public Rigidbody Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365A token=0x600365A RVA=0x1C48720");
    }

    [Token(Token = "0x600365B")]
    [Address(RVA = "0x1C48950", Offset = "0x1C47350", VA = "0x181C48950")]
    public void Remove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365B token=0x600365B RVA=0x1C48950");
    }

    [Token(Token = "0x600365C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public RigidbodySpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600365C token=0x600365C RVA=0x6C3700");
    }
}
