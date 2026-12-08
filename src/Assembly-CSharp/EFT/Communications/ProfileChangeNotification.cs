// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023C5")]
public abstract class ProfileChangeNotification<TValue> : Notification, IProfileChangeNotification
{
    [Token(Token = "0x400CC5A")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("Changes")]
    public Dictionary<string, TValue> Changes;

    [Token(Token = "0x17002050")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E307")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E307 token=0x600E307 RVA=unavailable"); }
    }

    [Token(Token = "0x600E308")]
    protected abstract void ApplySingleChange(IEftSession session, string entity, TValue value);

    [Token(Token = "0x600E309")]
    public void Apply(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E309 token=0x600E309 RVA=unavailable");
    }

    [Token(Token = "0x600E30A")]
    protected ProfileChangeNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E30A token=0x600E30A RVA=unavailable");
    }
}
