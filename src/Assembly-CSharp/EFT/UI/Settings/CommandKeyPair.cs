// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D36")]
public sealed class CommandKeyPair : UIElement
{
    [Serializable]
    [Token(Token = "0x2003D37")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013C17")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013C18")]
        [FieldOffset(Offset = "0x8")]
        public static Func<InputSource, bool> _003C_003E9__22_0;

        [Token(Token = "0x4013C19")]
        [FieldOffset(Offset = "0x10")]
        public static Func<InputSource, bool> _003C_003E9__28_0;

        [Token(Token = "0x4013C1A")]
        [FieldOffset(Offset = "0x18")]
        public static Func<InputSource, bool> _003C_003E9__35_0;

        [Token(Token = "0x6017435")]
        [Address(RVA = "0x1793290", Offset = "0x1791C90", VA = "0x181793290")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017435 token=0x6017435 RVA=0x1793290");
        }

        [Token(Token = "0x6017436")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017436 token=0x6017436 RVA=0x6C2000");
        }

        [Token(Token = "0x6017437")]
        [Address(RVA = "0x1793330", Offset = "0x1791D30", VA = "0x181793330")]
        internal bool _003Cget_DropdownAvailable_003Eb__22_0(InputSource variant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017437 token=0x6017437 RVA=0x1793330");
        }

        [Token(Token = "0x6017438")]
        [Address(RVA = "0x1793330", Offset = "0x1791D30", VA = "0x181793330")]
        internal bool _003CListenForKey_003Eb__28_0(InputSource variant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017438 token=0x6017438 RVA=0x1793330");
        }

        [Token(Token = "0x6017439")]
        [Address(RVA = "0x1793350", Offset = "0x1791D50", VA = "0x181793350")]
        internal bool _003CCheckIsEmpty_003Eb__35_0(InputSource keyVariant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017439 token=0x6017439 RVA=0x1793350");
        }
    }

    [Token(Token = "0x2003D38")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x4013C1B")]
        [FieldOffset(Offset = "0x10")]
        public int index;

        [Token(Token = "0x601743A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743A token=0x601743A RVA=0x6C2000");
        }

        [Token(Token = "0x601743B")]
        [Address(RVA = "0x17933C0", Offset = "0x1791DC0", VA = "0x1817933C0")]
        internal bool _003CCheckOtherEmpty_003Eb__0(InputSource t, int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743B token=0x601743B RVA=0x17933C0");
        }
    }

    [Token(Token = "0x2003D39")]
    [CompilerGenerated]
    private sealed class _003CListenForKey_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013C1C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013C1D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013C1E")]
        [FieldOffset(Offset = "0x20")]
        public CommandKeyPair _003C_003E4__this;

        [Token(Token = "0x4013C1F")]
        [FieldOffset(Offset = "0x28")]
        public TMP_Text uiText;

        [Token(Token = "0x4013C20")]
        [FieldOffset(Offset = "0x30")]
        public int variantIndex;

        [Token(Token = "0x4013C21")]
        [FieldOffset(Offset = "0x38")]
        private InputSource _003CnewKey_003E5__2;

        [Token(Token = "0x4013C22")]
        [FieldOffset(Offset = "0x40")]
        private bool _003Cprocessing_003E5__3;

        [Token(Token = "0x17003AFA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601743F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743F token=0x601743F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003AFB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017441")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017441 token=0x6017441 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601743C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CListenForKey_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743C token=0x601743C RVA=0x6C2010");
        }

        [Token(Token = "0x601743D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743D token=0x601743D RVA=0x6C2000");
        }

        [Token(Token = "0x601743E")]
        [Address(RVA = "0x1793440", Offset = "0x1791E40", VA = "0x181793440", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601743E token=0x601743E RVA=0x1793440");
        }

        [Token(Token = "0x6017440")]
        [Address(RVA = "0x1793DF0", Offset = "0x17927F0", VA = "0x181793DF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017440 token=0x6017440 RVA=0x1793DF0");
        }
    }

    [Token(Token = "0x4013C00")]
    private const string NOT_SET_KEY = "Settings/NotSet";

    [Token(Token = "0x4013C01")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private LocalizedText _commandName;

    [Token(Token = "0x4013C02")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Button _keyButton;

    [Token(Token = "0x4013C03")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _keyName;

    [Token(Token = "0x4013C04")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _key2Button;

    [Token(Token = "0x4013C05")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TMP_Text _key2Name;

    [Token(Token = "0x4013C06")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _emptyPressTypeCell;

    [Token(Token = "0x4013C07")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _unavailableCell;

    [Token(Token = "0x4013C08")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DropDownBox _typeDropdown;

    [Token(Token = "0x4013C09")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Image _commandBackground;

    [Token(Token = "0x4013C0A")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _keyBackground;

    [Token(Token = "0x4013C0B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _key2Background;

    [Token(Token = "0x4013C0C")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _pressTypeBackground;

    [Token(Token = "0x4013C0D")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _unavailableBackground;

    [Token(Token = "0x4013C0E")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x4013C0F")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _resetBackgroundColor;

    [Token(Token = "0x4013C10")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Color _notInteractableTextColor;

    [Token(Token = "0x4013C11")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private KeyGroup KeyGroup__BackingField;

    [Token(Token = "0x4013C12")]
    [FieldOffset(Offset = "0x110")]
    internal Action OnKeyPressedAction;

    [Token(Token = "0x4013C13")]
    [FieldOffset(Offset = "0x118")]
    internal Func<KeyGroup, InputSource, bool, bool> OnKeyChosenAction;

    [Token(Token = "0x4013C14")]
    [FieldOffset(Offset = "0x120")]
    private bool _interactable;

    [Token(Token = "0x4013C15")]
    [FieldOffset(Offset = "0x121")]
    private bool _isEmpty;

    [Token(Token = "0x4013C16")]
    [FieldOffset(Offset = "0x128")]
    private List<EPressType> _pressTypes;

    [Token(Token = "0x17003AF8")]
    public KeyGroup KeyGroup
    {
        [Token(Token = "0x6017421")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017421 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KeyGroup__BackingField;
        }
        [Token(Token = "0x6017422")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017422 token=0x6017422 RVA=0x723090"); }
    }

    [Token(Token = "0x17003AF9")]
    public bool DropdownAvailable
    {
        [Token(Token = "0x6017423")]
        [Address(RVA = "0x17918F0", Offset = "0x17902F0", VA = "0x1817918F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017423 token=0x6017423 RVA=0x17918F0"); }
    }

    [Token(Token = "0x6017424")]
    [Address(RVA = "0x1791AC0", Offset = "0x17904C0", VA = "0x181791AC0")]
    [IteratorStateMachine(typeof(_003CListenForKey_003Ed__28))]
    private IEnumerator ListenForKey(TMP_Text uiText, int variantIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017424 token=0x6017424 RVA=0x1791AC0");
    }

    [Token(Token = "0x6017425")]
    [Address(RVA = "0x1791BD0", Offset = "0x17905D0", VA = "0x181791BD0")]
    private void UpdateKeyNameText(TMP_Text uiText, int variantIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017425 token=0x6017425 RVA=0x1791BD0");
    }

    [Token(Token = "0x6017426")]
    [Address(RVA = "0x1791D90", Offset = "0x1790790", VA = "0x181791D90")]
    private void UpdatePressTypeCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017426 token=0x6017426 RVA=0x1791D90");
    }

    [Token(Token = "0x6017427")]
    [Address(RVA = "0x1792010", Offset = "0x1790A10", VA = "0x181792010")]
    private void DropdownClosed(int valueIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017427 token=0x6017427 RVA=0x1792010");
    }

    [Token(Token = "0x6017428")]
    [Address(RVA = "0x1792240", Offset = "0x1790C40", VA = "0x181792240")]
    private void SetColors(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017428 token=0x6017428 RVA=0x1792240");
    }

    [Token(Token = "0x6017429")]
    [Address(RVA = "0x1792350", Offset = "0x1790D50", VA = "0x181792350")]
    public void ResetInput(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017429 token=0x6017429 RVA=0x1792350");
    }

    [Token(Token = "0x601742A")]
    [Address(RVA = "0x1792570", Offset = "0x1790F70", VA = "0x181792570")]
    public int ConflictIndex(InputSource input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742A token=0x601742A RVA=0x1792570");
    }

    [Token(Token = "0x601742B")]
    [Address(RVA = "0x1792690", Offset = "0x1791090", VA = "0x181792690")]
    private bool CheckIsEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742B token=0x601742B RVA=0x1792690");
    }

    [Token(Token = "0x601742C")]
    [Address(RVA = "0x1792810", Offset = "0x1791210", VA = "0x181792810")]
    private bool CheckOtherEmpty(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742C token=0x601742C RVA=0x1792810");
    }

    [Token(Token = "0x601742D")]
    [Address(RVA = "0x1792A60", Offset = "0x1791460", VA = "0x181792A60")]
    public void Show(KeyGroup keyGroup, Dictionary<string, EPressType> pressTypes, bool interactable = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742D token=0x601742D RVA=0x1792A60");
    }

    [Token(Token = "0x601742E")]
    [Address(RVA = "0x1793200", Offset = "0x1791C00", VA = "0x181793200")]
    public CommandKeyPair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742E token=0x601742E RVA=0x1793200");
    }

    [Token(Token = "0x601742F")]
    [Address(RVA = "0x1793220", Offset = "0x1791C20", VA = "0x181793220")]
    [CompilerGenerated]
    private void _003CListenForKey_003Eb__28_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601742F token=0x601742F RVA=0x1793220");
    }

    [Token(Token = "0x6017430")]
    [Address(RVA = "0x1793250", Offset = "0x1791C50", VA = "0x181793250")]
    [CompilerGenerated]
    private void _003CListenForKey_003Eb__28_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017430 token=0x6017430 RVA=0x1793250");
    }

    [Token(Token = "0x6017431")]
    [Address(RVA = "0x1793220", Offset = "0x1791C20", VA = "0x181793220")]
    [CompilerGenerated]
    private void _003CListenForKey_003Eb__28_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017431 token=0x6017431 RVA=0x1793220");
    }

    [Token(Token = "0x6017432")]
    [Address(RVA = "0x1793250", Offset = "0x1791C50", VA = "0x181793250")]
    [CompilerGenerated]
    private void _003CListenForKey_003Eb__28_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017432 token=0x6017432 RVA=0x1793250");
    }

    [Token(Token = "0x6017433")]
    [Address(RVA = "0x1793220", Offset = "0x1791C20", VA = "0x181793220")]
    [CompilerGenerated]
    private void _003CShow_003Eb__37_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017433 token=0x6017433 RVA=0x1793220");
    }

    [Token(Token = "0x6017434")]
    [Address(RVA = "0x1793250", Offset = "0x1791C50", VA = "0x181793250")]
    [CompilerGenerated]
    private void _003CShow_003Eb__37_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017434 token=0x6017434 RVA=0x1793250");
    }
}
