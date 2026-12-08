// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D3")]
public sealed class NotificationGroupLeft : Notification
{
    [Token(Token = "0x400CC72")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("aid")]
    public string PlayerAid;

    [Token(Token = "0x400CC73")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Nickname")]
    public string Name;

    [Token(Token = "0x17002066")]
    public override string Description
    {
        [Token(Token = "0x600E330")]
        [Address(RVA = "0xC9C960", Offset = "0xC9B360", VA = "0x180C9C960", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E330 token=0x600E330 RVA=0xC9C960"); }
    }

    [Token(Token = "0x600E331")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationGroupLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E331 token=0x600E331 RVA=0xC9AB50");
    }
}
