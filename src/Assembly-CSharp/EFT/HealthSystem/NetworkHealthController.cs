// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HealthSystem;

[Token(Token = "0x2002BD6")]
public abstract class NetworkHealthController : BaseHealthController<NetworkHealthController.Effect>
{
    [Token(Token = "0x2002BD7")]
    protected class Berserk : Effect, IBerserk, IHealthEffect, IDesirable
    {
        [Token(Token = "0x6011344")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Berserk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011344 token=0x6011344 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BD8")]
    protected class HeavyBleeding
        : Bleeding,
            IHeavyBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x6011345")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HeavyBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011345 token=0x6011345 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BD9")]
    protected class LightBleeding
        : Bleeding,
            ILightBleeding,
            IBleeding,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x6011346")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightBleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011346 token=0x6011346 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BDA")]
    protected abstract class Bleeding : Effect
    {
        [Token(Token = "0x17002A0D")]
        public int HealExperience
        {
            [Token(Token = "0x6011347")]
            [Address(RVA = "0x101FEA0", Offset = "0x101E8A0", VA = "0x18101FEA0", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011347 token=0x6011347 RVA=0x101FEA0"); }
        }

        [Token(Token = "0x17002A0E")]
        public float RemovePrice
        {
            [Token(Token = "0x6011348")]
            [Address(RVA = "0x101FEE0", Offset = "0x101E8E0", VA = "0x18101FEE0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011348 token=0x6011348 RVA=0x101FEE0"); }
        }

        [Token(Token = "0x6011349")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Bleeding()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011349 token=0x6011349 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BDB")]
    protected class BodyTemperature : Effect, IBodyTemperature, IHealthEffect, IDesirable
    {
        [Token(Token = "0x601134A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BodyTemperature()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134A token=0x601134A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BDC")]
    protected class ChronicStaminaFatigue : Effect, IChronicStaminaFatigue, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F10B")]
        [FieldOffset(Offset = "0x60")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x400F10C")]
        [FieldOffset(Offset = "0x68")]
        private List<SimpleBuffDescription> _buffs;

        [Token(Token = "0x17002A0F")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x601134B")]
            [Address(RVA = "0x101FF20", Offset = "0x101E920", VA = "0x18101FF20", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134B token=0x601134B RVA=0x101FF20"); }
        }

        [Token(Token = "0x17002A10")]
        private float Rate
        {
            [Token(Token = "0x601134C")]
            [Address(RVA = "0x1020030", Offset = "0x101EA30", VA = "0x181020030")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134C token=0x601134C RVA=0x1020030"); }
        }

        [Token(Token = "0x601134D")]
        [Address(RVA = "0x10200B0", Offset = "0x101EAB0", VA = "0x1810200B0")]
        public EffectDescription[] CustomVariation(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134D token=0x601134D RVA=0x10200B0");
        }

        [Token(Token = "0x601134E")]
        [Address(RVA = "0x10201E0", Offset = "0x101EBE0", VA = "0x1810201E0")]
        private List<SimpleBuffDescription> GetBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134E token=0x601134E RVA=0x10201E0");
        }

        [Token(Token = "0x601134F")]
        [Address(RVA = "0x1020540", Offset = "0x101EF40", VA = "0x181020540")]
        private string GetCustomString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601134F token=0x601134F RVA=0x1020540");
        }

        [Token(Token = "0x6011350")]
        [Address(RVA = "0x10206F0", Offset = "0x101F0F0", VA = "0x1810206F0", Slot = "40")]
        public override void SetStrength(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011350 token=0x6011350 RVA=0x10206F0");
        }

        [Token(Token = "0x6011351")]
        [Address(RVA = "0x1020750", Offset = "0x101F150", VA = "0x181020750")]
        public ChronicStaminaFatigue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011351 token=0x6011351 RVA=0x1020750");
        }

        [Token(Token = "0x6011352")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        private float _003CGetBuffs_003Eb__7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011352 token=0x6011352 RVA=0x8AF510");
        }
    }

    [Token(Token = "0x2002BDD")]
    protected class Contusion : Effect, IContusion, IHealthEffect, IStackable
    {
        [Token(Token = "0x6011353")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Contusion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011353 token=0x6011353 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BDE")]
    protected class DamageModifier : Effect, IDamageModifier, IHealthEffect
    {
        [Token(Token = "0x6011354")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DamageModifier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011354 token=0x6011354 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BDF")]
    protected class Dehydration : Effect, IDehydration, IHealthEffect, IRestorable
    {
        [Token(Token = "0x6011355")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Dehydration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011355 token=0x6011355 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE0")]
    protected class Disorientation : Effect, IDisorientation, IHealthEffect
    {
        [Token(Token = "0x6011356")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Disorientation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011356 token=0x6011356 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE1")]
    protected class Encumbered : Effect, IEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F10D")]
        [FieldOffset(Offset = "0x60")]
        private readonly List<SimpleBuffDescription> _tips;

        [Token(Token = "0x400F10E")]
        [FieldOffset(Offset = "0x68")]
        private Action _unsub;

        [Token(Token = "0x400F10F")]
        [FieldOffset(Offset = "0x70")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x17002A11")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x6011357")]
            [Address(RVA = "0x1020810", Offset = "0x101F210", VA = "0x181020810", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011357 token=0x6011357 RVA=0x1020810"); }
        }

        [Token(Token = "0x6011358")]
        [Address(RVA = "0x1020820", Offset = "0x101F220", VA = "0x181020820")]
        private EffectDescription[] GetDisplayVariations(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011358 token=0x6011358 RVA=0x1020820");
        }

        [Token(Token = "0x6011359")]
        [Address(RVA = "0x1020A90", Offset = "0x101F490", VA = "0x181020A90", Slot = "42")]
        protected virtual void UpdateDebuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011359 token=0x6011359 RVA=0x1020A90");
        }

        [Token(Token = "0x601135A")]
        [Address(RVA = "0xD31940", Offset = "0xD30340", VA = "0x180D31940", Slot = "36")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135A token=0x601135A RVA=0xD31940");
        }

        [Token(Token = "0x601135B")]
        [Address(RVA = "0x1020FF0", Offset = "0x101F9F0", VA = "0x181020FF0")]
        private void PhysicalOnWeightRelatedValuesUpdated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135B token=0x601135B RVA=0x1020FF0");
        }

        [Token(Token = "0x601135C")]
        [Address(RVA = "0x1021050", Offset = "0x101FA50", VA = "0x181021050")]
        public Encumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135C token=0x601135C RVA=0x1021050");
        }

        [Token(Token = "0x601135D")]
        [Address(RVA = "0x1021110", Offset = "0x101FB10", VA = "0x181021110")]
        [CompilerGenerated]
        private void _003CGetDisplayVariations_003Eb__5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135D token=0x601135D RVA=0x1021110");
        }
    }

    [Token(Token = "0x2002BE2")]
    protected class Endurance : Effect<EnduranceEffectStore>, IEndurance, IHealthEffect
    {
        [Token(Token = "0x17002A12")]
        public bool Absolute
        {
            [Token(Token = "0x601135E")]
            [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135E token=0x601135E RVA=0x8C8230"); }
        }

        [Token(Token = "0x601135F")]
        [Address(RVA = "0x1021230", Offset = "0x101FC30", VA = "0x181021230", Slot = "32")]
        protected override void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601135F token=0x601135F RVA=0x1021230");
        }

        [Token(Token = "0x6011360")]
        [Address(RVA = "0x1021270", Offset = "0x101FC70", VA = "0x181021270", Slot = "34")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011360 token=0x6011360 RVA=0x1021270");
        }

        [Token(Token = "0x6011361")]
        [Address(RVA = "0x10212C0", Offset = "0x101FCC0", VA = "0x1810212C0", Slot = "35")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011361 token=0x6011361 RVA=0x10212C0");
        }

        [Token(Token = "0x6011362")]
        [Address(RVA = "0x1021310", Offset = "0x101FD10", VA = "0x181021310")]
        public Endurance()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011362 token=0x6011362 RVA=0x1021310");
        }
    }

    [Token(Token = "0x2002BE3")]
    protected class Exhaustion : Effect, IExhaustion, IHealthEffect, IRestorable
    {
        [Token(Token = "0x6011363")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Exhaustion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011363 token=0x6011363 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE4")]
    protected class Existence : Effect, IExistence, IHealthEffect, IDesirable
    {
        [Token(Token = "0x6011364")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Existence()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011364 token=0x6011364 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE5")]
    protected class Flash : Effect, IFlash, IHealthEffect
    {
        [Token(Token = "0x6011365")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Flash()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011365 token=0x6011365 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE6")]
    protected class Fracture : Effect, IFracture, IRestorable, IExperienceHealthEffect, IHealthEffect, IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A13")]
        public int HealExperience
        {
            [Token(Token = "0x6011366")]
            [Address(RVA = "0x1021340", Offset = "0x101FD40", VA = "0x181021340", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011366 token=0x6011366 RVA=0x1021340"); }
        }

        [Token(Token = "0x17002A14")]
        public float RemovePrice
        {
            [Token(Token = "0x6011367")]
            [Address(RVA = "0x1021380", Offset = "0x101FD80", VA = "0x181021380", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011367 token=0x6011367 RVA=0x1021380"); }
        }

        [Token(Token = "0x6011368")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Fracture()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011368 token=0x6011368 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE7")]
    protected sealed class Frostbite : Effect, IFrostbite, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x6011369")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Frostbite()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011369 token=0x6011369 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE8")]
    protected class FullHealthRegenerationEffect : Effect, IFullHealthRegenerationEffect, IHealthEffect, IRestorable
    {
        [Token(Token = "0x601136A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136A token=0x601136A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BE9")]
    protected sealed class HalloweenBuff : Effect, IHalloweenBuff, IHealthEffect
    {
        [Token(Token = "0x601136B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HalloweenBuff()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136B token=0x601136B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BEA")]
    protected class HealthBoost : Effect, IHealthBoost, IHealthEffect
    {
        [Token(Token = "0x17002A15")]
        public int HealExperience
        {
            [Token(Token = "0x601136C")]
            [Address(RVA = "0x10213C0", Offset = "0x101FDC0", VA = "0x1810213C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136C token=0x601136C RVA=0x10213C0"); }
        }

        [Token(Token = "0x601136D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public HealthBoost()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136D token=0x601136D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BEB")]
    protected sealed class ImmunityPreventedNegativeEffect : Effect, IImmunityPreventedNegativeEffect, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x601136E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ImmunityPreventedNegativeEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136E token=0x601136E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BEC")]
    protected class Intoxication
        : Effect,
            IIntoxication,
            IRestorable,
            IPermanent,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect
    {
        [Token(Token = "0x17002A16")]
        public int HealExperience
        {
            [Token(Token = "0x601136F")]
            [Address(RVA = "0x1021400", Offset = "0x101FE00", VA = "0x181021400", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601136F token=0x601136F RVA=0x1021400"); }
        }

        [Token(Token = "0x17002A17")]
        public float RemovePrice
        {
            [Token(Token = "0x6011370")]
            [Address(RVA = "0x1021440", Offset = "0x101FE40", VA = "0x181021440", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011370 token=0x6011370 RVA=0x1021440"); }
        }

        [Token(Token = "0x6011371")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Intoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011371 token=0x6011371 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BED")]
    protected class LethalIntoxication
        : Effect,
            ILethalIntoxication,
            IRestorable,
            IExperienceHealthEffect,
            IHealthEffect,
            IQuickHealHealthEffect,
            IEffectTriggersUIPanel
    {
        [Token(Token = "0x17002A18")]
        public override bool Critical
        {
            [Token(Token = "0x6011372")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "24")]
            get
            {
                // Reimplemented token=0x06011372 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17002A19")]
        public int HealExperience
        {
            [Token(Token = "0x6011373")]
            [Address(RVA = "0x1021480", Offset = "0x101FE80", VA = "0x181021480", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011373 token=0x6011373 RVA=0x1021480"); }
        }

        [Token(Token = "0x17002A1A")]
        public float RemovePrice
        {
            [Token(Token = "0x6011374")]
            [Address(RVA = "0x10214C0", Offset = "0x101FEC0", VA = "0x1810214C0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011374 token=0x6011374 RVA=0x10214C0"); }
        }

        [Token(Token = "0x6011375")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LethalIntoxication()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011375 token=0x6011375 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BEE")]
    protected class LowEdgeHealth : Effect, ILowEdgeHealth, IHealthEffect
    {
        [Token(Token = "0x6011376")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LowEdgeHealth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011376 token=0x6011376 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BEF")]
    protected class MedEffect : Effect<MedEffectStore>, IMedEffect, IHealthEffect, IInitializable, IStackable, IDesirable
    {
        [Token(Token = "0x400F110")]
        [FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private Item MedItem__BackingField;

        [Token(Token = "0x400F111")]
        [FieldOffset(Offset = "0x78")]
        private HealthEffectsComponent _healthEffects;

        [Token(Token = "0x400F112")]
        [FieldOffset(Offset = "0x80")]
        private MedKitComponent _medKit;

        [Token(Token = "0x400F113")]
        [FieldOffset(Offset = "0x88")]
        private FoodDrinkComponent _foodDrink;

        [Token(Token = "0x17002A1B")]
        public Item MedItem
        {
            [Token(Token = "0x6011377")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "42")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011377 nativeRVA=0x6F3AD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MedItem__BackingField;
            }
            [Token(Token = "0x6011378")]
            [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011378 token=0x6011378 RVA=0x7228A0"); }
        }

        [Token(Token = "0x17002A1C")]
        public float Amount
        {
            [Token(Token = "0x6011379")]
            [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011379 token=0x6011379 RVA=0x6C37D0"); }
        }

        [Token(Token = "0x17002A1D")]
        public bool NoMove
        {
            [Token(Token = "0x601137A")]
            [Address(RVA = "0x1021500", Offset = "0x101FF00", VA = "0x181021500", Slot = "44")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137A token=0x601137A RVA=0x1021500"); }
        }

        [Token(Token = "0x601137B")]
        [Address(RVA = "0x1021650", Offset = "0x1020050", VA = "0x181021650", Slot = "32")]
        protected override void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137B token=0x601137B RVA=0x1021650");
        }

        [Token(Token = "0x601137C")]
        [Address(RVA = "0x1021700", Offset = "0x1020100", VA = "0x181021700", Slot = "33")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137C token=0x601137C RVA=0x1021700");
        }

        [Token(Token = "0x601137D")]
        [Address(RVA = "0x1021B20", Offset = "0x1020520", VA = "0x181021B20", Slot = "34")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137D token=0x601137D RVA=0x1021B20");
        }

        [Token(Token = "0x601137E")]
        [Address(RVA = "0x1021BF0", Offset = "0x10205F0", VA = "0x181021BF0", Slot = "35")]
        protected override void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137E token=0x601137E RVA=0x1021BF0");
        }

        [Token(Token = "0x601137F")]
        [Address(RVA = "0x1021CA0", Offset = "0x10206A0", VA = "0x181021CA0")]
        private void ActiveEventsHandler(ItemEventArgs eventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601137F token=0x601137F RVA=0x1021CA0");
        }

        [Token(Token = "0x6011380")]
        [Address(RVA = "0x1021D20", Offset = "0x1020720", VA = "0x181021D20")]
        public void UpdateResource(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011380 token=0x6011380 RVA=0x1021D20");
        }

        [Token(Token = "0x6011381")]
        [Address(RVA = "0x1021F20", Offset = "0x1020920", VA = "0x181021F20", Slot = "36")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011381 token=0x6011381 RVA=0x1021F20");
        }

        [Token(Token = "0x6011382")]
        [Address(RVA = "0x1021500", Offset = "0x101FF00", VA = "0x181021500")]
        private bool IsNoMove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011382 token=0x6011382 RVA=0x1021500");
        }

        [Token(Token = "0x6011383")]
        [Address(RVA = "0x1021FF0", Offset = "0x10209F0", VA = "0x181021FF0")]
        public MedEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011383 token=0x6011383 RVA=0x1021FF0");
        }

        [Token(Token = "0x6011384")]
        [Address(RVA = "0x1022020", Offset = "0x1020A20", VA = "0x181022020")]
        [CompilerGenerated]
        private bool _003CAdded_003Eb__12_0(Item i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011384 token=0x6011384 RVA=0x1022020");
        }
    }

    [Token(Token = "0x2002BF0")]
    protected class MisfireEffect : Effect, IMisfireEffect, IHealthEffect
    {
        [Token(Token = "0x6011385")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MisfireEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011385 token=0x6011385 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF1")]
    protected class MildMusclePain : MusclePain, IMildMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x6011386")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MildMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011386 token=0x6011386 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF2")]
    protected class SevereMusclePain : MusclePain, ISevereMusclePain, IMusclePain, IRestorable, IHealthEffect, IInsignificant
    {
        [Token(Token = "0x6011387")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SevereMusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011387 token=0x6011387 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF3")]
    protected abstract class MusclePain : Effect
    {
        [Token(Token = "0x6011388")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected MusclePain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011388 token=0x6011388 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF4")]
    protected class OverEncumbered : Effect, IOverEncumbered, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F114")]
        [FieldOffset(Offset = "0x60")]
        private readonly List<SimpleBuffDescription> _tips;

        [Token(Token = "0x400F115")]
        [FieldOffset(Offset = "0x68")]
        private EffectDescription _effectDescription;

        [Token(Token = "0x17002A1E")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x6011389")]
            [Address(RVA = "0x1022080", Offset = "0x1020A80", VA = "0x181022080", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011389 token=0x6011389 RVA=0x1022080"); }
        }

        [Token(Token = "0x601138A")]
        [Address(RVA = "0x10221A0", Offset = "0x1020BA0", VA = "0x1810221A0")]
        public EffectDescription[] GetDisplayVariations(IHealthEffect effect, bool exactTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138A token=0x601138A RVA=0x10221A0");
        }

        [Token(Token = "0x601138B")]
        [Address(RVA = "0x10222D0", Offset = "0x1020CD0", VA = "0x1810222D0", Slot = "42")]
        public virtual void UpdateDebuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138B token=0x601138B RVA=0x10222D0");
        }

        [Token(Token = "0x601138C")]
        [Address(RVA = "0x10225E0", Offset = "0x1020FE0", VA = "0x1810225E0")]
        public OverEncumbered()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138C token=0x601138C RVA=0x10225E0");
        }
    }

    [Token(Token = "0x2002BF5")]
    protected class Pain : Effect, IPain, IExperienceHealthEffect, IHealthEffect, IHiddenByAnotherEffectAllOverBody
    {
        [Token(Token = "0x17002A1F")]
        public int HealExperience
        {
            [Token(Token = "0x601138D")]
            [Address(RVA = "0x10226A0", Offset = "0x10210A0", VA = "0x1810226A0", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138D token=0x601138D RVA=0x10226A0"); }
        }

        [Token(Token = "0x17002A20")]
        public Type[] HiddenByTypes
        {
            [Token(Token = "0x601138E")]
            [Address(RVA = "0x10226E0", Offset = "0x10210E0", VA = "0x1810226E0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138E token=0x601138E RVA=0x10226E0"); }
        }

        [Token(Token = "0x601138F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Pain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601138F token=0x601138F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF6")]
    protected class PainKiller : Effect, IPainKiller, IHealthEffect, IStackableFromDifferentTemplates, IDesirable, IInitializable
    {
        [Token(Token = "0x400F116")]
        [FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private string ItemTemplateId__BackingField;

        [Token(Token = "0x17002A21")]
        public string ItemTemplateId
        {
            [Token(Token = "0x6011390")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "42")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06011390 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ItemTemplateId__BackingField;
            }
            [Token(Token = "0x6011391")]
            [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011391 token=0x6011391 RVA=0x7227D0"); }
        }

        [Token(Token = "0x6011392")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
        public void UpdateWithSameOne(float strength)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011392 token=0x6011392 RVA=0x6C2000");
        }

        [Token(Token = "0x6011393")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        public void StoreValues(string templateId, float duration)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011393 token=0x6011393 RVA=0x7227D0");
        }

        [Token(Token = "0x6011394")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PainKiller()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011394 token=0x6011394 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF7")]
    protected class PanicEffect : Effect, IPanicEffect, IHealthEffect
    {
        [Token(Token = "0x6011395")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PanicEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011395 token=0x6011395 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF8")]
    protected class PerkTimedRatesEffect : Effect, IPerkTimedRatesEffect, IHealthEffect, IStackable, IInitializable
    {
        [Token(Token = "0x6011396")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkTimedRatesEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011396 token=0x6011396 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BF9")]
    protected sealed class PerkHealthRegenerationEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011397")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHealthRegenerationEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011397 token=0x6011397 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFA")]
    protected sealed class PerkEnergyRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011398")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkEnergyRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011398 token=0x6011398 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFB")]
    protected sealed class PerkHydrationRecoveryEffect : PerkTimedRatesEffect
    {
        [Token(Token = "0x6011399")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkHydrationRecoveryEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011399 token=0x6011399 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFC")]
    protected sealed class PerkPainKillerEffect : PainKiller
    {
        [Token(Token = "0x601139A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PerkPainKillerEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139A token=0x601139A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFD")]
    protected class RadExposure : Effect, IRadExposure, IHealthEffect, IRestorable
    {
        [Token(Token = "0x601139B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RadExposure()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139B token=0x601139B RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFE")]
    protected class Regeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Token(Token = "0x601139C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Regeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139C token=0x601139C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002BFF")]
    protected class SandingScreen : Effect, ISandingScreen, IHealthEffect
    {
        [Token(Token = "0x601139D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SandingScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139D token=0x601139D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C00")]
    protected class ScavRegeneration : Effect, IRegeneration, IHealthEffect, IDesirable
    {
        [Token(Token = "0x601139E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ScavRegeneration()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139E token=0x601139E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C01")]
    protected class StaminaZero : Effect, IStaminaZeroEffect, IHealthEffect, IInitializable
    {
        [Token(Token = "0x601139F")]
        [Address(RVA = "0x1022740", Offset = "0x1021140", VA = "0x181022740", Slot = "34")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601139F token=0x601139F RVA=0x1022740");
        }

        [Token(Token = "0x60113A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public StaminaZero()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A0 token=0x60113A0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C02")]
    protected class Stimulator
        : Effect<StimulatorStore>,
            IStimulator,
            IHealthEffect,
            IInitializable,
            IDesirable,
            IStackableFromDifferentTemplates
    {
        [Token(Token = "0x2002C03")]
        private sealed class Buff : IStimulatorBuff, IStimulatorDebuff
        {
            [Token(Token = "0x400F118")]
            [FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private bool Active__BackingField;

            [Token(Token = "0x400F119")]
            [FieldOffset(Offset = "0x14")]
            [CompilerGenerated]
            private float Value__BackingField;

            [Token(Token = "0x400F11A")]
            [FieldOffset(Offset = "0x18")]
            [CompilerGenerated]
            private EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings__BackingField;

            [Token(Token = "0x400F11B")]
            [FieldOffset(Offset = "0x20")]
            [CompilerGenerated]
            private EBodyPart BodyPart__BackingField;

            [Token(Token = "0x400F11C")]
            [FieldOffset(Offset = "0x24")]
            [CompilerGenerated]
            private float WholeTime__BackingField;

            [Token(Token = "0x17002A25")]
            public bool Active
            {
                [Token(Token = "0x60113AB")]
                [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060113AB nativeRVA=0x805030.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Active__BackingField;
                }
                [Token(Token = "0x60113AC")]
                [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060113AC nativeRVA=0x805040.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.Active__BackingField = value;
                }
            }

            [Token(Token = "0x17002A26")]
            public float Value
            {
                [Token(Token = "0x60113AD")]
                [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060113AD nativeRVA=0xA52A40.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Value__BackingField;
                }
                [Token(Token = "0x60113AE")]
                [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060113AE nativeRVA=0xA52A50.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.Value__BackingField = value;
                }
            }

            [Token(Token = "0x17002A27")]
            public EffectsSettings.StimulatorSettings.StimulatorBuffSettings Settings
            {
                [Token(Token = "0x60113AF")]
                [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060113AF nativeRVA=0x765DD0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Settings__BackingField;
                }
                [Token(Token = "0x60113B0")]
                [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
                [CompilerGenerated]
                set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B0 token=0x60113B0 RVA=0x759C30"); }
            }

            [Token(Token = "0x17002A28")]
            public EBodyPart BodyPart
            {
                [Token(Token = "0x60113B1")]
                [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "7")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060113B1 nativeRVA=0x8093C0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.BodyPart__BackingField;
                }
                [Token(Token = "0x60113B2")]
                [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060113B2 nativeRVA=0x8093D0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.BodyPart__BackingField = value;
                }
            }

            [Token(Token = "0x17002A29")]
            public float WholeTime
            {
                [Token(Token = "0x60113B3")]
                [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "10")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x060113B3 nativeRVA=0x8CD1E0.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.WholeTime__BackingField;
                }
                [Token(Token = "0x60113B4")]
                [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "11")]
                [CompilerGenerated]
                set
                {
                    // Reimplemented token=0x060113B4 nativeRVA=0x8CD380.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    this.WholeTime__BackingField = value;
                }
            }

            [Token(Token = "0x17002A2A")]
            public Type BuffType
            {
                [Token(Token = "0x60113B6")]
                [Address(RVA = "0x10239E0", Offset = "0x10223E0", VA = "0x1810239E0", Slot = "8")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B6 token=0x60113B6 RVA=0x10239E0"); }
            }

            [Token(Token = "0x17002A2B")]
            public string BuffName
            {
                [Token(Token = "0x60113B7")]
                [Address(RVA = "0x10239F0", Offset = "0x10223F0", VA = "0x1810239F0", Slot = "9")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B7 token=0x60113B7 RVA=0x10239F0"); }
            }

            [Token(Token = "0x60113B5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
            public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B5 token=0x60113B5 RVA=0x6C2000");
            }

            [Token(Token = "0x60113B8")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Buff()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B8 token=0x60113B8 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2002C04")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass9_0
        {
            [Token(Token = "0x400F11D")]
            [FieldOffset(Offset = "0x10")]
            public Buff buff;

            [Token(Token = "0x60113B9")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass9_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113B9 token=0x60113B9 RVA=0x6C2000");
            }

            [Token(Token = "0x60113BA")]
            [Address(RVA = "0x1023A00", Offset = "0x1022400", VA = "0x181023A00")]
            internal bool _003CSyncBuff_003Eb__0(Skill s)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113BA token=0x60113BA RVA=0x1023A00");
            }
        }

        [Token(Token = "0x400F117")]
        [FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private IStimulatorBuff[] ActiveBuffs__BackingField;

        [Token(Token = "0x17002A22")]
        public IStimulatorBuff[] ActiveBuffs
        {
            [Token(Token = "0x60113A1")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "42")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113A1 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ActiveBuffs__BackingField;
            }
            [Token(Token = "0x60113A2")]
            [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A2 token=0x60113A2 RVA=0x722910"); }
        }

        [Token(Token = "0x17002A23")]
        public override EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60113A3")]
            [Address(RVA = "0x1013F00", Offset = "0x1012900", VA = "0x181013F00", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A3 token=0x60113A3 RVA=0x1013F00"); }
        }

        [Token(Token = "0x17002A24")]
        public string ItemTemplateId
        {
            [Token(Token = "0x60113A8")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A8 token=0x60113A8 RVA=0x722830"); }
        }

        [Token(Token = "0x60113A4")]
        [Address(RVA = "0x10228B0", Offset = "0x10212B0", VA = "0x1810228B0", Slot = "32")]
        protected override void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A4 token=0x60113A4 RVA=0x10228B0");
        }

        [Token(Token = "0x60113A5")]
        [Address(RVA = "0x1022DA0", Offset = "0x10217A0", VA = "0x181022DA0", Slot = "33")]
        protected override void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A5 token=0x60113A5 RVA=0x1022DA0");
        }

        [Token(Token = "0x60113A6")]
        [Address(RVA = "0x1023100", Offset = "0x1021B00", VA = "0x181023100")]
        public void SyncBuff(int index, bool activate, float affectedValue, float duration, float delay)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A6 token=0x60113A6 RVA=0x1023100");
        }

        [Token(Token = "0x60113A7")]
        [Address(RVA = "0x1023710", Offset = "0x1022110", VA = "0x181023710", Slot = "39")]
        public override void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A7 token=0x60113A7 RVA=0x1023710");
        }

        [Token(Token = "0x60113A9")]
        [Address(RVA = "0x1023850", Offset = "0x1022250", VA = "0x181023850", Slot = "44")]
        public void UpdateWithSameOne(float strength = 1f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113A9 token=0x60113A9 RVA=0x1023850");
        }

        [Token(Token = "0x60113AA")]
        [Address(RVA = "0x10239B0", Offset = "0x10223B0", VA = "0x1810239B0")]
        public Stimulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113AA token=0x60113AA RVA=0x10239B0");
        }
    }

    [Token(Token = "0x2002C05")]
    protected class Stun : Effect, IStun, IHealthEffect
    {
        [Token(Token = "0x60113BB")]
        [Address(RVA = "0x1023AE0", Offset = "0x10224E0", VA = "0x181023AE0", Slot = "41")]
        protected override void CalculateCurrentStrength(float deltaTime = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113BB token=0x60113BB RVA=0x1023AE0");
        }

        [Token(Token = "0x60113BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Stun()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113BC token=0x60113BC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C06")]
    protected abstract class TearGas : Effect, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F11E")]
        [FieldOffset(Offset = "0x60")]
        private bool _buffsApplied;

        [Token(Token = "0x17002A2C")]
        protected abstract EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x60113BD")]
            get;
        }

        [Token(Token = "0x60113BE")]
        [Address(RVA = "0x1023B90", Offset = "0x1022590", VA = "0x181023B90", Slot = "34")]
        protected override void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113BE token=0x60113BE RVA=0x1023B90");
        }

        [Token(Token = "0x60113BF")]
        [Address(RVA = "0x1023B90", Offset = "0x1022590", VA = "0x181023B90", Slot = "42")]
        public void TryApplyBuffs()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113BF token=0x60113BF RVA=0x1023B90");
        }

        [Token(Token = "0x60113C0")]
        [Address(RVA = "0x1023C00", Offset = "0x1022600", VA = "0x181023C00", Slot = "36")]
        protected override void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C0 token=0x60113C0 RVA=0x1023C00");
        }

        [Token(Token = "0x60113C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected TearGas()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C1 token=0x60113C1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C07")]
    protected class TearGasWeak : TearGas, ITearGasWeak, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x17002A2D")]
        protected override EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x60113C2")]
            [Address(RVA = "0x1023C70", Offset = "0x1022670", VA = "0x181023C70", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C2 token=0x60113C2 RVA=0x1023C70"); }
        }

        [Token(Token = "0x60113C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasWeak()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C3 token=0x60113C3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C08")]
    protected class TearGasStrong : TearGas, ITearGasStrong, ITearGas, IHealthEffect, IEffectTriggersUIPanel
    {
        [Token(Token = "0x400F11F")]
        [FieldOffset(Offset = "0x68")]
        private float _lastCoughTime;

        [Token(Token = "0x17002A2E")]
        protected override EffectsSettings.TearGasSettings Settings
        {
            [Token(Token = "0x60113C4")]
            [Address(RVA = "0x1023CA0", Offset = "0x10226A0", VA = "0x181023CA0", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C4 token=0x60113C4 RVA=0x1023CA0"); }
        }

        [Token(Token = "0x60113C5")]
        [Address(RVA = "0x1023CD0", Offset = "0x10226D0", VA = "0x181023CD0", Slot = "44")]
        public bool TryTriggerCough()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C5 token=0x60113C5 RVA=0x1023CD0");
        }

        [Token(Token = "0x60113C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TearGasStrong()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C6 token=0x60113C6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C09")]
    protected class Tremor : Effect, ITremor, IHealthEffect, IStackable
    {
        [Token(Token = "0x60113C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Tremor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C7 token=0x60113C7 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C0A")]
    protected class TunnelVision : Effect, ITunnelVision, IHealthEffect
    {
        [Token(Token = "0x60113C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public TunnelVision()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C8 token=0x60113C8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C0B")]
    protected class Wound : Effect, IWound, IHealthEffect
    {
        [Token(Token = "0x60113C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Wound()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113C9 token=0x60113C9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C0C")]
    protected class ZombieInfection : Effect, IZombieInfection, IHealthEffect
    {
        [Token(Token = "0x60113CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ZombieInfection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113CA token=0x60113CA RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002C0D")]
    protected abstract class Effect<TStore> : Effect
        where TStore : struct
    {
        [Token(Token = "0x400F120")]
        [FieldOffset(Offset = "0x0")]
        protected TStore _store;

        [Token(Token = "0x17002A2F")]
        protected override object StoreObj
        {
            [Token(Token = "0x60113CB")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113CB token=0x60113CB RVA=unavailable"); }
            [Token(Token = "0x60113CC")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113CC token=0x60113CC RVA=unavailable"); }
        }

        [Token(Token = "0x60113CD")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113CD token=0x60113CD RVA=unavailable");
        }
    }

    [Token(Token = "0x2002C0E")]
    public abstract class Effect : IHealthEffect
    {
        [Token(Token = "0x400F121")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private int Id__BackingField;

        [Token(Token = "0x400F122")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private Type Type__BackingField;

        [Token(Token = "0x400F123")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private EBodyPart BodyPart__BackingField;

        [Token(Token = "0x400F124")]
        [FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private EEffectState State__BackingField;

        [Token(Token = "0x400F125")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private float BuildUpTime__BackingField;

        [Token(Token = "0x400F126")]
        [FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private float WorkStateTime__BackingField;

        [Token(Token = "0x400F127")]
        [FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private float WholeTime__BackingField;

        [Token(Token = "0x400F128")]
        [FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private float CurrentStrength__BackingField;

        [Token(Token = "0x400F129")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private float Strength__BackingField;

        [Token(Token = "0x400F12A")]
        [FieldOffset(Offset = "0x40")]
        [CompilerGenerated]
        private NetworkHealthController HealthController__BackingField;

        [Token(Token = "0x400F12B")]
        [FieldOffset(Offset = "0x48")]
        [CompilerGenerated]
        private float StateCurrentTime__BackingField;

        [Token(Token = "0x400F12C")]
        [FieldOffset(Offset = "0x4C")]
        private float _defaultBuildUpTime;

        [Token(Token = "0x400F12D")]
        [FieldOffset(Offset = "0x50")]
        private float _stateTime;

        [Token(Token = "0x400F12E")]
        [FieldOffset(Offset = "0x54")]
        [CompilerGenerated]
        private float DelayTime__BackingField;

        [Token(Token = "0x400F12F")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private float ResidueTime__BackingField;

        [Token(Token = "0x400F130")]
        [FieldOffset(Offset = "0x5C")]
        [CompilerGenerated]
        private bool WasPaused__BackingField;

        [Token(Token = "0x17002A30")]
        public int Id
        {
            [Token(Token = "0x60113CE")]
            [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113CE nativeRVA=0x804E20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Id__BackingField;
            }
            [Token(Token = "0x60113CF")]
            [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113CF nativeRVA=0x6C2010.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Id__BackingField = value;
            }
        }

        [Token(Token = "0x17002A31")]
        public Type Type
        {
            [Token(Token = "0x60113D0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113D0 nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Type__BackingField;
            }
            [Token(Token = "0x60113D1")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113D1 token=0x60113D1 RVA=0x759C30"); }
        }

        [Token(Token = "0x17002A32")]
        public EBodyPart BodyPart
        {
            [Token(Token = "0x60113D2")]
            [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113D2 nativeRVA=0x8093C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BodyPart__BackingField;
            }
            [Token(Token = "0x60113D3")]
            [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113D3 nativeRVA=0x8093D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BodyPart__BackingField = value;
            }
        }

        [Token(Token = "0x17002A33")]
        public virtual EEffectState State
        {
            [Token(Token = "0x60113D4")]
            [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "22")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113D4 nativeRVA=0x70EAE0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.State__BackingField;
            }
            [Token(Token = "0x60113D5")]
            [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40", Slot = "23")]
            [CompilerGenerated]
            protected set
            {
                // Reimplemented token=0x060113D5 nativeRVA=0x871A40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.State__BackingField = value;
            }
        }

        [Token(Token = "0x17002A34")]
        public float CurStateTimeLeft
        {
            [Token(Token = "0x60113D6")]
            [Address(RVA = "0x1023D40", Offset = "0x1022740", VA = "0x181023D40", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113D6 token=0x60113D6 RVA=0x1023D40"); }
        }

        [Token(Token = "0x17002A35")]
        public float BuildUpTime
        {
            [Token(Token = "0x60113D7")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113D7 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.BuildUpTime__BackingField;
            }
            [Token(Token = "0x60113D8")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113D8 nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.BuildUpTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A36")]
        public float WorkStateTime
        {
            [Token(Token = "0x60113D9")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "8")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113D9 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WorkStateTime__BackingField;
            }
            [Token(Token = "0x60113DA")]
            [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113DA nativeRVA=0x8E9210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WorkStateTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A37")]
        public float WholeTime
        {
            [Token(Token = "0x60113DB")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "9")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113DB nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WholeTime__BackingField;
            }
            [Token(Token = "0x60113DC")]
            [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113DC nativeRVA=0x8AF520.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WholeTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A38")]
        public float CurrentStrength
        {
            [Token(Token = "0x60113DD")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113DD nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CurrentStrength__BackingField;
            }
            [Token(Token = "0x60113DE")]
            [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
            [CompilerGenerated]
            protected set
            {
                // Reimplemented token=0x060113DE nativeRVA=0xE7E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.CurrentStrength__BackingField = value;
            }
        }

        [Token(Token = "0x17002A39")]
        public float Strength
        {
            [Token(Token = "0x60113DF")]
            [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "11")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113DF nativeRVA=0x715F00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Strength__BackingField;
            }
            [Token(Token = "0x60113E0")]
            [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113E0 nativeRVA=0x715F10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Strength__BackingField = value;
            }
        }

        [Token(Token = "0x17002A3A")]
        public float TimeLeft
        {
            [Token(Token = "0x60113E1")]
            [Address(RVA = "0x1023D60", Offset = "0x1022760", VA = "0x181023D60", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E1 token=0x60113E1 RVA=0x1023D60"); }
        }

        [Token(Token = "0x17002A3B")]
        public virtual bool Critical
        {
            [Token(Token = "0x60113E2")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "24")]
            get
            {
                // Reimplemented token=0x060113E2 nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x17002A3C")]
        public virtual EffectDescription[] DisplayableVariations
        {
            [Token(Token = "0x60113E3")]
            [Address(RVA = "0x1023DC0", Offset = "0x10227C0", VA = "0x181023DC0", Slot = "25")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E3 token=0x60113E3 RVA=0x1023DC0"); }
        }

        [Token(Token = "0x17002A3D")]
        public virtual float OverallDuration
        {
            [Token(Token = "0x60113E4")]
            [Address(RVA = "0x1023E20", Offset = "0x1022820", VA = "0x181023E20", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E4 token=0x60113E4 RVA=0x1023E20"); }
        }

        [Token(Token = "0x17002A3E")]
        public virtual bool Existing
        {
            [Token(Token = "0x60113E5")]
            [Address(RVA = "0x1023E80", Offset = "0x1022880", VA = "0x181023E80", Slot = "27")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E5 token=0x60113E5 RVA=0x1023E80"); }
        }

        [Token(Token = "0x17002A3F")]
        public virtual bool Active
        {
            [Token(Token = "0x60113E6")]
            [Address(RVA = "0x1023ED0", Offset = "0x10228D0", VA = "0x181023ED0", Slot = "28")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E6 token=0x60113E6 RVA=0x1023ED0"); }
        }

        [Token(Token = "0x17002A40")]
        public virtual bool Residual
        {
            [Token(Token = "0x60113E7")]
            [Address(RVA = "0x1023F00", Offset = "0x1022900", VA = "0x181023F00", Slot = "29")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E7 token=0x60113E7 RVA=0x1023F00"); }
        }

        [Token(Token = "0x17002A41")]
        public NetworkHealthController HealthController
        {
            [Token(Token = "0x60113E8")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113E8 nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HealthController__BackingField;
            }
            [Token(Token = "0x60113E9")]
            [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113E9 token=0x60113E9 RVA=0x7397B0"); }
        }

        [Token(Token = "0x17002A42")]
        protected virtual object StoreObj
        {
            [Token(Token = "0x60113EA")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "30")]
            get
            {
                // Reimplemented token=0x060113EA nativeRVA=0x6C36F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return null;
            }
            [Token(Token = "0x60113EB")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113EB token=0x60113EB RVA=0x6C2000"); }
        }

        [Token(Token = "0x17002A43")]
        protected EffectsSettings EffectsSettings
        {
            [Token(Token = "0x60113EC")]
            [Address(RVA = "0x1023F30", Offset = "0x1022930", VA = "0x181023F30")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113EC token=0x60113EC RVA=0x1023F30"); }
        }

        [Token(Token = "0x17002A44")]
        protected float StateCurrentTime
        {
            [Token(Token = "0x60113ED")]
            [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113ED nativeRVA=0xCCD1F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.StateCurrentTime__BackingField;
            }
            [Token(Token = "0x60113EE")]
            [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113EE nativeRVA=0xE16DC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.StateCurrentTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A45")]
        public float StateTime
        {
            [Token(Token = "0x60113EF")]
            [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
            get
            {
                // Reimplemented token=0x060113EF nativeRVA=0x8613C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._stateTime;
            }
        }

        [Token(Token = "0x17002A46")]
        public float DelayTime
        {
            [Token(Token = "0x60113F0")]
            [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113F0 nativeRVA=0x927B30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.DelayTime__BackingField;
            }
            [Token(Token = "0x60113F1")]
            [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113F1 nativeRVA=0xE7E6E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.DelayTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A47")]
        public float ResidueTime
        {
            [Token(Token = "0x60113F2")]
            [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113F2 nativeRVA=0x927B40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResidueTime__BackingField;
            }
            [Token(Token = "0x60113F3")]
            [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113F3 nativeRVA=0xE83490.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResidueTime__BackingField = value;
            }
        }

        [Token(Token = "0x17002A48")]
        public bool WasPaused
        {
            [Token(Token = "0x60113F4")]
            [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890", Slot = "21")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060113F4 nativeRVA=0x72A890.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.WasPaused__BackingField;
            }
            [Token(Token = "0x60113F5")]
            [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060113F5 nativeRVA=0x8CF080.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.WasPaused__BackingField = value;
            }
        }

        [Token(Token = "0x60113F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
        protected virtual void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113F6 token=0x60113F6 RVA=0x6C2000");
        }

        [Token(Token = "0x60113F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
        protected virtual void Added()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113F7 token=0x60113F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60113F8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
        protected virtual void Started()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113F8 token=0x60113F8 RVA=0x6C2000");
        }

        [Token(Token = "0x60113F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
        protected virtual void Residue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113F9 token=0x60113F9 RVA=0x6C2000");
        }

        [Token(Token = "0x60113FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
        protected virtual void Removed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FA token=0x60113FA RVA=0x6C2000");
        }

        [Token(Token = "0x60113FB")]
        [Address(RVA = "0x1023FB0", Offset = "0x10229B0", VA = "0x181023FB0")]
        public static Effect Create(NetworkHealthController health, BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FB token=0x60113FB RVA=0x1023FB0");
        }

        [Token(Token = "0x60113FC")]
        [Address(RVA = "0x1024380", Offset = "0x1022D80", VA = "0x181024380")]
        public static Effect Create(NetworkHealthController health, SyncHealthPacket.SyncAddEffect data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FC token=0x60113FC RVA=0x1024380");
        }

        [Token(Token = "0x60113FD")]
        [Address(RVA = "0x10247A0", Offset = "0x10231A0", VA = "0x1810247A0", Slot = "37")]
        public virtual void ForceRemove()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FD token=0x60113FD RVA=0x10247A0");
        }

        [Token(Token = "0x60113FE")]
        [Address(RVA = "0x1024840", Offset = "0x1023240", VA = "0x181024840")]
        public void SetEffectInfo(
            int id,
            IHealthController hController,
            Type type,
            EBodyPart bodyPart,
            float strength,
            float currentStrength,
            float delayTime,
            float stateTime,
            float workStateTime,
            float buildUpTime,
            float residueStateTime,
            EEffectState state
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FE token=0x60113FE RVA=0x1024840");
        }

        [Token(Token = "0x60113FF")]
        [Address(RVA = "0x1024A00", Offset = "0x1023400", VA = "0x181024A00", Slot = "38")]
        public virtual void UnPauseEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060113FF token=0x60113FF RVA=0x1024A00");
        }

        [Token(Token = "0x6011400")]
        [Address(RVA = "0x1024AE0", Offset = "0x10234E0", VA = "0x181024AE0")]
        public void ManualUpdate(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011400 token=0x6011400 RVA=0x1024AE0");
        }

        [Token(Token = "0x6011401")]
        [Address(RVA = "0x1024B50", Offset = "0x1023550", VA = "0x181024B50", Slot = "20")]
        public void Propagate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011401 token=0x6011401 RVA=0x1024B50");
        }

        [Token(Token = "0x6011402")]
        [Address(RVA = "0x1024B90", Offset = "0x1023590", VA = "0x181024B90", Slot = "39")]
        public virtual void AddWholeTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011402 token=0x6011402 RVA=0x1024B90");
        }

        [Token(Token = "0x6011403")]
        [Address(RVA = "0x1024BA0", Offset = "0x10235A0", VA = "0x181024BA0")]
        public void NextState(float stateCurTime, float stateTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011403 token=0x6011403 RVA=0x1024BA0");
        }

        [Token(Token = "0x6011404")]
        [Address(RVA = "0x1024DA0", Offset = "0x10237A0", VA = "0x181024DA0")]
        public void SetRemainingStateTime(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011404 token=0x6011404 RVA=0x1024DA0");
        }

        [Token(Token = "0x6011405")]
        [Address(RVA = "0x10206F0", Offset = "0x101F0F0", VA = "0x1810206F0", Slot = "40")]
        public virtual void SetStrength(float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011405 token=0x6011405 RVA=0x10206F0");
        }

        [Token(Token = "0x6011406")]
        [Address(RVA = "0x1024ED0", Offset = "0x10238D0", VA = "0x181024ED0", Slot = "41")]
        protected virtual void CalculateCurrentStrength(float deltaTime = 0f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011406 token=0x6011406 RVA=0x1024ED0");
        }

        [Token(Token = "0x6011407")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected Effect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011407 token=0x6011407 RVA=0x6C2000");
        }

        [Token(Token = "0x6011408")]
        [Address(RVA = "0x1025080", Offset = "0x1023A80", VA = "0x181025080")]
        [CompilerGenerated]
        private void _003CUnPauseEffect_003Eg__AddedState_007C90_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011408 token=0x6011408 RVA=0x1025080");
        }

        [Token(Token = "0x6011409")]
        [Address(RVA = "0x10250E0", Offset = "0x1023AE0", VA = "0x1810250E0")]
        [CompilerGenerated]
        private void _003CUnPauseEffect_003Eg__StartedState_007C90_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011409 token=0x6011409 RVA=0x10250E0");
        }
    }

    [Token(Token = "0x400F0F9")]
    [FieldOffset(Offset = "0xD8")]
    private ActiveHealthController.ImmunityController _immunity;

    [Token(Token = "0x400F0FA")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStartedEvent;

    [Token(Token = "0x400F0FB")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectUpdatedEvent;

    [Token(Token = "0x400F0FC")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectResidualEvent;

    [Token(Token = "0x400F0FD")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectRemovedEvent;

    [Token(Token = "0x400F0FE")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectAddedEvent;

    [Token(Token = "0x400F0FF")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_EffectStatusUpdateEvent;

    [Token(Token = "0x400F100")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_ApplyDamageEvent;

    [Token(Token = "0x400F101")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private new Action<EBodyPart, float, DamageInfo> m_HealthChangedEvent;

    [Token(Token = "0x400F102")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_EnergyChangedEvent;

    [Token(Token = "0x400F103")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private new Action<float, IHealthEffect> m_HydrationChangedEvent;

    [Token(Token = "0x400F104")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private new Action<float> m_TemperatureChangedEvent;

    [Token(Token = "0x400F105")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private new Action<float> m_PoisonChangedEvent;

    [Token(Token = "0x400F106")]
    [FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private new Action<EBodyPart, EDamageType> m_BodyPartDestroyedEvent;

    [Token(Token = "0x400F107")]
    [FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private new Action<EBodyPart, ValueStruct> m_BodyPartRestoredEvent;

    [Token(Token = "0x400F108")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private new Action<IHealthEffect> m_HealerDoneEvent;

    [Token(Token = "0x400F109")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private new Action<EDamageType> m_DiedEvent;

    [Token(Token = "0x400F10A")]
    [FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private new Action<Vector3, float, float> m_BurnEyesEvent;

    [Token(Token = "0x17002A0C")]
    protected abstract Player Player
    {
        [Token(Token = "0x6011320")]
        get;
    }

    [Token(Token = "0x14000365")]
    public sealed override event Action<IHealthEffect> EffectStartedEvent
    {
        [Token(Token = "0x6011321")]
        [Address(RVA = "0x101D630", Offset = "0x101C030", VA = "0x18101D630", Slot = "83")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011321 token=0x6011321 RVA=0x101D630"); }
        [Token(Token = "0x6011322")]
        [Address(RVA = "0x101D750", Offset = "0x101C150", VA = "0x18101D750", Slot = "84")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011322 token=0x6011322 RVA=0x101D750"); }
    }

    [Token(Token = "0x14000366")]
    public sealed override event Action<IHealthEffect> EffectUpdatedEvent
    {
        [Token(Token = "0x6011323")]
        [Address(RVA = "0x101D870", Offset = "0x101C270", VA = "0x18101D870", Slot = "85")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011323 token=0x6011323 RVA=0x101D870"); }
        [Token(Token = "0x6011324")]
        [Address(RVA = "0x101D990", Offset = "0x101C390", VA = "0x18101D990", Slot = "86")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011324 token=0x6011324 RVA=0x101D990"); }
    }

    [Token(Token = "0x14000367")]
    public sealed override event Action<IHealthEffect> EffectResidualEvent
    {
        [Token(Token = "0x6011325")]
        [Address(RVA = "0x101DAB0", Offset = "0x101C4B0", VA = "0x18101DAB0", Slot = "87")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011325 token=0x6011325 RVA=0x101DAB0"); }
        [Token(Token = "0x6011326")]
        [Address(RVA = "0x101DBD0", Offset = "0x101C5D0", VA = "0x18101DBD0", Slot = "88")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011326 token=0x6011326 RVA=0x101DBD0"); }
    }

    [Token(Token = "0x14000368")]
    public sealed override event Action<IHealthEffect> EffectRemovedEvent
    {
        [Token(Token = "0x6011327")]
        [Address(RVA = "0x101DCF0", Offset = "0x101C6F0", VA = "0x18101DCF0", Slot = "89")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011327 token=0x6011327 RVA=0x101DCF0"); }
        [Token(Token = "0x6011328")]
        [Address(RVA = "0x101DE10", Offset = "0x101C810", VA = "0x18101DE10", Slot = "90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011328 token=0x6011328 RVA=0x101DE10"); }
    }

    [Token(Token = "0x14000369")]
    public sealed override event Action<IHealthEffect> EffectAddedEvent
    {
        [Token(Token = "0x6011329")]
        [Address(RVA = "0x101DF30", Offset = "0x101C930", VA = "0x18101DF30", Slot = "91")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011329 token=0x6011329 RVA=0x101DF30"); }
        [Token(Token = "0x601132A")]
        [Address(RVA = "0x101E050", Offset = "0x101CA50", VA = "0x18101E050", Slot = "92")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132A token=0x601132A RVA=0x101E050"); }
    }

    [Token(Token = "0x1400036A")]
    public sealed override event Action<IHealthEffect> EffectStatusUpdateEvent
    {
        [Token(Token = "0x601132B")]
        [Address(RVA = "0x101E170", Offset = "0x101CB70", VA = "0x18101E170", Slot = "93")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132B token=0x601132B RVA=0x101E170"); }
        [Token(Token = "0x601132C")]
        [Address(RVA = "0x101E290", Offset = "0x101CC90", VA = "0x18101E290", Slot = "94")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132C token=0x601132C RVA=0x101E290"); }
    }

    [Token(Token = "0x1400036B")]
    public sealed override event Action<EBodyPart, float, DamageInfo> ApplyDamageEvent
    {
        [Token(Token = "0x601132D")]
        [Address(RVA = "0x101E3B0", Offset = "0x101CDB0", VA = "0x18101E3B0", Slot = "95")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132D token=0x601132D RVA=0x101E3B0"); }
        [Token(Token = "0x601132E")]
        [Address(RVA = "0x101E4D0", Offset = "0x101CED0", VA = "0x18101E4D0", Slot = "96")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132E token=0x601132E RVA=0x101E4D0"); }
    }

    [Token(Token = "0x1400036C")]
    public sealed override event Action<EBodyPart, float, DamageInfo> HealthChangedEvent
    {
        [Token(Token = "0x601132F")]
        [Address(RVA = "0x101E5F0", Offset = "0x101CFF0", VA = "0x18101E5F0", Slot = "97")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601132F token=0x601132F RVA=0x101E5F0"); }
        [Token(Token = "0x6011330")]
        [Address(RVA = "0x101E710", Offset = "0x101D110", VA = "0x18101E710", Slot = "98")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011330 token=0x6011330 RVA=0x101E710"); }
    }

    [Token(Token = "0x1400036D")]
    public sealed override event Action<float, IHealthEffect> EnergyChangedEvent
    {
        [Token(Token = "0x6011331")]
        [Address(RVA = "0x101E830", Offset = "0x101D230", VA = "0x18101E830", Slot = "99")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011331 token=0x6011331 RVA=0x101E830"); }
        [Token(Token = "0x6011332")]
        [Address(RVA = "0x101E950", Offset = "0x101D350", VA = "0x18101E950", Slot = "100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011332 token=0x6011332 RVA=0x101E950"); }
    }

    [Token(Token = "0x1400036E")]
    public sealed override event Action<float, IHealthEffect> HydrationChangedEvent
    {
        [Token(Token = "0x6011333")]
        [Address(RVA = "0x101EA70", Offset = "0x101D470", VA = "0x18101EA70", Slot = "101")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011333 token=0x6011333 RVA=0x101EA70"); }
        [Token(Token = "0x6011334")]
        [Address(RVA = "0x101EB90", Offset = "0x101D590", VA = "0x18101EB90", Slot = "102")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011334 token=0x6011334 RVA=0x101EB90"); }
    }

    [Token(Token = "0x1400036F")]
    public sealed override event Action<float> TemperatureChangedEvent
    {
        [Token(Token = "0x6011335")]
        [Address(RVA = "0x101ECB0", Offset = "0x101D6B0", VA = "0x18101ECB0", Slot = "103")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011335 token=0x6011335 RVA=0x101ECB0"); }
        [Token(Token = "0x6011336")]
        [Address(RVA = "0x101EDD0", Offset = "0x101D7D0", VA = "0x18101EDD0", Slot = "104")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011336 token=0x6011336 RVA=0x101EDD0"); }
    }

    [Token(Token = "0x14000370")]
    public sealed override event Action<float> PoisonChangedEvent
    {
        [Token(Token = "0x6011337")]
        [Address(RVA = "0x101EEF0", Offset = "0x101D8F0", VA = "0x18101EEF0", Slot = "105")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011337 token=0x6011337 RVA=0x101EEF0"); }
        [Token(Token = "0x6011338")]
        [Address(RVA = "0x101F010", Offset = "0x101DA10", VA = "0x18101F010", Slot = "106")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011338 token=0x6011338 RVA=0x101F010"); }
    }

    [Token(Token = "0x14000371")]
    public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
    {
        [Token(Token = "0x6011339")]
        [Address(RVA = "0x101F130", Offset = "0x101DB30", VA = "0x18101F130", Slot = "107")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011339 token=0x6011339 RVA=0x101F130"); }
        [Token(Token = "0x601133A")]
        [Address(RVA = "0x101F250", Offset = "0x101DC50", VA = "0x18101F250", Slot = "108")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133A token=0x601133A RVA=0x101F250"); }
    }

    [Token(Token = "0x14000372")]
    public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
    {
        [Token(Token = "0x601133B")]
        [Address(RVA = "0x101F370", Offset = "0x101DD70", VA = "0x18101F370", Slot = "109")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133B token=0x601133B RVA=0x101F370"); }
        [Token(Token = "0x601133C")]
        [Address(RVA = "0x101F490", Offset = "0x101DE90", VA = "0x18101F490", Slot = "110")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133C token=0x601133C RVA=0x101F490"); }
    }

    [Token(Token = "0x14000373")]
    public sealed override event Action<IHealthEffect> HealerDoneEvent
    {
        [Token(Token = "0x601133D")]
        [Address(RVA = "0x101F5B0", Offset = "0x101DFB0", VA = "0x18101F5B0", Slot = "111")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133D token=0x601133D RVA=0x101F5B0"); }
        [Token(Token = "0x601133E")]
        [Address(RVA = "0x101F6D0", Offset = "0x101E0D0", VA = "0x18101F6D0", Slot = "112")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133E token=0x601133E RVA=0x101F6D0"); }
    }

    [Token(Token = "0x14000374")]
    public sealed override event Action<EDamageType> DiedEvent
    {
        [Token(Token = "0x601133F")]
        [Address(RVA = "0x101F7F0", Offset = "0x101E1F0", VA = "0x18101F7F0", Slot = "113")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601133F token=0x601133F RVA=0x101F7F0"); }
        [Token(Token = "0x6011340")]
        [Address(RVA = "0x101F910", Offset = "0x101E310", VA = "0x18101F910", Slot = "114")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011340 token=0x6011340 RVA=0x101F910"); }
    }

    [Token(Token = "0x14000375")]
    public sealed override event Action<Vector3, float, float> BurnEyesEvent
    {
        [Token(Token = "0x6011341")]
        [Address(RVA = "0x101FA30", Offset = "0x101E430", VA = "0x18101FA30", Slot = "115")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011341 token=0x6011341 RVA=0x101FA30"); }
        [Token(Token = "0x6011342")]
        [Address(RVA = "0x101FB50", Offset = "0x101E550", VA = "0x18101FB50", Slot = "116")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011342 token=0x6011342 RVA=0x101FB50"); }
    }

    [Token(Token = "0x6011307")]
    [Address(RVA = "0x101A7E0", Offset = "0x10191E0", VA = "0x18101A7E0")]
    public void HandleSyncPacket(SyncHealthPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011307 token=0x6011307 RVA=0x101A7E0");
    }

    [Token(Token = "0x6011308")]
    [Address(RVA = "0x101B490", Offset = "0x1019E90", VA = "0x18101B490")]
    private void NetworkSyncAddEffect(SyncHealthPacket.SyncAddEffect data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011308 token=0x6011308 RVA=0x101B490");
    }

    [Token(Token = "0x6011309")]
    [Address(RVA = "0x101B4D0", Offset = "0x1019ED0", VA = "0x18101B4D0")]
    private void NetworkSyncRemoveEffect(SyncHealthPacket.SyncRemoveEffect data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011309 token=0x6011309 RVA=0x101B4D0");
    }

    [Token(Token = "0x601130A")]
    [Address(RVA = "0x101B500", Offset = "0x1019F00", VA = "0x18101B500")]
    private void NetworkSyncEffectNextState(SyncHealthPacket.SyncEffectNextState data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130A token=0x601130A RVA=0x101B500");
    }

    [Token(Token = "0x601130B")]
    [Address(RVA = "0x101B540", Offset = "0x1019F40", VA = "0x18101B540")]
    private void NetworkSyncEffectStateTime(SyncHealthPacket.SyncEffectStateTime data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130B token=0x601130B RVA=0x101B540");
    }

    [Token(Token = "0x601130C")]
    [Address(RVA = "0x101B690", Offset = "0x101A090", VA = "0x18101B690")]
    private void NetworkSyncEffectStrength(SyncHealthPacket.SyncEffectStrength data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130C token=0x601130C RVA=0x101B690");
    }

    [Token(Token = "0x601130D")]
    [Address(RVA = "0x101B6D0", Offset = "0x101A0D0", VA = "0x18101B6D0")]
    private void NetworkSyncEffectMedResource(SyncHealthPacket.SyncEffectMedResource data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130D token=0x601130D RVA=0x101B6D0");
    }

    [Token(Token = "0x601130E")]
    [Address(RVA = "0x101B770", Offset = "0x101A170", VA = "0x18101B770")]
    private void NetworkSyncEffectStimulatorBuff(SyncHealthPacket.SyncEffectStimulatorBuff data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130E token=0x601130E RVA=0x101B770");
    }

    [Token(Token = "0x601130F")]
    [Address(RVA = "0x101B830", Offset = "0x101A230", VA = "0x18101B830")]
    private Effect FindEffectById(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601130F token=0x601130F RVA=0x101B830");
    }

    [Token(Token = "0x6011310")]
    [Address(RVA = "0x101BA50", Offset = "0x101A450", VA = "0x18101BA50")]
    private void NetworkSyncIsAlive(SyncHealthPacket.SyncIsAlive data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011310 token=0x6011310 RVA=0x101BA50");
    }

    [Token(Token = "0x6011311")]
    [Address(RVA = "0x101BAD0", Offset = "0x101A4D0", VA = "0x18101BAD0")]
    private void NetworkSyncBodyHealth(SyncHealthPacket.SyncBodyHealth data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011311 token=0x6011311 RVA=0x101BAD0");
    }

    [Token(Token = "0x6011312")]
    [Address(RVA = "0x101BC90", Offset = "0x101A690", VA = "0x18101BC90")]
    private void NetworkSyncEnergy(SyncHealthPacket.SyncHealthFactor data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011312 token=0x6011312 RVA=0x101BC90");
    }

    [Token(Token = "0x6011313")]
    [Address(RVA = "0x101BD10", Offset = "0x101A710", VA = "0x18101BD10")]
    private void NetworkSyncHydration(SyncHealthPacket.SyncHealthFactor data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011313 token=0x6011313 RVA=0x101BD10");
    }

    [Token(Token = "0x6011314")]
    [Address(RVA = "0x101BD90", Offset = "0x101A790", VA = "0x18101BD90")]
    private void NetworkSyncTemperature(SyncHealthPacket.SyncHealthFactor data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011314 token=0x6011314 RVA=0x101BD90");
    }

    [Token(Token = "0x6011315")]
    [Address(RVA = "0x101BE10", Offset = "0x101A810", VA = "0x18101BE10")]
    private void NetworkSyncPoison(SyncHealthPacket.SyncHealthFactor data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011315 token=0x6011315 RVA=0x101BE10");
    }

    [Token(Token = "0x6011316")]
    [Address(RVA = "0x101BEA0", Offset = "0x101A8A0", VA = "0x18101BEA0")]
    private void NetworkSyncDamageCoeff(SyncHealthPacket.SyncDamageCoeff data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011316 token=0x6011316 RVA=0x101BEA0");
    }

    [Token(Token = "0x6011317")]
    [Address(RVA = "0x101BF00", Offset = "0x101A900", VA = "0x18101BF00")]
    private void NetworkSyncStaminaCoeff(SyncHealthPacket.SyncStaminaCoeff data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011317 token=0x6011317 RVA=0x101BF00");
    }

    [Token(Token = "0x6011318")]
    [Address(RVA = "0x101BF20", Offset = "0x101A920", VA = "0x18101BF20")]
    private void NetworkSyncStamina(SyncHealthPacket.SyncHealthFactor data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011318 token=0x6011318 RVA=0x101BF20");
    }

    [Token(Token = "0x6011319")]
    [Address(RVA = "0x101BF70", Offset = "0x101A970", VA = "0x18101BF70")]
    private void NetworkSyncPhysicalState(SyncHealthPacket.SyncPhysicalState data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011319 token=0x6011319 RVA=0x101BF70");
    }

    [Token(Token = "0x601131A")]
    [Address(RVA = "0x101BFF0", Offset = "0x101A9F0", VA = "0x18101BFF0")]
    private void NetworkSyncApplyDamage(SyncHealthPacket.SyncApplyDamage data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131A token=0x601131A RVA=0x101BFF0");
    }

    [Token(Token = "0x601131B")]
    [Address(RVA = "0x101C0E0", Offset = "0x101AAE0", VA = "0x18101C0E0")]
    private void NetworkSyncDestroyedBodyPart(SyncHealthPacket.SyncDestroyedBodyPart data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131B token=0x601131B RVA=0x101C0E0");
    }

    [Token(Token = "0x601131C")]
    [Address(RVA = "0x101C320", Offset = "0x101AD20", VA = "0x18101C320")]
    private void NetworkSyncHealthRates(SyncHealthPacket.SyncHealthRates data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131C token=0x601131C RVA=0x101C320");
    }

    [Token(Token = "0x601131D")]
    [Address(RVA = "0x101C3E0", Offset = "0x101ADE0", VA = "0x18101C3E0")]
    private void NetworkSyncHealerDone(SyncHealthPacket.SyncHealerDone data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131D token=0x601131D RVA=0x101C3E0");
    }

    [Token(Token = "0x601131E")]
    [Address(RVA = "0x101C430", Offset = "0x101AE30", VA = "0x18101C430")]
    private void NetworkSyncBurnEyes(SyncHealthPacket.SyncBurnEyes data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131E token=0x601131E RVA=0x101C430");
    }

    [Token(Token = "0x601131F")]
    [Address(RVA = "0x101C490", Offset = "0x101AE90", VA = "0x18101C490")]
    protected NetworkHealthController(byte[] serializedState, InventoryController inventory, SkillManager skills)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601131F token=0x601131F RVA=0x101C490");
    }

    [Token(Token = "0x6011343")]
    [Address(RVA = "0x101FC70", Offset = "0x101E670", VA = "0x18101FC70", Slot = "131")]
    protected override void ManualEffectUpdate(Effect effect, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011343 token=0x6011343 RVA=0x101FC70");
    }
}
