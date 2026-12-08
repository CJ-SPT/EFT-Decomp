// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20005DF")]
public class AIDataRequestController
{
    [Token(Token = "0x20005E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400202D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotRequestType type;

        [Token(Token = "0x6002C3C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3C token=0x6002C3C RVA=0x6C2000");
        }

        [Token(Token = "0x6002C3D")]
        [Address(RVA = "0xD16760", Offset = "0xD15160", VA = "0x180D16760")]
        internal bool _003CCanAddByCount_003Eb__0(BotRequest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3D token=0x6002C3D RVA=0xD16760");
        }
    }

    [Token(Token = "0x20005E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400202E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotRequest exeptThis;

        [Token(Token = "0x6002C3E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3E token=0x6002C3E RVA=0x6C2000");
        }

        [Token(Token = "0x6002C3F")]
        [Address(RVA = "0x11620C0", Offset = "0x1160AC0", VA = "0x1811620C0")]
        internal bool _003CDisposeAll_003Eb__0(BotRequest x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3F token=0x6002C3F RVA=0x11620C0");
        }
    }

    [Token(Token = "0x4002029")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<BotRequest> _currentRequests;

    [Token(Token = "0x400202A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _nextCheckRequestsToEnd;

    [Token(Token = "0x400202B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly AIData _aiData;

    [Token(Token = "0x400202C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private BotRequest ActivatedRequest__BackingField;

    [Token(Token = "0x17000707")]
    public int RequestsCount
    {
        [Token(Token = "0x6002C31")]
        [Address(RVA = "0x1B77910", Offset = "0x1B76310", VA = "0x181B77910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C31 token=0x6002C31 RVA=0x1B77910"); }
    }

    [Token(Token = "0x17000708")]
    public BotRequest ActivatedRequest
    {
        [Token(Token = "0x6002C32")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002C32 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActivatedRequest__BackingField;
        }
        [Token(Token = "0x6002C33")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C33 token=0x6002C33 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6002C34")]
    [Address(RVA = "0x1B77960", Offset = "0x1B76360", VA = "0x181B77960")]
    public AIDataRequestController(AIData aiData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C34 token=0x6002C34 RVA=0x1B77960");
    }

    [Token(Token = "0x6002C35")]
    [Address(RVA = "0x1B77B10", Offset = "0x1B76510", VA = "0x181B77B10")]
    public bool TryAdd(BotRequest request, BotGroupRequestController groupRequestController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C35 token=0x6002C35 RVA=0x1B77B10");
    }

    [Token(Token = "0x6002C36")]
    [Address(RVA = "0x1B77D60", Offset = "0x1B76760", VA = "0x181B77D60")]
    public bool CanAddByCount(BotRequestType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C36 token=0x6002C36 RVA=0x1B77D60");
    }

    [Token(Token = "0x6002C37")]
    [Address(RVA = "0x1B78130", Offset = "0x1B76B30", VA = "0x181B78130")]
    public void MyRequestTaken(BotRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C37 token=0x6002C37 RVA=0x1B78130");
    }

    [Token(Token = "0x6002C38")]
    [Address(RVA = "0x1B78240", Offset = "0x1B76C40", VA = "0x181B78240")]
    public void CheckOnEndByRequester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C38 token=0x6002C38 RVA=0x1B78240");
    }

    [Token(Token = "0x6002C39")]
    [Address(RVA = "0x1B78470", Offset = "0x1B76E70", VA = "0x181B78470")]
    public void Dispose(BotRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C39 token=0x6002C39 RVA=0x1B78470");
    }

    [Token(Token = "0x6002C3A")]
    [Address(RVA = "0x1B787D0", Offset = "0x1B771D0", VA = "0x181B787D0")]
    public void DisposeAll([Optional] BotRequest exeptThis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3A token=0x6002C3A RVA=0x1B787D0");
    }

    [Token(Token = "0x6002C3B")]
    [Address(RVA = "0x1B78A00", Offset = "0x1B77400", VA = "0x181B78A00")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002C3B token=0x6002C3B RVA=0x1B78A00");
    }
}
