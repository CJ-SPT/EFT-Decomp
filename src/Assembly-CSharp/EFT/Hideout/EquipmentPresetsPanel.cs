// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200260D")]
public sealed class EquipmentPresetsPanel : UIElement
{
    [Token(Token = "0x400D5B4")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private MannequinVisualSwitcher _mannequinVisualSwitcherTemplate;

    [Token(Token = "0x400D5B5")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _root;

    [Token(Token = "0x400D5B6")]
    [FieldOffset(Offset = "0x80")]
    private HideoutAreaStashController _stashController;

    [Token(Token = "0x400D5B7")]
    [FieldOffset(Offset = "0x88")]
    private IEftSession _session;

    [Token(Token = "0x400D5B8")]
    [FieldOffset(Offset = "0x90")]
    private Dictionary<string, MongoID> _selectedMannequinPoses;

    [Token(Token = "0x600EF07")]
    [Address(RVA = "0xD79300", Offset = "0xD77D00", VA = "0x180D79300")]
    public void Show(Inventory inventory, HideoutAreaStashController stashController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF07 token=0x600EF07 RVA=0xD79300");
    }

    [Token(Token = "0x600EF08")]
    [Address(RVA = "0xD79AB0", Offset = "0xD784B0", VA = "0x180D79AB0")]
    private void OnPoseChanged(Item equipment, CustomizationHideoutMannequinPose pose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF08 token=0x600EF08 RVA=0xD79AB0");
    }

    [Token(Token = "0x600EF09")]
    [Address(RVA = "0xD79C30", Offset = "0xD78630", VA = "0x180D79C30")]
    private void OnPantsChanged(Item equipment, CustomizationSuite suite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF09 token=0x600EF09 RVA=0xD79C30");
    }

    [Token(Token = "0x600EF0A")]
    [Address(RVA = "0xD7A040", Offset = "0xD78A40", VA = "0x180D7A040", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF0A token=0x600EF0A RVA=0xD7A040");
    }

    [Token(Token = "0x600EF0B")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public EquipmentPresetsPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF0B token=0x600EF0B RVA=0xBD6320");
    }
}
