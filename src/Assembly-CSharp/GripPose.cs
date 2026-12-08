// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200086A")]
public class GripPose : MonoBehaviour, IWeaponGripPose
{
    [Token(Token = "0x200086B")]
    public enum EGripType
    {
        [Token(Token = "0x40030E8")]
        Common,

        [Token(Token = "0x40030E9")]
        Alternative,

        [Token(Token = "0x40030EA")]
        UnderbarrelWeapon,
    }

    [Token(Token = "0x200086C")]
    public enum EHand
    {
        [Token(Token = "0x40030EC")]
        Left,

        [Token(Token = "0x40030ED")]
        Right,
    }

    [Serializable]
    [Token(Token = "0x200086D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40030EE")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40030EF")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Transform, Quaternion> _003C_003E9__19_0;

        [Token(Token = "0x6003BB9")]
        [Address(RVA = "0x1CBDA20", Offset = "0x1CBC420", VA = "0x181CBDA20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB9 token=0x6003BB9 RVA=0x1CBDA20");
        }

        [Token(Token = "0x6003BBA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBA token=0x6003BBA RVA=0x6C2000");
        }

        [Token(Token = "0x6003BBB")]
        [Address(RVA = "0x1CBDAC0", Offset = "0x1CBC4C0", VA = "0x181CBDAC0")]
        internal Quaternion _003CCacheAndDestroy_003Eb__19_0(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBB token=0x6003BBB RVA=0x1CBDAC0");
        }
    }

    [Token(Token = "0x40030E0")]
    [FieldOffset(Offset = "0x20")]
    [EnumBitMask(typeof(EDoorState))]
    public EDoorState DoorState;

    [Token(Token = "0x40030E1")]
    [FieldOffset(Offset = "0x24")]
    public EHand Hand;

    [Token(Token = "0x40030E2")]
    [FieldOffset(Offset = "0x28")]
    public EGripType GripType;

    [Token(Token = "0x40030E3")]
    [FieldOffset(Offset = "0x30")]
    public Transform[] FingerTransforms;

    [Token(Token = "0x40030E4")]
    [FieldOffset(Offset = "0x38")]
    public Quaternion[] Fingers;

    [Token(Token = "0x40030E5")]
    [FieldOffset(Offset = "0x40")]
    public bool DontCache;

    [Token(Token = "0x40030E6")]
    [FieldOffset(Offset = "0x41")]
    [SerializeField]
    private bool _cached;

    [Token(Token = "0x1700099A")]
    public bool IsCached
    {
        [Token(Token = "0x6003BAF")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "7")]
        get
        {
            // Reimplemented token=0x06003BAF nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cached;
        }
    }

    [Token(Token = "0x1700099B")]
    public Vector3 Position
    {
        [Token(Token = "0x6003BB0")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB0 token=0x6003BB0 RVA=0x11FD4B0"); }
        [Token(Token = "0x6003BB1")]
        [Address(RVA = "0x1C022B0", Offset = "0x1C00CB0", VA = "0x181C022B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB1 token=0x6003BB1 RVA=0x1C022B0"); }
    }

    [Token(Token = "0x1700099C")]
    public Quaternion Rotation
    {
        [Token(Token = "0x6003BB2")]
        [Address(RVA = "0x13D59B0", Offset = "0x13D43B0", VA = "0x1813D59B0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB2 token=0x6003BB2 RVA=0x13D59B0"); }
    }

    [Token(Token = "0x1700099D")]
    public bool IsAlternative
    {
        [Token(Token = "0x6003BB3")]
        [Address(RVA = "0xC1F4D0", Offset = "0xC1DED0", VA = "0x180C1F4D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB3 token=0x6003BB3 RVA=0xC1F4D0"); }
    }

    [Token(Token = "0x1700099E")]
    public Quaternion this[int index]
    {
        [Token(Token = "0x6003BB6")]
        [Address(RVA = "0x1CBD870", Offset = "0x1CBC270", VA = "0x181CBD870", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB6 token=0x6003BB6 RVA=0x1CBD870"); }
        [Token(Token = "0x6003BB7")]
        [Address(RVA = "0x1CBD990", Offset = "0x1CBC390", VA = "0x181CBD990", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB7 token=0x6003BB7 RVA=0x1CBD990"); }
    }

    [Token(Token = "0x6003BB4")]
    [Address(RVA = "0x1CBD280", Offset = "0x1CBBC80", VA = "0x181CBD280", Slot = "10")]
    public virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB4 token=0x6003BB4 RVA=0x1CBD280");
    }

    [Token(Token = "0x6003BB5")]
    [Address(RVA = "0x1CBD350", Offset = "0x1CBBD50", VA = "0x181CBD350", Slot = "11")]
    public virtual void CacheAndDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB5 token=0x6003BB5 RVA=0x1CBD350");
    }

    [Token(Token = "0x6003BB8")]
    [Address(RVA = "0x1CBD9D0", Offset = "0x1CBC3D0", VA = "0x181CBD9D0")]
    public GripPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BB8 token=0x6003BB8 RVA=0x1CBD9D0");
    }
}
