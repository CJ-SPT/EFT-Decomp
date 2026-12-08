// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Customization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A82")]
[UsedImplicitly]
public sealed class VoiceSelector : UIElement
{
    [Serializable]
    [Token(Token = "0x2003A83")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012E47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012E48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<CustomizationPlayerVoice, string> _003C_003E9__10_0;

        [Token(Token = "0x4012E49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<(string name, string localizationKey), string> _003C_003E9__11_2;

        [Token(Token = "0x6016575")]
        [Address(RVA = "0x163A2D0", Offset = "0x1638CD0", VA = "0x18163A2D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016575 token=0x6016575 RVA=0x163A2D0");
        }

        [Token(Token = "0x6016576")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016576 token=0x6016576 RVA=0x6C2000");
        }

        [Token(Token = "0x6016577")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal string _003CInitialize_003Eb__10_0(CustomizationPlayerVoice voice)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016577 token=0x6016577 RVA=0x9C74B0");
        }

        [Token(Token = "0x6016578")]
        [Address(RVA = "0x163A370", Offset = "0x1638D70", VA = "0x18163A370")]
        internal string _003CShow_003Eb__11_2((string name, string localizationKey) x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016578 token=0x6016578 RVA=0x163A370");
        }
    }

    [Token(Token = "0x2003A84")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4012E4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string voiceName;

        [Token(Token = "0x6016579")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016579 token=0x6016579 RVA=0x6C2000");
        }

        [Token(Token = "0x601657A")]
        [Address(RVA = "0x9CE420", Offset = "0x9CCE20", VA = "0x1809CE420")]
        internal bool _003CChangeVoiceAsync_003Eb__0(CustomizationPlayerVoice v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657A token=0x601657A RVA=0x9CE420");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A85")]
    [CompilerGenerated]
    private struct _003CChangeVoiceAsync_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4012E4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012E4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012E4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public VoiceSelector _003C_003E4__this;

        [Token(Token = "0x4012E4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003CselectedIndex_003E5__2;

        [Token(Token = "0x4012E4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601657B")]
        [Address(RVA = "0x163A3F0", Offset = "0x1638DF0", VA = "0x18163A3F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657B token=0x601657B RVA=0x163A3F0");
        }

        [Token(Token = "0x601657C")]
        [Address(RVA = "0x163A890", Offset = "0x1639290", VA = "0x18163A890", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601657C token=0x601657C RVA=0x163A890");
        }
    }

    [Token(Token = "0x4012E3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DropDownBox _dropdown;

    [Token(Token = "0x4012E3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DefaultUIButton _button;

    [Token(Token = "0x4012E3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x4012E40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CanvasGroup _changeVoiceCanvas;

    [Token(Token = "0x4012E41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly List<(string name, string localizationKey)> _availableVoices;

    [Token(Token = "0x4012E42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private int _currentAppliedVoiceIndex;

    [Token(Token = "0x4012E43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private int _selectedVoiceIndex;

    [Token(Token = "0x4012E44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private VoicePreviewSpeaker _voicePreviewSpeaker;

    [Token(Token = "0x4012E45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Func<MongoID, Task<bool>> _onVoiceChanged;

    [Token(Token = "0x4012E46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private CustomizationPlayerVoice[] _allVoices;

    [Token(Token = "0x601656B")]
    [Address(RVA = "0x1639150", Offset = "0x1637B50", VA = "0x181639150")]
    public void Initialize(string currentVoice, EPlayerSide side, Func<MongoID, Task<bool>> onVoiceChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656B token=0x601656B RVA=0x1639150");
    }

    [Token(Token = "0x601656C")]
    [Address(RVA = "0x1639600", Offset = "0x1638000", VA = "0x181639600")]
    public void Show(bool profileIsFree)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656C token=0x601656C RVA=0x1639600");
    }

    [Token(Token = "0x601656D")]
    [Address(RVA = "0x1639970", Offset = "0x1638370", VA = "0x181639970")]
    private void DropdownValueChanged(int currentIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656D token=0x601656D RVA=0x1639970");
    }

    [Token(Token = "0x601656E")]
    [Address(RVA = "0x1639AE0", Offset = "0x16384E0", VA = "0x181639AE0")]
    private void SetChangeButtonAvailable(bool currentSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656E token=0x601656E RVA=0x1639AE0");
    }

    [Token(Token = "0x601656F")]
    [Address(RVA = "0x1639B10", Offset = "0x1638510", VA = "0x181639B10")]
    [AsyncStateMachine(typeof(_003CChangeVoiceAsync_003Ed__14))]
    private Task ChangeVoiceAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601656F token=0x601656F RVA=0x1639B10");
    }

    [Token(Token = "0x6016570")]
    [Address(RVA = "0x1639CC0", Offset = "0x16386C0", VA = "0x181639CC0")]
    private void UpdateLoaderStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016570 token=0x6016570 RVA=0x1639CC0");
    }

    [Token(Token = "0x6016571")]
    [Address(RVA = "0x1639D20", Offset = "0x1638720", VA = "0x181639D20", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016571 token=0x6016571 RVA=0x1639D20");
    }

    [Token(Token = "0x6016572")]
    [Address(RVA = "0x1639DC0", Offset = "0x16387C0", VA = "0x181639DC0")]
    public VoiceSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016572 token=0x6016572 RVA=0x1639DC0");
    }

    [Token(Token = "0x6016573")]
    [Address(RVA = "0x1639E90", Offset = "0x1638890", VA = "0x181639E90")]
    [CompilerGenerated]
    private IEnumerable<string> _003CShow_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016573 token=0x6016573 RVA=0x1639E90");
    }

    [Token(Token = "0x6016574")]
    [Address(RVA = "0x163A090", Offset = "0x1638A90", VA = "0x18163A090")]
    [CompilerGenerated]
    private void _003CShow_003Eb__11_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016574 token=0x6016574 RVA=0x163A090");
    }
}
