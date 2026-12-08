// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.Console.Core;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.Console.Commands;

[Token(Token = "0x200237E")]
[ConsoleCommand("ui.waitscreen", "", null, "", new string[] { })]
public class WaitScreenCommand : AsyncCommand
{
    [Token(Token = "0x400CB30")]
    [FieldOffset(Offset = "0x18")]
    private EEftScreenType _eftScreenType;

    [Token(Token = "0x1700201C")]
    public override object[] ArgumentsValue
    {
        [Token(Token = "0x600E1FA")]
        [Address(RVA = "0xC86B90", Offset = "0xC85590", VA = "0x180C86B90", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1FA token=0x600E1FA RVA=0xC86B90"); }
    }

    [Token(Token = "0x600E1FB")]
    [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
    public WaitScreenCommand(EEftScreenType eftScreenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1FB token=0x600E1FB RVA=0x7D6760");
    }

    [Token(Token = "0x600E1FC")]
    [Address(RVA = "0xC86C50", Offset = "0xC85650", VA = "0x180C86C50", Slot = "7")]
    public override Task Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1FC token=0x600E1FC RVA=0xC86C50");
    }
}
