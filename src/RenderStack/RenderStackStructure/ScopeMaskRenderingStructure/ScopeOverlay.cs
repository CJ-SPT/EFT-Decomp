// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x200016A")]
public class ScopeOverlay : IScopeOverlay, IFeature
{
    [Token(Token = "0x4000B11")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<ICollimatorSight> _collimatorSights;

    [Token(Token = "0x4000B12")]
    [FieldOffset(Offset = "0x18")]
    private Renderer _suppressedRenderer;

    [Token(Token = "0x4000B13")]
    [FieldOffset(Offset = "0x20")]
    private bool _suppressedForceRenderingOff;

    [Token(Token = "0x4000B14")]
    [FieldOffset(Offset = "0x21")]
    private bool _suppressedUpdateWhenOffscreen;

    [Token(Token = "0x4000B15")]
    [FieldOffset(Offset = "0x22")]
    private bool _suppressedIsSkinned;

    [Token(Token = "0x4000B16")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly ScopeOverlayProfile Profile__BackingField;

    [Token(Token = "0x4000B17")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IOpticSight OpticSight__BackingField;

    [Token(Token = "0x17000415")]
    public ScopeOverlayProfile Profile
    {
        [Token(Token = "0x60009C8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060009C8 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000416")]
    public IOpticSight OpticSight
    {
        [Token(Token = "0x60009C9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060009C9 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.OpticSight__BackingField;
        }
        [Token(Token = "0x60009CA")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009CA token=0x60009CA RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000417")]
    public HashSet<ICollimatorSight> CollimatorSights
    {
        [Token(Token = "0x60009CB")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060009CB nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._collimatorSights;
        }
    }

    [Token(Token = "0x60009CC")]
    [Address(RVA = "0x4AF66F0", Offset = "0x4AF50F0", VA = "0x184AF66F0")]
    public ScopeOverlay(ScopeOverlayProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009CC token=0x60009CC RVA=0x4AF66F0");
    }

    [Token(Token = "0x60009CD")]
    [Address(RVA = "0x4AF6810", Offset = "0x4AF5210", VA = "0x184AF6810", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009CD token=0x60009CD RVA=0x4AF6810");
    }

    [Token(Token = "0x60009CE")]
    [Address(RVA = "0x4AF6910", Offset = "0x4AF5310", VA = "0x184AF6910", Slot = "7")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009CE token=0x60009CE RVA=0x4AF6910");
    }

    [Token(Token = "0x60009CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009CF token=0x60009CF RVA=0x6C2000");
    }

    [Token(Token = "0x60009D0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D0 token=0x60009D0 RVA=0x6C2000");
    }

    [Token(Token = "0x60009D1")]
    [Address(RVA = "0x4AF6980", Offset = "0x4AF5380", VA = "0x184AF6980", Slot = "4")]
    public void AddCollimator(ICollimatorSight collimatorSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D1 token=0x60009D1 RVA=0x4AF6980");
    }

    [Token(Token = "0x60009D2")]
    [Address(RVA = "0x4AF6A00", Offset = "0x4AF5400", VA = "0x184AF6A00", Slot = "5")]
    public void RemoveCollimator(ICollimatorSight collimatorSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D2 token=0x60009D2 RVA=0x4AF6A00");
    }

    [Token(Token = "0x60009D3")]
    [Address(RVA = "0x4AF6A60", Offset = "0x4AF5460", VA = "0x184AF6A60", Slot = "6")]
    public void SetOpticSight(IOpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D3 token=0x60009D3 RVA=0x4AF6A60");
    }

    [Token(Token = "0x60009D4")]
    [Address(RVA = "0x4AF6AF0", Offset = "0x4AF54F0", VA = "0x184AF6AF0")]
    private void SuppressLensRenderer(IOpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D4 token=0x60009D4 RVA=0x4AF6AF0");
    }

    [Token(Token = "0x60009D5")]
    [Address(RVA = "0x4AF6E60", Offset = "0x4AF5860", VA = "0x184AF6E60")]
    private void RestoreLensRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009D5 token=0x60009D5 RVA=0x4AF6E60");
    }
}
