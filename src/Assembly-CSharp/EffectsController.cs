// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.Effects;
using BSG.CameraEffects;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.GlobalEvents;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.DigitalGlitchStructure;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using RenderStackStructure.ImageEffects.EyeBurnStructure;
using RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000E1C")]
public sealed class EffectsController : MonoBehaviour, IEffectsController
{
    [Token(Token = "0x2000E1D")]
    private abstract class EffectAccumulator
    {
        [Token(Token = "0x400564B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<IHealthEffect> ActiveEffects;

        [Token(Token = "0x400564C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type[] ValidTypes;

        [Token(Token = "0x400564D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float MaxEffectValue;

        [Token(Token = "0x400564E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public bool Enabled;

        [Token(Token = "0x400564F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        protected EffectsController _controller;

        [Token(Token = "0x6006039")]
        [Address(RVA = "0x2014820", Offset = "0x2013220", VA = "0x182014820", Slot = "4")]
        public virtual void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006039 token=0x6006039 RVA=0x2014820");
        }

        [Token(Token = "0x600603A")]
        [Address(RVA = "0x20148F0", Offset = "0x20132F0", VA = "0x1820148F0", Slot = "5")]
        public virtual void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600603A token=0x600603A RVA=0x20148F0");
        }

        [Token(Token = "0x600603B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public virtual void StimulatorBuff(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600603B token=0x600603B RVA=0x6C2000");
        }

        [Token(Token = "0x600603C")]
        [Address(RVA = "0x20149A0", Offset = "0x20133A0", VA = "0x1820149A0", Slot = "7")]
        protected virtual float CurrentAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600603C token=0x600603C RVA=0x20149A0");
        }

        [Token(Token = "0x600603D")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "8")]
        public virtual void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600603D token=0x600603D RVA=0x6C3570");
        }

        [Token(Token = "0x600603E")]
        public abstract void UpdateAmount();

        [Token(Token = "0x600603F")]
        [Address(RVA = "0x2014BD0", Offset = "0x20135D0", VA = "0x182014BD0")]
        protected EffectAccumulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600603F token=0x600603F RVA=0x2014BD0");
        }
    }

    [Token(Token = "0x2000E1E")]
    private interface IForceMaxValueOnStartAccumulator
    {
        [Token(Token = "0x6006040")]
        void ForceMaxValue(IHealthEffect effect);
    }

    [Token(Token = "0x2000E1F")]
    private sealed class CC_FastVignetteAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005650")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_FastVignette _effect;

        [Token(Token = "0x6006041")]
        [Address(RVA = "0x2014C90", Offset = "0x2013690", VA = "0x182014C90")]
        public CC_FastVignetteAccumulator(
            EffectsController effectsController,
            CC_FastVignette cameraEffect,
            float maxEffectValue,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006041 token=0x6006041 RVA=0x2014C90");
        }

        [Token(Token = "0x6006042")]
        [Address(RVA = "0x2014DD0", Offset = "0x20137D0", VA = "0x182014DD0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006042 token=0x6006042 RVA=0x2014DD0");
        }

        [Token(Token = "0x6006043")]
        [Address(RVA = "0x2014F20", Offset = "0x2013920", VA = "0x182014F20", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006043 token=0x6006043 RVA=0x2014F20");
        }
    }

    [Token(Token = "0x2000E20")]
    private sealed class CC_DoubleVisionAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005651")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_DoubleVision _effect;

        [Token(Token = "0x6006044")]
        [Address(RVA = "0x2014C90", Offset = "0x2013690", VA = "0x182014C90")]
        public CC_DoubleVisionAccumulator(
            EffectsController effectsController,
            CC_DoubleVision cameraEffect,
            float maxEffectValue,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006044 token=0x6006044 RVA=0x2014C90");
        }

        [Token(Token = "0x6006045")]
        [Address(RVA = "0x2014F50", Offset = "0x2013950", VA = "0x182014F50", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006045 token=0x6006045 RVA=0x2014F50");
        }

        [Token(Token = "0x6006046")]
        [Address(RVA = "0x2014F20", Offset = "0x2013920", VA = "0x182014F20", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006046 token=0x6006046 RVA=0x2014F20");
        }
    }

    [Token(Token = "0x2000E21")]
    private sealed class CC_HueFocusAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005652")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_HueFocus _effect;

        [Token(Token = "0x6006047")]
        [Address(RVA = "0x2014C90", Offset = "0x2013690", VA = "0x182014C90")]
        public CC_HueFocusAccumulator(
            EffectsController effectsController,
            CC_HueFocus cameraEffect,
            float maxEffectValue,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006047 token=0x6006047 RVA=0x2014C90");
        }

        [Token(Token = "0x6006048")]
        [Address(RVA = "0x2014FA0", Offset = "0x20139A0", VA = "0x182014FA0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006048 token=0x6006048 RVA=0x2014FA0");
        }

        [Token(Token = "0x6006049")]
        [Address(RVA = "0x1E4C180", Offset = "0x1E4AB80", VA = "0x181E4C180", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006049 token=0x6006049 RVA=0x1E4C180");
        }
    }

    [Token(Token = "0x2000E22")]
    private sealed class CC_RadialBlurAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005653")]
        private const int SIN_PERIOD = 3;

        [Token(Token = "0x4005654")]
        private const int COS_PERIOD = 7;

        [Token(Token = "0x4005655")]
        private const float AMPLITUDE = 0.2f;

        [Token(Token = "0x4005656")]
        private const float NOISE_BORDER = 2f;

        [Token(Token = "0x4005657")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly CC_RadialBlur _effect;

        [Token(Token = "0x4005658")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _painStrength;

        [Token(Token = "0x4005659")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private bool ForceActivePainSources__BackingField;

        [Token(Token = "0x400565A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Vector2 StrengthRange;

        [Token(Token = "0x17000EF0")]
        public bool ForceActivePainSources
        {
            [Token(Token = "0x600604A")]
            [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600604A nativeRVA=0xBD7B00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ForceActivePainSources__BackingField;
            }
            [Token(Token = "0x600604B")]
            [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x0600604B nativeRVA=0xC1C790.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ForceActivePainSources__BackingField = value;
            }
        }

        [Token(Token = "0x600604C")]
        [Address(RVA = "0x2014FF0", Offset = "0x20139F0", VA = "0x182014FF0")]
        public CC_RadialBlurAccumulator(EffectsController controller, CC_RadialBlur effect, float maxValue, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600604C token=0x600604C RVA=0x2014FF0");
        }

        [Token(Token = "0x600604D")]
        [Address(RVA = "0x2015180", Offset = "0x2013B80", VA = "0x182015180", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600604D token=0x600604D RVA=0x2015180");
        }

        [Token(Token = "0x600604E")]
        [Address(RVA = "0x20155F0", Offset = "0x2013FF0", VA = "0x1820155F0", Slot = "7")]
        protected override float CurrentAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600604E token=0x600604E RVA=0x20155F0");
        }

        [Token(Token = "0x600604F")]
        [Address(RVA = "0x20157F0", Offset = "0x20141F0", VA = "0x1820157F0", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600604F token=0x600604F RVA=0x20157F0");
        }
    }

    [Token(Token = "0x2000E23")]
    private sealed class CC_SharpenAccumulator : EffectAccumulator
    {
        [Token(Token = "0x400565B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_Sharpen _effect;

        [Token(Token = "0x400565C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _defaultSharpenStrength;

        [Token(Token = "0x400565D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private bool _isSubscribed;

        [Token(Token = "0x6006050")]
        [Address(RVA = "0x2015870", Offset = "0x2014270", VA = "0x182015870")]
        public CC_SharpenAccumulator(
            EffectsController effectsController,
            CC_Sharpen cameraEffect,
            float maxEffectValue,
            float durationTime,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006050 token=0x6006050 RVA=0x2015870");
        }

        [Token(Token = "0x6006051")]
        [Address(RVA = "0x20159D0", Offset = "0x20143D0", VA = "0x1820159D0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006051 token=0x6006051 RVA=0x20159D0");
        }

        [Token(Token = "0x6006052")]
        [Address(RVA = "0x2015A80", Offset = "0x2014480", VA = "0x182015A80")]
        public void ChangeDefaultSharpenValue(float defaultValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006052 token=0x6006052 RVA=0x2015A80");
        }
    }

    [Token(Token = "0x2000E24")]
    private sealed class FrostbiteAccumulator : EffectAccumulator
    {
        [Token(Token = "0x400565E")]
        private const float MIN_VALUE = 0.325f;

        [Token(Token = "0x400565F")]
        private const float MAX_VALUE = 1f;

        [Token(Token = "0x4005660")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly FrostbiteEffect _effect;

        [Token(Token = "0x4005661")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool _restore;

        [Token(Token = "0x6006053")]
        [Address(RVA = "0x2015AA0", Offset = "0x20144A0", VA = "0x182015AA0")]
        public FrostbiteAccumulator(EffectsController controller, FrostbiteEffect effect, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006053 token=0x6006053 RVA=0x2015AA0");
        }

        [Token(Token = "0x6006054")]
        [Address(RVA = "0x2015CE0", Offset = "0x20146E0", VA = "0x182015CE0", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006054 token=0x6006054 RVA=0x2015CE0");
        }

        [Token(Token = "0x6006055")]
        [Address(RVA = "0x2015DD0", Offset = "0x20147D0", VA = "0x182015DD0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006055 token=0x6006055 RVA=0x2015DD0");
        }

        [Token(Token = "0x6006056")]
        [Address(RVA = "0x2015E90", Offset = "0x2014890", VA = "0x182015E90")]
        private void UpdateMaxEffectValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006056 token=0x6006056 RVA=0x2015E90");
        }

        [Token(Token = "0x6006057")]
        [Address(RVA = "0x2015FB0", Offset = "0x20149B0", VA = "0x182015FB0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006057 token=0x6006057 RVA=0x2015FB0");
        }
    }

    [Token(Token = "0x2000E25")]
    private sealed class TearGasAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005662")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly Dictionary<Type, float> _strengthPerEffect;

        [Token(Token = "0x4005663")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly TearsEffect _effect;

        [Token(Token = "0x4005664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly HearingEffect _hearingEffect;

        [Token(Token = "0x4005665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _hasStrongActive;

        [Token(Token = "0x6006058")]
        [Address(RVA = "0x20161A0", Offset = "0x2014BA0", VA = "0x1820161A0")]
        public TearGasAccumulator(EffectsController controller, TearsEffect effect, HearingEffect hearingEffect, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006058 token=0x6006058 RVA=0x20161A0");
        }

        [Token(Token = "0x6006059")]
        [Address(RVA = "0x2016430", Offset = "0x2014E30", VA = "0x182016430", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006059 token=0x6006059 RVA=0x2016430");
        }

        [Token(Token = "0x600605A")]
        [Address(RVA = "0x20165D0", Offset = "0x2014FD0", VA = "0x1820165D0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605A token=0x600605A RVA=0x20165D0");
        }

        [Token(Token = "0x600605B")]
        [Address(RVA = "0x2016650", Offset = "0x2015050", VA = "0x182016650", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605B token=0x600605B RVA=0x2016650");
        }

        [Token(Token = "0x600605C")]
        [Address(RVA = "0x2016850", Offset = "0x2015250", VA = "0x182016850")]
        private void UpdateMaxEffectValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605C token=0x600605C RVA=0x2016850");
        }

        [Token(Token = "0x600605D")]
        [Address(RVA = "0x2016B50", Offset = "0x2015550", VA = "0x182016B50")]
        private bool HasStrongEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605D token=0x600605D RVA=0x2016B50");
        }

        [Token(Token = "0x600605E")]
        [Address(RVA = "0x2016D60", Offset = "0x2015760", VA = "0x182016D60")]
        private void RefreshHearingDebuff()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605E token=0x600605E RVA=0x2016D60");
        }

        [Token(Token = "0x600605F")]
        [Address(RVA = "0x2016DE0", Offset = "0x20157E0", VA = "0x182016DE0")]
        static TearGasAccumulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600605F token=0x600605F RVA=0x2016DE0");
        }
    }

    [Token(Token = "0x2000E26")]
    private sealed class ContusionHearingAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005666")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly TinnitusHearingEffect _hearingEffect;

        [Token(Token = "0x6006060")]
        [Address(RVA = "0x2016FF0", Offset = "0x20159F0", VA = "0x182016FF0")]
        public ContusionHearingAccumulator(EffectsController controller, TinnitusHearingEffect hearingEffect, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006060 token=0x6006060 RVA=0x2016FF0");
        }

        [Token(Token = "0x6006061")]
        [Address(RVA = "0x2017120", Offset = "0x2015B20", VA = "0x182017120", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006061 token=0x6006061 RVA=0x2017120");
        }

        [Token(Token = "0x6006062")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006062 token=0x6006062 RVA=0x6C2000");
        }

        [Token(Token = "0x6006063")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006063 token=0x6006063 RVA=0x6C2000");
        }

        [Token(Token = "0x6006064")]
        [Address(RVA = "0x2017350", Offset = "0x2015D50", VA = "0x182017350")]
        private bool HasHeadphones()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006064 token=0x6006064 RVA=0x2017350");
        }
    }

    [Token(Token = "0x2000E27")]
    private sealed class DesaturateMaskAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005667")]
        private const float MAX_VALUE = 1f;

        [Token(Token = "0x4005668")]
        private const float STANDARD_VALUE = 0f;

        [Token(Token = "0x4005669")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly CC_Sharpen _cameraEffect;

        [Token(Token = "0x400566A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _desaturateRadius;

        [Token(Token = "0x400566B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _minDesaturateRadius;

        [Token(Token = "0x400566C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _maxDesaturateRadius;

        [Token(Token = "0x400566D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private bool _restoreDesaturateMask;

        [Token(Token = "0x6006065")]
        [Address(RVA = "0x2017470", Offset = "0x2015E70", VA = "0x182017470")]
        public DesaturateMaskAccumulator(EffectsController effectsController, CC_Sharpen cameraEffect, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006065 token=0x6006065 RVA=0x2017470");
        }

        [Token(Token = "0x6006066")]
        [Address(RVA = "0x20175C0", Offset = "0x2015FC0", VA = "0x1820175C0", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006066 token=0x6006066 RVA=0x20175C0");
        }

        [Token(Token = "0x6006067")]
        [Address(RVA = "0x20176A0", Offset = "0x20160A0", VA = "0x1820176A0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006067 token=0x6006067 RVA=0x20176A0");
        }

        [Token(Token = "0x6006068")]
        [Address(RVA = "0x2017760", Offset = "0x2016160", VA = "0x182017760")]
        private void UpdateMaxEffectValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006068 token=0x6006068 RVA=0x2017760");
        }

        [Token(Token = "0x6006069")]
        [Address(RVA = "0x2017920", Offset = "0x2016320", VA = "0x182017920", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006069 token=0x6006069 RVA=0x2017920");
        }

        [Token(Token = "0x600606A")]
        [Address(RVA = "0x2017B30", Offset = "0x2016530", VA = "0x182017B30")]
        private void UpdateDesaturate(bool desaturateProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606A token=0x600606A RVA=0x2017B30");
        }

        [Token(Token = "0x600606B")]
        [Address(RVA = "0x2017CD0", Offset = "0x20166D0", VA = "0x182017CD0")]
        private void UpdateDesaturateRadius(bool desaturateProvider)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606B token=0x600606B RVA=0x2017CD0");
        }
    }

    [Token(Token = "0x2000E28")]
    private sealed class DesaturateAccumulator : EffectAccumulator
    {
        [Serializable]
        [Token(Token = "0x2000E29")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4005671")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4005672")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<IHealthEffect, float> _003C_003E9__7_0;

            [Token(Token = "0x6006074")]
            [Address(RVA = "0x2018920", Offset = "0x2017320", VA = "0x182018920")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006074 token=0x6006074 RVA=0x2018920");
            }

            [Token(Token = "0x6006075")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006075 token=0x6006075 RVA=0x6C2000");
            }

            [Token(Token = "0x6006076")]
            [Address(RVA = "0x20189C0", Offset = "0x20173C0", VA = "0x1820189C0")]
            internal float _003CUpdateMaxEffectValue_003Eb__7_0(IHealthEffect x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006076 token=0x6006076 RVA=0x20189C0");
            }
        }

        [Token(Token = "0x400566E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly Dictionary<Type, float> _effectMaxValues;

        [Token(Token = "0x400566F")]
        private const float STANDARD_VALUE = 0f;

        [Token(Token = "0x4005670")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly CC_Sharpen _cameraEffect;

        [Token(Token = "0x600606C")]
        [Address(RVA = "0x2017E80", Offset = "0x2016880", VA = "0x182017E80")]
        private static bool IsValidEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606C token=0x600606C RVA=0x2017E80");
        }

        [Token(Token = "0x600606D")]
        [Address(RVA = "0x2017F60", Offset = "0x2016960", VA = "0x182017F60")]
        public DesaturateAccumulator(EffectsController effectsController, CC_Sharpen cameraEffect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606D token=0x600606D RVA=0x2017F60");
        }

        [Token(Token = "0x600606E")]
        [Address(RVA = "0x2018050", Offset = "0x2016A50", VA = "0x182018050", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606E token=0x600606E RVA=0x2018050");
        }

        [Token(Token = "0x600606F")]
        [Address(RVA = "0x20181A0", Offset = "0x2016BA0", VA = "0x1820181A0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600606F token=0x600606F RVA=0x20181A0");
        }

        [Token(Token = "0x6006070")]
        [Address(RVA = "0x2018260", Offset = "0x2016C60", VA = "0x182018260")]
        private void UpdateMaxEffectValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006070 token=0x6006070 RVA=0x2018260");
        }

        [Token(Token = "0x6006071")]
        [Address(RVA = "0x2018410", Offset = "0x2016E10", VA = "0x182018410", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006071 token=0x6006071 RVA=0x2018410");
        }

        [Token(Token = "0x6006072")]
        [Address(RVA = "0x2018420", Offset = "0x2016E20", VA = "0x182018420")]
        private void UpdateDesaturate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006072 token=0x6006072 RVA=0x2018420");
        }

        [Token(Token = "0x6006073")]
        [Address(RVA = "0x2018690", Offset = "0x2017090", VA = "0x182018690")]
        static DesaturateAccumulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006073 token=0x6006073 RVA=0x2018690");
        }
    }

    [Token(Token = "0x2000E2A")]
    private sealed class CC_BlendAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005673")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_Blend _effect;

        [Token(Token = "0x4005674")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _startTime;

        [Token(Token = "0x4005675")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _inTime;

        [Token(Token = "0x4005676")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _fade;

        [Token(Token = "0x4005677")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _amount;

        [Token(Token = "0x6006077")]
        [Address(RVA = "0x2014C90", Offset = "0x2013690", VA = "0x182014C90")]
        public CC_BlendAccumulator(EffectsController effectsController, CC_Blend cameraEffect, float maxEffectValue, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006077 token=0x6006077 RVA=0x2014C90");
        }

        [Token(Token = "0x6006078")]
        [Address(RVA = "0x2018A80", Offset = "0x2017480", VA = "0x182018A80", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006078 token=0x6006078 RVA=0x2018A80");
        }

        [Token(Token = "0x6006079")]
        [Address(RVA = "0x2018C10", Offset = "0x2017610", VA = "0x182018C10", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006079 token=0x6006079 RVA=0x2018C10");
        }

        [Token(Token = "0x600607A")]
        [Address(RVA = "0x2018D80", Offset = "0x2017780", VA = "0x182018D80", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607A token=0x600607A RVA=0x2018D80");
        }

        [Token(Token = "0x600607B")]
        [Address(RVA = "0x2018EE0", Offset = "0x20178E0", VA = "0x182018EE0", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607B token=0x600607B RVA=0x2018EE0");
        }
    }

    [Token(Token = "0x2000E2B")]
    private sealed class FlashAccumulator : EffectAccumulator
    {
        [Token(Token = "0x4005678")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private GrenadeFlashScreenEffect _screenEffect;

        [Token(Token = "0x4005679")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<IHealthEffect> _indoorEffects;

        [Token(Token = "0x600607C")]
        [Address(RVA = "0x2018F20", Offset = "0x2017920", VA = "0x182018F20")]
        public FlashAccumulator(EffectsController effectsController, GrenadeFlashScreenEffect screenScreenEffect, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607C token=0x600607C RVA=0x2018F20");
        }

        [Token(Token = "0x600607D")]
        [Address(RVA = "0x2019110", Offset = "0x2017B10", VA = "0x182019110", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607D token=0x600607D RVA=0x2019110");
        }

        [Token(Token = "0x600607E")]
        [Address(RVA = "0x20192D0", Offset = "0x2017CD0", VA = "0x1820192D0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607E token=0x600607E RVA=0x20192D0");
        }

        [Token(Token = "0x600607F")]
        [Address(RVA = "0x2014F20", Offset = "0x2013920", VA = "0x182014F20", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600607F token=0x600607F RVA=0x2014F20");
        }

        [Token(Token = "0x6006080")]
        [Address(RVA = "0x20193E0", Offset = "0x2017DE0", VA = "0x1820193E0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006080 token=0x6006080 RVA=0x20193E0");
        }

        [Token(Token = "0x6006081")]
        [Address(RVA = "0x2019510", Offset = "0x2017F10", VA = "0x182019510")]
        [CompilerGenerated]
        private float _003CUpdateAmount_003Eb__6_0(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006081 token=0x6006081 RVA=0x2019510");
        }
    }

    [Token(Token = "0x2000E2C")]
    private sealed class FOV_Accumulator : EffectAccumulator
    {
        [Token(Token = "0x400567A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _cosPeriod;

        [Token(Token = "0x400567B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _sinPeriod;

        [Token(Token = "0x400567C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _startTime;

        [Token(Token = "0x6006082")]
        [Address(RVA = "0x20195C0", Offset = "0x2017FC0", VA = "0x1820195C0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006082 token=0x6006082 RVA=0x20195C0");
        }

        [Token(Token = "0x6006083")]
        [Address(RVA = "0x2019770", Offset = "0x2018170", VA = "0x182019770")]
        public FOV_Accumulator(EffectsController effectsController, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006083 token=0x6006083 RVA=0x2019770");
        }

        [Token(Token = "0x6006084")]
        [Address(RVA = "0x2019860", Offset = "0x2018260", VA = "0x182019860", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006084 token=0x6006084 RVA=0x2019860");
        }
    }

    [Token(Token = "0x2000E2D")]
    private sealed class CC_WiggleAccumulator : EffectAccumulator
    {
        [Serializable]
        [Token(Token = "0x2000E2E")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4005683")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4005684")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<IHealthEffect, bool> _003C_003E9__10_0;

            [Token(Token = "0x4005685")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<IStimulatorBuff, float> _003C_003E9__10_3;

            [Token(Token = "0x4005686")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public static Func<IStimulatorBuff, float> _003C_003E9__10_4;

            [Token(Token = "0x4005687")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public static Func<IStimulatorBuff, float> _003C_003E9__13_0;

            [Token(Token = "0x600608F")]
            [Address(RVA = "0x201AD40", Offset = "0x2019740", VA = "0x18201AD40")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608F token=0x600608F RVA=0x201AD40");
            }

            [Token(Token = "0x6006090")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006090 token=0x6006090 RVA=0x6C2000");
            }

            [Token(Token = "0x6006091")]
            [Address(RVA = "0x201ADE0", Offset = "0x20197E0", VA = "0x18201ADE0")]
            internal bool _003CUpdateScaleAndSpeed_003Eb__10_0(IHealthEffect e)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006091 token=0x6006091 RVA=0x201ADE0");
            }

            [Token(Token = "0x6006092")]
            [Address(RVA = "0x201AE30", Offset = "0x2019830", VA = "0x18201AE30")]
            internal float _003CUpdateScaleAndSpeed_003Eb__10_3(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006092 token=0x6006092 RVA=0x201AE30");
            }

            [Token(Token = "0x6006093")]
            [Address(RVA = "0x201AE80", Offset = "0x2019880", VA = "0x18201AE80")]
            internal float _003CUpdateScaleAndSpeed_003Eb__10_4(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006093 token=0x6006093 RVA=0x201AE80");
            }

            [Token(Token = "0x6006094")]
            [Address(RVA = "0x201AED0", Offset = "0x20198D0", VA = "0x18201AED0")]
            internal float _003CCurrentAmount_003Eb__13_0(IStimulatorBuff buff)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006094 token=0x6006094 RVA=0x201AED0");
            }
        }

        [Token(Token = "0x400567D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CC_Wiggle _effect;

        [Token(Token = "0x400567E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _maxSpeed;

        [Token(Token = "0x400567F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _maxScale;

        [Token(Token = "0x4005680")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private List<IStimulatorBuff> _stimulatorBuffs;

        [Token(Token = "0x4005681")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Dictionary<Type, float> _effectsSpeed;

        [Token(Token = "0x4005682")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Dictionary<Type, float> _effectsScale;

        [Token(Token = "0x6006085")]
        [Address(RVA = "0x2019900", Offset = "0x2018300", VA = "0x182019900")]
        public CC_WiggleAccumulator(EffectsController effectsController, CC_Wiggle cameraEffect, float maxEffectValue, params Type[] types)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006085 token=0x6006085 RVA=0x2019900");
        }

        [Token(Token = "0x6006086")]
        [Address(RVA = "0x2019F20", Offset = "0x2018920", VA = "0x182019F20", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006086 token=0x6006086 RVA=0x2019F20");
        }

        [Token(Token = "0x6006087")]
        [Address(RVA = "0x201A010", Offset = "0x2018A10", VA = "0x18201A010", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006087 token=0x6006087 RVA=0x201A010");
        }

        [Token(Token = "0x6006088")]
        [Address(RVA = "0x201A0D0", Offset = "0x2018AD0", VA = "0x18201A0D0", Slot = "6")]
        public override void StimulatorBuff(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006088 token=0x6006088 RVA=0x201A0D0");
        }

        [Token(Token = "0x6006089")]
        [Address(RVA = "0x201A200", Offset = "0x2018C00", VA = "0x18201A200")]
        private void UpdateScaleAndSpeed()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006089 token=0x6006089 RVA=0x201A200");
        }

        [Token(Token = "0x600608A")]
        [Address(RVA = "0x201A8D0", Offset = "0x20192D0", VA = "0x18201A8D0", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608A token=0x600608A RVA=0x201A8D0");
        }

        [Token(Token = "0x600608B")]
        [Address(RVA = "0x2014F20", Offset = "0x2013920", VA = "0x182014F20", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608B token=0x600608B RVA=0x2014F20");
        }

        [Token(Token = "0x600608C")]
        [Address(RVA = "0x201AA80", Offset = "0x2019480", VA = "0x18201AA80", Slot = "7")]
        protected override float CurrentAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608C token=0x600608C RVA=0x201AA80");
        }

        [Token(Token = "0x600608D")]
        [Address(RVA = "0x201AC20", Offset = "0x2019620", VA = "0x18201AC20")]
        [CompilerGenerated]
        private float _003CUpdateScaleAndSpeed_003Eb__10_1(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608D token=0x600608D RVA=0x201AC20");
        }

        [Token(Token = "0x600608E")]
        [Address(RVA = "0x201ACB0", Offset = "0x20196B0", VA = "0x18201ACB0")]
        [CompilerGenerated]
        private float _003CUpdateScaleAndSpeed_003Eb__10_2(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600608E token=0x600608E RVA=0x201ACB0");
        }
    }

    [Token(Token = "0x2000E2F")]
    private sealed class MotionBlurAccumulator : EffectAccumulator
    {
        [Serializable]
        [Token(Token = "0x2000E30")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400568C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400568D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<IStimulatorBuff, float> _003C_003E9__5_0;

            [Token(Token = "0x400568E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<IStimulatorBuff, float> _003C_003E9__10_0;

            [Token(Token = "0x600609D")]
            [Address(RVA = "0x201BDD0", Offset = "0x201A7D0", VA = "0x18201BDD0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609D token=0x600609D RVA=0x201BDD0");
            }

            [Token(Token = "0x600609E")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609E token=0x600609E RVA=0x6C2000");
            }

            [Token(Token = "0x600609F")]
            [Address(RVA = "0x201BE70", Offset = "0x201A870", VA = "0x18201BE70")]
            internal float _003CCurrentAmount_003Eb__5_0(IStimulatorBuff buff)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609F token=0x600609F RVA=0x201BE70");
            }

            [Token(Token = "0x60060A0")]
            [Address(RVA = "0x201BEC0", Offset = "0x201A8C0", VA = "0x18201BEC0")]
            internal float _003CUpdateGoalValue_003Eb__10_0(IStimulatorBuff b)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A0 token=0x60060A0 RVA=0x201BEC0");
            }
        }

        [Token(Token = "0x4005688")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private MotionBlur _effect;

        [Token(Token = "0x4005689")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Dictionary<Type, float> _effectsAmount;

        [Token(Token = "0x400568A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _goalMaxValue;

        [Token(Token = "0x400568B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<IStimulatorBuff> _stimulatorBuffs;

        [Token(Token = "0x6006095")]
        [Address(RVA = "0x201AF20", Offset = "0x2019920", VA = "0x18201AF20")]
        public MotionBlurAccumulator(
            EffectsController effectsController,
            MotionBlur cameraEffect,
            float maxEffectValue,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006095 token=0x6006095 RVA=0x201AF20");
        }

        [Token(Token = "0x6006096")]
        [Address(RVA = "0x201B360", Offset = "0x2019D60", VA = "0x18201B360", Slot = "7")]
        protected override float CurrentAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006096 token=0x6006096 RVA=0x201B360");
        }

        [Token(Token = "0x6006097")]
        [Address(RVA = "0x201B500", Offset = "0x2019F00", VA = "0x18201B500", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006097 token=0x6006097 RVA=0x201B500");
        }

        [Token(Token = "0x6006098")]
        [Address(RVA = "0x201B5F0", Offset = "0x2019FF0", VA = "0x18201B5F0", Slot = "4")]
        public override void AddEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006098 token=0x6006098 RVA=0x201B5F0");
        }

        [Token(Token = "0x6006099")]
        [Address(RVA = "0x201B6C0", Offset = "0x201A0C0", VA = "0x18201B6C0", Slot = "5")]
        public override void DeleteEffect(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006099 token=0x6006099 RVA=0x201B6C0");
        }

        [Token(Token = "0x600609A")]
        [Address(RVA = "0x201B780", Offset = "0x201A180", VA = "0x18201B780", Slot = "6")]
        public override void StimulatorBuff(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609A token=0x600609A RVA=0x201B780");
        }

        [Token(Token = "0x600609B")]
        [Address(RVA = "0x201B8B0", Offset = "0x201A2B0", VA = "0x18201B8B0")]
        private void UpdateGoalValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609B token=0x600609B RVA=0x201B8B0");
        }

        [Token(Token = "0x600609C")]
        [Address(RVA = "0x2014F20", Offset = "0x2013920", VA = "0x182014F20", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600609C token=0x600609C RVA=0x2014F20");
        }
    }

    [Token(Token = "0x2000E31")]
    private sealed class ZombieInfection_Accumulator : EffectAccumulator, IForceMaxValueOnStartAccumulator
    {
        [Token(Token = "0x400568F")]
        private const float FORCE_APPLY_FADE_TIME = 1f;

        [Token(Token = "0x4005690")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly InfectionEffect _cameraEffect;

        [Token(Token = "0x4005691")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly HearingEffect _hearingEffect;

        [Token(Token = "0x4005692")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private readonly float _maxTime;

        [Token(Token = "0x4005693")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private bool _isMaxValue;

        [Token(Token = "0x4005694")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _timePassed;

        [Token(Token = "0x60060A1")]
        [Address(RVA = "0x201BF10", Offset = "0x201A910", VA = "0x18201BF10")]
        public ZombieInfection_Accumulator(
            EffectsController effectsController,
            InfectionEffect cameraEffect,
            ZombieInfectionHearingEffect hearingEffect,
            params Type[] types
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A1 token=0x60060A1 RVA=0x201BF10");
        }

        [Token(Token = "0x60060A2")]
        [Address(RVA = "0x201C140", Offset = "0x201AB40", VA = "0x18201C140", Slot = "9")]
        public override void UpdateAmount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A2 token=0x60060A2 RVA=0x201C140");
        }

        [Token(Token = "0x60060A3")]
        [Address(RVA = "0x201C1E0", Offset = "0x201ABE0", VA = "0x18201C1E0", Slot = "8")]
        public override void Toggle(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A3 token=0x60060A3 RVA=0x201C1E0");
        }

        [Token(Token = "0x60060A4")]
        [Address(RVA = "0x201C260", Offset = "0x201AC60", VA = "0x18201C260", Slot = "10")]
        public void ForceMaxValue(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A4 token=0x60060A4 RVA=0x201C260");
        }
    }

    [Token(Token = "0x2000E32")]
    [CompilerGenerated]
    private sealed class _003CUpdateRadialBlur_003Ed__134 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4005695")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4005696")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4005697")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EffectsController _003C_003E4__this;

        [Token(Token = "0x4005698")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isActive;

        [Token(Token = "0x4005699")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float strengthFrom;

        [Token(Token = "0x400569A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float strengthTo;

        [Token(Token = "0x400569B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public float residueTime;

        [Token(Token = "0x400569C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public float targetStrength;

        [Token(Token = "0x400569D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _003CcurrentStrength_003E5__2;

        [Token(Token = "0x400569E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003Ct_003E5__3;

        [Token(Token = "0x17000EF1")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60060A8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A8 token=0x60060A8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000EF2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60060AA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060AA token=0x60060AA RVA=0x765DD0"); }
        }

        [Token(Token = "0x60060A5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUpdateRadialBlur_003Ed__134(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A5 token=0x60060A5 RVA=0x6C2010");
        }

        [Token(Token = "0x60060A6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A6 token=0x60060A6 RVA=0x6C2000");
        }

        [Token(Token = "0x60060A7")]
        [Address(RVA = "0x201C350", Offset = "0x201AD50", VA = "0x18201C350", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A7 token=0x60060A7 RVA=0x201C350");
        }

        [Token(Token = "0x60060A9")]
        [Address(RVA = "0x201C5D0", Offset = "0x201AFD0", VA = "0x18201C5D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060A9 token=0x60060A9 RVA=0x201C5D0");
        }
    }

    [Token(Token = "0x400560F")]
    private const float DEFAULT_FOCAL_LENGTH = 5.2f;

    [Token(Token = "0x4005610")]
    private const float MED_KIT_EFFECT_DURATION = 15f;

    [Token(Token = "0x4005611")]
    private const float AIM_PUNCH_COEFFICIENT = 11.5f;

    [Token(Token = "0x4005612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _effectsPrefab;

    [Token(Token = "0x4005613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    public AnimationCurve FastVineteFlicker;

    [Token(Token = "0x4005614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private IRainScreenDrops RainScreenDrops__BackingField;

    [Token(Token = "0x4005615")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly IWettingController WettingController__BackingField;

    [Token(Token = "0x4005616")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly IRainCondensatorController RainCondensatorController__BackingField;

    [Token(Token = "0x4005617")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly IRainController RainController__BackingField;

    [Token(Token = "0x4005618")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly IRainfallController RainfallController__BackingField;

    [Token(Token = "0x4005619")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private IScreenWater ScreenWaterController__BackingField;

    [Token(Token = "0x400561A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private IDepthOfField DepthOfFieldController__BackingField;

    [Token(Token = "0x400561B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private IAutoexposure AutoexposureController__BackingField;

    [Token(Token = "0x400561C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn EyeBurn__BackingField;

    [Token(Token = "0x400561D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly DoubleVision DoubleVision__BackingField;

    [Token(Token = "0x400561E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect GrenadeFlash__BackingField;

    [Token(Token = "0x400561F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch DigitalGlitch__BackingField;

    [Token(Token = "0x4005620")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly Desaturate Desaturate__BackingField;

    [Token(Token = "0x4005621")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private bool IsCameraUnderRain__BackingField;

    [Token(Token = "0x4005622")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private CC_FastVignette _vignette;

    [Token(Token = "0x4005623")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private CC_DoubleVision _doubleVision;

    [Token(Token = "0x4005624")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private CC_HueFocus _hueFocus;

    [Token(Token = "0x4005625")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private CC_RadialBlur _radialBlur;

    [Token(Token = "0x4005626")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private CC_Sharpen _sharpen;

    [Token(Token = "0x4005627")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private CC_Blend _lowhHealthBlend;

    [Token(Token = "0x4005628")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private CC_Blend _bloodlossBlend;

    [Token(Token = "0x4005629")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private CC_Wiggle _wiggle;

    [Token(Token = "0x400562A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private MotionBlur _motionBluer;

    [Token(Token = "0x400562B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private BloodOnScreen _bloodOnScreen;

    [Token(Token = "0x400562C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private GrenadeFlashScreenEffect _grenadeFlash;

    [Token(Token = "0x400562D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private EyeBurn _eyeBurn;

    [Token(Token = "0x400562E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private FastBlur _blur;

    [Token(Token = "0x400562F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private readonly List<EffectAccumulator> _effectAccumulators;

    [Token(Token = "0x4005630")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private CC_SharpenAccumulator _sharpenAccumulator;

    [Token(Token = "0x4005631")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private CC_RadialBlurAccumulator _radialBlurAccumulator;

    [Token(Token = "0x4005632")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private ChromaticAberration _chromaticAberration;

    [Token(Token = "0x4005633")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private ThermalVision _thermalVision;

    [Token(Token = "0x4005634")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private FrostbiteEffect _frostbiteEffect;

    [Token(Token = "0x4005635")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private TearsEffect _tearsEffect;

    [Token(Token = "0x4005636")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private IWaterController WaterController__BackingField;

    [Token(Token = "0x4005637")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private INightVision NightVision__BackingField;

    [Token(Token = "0x4005638")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private IThermalVision ThermalVision__BackingField;

    [Token(Token = "0x4005639")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private IVisorEffect VisorEffect__BackingField;

    [Token(Token = "0x400563A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private IHysteresisFilter VisorSwitcher__BackingField;

    [Token(Token = "0x400563B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private IMeshHighlighter MeshHighlighter__BackingField;

    [Token(Token = "0x400563C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private IFaceCoverMaskEffect FaceCoverMask__BackingField;

    [Token(Token = "0x400563D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private readonly IPrecipitation Precipitation__BackingField;

    [Token(Token = "0x400563E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private float _maxRadialBlur;

    [Token(Token = "0x400563F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x184")]
    private float _maxRedScreen;

    [Token(Token = "0x4005640")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private float _maxDoubleScreen;

    [Token(Token = "0x4005641")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18C")]
    private float _maxVinieteDarkness;

    [Token(Token = "0x4005642")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private float _maxWiggleScale;

    [Token(Token = "0x4005643")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x194")]
    private float _maxMotionBlur;

    [Token(Token = "0x4005644")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private float _maxSharpen;

    [Token(Token = "0x4005645")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private DeathFade _deathFade;

    [Token(Token = "0x4005646")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Player player;

    [Token(Token = "0x4005647")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Action _sharpenBinding;

    [Token(Token = "0x4005648")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4005649")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private readonly Dictionary<Type, HearingEffect> _hearingEffects;

    [Token(Token = "0x400564A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly MaterialType[] SpecialSoundEffects;

    [Token(Token = "0x17000ED9")]
    public IRainScreenDrops RainScreenDrops
    {
        [Token(Token = "0x6005FF3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF3 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainScreenDrops__BackingField;
        }
        [Token(Token = "0x6005FF4")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FF4 token=0x6005FF4 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000EDA")]
    public IWettingController WettingController
    {
        [Token(Token = "0x6005FF5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF5 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WettingController__BackingField;
        }
    }

    [Token(Token = "0x17000EDB")]
    public IRainCondensatorController RainCondensatorController
    {
        [Token(Token = "0x6005FF6")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF6 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainCondensatorController__BackingField;
        }
    }

    [Token(Token = "0x17000EDC")]
    public IRainController RainController
    {
        [Token(Token = "0x6005FF7")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF7 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainController__BackingField;
        }
    }

    [Token(Token = "0x17000EDD")]
    public IRainfallController RainfallController
    {
        [Token(Token = "0x6005FF8")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF8 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainfallController__BackingField;
        }
    }

    [Token(Token = "0x17000EDE")]
    public IScreenWater ScreenWaterController
    {
        [Token(Token = "0x6005FF9")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FF9 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScreenWaterController__BackingField;
        }
        [Token(Token = "0x6005FFA")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FFA token=0x6005FFA RVA=0x722760"); }
    }

    [Token(Token = "0x17000EDF")]
    public IDepthOfField DepthOfFieldController
    {
        [Token(Token = "0x6005FFB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FFB nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DepthOfFieldController__BackingField;
        }
        [Token(Token = "0x6005FFC")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FFC token=0x6005FFC RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000EE0")]
    public IAutoexposure AutoexposureController
    {
        [Token(Token = "0x6005FFD")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FFD nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AutoexposureController__BackingField;
        }
        [Token(Token = "0x6005FFE")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FFE token=0x6005FFE RVA=0x722840"); }
    }

    [Token(Token = "0x17000EE1")]
    public RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn EyeBurn
    {
        [Token(Token = "0x6005FFF")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005FFF nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EyeBurn__BackingField;
        }
    }

    [Token(Token = "0x17000EE2")]
    public DoubleVision DoubleVision
    {
        [Token(Token = "0x6006000")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006000 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DoubleVision__BackingField;
        }
    }

    [Token(Token = "0x17000EE3")]
    public RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect GrenadeFlash
    {
        [Token(Token = "0x6006001")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006001 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GrenadeFlash__BackingField;
        }
    }

    [Token(Token = "0x17000EE4")]
    public RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch DigitalGlitch
    {
        [Token(Token = "0x6006002")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006002 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DigitalGlitch__BackingField;
        }
    }

    [Token(Token = "0x17000EE5")]
    public Desaturate Desaturate
    {
        [Token(Token = "0x6006003")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006003 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Desaturate__BackingField;
        }
    }

    [Token(Token = "0x17000EE6")]
    public float MaxDoubleScreen
    {
        [Token(Token = "0x6006004")]
        [Address(RVA = "0x109BEE0", Offset = "0x109A8E0", VA = "0x18109BEE0", Slot = "24")]
        get
        {
            // Reimplemented token=0x06006004 nativeRVA=0x109BEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxDoubleScreen;
        }
    }

    [Token(Token = "0x17000EE7")]
    public bool IsCameraUnderRain
    {
        [Token(Token = "0x6006005")]
        [Address(RVA = "0x72C1C0", Offset = "0x72ABC0", VA = "0x18072C1C0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006005 nativeRVA=0x72C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCameraUnderRain__BackingField;
        }
        [Token(Token = "0x6006006")]
        [Address(RVA = "0x72C1D0", Offset = "0x72ABD0", VA = "0x18072C1D0", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006006 nativeRVA=0x72C1D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCameraUnderRain__BackingField = value;
        }
    }

    [Token(Token = "0x17000EE8")]
    public IWaterController WaterController
    {
        [Token(Token = "0x6006007")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006007 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WaterController__BackingField;
        }
        [Token(Token = "0x6006008")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006008 token=0x6006008 RVA=0x809550"); }
    }

    [Token(Token = "0x17000EE9")]
    public INightVision NightVision
    {
        [Token(Token = "0x6006009")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006009 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NightVision__BackingField;
        }
        [Token(Token = "0x600600A")]
        [Address(RVA = "0x8095C0", Offset = "0x807FC0", VA = "0x1808095C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600600A token=0x600600A RVA=0x8095C0"); }
    }

    [Token(Token = "0x17000EEA")]
    public IThermalVision ThermalVision
    {
        [Token(Token = "0x600600B")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600600B nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVision__BackingField;
        }
        [Token(Token = "0x600600C")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600600C token=0x600600C RVA=0x809630"); }
    }

    [Token(Token = "0x17000EEB")]
    public IVisorEffect VisorEffect
    {
        [Token(Token = "0x600600D")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600600D nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisorEffect__BackingField;
        }
        [Token(Token = "0x600600E")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600600E token=0x600600E RVA=0x8096A0"); }
    }

    [Token(Token = "0x17000EEC")]
    public IHysteresisFilter VisorSwitcher
    {
        [Token(Token = "0x600600F")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600600F nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisorSwitcher__BackingField;
        }
        [Token(Token = "0x6006010")]
        [Address(RVA = "0x809710", Offset = "0x808110", VA = "0x180809710")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006010 token=0x6006010 RVA=0x809710"); }
    }

    [Token(Token = "0x17000EED")]
    public IMeshHighlighter MeshHighlighter
    {
        [Token(Token = "0x6006011")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006011 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MeshHighlighter__BackingField;
        }
        [Token(Token = "0x6006012")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006012 token=0x6006012 RVA=0x809780"); }
    }

    [Token(Token = "0x17000EEE")]
    public IFaceCoverMaskEffect FaceCoverMask
    {
        [Token(Token = "0x6006013")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006013 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FaceCoverMask__BackingField;
        }
        [Token(Token = "0x6006014")]
        [Address(RVA = "0x8097F0", Offset = "0x8081F0", VA = "0x1808097F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006014 token=0x6006014 RVA=0x8097F0"); }
    }

    [Token(Token = "0x17000EEF")]
    public IPrecipitation Precipitation
    {
        [Token(Token = "0x6006015")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006015 nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Precipitation__BackingField;
        }
    }

    [Token(Token = "0x6006016")]
    [Address(RVA = "0x200D180", Offset = "0x200BB80", VA = "0x18200D180")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006016 token=0x6006016 RVA=0x200D180");
    }

    [Token(Token = "0x6006017")]
    [Address(RVA = "0x200D5C0", Offset = "0x200BFC0", VA = "0x18200D5C0")]
    private void PlayerCameraControllerCreated(PlayerCameraController playerCameraController, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006017 token=0x6006017 RVA=0x200D5C0");
    }

    [Token(Token = "0x6006018")]
    [Address(RVA = "0x200DD40", Offset = "0x200C740", VA = "0x18200DD40")]
    private void OnClientPlayerEffectsPauseEvent(ClientPlayerEffectsPauseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006018 token=0x6006018 RVA=0x200DD40");
    }

    [Token(Token = "0x6006019")]
    [Address(RVA = "0x200DF10", Offset = "0x200C910", VA = "0x18200DF10")]
    private void OnClientStartedSpectating(StartLocalSpectatingForTeammateEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006019 token=0x6006019 RVA=0x200DF10");
    }

    [Token(Token = "0x600601A")]
    [Address(RVA = "0x200E020", Offset = "0x200CA20", VA = "0x18200E020")]
    private void PlayerCameraControllerDestroyed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601A token=0x600601A RVA=0x200E020");
    }

    [Token(Token = "0x600601B")]
    [Address(RVA = "0x200E080", Offset = "0x200CA80", VA = "0x18200E080")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601B token=0x600601B RVA=0x200E080");
    }

    [Token(Token = "0x600601C")]
    public void PauseHearingEffect<T>()
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601C token=0x600601C RVA=unavailable");
    }

    [Token(Token = "0x600601D")]
    public void ResumeHearingEffect<T>()
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601D token=0x600601D RVA=unavailable");
    }

    [Token(Token = "0x600601E")]
    private bool TryGetHearingEffect<T>(out HearingEffect effect)
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601E token=0x600601E RVA=unavailable");
    }

    [Token(Token = "0x600601F")]
    private void AddHearingEffect<T>(HearingEffect effect)
        where T : IHealthEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600601F token=0x600601F RVA=unavailable");
    }

    [Token(Token = "0x6006020")]
    [Address(RVA = "0x2010B00", Offset = "0x200F500", VA = "0x182010B00")]
    private void StopHearingEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006020 token=0x6006020 RVA=0x2010B00");
    }

    [Token(Token = "0x6006021")]
    [Address(RVA = "0x2010D60", Offset = "0x200F760", VA = "0x182010D60")]
    private void OnGlassesChanged(Visors glasses, bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006021 token=0x6006021 RVA=0x2010D60");
    }

    [Token(Token = "0x6006022")]
    [Address(RVA = "0x2010F00", Offset = "0x200F900", VA = "0x182010F00", Slot = "29")]
    public void OnScreenWaterEffect(bool isActive, float intensity = 0f, float speed = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006022 token=0x6006022 RVA=0x2010F00");
    }

    [Token(Token = "0x6006023")]
    [Address(RVA = "0x2010FC0", Offset = "0x200F9C0", VA = "0x182010FC0", Slot = "30")]
    public void SetDoFFocalDistance(int fov, float minFov, float maxFov)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006023 token=0x6006023 RVA=0x2010FC0");
    }

    [Token(Token = "0x6006024")]
    [Address(RVA = "0x2011090", Offset = "0x200FA90", VA = "0x182011090")]
    private void OnHealthBurnEyes(Vector3 position, float str, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006024 token=0x6006024 RVA=0x2011090");
    }

    [Token(Token = "0x6006025")]
    [Address(RVA = "0x20112D0", Offset = "0x200FCD0", VA = "0x1820112D0")]
    private void OnHealthApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006025 token=0x6006025 RVA=0x20112D0");
    }

    [Token(Token = "0x6006026")]
    [Address(RVA = "0x2011650", Offset = "0x2010050", VA = "0x182011650", Slot = "28")]
    [IteratorStateMachine(typeof(_003CUpdateRadialBlur_003Ed__134))]
    public IEnumerator UpdateRadialBlur(
        bool isActive,
        float targetStrength,
        float residueTime = 0.5f,
        float strengthFrom = 0.2f,
        float strengthTo = 0.7f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006026 token=0x6006026 RVA=0x2011650");
    }

    [Token(Token = "0x6006027")]
    [Address(RVA = "0x2011730", Offset = "0x2010130", VA = "0x182011730", Slot = "27")]
    public void OnPlayerDamaged(float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006027 token=0x6006027 RVA=0x2011730");
    }

    [Token(Token = "0x6006028")]
    [Address(RVA = "0x2011770", Offset = "0x2010170", VA = "0x182011770")]
    private void OnPlayerDamaged(
        float damage,
        EBodyPart bodyPart,
        EDamageType type,
        float damageReducedByArmor,
        [Optional] [MetadataOffset(Offset = "0x1066BB")] MaterialType special
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006028 token=0x6006028 RVA=0x2011770");
    }

    [Token(Token = "0x6006029")]
    [Address(RVA = "0x2011EC0", Offset = "0x20108C0", VA = "0x182011EC0")]
    private void PlaySpecialSound(MaterialType specialMaterialType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006029 token=0x6006029 RVA=0x2011EC0");
    }

    [Token(Token = "0x600602A")]
    [Address(RVA = "0x2012040", Offset = "0x2010A40", VA = "0x182012040")]
    private void OnHealthDied(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602A token=0x600602A RVA=0x2012040");
    }

    [Token(Token = "0x600602B")]
    [Address(RVA = "0x20121C0", Offset = "0x2010BC0", VA = "0x1820121C0")]
    private void OhSpectatingStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602B token=0x600602B RVA=0x20121C0");
    }

    [Token(Token = "0x600602C")]
    [Address(RVA = "0x20121D0", Offset = "0x2010BD0", VA = "0x1820121D0")]
    private void ResetEffectsInstant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602C token=0x600602C RVA=0x20121D0");
    }

    [Token(Token = "0x600602D")]
    [Address(RVA = "0x2013460", Offset = "0x2011E60", VA = "0x182013460")]
    private static void ResetHeadEffectsInstant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602D token=0x600602D RVA=0x2013460");
    }

    [Token(Token = "0x600602E")]
    [Address(RVA = "0x2013760", Offset = "0x2012160", VA = "0x182013760")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602E token=0x600602E RVA=0x2013760");
    }

    [Token(Token = "0x600602F")]
    [Address(RVA = "0x20138F0", Offset = "0x20122F0", VA = "0x1820138F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600602F token=0x600602F RVA=0x20138F0");
    }

    [Token(Token = "0x6006030")]
    [Address(RVA = "0x2013F60", Offset = "0x2012960", VA = "0x182013F60")]
    private void OnSharpenChangedHandler(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006030 token=0x6006030 RVA=0x2013F60");
    }

    [Token(Token = "0x6006031")]
    [Address(RVA = "0x2013F90", Offset = "0x2012990", VA = "0x182013F90")]
    private void OnEffectStarted(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006031 token=0x6006031 RVA=0x2013F90");
    }

    [Token(Token = "0x6006032")]
    [Address(RVA = "0x2014110", Offset = "0x2012B10", VA = "0x182014110")]
    private void OnEffectRemoved(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006032 token=0x6006032 RVA=0x2014110");
    }

    [Token(Token = "0x6006033")]
    [Address(RVA = "0x2014290", Offset = "0x2012C90", VA = "0x182014290")]
    private void OnStimulatorBuff(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006033 token=0x6006033 RVA=0x2014290");
    }

    [Token(Token = "0x6006034")]
    [Address(RVA = "0x2014410", Offset = "0x2012E10", VA = "0x182014410")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006034 token=0x6006034 RVA=0x2014410");
    }

    [Token(Token = "0x6006035")]
    [Address(RVA = "0x2014520", Offset = "0x2012F20", VA = "0x182014520")]
    public EffectsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006035 token=0x6006035 RVA=0x2014520");
    }

    [Token(Token = "0x6006036")]
    [Address(RVA = "0x20146C0", Offset = "0x20130C0", VA = "0x1820146C0")]
    static EffectsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006036 token=0x6006036 RVA=0x20146C0");
    }

    [Token(Token = "0x6006037")]
    [Address(RVA = "0x20147A0", Offset = "0x20131A0", VA = "0x1820147A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__117_0(ClientPlayerEffectsPauseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006037 token=0x6006037 RVA=0x20147A0");
    }

    [Token(Token = "0x6006038")]
    [Address(RVA = "0x20147B0", Offset = "0x20131B0", VA = "0x1820147B0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__122_0(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006038 token=0x6006038 RVA=0x20147B0");
    }
}
