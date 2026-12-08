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
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D34")]
public class CommandAxisPair : MonoBehaviour
{
    [Token(Token = "0x2003D35")]
    [CompilerGenerated]
    private sealed class _003CListenForKey_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013BF9")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013BFA")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013BFB")]
        [FieldOffset(Offset = "0x20")]
        public CommandAxisPair _003C_003E4__this;

        [Token(Token = "0x4013BFC")]
        [FieldOffset(Offset = "0x28")]
        public CustomTextMeshProUGUI uiText;

        [Token(Token = "0x4013BFD")]
        [FieldOffset(Offset = "0x30")]
        public int pairIndex;

        [Token(Token = "0x4013BFE")]
        [FieldOffset(Offset = "0x38")]
        private InputSource _003CnewKey_003E5__2;

        [Token(Token = "0x4013BFF")]
        [FieldOffset(Offset = "0x40")]
        private bool _003Cprocessing_003E5__3;

        [Token(Token = "0x17003AF6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601741E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741E token=0x601741E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003AF7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6017420")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017420 token=0x6017420 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601741B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CListenForKey_003Ed__21(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741B token=0x601741B RVA=0x6C2010");
        }

        [Token(Token = "0x601741C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741C token=0x601741C RVA=0x6C2000");
        }

        [Token(Token = "0x601741D")]
        [Address(RVA = "0x17912E0", Offset = "0x178FCE0", VA = "0x1817912E0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741D token=0x601741D RVA=0x17912E0");
        }

        [Token(Token = "0x601741F")]
        [Address(RVA = "0x17918B0", Offset = "0x17902B0", VA = "0x1817918B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741F token=0x601741F RVA=0x17918B0");
        }
    }

    [Token(Token = "0x4013BEB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private LocalizedText _commandName;

    [Token(Token = "0x4013BEC")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Button _keyButton;

    [Token(Token = "0x4013BED")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CustomTextMeshProUGUI _keyName;

    [Token(Token = "0x4013BEE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Button _key2Button;

    [Token(Token = "0x4013BEF")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CustomTextMeshProUGUI _key2Name;

    [Token(Token = "0x4013BF0")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Image _commandBackground;

    [Token(Token = "0x4013BF1")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Image _keyBackground;

    [Token(Token = "0x4013BF2")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Image _key2Background;

    [Token(Token = "0x4013BF3")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Color _defaultBackgroundColor;

    [Token(Token = "0x4013BF4")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Color _resetBackgroundColor;

    [Token(Token = "0x4013BF5")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private AxisGroup AxisGroup__BackingField;

    [Token(Token = "0x4013BF6")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool Positive__BackingField;

    [Token(Token = "0x4013BF7")]
    [FieldOffset(Offset = "0x90")]
    internal Action OnKeyPressedAction;

    [Token(Token = "0x4013BF8")]
    [FieldOffset(Offset = "0x98")]
    internal Action<AxisGroup, InputSource, bool> OnKeyChoosedAction;

    [Token(Token = "0x17003AF4")]
    public AxisGroup AxisGroup
    {
        [Token(Token = "0x601740C")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601740C nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AxisGroup__BackingField;
        }
        [Token(Token = "0x601740D")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601740D token=0x601740D RVA=0x722970"); }
    }

    [Token(Token = "0x17003AF5")]
    public bool Positive
    {
        [Token(Token = "0x601740E")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601740E nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Positive__BackingField;
        }
        [Token(Token = "0x601740F")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601740F nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Positive__BackingField = value;
        }
    }

    [Token(Token = "0x6017410")]
    [Address(RVA = "0x17906A0", Offset = "0x178F0A0", VA = "0x1817906A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017410 token=0x6017410 RVA=0x17906A0");
    }

    [Token(Token = "0x6017411")]
    [Address(RVA = "0x17907A0", Offset = "0x178F1A0", VA = "0x1817907A0")]
    [IteratorStateMachine(typeof(_003CListenForKey_003Ed__21))]
    private IEnumerator ListenForKey(CustomTextMeshProUGUI uiText, int pairIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017411 token=0x6017411 RVA=0x17907A0");
    }

    [Token(Token = "0x6017412")]
    [Address(RVA = "0x17908B0", Offset = "0x178F2B0", VA = "0x1817908B0")]
    private void UpdateKeyNameText(CustomTextMeshProUGUI uiText, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017412 token=0x6017412 RVA=0x17908B0");
    }

    [Token(Token = "0x6017413")]
    [Address(RVA = "0x1790AA0", Offset = "0x178F4A0", VA = "0x181790AA0")]
    public int ConflictIndex(InputSource input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017413 token=0x6017413 RVA=0x1790AA0");
    }

    [Token(Token = "0x6017414")]
    [Address(RVA = "0x1790BD0", Offset = "0x178F5D0", VA = "0x181790BD0")]
    public void ResetInput(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017414 token=0x6017414 RVA=0x1790BD0");
    }

    [Token(Token = "0x6017415")]
    [Address(RVA = "0x1790DF0", Offset = "0x178F7F0", VA = "0x181790DF0")]
    private void SetColors(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017415 token=0x6017415 RVA=0x1790DF0");
    }

    [Token(Token = "0x6017416")]
    [Address(RVA = "0x1790E90", Offset = "0x178F890", VA = "0x181790E90")]
    private bool CheckEmpty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017416 token=0x6017416 RVA=0x1790E90");
    }

    [Token(Token = "0x6017417")]
    [Address(RVA = "0x1790F80", Offset = "0x178F980", VA = "0x181790F80")]
    public void Show(AxisGroup axisGroup, bool positive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017417 token=0x6017417 RVA=0x1790F80");
    }

    [Token(Token = "0x6017418")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CommandAxisPair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017418 token=0x6017418 RVA=0x6C3700");
    }

    [Token(Token = "0x6017419")]
    [Address(RVA = "0x1791280", Offset = "0x178FC80", VA = "0x181791280")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017419 token=0x6017419 RVA=0x1791280");
    }

    [Token(Token = "0x601741A")]
    [Address(RVA = "0x17912B0", Offset = "0x178FCB0", VA = "0x1817912B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601741A token=0x601741A RVA=0x17912B0");
    }
}
