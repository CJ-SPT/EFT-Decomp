// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.ScopeMaskRenderingStructure;
using UnityEngine;

[Token(Token = "0x2000DE3")]
public class CollimatorSight : MonoBehaviour, ICollimatorSight, IOpticSight
{
    [Token(Token = "0x40054A1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Quaternion _transformLocalRotation;

    [Token(Token = "0x40054A2")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static Action<CollimatorSight> m_OnCollimatorEnabled;

    [Token(Token = "0x40054A3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private static Action<CollimatorSight> m_OnCollimatorDisabled;

    [Token(Token = "0x40054A4")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static Action<CollimatorSight> m_OnCollimatorUpdated;

    [Token(Token = "0x40054A5")]
    private const float DEFAULT_DEPTH_BIAS = 0.15f;

    [Token(Token = "0x40054A6")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40054A7")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Renderer Renderer__BackingField;

    [Token(Token = "0x40054A8")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Material Material__BackingField;

    [Token(Token = "0x40054A9")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Mesh Mesh__BackingField;

    [Token(Token = "0x17000E27")]
    public bool IsEnabled
    {
        [Token(Token = "0x6005E92")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E92 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6005E93")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005E93 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000E28")]
    public EScopeType ScopeType
    {
        [Token(Token = "0x6005E94")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E94 token=0x6005E94 RVA=0xB5B000"); }
    }

    [Token(Token = "0x17000E29")]
    public bool IsAdjustable
    {
        [Token(Token = "0x6005E95")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x06005E95 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000E2A")]
    public Renderer Renderer
    {
        [Token(Token = "0x6005E96")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E96 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x6005E97")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E97 token=0x6005E97 RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000E2B")]
    public Material Material
    {
        [Token(Token = "0x6005E98")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E98 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
        [Token(Token = "0x6005E99")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "12")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E99 token=0x6005E99 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000E2C")]
    public Mesh Mesh
    {
        [Token(Token = "0x6005E9A")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005E9A nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mesh__BackingField;
        }
        [Token(Token = "0x6005E9B")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E9B token=0x6005E9B RVA=0x72C160"); }
    }

    [Token(Token = "0x17000E2D")]
    public float DepthBias
    {
        [Token(Token = "0x6005E9C")]
        [Address(RVA = "0x1FDDA50", Offset = "0x1FDC450", VA = "0x181FDDA50", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E9C token=0x6005E9C RVA=0x1FDDA50"); }
    }

    [Token(Token = "0x14000117")]
    public static event Action<CollimatorSight> OnCollimatorEnabled
    {
        [Token(Token = "0x6005E8C")]
        [Address(RVA = "0x1FDD1B0", Offset = "0x1FDBBB0", VA = "0x181FDD1B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E8C token=0x6005E8C RVA=0x1FDD1B0"); }
        [Token(Token = "0x6005E8D")]
        [Address(RVA = "0x1FDD320", Offset = "0x1FDBD20", VA = "0x181FDD320")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E8D token=0x6005E8D RVA=0x1FDD320"); }
    }

    [Token(Token = "0x14000118")]
    public static event Action<CollimatorSight> OnCollimatorDisabled
    {
        [Token(Token = "0x6005E8E")]
        [Address(RVA = "0x1FDD490", Offset = "0x1FDBE90", VA = "0x181FDD490")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E8E token=0x6005E8E RVA=0x1FDD490"); }
        [Token(Token = "0x6005E8F")]
        [Address(RVA = "0x1FDD600", Offset = "0x1FDC000", VA = "0x181FDD600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E8F token=0x6005E8F RVA=0x1FDD600"); }
    }

    [Token(Token = "0x14000119")]
    public static event Action<CollimatorSight> OnCollimatorUpdated
    {
        [Token(Token = "0x6005E90")]
        [Address(RVA = "0x1FDD770", Offset = "0x1FDC170", VA = "0x181FDD770")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E90 token=0x6005E90 RVA=0x1FDD770"); }
        [Token(Token = "0x6005E91")]
        [Address(RVA = "0x1FDD8E0", Offset = "0x1FDC2E0", VA = "0x181FDD8E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E91 token=0x6005E91 RVA=0x1FDD8E0"); }
    }

    [Token(Token = "0x6005E9D")]
    [Address(RVA = "0x1FDDA60", Offset = "0x1FDC460", VA = "0x181FDDA60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E9D token=0x6005E9D RVA=0x1FDDA60");
    }

    [Token(Token = "0x6005E9E")]
    [Address(RVA = "0x1FDDC10", Offset = "0x1FDC610", VA = "0x181FDDC10")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E9E token=0x6005E9E RVA=0x1FDDC10");
    }

    [Token(Token = "0x6005E9F")]
    [Address(RVA = "0x1FDDC90", Offset = "0x1FDC690", VA = "0x181FDDC90")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E9F token=0x6005E9F RVA=0x1FDDC90");
    }

    [Token(Token = "0x6005EA0")]
    [Address(RVA = "0x1FDDD10", Offset = "0x1FDC710", VA = "0x181FDDD10")]
    public void LookAt(Vector3 point, Vector3 worldUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EA0 token=0x6005EA0 RVA=0x1FDDD10");
    }

    [Token(Token = "0x6005EA1")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CollimatorSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EA1 token=0x6005EA1 RVA=0x6C3700");
    }

    [Token(Token = "0x6005EA2")]
    [Address(RVA = "0x1FDE130", Offset = "0x1FDCB30", VA = "0x181FDE130")]
    static CollimatorSight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EA2 token=0x6005EA2 RVA=0x1FDE130");
    }
}
