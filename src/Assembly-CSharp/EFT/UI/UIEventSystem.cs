// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003C8D")]
public class UIEventSystem : MonoBehaviour
{
    [Token(Token = "0x2003C8E")]
    public enum EWindowPriority
    {
        [Token(Token = "0x40138FA")]
        Normal,

        [Token(Token = "0x40138FB")]
        Message,

        [Token(Token = "0x40138FC")]
        Recovery,

        [Token(Token = "0x40138FD")]
        Critical,
    }

    [Token(Token = "0x2003C8F")]
    private sealed class WindowInputScope : IDisposable
    {
        [Token(Token = "0x40138FE")]
        [FieldOffset(Offset = "0x10")]
        public UIEventSystem System;

        [Token(Token = "0x40138FF")]
        [FieldOffset(Offset = "0x18")]
        public InputNode Owner;

        [Token(Token = "0x4013900")]
        [FieldOffset(Offset = "0x20")]
        public bool Modal;

        [Token(Token = "0x4013901")]
        [FieldOffset(Offset = "0x24")]
        public EWindowPriority Priority;

        [Token(Token = "0x4013902")]
        [FieldOffset(Offset = "0x28")]
        public CanvasGroup Group;

        [Token(Token = "0x4013903")]
        [FieldOffset(Offset = "0x30")]
        public bool Interactable;

        [Token(Token = "0x4013904")]
        [FieldOffset(Offset = "0x31")]
        public bool BlocksRaycasts;

        [Token(Token = "0x6017082")]
        [Address(RVA = "0x1756BB0", Offset = "0x17555B0", VA = "0x181756BB0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017082 token=0x6017082 RVA=0x1756BB0");
        }

        [Token(Token = "0x6017083")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WindowInputScope()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017083 token=0x6017083 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003C90")]
    [Flags]
    public enum EInputEnabler
    {
        [Token(Token = "0x4013906")]
        Notes = 1,

        [Token(Token = "0x4013907")]
        Console = 2,
    }

    [Token(Token = "0x2003C91")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4013908")]
        [FieldOffset(Offset = "0x10")]
        public InputNode owner;

        [Token(Token = "0x6017084")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017084 token=0x6017084 RVA=0x6C2000");
        }

        [Token(Token = "0x6017085")]
        [Address(RVA = "0x1756DF0", Offset = "0x17557F0", VA = "0x181756DF0")]
        internal bool _003CSelectWindow_003Eb__0(WindowInputScope window)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017085 token=0x6017085 RVA=0x1756DF0");
        }
    }

    [Token(Token = "0x40138F3")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<WindowInputScope> _windows;

    [Token(Token = "0x40138F4")]
    [FieldOffset(Offset = "0x0")]
    private static UIEventSystem _instance;

    [Token(Token = "0x40138F5")]
    [FieldOffset(Offset = "0x28")]
    private EventSystem _eventSystem;

    [Token(Token = "0x40138F6")]
    [FieldOffset(Offset = "0x30")]
    private StandaloneInputModule _standaloneInputModule;

    [Token(Token = "0x40138F7")]
    [FieldOffset(Offset = "0x38")]
    private EInputEnabler _temporaryEnabler;

    [Token(Token = "0x40138F8")]
    [FieldOffset(Offset = "0x3C")]
    private bool _isEnabled;

    [Token(Token = "0x17003A87")]
    public static UIEventSystem Instance
    {
        [Token(Token = "0x6017074")]
        [Address(RVA = "0x1755490", Offset = "0x1753E90", VA = "0x181755490")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017074 token=0x6017074 RVA=0x1755490"); }
    }

    [Token(Token = "0x17003A88")]
    private EventSystem EventSystem
    {
        [Token(Token = "0x6017075")]
        [Address(RVA = "0x17556E0", Offset = "0x17540E0", VA = "0x1817556E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017075 token=0x6017075 RVA=0x17556E0"); }
    }

    [Token(Token = "0x17003A89")]
    private StandaloneInputModule StandaloneInputModule
    {
        [Token(Token = "0x6017076")]
        [Address(RVA = "0x1755850", Offset = "0x1754250", VA = "0x181755850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017076 token=0x6017076 RVA=0x1755850"); }
    }

    [Token(Token = "0x17003A8A")]
    public bool HasModalWindow
    {
        [Token(Token = "0x601707B")]
        [Address(RVA = "0x1756160", Offset = "0x1754B60", VA = "0x181756160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707B token=0x601707B RVA=0x1756160"); }
    }

    [Token(Token = "0x6017077")]
    [Address(RVA = "0x17559C0", Offset = "0x17543C0", VA = "0x1817559C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017077 token=0x6017077 RVA=0x17559C0");
    }

    [Token(Token = "0x6017078")]
    [Address(RVA = "0x1755A90", Offset = "0x1754490", VA = "0x181755A90")]
    public IDisposable AcquireWindowInput(InputNode owner, bool modal, EWindowPriority priority = EWindowPriority.Normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017078 token=0x6017078 RVA=0x1755A90");
    }

    [Token(Token = "0x6017079")]
    [Address(RVA = "0x1755E40", Offset = "0x1754840", VA = "0x181755E40")]
    public void SelectWindow(InputNode owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017079 token=0x6017079 RVA=0x1755E40");
    }

    [Token(Token = "0x601707A")]
    [Address(RVA = "0x1756000", Offset = "0x1754A00", VA = "0x181756000")]
    public bool CanProcessWindowInput(InputNode owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707A token=0x601707A RVA=0x1756000");
    }

    [Token(Token = "0x601707C")]
    [Address(RVA = "0x1756180", Offset = "0x1754B80", VA = "0x181756180")]
    private WindowInputScope TopModal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707C token=0x601707C RVA=0x1756180");
    }

    [Token(Token = "0x601707D")]
    [Address(RVA = "0x1756400", Offset = "0x1754E00", VA = "0x181756400")]
    public void SetTemporaryStatus(EInputEnabler enabler, bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707D token=0x601707D RVA=0x1756400");
    }

    [Token(Token = "0x601707E")]
    [Address(RVA = "0x1756430", Offset = "0x1754E30", VA = "0x181756430")]
    public void Enable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707E token=0x601707E RVA=0x1756430");
    }

    [Token(Token = "0x601707F")]
    [Address(RVA = "0x1756450", Offset = "0x1754E50", VA = "0x181756450")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601707F token=0x601707F RVA=0x1756450");
    }

    [Token(Token = "0x6017080")]
    [Address(RVA = "0x1756470", Offset = "0x1754E70", VA = "0x181756470")]
    private void UpdateActiveness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017080 token=0x6017080 RVA=0x1756470");
    }

    [Token(Token = "0x6017081")]
    [Address(RVA = "0x1756AB0", Offset = "0x17554B0", VA = "0x181756AB0")]
    public UIEventSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017081 token=0x6017081 RVA=0x1756AB0");
    }
}
