// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002CDE")]
public struct SyncHealthPacket : INestable<SyncHealthPacket>
{
    [Token(Token = "0x2002CDF")]
    public enum ESyncType
    {
        [Token(Token = "0x400F2A3")]
        AddEffect,

        [Token(Token = "0x400F2A4")]
        RemoveEffect,

        [Token(Token = "0x400F2A5")]
        EffectNextState,

        [Token(Token = "0x400F2A6")]
        EffectStateTime,

        [Token(Token = "0x400F2A7")]
        EffectStrength,

        [Token(Token = "0x400F2A8")]
        EffectMedResource,

        [Token(Token = "0x400F2A9")]
        EffectStimulatorBuff,

        [Token(Token = "0x400F2AA")]
        IsAlive,

        [Token(Token = "0x400F2AB")]
        BodyHealth,

        [Token(Token = "0x400F2AC")]
        Energy,

        [Token(Token = "0x400F2AD")]
        Hydration,

        [Token(Token = "0x400F2AE")]
        Temperature,

        [Token(Token = "0x400F2AF")]
        DamageCoeff,

        [Token(Token = "0x400F2B0")]
        ApplyDamage,

        [Token(Token = "0x400F2B1")]
        DestroyedBodyPart,

        [Token(Token = "0x400F2B2")]
        HealthRates,

        [Token(Token = "0x400F2B3")]
        HealerDone,

        [Token(Token = "0x400F2B4")]
        BurnEyes,

        [Token(Token = "0x400F2B5")]
        Poison,

        [Token(Token = "0x400F2B6")]
        StaminaCoeff,

        [Token(Token = "0x400F2B7")]
        Stamina,

        [Token(Token = "0x400F2B8")]
        PhysicalState,
    }

    [Token(Token = "0x2002CE0")]
    public struct SyncAddEffect
    {
        [Token(Token = "0x2002CE1")]
        public enum EExtraDataType
        {
            [Token(Token = "0x400F2C4")]
            None,

            [Token(Token = "0x400F2C5")]
            MedEffect,

            [Token(Token = "0x400F2C6")]
            Stimulator,
        }

        [StructLayout(LayoutKind.Explicit)]
        [Token(Token = "0x2002CE2")]
        public struct ExtraDataUnion
        {
            [Token(Token = "0x400F2C7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public MedEffectStore MedEffect;

            [Token(Token = "0x400F2C8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public StimulatorStore Stimulator;
        }

        [Token(Token = "0x400F2B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public byte Type;

        [Token(Token = "0x400F2BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public EBodyPart BodyPart;

        [Token(Token = "0x400F2BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float DelayTime;

        [Token(Token = "0x400F2BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float BuildUpTime;

        [Token(Token = "0x400F2BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float WorkTime;

        [Token(Token = "0x400F2BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float ResidueTime;

        [Token(Token = "0x400F2C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float Strength;

        [Token(Token = "0x400F2C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EExtraDataType ExtraDataType;

        [Token(Token = "0x400F2C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExtraDataUnion ExtraData;

        [Token(Token = "0x601161A")]
        [Address(RVA = "0x103A380", Offset = "0x1038D80", VA = "0x18103A380", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161A token=0x601161A RVA=0x103A380");
        }
    }

    [Token(Token = "0x2002CE3")]
    public struct SyncRemoveEffect
    {
        [Token(Token = "0x400F2C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x601161B")]
        [Address(RVA = "0x103A680", Offset = "0x1039080", VA = "0x18103A680", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161B token=0x601161B RVA=0x103A680");
        }
    }

    [Token(Token = "0x2002CE4")]
    public struct SyncEffectNextState
    {
        [Token(Token = "0x400F2CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float StateTime;

        [Token(Token = "0x601161C")]
        [Address(RVA = "0x103A730", Offset = "0x1039130", VA = "0x18103A730", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161C token=0x601161C RVA=0x103A730");
        }
    }

    [Token(Token = "0x2002CE5")]
    public struct SyncEffectStateTime
    {
        [Token(Token = "0x400F2CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float RemainingStateTime;

        [Token(Token = "0x601161D")]
        [Address(RVA = "0x103A960", Offset = "0x1039360", VA = "0x18103A960", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161D token=0x601161D RVA=0x103A960");
        }
    }

    [Token(Token = "0x2002CE6")]
    public struct SyncEffectStrength
    {
        [Token(Token = "0x400F2CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Strength;

        [Token(Token = "0x601161E")]
        [Address(RVA = "0x103AB90", Offset = "0x1039590", VA = "0x18103AB90", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161E token=0x601161E RVA=0x103AB90");
        }
    }

    [Token(Token = "0x2002CE7")]
    public struct SyncEffectMedResource
    {
        [Token(Token = "0x400F2D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Resource;

        [Token(Token = "0x601161F")]
        [Address(RVA = "0x103ADC0", Offset = "0x10397C0", VA = "0x18103ADC0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601161F token=0x601161F RVA=0x103ADC0");
        }
    }

    [Token(Token = "0x2002CE8")]
    public struct SyncEffectStimulatorBuff
    {
        [Token(Token = "0x400F2D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400F2D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int BuffIndex;

        [Token(Token = "0x400F2D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool BuffActivate;

        [Token(Token = "0x400F2D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float BuffValue;

        [Token(Token = "0x400F2D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float BuffDuration;

        [Token(Token = "0x400F2D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float BuffDelay;

        [Token(Token = "0x6011620")]
        [Address(RVA = "0x103AFF0", Offset = "0x10399F0", VA = "0x18103AFF0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011620 token=0x6011620 RVA=0x103AFF0");
        }
    }

    [Token(Token = "0x2002CE9")]
    public struct SyncIsAlive
    {
        [Token(Token = "0x400F2D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool IsAlive;

        [Token(Token = "0x400F2D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public EDamageType DamageType;

        [Token(Token = "0x6011621")]
        [Address(RVA = "0x103B510", Offset = "0x1039F10", VA = "0x18103B510", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011621 token=0x6011621 RVA=0x103B510");
        }
    }

    [Token(Token = "0x2002CEA")]
    public struct SyncBodyHealth
    {
        [Token(Token = "0x400F2DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart BodyPart;

        [Token(Token = "0x400F2DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Value;

        [Token(Token = "0x6011622")]
        [Address(RVA = "0x103B750", Offset = "0x103A150", VA = "0x18103B750", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011622 token=0x6011622 RVA=0x103B750");
        }
    }

    [Token(Token = "0x2002CEB")]
    public struct SyncHealthFactor
    {
        [Token(Token = "0x400F2DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Value;

        [Token(Token = "0x400F2DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int EffectId;

        [Token(Token = "0x6011623")]
        [Address(RVA = "0x103B990", Offset = "0x103A390", VA = "0x18103B990", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011623 token=0x6011623 RVA=0x103B990");
        }
    }

    [Token(Token = "0x2002CEC")]
    public struct SyncDamageCoeff
    {
        [Token(Token = "0x400F2DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float DamageCoeff;

        [Token(Token = "0x6011624")]
        [Address(RVA = "0x103BBC0", Offset = "0x103A5C0", VA = "0x18103BBC0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011624 token=0x6011624 RVA=0x103BBC0");
        }
    }

    [Token(Token = "0x2002CED")]
    public struct SyncStaminaCoeff
    {
        [Token(Token = "0x400F2DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float StaminaCoeff;

        [Token(Token = "0x6011625")]
        [Address(RVA = "0x103BC70", Offset = "0x103A670", VA = "0x18103BC70", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011625 token=0x6011625 RVA=0x103BC70");
        }
    }

    [Token(Token = "0x2002CEE")]
    public struct SyncPhysicalState
    {
        [Token(Token = "0x400F2E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Stamina;

        [Token(Token = "0x400F2E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float HandsStamina;

        [Token(Token = "0x400F2E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float Oxygen;

        [Token(Token = "0x6011626")]
        [Address(RVA = "0x103BD20", Offset = "0x103A720", VA = "0x18103BD20", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011626 token=0x6011626 RVA=0x103BD20");
        }
    }

    [Token(Token = "0x2002CEF")]
    public struct SyncApplyDamage
    {
        [Token(Token = "0x400F2E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart BodyPart;

        [Token(Token = "0x400F2E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float Damage;

        [Token(Token = "0x400F2E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public EDamageType DamageType;

        [Token(Token = "0x6011627")]
        [Address(RVA = "0x103C010", Offset = "0x103AA10", VA = "0x18103C010", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011627 token=0x6011627 RVA=0x103C010");
        }
    }

    [Token(Token = "0x2002CF0")]
    public struct SyncDestroyedBodyPart
    {
        [Token(Token = "0x400F2E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EBodyPart BodyPart;

        [Token(Token = "0x400F2E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public bool IsDestroyed;

        [Token(Token = "0x400F2E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public EDamageType DamageType;

        [Token(Token = "0x400F2E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float HealthMaximum;

        [Token(Token = "0x6011628")]
        [Address(RVA = "0x103C320", Offset = "0x103AD20", VA = "0x18103C320", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011628 token=0x6011628 RVA=0x103C320");
        }
    }

    [Token(Token = "0x2002CF1")]
    public struct SyncHealthRates
    {
        [Token(Token = "0x400F2EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float HealRate;

        [Token(Token = "0x400F2EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float DamageRate;

        [Token(Token = "0x400F2EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public float DamageMultiplier;

        [Token(Token = "0x400F2ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float Energy;

        [Token(Token = "0x400F2EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float Hydration;

        [Token(Token = "0x400F2EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float Temperature;

        [Token(Token = "0x6011629")]
        [Address(RVA = "0x103C6F0", Offset = "0x103B0F0", VA = "0x18103C6F0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011629 token=0x6011629 RVA=0x103C6F0");
        }
    }

    [Token(Token = "0x2002CF2")]
    public struct SyncHealerDone
    {
        [Token(Token = "0x400F2F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x601162A")]
        [Address(RVA = "0x103CC20", Offset = "0x103B620", VA = "0x18103CC20", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162A token=0x601162A RVA=0x103CC20");
        }
    }

    [Token(Token = "0x2002CF3")]
    public struct SyncBurnEyes
    {
        [Token(Token = "0x400F2F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x400F2F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float DistanceStrength;

        [Token(Token = "0x400F2F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float NormalTime;

        [Token(Token = "0x601162B")]
        [Address(RVA = "0x103CCD0", Offset = "0x103B6D0", VA = "0x18103CCD0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601162B token=0x601162B RVA=0x103CCD0");
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    [Token(Token = "0x2002CF4")]
    public struct NetworkSyncHealthDataUnion
    {
        [Token(Token = "0x400F2F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncAddEffect AddEffect;

        [Token(Token = "0x400F2F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncRemoveEffect RemoveEffect;

        [Token(Token = "0x400F2F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncEffectNextState EffectNextState;

        [Token(Token = "0x400F2F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncEffectStateTime EffectStateTime;

        [Token(Token = "0x400F2F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncEffectStrength EffectStrength;

        [Token(Token = "0x400F2F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncEffectMedResource EffectMedResource;

        [Token(Token = "0x400F2FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncEffectStimulatorBuff EffectStimulatorBuff;

        [Token(Token = "0x400F2FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncIsAlive IsAlive;

        [Token(Token = "0x400F2FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncBodyHealth BodyHealth;

        [Token(Token = "0x400F2FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthFactor Energy;

        [Token(Token = "0x400F2FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthFactor Hydration;

        [Token(Token = "0x400F2FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthFactor Temperature;

        [Token(Token = "0x400F300")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthFactor Poison;

        [Token(Token = "0x400F301")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncDamageCoeff DamageCoeff;

        [Token(Token = "0x400F302")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncStaminaCoeff StaminaCoeff;

        [Token(Token = "0x400F303")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthFactor Stamina;

        [Token(Token = "0x400F304")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncPhysicalState PhysicalState;

        [Token(Token = "0x400F305")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncApplyDamage ApplyDamage;

        [Token(Token = "0x400F306")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncDestroyedBodyPart DestroyedBodyPart;

        [Token(Token = "0x400F307")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealthRates HealthRates;

        [Token(Token = "0x400F308")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncHealerDone HealerDone;

        [Token(Token = "0x400F309")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SyncBurnEyes BurnEyes;
    }

    [Token(Token = "0x400F29F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public ESyncType SyncType;

    [Token(Token = "0x400F2A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public NetworkSyncHealthDataUnion Data;

    [Token(Token = "0x400F2A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private INestable<SyncHealthPacket> Nested__BackingField;

    [Token(Token = "0x17002ABC")]
    public INestable<SyncHealthPacket> Nested
    {
        [Token(Token = "0x6011617")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "4")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011617 token=0x6011617 RVA=0x718780"); }
        [Token(Token = "0x6011618")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790", Slot = "5")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011618 token=0x6011618 RVA=0x718790"); }
    }

    [Token(Token = "0x6011619")]
    [Address(RVA = "0x1039D60", Offset = "0x1038760", VA = "0x181039D60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011619 token=0x6011619 RVA=0x1039D60");
    }
}
