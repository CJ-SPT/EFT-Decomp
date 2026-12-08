// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20036E0")]
public class BattleUIPanelDeath : BattleUIPanel
{
    [Token(Token = "0x401191E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _nickname;

    [Token(Token = "0x401191F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CustomTextMeshProUGUI _time;

    [Token(Token = "0x4011920")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _survivedPanel;

    [Token(Token = "0x4011921")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _leftPanel;

    [Token(Token = "0x4011922")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _missingPanel;

    [Token(Token = "0x4011923")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _killedPanel;

    [Token(Token = "0x4011924")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _runnerPanel;

    [Token(Token = "0x4011925")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private BattleUIPanelExitTrigger _battleUiPanelExitTrigger;

    [Token(Token = "0x4011926")]
    [FieldOffset(Offset = "0xB8")]
    private Coroutine _showInfoPanelCoroutine;

    [Token(Token = "0x6015016")]
    [Address(RVA = "0x145AFB0", Offset = "0x14599B0", VA = "0x18145AFB0")]
    public void Show(Profile activeProfile, ExitStatus exitStatus, TimeSpan playTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015016 token=0x6015016 RVA=0x145AFB0");
    }

    [Token(Token = "0x6015017")]
    [Address(RVA = "0x145B4B0", Offset = "0x1459EB0", VA = "0x18145B4B0")]
    protected void StopShowingPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015017 token=0x6015017 RVA=0x145B4B0");
    }

    [Token(Token = "0x6015018")]
    [Address(RVA = "0x145B4D0", Offset = "0x1459ED0", VA = "0x18145B4D0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015018 token=0x6015018 RVA=0x145B4D0");
    }

    [Token(Token = "0x6015019")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BattleUIPanelDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015019 token=0x6015019 RVA=0xBD6320");
    }
}
