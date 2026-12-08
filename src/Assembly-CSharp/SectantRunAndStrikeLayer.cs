// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000455")]
public class SectantRunAndStrikeLayer : AbstractSectantLayerFight
{
    [Token(Token = "0x40016BE")]
    private const float DIST_TO_SHOOT_ANYWAY = 14f;

    [Token(Token = "0x40016BF")]
    private const float SHOOT_PERIOD = 4f;

    [Token(Token = "0x40016C0")]
    [FieldOffset(Offset = "0x90")]
    private float _nextPosibleStartShoot;

    [Token(Token = "0x40016C1")]
    [FieldOffset(Offset = "0x94")]
    private float _startShootFromPlace;

    [Token(Token = "0x40016C2")]
    [FieldOffset(Offset = "0x98")]
    private readonly float _shootFromPlacePeriod;

    [Token(Token = "0x40016C3")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x17000574")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6002010")]
        [Address(RVA = "0xDC9A00", Offset = "0xDC8400", VA = "0x180DC9A00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002010 nativeRVA=0xDC9A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6002011")]
        [Address(RVA = "0x1894780", Offset = "0x1893180", VA = "0x181894780")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002011 nativeRVA=0x1894780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x6002012")]
    [Address(RVA = "0x1894790", Offset = "0x1893190", VA = "0x181894790")]
    public SectantRunAndStrikeLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002012 token=0x6002012 RVA=0x1894790");
    }

    [Token(Token = "0x6002013")]
    [Address(RVA = "0x18947B0", Offset = "0x18931B0", VA = "0x1818947B0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002013 token=0x6002013 RVA=0x18947B0");
    }

    [Token(Token = "0x6002014")]
    [Address(RVA = "0x18949C0", Offset = "0x18933C0", VA = "0x1818949C0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002014 token=0x6002014 RVA=0x18949C0");
    }

    [Token(Token = "0x6002015")]
    [Address(RVA = "0x18949F0", Offset = "0x18933F0", VA = "0x1818949F0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002015 token=0x6002015 RVA=0x18949F0");
    }

    [Token(Token = "0x6002016")]
    [Address(RVA = "0x1894A30", Offset = "0x1893430", VA = "0x181894A30", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002016 token=0x6002016 RVA=0x1894A30");
    }

    [Token(Token = "0x6002017")]
    [Address(RVA = "0x1894A60", Offset = "0x1893460", VA = "0x181894A60", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002017 token=0x6002017 RVA=0x1894A60");
    }

    [Token(Token = "0x6002018")]
    [Address(RVA = "0x1894B80", Offset = "0x1893580", VA = "0x181894B80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002018 token=0x6002018 RVA=0x1894B80");
    }

    [Token(Token = "0x6002019")]
    [Address(RVA = "0x1894C80", Offset = "0x1893680", VA = "0x181894C80", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002019 token=0x6002019 RVA=0x1894C80");
    }

    [Token(Token = "0x600201A")]
    [Address(RVA = "0x1894D20", Offset = "0x1893720", VA = "0x181894D20")]
    private bool CheckIsGoodForHide(CustomNavigationPoint pointOfSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600201A token=0x600201A RVA=0x1894D20");
    }

    [Token(Token = "0x600201B")]
    [Address(RVA = "0x1894DD0", Offset = "0x18937D0", VA = "0x181894DD0")]
    private bool CanShootNextFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600201B token=0x600201B RVA=0x1894DD0");
    }

    [Token(Token = "0x600201C")]
    [Address(RVA = "0x1894EB0", Offset = "0x18938B0", VA = "0x181894EB0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600201C token=0x600201C RVA=0x1894EB0");
    }
}
