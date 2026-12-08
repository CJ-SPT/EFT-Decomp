// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003747")]
public sealed class EffectsPanel : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003748")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4011B9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EffectsPanel _003C_003E4__this;

        [Token(Token = "0x4011B9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public List<EffectDescription> resultList;
    }

    [Token(Token = "0x2003749")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4011BA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SimpleTooltip tooltip;

        [Token(Token = "0x6015319")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015319 token=0x6015319 RVA=0x6C2000");
        }

        [Token(Token = "0x601531A")]
        [Address(RVA = "0x148C280", Offset = "0x148AC80", VA = "0x18148C280")]
        internal void _003CShow_003Eb__0(EffectDescription effect, EffectIcon view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601531A token=0x601531A RVA=0x148C280");
        }
    }

    [Token(Token = "0x4011B96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private EffectIcon _effectIconTemplate;

    [Token(Token = "0x4011B97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private EBodyPart _bodyPart;

    [Token(Token = "0x4011B98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private IHealthController _healthController;

    [Token(Token = "0x4011B99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private BindableList<EffectDescription> _bindableActiveEffects;

    [Token(Token = "0x4011B9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Dictionary<Type, Sprite> _icons;

    [Token(Token = "0x4011B9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private bool _updateRequired;

    [Token(Token = "0x4011B9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x99")]
    private bool _isAnyMaybeFiltered;

    [Token(Token = "0x4011B9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private IEnumerable<Type> _effectsFilterList;

    [Token(Token = "0x601530B")]
    [Address(RVA = "0x148AD10", Offset = "0x1489710", VA = "0x18148AD10")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601530B token=0x601530B RVA=0x148AD10");
    }

    [Token(Token = "0x601530C")]
    [Address(RVA = "0x148AD30", Offset = "0x1489730", VA = "0x18148AD30")]
    public void Show(IHealthController healthController, EBodyPart bodyPart, SimpleTooltip tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601530C token=0x601530C RVA=0x148AD30");
    }

    [Token(Token = "0x601530D")]
    [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
    public void SetEffectsFilter(IEnumerable<Type> effectsFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601530D token=0x601530D RVA=0x722B00");
    }

    [Token(Token = "0x601530E")]
    [Address(RVA = "0x148B2D0", Offset = "0x1489CD0", VA = "0x18148B2D0")]
    private void UpdateEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601530E token=0x601530E RVA=0x148B2D0");
    }

    [Token(Token = "0x601530F")]
    [Address(RVA = "0x148B7A0", Offset = "0x148A1A0", VA = "0x18148B7A0")]
    private static EffectDescription FindDescription(List<EffectDescription> resultList, Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601530F token=0x601530F RVA=0x148B7A0");
    }

    [Token(Token = "0x6015310")]
    [Address(RVA = "0x148B890", Offset = "0x148A290", VA = "0x18148B890")]
    private void EffectStartedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015310 token=0x6015310 RVA=0x148B890");
    }

    [Token(Token = "0x6015311")]
    [Address(RVA = "0x148B900", Offset = "0x148A300", VA = "0x18148B900")]
    private void EffectUpdatedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015311 token=0x6015311 RVA=0x148B900");
    }

    [Token(Token = "0x6015312")]
    [Address(RVA = "0x148B970", Offset = "0x148A370", VA = "0x18148B970")]
    private void EffectResiduedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015312 token=0x6015312 RVA=0x148B970");
    }

    [Token(Token = "0x6015313")]
    [Address(RVA = "0x148B9E0", Offset = "0x148A3E0", VA = "0x18148B9E0")]
    private void EffectRemovedHandler(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015313 token=0x6015313 RVA=0x148B9E0");
    }

    [Token(Token = "0x6015314")]
    [Address(RVA = "0x148BA50", Offset = "0x148A450", VA = "0x18148BA50")]
    private void StimulatorBuffEventHandler(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015314 token=0x6015314 RVA=0x148BA50");
    }

    [Token(Token = "0x6015315")]
    [Address(RVA = "0x148BAC0", Offset = "0x148A4C0", VA = "0x18148BAC0")]
    private void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015315 token=0x6015315 RVA=0x148BAC0");
    }

    [Token(Token = "0x6015316")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public EffectsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015316 token=0x6015316 RVA=0xBD6320");
    }

    [Token(Token = "0x6015317")]
    [Address(RVA = "0x148BDB0", Offset = "0x148A7B0", VA = "0x18148BDB0")]
    [CompilerGenerated]
    private void _003CUpdateEffects_003Eg__AppendEffects_007C11_0(IEnumerable<IHealthEffect> effects, ref _003C_003Ec__DisplayClass11_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015317 token=0x6015317 RVA=0x148BDB0");
    }

    [Token(Token = "0x6015318")]
    [Address(RVA = "0x148C0D0", Offset = "0x148AAD0", VA = "0x18148C0D0")]
    [CompilerGenerated]
    private bool _003CUpdateEffects_003Eg__IsEffectAllowed_007C11_1(Type effect, ref _003C_003Ec__DisplayClass11_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015318 token=0x6015318 RVA=0x148C0D0");
    }
}
