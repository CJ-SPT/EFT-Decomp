// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004DA")]
public class BoarEnemyInfo : EnemyInfo
{
    [Token(Token = "0x4001AAC")]
    [FieldOffset(Offset = "0x118")]
    private readonly HashSet<AIPlaceInfoLogicBoar> _current;

    [Token(Token = "0x4001AAD")]
    [FieldOffset(Offset = "0x120")]
    private bool _isPermanentVision;

    [Token(Token = "0x17000593")]
    public override EEnemyPartVisibleType VisibleType
    {
        [Token(Token = "0x60023BB")]
        [Address(RVA = "0x1A912B0", Offset = "0x1A8FCB0", VA = "0x181A912B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023BB token=0x60023BB RVA=0x1A912B0"); }
    }

    [Token(Token = "0x17000594")]
    public bool CanAttack
    {
        [Token(Token = "0x60023BC")]
        [Address(RVA = "0xDA8300", Offset = "0xDA6D00", VA = "0x180DA8300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023BC token=0x60023BC RVA=0xDA8300"); }
    }

    [Token(Token = "0x17000595")]
    private bool IsTraceLog
    {
        [Token(Token = "0x60023C2")]
        [Address(RVA = "0x1A92220", Offset = "0x1A90C20", VA = "0x181A92220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C2 token=0x60023C2 RVA=0x1A92220"); }
    }

    [Token(Token = "0x60023BD")]
    [Address(RVA = "0x1A912D0", Offset = "0x1A8FCD0", VA = "0x181A912D0")]
    public BoarEnemyInfo(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotGroupEnemyInfo groupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023BD token=0x60023BD RVA=0x1A912D0");
    }

    [Token(Token = "0x60023BE")]
    [Address(RVA = "0x1A91520", Offset = "0x1A8FF20", VA = "0x181A91520")]
    private void StartCheckPlaces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023BE token=0x60023BE RVA=0x1A91520");
    }

    [Token(Token = "0x60023BF")]
    [Address(RVA = "0x1A91A70", Offset = "0x1A90470", VA = "0x181A91A70", Slot = "8")]
    public override string GetDebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023BF token=0x60023BF RVA=0x1A91A70");
    }

    [Token(Token = "0x60023C0")]
    [Address(RVA = "0x1A91DE0", Offset = "0x1A907E0", VA = "0x181A91DE0")]
    private void OnLeavePlace(AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C0 token=0x60023C0 RVA=0x1A91DE0");
    }

    [Token(Token = "0x60023C1")]
    [Address(RVA = "0x1A91FE0", Offset = "0x1A909E0", VA = "0x181A91FE0")]
    private void OnComeToPlace(AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C1 token=0x60023C1 RVA=0x1A91FE0");
    }

    [Token(Token = "0x60023C3")]
    [Address(RVA = "0x1A92250", Offset = "0x1A90C50", VA = "0x181A92250")]
    private void RecheckSet(HashSet<AIPlaceInfoLogicBoar> current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C3 token=0x60023C3 RVA=0x1A92250");
    }

    [Token(Token = "0x60023C4")]
    [Address(RVA = "0x1A92930", Offset = "0x1A91330", VA = "0x181A92930", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023C4 token=0x60023C4 RVA=0x1A92930");
    }
}
