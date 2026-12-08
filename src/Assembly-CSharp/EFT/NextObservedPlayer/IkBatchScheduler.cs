// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RootMotion.FinalIK;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A73")]
public static class IkBatchScheduler
{
    [Token(Token = "0x400EA17")]
    [FieldOffset(Offset = "0x0")]
    private static int _frame;

    [Token(Token = "0x400EA18")]
    [FieldOffset(Offset = "0x4")]
    private static int _lastExecutedFullBodyCount;

    [Token(Token = "0x400EA19")]
    [FieldOffset(Offset = "0x8")]
    private static int _limbExecutedFrame;

    [Token(Token = "0x400EA1A")]
    [FieldOffset(Offset = "0xC")]
    private static int _pelvisFootExecutedFrame;

    [Token(Token = "0x400EA1B")]
    [FieldOffset(Offset = "0x10")]
    private static int _spineExecutedFrame;

    [Token(Token = "0x6010934")]
    [Address(RVA = "0xF63710", Offset = "0xF62110", VA = "0x180F63710")]
    public static void BeginFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010934 token=0x6010934 RVA=0xF63710");
    }

    [Token(Token = "0x6010935")]
    [Address(RVA = "0xF63AB0", Offset = "0xF624B0", VA = "0x180F63AB0")]
    public static bool RegisterFullBody(FullBodyBipedIK fbbik, out int batchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010935 token=0x6010935 RVA=0xF63AB0");
    }

    [Token(Token = "0x6010936")]
    [Address(RVA = "0xF63BC0", Offset = "0xF625C0", VA = "0x180F63BC0")]
    public static bool RegisterFullBody(FullBodyBipedIK fbbik, in ObservedPlayerBodyReactionFrameInput reactionInput, out int batchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010936 token=0x6010936 RVA=0xF63BC0");
    }

    [Token(Token = "0x6010937")]
    [Address(RVA = "0xF63C60", Offset = "0xF62660", VA = "0x180F63C60")]
    public static void RegisterSpineReaction(in ObservedPlayerBodyReactionFrameInput reactionInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010937 token=0x6010937 RVA=0xF63C60");
    }

    [Token(Token = "0x6010938")]
    [Address(RVA = "0xF63E30", Offset = "0xF62830", VA = "0x180F63E30")]
    public static void RegisterPelvisFootReaction(in ObservedPlayerBodyReactionFrameInput reactionInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010938 token=0x6010938 RVA=0xF63E30");
    }

    [Token(Token = "0x6010939")]
    [Address(RVA = "0xF63EB0", Offset = "0xF628B0", VA = "0x180F63EB0")]
    public static void ExecuteFullBodyStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010939 token=0x6010939 RVA=0xF63EB0");
    }

    [Token(Token = "0x601093A")]
    [Address(RVA = "0xF63FE0", Offset = "0xF629E0", VA = "0x180F63FE0")]
    public static void ExecuteSpineReactionStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093A token=0x601093A RVA=0xF63FE0");
    }

    [Token(Token = "0x601093B")]
    [Address(RVA = "0xF64120", Offset = "0xF62B20", VA = "0x180F64120")]
    public static void ExecutePelvisFootReactionStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093B token=0x601093B RVA=0xF64120");
    }

    [Token(Token = "0x601093C")]
    [Address(RVA = "0xF641D0", Offset = "0xF62BD0", VA = "0x180F641D0")]
    public static void ExecuteObservedLimbStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093C token=0x601093C RVA=0xF641D0");
    }

    [Token(Token = "0x601093D")]
    [Address(RVA = "0xF64280", Offset = "0xF62C80", VA = "0x180F64280")]
    static IkBatchScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093D token=0x601093D RVA=0xF64280");
    }
}
