// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Serializable]
[Token(Token = "0x20042E6")]
internal abstract class MotionState
{
    [Token(Token = "0x20042E7")]
    protected struct MaterialDesc
    {
        [Token(Token = "0x4015940")]
        [FieldOffset(Offset = "0x0")]
        public Material material;

        [Token(Token = "0x4015941")]
        [FieldOffset(Offset = "0x8")]
        public MaterialPropertyBlock propertyBlock;

        [Token(Token = "0x4015942")]
        [FieldOffset(Offset = "0x10")]
        public bool coverage;

        [Token(Token = "0x4015943")]
        [FieldOffset(Offset = "0x11")]
        public bool cutoff;
    }

    [Token(Token = "0x20042E8")]
    protected struct Matrix3x4
    {
        [Token(Token = "0x4015944")]
        [FieldOffset(Offset = "0x0")]
        public float m00;

        [Token(Token = "0x4015945")]
        [FieldOffset(Offset = "0x4")]
        public float m01;

        [Token(Token = "0x4015946")]
        [FieldOffset(Offset = "0x8")]
        public float m02;

        [Token(Token = "0x4015947")]
        [FieldOffset(Offset = "0xC")]
        public float m03;

        [Token(Token = "0x4015948")]
        [FieldOffset(Offset = "0x10")]
        public float m10;

        [Token(Token = "0x4015949")]
        [FieldOffset(Offset = "0x14")]
        public float m11;

        [Token(Token = "0x401594A")]
        [FieldOffset(Offset = "0x18")]
        public float m12;

        [Token(Token = "0x401594B")]
        [FieldOffset(Offset = "0x1C")]
        public float m13;

        [Token(Token = "0x401594C")]
        [FieldOffset(Offset = "0x20")]
        public float m20;

        [Token(Token = "0x401594D")]
        [FieldOffset(Offset = "0x24")]
        public float m21;

        [Token(Token = "0x401594E")]
        [FieldOffset(Offset = "0x28")]
        public float m22;

        [Token(Token = "0x401594F")]
        [FieldOffset(Offset = "0x2C")]
        public float m23;

        [Token(Token = "0x60195C3")]
        [Address(RVA = "0x1A4AA60", Offset = "0x1A49460", VA = "0x181A4AA60")]
        public Vector4 GetRow(int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C3 token=0x60195C3 RVA=0x1A4AA60");
        }

        [Token(Token = "0x60195C4")]
        [Address(RVA = "0x1A4AAE0", Offset = "0x1A494E0", VA = "0x181A4AAE0")]
        public static implicit operator Matrix3x4(Matrix4x4 from)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C4 token=0x60195C4 RVA=0x1A4AAE0");
        }

        [Token(Token = "0x60195C5")]
        [Address(RVA = "0x1A4AB70", Offset = "0x1A49570", VA = "0x181A4AB70")]
        public static implicit operator Matrix4x4(Matrix3x4 from)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C5 token=0x60195C5 RVA=0x1A4AB70");
        }

        [Token(Token = "0x60195C6")]
        [Address(RVA = "0x1A4AC10", Offset = "0x1A49610", VA = "0x181A4AC10")]
        public static Matrix3x4 operator *(Matrix3x4 a, Matrix3x4 b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C6 token=0x60195C6 RVA=0x1A4AC10");
        }
    }

    [Token(Token = "0x4015939")]
    public const int AsyncUpdateTimeout = 100;

    [Token(Token = "0x401593A")]
    [FieldOffset(Offset = "0x10")]
    protected bool m_error;

    [Token(Token = "0x401593B")]
    [FieldOffset(Offset = "0x11")]
    protected bool m_initialized;

    [Token(Token = "0x401593C")]
    [FieldOffset(Offset = "0x18")]
    protected Transform m_transform;

    [Token(Token = "0x401593D")]
    [FieldOffset(Offset = "0x20")]
    protected AmplifyMotionCamera m_owner;

    [Token(Token = "0x401593E")]
    [FieldOffset(Offset = "0x28")]
    protected AmplifyMotionObjectBase m_obj;

    [Token(Token = "0x401593F")]
    [FieldOffset(Offset = "0x0")]
    private static HashSet<Material> m_materialWarnings;

    [Token(Token = "0x17003F54")]
    public AmplifyMotionCamera Owner
    {
        [Token(Token = "0x60195B3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060195B3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_owner;
        }
    }

    [Token(Token = "0x17003F55")]
    public bool Initialized
    {
        [Token(Token = "0x60195B4")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        get
        {
            // Reimplemented token=0x060195B4 nativeRVA=0xDBB600.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_initialized;
        }
    }

    [Token(Token = "0x17003F56")]
    public bool Error
    {
        [Token(Token = "0x60195B5")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        get
        {
            // Reimplemented token=0x060195B5 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.m_error;
        }
    }

    [Token(Token = "0x60195B6")]
    [Address(RVA = "0x1A49F40", Offset = "0x1A48940", VA = "0x181A49F40")]
    public MotionState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B6 token=0x60195B6 RVA=0x1A49F40");
    }

    [Token(Token = "0x60195B7")]
    [Address(RVA = "0x1A4A070", Offset = "0x1A48A70", VA = "0x181A4A070", Slot = "4")]
    internal virtual void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B7 token=0x60195B7 RVA=0x1A4A070");
    }

    [Token(Token = "0x60195B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    internal virtual void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B8 token=0x60195B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60195B9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    internal virtual void AsyncUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195B9 token=0x60195B9 RVA=0x6C2000");
    }

    [Token(Token = "0x60195BA")]
    internal abstract void UpdateTransform(CommandBuffer updateCB, bool starting);

    [Token(Token = "0x60195BB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    internal virtual void RenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195BB token=0x60195BB RVA=0x6C2000");
    }

    [Token(Token = "0x60195BC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    internal virtual void RenderDebugHUD()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195BC token=0x60195BC RVA=0x6C2000");
    }

    [Token(Token = "0x60195BD")]
    [Address(RVA = "0x1A4A080", Offset = "0x1A48A80", VA = "0x181A4A080")]
    protected MaterialDesc[] ProcessSharedMaterials(Material[] mats)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195BD token=0x60195BD RVA=0x1A4A080");
    }

    [Token(Token = "0x60195BE")]
    [Address(RVA = "0x1A4A600", Offset = "0x1A49000", VA = "0x181A4A600")]
    protected static bool MatrixChanged(Matrix3x4 a, Matrix3x4 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195BE token=0x60195BE RVA=0x1A4A600");
    }

    [Token(Token = "0x60195BF")]
    [Address(RVA = "0x1A4A750", Offset = "0x1A49150", VA = "0x181A4A750")]
    protected static void MulPoint3x4_XYZ(ref Vector3 result, ref Matrix3x4 mat, Vector4 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195BF token=0x60195BF RVA=0x1A4A750");
    }

    [Token(Token = "0x60195C0")]
    [Address(RVA = "0x1A4A7F0", Offset = "0x1A491F0", VA = "0x181A4A7F0")]
    protected static void MulPoint3x4_XYZW(ref Vector3 result, ref Matrix3x4 mat, Vector4 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C0 token=0x60195C0 RVA=0x1A4A7F0");
    }

    [Token(Token = "0x60195C1")]
    [Address(RVA = "0x1A4A8B0", Offset = "0x1A492B0", VA = "0x181A4A8B0")]
    protected static void MulAddPoint3x4_XYZW(ref Vector3 result, ref Matrix3x4 mat, Vector4 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C1 token=0x60195C1 RVA=0x1A4A8B0");
    }

    [Token(Token = "0x60195C2")]
    [Address(RVA = "0x1A4A980", Offset = "0x1A49380", VA = "0x181A4A980")]
    static MotionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C2 token=0x60195C2 RVA=0x1A4A980");
    }
}
