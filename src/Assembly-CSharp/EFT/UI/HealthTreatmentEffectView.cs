// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.HealthSystem;
using EFT.UI.HealthTreatment;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003BD2")]
public sealed class HealthTreatmentEffectView : HealthTreatmentView
{
    [Token(Token = "0x2003BD3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4013513")]
        [FieldOffset(Offset = "0x10")]
        public SimpleTooltip tooltip;

        [Token(Token = "0x6016C49")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C49 token=0x6016C49 RVA=0x6C2000");
        }

        [Token(Token = "0x6016C4A")]
        [Address(RVA = "0x16CCC50", Offset = "0x16CB650", VA = "0x1816CCC50")]
        internal void _003CShow_003Eb__0(EffectDescription effect, EffectIcon view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C4A token=0x6016C4A RVA=0x16CCC50");
        }
    }

    [Token(Token = "0x401350F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private RectTransform _effectViewsContainer;

    [Token(Token = "0x4013510")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private EffectIcon _effectIconTemplate;

    [Token(Token = "0x4013511")]
    [FieldOffset(Offset = "0xC0")]
    private HealthEffectObserver _effectObserver;

    [Token(Token = "0x4013512")]
    [FieldOffset(Offset = "0xC8")]
    private BindableList<EffectDescription> _bindableActiveEffects;

    [Token(Token = "0x6016C46")]
    [Address(RVA = "0x16CC280", Offset = "0x16CAC80", VA = "0x1816CC280")]
    public void Show(HealthEffectObserver effectObserver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C46 token=0x6016C46 RVA=0x16CC280");
    }

    [Token(Token = "0x6016C47")]
    [Address(RVA = "0x16CC890", Offset = "0x16CB290", VA = "0x1816CC890")]
    private void OnEffectChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C47 token=0x6016C47 RVA=0x16CC890");
    }

    [Token(Token = "0x6016C48")]
    [Address(RVA = "0x16CCB80", Offset = "0x16CB580", VA = "0x1816CCB80")]
    public HealthTreatmentEffectView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016C48 token=0x6016C48 RVA=0x16CCB80");
    }
}
