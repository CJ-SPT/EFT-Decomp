// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200053D")]
public class BotPriorityAxeTarget : BotData
{
    [Token(Token = "0x200053E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x4001D00")]
        [FieldOffset(Offset = "0x10")]
        public EnemyInfo closestPerson;

        [Token(Token = "0x6002747")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002747 token=0x6002747 RVA=0x6C2000");
        }

        [Token(Token = "0x6002748")]
        [Address(RVA = "0x1AEA500", Offset = "0x1AE8F00", VA = "0x181AEA500")]
        internal bool _003CFindTarget_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002748 token=0x6002748 RVA=0x1AEA500");
        }
    }

    [Token(Token = "0x4001CF1")]
    private const float NOT_BOSS_ALL_PERSIUT_RAD = 200f;

    [Token(Token = "0x4001CF2")]
    private const float CHECK_PERIOD = 2f;

    [Token(Token = "0x4001CF3")]
    private const float Y_DELTA = 1.5f;

    [Token(Token = "0x4001CF4")]
    [FieldOffset(Offset = "0x18")]
    private float _lostPeriodAxeTarget;

    [Token(Token = "0x4001CF5")]
    [FieldOffset(Offset = "0x1C")]
    private float _nextCheckPeriod;

    [Token(Token = "0x4001CF6")]
    [FieldOffset(Offset = "0x20")]
    private float _nextGo;

    [Token(Token = "0x4001CF7")]
    [FieldOffset(Offset = "0x24")]
    private float _runDist;

    [Token(Token = "0x4001CF8")]
    [FieldOffset(Offset = "0x28")]
    private float _runSDist;

    [Token(Token = "0x4001CF9")]
    [FieldOffset(Offset = "0x30")]
    private CustomNavigationPoint _closestPoint;

    [Token(Token = "0x4001CFA")]
    [FieldOffset(Offset = "0x38")]
    private EnemyInfo _closestPerson;

    [Token(Token = "0x4001CFB")]
    [FieldOffset(Offset = "0x40")]
    private bool _allPursuit;

    [Token(Token = "0x4001CFC")]
    [FieldOffset(Offset = "0x44")]
    private float _curDistPursuit;

    [Token(Token = "0x4001CFD")]
    [FieldOffset(Offset = "0x48")]
    private HashSet<WildSpawnType> _persuitTypes;

    [Token(Token = "0x4001CFE")]
    [FieldOffset(Offset = "0x50")]
    private Dictionary<WildSpawnType, float> _personalPersuitDistance;

    [Token(Token = "0x4001CFF")]
    [FieldOffset(Offset = "0x58")]
    private float _possibleRadiusLostTime;

    [Token(Token = "0x17000642")]
    public bool HavePointToGo
    {
        [Token(Token = "0x600273D")]
        [Address(RVA = "0xA53B80", Offset = "0xA52580", VA = "0x180A53B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600273D token=0x600273D RVA=0xA53B80"); }
    }

    [Token(Token = "0x17000643")]
    public bool AllPursuit
    {
        [Token(Token = "0x600273E")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x0600273E nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allPursuit;
        }
        [Token(Token = "0x600273F")]
        [Address(RVA = "0x1AE8C80", Offset = "0x1AE7680", VA = "0x181AE8C80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600273F token=0x600273F RVA=0x1AE8C80"); }
    }

    [Token(Token = "0x6002740")]
    [Address(RVA = "0x1AE8F10", Offset = "0x1AE7910", VA = "0x181AE8F10")]
    public BotPriorityAxeTarget(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002740 token=0x6002740 RVA=0x1AE8F10");
    }

    [Token(Token = "0x6002741")]
    [Address(RVA = "0x1AE9650", Offset = "0x1AE8050", VA = "0x181AE9650")]
    public void FindTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002741 token=0x6002741 RVA=0x1AE9650");
    }

    [Token(Token = "0x6002742")]
    [Address(RVA = "0x1AEA040", Offset = "0x1AE8A40", VA = "0x181AEA040")]
    public bool IsPointInsideDangerZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002742 token=0x6002742 RVA=0x1AEA040");
    }

    [Token(Token = "0x6002743")]
    [Address(RVA = "0x1AEA0F0", Offset = "0x1AE8AF0", VA = "0x181AEA0F0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002743 token=0x6002743 RVA=0x1AEA0F0");
    }

    [Token(Token = "0x6002744")]
    [Address(RVA = "0x1AEA100", Offset = "0x1AE8B00", VA = "0x181AEA100")]
    public bool IsInPossibleRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002744 token=0x6002744 RVA=0x1AEA100");
    }

    [Token(Token = "0x6002745")]
    [Address(RVA = "0x1AEA1F0", Offset = "0x1AE8BF0", VA = "0x181AEA1F0")]
    private void MoveCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002745 token=0x6002745 RVA=0x1AEA1F0");
    }

    [Token(Token = "0x6002746")]
    [Address(RVA = "0x1AEA490", Offset = "0x1AE8E90", VA = "0x181AEA490")]
    public bool HavePersonalPersuitDistance(WildSpawnType role, out float f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002746 token=0x6002746 RVA=0x1AEA490");
    }
}
