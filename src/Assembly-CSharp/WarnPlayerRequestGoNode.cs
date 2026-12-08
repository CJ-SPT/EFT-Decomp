// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001D8")]
public class WarnPlayerRequestGoNode : MoveNode<CoreActionResultParams>
{
    [Token(Token = "0x4000921")]
    private const float CANT_FIND_WAY_SECONDS = 15f;

    [Token(Token = "0x4000922")]
    private const float DIST_TO_PLAYER = 3f;

    [Token(Token = "0x4000923")]
    [FieldOffset(Offset = "0x28")]
    private float _nextUpdTimer;

    [Token(Token = "0x4000924")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isFirstTryComplete;

    [Token(Token = "0x4000925")]
    [FieldOffset(Offset = "0x30")]
    private float _firstTimeTry;

    [Token(Token = "0x170002A5")]
    private WarnPlayerRequest Request
    {
        [Token(Token = "0x6000AAF")]
        [Address(RVA = "0x1E67870", Offset = "0x1E66270", VA = "0x181E67870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AAF token=0x6000AAF RVA=0x1E67870"); }
    }

    [Token(Token = "0x6000AB0")]
    [Address(RVA = "0x1E68110", Offset = "0x1E66B10", VA = "0x181E68110")]
    public WarnPlayerRequestGoNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB0 token=0x6000AB0 RVA=0x1E68110");
    }

    [Token(Token = "0x6000AB1")]
    [Address(RVA = "0x1E68160", Offset = "0x1E66B60", VA = "0x181E68160", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB1 token=0x6000AB1 RVA=0x1E68160");
    }

    [Token(Token = "0x6000AB2")]
    [Address(RVA = "0x1E681C0", Offset = "0x1E66BC0", VA = "0x181E681C0")]
    private void GoTo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB2 token=0x6000AB2 RVA=0x1E681C0");
    }

    [Token(Token = "0x6000AB3")]
    [Address(RVA = "0x1E68390", Offset = "0x1E66D90", VA = "0x181E68390")]
    private void RunTo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB3 token=0x6000AB3 RVA=0x1E68390");
    }

    [Token(Token = "0x6000AB4")]
    [Address(RVA = "0x1E68610", Offset = "0x1E67010", VA = "0x181E68610")]
    private void LookAround()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB4 token=0x6000AB4 RVA=0x1E68610");
    }

    [Token(Token = "0x6000AB5")]
    [Address(RVA = "0x1E686F0", Offset = "0x1E670F0", VA = "0x181E686F0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB5 token=0x6000AB5 RVA=0x1E686F0");
    }

    [Token(Token = "0x6000AB6")]
    [Address(RVA = "0x1E68770", Offset = "0x1E67170", VA = "0x181E68770")]
    private void ComeToPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB6 token=0x6000AB6 RVA=0x1E68770");
    }

    [Token(Token = "0x6000AB7")]
    [Address(RVA = "0x1E687B0", Offset = "0x1E671B0", VA = "0x181E687B0")]
    private bool RestartFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AB7 token=0x6000AB7 RVA=0x1E687B0");
    }
}
