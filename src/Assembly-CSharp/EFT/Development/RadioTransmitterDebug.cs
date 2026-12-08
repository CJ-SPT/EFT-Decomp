// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Development;

[Token(Token = "0x2003266")]
public class RadioTransmitterDebug : MonoBehaviour
{
    [Token(Token = "0x4010519")]
    [FieldOffset(Offset = "0x20")]
    private bool _isLocalGame;

    [Token(Token = "0x401051A")]
    private const string RED_STATE = "<color=red>RED</color>";

    [Token(Token = "0x401051B")]
    private const string GREEN_STATE = "<color=green>GREEN</color>";

    [Token(Token = "0x401051C")]
    private const string YELLOW_STATE = "<color=yellow>YELLOW</color>";

    [Token(Token = "0x401051D")]
    private const string NOT_INIT_STATE = "NOT INITIALIZED";

    [Token(Token = "0x401051E")]
    private const string NO_RT_STATE = "NO RADIO TRANSMITTER";

    [Token(Token = "0x401051F")]
    private const string AGRESSOR = "<color=red>AGRESSOR!</color>";

    [Token(Token = "0x4010520")]
    [FieldOffset(Offset = "0x21")]
    private bool _isEnableZoneDebug;

    [Token(Token = "0x4010521")]
    [FieldOffset(Offset = "0x28")]
    private Player _player;

    [Token(Token = "0x4010522")]
    [FieldOffset(Offset = "0x30")]
    private RadioTransmitterRecodableComponent _recodableComponent;

    [Token(Token = "0x4010523")]
    [FieldOffset(Offset = "0x38")]
    private List<string> allowedPlayerNicks;

    [Token(Token = "0x4010524")]
    [FieldOffset(Offset = "0x40")]
    private List<string> unallowedPlayerNicks;

    [Token(Token = "0x4010525")]
    [FieldOffset(Offset = "0x48")]
    private readonly EquipmentSlot[] _pocketSlots;

    [Token(Token = "0x6013202")]
    [Address(RVA = "0x1213A70", Offset = "0x1212470", VA = "0x181213A70")]
    public void Initialize(PlayerOwner playerOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013202 token=0x6013202 RVA=0x1213A70");
    }

    [Token(Token = "0x6013203")]
    [Address(RVA = "0x1213F90", Offset = "0x1212990", VA = "0x181213F90")]
    private void SetStatusForLocalGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013203 token=0x6013203 RVA=0x1213F90");
    }

    [Token(Token = "0x6013204")]
    [Address(RVA = "0x1214000", Offset = "0x1212A00", VA = "0x181214000")]
    private void FindRecodableComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013204 token=0x6013204 RVA=0x1214000");
    }

    [Token(Token = "0x6013205")]
    [Address(RVA = "0x12140A0", Offset = "0x1212AA0", VA = "0x1812140A0")]
    private void OnAddItem(AddItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013205 token=0x6013205 RVA=0x12140A0");
    }

    [Token(Token = "0x6013206")]
    [Address(RVA = "0x12140A0", Offset = "0x1212AA0", VA = "0x1812140A0")]
    private void OnRemoveItem(RemoveItemEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013206 token=0x6013206 RVA=0x12140A0");
    }

    [Token(Token = "0x6013207")]
    [Address(RVA = "0x12140B0", Offset = "0x1212AB0", VA = "0x1812140B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013207 token=0x6013207 RVA=0x12140B0");
    }

    [Token(Token = "0x6013208")]
    [Address(RVA = "0x12144E0", Offset = "0x1212EE0", VA = "0x1812144E0")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013208 token=0x6013208 RVA=0x12144E0");
    }

    [Token(Token = "0x6013209")]
    [Address(RVA = "0x12159C0", Offset = "0x12143C0", VA = "0x1812159C0")]
    private void SetActiveZoneStateOnServer(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013209 token=0x6013209 RVA=0x12159C0");
    }

    [Token(Token = "0x601320A")]
    [Address(RVA = "0x1215A60", Offset = "0x1214460", VA = "0x181215A60")]
    private void SetActiveZoneStateOnClient(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320A token=0x601320A RVA=0x1215A60");
    }

    [Token(Token = "0x601320B")]
    [Address(RVA = "0x1215B00", Offset = "0x1214500", VA = "0x181215B00")]
    private void UpdateState(bool IsEncoded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320B token=0x601320B RVA=0x1215B00");
    }

    [Token(Token = "0x601320C")]
    [Address(RVA = "0x1215C20", Offset = "0x1214620", VA = "0x181215C20")]
    private void UpdatePlayersInZone(LighthouseTraderZoneData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320C token=0x601320C RVA=0x1215C20");
    }

    [Token(Token = "0x601320D")]
    [Address(RVA = "0x1215EE0", Offset = "0x12148E0", VA = "0x181215EE0")]
    public RadioTransmitterDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601320D token=0x601320D RVA=0x1215EE0");
    }
}
