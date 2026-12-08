// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DCB")]
public abstract class BaseScreen<TController, TScreen, TType> : UIScreen
    where TController : ScreenManager<TType>.ScreenController<TController, TScreen>
    where TScreen : BaseScreen<TController, TScreen, TType>
    where TType : struct, Enum
{
    [Token(Token = "0x4013F34")]
    [FieldOffset(Offset = "0x0")]
    protected TController ScreenController;

    [Token(Token = "0x4013F35")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Destroyed__BackingField;

    [Token(Token = "0x17003B66")]
    public bool Destroyed
    {
        [Token(Token = "0x601779A")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601779A token=0x601779A RVA=unavailable"); }
        [Token(Token = "0x601779B")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601779B token=0x601779B RVA=unavailable"); }
    }

    [Token(Token = "0x601779C")]
    public abstract void Show(TController controller);

    [Token(Token = "0x601779D")]
    internal void Init(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601779D token=0x601779D RVA=unavailable");
    }

    [Token(Token = "0x601779E")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601779E token=0x601779E RVA=unavailable");
    }

    [Token(Token = "0x601779F")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601779F token=0x601779F RVA=unavailable");
    }

    [Token(Token = "0x60177A0")]
    protected BaseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060177A0 token=0x60177A0 RVA=unavailable");
    }
}
