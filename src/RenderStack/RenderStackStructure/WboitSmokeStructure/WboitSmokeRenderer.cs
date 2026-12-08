// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F5")]
public class WboitSmokeRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000773")]
    [FieldOffset(Offset = "0x10")]
    private readonly WboitSmoke _smoke;

    [Token(Token = "0x4000774")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4000775")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, WboitSmokeVolumeRenderer> _rendererByVolumeId;

    [Token(Token = "0x4000776")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<int> _removeBuffer;

    [Token(Token = "0x4000777")]
    [FieldOffset(Offset = "0x30")]
    private int _knownVolumeVersion;

    [Token(Token = "0x170002C1")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000684")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000684 token=0x6000684 RVA=0xB5B000"); }
    }

    [Token(Token = "0x170002C2")]
    public Camera Camera
    {
        [Token(Token = "0x6000685")]
        [Address(RVA = "0x1B39C60", Offset = "0x1B38660", VA = "0x181B39C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000685 token=0x6000685 RVA=0x1B39C60"); }
    }

    [Token(Token = "0x6000686")]
    [Address(RVA = "0x4ABB700", Offset = "0x4ABA100", VA = "0x184ABB700")]
    public WboitSmokeRenderer(WboitSmoke smoke, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000686 token=0x6000686 RVA=0x4ABB700");
    }

    [Token(Token = "0x6000687")]
    [Address(RVA = "0x4ABB930", Offset = "0x4ABA330", VA = "0x184ABB930", Slot = "5")]
    public void Cull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000687 token=0x6000687 RVA=0x4ABB930");
    }

    [Token(Token = "0x6000688")]
    [Address(RVA = "0x4ABBBF0", Offset = "0x4ABA5F0", VA = "0x184ABBBF0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000688 token=0x6000688 RVA=0x4ABBBF0");
    }

    [Token(Token = "0x6000689")]
    [Address(RVA = "0x4ABBFC0", Offset = "0x4ABA9C0", VA = "0x184ABBFC0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000689 token=0x6000689 RVA=0x4ABBFC0");
    }

    [Token(Token = "0x600068A")]
    [Address(RVA = "0x4ABC250", Offset = "0x4ABAC50", VA = "0x184ABC250", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068A token=0x600068A RVA=0x4ABC250");
    }

    [Token(Token = "0x600068B")]
    [Address(RVA = "0x4ABC490", Offset = "0x4ABAE90", VA = "0x184ABC490")]
    private void SyncVolumeRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068B token=0x600068B RVA=0x4ABC490");
    }
}
