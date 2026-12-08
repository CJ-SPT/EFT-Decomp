// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio;
using EFT.DataProviding;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x2002486")]
public class HeadphonesLocalTemplatesContainer : IDataContainer
{
    [Token(Token = "0x400CED5")]
    [FieldOffset(Offset = "0x10")]
    private readonly HeadphonesTemplate _fallback;

    [Token(Token = "0x400CED6")]
    [FieldOffset(Offset = "0x18")]
    private readonly HeadphonesTemplate _fullMute;

    [Token(Token = "0x400CED7")]
    [FieldOffset(Offset = "0x20")]
    private readonly HeadphonesApplyContext _fallbackContext;

    [Token(Token = "0x400CED8")]
    [FieldOffset(Offset = "0x30")]
    private readonly HeadphonesApplyContext _fullMuteContext;

    [Token(Token = "0x400CED9")]
    [FieldOffset(Offset = "0x40")]
    private ClientAudioSettings.ClientCustomHeadphonesTemplates _templates;

    [Token(Token = "0x400CEDA")]
    [FieldOffset(Offset = "0x48")]
    private HeadphonesApplyContext _default;

    [Token(Token = "0x400CEDB")]
    [FieldOffset(Offset = "0x58")]
    private HeadphonesApplyContext _lowMute;

    [Token(Token = "0x400CEDC")]
    [FieldOffset(Offset = "0x68")]
    private HeadphonesApplyContext _strongMute;

    [Token(Token = "0x400CEDD")]
    [FieldOffset(Offset = "0x78")]
    private HeadphonesApplyContext _spectator;

    [Token(Token = "0x17002154")]
    public HeadphonesApplyContext Default
    {
        [Token(Token = "0x600E681")]
        [Address(RVA = "0xCD4620", Offset = "0xCD3020", VA = "0x180CD4620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E681 token=0x600E681 RVA=0xCD4620"); }
    }

    [Token(Token = "0x17002155")]
    public HeadphonesApplyContext LowMute
    {
        [Token(Token = "0x600E682")]
        [Address(RVA = "0xCD4640", Offset = "0xCD3040", VA = "0x180CD4640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E682 token=0x600E682 RVA=0xCD4640"); }
    }

    [Token(Token = "0x17002156")]
    public HeadphonesApplyContext StrongMute
    {
        [Token(Token = "0x600E683")]
        [Address(RVA = "0xCD4660", Offset = "0xCD3060", VA = "0x180CD4660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E683 token=0x600E683 RVA=0xCD4660"); }
    }

    [Token(Token = "0x17002157")]
    public HeadphonesApplyContext Spectator
    {
        [Token(Token = "0x600E684")]
        [Address(RVA = "0xCD4680", Offset = "0xCD3080", VA = "0x180CD4680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E684 token=0x600E684 RVA=0xCD4680"); }
    }

    [Token(Token = "0x17002158")]
    public HeadphonesApplyContext FullMute
    {
        [Token(Token = "0x600E685")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E685 token=0x600E685 RVA=0xCD24C0"); }
    }

    [Token(Token = "0x600E680")]
    [Address(RVA = "0xCD4120", Offset = "0xCD2B20", VA = "0x180CD4120")]
    public HeadphonesLocalTemplatesContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E680 token=0x600E680 RVA=0xCD4120");
    }

    [Token(Token = "0x600E686")]
    [Address(RVA = "0xCD46A0", Offset = "0xCD30A0", VA = "0x180CD46A0")]
    public void SetTemplates(ClientAudioSettings.ClientCustomHeadphonesTemplates templates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E686 token=0x600E686 RVA=0xCD46A0");
    }

    [Token(Token = "0x600E687")]
    [Address(RVA = "0xCD48F0", Offset = "0xCD32F0", VA = "0x180CD48F0")]
    public HeadphonesApplyContext GetHeadphonesTemplateByDeaf(EDeafStrength deafStrength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E687 token=0x600E687 RVA=0xCD48F0");
    }
}
