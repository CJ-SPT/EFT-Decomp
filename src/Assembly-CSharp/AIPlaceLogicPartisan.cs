// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20006A8")]
public class AIPlaceLogicPartisan : AIPlaceInfoLogic
{
    [Serializable]
    [Token(Token = "0x20006A9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002865")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002866")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BossLocationSpawn, bool> _003C_003E9__11_0;

        [Token(Token = "0x60031F8")]
        [Address(RVA = "0x1BDECC0", Offset = "0x1BDD6C0", VA = "0x181BDECC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F8 token=0x60031F8 RVA=0x1BDECC0");
        }

        [Token(Token = "0x60031F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F9 token=0x60031F9 RVA=0x6C2000");
        }

        [Token(Token = "0x60031FA")]
        [Address(RVA = "0x1BDED60", Offset = "0x1BDD760", VA = "0x181BDED60")]
        internal bool _003CInit_003Eb__11_0(BossLocationSpawn x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031FA token=0x60031FA RVA=0x1BDED60");
        }
    }

    [Token(Token = "0x400285A")]
    [FieldOffset(Offset = "0x20")]
    private AIPlaceInfo _aiPlaceInfo;

    [Token(Token = "0x400285B")]
    public const string PARTISAN_TRIGGER = "PARTISAN_TRIGGER";

    [Token(Token = "0x400285C")]
    [FieldOffset(Offset = "0x28")]
    public HashSet<int> IdsOfVisitedPlayers;

    [Token(Token = "0x400285D")]
    [FieldOffset(Offset = "0x30")]
    private float MIN_OFFSET;

    [Token(Token = "0x400285E")]
    [FieldOffset(Offset = "0x34")]
    private float MAX_OFFSET;

    [Token(Token = "0x400285F")]
    [FieldOffset(Offset = "0x38")]
    private BotSettingsComponents _partisanSettings;

    [Token(Token = "0x4002860")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isLogPrint;

    [Token(Token = "0x4002861")]
    [FieldOffset(Offset = "0x40")]
    private List<BossLocationSpawn> allPartisans;

    [Token(Token = "0x4002862")]
    [FieldOffset(Offset = "0x48")]
    private bool _isPartisansWavesinited;

    [Token(Token = "0x4002863")]
    [FieldOffset(Offset = "0x4C")]
    private float _nextCheckTime;

    [Token(Token = "0x4002864")]
    [FieldOffset(Offset = "0x50")]
    public bool IsEnableTimeTest;

    [Token(Token = "0x60031F1")]
    [Address(RVA = "0x1BDC8A0", Offset = "0x1BDB2A0", VA = "0x181BDC8A0", Slot = "4")]
    public override void Init(AIPlaceInfo aiPlaceInfo, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F1 token=0x60031F1 RVA=0x1BDC8A0");
    }

    [Token(Token = "0x60031F2")]
    [Address(RVA = "0x1BDD310", Offset = "0x1BDBD10", VA = "0x181BDD310")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F2 token=0x60031F2 RVA=0x1BDD310");
    }

    [Token(Token = "0x60031F3")]
    [Address(RVA = "0x1BDD890", Offset = "0x1BDC290", VA = "0x181BDD890")]
    private IPlayer PlayerWithWorstKarma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F3 token=0x60031F3 RVA=0x1BDD890");
    }

    [Token(Token = "0x60031F4")]
    [Address(RVA = "0x1BDDAE0", Offset = "0x1BDC4E0", VA = "0x181BDDAE0")]
    private void OnPlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F4 token=0x60031F4 RVA=0x1BDDAE0");
    }

    [Token(Token = "0x60031F5")]
    [Address(RVA = "0x1BDE9F0", Offset = "0x1BDD3F0", VA = "0x181BDE9F0")]
    private float RndCoord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F5 token=0x60031F5 RVA=0x1BDE9F0");
    }

    [Token(Token = "0x60031F6")]
    [Address(RVA = "0x1BDEA80", Offset = "0x1BDD480", VA = "0x181BDEA80", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F6 token=0x60031F6 RVA=0x1BDEA80");
    }

    [Token(Token = "0x60031F7")]
    [Address(RVA = "0x1BDEBC0", Offset = "0x1BDD5C0", VA = "0x181BDEBC0")]
    public AIPlaceLogicPartisan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060031F7 token=0x60031F7 RVA=0x1BDEBC0");
    }
}
