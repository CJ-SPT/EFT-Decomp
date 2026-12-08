// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001AE")]
public sealed class Outline : IOutline, IFeature
{
    [Token(Token = "0x4000CFE")]
    [FieldOffset(Offset = "0x10")]
    private readonly HashSet<OutlineRequest> _requests;

    [Token(Token = "0x4000CFF")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly OutlineProfile Profile__BackingField;

    [Token(Token = "0x1700051F")]
    public OutlineProfile Profile
    {
        [Token(Token = "0x6000C11")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C11 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000520")]
    public IReadOnlyCollection<OutlineRequest> Requests
    {
        [Token(Token = "0x6000C12")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C12 token=0x6000C12 RVA=0x747140"); }
    }

    [Token(Token = "0x6000C13")]
    [Address(RVA = "0x4B18810", Offset = "0x4B17210", VA = "0x184B18810")]
    public Outline(OutlineProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C13 token=0x6000C13 RVA=0x4B18810");
    }

    [Token(Token = "0x6000C14")]
    [Address(RVA = "0x4B18930", Offset = "0x4B17330", VA = "0x184B18930", Slot = "6")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C14 token=0x6000C14 RVA=0x4B18930");
    }

    [Token(Token = "0x6000C15")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C15 token=0x6000C15 RVA=0x6C2000");
    }

    [Token(Token = "0x6000C16")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C16 token=0x6000C16 RVA=0x6C2000");
    }

    [Token(Token = "0x6000C17")]
    [Address(RVA = "0x4B189A0", Offset = "0x4B173A0", VA = "0x184B189A0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C17 token=0x6000C17 RVA=0x4B189A0");
    }

    [Token(Token = "0x6000C18")]
    [Address(RVA = "0x4B18A30", Offset = "0x4B17430", VA = "0x184B18A30", Slot = "4")]
    public bool Register(OutlineRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C18 token=0x6000C18 RVA=0x4B18A30");
    }

    [Token(Token = "0x6000C19")]
    [Address(RVA = "0x4B18AA0", Offset = "0x4B174A0", VA = "0x184B18AA0", Slot = "5")]
    public bool Unregister(OutlineRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C19 token=0x6000C19 RVA=0x4B18AA0");
    }
}
