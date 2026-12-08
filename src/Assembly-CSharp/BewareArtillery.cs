// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20002CC")]
public class BewareArtillery : BotData
{
    [Serializable]
    [Token(Token = "0x20002CD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000E6D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000E6E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__7_0;

        [Token(Token = "0x60010B2")]
        [Address(RVA = "0x244AB50", Offset = "0x2449550", VA = "0x18244AB50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B2 token=0x60010B2 RVA=0x244AB50");
        }

        [Token(Token = "0x60010B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B3 token=0x60010B3 RVA=0x6C2000");
        }

        [Token(Token = "0x60010B4")]
        [Address(RVA = "0x244ABF0", Offset = "0x24495F0", VA = "0x18244ABF0")]
        internal bool _003CCalcAndSetCover_003Eb__7_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B4 token=0x60010B4 RVA=0x244ABF0");
        }
    }

    [Token(Token = "0x4000E68")]
    private const string LOG_TAG = "beware_art_node";

    [Token(Token = "0x4000E69")]
    [FieldOffset(Offset = "0x18")]
    private (float nextCheck, bool lastResult) _lineCastResult;

    [Token(Token = "0x4000E6A")]
    [FieldOffset(Offset = "0x20")]
    private bool _lastSafeResult;

    [Token(Token = "0x4000E6B")]
    [FieldOffset(Offset = "0x24")]
    private float _coverSaveAndHasPathLastCheckTime;

    [Token(Token = "0x4000E6C")]
    [FieldOffset(Offset = "0x28")]
    private float _lastFindNewCoverTime;

    [Token(Token = "0x60010AE")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BewareArtillery(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AE token=0x60010AE RVA=0x700780");
    }

    [Token(Token = "0x60010AF")]
    [Address(RVA = "0x2449A80", Offset = "0x2448480", VA = "0x182449A80")]
    public void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AF token=0x60010AF RVA=0x2449A80");
    }

    [Token(Token = "0x60010B0")]
    [Address(RVA = "0x2449AD0", Offset = "0x24484D0", VA = "0x182449AD0")]
    private void CalcAndSetCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B0 token=0x60010B0 RVA=0x2449AD0");
    }

    [Token(Token = "0x60010B1")]
    [Address(RVA = "0x244AB10", Offset = "0x2449510", VA = "0x18244AB10")]
    public bool IsCoverSafe(CustomNavigationPoint cover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B1 token=0x60010B1 RVA=0x244AB10");
    }
}
