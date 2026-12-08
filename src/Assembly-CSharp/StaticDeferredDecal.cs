// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D47")]
[ExecuteInEditMode]
public class StaticDeferredDecal : MonoBehaviour
{
    [Token(Token = "0x4004EDC")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 LowerLeftPixel;

    [Token(Token = "0x4004EDD")]
    [FieldOffset(Offset = "0x28")]
    public Vector2 UpperRightPixel;

    [Token(Token = "0x4004EDE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public Material _material;

    [Token(Token = "0x4004EDF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 9f)]
    private int _decalQueue;

    [Token(Token = "0x4004EE0")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(-1f, 1f)]
    private float _normalClip;

    [Token(Token = "0x4004EE1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _normalAlphaFadeoff;

    [Token(Token = "0x4004EE2")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _edgeClip;

    [Token(Token = "0x4004EE3")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _edgeAlphaFadeoff;

    [Token(Token = "0x4004EE4")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private Color _tint;

    [Token(Token = "0x4004EE5")]
    [FieldOffset(Offset = "0x60")]
    private Action _updateInstancesBuffersDelegate;

    [Token(Token = "0x4004EE6")]
    [FieldOffset(Offset = "0x68")]
    private Action _refreshDelegate;

    [Token(Token = "0x4004EE7")]
    [FieldOffset(Offset = "0x70")]
    private Vector3 _prevPos;

    [Token(Token = "0x4004EE8")]
    [FieldOffset(Offset = "0x7C")]
    private Quaternion _prevRot;

    [Token(Token = "0x4004EE9")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 _prevScale;

    [Token(Token = "0x4004EEA")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<StaticDeferredDecal, bool> m_OnDecalRegister;

    [Token(Token = "0x4004EEB")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action<StaticDeferredDecal, bool> m_OnDecalUnregister;

    [Token(Token = "0x4004EEC")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _mainTex;

    [Token(Token = "0x4004EED")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _uvStartEnd;

    [Token(Token = "0x4004EEE")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _tintID;

    [Token(Token = "0x4004EEF")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Texture2D Tex__BackingField;

    [Token(Token = "0x4004EF0")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    public Vector2 LastTexSize;

    [Token(Token = "0x17000DAB")]
    public int DecalQueue
    {
        [Token(Token = "0x6005AC2")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06005AC2 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._decalQueue;
        }
    }

    [Token(Token = "0x17000DAC")]
    public Material DecalMaterial
    {
        [Token(Token = "0x6005AC3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06005AC3 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._material;
        }
        [Token(Token = "0x6005AC4")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC4 token=0x6005AC4 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000DAD")]
    public Texture2D Tex
    {
        [Token(Token = "0x6005AC9")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005AC9 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tex__BackingField;
        }
        [Token(Token = "0x6005ACA")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACA token=0x6005ACA RVA=0x722AA0"); }
    }

    [Token(Token = "0x17000DAE")]
    public Color Tint
    {
        [Token(Token = "0x6005ACB")]
        [Address(RVA = "0x1F5DD90", Offset = "0x1F5C790", VA = "0x181F5DD90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACB token=0x6005ACB RVA=0x1F5DD90"); }
    }

    [Token(Token = "0x1400010F")]
    public static event Action<StaticDeferredDecal, bool> OnDecalRegister
    {
        [Token(Token = "0x6005AC5")]
        [Address(RVA = "0x1F5D7F0", Offset = "0x1F5C1F0", VA = "0x181F5D7F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC5 token=0x6005AC5 RVA=0x1F5D7F0"); }
        [Token(Token = "0x6005AC6")]
        [Address(RVA = "0x1F5D950", Offset = "0x1F5C350", VA = "0x181F5D950")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC6 token=0x6005AC6 RVA=0x1F5D950"); }
    }

    [Token(Token = "0x14000110")]
    public static event Action<StaticDeferredDecal, bool> OnDecalUnregister
    {
        [Token(Token = "0x6005AC7")]
        [Address(RVA = "0x1F5DAB0", Offset = "0x1F5C4B0", VA = "0x181F5DAB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC7 token=0x6005AC7 RVA=0x1F5DAB0"); }
        [Token(Token = "0x6005AC8")]
        [Address(RVA = "0x1F5DC20", Offset = "0x1F5C620", VA = "0x181F5DC20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AC8 token=0x6005AC8 RVA=0x1F5DC20"); }
    }

    [Token(Token = "0x6005ACC")]
    [Address(RVA = "0x1F5DDA0", Offset = "0x1F5C7A0", VA = "0x181F5DDA0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACC token=0x6005ACC RVA=0x1F5DDA0");
    }

    [Token(Token = "0x6005ACD")]
    [Address(RVA = "0x1F5DF60", Offset = "0x1F5C960", VA = "0x181F5DF60")]
    private void SetTex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACD token=0x6005ACD RVA=0x1F5DF60");
    }

    [Token(Token = "0x6005ACE")]
    [Address(RVA = "0x1F5E070", Offset = "0x1F5CA70", VA = "0x181F5E070")]
    public Vector4 GetUVStartEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACE token=0x6005ACE RVA=0x1F5E070");
    }

    [Token(Token = "0x6005ACF")]
    [Address(RVA = "0x1F5E2E0", Offset = "0x1F5CCE0", VA = "0x181F5E2E0")]
    public Vector4 GetNormalEdgeClipAndFadeoff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005ACF token=0x6005ACF RVA=0x1F5E2E0");
    }

    [Token(Token = "0x6005AD0")]
    [Address(RVA = "0x1F5E310", Offset = "0x1F5CD10", VA = "0x181F5E310")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD0 token=0x6005AD0 RVA=0x1F5E310");
    }

    [Token(Token = "0x6005AD1")]
    [Address(RVA = "0x1F5E390", Offset = "0x1F5CD90", VA = "0x181F5E390")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD1 token=0x6005AD1 RVA=0x1F5E390");
    }

    [Token(Token = "0x6005AD2")]
    [Address(RVA = "0x1F5E410", Offset = "0x1F5CE10", VA = "0x181F5E410")]
    public void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD2 token=0x6005AD2 RVA=0x1F5E410");
    }

    [Token(Token = "0x6005AD3")]
    [Address(RVA = "0x1F5E420", Offset = "0x1F5CE20", VA = "0x181F5E420")]
    public void RescaleGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD3 token=0x6005AD3 RVA=0x1F5E420");
    }

    [Token(Token = "0x6005AD4")]
    [Address(RVA = "0x1F5E5F0", Offset = "0x1F5CFF0", VA = "0x181F5E5F0")]
    public StaticDeferredDecal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD4 token=0x6005AD4 RVA=0x1F5E5F0");
    }

    [Token(Token = "0x6005AD5")]
    [Address(RVA = "0x1F5E720", Offset = "0x1F5D120", VA = "0x181F5E720")]
    static StaticDeferredDecal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AD5 token=0x6005AD5 RVA=0x1F5E720");
    }
}
