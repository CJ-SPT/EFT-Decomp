// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038FC")]
public sealed class RecorderPanel : UIElement
{
    [Token(Token = "0x20038FD")]
    [CompilerGenerated]
    private sealed class _003CStart_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4012528")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012529")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401252A")]
        [FieldOffset(Offset = "0x20")]
        public RecorderPanel _003C_003E4__this;

        [Token(Token = "0x1700388D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015CD7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD7 token=0x6015CD7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700388E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015CD9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD9 token=0x6015CD9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015CD4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStart_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD4 token=0x6015CD4 RVA=0x6C2010");
        }

        [Token(Token = "0x6015CD5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD5 token=0x6015CD5 RVA=0x6C2000");
        }

        [Token(Token = "0x6015CD6")]
        [Address(RVA = "0x155A810", Offset = "0x1559210", VA = "0x18155A810", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD6 token=0x6015CD6 RVA=0x155A810");
        }

        [Token(Token = "0x6015CD8")]
        [Address(RVA = "0x155A900", Offset = "0x1559300", VA = "0x18155A900", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD8 token=0x6015CD8 RVA=0x155A900");
        }
    }

    [Token(Token = "0x4012519")]
    private const string TIME_FORMAT = "mm\\:ss";

    [Token(Token = "0x401251A")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<TapeItem> m_OnTapeStartPlaying;

    [Token(Token = "0x401251B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RectTransform _buttons;

    [Token(Token = "0x401251C")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private DefaultUIButton _playButton;

    [Token(Token = "0x401251D")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private DefaultUIButton _pauseButton;

    [Token(Token = "0x401251E")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private DefaultUIButton _stopButton;

    [Token(Token = "0x401251F")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_Text _currentTimeLabel;

    [Token(Token = "0x4012520")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TMP_Text _totalTimeLabel;

    [Token(Token = "0x4012521")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4012522")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _activeState;

    [Token(Token = "0x4012523")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _inactiveState;

    [Token(Token = "0x4012524")]
    [FieldOffset(Offset = "0xC0")]
    private TapeItem _activeTape;

    [Token(Token = "0x4012525")]
    [FieldOffset(Offset = "0xC8")]
    private AudioClip _clip;

    [Token(Token = "0x4012526")]
    [FieldOffset(Offset = "0xD0")]
    private InventoryController _inventoryController;

    [Token(Token = "0x4012527")]
    [FieldOffset(Offset = "0xD8")]
    private StudyItemBaseOperation _operation;

    [Token(Token = "0x1400045D")]
    public event Action<TapeItem> OnTapeStartPlaying
    {
        [Token(Token = "0x6015CC4")]
        [Address(RVA = "0x1559400", Offset = "0x1557E00", VA = "0x181559400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC4 token=0x6015CC4 RVA=0x1559400"); }
        [Token(Token = "0x6015CC5")]
        [Address(RVA = "0x1559510", Offset = "0x1557F10", VA = "0x181559510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC5 token=0x6015CC5 RVA=0x1559510"); }
    }

    [Token(Token = "0x6015CC6")]
    [Address(RVA = "0x1559620", Offset = "0x1558020", VA = "0x181559620")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC6 token=0x6015CC6 RVA=0x1559620");
    }

    [Token(Token = "0x6015CC7")]
    [Address(RVA = "0x1559790", Offset = "0x1558190", VA = "0x181559790")]
    [IteratorStateMachine(typeof(_003CStart_003Ed__18))]
    private IEnumerator Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC7 token=0x6015CC7 RVA=0x1559790");
    }

    [Token(Token = "0x6015CC8")]
    [Address(RVA = "0x1559830", Offset = "0x1558230", VA = "0x181559830")]
    public void Show(TapeItem tape, InventoryController inventoryController, bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC8 token=0x6015CC8 RVA=0x1559830");
    }

    [Token(Token = "0x6015CC9")]
    [Address(RVA = "0x1559D20", Offset = "0x1558720", VA = "0x181559D20")]
    private void StudyItemProgressChanged(Item item, float progress, EStudyState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CC9 token=0x6015CC9 RVA=0x1559D20");
    }

    [Token(Token = "0x6015CCA")]
    [Address(RVA = "0x155A070", Offset = "0x1558A70", VA = "0x18155A070")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCA token=0x6015CCA RVA=0x155A070");
    }

    [Token(Token = "0x6015CCB")]
    [Address(RVA = "0x155A170", Offset = "0x1558B70", VA = "0x18155A170")]
    private void PauseSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCB token=0x6015CCB RVA=0x155A170");
    }

    [Token(Token = "0x6015CCC")]
    [Address(RVA = "0x155A240", Offset = "0x1558C40", VA = "0x18155A240")]
    private void StopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCC token=0x6015CCC RVA=0x155A240");
    }

    [Token(Token = "0x6015CCD")]
    [Address(RVA = "0x155A320", Offset = "0x1558D20", VA = "0x18155A320")]
    private void SetButtonState(EStudyState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCD token=0x6015CCD RVA=0x155A320");
    }

    [Token(Token = "0x6015CCE")]
    [Address(RVA = "0x155A3B0", Offset = "0x1558DB0", VA = "0x18155A3B0")]
    private void PlayTape()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCE token=0x6015CCE RVA=0x155A3B0");
    }

    [Token(Token = "0x6015CCF")]
    [Address(RVA = "0x155A5A0", Offset = "0x1558FA0", VA = "0x18155A5A0")]
    private void PauseTape()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CCF token=0x6015CCF RVA=0x155A5A0");
    }

    [Token(Token = "0x6015CD0")]
    [Address(RVA = "0x155A5D0", Offset = "0x1558FD0", VA = "0x18155A5D0")]
    private void StopTape()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD0 token=0x6015CD0 RVA=0x155A5D0");
    }

    [Token(Token = "0x6015CD1")]
    [Address(RVA = "0x155A660", Offset = "0x1559060", VA = "0x18155A660")]
    private string GetTimeString(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD1 token=0x6015CD1 RVA=0x155A660");
    }

    [Token(Token = "0x6015CD2")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public RecorderPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD2 token=0x6015CD2 RVA=0xBD6320");
    }

    [Token(Token = "0x6015CD3")]
    [Address(RVA = "0x155A770", Offset = "0x1559170", VA = "0x18155A770")]
    [CompilerGenerated]
    private void _003CShow_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CD3 token=0x6015CD3 RVA=0x155A770");
    }
}
