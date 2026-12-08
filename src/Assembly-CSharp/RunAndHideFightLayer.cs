// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000453")]
public class RunAndHideFightLayer : AbstractSectantLayerFight
{
    [Token(Token = "0x4001686")]
    private const float COVER_TO_RUN_BIG = 25f;

    [Token(Token = "0x4001687")]
    private const float DIST_TO_RUN_INSIDE = 10f;

    [Token(Token = "0x4001688")]
    private const float DIST_TO_RUN_OUTSIDE = 20f;

    [Token(Token = "0x4001689")]
    private const float INSIDE_DIT_BAD_COVER = 8f;

    [Token(Token = "0x400168A")]
    public const float UNDER_FIRE_DELTA = 30f;

    [Token(Token = "0x400168B")]
    public const float SDIST_TREE_CLOSE = 900f;

    [Token(Token = "0x400168C")]
    private const string NAME_INSIDE = "R&H_IN";

    [Token(Token = "0x400168D")]
    private const string NAME_OUTSIDE = "R&H_OUT";

    [Token(Token = "0x400168E")]
    private const float Y_DIFF_NO_GOOD_COVER = 1.5f;

    [Token(Token = "0x400168F")]
    [FieldOffset(Offset = "0x90")]
    private CustomNavigationPoint _pointForHide;

    [Token(Token = "0x4001690")]
    [FieldOffset(Offset = "0x98")]
    private float _nextCheck;

    [Token(Token = "0x4001691")]
    [FieldOffset(Offset = "0x9C")]
    private float _distToRun;

    [Token(Token = "0x4001692")]
    [FieldOffset(Offset = "0xA0")]
    private string _name;

    [Token(Token = "0x4001693")]
    [FieldOffset(Offset = "0xA8")]
    private bool _isInside;

    [Token(Token = "0x4001694")]
    [FieldOffset(Offset = "0xAC")]
    private float _nextTraectoryInsideTest;

    [Token(Token = "0x4001695")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastTraectoryResult;

    [Token(Token = "0x6001FE4")]
    [Address(RVA = "0x188F460", Offset = "0x188DE60", VA = "0x18188F460")]
    public RunAndHideFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE4 token=0x6001FE4 RVA=0x188F460");
    }

    [Token(Token = "0x6001FE5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetBoss(BossSectantPriest sectantPriest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE5 token=0x6001FE5 RVA=0x6C2000");
    }

    [Token(Token = "0x6001FE6")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE6 token=0x6001FE6 RVA=0xF29F60");
    }

    [Token(Token = "0x6001FE7")]
    [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "12")]
    public override string Name()
    {
        // Reimplemented token=0x06001FE7 nativeRVA=0x702D50.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._name;
    }

    [Token(Token = "0x6001FE8")]
    [Address(RVA = "0x188F520", Offset = "0x188DF20", VA = "0x18188F520", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE8 token=0x6001FE8 RVA=0x188F520");
    }

    [Token(Token = "0x6001FE9")]
    [Address(RVA = "0x188F530", Offset = "0x188DF30", VA = "0x18188F530", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FE9 token=0x6001FE9 RVA=0x188F530");
    }

    [Token(Token = "0x6001FEA")]
    [Address(RVA = "0x188F620", Offset = "0x188E020", VA = "0x18188F620")]
    public void SetInside(bool isInside)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FEA token=0x6001FEA RVA=0x188F620");
    }

    [Token(Token = "0x6001FEB")]
    [Address(RVA = "0x188F700", Offset = "0x188E100", VA = "0x18188F700")]
    public CustomNavigationPoint FindPointForHide([CanBeNull] CoverSearchData data, [CanBeNull] CustomNavigationPoint prevPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FEB token=0x6001FEB RVA=0x188F700");
    }

    [Token(Token = "0x6001FEC")]
    [Address(RVA = "0x188FF60", Offset = "0x188E960", VA = "0x18188FF60")]
    private Vector3 FindPosToStart(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FEC token=0x6001FEC RVA=0x188FF60");
    }

    [Token(Token = "0x6001FED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetCorePosition(Vector3 pointForBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FED token=0x6001FED RVA=0x6C2000");
    }

    [Token(Token = "0x6001FEE")]
    [Address(RVA = "0x1890250", Offset = "0x188EC50", VA = "0x181890250", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FEE token=0x6001FEE RVA=0x1890250");
    }

    [Token(Token = "0x6001FEF")]
    [Address(RVA = "0x18903A0", Offset = "0x188EDA0", VA = "0x1818903A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FEF token=0x6001FEF RVA=0x18903A0");
    }

    [Token(Token = "0x6001FF0")]
    [Address(RVA = "0x1890560", Offset = "0x188EF60", VA = "0x181890560")]
    private float GetLastTrajectoryResult(Vector3 from, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF0 token=0x6001FF0 RVA=0x1890560");
    }

    [Token(Token = "0x6001FF1")]
    [Address(RVA = "0x18907D0", Offset = "0x188F1D0", VA = "0x1818907D0")]
    private bool IsCurPlaceGoodInside(Vector3 place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF1 token=0x6001FF1 RVA=0x18907D0");
    }

    [Token(Token = "0x6001FF2")]
    [Address(RVA = "0x1890BC0", Offset = "0x188F5C0", VA = "0x181890BC0")]
    private AICoreActionEnd EndHoldOutside()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF2 token=0x6001FF2 RVA=0x1890BC0");
    }

    [Token(Token = "0x6001FF3")]
    [Address(RVA = "0x1890E00", Offset = "0x188F800", VA = "0x181890E00")]
    private void Recheck([CanBeNull] CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF3 token=0x6001FF3 RVA=0x1890E00");
    }

    [Token(Token = "0x6001FF4")]
    [Address(RVA = "0x1890F70", Offset = "0x188F970", VA = "0x181890F70")]
    private bool IsPointGood(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FF4 token=0x6001FF4 RVA=0x1890F70");
    }
}
