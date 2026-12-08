// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007DF")]
public class BotsMinotaurLabirint
{
    [Token(Token = "0x4002E36")]
    [FieldOffset(Offset = "0x10")]
    private BotOwner _bot;

    [Token(Token = "0x4002E37")]
    public const string EVENT_FOR_KILLA = "EVENT_FOR_KILLA";

    [Token(Token = "0x4002E38")]
    [FieldOffset(Offset = "0x18")]
    private bool _isInited;

    [Token(Token = "0x4002E39")]
    [FieldOffset(Offset = "0x19")]
    private bool _isBossDeath;

    [Token(Token = "0x4002E3A")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3? _controlPosition;

    [Token(Token = "0x4002E3B")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextSendInfo;

    [Token(Token = "0x4002E3C")]
    [FieldOffset(Offset = "0x30")]
    private float _nextSendToBossInfo;

    [Token(Token = "0x4002E3D")]
    [FieldOffset(Offset = "0x38")]
    private BotsController _bots;

    [Token(Token = "0x4002E3E")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<int, float> _lastEnemySeenByHelpers;

    [Token(Token = "0x4002E3F")]
    public const float SEEN_TOO_LONG_TIME_AGO = 10f;

    [Token(Token = "0x17000939")]
    public Vector3? ControlPosition
    {
        [Token(Token = "0x60037C2")]
        [Address(RVA = "0x1C6D7F0", Offset = "0x1C6C1F0", VA = "0x181C6D7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C2 token=0x60037C2 RVA=0x1C6D7F0"); }
    }

    [Token(Token = "0x60037C3")]
    [Address(RVA = "0x1C6D800", Offset = "0x1C6C200", VA = "0x181C6D800")]
    public void Init(BotOwner bot, BotsController bots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C3 token=0x60037C3 RVA=0x1C6D800");
    }

    [Token(Token = "0x60037C4")]
    [Address(RVA = "0x1C6DB10", Offset = "0x1C6C510", VA = "0x181C6DB10")]
    private void OnBotAdd(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C4 token=0x60037C4 RVA=0x1C6DB10");
    }

    [Token(Token = "0x60037C5")]
    [Address(RVA = "0x1C6DCF0", Offset = "0x1C6C6F0", VA = "0x181C6DCF0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C5 token=0x60037C5 RVA=0x1C6DCF0");
    }

    [Token(Token = "0x60037C6")]
    [Address(RVA = "0x1C6E070", Offset = "0x1C6CA70", VA = "0x181C6E070")]
    private void OnBotRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C6 token=0x60037C6 RVA=0x1C6E070");
    }

    [Token(Token = "0x60037C7")]
    [Address(RVA = "0x1C6E250", Offset = "0x1C6CC50", VA = "0x181C6E250")]
    private void OnReportToBoss(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType isvisibleonlybysense, BotOwner reporter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C7 token=0x60037C7 RVA=0x1C6E250");
    }

    [Token(Token = "0x60037C8")]
    [Address(RVA = "0x1C6E7C0", Offset = "0x1C6D1C0", VA = "0x181C6E7C0")]
    private void OnReportToHelpers(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType isvisibleonlybysense, BotOwner reporter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C8 token=0x60037C8 RVA=0x1C6E7C0");
    }

    [Token(Token = "0x60037C9")]
    [Address(RVA = "0x1C6EBC0", Offset = "0x1C6D5C0", VA = "0x181C6EBC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037C9 token=0x60037C9 RVA=0x1C6EBC0");
    }

    [Token(Token = "0x60037CA")]
    [Address(RVA = "0x1C6EDE0", Offset = "0x1C6D7E0", VA = "0x181C6EDE0")]
    public bool IsHelpersSeen(int enemyId, float period = 2f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037CA token=0x60037CA RVA=0x1C6EDE0");
    }

    [Token(Token = "0x60037CB")]
    [Address(RVA = "0x1C6EEF0", Offset = "0x1C6D8F0", VA = "0x181C6EEF0")]
    public void ReportInfo(IPlayer enemyPerson, BotOwner reporter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037CB token=0x60037CB RVA=0x1C6EEF0");
    }

    [Token(Token = "0x60037CC")]
    [Address(RVA = "0x1C6EFA0", Offset = "0x1C6D9A0", VA = "0x181C6EFA0")]
    public void TagillaDeath(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037CC token=0x60037CC RVA=0x1C6EFA0");
    }

    [Token(Token = "0x60037CD")]
    [Address(RVA = "0x1C6F1C0", Offset = "0x1C6DBC0", VA = "0x181C6F1C0")]
    public BotsMinotaurLabirint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060037CD token=0x60037CD RVA=0x1C6F1C0");
    }
}
