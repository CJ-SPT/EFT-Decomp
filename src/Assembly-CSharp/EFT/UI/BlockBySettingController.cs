// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Bsg.GameSettings;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CA4")]
public sealed class BlockBySettingController<T> : BlockControllerBase
{
    [Token(Token = "0x4013941")]
    [FieldOffset(Offset = "0x0")]
    private GameSetting<T> _setting;

    [Token(Token = "0x4013942")]
    [FieldOffset(Offset = "0x0")]
    private Func<T, bool> _isBlockingFunc;

    [Token(Token = "0x60170D9")]
    public BlockBySettingController(
        GameSetting<T> setting,
        Func<T, bool> isBlockingFunc,
        CompositeDisposable dispose,
        string blockKey,
        string blockReason
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D9 token=0x60170D9 RVA=unavailable");
    }

    [Token(Token = "0x60170DA")]
    public void Validate(T settingValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DA token=0x60170DA RVA=unavailable");
    }

    [Token(Token = "0x60170DB")]
    protected override bool IsBlocking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DB token=0x60170DB RVA=unavailable");
    }

    [Token(Token = "0x60170DC")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170DC token=0x60170DC RVA=unavailable");
    }
}
