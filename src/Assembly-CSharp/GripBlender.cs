// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200086E")]
public class GripBlender : IWeaponGripPose
{
    [Serializable]
    [Token(Token = "0x200086F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40030F5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40030F6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Transform, Quaternion> _003C_003E9__6_0;

        [Token(Token = "0x40030F7")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Transform, Quaternion> _003C_003E9__6_1;

        [Token(Token = "0x6003BC4")]
        [Address(RVA = "0x1CBEA30", Offset = "0x1CBD430", VA = "0x181CBEA30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC4 token=0x6003BC4 RVA=0x1CBEA30");
        }

        [Token(Token = "0x6003BC5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC5 token=0x6003BC5 RVA=0x6C2000");
        }

        [Token(Token = "0x6003BC6")]
        [Address(RVA = "0x1CBDAC0", Offset = "0x1CBC4C0", VA = "0x181CBDAC0")]
        internal Quaternion _003C_002Ector_003Eb__6_0(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC6 token=0x6003BC6 RVA=0x1CBDAC0");
        }

        [Token(Token = "0x6003BC7")]
        [Address(RVA = "0x1CBDAC0", Offset = "0x1CBC4C0", VA = "0x181CBDAC0")]
        internal Quaternion _003C_002Ector_003Eb__6_1(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC7 token=0x6003BC7 RVA=0x1CBDAC0");
        }
    }

    [Token(Token = "0x40030F0")]
    [FieldOffset(Offset = "0x10")]
    public Quaternion[][] Fingers;

    [Token(Token = "0x40030F1")]
    [FieldOffset(Offset = "0x18")]
    private Transform _grip1Transform;

    [Token(Token = "0x40030F2")]
    [FieldOffset(Offset = "0x20")]
    private Transform _grip2Transform;

    [Token(Token = "0x40030F3")]
    [FieldOffset(Offset = "0x28")]
    private float _blendValue;

    [Token(Token = "0x40030F4")]
    [FieldOffset(Offset = "0x30")]
    public Player.ValueBlender Blender;

    [Token(Token = "0x1700099F")]
    public Quaternion this[int index]
    {
        [Token(Token = "0x6003BBE")]
        [Address(RVA = "0x1CBE200", Offset = "0x1CBCC00", VA = "0x181CBE200", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBE token=0x6003BBE RVA=0x1CBE200"); }
        [Token(Token = "0x6003BBF")]
        [Address(RVA = "0x1CBE370", Offset = "0x1CBCD70", VA = "0x181CBE370", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBF token=0x6003BBF RVA=0x1CBE370"); }
    }

    [Token(Token = "0x170009A0")]
    public bool IsAlternative
    {
        [Token(Token = "0x6003BC0")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06003BC0 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170009A1")]
    public bool IsCached
    {
        [Token(Token = "0x6003BC1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06003BC1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170009A2")]
    public Vector3 Position
    {
        [Token(Token = "0x6003BC2")]
        [Address(RVA = "0x1CBE3B0", Offset = "0x1CBCDB0", VA = "0x181CBE3B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC2 token=0x6003BC2 RVA=0x1CBE3B0"); }
    }

    [Token(Token = "0x170009A3")]
    public Quaternion Rotation
    {
        [Token(Token = "0x6003BC3")]
        [Address(RVA = "0x1CBE6F0", Offset = "0x1CBD0F0", VA = "0x181CBE6F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BC3 token=0x6003BC3 RVA=0x1CBE6F0"); }
    }

    [Token(Token = "0x6003BBC")]
    [Address(RVA = "0x1CBDB90", Offset = "0x1CBC590", VA = "0x181CBDB90")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBC token=0x6003BBC RVA=0x1CBDB90");
    }

    [Token(Token = "0x6003BBD")]
    [Address(RVA = "0x1CBDBD0", Offset = "0x1CBC5D0", VA = "0x181CBDBD0")]
    public GripBlender(GripPose pose1, GripPose pose2, float blendSpeed, float blendDefault)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003BBD token=0x6003BBD RVA=0x1CBDBD0");
    }
}
