// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Prestige;

[Token(Token = "0x2003DEF")]
[UsedImplicitly]
public sealed class PrestigeConditionView : UIElement
{
    [Token(Token = "0x2003DF0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4014000")]
        [FieldOffset(Offset = "0x10")]
        public PrestigeConditionCounterView counterView;

        [Token(Token = "0x4014001")]
        [FieldOffset(Offset = "0x18")]
        public PrestigeConditionView _003C_003E4__this;

        [Token(Token = "0x601787E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787E token=0x601787E RVA=0x6C2000");
        }

        [Token(Token = "0x601787F")]
        [Address(RVA = "0x17DB690", Offset = "0x17DA090", VA = "0x1817DB690")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787F token=0x601787F RVA=0x17DB690");
        }
    }

    [Token(Token = "0x4013FF8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private PrestigeConditionCounterView _counterTemplate;

    [Token(Token = "0x4013FF9")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _counterContainer;

    [Token(Token = "0x4013FFA")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _conditionName;

    [Token(Token = "0x4013FFB")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4013FFC")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Color _colorReady;

    [Token(Token = "0x4013FFD")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _colorNotReady;

    [Token(Token = "0x4013FFE")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<PrestigeConditionCounterView> _countersViews;

    [Token(Token = "0x4013FFF")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Queue<PrestigeConditionCounterView> _countersPool;

    [Token(Token = "0x601787B")]
    [Address(RVA = "0x17DAD30", Offset = "0x17D9730", VA = "0x1817DAD30")]
    public void Show(PrestigeLevel prestige, IEnumerable<Condition> conditions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787B token=0x601787B RVA=0x17DAD30");
    }

    [Token(Token = "0x601787C")]
    [Address(RVA = "0x17DB310", Offset = "0x17D9D10", VA = "0x1817DB310")]
    private void CounterChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787C token=0x601787C RVA=0x17DB310");
    }

    [Token(Token = "0x601787D")]
    [Address(RVA = "0x17DB510", Offset = "0x17D9F10", VA = "0x1817DB510")]
    public PrestigeConditionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601787D token=0x601787D RVA=0x17DB510");
    }
}
