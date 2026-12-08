// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002673")]
public sealed class BodyPartBuffRequirement : Requirement
{
    [Token(Token = "0x400D762")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("EffectName")]
    private string _effectName;

    [Token(Token = "0x400D763")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("BodyPart")]
    private string _bodyPart;

    [Token(Token = "0x400D764")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("Excluded")]
    private bool _excluded;

    [Token(Token = "0x400D765")]
    [FieldOffset(Offset = "0x50")]
    private OfflineHealthController _healthController;

    [Token(Token = "0x170022FE")]
    public override ERequirementType Type
    {
        [Token(Token = "0x600F0EB")]
        [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0EB token=0x600F0EB RVA=0xD47590"); }
    }

    [Token(Token = "0x170022FF")]
    [JsonIgnore]
    private EBodyPart BodyPart
    {
        [Token(Token = "0x600F0EC")]
        [Address(RVA = "0xDBF590", Offset = "0xDBDF90", VA = "0x180DBF590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0EC token=0x600F0EC RVA=0xDBF590"); }
    }

    [Token(Token = "0x17002300")]
    public override bool Fulfilled
    {
        [Token(Token = "0x600F0ED")]
        [Address(RVA = "0xDBF6A0", Offset = "0xDBE0A0", VA = "0x180DBF6A0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0ED token=0x600F0ED RVA=0xDBF6A0"); }
    }

    [Token(Token = "0x600F0EE")]
    [Address(RVA = "0xDBF6D0", Offset = "0xDBE0D0", VA = "0x180DBF6D0")]
    private bool HasEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0EE token=0x600F0EE RVA=0xDBF6D0");
    }

    [Token(Token = "0x600F0EF")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void Test(OfflineHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0EF token=0x600F0EF RVA=0x7226F0");
    }

    [Token(Token = "0x600F0F0")]
    [Address(RVA = "0xDBE1E0", Offset = "0xDBCBE0", VA = "0x180DBE1E0")]
    public BodyPartBuffRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F0 token=0x600F0F0 RVA=0xDBE1E0");
    }

    [Token(Token = "0x600F0F1")]
    [Address(RVA = "0xDBF8B0", Offset = "0xDBE2B0", VA = "0x180DBF8B0")]
    [CompilerGenerated]
    private bool _003CHasEffect_003Eb__10_0(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0F1 token=0x600F0F1 RVA=0xDBF8B0");
    }
}
