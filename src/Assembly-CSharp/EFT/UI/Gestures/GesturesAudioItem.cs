// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F8F")]
public sealed class GesturesAudioItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Serializable]
    [Token(Token = "0x2003F90")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40149CD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40149CE")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GesturesAudioSubItem, bool> _003C_003E9__10_0;

        [Token(Token = "0x60183DF")]
        [Address(RVA = "0x18DCC00", Offset = "0x18DB600", VA = "0x1818DCC00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DF token=0x60183DF RVA=0x18DCC00");
        }

        [Token(Token = "0x60183E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E0 token=0x60183E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60183E1")]
        [Address(RVA = "0x18DCCA0", Offset = "0x18DB6A0", VA = "0x1818DCCA0")]
        internal bool _003Cget_HasOnlySituational_003Eb__10_0(GesturesAudioSubItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183E1 token=0x60183E1 RVA=0x18DCCA0");
        }
    }

    [Token(Token = "0x40149C5")]
    [FieldOffset(Offset = "0x70")]
    public bool GroupIsAlwaysOpen;

    [Token(Token = "0x40149C6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private LocalizedText _nameText;

    [Token(Token = "0x40149C7")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x40149C8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _selectionGlow;

    [Token(Token = "0x40149C9")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _subItemsContainer;

    [Token(Token = "0x40149CA")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GesturesAudioSubItem _subItemTemplate;

    [Token(Token = "0x40149CB")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private List<GesturesAudioSubItem> _audioSubItems;

    [Token(Token = "0x40149CC")]
    [FieldOffset(Offset = "0xA8")]
    private bool _isOpen;

    [Token(Token = "0x17003CA8")]
    public IReadOnlyList<GesturesAudioSubItem> AudioSubItems
    {
        [Token(Token = "0x60183D3")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D3 token=0x60183D3 RVA=0x702D50"); }
    }

    [Token(Token = "0x17003CA9")]
    public bool HasOnlySituational
    {
        [Token(Token = "0x60183D4")]
        [Address(RVA = "0x18DBDF0", Offset = "0x18DA7F0", VA = "0x1818DBDF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D4 token=0x60183D4 RVA=0x18DBDF0"); }
    }

    [Token(Token = "0x17003CAA")]
    public string LocalizationKey
    {
        [Token(Token = "0x60183D5")]
        [Address(RVA = "0x18DBF60", Offset = "0x18DA960", VA = "0x1818DBF60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D5 token=0x60183D5 RVA=0x18DBF60"); }
    }

    [Token(Token = "0x17003CAB")]
    public bool IsOpen
    {
        [Token(Token = "0x60183D6")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        get
        {
            // Reimplemented token=0x060183D6 nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isOpen;
        }
        [Token(Token = "0x60183D7")]
        [Address(RVA = "0x18DC0A0", Offset = "0x18DAAA0", VA = "0x1818DC0A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D7 token=0x60183D7 RVA=0x18DC0A0"); }
    }

    [Token(Token = "0x60183D8")]
    [Address(RVA = "0x18DC260", Offset = "0x18DAC60", VA = "0x1818DC260")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D8 token=0x60183D8 RVA=0x18DC260");
    }

    [Token(Token = "0x60183D9")]
    [Address(RVA = "0x18DC360", Offset = "0x18DAD60", VA = "0x1818DC360")]
    public GestureBaseItem CreateNewPhrase(EPhraseTrigger phrase, bool isSituational)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183D9 token=0x60183D9 RVA=0x18DC360");
    }

    [Token(Token = "0x60183DA")]
    [Address(RVA = "0x18DC500", Offset = "0x18DAF00", VA = "0x1818DC500")]
    public void Show(
        Sprite defaultBackground,
        Sprite selectedBackground,
        Color defaultAudioColor,
        Color selectedAudioColor,
        GestureCommands binds,
        HashSet<EPhraseTrigger> availablePhrases
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DA token=0x60183DA RVA=0x18DC500");
    }

    [Token(Token = "0x60183DB")]
    [Address(RVA = "0x18DC850", Offset = "0x18DB250", VA = "0x1818DC850", Slot = "19")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DB token=0x60183DB RVA=0x18DC850");
    }

    [Token(Token = "0x60183DC")]
    [Address(RVA = "0x18DC860", Offset = "0x18DB260", VA = "0x1818DC860", Slot = "20")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DC token=0x60183DC RVA=0x18DC860");
    }

    [Token(Token = "0x60183DD")]
    [Address(RVA = "0x18DC870", Offset = "0x18DB270", VA = "0x1818DC870", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DD token=0x60183DD RVA=0x18DC870");
    }

    [Token(Token = "0x60183DE")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public GesturesAudioItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060183DE token=0x60183DE RVA=0xBD6320");
    }
}
