// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonalPerks;

[Token(Token = "0x200297A")]
[JsonObject(MemberSerialization.OptIn)]
public sealed class SeasonalPerkAllergySubEffects
{
    [Token(Token = "0x200297B")]
    [CompilerGenerated]
    private sealed class _003Cget_AllEffects_003Ed__8
        : IEnumerable<SeasonalPerkSubEffect>,
            IEnumerable,
            IEnumerator<SeasonalPerkSubEffect>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400E47A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400E47B")]
        [FieldOffset(Offset = "0x18")]
        private SeasonalPerkSubEffect _003C_003E2__current;

        [Token(Token = "0x400E47C")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400E47D")]
        [FieldOffset(Offset = "0x28")]
        public SeasonalPerkAllergySubEffects _003C_003E4__this;

        [Token(Token = "0x17002707")]
        private SeasonalPerkSubEffect System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002ESeasonalPerks_002ESeasonalPerkSubEffect_003E_002ECurrent
        {
            [Token(Token = "0x6010217")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010217 token=0x6010217 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17002708")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6010219")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010219 token=0x6010219 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6010214")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_AllEffects_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010214 token=0x6010214 RVA=0x76B320");
        }

        [Token(Token = "0x6010215")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010215 token=0x6010215 RVA=0x6C2000");
        }

        [Token(Token = "0x6010216")]
        [Address(RVA = "0xEDC570", Offset = "0xEDAF70", VA = "0x180EDC570", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010216 token=0x6010216 RVA=0xEDC570");
        }

        [Token(Token = "0x6010218")]
        [Address(RVA = "0xEDC720", Offset = "0xEDB120", VA = "0x180EDC720", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010218 token=0x6010218 RVA=0xEDC720");
        }

        [Token(Token = "0x601021A")]
        [Address(RVA = "0xEDC760", Offset = "0xEDB160", VA = "0x180EDC760", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<SeasonalPerkSubEffect> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002ESeasonalPerks_002ESeasonalPerkSubEffect_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021A token=0x601021A RVA=0xEDC760");
        }

        [Token(Token = "0x601021B")]
        [Address(RVA = "0xEDC760", Offset = "0xEDB160", VA = "0x180EDC760", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021B token=0x601021B RVA=0xEDC760");
        }
    }

    [Token(Token = "0x400E473")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("pain")]
    public readonly PainPerkSubEffect Pain;

    [Token(Token = "0x400E474")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("onPainkillers")]
    public readonly PainkillerPerkSubEffect Painkiller;

    [Token(Token = "0x400E475")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("tremor")]
    public readonly TremorPerkSubEffect Tremor;

    [Token(Token = "0x400E476")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("tunnelVision")]
    public readonly TunnelVisionPerkSubEffect TunnelVision;

    [Token(Token = "0x400E477")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("healthRegeneration")]
    public readonly HealthRegenerationSubEffect HealthRegeneration;

    [Token(Token = "0x400E478")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("hydrationRecovery")]
    public readonly HydrationRecoverySubEffect HydrationRecovery;

    [Token(Token = "0x400E479")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("energyRecovery")]
    public readonly EnergyRecoverySubEffect EnergyRecovery;

    [Token(Token = "0x17002706")]
    public IEnumerable<SeasonalPerkSubEffect> AllEffects
    {
        [Token(Token = "0x6010212")]
        [Address(RVA = "0xEDC170", Offset = "0xEDAB70", VA = "0x180EDC170")]
        [IteratorStateMachine(typeof(_003Cget_AllEffects_003Ed__8))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010212 token=0x6010212 RVA=0xEDC170"); }
    }

    [Token(Token = "0x6010213")]
    [Address(RVA = "0xEDC220", Offset = "0xEDAC20", VA = "0x180EDC220")]
    public SeasonalPerkAllergySubEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010213 token=0x6010213 RVA=0xEDC220");
    }
}
