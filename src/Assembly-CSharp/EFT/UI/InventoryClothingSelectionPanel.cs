// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Customization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200391C")]
[UsedImplicitly]
public class InventoryClothingSelectionPanel : UIElement
{
    [Token(Token = "0x200391D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x40125FB")]
        [FieldOffset(Offset = "0x10")]
        public CustomizationSolver solver;

        [Token(Token = "0x40125FC")]
        [FieldOffset(Offset = "0x18")]
        public InventoryClothingSelectionPanel _003C_003E4__this;

        [Token(Token = "0x40125FD")]
        [FieldOffset(Offset = "0x20")]
        public List<CustomizationSuite> upperSuites;

        [Token(Token = "0x40125FE")]
        [FieldOffset(Offset = "0x28")]
        public CustomizationSuite selectedUpperSuite;

        [Token(Token = "0x40125FF")]
        [FieldOffset(Offset = "0x30")]
        public bool isInMatching;

        [Token(Token = "0x4012600")]
        [FieldOffset(Offset = "0x38")]
        public List<CustomizationSuite> lowerSuites;

        [Token(Token = "0x4012601")]
        [FieldOffset(Offset = "0x40")]
        public CustomizationSuite selectedLowerSuite;

        [Token(Token = "0x6015D8A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8A token=0x6015D8A RVA=0x6C2000");
        }

        [Token(Token = "0x6015D8B")]
        [Address(RVA = "0x156A040", Offset = "0x1568A40", VA = "0x18156A040")]
        internal string _003CShow_003Eb__0(CustomizationSuite x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8B token=0x6015D8B RVA=0x156A040");
        }

        [Token(Token = "0x6015D8C")]
        [Address(RVA = "0x156A0C0", Offset = "0x1568AC0", VA = "0x18156A0C0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8C token=0x6015D8C RVA=0x156A0C0");
        }
    }

    [Token(Token = "0x40125F7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private InventoryCustomizationSelector _lowerSelector;

    [Token(Token = "0x40125F8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private InventoryCustomizationSelector _upperSelector;

    [Token(Token = "0x40125F9")]
    [FieldOffset(Offset = "0x80")]
    private bool _dontCloseSelectorsForThisPress;

    [Token(Token = "0x40125FA")]
    [FieldOffset(Offset = "0x88")]
    private Action<CustomizationSuite> _onSuiteSelected;

    [Token(Token = "0x6015D86")]
    [Address(RVA = "0x1569810", Offset = "0x1568210", VA = "0x181569810")]
    public void Show(
        List<CustomizationSuite> upperSuites,
        CustomizationSuite selectedUpperSuite,
        List<CustomizationSuite> lowerSuites,
        CustomizationSuite selectedLowerSuite,
        bool isInMatching,
        Action<CustomizationSuite> onSuiteSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D86 token=0x6015D86 RVA=0x1569810");
    }

    [Token(Token = "0x6015D87")]
    [Address(RVA = "0x1569E00", Offset = "0x1568800", VA = "0x181569E00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D87 token=0x6015D87 RVA=0x1569E00");
    }

    [Token(Token = "0x6015D88")]
    [Address(RVA = "0x1569F70", Offset = "0x1568970", VA = "0x181569F70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D88 token=0x6015D88 RVA=0x1569F70");
    }

    [Token(Token = "0x6015D89")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public InventoryClothingSelectionPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D89 token=0x6015D89 RVA=0xBD6320");
    }
}
