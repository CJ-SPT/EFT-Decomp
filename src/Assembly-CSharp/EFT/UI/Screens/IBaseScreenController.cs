// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DC0")]
public interface IBaseScreenController<TScreenType> : IScreenController<TScreenType>
    where TScreenType : struct, Enum
{
    [Token(Token = "0x17003B4E")]
    bool Root
    {
        [Token(Token = "0x601772B")]
        get;
    }

    [Token(Token = "0x17003B4F")]
    bool Queued
    {
        [Token(Token = "0x601772C")]
        get;
    }

    [Token(Token = "0x17003B50")]
    bool KeyScreen
    {
        [Token(Token = "0x601772D")]
        get;
    }

    [Token(Token = "0x17003B51")]
    bool Disabled
    {
        [Token(Token = "0x601772E")]
        set;
    }

    [Token(Token = "0x17003B52")]
    IBaseScreenController<TScreenType> PreviousScreen
    {
        [Token(Token = "0x601772F")]
        get;
    }

    [Token(Token = "0x17003B53")]
    IBaseScreenController<TScreenType> RootScreen
    {
        [Token(Token = "0x6017730")]
        get;
    }

    [Token(Token = "0x6017731")]
    void RestoreScreen();

    [Token(Token = "0x6017732")]
    void ShowScreenAsPrevious();

    [Token(Token = "0x6017733")]
    void QueueScreen(EScreenState screenState);

    [Token(Token = "0x6017734")]
    void ShowScreen(EScreenState screenState);

    [Token(Token = "0x6017735")]
    Task<bool> ShowPreviousKeyScreen();

    [Token(Token = "0x6017736")]
    Task<bool> ReturnToRootScreen();

    [Token(Token = "0x6017737")]
    Task<bool> CloseSelf(bool forced);

    [Token(Token = "0x6017738")]
    void CloseScreenForced();
}
