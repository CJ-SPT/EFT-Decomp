// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.Notes;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003ADE")]
[Obfuscation(Exclude = true)]
public class JournalNote : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x4012FFB")]
    private const string TRUNCATE_STRING = "...";

    [Token(Token = "0x4012FFC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _noteName;

    [Token(Token = "0x4012FFD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private CustomTextMeshProUGUI _noteDescription;

    [Token(Token = "0x4012FFE")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Button _deleteNoteButton;

    [Token(Token = "0x4012FFF")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Button _editNoteButton;

    [Token(Token = "0x4013000")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4013001")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _mask;

    [Token(Token = "0x4013002")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private int _maxTitleLength;

    [Token(Token = "0x4013003")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Note Note__BackingField;

    [Token(Token = "0x4013004")]
    [FieldOffset(Offset = "0xB0")]
    private float _minHeight;

    [Token(Token = "0x4013005")]
    [FieldOffset(Offset = "0xB4")]
    private float _minTextHeight;

    [Token(Token = "0x4013006")]
    [FieldOffset(Offset = "0x0")]
    private static JournalNote _selectedNote;

    [Token(Token = "0x4013007")]
    [FieldOffset(Offset = "0xB8")]
    private Action<Note> _editButtonPressed;

    [Token(Token = "0x4013008")]
    [FieldOffset(Offset = "0xC0")]
    private Action<Note> _destroyButtonPressed;

    [Token(Token = "0x170039B1")]
    public Note Note
    {
        [Token(Token = "0x601672D")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601672D nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Note__BackingField;
        }
        [Token(Token = "0x601672E")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601672E token=0x601672E RVA=0x722B60"); }
    }

    [Token(Token = "0x601672F")]
    [Address(RVA = "0x165D9E0", Offset = "0x165C3E0", VA = "0x18165D9E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601672F token=0x601672F RVA=0x165D9E0");
    }

    [Token(Token = "0x6016730")]
    [Address(RVA = "0x165DC50", Offset = "0x165C650", VA = "0x18165DC50")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016730 token=0x6016730 RVA=0x165DC50");
    }

    [Token(Token = "0x6016731")]
    [Address(RVA = "0x165DDF0", Offset = "0x165C7F0", VA = "0x18165DDF0")]
    public void Init([CanBeNull] Action<Note> editButtonPressed, [CanBeNull] Action<Note> destroyButtonPressed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016731 token=0x6016731 RVA=0x165DDF0");
    }

    [Token(Token = "0x6016732")]
    [Address(RVA = "0x165DEB0", Offset = "0x165C8B0", VA = "0x18165DEB0")]
    internal void Show(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016732 token=0x6016732 RVA=0x165DEB0");
    }

    [Token(Token = "0x6016733")]
    [Address(RVA = "0x165E460", Offset = "0x165CE60", VA = "0x18165E460")]
    public void ShowFull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016733 token=0x6016733 RVA=0x165E460");
    }

    [Token(Token = "0x6016734")]
    [Address(RVA = "0x165E600", Offset = "0x165D000", VA = "0x18165E600")]
    public void HideFull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016734 token=0x6016734 RVA=0x165E600");
    }

    [Token(Token = "0x6016735")]
    [Address(RVA = "0x165E6A0", Offset = "0x165D0A0", VA = "0x18165E6A0")]
    public void ButtonClickHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016735 token=0x6016735 RVA=0x165E6A0");
    }

    [Token(Token = "0x6016736")]
    [Address(RVA = "0x165EC20", Offset = "0x165D620", VA = "0x18165EC20", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016736 token=0x6016736 RVA=0x165EC20");
    }

    [Token(Token = "0x6016737")]
    [Address(RVA = "0x165EC80", Offset = "0x165D680", VA = "0x18165EC80", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016737 token=0x6016737 RVA=0x165EC80");
    }

    [Token(Token = "0x6016738")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public JournalNote()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016738 token=0x6016738 RVA=0xBD6320");
    }

    [Token(Token = "0x6016739")]
    [Address(RVA = "0x165ECE0", Offset = "0x165D6E0", VA = "0x18165ECE0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016739 token=0x6016739 RVA=0x165ECE0");
    }

    [Token(Token = "0x601673A")]
    [Address(RVA = "0x165ED10", Offset = "0x165D710", VA = "0x18165ED10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601673A token=0x601673A RVA=0x165ED10");
    }
}
