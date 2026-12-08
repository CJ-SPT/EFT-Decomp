// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000588")]
public class BotGesture : BotData
{
    [Token(Token = "0x2000589")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4001E70")]
        [FieldOffset(Offset = "0x10")]
        public AIGestusRequest request;

        [Token(Token = "0x6002931")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002931 token=0x6002931 RVA=0x6C2000");
        }

        [Token(Token = "0x6002932")]
        [Address(RVA = "0x1B1C6A0", Offset = "0x1B1B0A0", VA = "0x181B1C6A0")]
        internal bool _003CTryAddRequest_003Eb__0(EInteraction x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002932 token=0x6002932 RVA=0x1B1C6A0");
        }
    }

    [Token(Token = "0x4001E6C")]
    [FieldOffset(Offset = "0x18")]
    public AIGestusRequest CurRequest;

    [Token(Token = "0x4001E6D")]
    [FieldOffset(Offset = "0x20")]
    private float _nextPosibleGestus;

    [Token(Token = "0x4001E6E")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<EInteraction> executedTypes;

    [Token(Token = "0x4001E6F")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<string, List<EInteraction>> history;

    [Token(Token = "0x6002928")]
    [Address(RVA = "0x1B1B240", Offset = "0x1B19C40", VA = "0x181B1B240")]
    public BotGesture(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002928 token=0x6002928 RVA=0x1B1B240");
    }

    [Token(Token = "0x6002929")]
    [Address(RVA = "0x1B1B410", Offset = "0x1B19E10", VA = "0x181B1B410")]
    public void StartExecuteCur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002929 token=0x6002929 RVA=0x1B1B410");
    }

    [Token(Token = "0x600292A")]
    [Address(RVA = "0x1B1B4E0", Offset = "0x1B19EE0", VA = "0x181B1B4E0")]
    public void StartSecondPart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292A token=0x600292A RVA=0x1B1B4E0");
    }

    [Token(Token = "0x600292B")]
    [Address(RVA = "0x1B1B710", Offset = "0x1B1A110", VA = "0x181B1B710")]
    public void TryGestus(EInteraction gesture, bool withAimingDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292B token=0x600292B RVA=0x1B1B710");
    }

    [Token(Token = "0x600292C")]
    [Address(RVA = "0x1B1B940", Offset = "0x1B1A340", VA = "0x181B1B940")]
    public bool HaveRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292C token=0x600292C RVA=0x1B1B940");
    }

    [Token(Token = "0x600292D")]
    [Address(RVA = "0x1B1BA70", Offset = "0x1B1A470", VA = "0x181B1BA70")]
    public bool CurRequestExecuting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292D token=0x600292D RVA=0x1B1BA70");
    }

    [Token(Token = "0x600292E")]
    [Address(RVA = "0x1B1BAB0", Offset = "0x1B1A4B0", VA = "0x181B1BAB0")]
    public void TryAddRequest(AIGestusRequest request, bool force, bool withCheckDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292E token=0x600292E RVA=0x1B1BAB0");
    }

    [Token(Token = "0x600292F")]
    [Address(RVA = "0x1B1C0A0", Offset = "0x1B1AAA0", VA = "0x181B1C0A0")]
    private void ApplyRequest(AIGestusRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600292F token=0x600292F RVA=0x1B1C0A0");
    }

    [Token(Token = "0x6002930")]
    [Address(RVA = "0x1B1C4B0", Offset = "0x1B1AEB0", VA = "0x181B1C4B0")]
    private int CalcGetOffGestures(List<EInteraction> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002930 token=0x6002930 RVA=0x1B1C4B0");
    }
}
