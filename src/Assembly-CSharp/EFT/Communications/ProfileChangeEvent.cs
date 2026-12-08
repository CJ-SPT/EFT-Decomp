// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Serializable]
[Token(Token = "0x2002396")]
public sealed class ProfileChangeEvent
{
    [Token(Token = "0x2002397")]
    private enum EAuxiliaryTypes
    {
        [Token(Token = "0x400CC0C")]
        ProfileUnlock,

        [Token(Token = "0x400CC0D")]
        LockTrader,

        [Token(Token = "0x400CC0E")]
        AssortmentLockRule,

        [Token(Token = "0x400CC0F")]
        ForgetItems,
    }

    [Token(Token = "0x400CC04")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnUpdate;

    [Token(Token = "0x400CC05")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x400CC06")]
    [FieldOffset(Offset = "0x20")]
    public string MessageId;

    [Token(Token = "0x400CC07")]
    [FieldOffset(Offset = "0x28")]
    public ENotificationType Type;

    [Token(Token = "0x400CC08")]
    [FieldOffset(Offset = "0x30")]
    public string Entity;

    [Token(Token = "0x400CC09")]
    [FieldOffset(Offset = "0x38")]
    public double? Value;

    [Token(Token = "0x400CC0A")]
    [FieldOffset(Offset = "0x48")]
    public bool Redeemed;

    [Token(Token = "0x17002032")]
    public string EntityName
    {
        [Token(Token = "0x600E279")]
        [Address(RVA = "0xC92740", Offset = "0xC91140", VA = "0x180C92740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E279 token=0x600E279 RVA=0xC92740"); }
    }

    [Token(Token = "0x17002033")]
    public string Description
    {
        [Token(Token = "0x600E27A")]
        [Address(RVA = "0xC92890", Offset = "0xC91290", VA = "0x180C92890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E27A token=0x600E27A RVA=0xC92890"); }
    }

    [Token(Token = "0x1400028A")]
    public event Action OnUpdate
    {
        [Token(Token = "0x600E277")]
        [Address(RVA = "0xC92560", Offset = "0xC90F60", VA = "0x180C92560")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E277 token=0x600E277 RVA=0xC92560"); }
        [Token(Token = "0x600E278")]
        [Address(RVA = "0xC92650", Offset = "0xC91050", VA = "0x180C92650")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E278 token=0x600E278 RVA=0xC92650"); }
    }

    [Token(Token = "0x600E27B")]
    [Address(RVA = "0xC92E30", Offset = "0xC91830", VA = "0x180C92E30")]
    public void Redeem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E27B token=0x600E27B RVA=0xC92E30");
    }

    [Token(Token = "0x600E27C")]
    [Address(RVA = "0xC92E50", Offset = "0xC91850", VA = "0x180C92E50")]
    public void Restore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E27C token=0x600E27C RVA=0xC92E50");
    }

    [Token(Token = "0x600E27D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileChangeEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E27D token=0x600E27D RVA=0x6C2000");
    }
}
