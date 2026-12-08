// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Quests;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003AFA")]
public class NotesTaskDescription : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003AFB")]
    [CompilerGenerated]
    private struct _003CLoadSprite_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4013086")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013087")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013088")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Quest quest;

        [Token(Token = "0x4013089")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IImageLoader session;

        [Token(Token = "0x401308A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public NotesTaskDescription _003C_003E4__this;

        [Token(Token = "0x401308B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601679D")]
        [Address(RVA = "0x16681B0", Offset = "0x1666BB0", VA = "0x1816681B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679D token=0x601679D RVA=0x16681B0");
        }

        [Token(Token = "0x601679E")]
        [Address(RVA = "0x1668620", Offset = "0x1667020", VA = "0x181668620", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679E token=0x601679E RVA=0x1668620");
        }
    }

    [Token(Token = "0x4013074")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x4013075")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _location;

    [Token(Token = "0x4013076")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _scavIdentification;

    [Token(Token = "0x4013077")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _descriptionContainer;

    [Token(Token = "0x4013078")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _description;

    [Token(Token = "0x4013079")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Image _titleBack;

    [Token(Token = "0x401307A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _status;

    [Token(Token = "0x401307B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x401307C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _questImage;

    [Token(Token = "0x401307D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _typeIcon;

    [Token(Token = "0x401307E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_Text _type;

    [Token(Token = "0x401307F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _lockedIcon;

    [Token(Token = "0x4013080")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _timeIcon;

    [Token(Token = "0x4013081")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TMP_Text _timeLimitedText;

    [Token(Token = "0x4013082")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _dailyBackground;

    [Token(Token = "0x4013083")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private QuestTierAccessoryIconView _tierAccessoryIconView;

    [Token(Token = "0x4013084")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private ColorMap _titleBackColors;

    [Token(Token = "0x4013085")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private ColorMap _textColors;

    [Token(Token = "0x6016799")]
    [Address(RVA = "0x1666580", Offset = "0x1664F80", VA = "0x181666580")]
    internal void Show(Quest quest, IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016799 token=0x6016799 RVA=0x1666580");
    }

    [Token(Token = "0x601679A")]
    [Address(RVA = "0x1666C90", Offset = "0x1665690", VA = "0x181666C90")]
    [AsyncStateMachine(typeof(_003CLoadSprite_003Ed__19))]
    private Task LoadSprite(Quest quest, IImageLoader session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679A token=0x601679A RVA=0x1666C90");
    }

    [Token(Token = "0x601679B")]
    [Address(RVA = "0x1666F00", Offset = "0x1665900", VA = "0x181666F00", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679B token=0x601679B RVA=0x1666F00");
    }

    [Token(Token = "0x601679C")]
    [Address(RVA = "0x1666F60", Offset = "0x1665960", VA = "0x181666F60")]
    public NotesTaskDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601679C token=0x601679C RVA=0x1666F60");
    }
}
