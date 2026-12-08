// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002134")]
public sealed class DummyPlayerInputTranslator : IPlayerInputTranslator
{
    [Token(Token = "0x400C01A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<bool> m_OnMumbleStatusChanged;

    [Token(Token = "0x400C01B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<int, bool> m_OnMakeBindAction;

    [Token(Token = "0x400C01C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<bool> m_OnMumbleDropdownStatusChanged;

    [Token(Token = "0x400C01D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnQuickMumble;

    [Token(Token = "0x1400027A")]
    public event Action<bool> OnMumbleStatusChanged
    {
        [Token(Token = "0x600D6F5")]
        [Address(RVA = "0xB84D30", Offset = "0xB83730", VA = "0x180B84D30", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6F5 token=0x600D6F5 RVA=0xB84D30"); }
        [Token(Token = "0x600D6F6")]
        [Address(RVA = "0xB84E40", Offset = "0xB83840", VA = "0x180B84E40", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6F6 token=0x600D6F6 RVA=0xB84E40"); }
    }

    [Token(Token = "0x1400027B")]
    public event Action<int, bool> OnMakeBindAction
    {
        [Token(Token = "0x600D6F7")]
        [Address(RVA = "0xB84F50", Offset = "0xB83950", VA = "0x180B84F50", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6F7 token=0x600D6F7 RVA=0xB84F50"); }
        [Token(Token = "0x600D6F8")]
        [Address(RVA = "0xB85060", Offset = "0xB83A60", VA = "0x180B85060", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6F8 token=0x600D6F8 RVA=0xB85060"); }
    }

    [Token(Token = "0x1400027C")]
    public event Action<bool> OnMumbleDropdownStatusChanged
    {
        [Token(Token = "0x600D6F9")]
        [Address(RVA = "0xB85170", Offset = "0xB83B70", VA = "0x180B85170", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6F9 token=0x600D6F9 RVA=0xB85170"); }
        [Token(Token = "0x600D6FA")]
        [Address(RVA = "0xB85280", Offset = "0xB83C80", VA = "0x180B85280", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FA token=0x600D6FA RVA=0xB85280"); }
    }

    [Token(Token = "0x1400027D")]
    public event Action OnQuickMumble
    {
        [Token(Token = "0x600D6FB")]
        [Address(RVA = "0xB85390", Offset = "0xB83D90", VA = "0x180B85390", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FB token=0x600D6FB RVA=0xB85390"); }
        [Token(Token = "0x600D6FC")]
        [Address(RVA = "0xB85480", Offset = "0xB83E80", VA = "0x180B85480", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FC token=0x600D6FC RVA=0xB85480"); }
    }

    [Token(Token = "0x600D6FD")]
    [Address(RVA = "0xB85570", Offset = "0xB83F70", VA = "0x180B85570", Slot = "12")]
    public InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FD token=0x600D6FD RVA=0xB85570");
    }

    [Token(Token = "0x600D6FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FE token=0x600D6FE RVA=0x6C2000");
    }

    [Token(Token = "0x600D6FF")]
    [Address(RVA = "0xB856B0", Offset = "0xB840B0", VA = "0x180B856B0")]
    private void UseRecorder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6FF token=0x600D6FF RVA=0xB856B0");
    }

    [Token(Token = "0x600D700")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DummyPlayerInputTranslator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D700 token=0x600D700 RVA=0x6C2000");
    }
}
