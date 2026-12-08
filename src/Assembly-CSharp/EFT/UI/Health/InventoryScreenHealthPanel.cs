// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Health;

[Token(Token = "0x2003F8A")]
public class InventoryScreenHealthPanel : UIElement
{
    [Token(Token = "0x40149B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HealthParametersPanel _parametersPanel;

    [Token(Token = "0x40149B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _silhouette;

    [Token(Token = "0x40149B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BodyPartView _head;

    [Token(Token = "0x40149B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BodyPartView _chest;

    [Token(Token = "0x40149B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BodyPartView _stomach;

    [Token(Token = "0x40149B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BodyPartView _leftArm;

    [Token(Token = "0x40149B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BodyPartView _rightArm;

    [Token(Token = "0x40149B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private BodyPartView _leftLeg;

    [Token(Token = "0x40149BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private BodyPartView _rightLeg;

    [Token(Token = "0x40149BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _damageLegend;

    [Token(Token = "0x40149BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private readonly Dictionary<EBodyPart, BodyPartView> _bodyPartsViews;

    [Token(Token = "0x40149BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x60183BA")]
    [Address(RVA = "0x18DA8C0", Offset = "0x18D92C0", VA = "0x1818DA8C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183BA token=0x60183BA RVA=0x18DA8C0");
    }

    [Token(Token = "0x60183BB")]
    [Address(RVA = "0x18DAAF0", Offset = "0x18D94F0", VA = "0x1818DAAF0")]
    public void Show(
        IHealthController healthController,
        Inventory inventory,
        SkillManager skillManager,
        [Optional] DamageHistory damageHistory
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183BB token=0x60183BB RVA=0x18DAAF0");
    }

    [Token(Token = "0x60183BC")]
    [Address(RVA = "0x18DAE70", Offset = "0x18D9870", VA = "0x1818DAE70")]
    public void SetParametersVisibility(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183BC token=0x60183BC RVA=0x18DAE70");
    }

    [Token(Token = "0x60183BD")]
    [Address(RVA = "0x18DAEC0", Offset = "0x18D98C0", VA = "0x1818DAEC0")]
    public InventoryScreenHealthPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183BD token=0x60183BD RVA=0x18DAEC0");
    }
}
