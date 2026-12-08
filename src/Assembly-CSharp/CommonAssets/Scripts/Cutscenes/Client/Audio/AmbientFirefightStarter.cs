// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F0")]
public class AmbientFirefightStarter : HandlerStateBase
{
    [Token(Token = "0x40083C8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BaseEventFilter _startFilter;

    [Token(Token = "0x40083C9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AmbientFirefightDirector _firefightDirector;

    [Token(Token = "0x40083CA")]
    [FieldOffset(Offset = "0x30")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x40083CB")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private new Action<bool> m_StateChanged;

    [Token(Token = "0x14000166")]
    public override event Action<bool> StateChanged
    {
        [Token(Token = "0x6008D75")]
        [Address(RVA = "0x246FC20", Offset = "0x246E620", VA = "0x18246FC20", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D75 token=0x6008D75 RVA=0x246FC20"); }
        [Token(Token = "0x6008D76")]
        [Address(RVA = "0x246FD30", Offset = "0x246E730", VA = "0x18246FD30", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D76 token=0x6008D76 RVA=0x246FD30"); }
    }

    [Token(Token = "0x6008D77")]
    [Address(RVA = "0x246FE40", Offset = "0x246E840", VA = "0x18246FE40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D77 token=0x6008D77 RVA=0x246FE40");
    }

    [Token(Token = "0x6008D78")]
    [Address(RVA = "0x246FF80", Offset = "0x246E980", VA = "0x18246FF80")]
    private void CutsceneStartEventHandler(BaseEventFilter baseEventFilter, BaseEvent baseEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D78 token=0x6008D78 RVA=0x246FF80");
    }

    [Token(Token = "0x6008D79")]
    [Address(RVA = "0x246FFC0", Offset = "0x246E9C0", VA = "0x18246FFC0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D79 token=0x6008D79 RVA=0x246FFC0");
    }

    [Token(Token = "0x6008D7A")]
    [Address(RVA = "0x2470190", Offset = "0x246EB90", VA = "0x182470190", Slot = "6")]
    public override void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7A token=0x6008D7A RVA=0x2470190");
    }

    [Token(Token = "0x6008D7B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AmbientFirefightStarter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7B token=0x6008D7B RVA=0x6C3700");
    }
}
