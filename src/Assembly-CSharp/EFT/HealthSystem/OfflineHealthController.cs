// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using EFT.UI.HealthTreatment;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C0F")]
public class OfflineHealthController : BaseHealthController<OfflineHealthController.Effect>
{
    [Token(Token = "0x2002C10")]
    protected class Berserk : Effect, IBerserk, IHealthEffect, IDesirable
    {
        [Token(Token = "0x6011449")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Berserk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011449 token=0x6011449 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C11")]
    protected class HeavyBleeding
        : Bleeding,
            IHeavyBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A4A")]
        protected override EffectsSettings.BleedingSettings BleedingSettings
        {
            [Token(Token = "0x601144A")]
            [Address(RVA = "0x102AD10", Offset = "0x1029710", VA = "0x18102AD10", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601144A token=0x601144A RVA=0x102AD10"); }
        }

        [Token(Token = "0x601144B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HeavyBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601144B token=0x601144B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C12")]
    protected class LightBleeding
        : Bleeding,
            ILightBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A4B")]
        protected override EffectsSettings.BleedingSettings BleedingSettings
        {
            [Token(Token = "0x601144C")]
            [Address(RVA = "0x102AD60", Offset = "0x1029760", VA = "0x18102AD60", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601144C token=0x601144C RVA=0x102AD60"); }
        }

        [Token(Token = "0x601144D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601144D token=0x601144D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C13")]
    protected abstract class Bleeding : Effect
    {
        [Token(Token = "0x17002A4C")]
        protected abstract EffectsSettings.BleedingSettings BleedingSettings
        {
            [Token(Token = "0x601144E")]
            get;
        }

        [Token(Token = "0x17002A4D")]
        public int HealExperience
        {
            [Token(Token = "0x601144F")]
            [Address(RVA = "0x102ADB0", Offset = "0x10297B0", VA = "0x18102ADB0", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601144F token=0x601144F RVA=0x102ADB0"); }
        }

        [Token(Token = "0x17002A4E")]
        public float RemovePrice
        {
            [Token(Token = "0x6011450")]
            [Address(RVA = "0x102ADE0", Offset = "0x10297E0", VA = "0x18102ADE0", Slot = "36")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011450 token=0x6011450 RVA=0x102ADE0"); }
        }

        [Token(Token = "0x6011451")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Bleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011451 token=0x6011451 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C14")]
    protected class LightBleedingSuppressed : Effect, ILightBleedingSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x6011452")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightBleedingSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011452 token=0x6011452 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C15")]
    protected class HeavyBleedingSuppressed : Effect, IHeavyBleedingSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x6011453")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HeavyBleedingSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011453 token=0x6011453 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C16")]
    protected class BodyTemperature : Effect, IBodyTemperature, IHealthEffect, IDesirable
    {
        [Token(Token = "0x6011454")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BodyTemperature()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011454 token=0x6011454 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C17")]
    protected class ChronicStaminaFatigue : Effect, IChronicStaminaFatigue, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x6011455")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChronicStaminaFatigue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011455 token=0x6011455 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C18")]
    protected class Contusion : Effect, IContusion, IHealthEffect, IStackable
    {
        [Token(Token = "0x6011456")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Contusion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011456 token=0x6011456 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C19")]
    protected class DamageModifier : Effect, IDamageModifier, IHealthEffect
    {
        [Token(Token = "0x6011457")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DamageModifier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011457 token=0x6011457 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C1A")]
    protected class Dehydration : Effect, IDehydration, IHealthEffect, IRestorable
    {
        [Token(Token = "0x6011458")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Dehydration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011458 token=0x6011458 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C1B")]
    protected class Disorientation : Effect, IDisorientation, IHealthEffect
    {
        [Token(Token = "0x6011459")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Disorientation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011459 token=0x6011459 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C1C")]
    protected class Encumbered : Effect, IEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x601145A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Encumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145A token=0x601145A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C1D")]
    protected class Endurance : Effect<EnduranceEffectStore>, IEndurance, IHealthEffect
    {
        [Token(Token = "0x17002A4F")]
        public bool Absolute
        {
            [Token(Token = "0x601145B")]
            [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145B token=0x601145B RVA=0x7187F0"); }
        }

        [Token(Token = "0x601145C")]
        [Address(RVA = "0x102AE10", Offset = "0x1029810", VA = "0x18102AE10", Slot = "29")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145C token=0x601145C RVA=0x102AE10");
        }

        [Token(Token = "0x601145D")]
        [Address(RVA = "0x102AE60", Offset = "0x1029860", VA = "0x18102AE60", Slot = "31")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145D token=0x601145D RVA=0x102AE60");
        }

        [Token(Token = "0x601145E")]
        [Address(RVA = "0x102AEB0", Offset = "0x10298B0", VA = "0x18102AEB0")]
        public Endurance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145E token=0x601145E RVA=0x102AEB0");
        }
    }

    [Token(Token = "0x2002C1E")]
    protected class Exhaustion : Effect, IExhaustion, IHealthEffect, IRestorable
    {
        [Token(Token = "0x601145F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Exhaustion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601145F token=0x601145F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C1F")]
    protected class Existence : Effect, IExistence, IHealthEffect, IDesirable
    {
        [Token(Token = "0x6011460")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Existence()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011460 token=0x6011460 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C20")]
    protected class Flash : Effect, IFlash, IHealthEffect
    {
        [Token(Token = "0x6011461")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Flash()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011461 token=0x6011461 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C21")]
    protected class Fracture : Effect, IFracture, IRestorable, IExperienceHealthEffect, IHealthEffect, IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A50")]
        public int HealExperience
        {
            [Token(Token = "0x6011462")]
            [Address(RVA = "0x102AEE0", Offset = "0x10298E0", VA = "0x18102AEE0", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011462 token=0x6011462 RVA=0x102AEE0"); }
        }

        [Token(Token = "0x17002A51")]
        public float RemovePrice
        {
            [Token(Token = "0x6011463")]
            [Address(RVA = "0x102AF40", Offset = "0x1029940", VA = "0x18102AF40", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011463 token=0x6011463 RVA=0x102AF40"); }
        }

        [Token(Token = "0x6011464")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Fracture()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011464 token=0x6011464 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C22")]
    protected class FractureSuppressed : Effect, IFractureSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x6011465")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FractureSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011465 token=0x6011465 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C23")]
    protected sealed class Frostbite : Effect, IFrostbite, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x6011466")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Frostbite()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011466 token=0x6011466 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C24")]
    protected class FullHealthRegenerationEffect : Effect, IFullHealthRegenerationEffect, IHealthEffect, IRestorable
    {
        [Token(Token = "0x6011467")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011467 token=0x6011467 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C25")]
    protected sealed class HalloweenBuff : Effect, IHalloweenBuff, IHealthEffect
    {
        [Token(Token = "0x6011468")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HalloweenBuff()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011468 token=0x6011468 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C26")]
    protected class HealthBoost : Effect, IHealthBoost, IHealthEffect
    {
        [Token(Token = "0x17002A52")]
        public int HealExperience
        {
            [Token(Token = "0x6011469")]
            [Address(RVA = "0x102AFA0", Offset = "0x10299A0", VA = "0x18102AFA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011469 token=0x6011469 RVA=0x102AFA0"); }
        }

        [Token(Token = "0x601146A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealthBoost()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601146A token=0x601146A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C27")]
    protected sealed class ImmunityPreventedNegativeEffect : Effect, IImmunityPreventedNegativeEffect, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x601146B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ImmunityPreventedNegativeEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601146B token=0x601146B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C28")]
    protected class Intoxication
        : Effect,
            IIntoxication,
            IRestorable,
            IPermanent,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A53")]
        public int HealExperience
        {
            [Token(Token = "0x601146C")]
            [Address(RVA = "0x102AFE0", Offset = "0x10299E0", VA = "0x18102AFE0", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601146C token=0x601146C RVA=0x102AFE0"); }
        }

        [Token(Token = "0x17002A54")]
        public float RemovePrice
        {
            [Token(Token = "0x601146D")]
            [Address(RVA = "0x102B040", Offset = "0x1029A40", VA = "0x18102B040", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601146D token=0x601146D RVA=0x102B040"); }
        }

        [Token(Token = "0x601146E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Intoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601146E token=0x601146E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C29")]
    protected class LethalIntoxication
        : Effect,
            ILethalIntoxication,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect,
            IEffectTriggersUIPanel
    {
        [Token(Token = "0x17002A55")]
        public override bool Critical
        {
            [Token(Token = "0x601146F")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "22")]
            get
            {
                // Reimplemented token=0x0601146F nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17002A56")]
        public int HealExperience
        {
            [Token(Token = "0x6011470")]
            [Address(RVA = "0x102B0A0", Offset = "0x1029AA0", VA = "0x18102B0A0", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011470 token=0x6011470 RVA=0x102B0A0"); }
        }

        [Token(Token = "0x17002A57")]
        public float RemovePrice
        {
            [Token(Token = "0x6011471")]
            [Address(RVA = "0x102B100", Offset = "0x1029B00", VA = "0x18102B100", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011471 token=0x6011471 RVA=0x102B100"); }
        }

        [Token(Token = "0x6011472")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LethalIntoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011472 token=0x6011472 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C2A")]
    protected class LowEdgeHealth : Effect, ILowEdgeHealth, IHealthEffect
    {
        [Token(Token = "0x6011473")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LowEdgeHealth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011473 token=0x6011473 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C2B")]
    protected class MedEffect : Effect<MedEffectStore>, IMedEffect, IHealthEffect, IInitializable, IStackable, IDesirable
    {
        [Token(Token = "0x400F145")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private Item MedItem__BackingField;

        [Token(Token = "0x400F146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private HealthEffectsComponent _healthEffects;

        [Token(Token = "0x400F147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private MedKitComponent _medKit;

        [Token(Token = "0x400F148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private FoodDrinkComponent _foodDrink;

        [Token(Token = "0x400F149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private float _amount;

        [Token(Token = "0x400F14A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        private float _itemResourceUsageMultiplier;

        [Token(Token = "0x17002A58")]
        public Item MedItem
        {
            [Token(Token = "0x6011474")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "34")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011474 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MedItem__BackingField;
            }
            [Token(Token = "0x6011475")]
            [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011475 token=0x6011475 RVA=0x7227D0"); }
        }

        [Token(Token = "0x17002A59")]
        public float Amount
        {
            [Token(Token = "0x6011476")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011476 token=0x6011476 RVA=0x6C37D0"); }
        }

        [Token(Token = "0x17002A5A")]
        public bool NoMove
        {
            [Token(Token = "0x6011477")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "36")]
            get
            {
                // Reimplemented token=0x06011477 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x6011478")]
        [Address(RVA = "0x102B160", Offset = "0x1029B60", VA = "0x18102B160", Slot = "28")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011478 token=0x6011478 RVA=0x102B160");
        }

        [Token(Token = "0x6011479")]
        [Address(RVA = "0x102B450", Offset = "0x1029E50", VA = "0x18102B450", Slot = "29")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011479 token=0x6011479 RVA=0x102B450");
        }

        [Token(Token = "0x601147A")]
        [Address(RVA = "0x102C470", Offset = "0x102AE70", VA = "0x18102C470", Slot = "30")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147A token=0x601147A RVA=0x102C470");
        }

        [Token(Token = "0x601147B")]
        [Address(RVA = "0x102C480", Offset = "0x102AE80", VA = "0x18102C480")]
        public MedEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147B token=0x601147B RVA=0x102C480");
        }

        [Token(Token = "0x601147C")]
        [Address(RVA = "0x102C4B0", Offset = "0x102AEB0", VA = "0x18102C4B0")]
        [CompilerGenerated]
        private bool _003CAdded_003Eb__13_0(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147C token=0x601147C RVA=0x102C4B0");
        }
    }

    [Token(Token = "0x2002C2C")]
    protected class MisfireEffect : Effect, IMisfireEffect, IHealthEffect
    {
        [Token(Token = "0x601147D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MisfireEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147D token=0x601147D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C2D")]
    protected class MildMusclePain : MusclePain, IMildMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x17002A5B")]
        protected override EffectsSettings.MusclePainSettings Settings
        {
            [Token(Token = "0x601147E")]
            [Address(RVA = "0x102C510", Offset = "0x102AF10", VA = "0x18102C510", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147E token=0x601147E RVA=0x102C510"); }
        }

        [Token(Token = "0x601147F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MildMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601147F token=0x601147F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C2E")]
    protected class SevereMusclePain : MusclePain, ISevereMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x17002A5C")]
        protected override EffectsSettings.MusclePainSettings Settings
        {
            [Token(Token = "0x6011480")]
            [Address(RVA = "0x102C570", Offset = "0x102AF70", VA = "0x18102C570", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011480 token=0x6011480 RVA=0x102C570"); }
        }

        [Token(Token = "0x6011481")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SevereMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011481 token=0x6011481 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C2F")]
    protected abstract class MusclePain : Effect
    {
        [Token(Token = "0x17002A5D")]
        protected abstract EffectsSettings.MusclePainSettings Settings
        {
            [Token(Token = "0x6011482")]
            get;
        }

        [Token(Token = "0x17002A5E")]
        public float GymEffectivity
        {
            [Token(Token = "0x6011483")]
            [Address(RVA = "0x102C5D0", Offset = "0x102AFD0", VA = "0x18102C5D0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011483 token=0x6011483 RVA=0x102C5D0"); }
        }

        [Token(Token = "0x17002A5F")]
        public float TraumaChance
        {
            [Token(Token = "0x6011484")]
            [Address(RVA = "0x102C600", Offset = "0x102B000", VA = "0x18102C600")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011484 token=0x6011484 RVA=0x102C600"); }
        }

        [Token(Token = "0x6011485")]
        [Address(RVA = "0x102C630", Offset = "0x102B030", VA = "0x18102C630", Slot = "33")]
        public override Profile.HealthInfo.EffectInfo Store()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011485 token=0x6011485 RVA=0x102C630");
        }

        [Token(Token = "0x6011486")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected MusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011486 token=0x6011486 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C30")]
    protected class OverEncumbered : Effect, IOverEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x6011487")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public OverEncumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011487 token=0x6011487 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C31")]
    protected class Pain : Effect, IPain, IExperienceHealthEffect, IHealthEffect, IHiddenByAnotherEffectAllOverBody
    {
        [Token(Token = "0x17002A60")]
        public int HealExperience
        {
            [Token(Token = "0x6011488")]
            [Address(RVA = "0x102C6B0", Offset = "0x102B0B0", VA = "0x18102C6B0", Slot = "34")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011488 token=0x6011488 RVA=0x102C6B0"); }
        }

        [Token(Token = "0x17002A61")]
        public Type[] HiddenByTypes
        {
            [Token(Token = "0x6011489")]
            [Address(RVA = "0x102C6F0", Offset = "0x102B0F0", VA = "0x18102C6F0", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011489 token=0x6011489 RVA=0x102C6F0"); }
        }

        [Token(Token = "0x601148A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Pain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601148A token=0x601148A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C32")]
    protected class PainSuppressed : Effect, IPainSuppressed, ISuppressedEffect
    {
        [Token(Token = "0x601148B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainSuppressed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601148B token=0x601148B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C33")]
    protected class PainKiller : Effect, IPainKiller, IHealthEffect, IStackableFromDifferentTemplates, IDesirable, IInitializable
    {
        [Token(Token = "0x400F14B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [CompilerGenerated]
        private string ItemTemplateId__BackingField;

        [Token(Token = "0x17002A62")]
        public string ItemTemplateId
        {
            [Token(Token = "0x601148C")]
            [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "34")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601148C nativeRVA=0x7226E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemTemplateId__BackingField;
            }
            [Token(Token = "0x601148D")]
            [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601148D token=0x601148D RVA=0x7226F0"); }
        }

        [Token(Token = "0x601148E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
        public void UpdateWithSameOne(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601148E token=0x601148E RVA=0x6C2000");
        }

        [Token(Token = "0x601148F")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        public void StoreValues(string templateId, float duration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601148F token=0x601148F RVA=0x7226F0");
        }

        [Token(Token = "0x6011490")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainKiller()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011490 token=0x6011490 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C34")]
    protected class PanicEffect : Effect, IPanicEffect, IHealthEffect
    {
        [Token(Token = "0x6011491")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PanicEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011491 token=0x6011491 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C35")]
    protected class PerkTimedRatesEffect : Effect, IPerkTimedRatesEffect, IHealthEffect, IStackable, IInitializable
    {
        [Token(Token = "0x6011492")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkTimedRatesEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011492 token=0x6011492 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C36")]
    protected sealed class PerkHealthRegenerationEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011493")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011493 token=0x6011493 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C37")]
    protected sealed class PerkEnergyRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011494")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkEnergyRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011494 token=0x6011494 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C38")]
    protected sealed class PerkHydrationRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011495")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHydrationRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011495 token=0x6011495 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C39")]
    protected sealed class PerkPainKillerEffect : PainKiller
    {
        [Token(Token = "0x6011496")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkPainKillerEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011496 token=0x6011496 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C3A")]
    protected class RadExposure : Effect, IRadExposure, IHealthEffect, IRestorable
    {
        [Token(Token = "0x6011497")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RadExposure()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011497 token=0x6011497 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C3B")]
    protected class Regeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Serializable]
        [Token(Token = "0x2002C3C")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400F150")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400F151")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<BodyPartState, bool> _003C_003E9__8_0;

            [Token(Token = "0x400F152")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<(float Influence, float Time), bool> _003C_003E9__9_0;

            [Token(Token = "0x400F153")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public static Func<
                (float Influence, float Time),
                (float Influence, float Time),
                (float Influence, float Time)
            > _003C_003E9__9_2;

            [Token(Token = "0x60114A2")]
            [Address(RVA = "0x102E5F0", Offset = "0x102CFF0", VA = "0x18102E5F0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A2 token=0x60114A2 RVA=0x102E5F0");
            }

            [Token(Token = "0x60114A3")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A3 token=0x60114A3 RVA=0x6C2000");
            }

            [Token(Token = "0x60114A4")]
            [Address(RVA = "0x102E690", Offset = "0x102D090", VA = "0x18102E690")]
            internal bool _003CRegularUpdate_003Eb__8_0(BodyPartState s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A4 token=0x60114A4 RVA=0x102E690");
            }

            [Token(Token = "0x60114A5")]
            [Address(RVA = "0x102E6C0", Offset = "0x102D0C0", VA = "0x18102E6C0")]
            internal bool _003CGetBodyPartHealthRegenTime_003Eb__9_0((float Influence, float Time) influence)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A5 token=0x60114A5 RVA=0x102E6C0");
            }

            [Token(Token = "0x60114A6")]
            [Address(RVA = "0x102E750", Offset = "0x102D150", VA = "0x18102E750")]
            internal (float, float) _003CGetBodyPartHealthRegenTime_003Eb__9_2(
                (float Influence, float Time) influence1,
                (float Influence, float Time) influence2
            )
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A6 token=0x60114A6 RVA=0x102E750");
            }
        }

        [Token(Token = "0x2002C3D")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass10_0
        {
            [Token(Token = "0x400F154")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public EBodyPart bodyPart;

            [Token(Token = "0x60114A7")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass10_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A7 token=0x60114A7 RVA=0x6C2000");
            }

            [Token(Token = "0x60114A8")]
            [Address(RVA = "0x102E7F0", Offset = "0x102D1F0", VA = "0x18102E7F0")]
            internal bool _003CGetInfluences_003Eb__0(Effect e)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A8 token=0x60114A8 RVA=0x102E7F0");
            }
        }

        [Token(Token = "0x2002C3E")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass12_0
        {
            [Token(Token = "0x400F155")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public EBodyPart bodyPart;

            [Token(Token = "0x60114A9")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass12_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A9 token=0x60114A9 RVA=0x6C2000");
            }

            [Token(Token = "0x60114AA")]
            [Address(RVA = "0x102E7F0", Offset = "0x102D1F0", VA = "0x18102E7F0")]
            internal bool _003CGetInfluence_003Eb__0(Effect e)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114AA token=0x60114AA RVA=0x102E7F0");
            }
        }

        [Token(Token = "0x2002C3F")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass9_0
        {
            [Token(Token = "0x400F156")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public float shortestTime;

            [Token(Token = "0x60114AB")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass9_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114AB token=0x60114AB RVA=0x6C2000");
            }

            [Token(Token = "0x60114AC")]
            [Address(RVA = "0x102E850", Offset = "0x102D250", VA = "0x18102E850")]
            internal bool _003CGetBodyPartHealthRegenTime_003Eb__1((float Influence, float Time) influence)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114AC token=0x60114AC RVA=0x102E850");
            }
        }

        [Token(Token = "0x400F14C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private float _loopTime;

        [Token(Token = "0x400F14D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        private float _hydrationPerLoop;

        [Token(Token = "0x400F14E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private float _energyPerLoop;

        [Token(Token = "0x400F14F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        private float _curLoopTime;

        [Token(Token = "0x6011498")]
        [Address(RVA = "0x102C750", Offset = "0x102B150", VA = "0x18102C750")]
        public void RecalculateRates()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011498 token=0x6011498 RVA=0x102C750");
        }

        [Token(Token = "0x6011499")]
        [Address(RVA = "0x102C8A0", Offset = "0x102B2A0", VA = "0x18102C8A0")]
        public float GetOverallHealthRegenTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011499 token=0x6011499 RVA=0x102C8A0");
        }

        [Token(Token = "0x601149A")]
        [Address(RVA = "0x102CC00", Offset = "0x102B600", VA = "0x18102CC00")]
        public void ForceUpdate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149A token=0x601149A RVA=0x102CC00");
        }

        [Token(Token = "0x601149B")]
        [Address(RVA = "0x102CC40", Offset = "0x102B640", VA = "0x18102CC40", Slot = "29")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149B token=0x601149B RVA=0x102CC40");
        }

        [Token(Token = "0x601149C")]
        [Address(RVA = "0x102CD50", Offset = "0x102B750", VA = "0x18102CD50", Slot = "30")]
        protected override void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149C token=0x601149C RVA=0x102CD50");
        }

        [Token(Token = "0x601149D")]
        [Address(RVA = "0x102D4A0", Offset = "0x102BEA0", VA = "0x18102D4A0")]
        private float GetBodyPartHealthRegenTime(EBodyPart bodyPart, float healthToHeal)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149D token=0x601149D RVA=0x102D4A0");
        }

        [Token(Token = "0x601149E")]
        [Address(RVA = "0x102DA70", Offset = "0x102C470", VA = "0x18102DA70")]
        private List<(float, float)> GetInfluences(EHealthFactorType healthFactor, EBodyPart bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149E token=0x601149E RVA=0x102DA70");
        }

        [Token(Token = "0x601149F")]
        [Address(RVA = "0x102DF20", Offset = "0x102C920", VA = "0x18102DF20")]
        private float GetBodyPartRegenRatePerLoop(EBodyPart bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601149F token=0x601149F RVA=0x102DF20");
        }

        [Token(Token = "0x60114A0")]
        [Address(RVA = "0x102E0E0", Offset = "0x102CAE0", VA = "0x18102E0E0")]
        private void GetInfluence(EBodyPart bodyPart, out float healthInfluence, out float hydrationInfluence, out float energyInfluence)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A0 token=0x60114A0 RVA=0x102E0E0");
        }

        [Token(Token = "0x60114A1")]
        [Address(RVA = "0x102E580", Offset = "0x102CF80", VA = "0x18102E580")]
        public Regeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114A1 token=0x60114A1 RVA=0x102E580");
        }
    }

    [Token(Token = "0x2002C40")]
    protected class SandingScreen : Effect, ISandingScreen, IHealthEffect
    {
        [Token(Token = "0x60114AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SandingScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114AD token=0x60114AD RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C41")]
    protected class ScavRegeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Token(Token = "0x60114AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ScavRegeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114AE token=0x60114AE RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C42")]
    protected class Stimulator
        : Effect<StimulatorStore>,
            IStimulator,
            IHealthEffect,
            IInitializable,
            IDesirable,
            IStackableFromDifferentTemplates
    {
        [Token(Token = "0x2002C43")]
        private sealed class Buff : IStimulatorBuff, IStimulatorDebuff
        {
            [Token(Token = "0x400F158")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings__BackingField;

            [Token(Token = "0x400F159")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [CompilerGenerated]
            private EBodyPart BodyPart__BackingField;

            [Token(Token = "0x400F15A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
            [CompilerGenerated]
            private float WholeTime__BackingField;

            [Token(Token = "0x17002A66")]
            public bool Active
            {
                [Token(Token = "0x60114B7")]
                [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
                get
                {
                    // Reimplemented token=0x060114B7 nativeRVA=0x6C3680.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return false;
                }
            }

            [Token(Token = "0x17002A67")]
            public float Value
            {
                [Token(Token = "0x60114B8")]
                [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B8 token=0x60114B8 RVA=0x7D5FC0"); }
            }

            [Token(Token = "0x17002A68")]
            public EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings
            {
                [Token(Token = "0x60114B9")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060114B9 nativeRVA=0x747140.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Settings__BackingField;
                }
                [Token(Token = "0x60114BA")]
                [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
                [CompilerGenerated]
                set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114BA token=0x60114BA RVA=0x700780"); }
            }

            [Token(Token = "0x17002A69")]
            public EBodyPart BodyPart
            {
                [Token(Token = "0x60114BB")]
                [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "7")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060114BB nativeRVA=0x78F5F0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.BodyPart__BackingField;
                }
                [Token(Token = "0x60114BC")]
                [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060114BC nativeRVA=0x7D6760.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.BodyPart__BackingField = value;
                }
            }

            [Token(Token = "0x17002A6A")]
            public float WholeTime
            {
                [Token(Token = "0x60114BD")]
                [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "10")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060114BD nativeRVA=0x8ADD10.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.WholeTime__BackingField;
                }
                [Token(Token = "0x60114BE")]
                [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "11")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060114BE nativeRVA=0xE16D00.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.WholeTime__BackingField = value;
                }
            }

            [Token(Token = "0x17002A6B")]
            public Type BuffType
            {
                [Token(Token = "0x60114C0")]
                [Address(RVA = "0x102EF50", Offset = "0x102D950", VA = "0x18102EF50", Slot = "8")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C0 token=0x60114C0 RVA=0x102EF50"); }
            }

            [Token(Token = "0x17002A6C")]
            public string BuffName
            {
                [Token(Token = "0x60114C1")]
                [Address(RVA = "0x102EF60", Offset = "0x102D960", VA = "0x18102EF60", Slot = "9")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C1 token=0x60114C1 RVA=0x102EF60"); }
            }

            [Token(Token = "0x60114BF")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
            public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114BF token=0x60114BF RVA=0x6C2000");
            }

            [Token(Token = "0x60114C2")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Buff()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C2 token=0x60114C2 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400F157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private IStimulatorBuff[] ActiveBuffs__BackingField;

        [Token(Token = "0x17002A63")]
        public IStimulatorBuff[] ActiveBuffs
        {
            [Token(Token = "0x60114AF")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "34")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114AF nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ActiveBuffs__BackingField;
            }
            [Token(Token = "0x60114B0")]
            [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B0 token=0x60114B0 RVA=0x722840"); }
        }

        [Token(Token = "0x17002A64")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60114B1")]
            [Address(RVA = "0x1013F00", Offset = "0x1012900", VA = "0x181013F00", Slot = "23")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B1 token=0x60114B1 RVA=0x1013F00"); }
        }

        [Token(Token = "0x17002A65")]
        public string ItemTemplateId
        {
            [Token(Token = "0x60114B4")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "35")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B4 token=0x60114B4 RVA=0x722750"); }
        }

        [Token(Token = "0x60114B2")]
        [Address(RVA = "0x102E900", Offset = "0x102D300", VA = "0x18102E900", Slot = "28")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B2 token=0x60114B2 RVA=0x102E900");
        }

        [Token(Token = "0x60114B3")]
        [Address(RVA = "0x102EC80", Offset = "0x102D680", VA = "0x18102EC80", Slot = "32")]
        public override void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B3 token=0x60114B3 RVA=0x102EC80");
        }

        [Token(Token = "0x60114B5")]
        [Address(RVA = "0x102EDC0", Offset = "0x102D7C0", VA = "0x18102EDC0", Slot = "36")]
        public void UpdateWithSameOne(float strength = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B5 token=0x60114B5 RVA=0x102EDC0");
        }

        [Token(Token = "0x60114B6")]
        [Address(RVA = "0x102EF20", Offset = "0x102D920", VA = "0x18102EF20")]
        public Stimulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114B6 token=0x60114B6 RVA=0x102EF20");
        }
    }

    [Token(Token = "0x2002C44")]
    protected class Stun : Effect, IStun, IHealthEffect
    {
        [Token(Token = "0x60114C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Stun()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C3 token=0x60114C3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C45")]
    protected class TearGasWeak : Effect, ITearGasWeak, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x60114C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
        public void TryApplyBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C4 token=0x60114C4 RVA=0x6C2000");
        }

        [Token(Token = "0x60114C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasWeak()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C5 token=0x60114C5 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C46")]
    protected class TearGasStrong : Effect, ITearGasStrong, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x60114C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
        public void TryApplyBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C6 token=0x60114C6 RVA=0x6C2000");
        }

        [Token(Token = "0x60114C7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "34")]
        public bool TryTriggerCough()
        {
            // Reimplemented token=0x060114C7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }

        [Token(Token = "0x60114C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasStrong()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C8 token=0x60114C8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C47")]
    protected class Tremor : Effect, ITremor, IHealthEffect, IStackable
    {
        [Token(Token = "0x60114C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Tremor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114C9 token=0x60114C9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C48")]
    protected class TunnelVision : Effect, ITunnelVision, IHealthEffect
    {
        [Token(Token = "0x60114CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TunnelVision()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114CA token=0x60114CA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C49")]
    protected class Wound : Effect, IWound, IHealthEffect
    {
        [Token(Token = "0x60114CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Wound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114CB token=0x60114CB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C4A")]
    protected class ZombieInfection : Effect, IZombieInfection, IHealthEffect
    {
        [Token(Token = "0x60114CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ZombieInfection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114CC token=0x60114CC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C4B")]
    public abstract class Effect<TStore> : Effect
        where TStore : struct
    {
        [Token(Token = "0x400F15B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        protected TStore _store;

        [Token(Token = "0x60114CD")]
        public static TEffect Create<TEffect>(
            OfflineHealthController health,
            EBodyPart bodyPart,
            Profile.HealthInfo.EffectInfo restoreInfo,
            int? updateTime,
            TStore store
        )
            where TEffect : Effect<TStore>, new()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114CD token=0x60114CD RVA=unavailable");
        }

        [Token(Token = "0x60114CE")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114CE token=0x60114CE RVA=unavailable");
        }
    }

    [Token(Token = "0x2002C4C")]
    public abstract class Effect : IHealthEffect
    {
        [Token(Token = "0x400F15C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Type Type__BackingField;

        [Token(Token = "0x400F15D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private EBodyPart BodyPart__BackingField;

        [Token(Token = "0x400F15E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        [CompilerGenerated]
        private EEffectState State__BackingField;

        [Token(Token = "0x400F15F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private float WholeTime__BackingField;

        [Token(Token = "0x400F160")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private float Strength__BackingField;

        [Token(Token = "0x400F161")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private bool WasPaused__BackingField;

        [Token(Token = "0x400F162")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private float _workTime;

        [Token(Token = "0x400F163")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private int UpdateTime__BackingField;

        [Token(Token = "0x400F164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private OfflineHealthController _health__BackingField;

        [Token(Token = "0x400F165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _healthRate;

        [Token(Token = "0x400F166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _energyRate;

        [Token(Token = "0x400F167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _hydrationRate;

        [Token(Token = "0x400F168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private float _temperatureRate;

        [Token(Token = "0x17002A6D")]
        public Type Type
        {
            [Token(Token = "0x60114CF")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114CF nativeRVA=0x747140.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Type__BackingField;
            }
            [Token(Token = "0x60114D0")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114D0 token=0x60114D0 RVA=0x700780"); }
        }

        [Token(Token = "0x17002A6E")]
        public EBodyPart BodyPart
        {
            [Token(Token = "0x60114D1")]
            [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114D1 nativeRVA=0x78F5F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BodyPart__BackingField;
            }
            [Token(Token = "0x60114D2")]
            [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114D2 nativeRVA=0x7D6760.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BodyPart__BackingField = value;
            }
        }

        [Token(Token = "0x17002A6F")]
        public EEffectState State
        {
            [Token(Token = "0x60114D3")]
            [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114D3 nativeRVA=0x7DDD20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.State__BackingField;
            }
            [Token(Token = "0x60114D4")]
            [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114D4 nativeRVA=0x7DDD30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.State__BackingField = value;
            }
        }

        [Token(Token = "0x17002A70")]
        public float CurStateTimeLeft
        {
            [Token(Token = "0x60114D5")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "7")]
            get
            {
                // Reimplemented token=0x060114D5 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._workTime;
            }
        }

        [Token(Token = "0x17002A71")]
        public float WorkStateTime
        {
            [Token(Token = "0x60114D6")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "8")]
            get
            {
                // Reimplemented token=0x060114D6 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._workTime;
            }
        }

        [Token(Token = "0x17002A72")]
        public float WholeTime
        {
            [Token(Token = "0x60114D7")]
            [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "9")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114D7 nativeRVA=0x7D5CA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WholeTime__BackingField;
            }
            [Token(Token = "0x60114D8")]
            [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114D8 nativeRVA=0x7D5CB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WholeTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A73")]
        public float CurrentStrength
        {
            [Token(Token = "0x60114D9")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114D9 token=0x60114D9 RVA=0x6C37D0"); }
        }

        [Token(Token = "0x17002A74")]
        public float Strength
        {
            [Token(Token = "0x60114DA")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "11")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114DA nativeRVA=0x8CD1E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Strength__BackingField;
            }
            [Token(Token = "0x60114DB")]
            [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114DB nativeRVA=0x8CD380.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Strength__BackingField = value;
            }
        }

        [Token(Token = "0x17002A75")]
        public float TimeLeft
        {
            [Token(Token = "0x60114DC")]
            [Address(RVA = "0x102EF70", Offset = "0x102D970", VA = "0x18102EF70", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114DC token=0x60114DC RVA=0x102EF70"); }
        }

        [Token(Token = "0x17002A76")]
        public virtual bool Critical
        {
            [Token(Token = "0x60114DD")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "22")]
            get
            {
                // Reimplemented token=0x060114DD nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17002A77")]
        public bool WasPaused
        {
            [Token(Token = "0x60114DE")]
            [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "21")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114DE nativeRVA=0x90B210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WasPaused__BackingField;
            }
            [Token(Token = "0x60114DF")]
            [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114DF nativeRVA=0x90B200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WasPaused__BackingField = value;
            }
        }

        [Token(Token = "0x17002A78")]
        public virtual EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60114E0")]
            [Address(RVA = "0x102EFA0", Offset = "0x102D9A0", VA = "0x18102EFA0", Slot = "23")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E0 token=0x60114E0 RVA=0x102EFA0"); }
        }

        [Token(Token = "0x17002A79")]
        public virtual float OverallDuration
        {
            [Token(Token = "0x60114E1")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "24")]
            get
            {
                // Reimplemented token=0x060114E1 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._workTime;
            }
        }

        [Token(Token = "0x17002A7A")]
        protected int UpdateTime
        {
            [Token(Token = "0x60114E2")]
            [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114E2 nativeRVA=0x7C63F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.UpdateTime__BackingField;
            }
            [Token(Token = "0x60114E3")]
            [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060114E3 nativeRVA=0x7C6400.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.UpdateTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A7B")]
        protected OfflineHealthController _health
        {
            [Token(Token = "0x60114E4")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060114E4 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._health__BackingField;
            }
            [Token(Token = "0x60114E5")]
            [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E5 token=0x60114E5 RVA=0x72C160"); }
        }

        [Token(Token = "0x17002A7C")]
        public virtual bool Existing
        {
            [Token(Token = "0x60114E6")]
            [Address(RVA = "0x102F000", Offset = "0x102DA00", VA = "0x18102F000", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E6 token=0x60114E6 RVA=0x102F000"); }
        }

        [Token(Token = "0x17002A7D")]
        public virtual bool Active
        {
            [Token(Token = "0x60114E7")]
            [Address(RVA = "0x102F020", Offset = "0x102DA20", VA = "0x18102F020", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E7 token=0x60114E7 RVA=0x102F020"); }
        }

        [Token(Token = "0x17002A7E")]
        public virtual bool Residual
        {
            [Token(Token = "0x60114E8")]
            [Address(RVA = "0x102F030", Offset = "0x102DA30", VA = "0x18102F030", Slot = "27")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E8 token=0x60114E8 RVA=0x102F030"); }
        }

        [Token(Token = "0x60114E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
        protected virtual void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114E9 token=0x60114E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60114EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
        protected virtual void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114EA token=0x60114EA RVA=0x6C2000");
        }

        [Token(Token = "0x60114EB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
        protected virtual void RegularUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114EB token=0x60114EB RVA=0x6C2000");
        }

        [Token(Token = "0x60114EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
        protected virtual void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114EC token=0x60114EC RVA=0x6C2000");
        }

        [Token(Token = "0x60114ED")]
        public static TEffect Create<TEffect>(
            OfflineHealthController health,
            EBodyPart bodyPart,
            Profile.HealthInfo.EffectInfo restoreInfo,
            int? updateTime
        )
            where TEffect : Effect, new()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114ED token=0x60114ED RVA=unavailable");
        }

        [Token(Token = "0x60114EE")]
        [Address(RVA = "0x102F040", Offset = "0x102DA40", VA = "0x18102F040")]
        public static Effect Create(
            OfflineHealthController health,
            string effectType,
            EBodyPart bodyPart,
            Profile.HealthInfo.EffectInfo restoreInfo,
            int? updateTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114EE token=0x60114EE RVA=0x102F040");
        }

        [Token(Token = "0x60114EF")]
        [Address(RVA = "0x102F150", Offset = "0x102DB50", VA = "0x18102F150")]
        protected static void InitEffect(
            Effect effect,
            OfflineHealthController health,
            EBodyPart bodyPart,
            Profile.HealthInfo.EffectInfo restoreInfo,
            int? updateTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114EF token=0x60114EF RVA=0x102F150");
        }

        [Token(Token = "0x60114F0")]
        [Address(RVA = "0x102F450", Offset = "0x102DE50", VA = "0x18102F450")]
        public void ManualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F0 token=0x60114F0 RVA=0x102F450");
        }

        [Token(Token = "0x60114F1")]
        [Address(RVA = "0x102F500", Offset = "0x102DF00", VA = "0x18102F500", Slot = "20")]
        public void Propagate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F1 token=0x60114F1 RVA=0x102F500");
        }

        [Token(Token = "0x60114F2")]
        [Address(RVA = "0x102F540", Offset = "0x102DF40", VA = "0x18102F540", Slot = "32")]
        public virtual void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F2 token=0x60114F2 RVA=0x102F540");
        }

        [Token(Token = "0x60114F3")]
        [Address(RVA = "0x102F550", Offset = "0x102DF50", VA = "0x18102F550")]
        public void Remove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F3 token=0x60114F3 RVA=0x102F550");
        }

        [Token(Token = "0x60114F4")]
        [Address(RVA = "0x102F620", Offset = "0x102E020", VA = "0x18102F620")]
        protected void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F4 token=0x60114F4 RVA=0x102F620");
        }

        [Token(Token = "0x60114F5")]
        [Address(RVA = "0x102F910", Offset = "0x102E310", VA = "0x18102F910", Slot = "33")]
        public virtual Profile.HealthInfo.EffectInfo Store()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F5 token=0x60114F5 RVA=0x102F910");
        }

        [Token(Token = "0x60114F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F6 token=0x60114F6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C4D")]
    private sealed class ImmunityController
    {
        [Token(Token = "0x400F169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly OfflineHealthController _hc;

        [Token(Token = "0x400F16A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private HashSet<string> _immunitySettings;

        [Token(Token = "0x60114F7")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public ImmunityController(OfflineHealthController hc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F7 token=0x60114F7 RVA=0x700780");
        }

        [Token(Token = "0x60114F8")]
        [Address(RVA = "0x102F950", Offset = "0x102E350", VA = "0x18102F950")]
        private void EnsureImmunitySettingsLoaded()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F8 token=0x60114F8 RVA=0x102F950");
        }

        [Token(Token = "0x60114F9")]
        [Address(RVA = "0x102FB50", Offset = "0x102E550", VA = "0x18102FB50")]
        private bool IsImmune(Type effectType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114F9 token=0x60114F9 RVA=0x102FB50");
        }

        [Token(Token = "0x60114FA")]
        [Address(RVA = "0x102FC70", Offset = "0x102E670", VA = "0x18102FC70")]
        private bool IsImmune(string effectName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FA token=0x60114FA RVA=0x102FC70");
        }

        [Token(Token = "0x60114FB")]
        [Address(RVA = "0x102FCF0", Offset = "0x102E6F0", VA = "0x18102FCF0")]
        public string TryMapToSuppressedByName(string effectName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FB token=0x60114FB RVA=0x102FCF0");
        }

        [Token(Token = "0x60114FC")]
        [Address(RVA = "0x102FF40", Offset = "0x102E940", VA = "0x18102FF40")]
        public void TryApplyImmunityPolicy(Effect effectInstance)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FC token=0x60114FC RVA=0x102FF40");
        }
    }

    [Serializable]
    [Token(Token = "0x2002C4E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F16B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F16C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<EBodyPart, float> _003C_003E9__44_0;

        [Token(Token = "0x400F16D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EBodyPart, float>, EBodyPart> _003C_003E9__130_0;

        [Token(Token = "0x400F16E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<EBodyPart, float>, float> _003C_003E9__130_1;

        [Token(Token = "0x60114FD")]
        [Address(RVA = "0x1030080", Offset = "0x102EA80", VA = "0x181030080")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FD token=0x60114FD RVA=0x1030080");
        }

        [Token(Token = "0x60114FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FE token=0x60114FE RVA=0x6C2000");
        }

        [Token(Token = "0x60114FF")]
        [Address(RVA = "0x1030120", Offset = "0x102EB20", VA = "0x181030120")]
        internal float _003CCalculateRegenBaseRatesPerSecond_003Eb__44_0(EBodyPart bodyPart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060114FF token=0x60114FF RVA=0x1030120");
        }

        [Token(Token = "0x6011500")]
        [Address(RVA = "0x10301D0", Offset = "0x102EBD0", VA = "0x1810301D0")]
        internal EBodyPart _003CApplyTreatment_003Eb__130_0(KeyValuePair<EBodyPart, float> kp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011500 token=0x6011500 RVA=0x10301D0");
        }

        [Token(Token = "0x6011501")]
        [Address(RVA = "0x1030210", Offset = "0x102EC10", VA = "0x181030210")]
        internal float _003CApplyTreatment_003Eb__130_1(KeyValuePair<EBodyPart, float> kp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011501 token=0x6011501 RVA=0x1030210");
        }
    }

    [Token(Token = "0x400F131")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private ImmunityController _immunity;

    [Token(Token = "0x400F132")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStartedEvent;

    [Token(Token = "0x400F133")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectUpdatedEvent;

    [Token(Token = "0x400F134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectResidualEvent;

    [Token(Token = "0x400F135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectRemovedEvent;

    [Token(Token = "0x400F136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectAddedEvent;

    [Token(Token = "0x400F137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStatusUpdateEvent;

    [Token(Token = "0x400F138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_HealthChangedEvent;

    [Token(Token = "0x400F139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_EnergyChangedEvent;

    [Token(Token = "0x400F13A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_HydrationChangedEvent;

    [Token(Token = "0x400F13B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private new Action<float> m_TemperatureChangedEvent;

    [Token(Token = "0x400F13C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private new Action<float> m_PoisonChangedEvent;

    [Token(Token = "0x400F13D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_HealerDoneEvent;

    [Token(Token = "0x400F13E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_ApplyDamageEvent;

    [Token(Token = "0x400F13F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private new Action<EBodyPart, EDamageType> m_BodyPartDestroyedEvent;

    [Token(Token = "0x400F140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private new Action<EBodyPart, ValueStruct> m_BodyPartRestoredEvent;

    [Token(Token = "0x400F141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private new Action<EDamageType> m_DiedEvent;

    [Token(Token = "0x400F142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private new Action<Vector3, float, float> m_BurnEyesEvent;

    [Token(Token = "0x400F143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Regeneration _regeneration;

    [Token(Token = "0x400F144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly List<Type> TreatableEffectTypes;

    [Token(Token = "0x17002A49")]
    protected static EffectsSettings EffectsSettings
    {
        [Token(Token = "0x601140D")]
        [Address(RVA = "0x1025540", Offset = "0x1023F40", VA = "0x181025540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140D token=0x601140D RVA=0x1025540"); }
    }

    [Token(Token = "0x14000376")]
    public sealed override event Action<IHealthEffect> EffectStartedEvent
    {
        [Token(Token = "0x601140E")]
        [Address(RVA = "0x10255C0", Offset = "0x1023FC0", VA = "0x1810255C0", Slot = "83")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140E token=0x601140E RVA=0x10255C0"); }
        [Token(Token = "0x601140F")]
        [Address(RVA = "0x10256E0", Offset = "0x10240E0", VA = "0x1810256E0", Slot = "84")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140F token=0x601140F RVA=0x10256E0"); }
    }

    [Token(Token = "0x14000377")]
    public sealed override event Action<IHealthEffect> EffectUpdatedEvent
    {
        [Token(Token = "0x6011410")]
        [Address(RVA = "0x1025800", Offset = "0x1024200", VA = "0x181025800", Slot = "85")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011410 token=0x6011410 RVA=0x1025800"); }
        [Token(Token = "0x6011411")]
        [Address(RVA = "0x1025920", Offset = "0x1024320", VA = "0x181025920", Slot = "86")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011411 token=0x6011411 RVA=0x1025920"); }
    }

    [Token(Token = "0x14000378")]
    public sealed override event Action<IHealthEffect> EffectResidualEvent
    {
        [Token(Token = "0x6011412")]
        [Address(RVA = "0x1025A40", Offset = "0x1024440", VA = "0x181025A40", Slot = "87")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011412 token=0x6011412 RVA=0x1025A40"); }
        [Token(Token = "0x6011413")]
        [Address(RVA = "0x1025B60", Offset = "0x1024560", VA = "0x181025B60", Slot = "88")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011413 token=0x6011413 RVA=0x1025B60"); }
    }

    [Token(Token = "0x14000379")]
    public sealed override event Action<IHealthEffect> EffectRemovedEvent
    {
        [Token(Token = "0x6011414")]
        [Address(RVA = "0x1025C80", Offset = "0x1024680", VA = "0x181025C80", Slot = "89")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011414 token=0x6011414 RVA=0x1025C80"); }
        [Token(Token = "0x6011415")]
        [Address(RVA = "0x1025DA0", Offset = "0x10247A0", VA = "0x181025DA0", Slot = "90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011415 token=0x6011415 RVA=0x1025DA0"); }
    }

    [Token(Token = "0x1400037A")]
    public sealed override event Action<IHealthEffect> EffectAddedEvent
    {
        [Token(Token = "0x6011416")]
        [Address(RVA = "0x1025EC0", Offset = "0x10248C0", VA = "0x181025EC0", Slot = "91")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011416 token=0x6011416 RVA=0x1025EC0"); }
        [Token(Token = "0x6011417")]
        [Address(RVA = "0x1025FE0", Offset = "0x10249E0", VA = "0x181025FE0", Slot = "92")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011417 token=0x6011417 RVA=0x1025FE0"); }
    }

    [Token(Token = "0x1400037B")]
    public sealed override event Action<IHealthEffect> EffectStatusUpdateEvent
    {
        [Token(Token = "0x6011418")]
        [Address(RVA = "0x1026100", Offset = "0x1024B00", VA = "0x181026100", Slot = "93")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011418 token=0x6011418 RVA=0x1026100"); }
        [Token(Token = "0x6011419")]
        [Address(RVA = "0x1026220", Offset = "0x1024C20", VA = "0x181026220", Slot = "94")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011419 token=0x6011419 RVA=0x1026220"); }
    }

    [Token(Token = "0x1400037C")]
    public sealed override event Action<EBodyPart, float, DamageInfo> HealthChangedEvent
    {
        [Token(Token = "0x601141A")]
        [Address(RVA = "0x1026340", Offset = "0x1024D40", VA = "0x181026340", Slot = "97")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141A token=0x601141A RVA=0x1026340"); }
        [Token(Token = "0x601141B")]
        [Address(RVA = "0x1026460", Offset = "0x1024E60", VA = "0x181026460", Slot = "98")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141B token=0x601141B RVA=0x1026460"); }
    }

    [Token(Token = "0x1400037D")]
    public sealed override event Action<float, IHealthEffect> EnergyChangedEvent
    {
        [Token(Token = "0x601141C")]
        [Address(RVA = "0x1026580", Offset = "0x1024F80", VA = "0x181026580", Slot = "99")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141C token=0x601141C RVA=0x1026580"); }
        [Token(Token = "0x601141D")]
        [Address(RVA = "0x10266A0", Offset = "0x10250A0", VA = "0x1810266A0", Slot = "100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141D token=0x601141D RVA=0x10266A0"); }
    }

    [Token(Token = "0x1400037E")]
    public sealed override event Action<float, IHealthEffect> HydrationChangedEvent
    {
        [Token(Token = "0x601141E")]
        [Address(RVA = "0x10267C0", Offset = "0x10251C0", VA = "0x1810267C0", Slot = "101")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141E token=0x601141E RVA=0x10267C0"); }
        [Token(Token = "0x601141F")]
        [Address(RVA = "0x10268E0", Offset = "0x10252E0", VA = "0x1810268E0", Slot = "102")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601141F token=0x601141F RVA=0x10268E0"); }
    }

    [Token(Token = "0x1400037F")]
    public sealed override event Action<float> TemperatureChangedEvent
    {
        [Token(Token = "0x6011420")]
        [Address(RVA = "0x1026A00", Offset = "0x1025400", VA = "0x181026A00", Slot = "103")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011420 token=0x6011420 RVA=0x1026A00"); }
        [Token(Token = "0x6011421")]
        [Address(RVA = "0x1026B20", Offset = "0x1025520", VA = "0x181026B20", Slot = "104")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011421 token=0x6011421 RVA=0x1026B20"); }
    }

    [Token(Token = "0x14000380")]
    public sealed override event Action<float> PoisonChangedEvent
    {
        [Token(Token = "0x6011422")]
        [Address(RVA = "0x1026C40", Offset = "0x1025640", VA = "0x181026C40", Slot = "105")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011422 token=0x6011422 RVA=0x1026C40"); }
        [Token(Token = "0x6011423")]
        [Address(RVA = "0x1026D60", Offset = "0x1025760", VA = "0x181026D60", Slot = "106")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011423 token=0x6011423 RVA=0x1026D60"); }
    }

    [Token(Token = "0x14000381")]
    public sealed override event Action<IHealthEffect> HealerDoneEvent
    {
        [Token(Token = "0x6011424")]
        [Address(RVA = "0x1026E80", Offset = "0x1025880", VA = "0x181026E80", Slot = "111")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011424 token=0x6011424 RVA=0x1026E80"); }
        [Token(Token = "0x6011425")]
        [Address(RVA = "0x1026FA0", Offset = "0x10259A0", VA = "0x181026FA0", Slot = "112")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011425 token=0x6011425 RVA=0x1026FA0"); }
    }

    [Token(Token = "0x14000382")]
    public sealed override event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent
    {
        [Token(Token = "0x6011426")]
        [Address(RVA = "0x10270C0", Offset = "0x1025AC0", VA = "0x1810270C0", Slot = "95")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011426 token=0x6011426 RVA=0x10270C0"); }
        [Token(Token = "0x6011427")]
        [Address(RVA = "0x10271E0", Offset = "0x1025BE0", VA = "0x1810271E0", Slot = "96")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011427 token=0x6011427 RVA=0x10271E0"); }
    }

    [Token(Token = "0x14000383")]
    public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
    {
        [Token(Token = "0x6011428")]
        [Address(RVA = "0x1027300", Offset = "0x1025D00", VA = "0x181027300", Slot = "107")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011428 token=0x6011428 RVA=0x1027300"); }
        [Token(Token = "0x6011429")]
        [Address(RVA = "0x1027420", Offset = "0x1025E20", VA = "0x181027420", Slot = "108")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011429 token=0x6011429 RVA=0x1027420"); }
    }

    [Token(Token = "0x14000384")]
    public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
    {
        [Token(Token = "0x601142A")]
        [Address(RVA = "0x1027540", Offset = "0x1025F40", VA = "0x181027540", Slot = "109")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142A token=0x601142A RVA=0x1027540"); }
        [Token(Token = "0x601142B")]
        [Address(RVA = "0x1027660", Offset = "0x1026060", VA = "0x181027660", Slot = "110")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142B token=0x601142B RVA=0x1027660"); }
    }

    [Token(Token = "0x14000385")]
    public sealed override event Action<EDamageType> DiedEvent
    {
        [Token(Token = "0x601142C")]
        [Address(RVA = "0x1027780", Offset = "0x1026180", VA = "0x181027780", Slot = "113")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142C token=0x601142C RVA=0x1027780"); }
        [Token(Token = "0x601142D")]
        [Address(RVA = "0x10278A0", Offset = "0x10262A0", VA = "0x1810278A0", Slot = "114")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142D token=0x601142D RVA=0x10278A0"); }
    }

    [Token(Token = "0x14000386")]
    public sealed override event Action<Vector3, float, float> BurnEyesEvent
    {
        [Token(Token = "0x601142E")]
        [Address(RVA = "0x10279C0", Offset = "0x10263C0", VA = "0x1810279C0", Slot = "115")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142E token=0x601142E RVA=0x10279C0"); }
        [Token(Token = "0x601142F")]
        [Address(RVA = "0x1027AE0", Offset = "0x10264E0", VA = "0x181027AE0", Slot = "116")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601142F token=0x601142F RVA=0x1027AE0"); }
    }

    [Token(Token = "0x601140A")]
    [Address(RVA = "0x1025140", Offset = "0x1023B40", VA = "0x181025140")]
    public static void CalculateRegenBaseRatesPerSecond(out float health, out float energy, out float hydration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140A token=0x601140A RVA=0x1025140");
    }

    [Token(Token = "0x601140B")]
    [Address(RVA = "0x10253A0", Offset = "0x1023DA0", VA = "0x1810253A0")]
    public static void CalculateRegenRatesPerSecond(out float health, out float energy, out float hydration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140B token=0x601140B RVA=0x10253A0");
    }

    [Token(Token = "0x601140C")]
    [Address(RVA = "0x1025470", Offset = "0x1023E70", VA = "0x181025470")]
    private static float CalculateBonus(EBonusType bonusType, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601140C token=0x601140C RVA=0x1025470");
    }

    [Token(Token = "0x6011430")]
    [Address(RVA = "0x1027C00", Offset = "0x1026600", VA = "0x181027C00")]
    public OfflineHealthController(
        Profile.HealthInfo profileHealth,
        InventoryController inventory,
        SkillManager skills,
        bool regeneration = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011430 token=0x6011430 RVA=0x1027C00");
    }

    [Token(Token = "0x6011431")]
    [Address(RVA = "0x1028930", Offset = "0x1027330", VA = "0x181028930")]
    public void RecalculateRegeneration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011431 token=0x6011431 RVA=0x1028930");
    }

    [Token(Token = "0x6011432")]
    [Address(RVA = "0x1028960", Offset = "0x1027360", VA = "0x181028960")]
    public void ApplyRegenerationImmediately()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011432 token=0x6011432 RVA=0x1028960");
    }

    [Token(Token = "0x6011433")]
    [Address(RVA = "0x10289C0", Offset = "0x10273C0", VA = "0x1810289C0")]
    public float GetOverallHealthRegenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011433 token=0x6011433 RVA=0x10289C0");
    }

    [Token(Token = "0x6011434")]
    [Address(RVA = "0x10289F0", Offset = "0x10273F0", VA = "0x1810289F0")]
    public void ChangeHealth(EBodyPart bodyPart, float value, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011434 token=0x6011434 RVA=0x10289F0");
    }

    [Token(Token = "0x6011435")]
    [Address(RVA = "0x1028C00", Offset = "0x1027600", VA = "0x181028C00")]
    public void ChangeEnergy(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011435 token=0x6011435 RVA=0x1028C00");
    }

    [Token(Token = "0x6011436")]
    [Address(RVA = "0x1028D20", Offset = "0x1027720", VA = "0x181028D20")]
    public void ChangeHydration(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011436 token=0x6011436 RVA=0x1028D20");
    }

    [Token(Token = "0x6011437")]
    [Address(RVA = "0x1028E40", Offset = "0x1027840", VA = "0x181028E40")]
    public void DoFracture(EBodyPart bodyPart, float duration = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011437 token=0x6011437 RVA=0x1028E40");
    }

    [Token(Token = "0x6011438")]
    [Address(RVA = "0x1028F10", Offset = "0x1027910", VA = "0x181028F10")]
    private void ChangeTemperature(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011438 token=0x6011438 RVA=0x1028F10");
    }

    [Token(Token = "0x6011439")]
    [Address(RVA = "0x1029050", Offset = "0x1027A50", VA = "0x181029050")]
    private void ChangePoison(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011439 token=0x6011439 RVA=0x1029050");
    }

    [Token(Token = "0x601143A")]
    [Address(RVA = "0x1029190", Offset = "0x1027B90", VA = "0x181029190", Slot = "135")]
    public override bool CanApplyItem(Item item, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143A token=0x601143A RVA=0x1029190");
    }

    [Token(Token = "0x601143B")]
    [Address(RVA = "0x10292B0", Offset = "0x1027CB0", VA = "0x1810292B0", Slot = "136")]
    protected override bool TryGetBodyPartToApply(Item item, EBodyPart bodyPart, out EBodyPart? damagedBodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143B token=0x601143B RVA=0x10292B0");
    }

    [Token(Token = "0x601143C")]
    [Address(RVA = "0x10293C0", Offset = "0x1027DC0", VA = "0x1810293C0", Slot = "128")]
    public override bool ApplyItem(Item item, OneAndList<EBodyPart> bodyParts, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143C token=0x601143C RVA=0x10293C0");
    }

    [Token(Token = "0x601143D")]
    [Address(RVA = "0x1029840", Offset = "0x1028240", VA = "0x181029840", Slot = "129")]
    public override bool ApplyItem(Item item, EBodyPart bodyPart, [Optional] float? amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143D token=0x601143D RVA=0x1029840");
    }

    [Token(Token = "0x601143E")]
    [Address(RVA = "0x1029950", Offset = "0x1028350", VA = "0x181029950")]
    public void ApplyTreatment(IHealthObserver healthObserver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143E token=0x601143E RVA=0x1029950");
    }

    [Token(Token = "0x601143F")]
    [Address(RVA = "0x102A380", Offset = "0x1028D80", VA = "0x18102A380", Slot = "130")]
    public override void CancelApplyingItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601143F token=0x601143F RVA=0x102A380");
    }

    [Token(Token = "0x6011440")]
    [Address(RVA = "0x102A3C0", Offset = "0x1028DC0", VA = "0x18102A3C0", Slot = "131")]
    protected override void ManualEffectUpdate(Effect effect, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011440 token=0x6011440 RVA=0x102A3C0");
    }

    [Token(Token = "0x6011441")]
    [Address(RVA = "0x102A3F0", Offset = "0x1028DF0", VA = "0x18102A3F0", Slot = "133")]
    public override Profile.HealthInfo Store([Optional] Profile.HealthInfo health)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011441 token=0x6011441 RVA=0x102A3F0");
    }

    [Token(Token = "0x6011442")]
    [Address(RVA = "0x102A7A0", Offset = "0x10291A0", VA = "0x18102A7A0")]
    public void CreateMusclePainEffect(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011442 token=0x6011442 RVA=0x102A7A0");
    }

    [Token(Token = "0x6011443")]
    private void CreateMusclePain<T>(float duration)
        where T : MusclePain, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011443 token=0x6011443 RVA=unavailable");
    }

    [Token(Token = "0x6011444")]
    [Address(RVA = "0x102A8E0", Offset = "0x10292E0", VA = "0x18102A8E0")]
    public bool HasMildMusclePainEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011444 token=0x6011444 RVA=0x102A8E0");
    }

    [Token(Token = "0x6011445")]
    [Address(RVA = "0x102A960", Offset = "0x1029360", VA = "0x18102A960")]
    public bool HasSevereMusclePainEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011445 token=0x6011445 RVA=0x102A960");
    }

    [Token(Token = "0x6011446")]
    [Address(RVA = "0x102A9E0", Offset = "0x10293E0", VA = "0x18102A9E0")]
    public EffectsSettings.MusclePainSettings GetMildMusclePainSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011446 token=0x6011446 RVA=0x102A9E0");
    }

    [Token(Token = "0x6011447")]
    [Address(RVA = "0x102AA40", Offset = "0x1029440", VA = "0x18102AA40")]
    public EffectsSettings.MusclePainSettings GetSevereMusclePainSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011447 token=0x6011447 RVA=0x102AA40");
    }

    [Token(Token = "0x6011448")]
    [Address(RVA = "0x102AAA0", Offset = "0x10294A0", VA = "0x18102AAA0")]
    static OfflineHealthController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011448 token=0x6011448 RVA=0x102AAA0");
    }
}
