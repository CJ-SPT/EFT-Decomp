// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[Token(Token = "0x2000D91")]
[ExecuteInEditMode]
public sealed class HighLightMesh : MonoBehaviour, IMeshHighlighter
{
    [Token(Token = "0x2000D92")]
    private sealed class Part
    {
        [Token(Token = "0x4005250")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CanBeNull]
        private readonly Mesh _mesh;

        [Token(Token = "0x4005251")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly Transform _transform;

        [Token(Token = "0x4005252")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CanBeNull]
        private readonly SkinnedMeshRenderer _smr;

        [Token(Token = "0x6005D1A")]
        [Address(RVA = "0x1FA8A20", Offset = "0x1FA7420", VA = "0x181FA8A20")]
        public Part([CanBeNull] Mesh mesh, Transform transform, [Optional] [CanBeNull] SkinnedMeshRenderer smr)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1A token=0x6005D1A RVA=0x1FA8A20");
        }

        [Token(Token = "0x6005D1B")]
        [Address(RVA = "0x1FA8D70", Offset = "0x1FA7770", VA = "0x181FA8D70")]
        public void Draw(CommandBuffer cmd, Material mat, int pass)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1B token=0x6005D1B RVA=0x1FA8D70");
        }
    }

    [Token(Token = "0x400523E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material Mat;

    [Token(Token = "0x400523F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    [FormerlySerializedAs("Color")]
    private Color _color;

    [Token(Token = "0x4005240")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    [FormerlySerializedAs("Target")]
    private Transform _target;

    [Token(Token = "0x4005241")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public float LineWidth;

    [Token(Token = "0x4005242")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public bool Always;

    [Token(Token = "0x4005243")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Transform _lastTarget;

    [Token(Token = "0x4005244")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private float _lastLineWidth;

    [Token(Token = "0x4005245")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private Color _lastColor;

    [Token(Token = "0x4005246")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private Part[] _targetParts;

    [Token(Token = "0x4005247")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _lastWidth;

    [Token(Token = "0x4005248")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private int _lastHeight;

    [Token(Token = "0x4005249")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _colorId;

    [Token(Token = "0x400524A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static readonly int _offset;

    [Token(Token = "0x400524B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly int _maskRTId;

    [Token(Token = "0x400524C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static readonly int _finalRTId;

    [Token(Token = "0x400524D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Camera _camera;

    [Token(Token = "0x400524E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private CommandBuffer _cmb;

    [Token(Token = "0x400524F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private RenderTexture _maskRT;

    [Token(Token = "0x17000DFF")]
    public Color Color
    {
        [Token(Token = "0x6005D0D")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D0D token=0x6005D0D RVA=0xCE8870"); }
        [Token(Token = "0x6005D0E")]
        [Address(RVA = "0xE83400", Offset = "0xE81E00", VA = "0x180E83400", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D0E token=0x6005D0E RVA=0xE83400"); }
    }

    [Token(Token = "0x17000E00")]
    public Transform Target
    {
        [Token(Token = "0x6005D0F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        get
        {
            // Reimplemented token=0x06005D0F nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._target;
        }
        [Token(Token = "0x6005D10")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D10 token=0x6005D10 RVA=0x72C160"); }
    }

    [Token(Token = "0x17000E01")]
    public bool Enabled
    {
        [Token(Token = "0x6005D11")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D11 token=0x6005D11 RVA=0x8209B0"); }
        [Token(Token = "0x6005D12")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "9")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D12 token=0x6005D12 RVA=0x820A50"); }
    }

    [Token(Token = "0x6005D13")]
    [Address(RVA = "0x1FA6F20", Offset = "0x1FA5920", VA = "0x181FA6F20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D13 token=0x6005D13 RVA=0x1FA6F20");
    }

    [Token(Token = "0x6005D14")]
    [Address(RVA = "0x1FA7350", Offset = "0x1FA5D50", VA = "0x181FA7350")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D14 token=0x6005D14 RVA=0x1FA7350");
    }

    [Token(Token = "0x6005D15")]
    [Address(RVA = "0x1FA8630", Offset = "0x1FA7030", VA = "0x181FA8630")]
    private void DrawMeshes(int pass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D15 token=0x6005D15 RVA=0x1FA8630");
    }

    [Token(Token = "0x6005D16")]
    [Address(RVA = "0x1FA86D0", Offset = "0x1FA70D0", VA = "0x181FA86D0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D16 token=0x6005D16 RVA=0x1FA86D0");
    }

    [Token(Token = "0x6005D17")]
    [Address(RVA = "0x1FA87B0", Offset = "0x1FA71B0", VA = "0x181FA87B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D17 token=0x6005D17 RVA=0x1FA87B0");
    }

    [Token(Token = "0x6005D18")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HighLightMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D18 token=0x6005D18 RVA=0x6C3700");
    }

    [Token(Token = "0x6005D19")]
    [Address(RVA = "0x1FA8930", Offset = "0x1FA7330", VA = "0x181FA8930")]
    static HighLightMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D19 token=0x6005D19 RVA=0x1FA8930");
    }
}
