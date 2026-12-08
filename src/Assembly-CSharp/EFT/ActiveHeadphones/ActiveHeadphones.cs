// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x2002478")]
public class ActiveHeadphones : IActiveHeadphones, IHeadphonesTemplateComponent
{
    [Token(Token = "0x400CE8A")]
    [FieldOffset(Offset = "0x10")]
    private readonly IHeadphonesTemplateComponent[] _components;

    [Token(Token = "0x600E656")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ActiveHeadphones(params IHeadphonesTemplateComponent[] components)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E656 token=0x600E656 RVA=0x700780");
    }

    [Token(Token = "0x600E657")]
    [Address(RVA = "0xCD2120", Offset = "0xCD0B20", VA = "0x180CD2120", Slot = "4")]
    public void Configure(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E657 token=0x600E657 RVA=0xCD2120");
    }
}
