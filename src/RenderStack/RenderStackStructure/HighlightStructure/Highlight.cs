// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.HighlightStructure;

[Token(Token = "0x20001D8")]
public sealed class Highlight : IHighlight, IFeature
{
    [Token(Token = "0x4000E18")]
    [FieldOffset(Offset = "0x10")]
    private readonly HighlightProfile _profile;

    [Token(Token = "0x4000E19")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<HighlightObject> _objects;

    [Token(Token = "0x4000E1A")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<Renderer> _renderers;

    [Token(Token = "0x4000E1B")]
    [FieldOffset(Offset = "0x28")]
    private Transform _target;

    [Token(Token = "0x4000E1C")]
    [FieldOffset(Offset = "0x30")]
    private bool _useRenderers;

    [Token(Token = "0x4000E1D")]
    [FieldOffset(Offset = "0x31")]
    private bool _objectsDirty;

    [Token(Token = "0x4000E1E")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private Color Color__BackingField;

    [Token(Token = "0x4000E1F")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x17000593")]
    public HighlightProfile Profile
    {
        [Token(Token = "0x6000D3B")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000D3B nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x17000594")]
    public Color Color
    {
        [Token(Token = "0x6000D3C")]
        [Address(RVA = "0x4B2B8C0", Offset = "0x4B2A2C0", VA = "0x184B2B8C0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3C token=0x6000D3C RVA=0x4B2B8C0"); }
        [Token(Token = "0x6000D3D")]
        [Address(RVA = "0x4B2B8D0", Offset = "0x4B2A2D0", VA = "0x184B2B8D0", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3D token=0x6000D3D RVA=0x4B2B8D0"); }
    }

    [Token(Token = "0x17000595")]
    public Transform Target
    {
        [Token(Token = "0x6000D3E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06000D3E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._target;
        }
        [Token(Token = "0x6000D3F")]
        [Address(RVA = "0x4B2B8E0", Offset = "0x4B2A2E0", VA = "0x184B2B8E0", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D3F token=0x6000D3F RVA=0x4B2B8E0"); }
    }

    [Token(Token = "0x17000596")]
    public bool Enabled
    {
        [Token(Token = "0x6000D40")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D40 nativeRVA=0x8A8D90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6000D41")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0", Slot = "9")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000D41 nativeRVA=0x8A8DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000597")]
    public IReadOnlyList<HighlightObject> Objects
    {
        [Token(Token = "0x6000D42")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D42 token=0x6000D42 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6000D43")]
    [Address(RVA = "0x4B2BAB0", Offset = "0x4B2A4B0", VA = "0x184B2BAB0")]
    public Highlight(HighlightProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D43 token=0x6000D43 RVA=0x4B2BAB0");
    }

    [Token(Token = "0x6000D44")]
    [Address(RVA = "0x4B2BCA0", Offset = "0x4B2A6A0", VA = "0x184B2BCA0", Slot = "11")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D44 token=0x6000D44 RVA=0x4B2BCA0");
    }

    [Token(Token = "0x6000D45")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D45 token=0x6000D45 RVA=0x6C2000");
    }

    [Token(Token = "0x6000D46")]
    [Address(RVA = "0x4B2BD10", Offset = "0x4B2A710", VA = "0x184B2BD10", Slot = "14")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D46 token=0x6000D46 RVA=0x4B2BD10");
    }

    [Token(Token = "0x6000D47")]
    [Address(RVA = "0x4B2BD30", Offset = "0x4B2A730", VA = "0x184B2BD30", Slot = "10")]
    public void SetRenderers(IReadOnlyList<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D47 token=0x6000D47 RVA=0x4B2BD30");
    }

    [Token(Token = "0x6000D48")]
    [Address(RVA = "0x4B2C040", Offset = "0x4B2AA40", VA = "0x184B2C040")]
    private bool HasSameRenderers(IReadOnlyList<Renderer> renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D48 token=0x6000D48 RVA=0x4B2C040");
    }

    [Token(Token = "0x6000D49")]
    [Address(RVA = "0x4B2C300", Offset = "0x4B2AD00", VA = "0x184B2C300", Slot = "15")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D49 token=0x6000D49 RVA=0x4B2C300");
    }

    [Token(Token = "0x6000D4A")]
    [Address(RVA = "0x4B2C310", Offset = "0x4B2AD10", VA = "0x184B2C310")]
    private void RebuildObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D4A token=0x6000D4A RVA=0x4B2C310");
    }

    [Token(Token = "0x6000D4B")]
    [Address(RVA = "0x4B2C950", Offset = "0x4B2B350", VA = "0x184B2C950")]
    private void ClearObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D4B token=0x6000D4B RVA=0x4B2C950");
    }
}
