// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000478")]
public abstract class ZryachiyAbstractLayer : ZryachiyBaseLayer
{
    [Serializable]
    [Token(Token = "0x2000479")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40017AF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40017B0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BodyPartCollider, bool> _003C_003E9__12_0;

        [Token(Token = "0x60021B1")]
        [Address(RVA = "0x1A38860", Offset = "0x1A37260", VA = "0x181A38860")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B1 token=0x60021B1 RVA=0x1A38860");
        }

        [Token(Token = "0x60021B2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B2 token=0x60021B2 RVA=0x6C2000");
        }

        [Token(Token = "0x60021B3")]
        [Address(RVA = "0x742100", Offset = "0x740B00", VA = "0x180742100")]
        internal bool _003CApplyShot_003Eb__12_0(BodyPartCollider x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B3 token=0x60021B3 RVA=0x742100");
        }
    }

    [Token(Token = "0x40017AA")]
    private const int SHOOT_TO_KILL = 4;

    [Token(Token = "0x40017AB")]
    private const int SHOT_DIST_TO_APPLY_SHOT = 4;

    [Token(Token = "0x40017AC")]
    [FieldOffset(Offset = "0x98")]
    private AIPlaceInfoLogicZryachiy _placeForCover;

    [Token(Token = "0x40017AD")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<int, int> _enemiesShoots;

    [Token(Token = "0x40017AE")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private int? _placeInfo__BackingField;

    [Token(Token = "0x17000581")]
    protected int? _placeInfo
    {
        [Token(Token = "0x60021A5")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A5 token=0x60021A5 RVA=0x702D20"); }
        [Token(Token = "0x60021A6")]
        [Address(RVA = "0x1A36850", Offset = "0x1A35250", VA = "0x181A36850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A6 token=0x60021A6 RVA=0x1A36850"); }
    }

    [Token(Token = "0x17000582")]
    public float SECONDS_CAN_TELERORT
    {
        [Token(Token = "0x60021A7")]
        [Address(RVA = "0x1A36860", Offset = "0x1A35260", VA = "0x181A36860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A7 token=0x60021A7 RVA=0x1A36860"); }
    }

    [Token(Token = "0x17000583")]
    private float PossibleFogToTp
    {
        [Token(Token = "0x60021AC")]
        [Address(RVA = "0x1A38140", Offset = "0x1A36B40", VA = "0x181A38140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AC token=0x60021AC RVA=0x1A38140"); }
    }

    [Token(Token = "0x60021A8")]
    [Address(RVA = "0x1A368A0", Offset = "0x1A352A0", VA = "0x181A368A0")]
    protected ZryachiyAbstractLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A8 token=0x60021A8 RVA=0x1A368A0");
    }

    [Token(Token = "0x60021A9")]
    [Address(RVA = "0x1A37010", Offset = "0x1A35A10", VA = "0x181A37010", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A9 token=0x60021A9 RVA=0x1A37010");
    }

    [Token(Token = "0x60021AA")]
    [Address(RVA = "0x1A370C0", Offset = "0x1A35AC0", VA = "0x181A370C0")]
    protected void ApplyShot(Player player, bool lethal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AA token=0x60021AA RVA=0x1A370C0");
    }

    [Token(Token = "0x60021AB")]
    [Address(RVA = "0x1A37A20", Offset = "0x1A36420", VA = "0x181A37A20")]
    protected bool CanTeleport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AB token=0x60021AB RVA=0x1A37A20");
    }

    [Token(Token = "0x60021AD")]
    [Address(RVA = "0x1A38180", Offset = "0x1A36B80", VA = "0x181A38180")]
    protected bool FogIsOk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AD token=0x60021AD RVA=0x1A38180");
    }

    [Token(Token = "0x60021AE")]
    [Address(RVA = "0x1A38240", Offset = "0x1A36C40", VA = "0x181A38240")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AE token=0x60021AE RVA=0x1A38240");
    }

    [Token(Token = "0x60021AF")]
    [Address(RVA = "0x1A385E0", Offset = "0x1A36FE0", VA = "0x181A385E0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021AF token=0x60021AF RVA=0x1A385E0");
    }

    [Token(Token = "0x60021B0")]
    [Address(RVA = "0x1A38770", Offset = "0x1A37170", VA = "0x181A38770")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eg__FindArea_007C10_0(AIPlaceInfoLogicZryachiy infoLogicZryachiy, AIPlaceInfo aiPlaceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021B0 token=0x60021B0 RVA=0x1A38770");
    }
}
