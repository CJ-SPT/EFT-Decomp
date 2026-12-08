// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008E8")]
public class MalfunctionDebug : MonoBehaviour
{
    [Token(Token = "0x4003430")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private GUIStyle _style;

    [Token(Token = "0x4003431")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private GUIStyle _redStyle;

    [Token(Token = "0x4003432")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private GUIStyle _greenStyle;

    [Token(Token = "0x4003433")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Texture2D _texture;

    [Token(Token = "0x4003434")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Player _playerToDebug;

    [Token(Token = "0x4003435")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _prevRandom;

    [Token(Token = "0x4003436")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private int _yPos;

    [Token(Token = "0x4003437")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private List<DropManager<Weapon.EMalfunctionSource>.Tuple<float, Weapon.EMalfunctionSource>> _malfSourceTuples;

    [Token(Token = "0x4003438")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Dictionary<Weapon, int> _shotCounters;

    [Token(Token = "0x4003439")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Dictionary<Weapon, int> _shotCountersDuringMalf;

    [Token(Token = "0x6004071")]
    [Address(RVA = "0x1D359F0", Offset = "0x1D343F0", VA = "0x181D359F0")]
    public static void SimulateShotsAndGatherStats(int shotsCount, Player.FirearmController firearmController, [Optional] string filePath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004071 token=0x6004071 RVA=0x1D359F0");
    }

    [Token(Token = "0x6004072")]
    [Address(RVA = "0x1D37E90", Offset = "0x1D36890", VA = "0x181D37E90")]
    public void SetDebugObject(Player toDebug)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004072 token=0x6004072 RVA=0x1D37E90");
    }

    [Token(Token = "0x6004073")]
    [Address(RVA = "0x1D37EF0", Offset = "0x1D368F0", VA = "0x181D37EF0")]
    private void CreateStyle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004073 token=0x6004073 RVA=0x1D37EF0");
    }

    [Token(Token = "0x6004074")]
    [Address(RVA = "0xE16DD0", Offset = "0xE157D0", VA = "0x180E16DD0")]
    private void InitY(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004074 token=0x6004074 RVA=0xE16DD0");
    }

    [Token(Token = "0x6004075")]
    [Address(RVA = "0x1D38660", Offset = "0x1D37060", VA = "0x181D38660")]
    private int NextY(int incVal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004075 token=0x6004075 RVA=0x1D38660");
    }

    [Token(Token = "0x6004076")]
    [Address(RVA = "0x1D38670", Offset = "0x1D37070", VA = "0x181D38670")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004076 token=0x6004076 RVA=0x1D38670");
    }

    [Token(Token = "0x6004077")]
    [Address(RVA = "0x1D3A720", Offset = "0x1D39120", VA = "0x181D3A720")]
    private string GetDebugSources(List<DropManager<Weapon.EMalfunctionSource>.Tuple<float, Weapon.EMalfunctionSource>> sources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004077 token=0x6004077 RVA=0x1D3A720");
    }

    [Token(Token = "0x6004078")]
    [Address(RVA = "0x1D3AC40", Offset = "0x1D39640", VA = "0x181D3AC40")]
    private string GetDebugSourceStates(
        Weapon.EMalfunctionSource currentSource,
        List<DropManager<Weapon.EMalfunctionState>.Tuple<float, Weapon.EMalfunctionState>> states
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004078 token=0x6004078 RVA=0x1D3AC40");
    }

    [Token(Token = "0x6004079")]
    [Address(RVA = "0x1D3B1A0", Offset = "0x1D39BA0", VA = "0x181D3B1A0")]
    private Texture2D MakeTex(int width, int height, Color col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004079 token=0x6004079 RVA=0x1D3B1A0");
    }

    [Token(Token = "0x600407A")]
    [Address(RVA = "0x1D3B300", Offset = "0x1D39D00", VA = "0x181D3B300")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600407A token=0x600407A RVA=0x1D3B300");
    }

    [Token(Token = "0x600407B")]
    [Address(RVA = "0x1D3B390", Offset = "0x1D39D90", VA = "0x181D3B390")]
    public MalfunctionDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600407B token=0x600407B RVA=0x1D3B390");
    }
}
