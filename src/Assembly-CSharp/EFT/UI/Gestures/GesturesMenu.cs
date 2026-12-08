// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Customization;
using EFT.InputSystem;
using Il2CppDummyDll;
using UI.BattleUI.Gestures;
using UnityEngine;

namespace EFT.UI.Gestures;

[Token(Token = "0x2003F98")]
public class GesturesMenu : UIInputNode
{
    [Token(Token = "0x2003F99")]
    public readonly struct UpdatedGestureBind
    {
        [Token(Token = "0x4014A1B")]
        [FieldOffset(Offset = "0x0")]
        public readonly ECommand Command;

        [Token(Token = "0x4014A1C")]
        [FieldOffset(Offset = "0x4")]
        public readonly int Index;

        [Token(Token = "0x4014A1D")]
        [FieldOffset(Offset = "0x8")]
        public readonly string Caption;

        [Token(Token = "0x6018445")]
        [Address(RVA = "0xBD8C40", Offset = "0xBD7640", VA = "0x180BD8C40")]
        public UpdatedGestureBind(ECommand command, int index, string caption)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018445 token=0x6018445 RVA=0xBD8C40");
        }
    }

    [Serializable]
    [Token(Token = "0x2003F9A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014A1E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014A1F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GestureBaseItem, bool> _003C_003E9__42_0;

        [Token(Token = "0x4014A20")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GesturesBindItem, bool> _003C_003E9__42_1;

        [Token(Token = "0x4014A21")]
        [FieldOffset(Offset = "0x18")]
        public static Func<GesturesAudioItem, bool> _003C_003E9__48_0;

        [Token(Token = "0x4014A22")]
        [FieldOffset(Offset = "0x20")]
        public static Func<CustomizationGesture, EInteraction> _003C_003E9__51_0;

        [Token(Token = "0x4014A23")]
        [FieldOffset(Offset = "0x28")]
        public static Func<EInteraction, int> _003C_003E9__51_1;

        [Token(Token = "0x6018446")]
        [Address(RVA = "0x18E52E0", Offset = "0x18E3CE0", VA = "0x1818E52E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018446 token=0x6018446 RVA=0x18E52E0");
        }

        [Token(Token = "0x6018447")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018447 token=0x6018447 RVA=0x6C2000");
        }

        [Token(Token = "0x6018448")]
        [Address(RVA = "0x18E5380", Offset = "0x18E3D80", VA = "0x1818E5380")]
        internal bool _003CCloseWithSelected_003Eb__42_0(GestureBaseItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018448 token=0x6018448 RVA=0x18E5380");
        }

        [Token(Token = "0x6018449")]
        [Address(RVA = "0x18E5380", Offset = "0x18E3D80", VA = "0x1818E5380")]
        internal bool _003CCloseWithSelected_003Eb__42_1(GesturesBindItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018449 token=0x6018449 RVA=0x18E5380");
        }

        [Token(Token = "0x601844A")]
        [Address(RVA = "0x18E53A0", Offset = "0x18E3DA0", VA = "0x1818E53A0")]
        internal bool _003CCatchLastOpenGroup_003Eb__48_0(GesturesAudioItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844A token=0x601844A RVA=0x18E53A0");
        }

        [Token(Token = "0x601844B")]
        [Address(RVA = "0x18E53D0", Offset = "0x18E3DD0", VA = "0x1818E53D0")]
        internal EInteraction _003CInitGestures_003Eb__51_0(CustomizationGesture gesture)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844B token=0x601844B RVA=0x18E53D0");
        }

        [Token(Token = "0x601844C")]
        [Address(RVA = "0x7E4820", Offset = "0x7E3220", VA = "0x1807E4820")]
        internal int _003CInitGestures_003Eb__51_1(EInteraction gesture)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844C token=0x601844C RVA=0x7E4820");
        }
    }

    [Token(Token = "0x2003F9B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4014A24")]
        [FieldOffset(Offset = "0x10")]
        public bool isSituational;

        [Token(Token = "0x4014A25")]
        [FieldOffset(Offset = "0x18")]
        public GesturesMenu _003C_003E4__this;

        [Token(Token = "0x601844D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844D token=0x601844D RVA=0x6C2000");
        }

        [Token(Token = "0x601844E")]
        [Address(RVA = "0x18E53F0", Offset = "0x18E3DF0", VA = "0x1818E53F0")]
        internal void _003CCreatePhraseGroup_003Eb__0(GestureBaseItem.PointerClick x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844E token=0x601844E RVA=0x18E53F0");
        }
    }

    [Token(Token = "0x2003F9C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x4014A26")]
        [FieldOffset(Offset = "0x10")]
        public GesturesMenu _003C_003E4__this;

        [Token(Token = "0x4014A27")]
        [FieldOffset(Offset = "0x18")]
        public int index;

        [Token(Token = "0x601844F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601844F token=0x601844F RVA=0x6C2000");
        }

        [Token(Token = "0x6018450")]
        [Address(RVA = "0x18E5430", Offset = "0x18E3E30", VA = "0x1818E5430")]
        internal void _003CShowContextMenu_003Eb__0(ECommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018450 token=0x6018450 RVA=0x18E5430");
        }
    }

    [Token(Token = "0x2003F9D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0
    {
        [Token(Token = "0x4014A28")]
        [FieldOffset(Offset = "0x10")]
        public int index;

        [Token(Token = "0x6018451")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018451 token=0x6018451 RVA=0x6C2000");
        }

        [Token(Token = "0x6018452")]
        [Address(RVA = "0x18E55C0", Offset = "0x18E3FC0", VA = "0x1818E55C0")]
        internal bool _003CBind_003Eb__0(KeyValuePair<ECommand, int> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018452 token=0x6018452 RVA=0x18E55C0");
        }
    }

    [Token(Token = "0x4014A01")]
    [FieldOffset(Offset = "0x0")]
    public static readonly BindableEvent<UpdatedGestureBind> OnBindUpdated;

    [Token(Token = "0x4014A02")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [Space]
    private Transform _audioContainer;

    [Token(Token = "0x4014A03")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected GesturesAudioItem _commonGroupTemplate;

    [Token(Token = "0x4014A04")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    protected GesturesAudioItem _situationalGroupTemplate;

    [Token(Token = "0x4014A05")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<GesturesAudioItem> _audioItems;

    [Token(Token = "0x4014A06")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [Space]
    protected BaseTransformSolver _gestureContainer;

    [Token(Token = "0x4014A07")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GesturesMenuItem _gestureItemTemplate;

    [Token(Token = "0x4014A08")]
    [FieldOffset(Offset = "0xB0")]
    protected readonly List<GesturesMenuItem> _gestureItems;

    [Token(Token = "0x4014A09")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    [Space]
    private GesturesBindPanel _gesturesBindPanel;

    [Token(Token = "0x4014A0A")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SimpleContextMenu _gesturesContextMenu;

    [Token(Token = "0x4014A0B")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    [Space]
    private Sprite _defaultSubItemBack;

    [Token(Token = "0x4014A0C")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _selectedSubItemBack;

    [Token(Token = "0x4014A0D")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _defaultGestureBack;

    [Token(Token = "0x4014A0E")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Sprite _selectedGestureBack;

    [Token(Token = "0x4014A0F")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private ColorMap _colorMap;

    [NonSerialized]
    [Token(Token = "0x4014A10")]
    [FieldOffset(Offset = "0xF0")]
    public readonly BindableEvent OnShow;

    [NonSerialized]
    [Token(Token = "0x4014A11")]
    [FieldOffset(Offset = "0xF8")]
    public readonly BindableEvent OnClose;

    [NonSerialized]
    [Token(Token = "0x4014A12")]
    [FieldOffset(Offset = "0x100")]
    public readonly BindableEvent<(int actionId, bool aggressive)> OnItemSelected;

    [Token(Token = "0x4014A13")]
    [FieldOffset(Offset = "0x108")]
    private readonly List<GestureBaseItem> _allItems;

    [Token(Token = "0x4014A14")]
    [FieldOffset(Offset = "0x110")]
    private GesturesAudioItem _lastOpenAudioGroup;

    [Token(Token = "0x4014A15")]
    [FieldOffset(Offset = "0x118")]
    private GesturesCommandsStorage _gesturesStorage;

    [Token(Token = "0x4014A16")]
    [FieldOffset(Offset = "0x120")]
    private HashSet<EPhraseTrigger> _availablePhrases;

    [Token(Token = "0x4014A17")]
    [FieldOffset(Offset = "0x128")]
    private EPlayerSide _side;

    [Token(Token = "0x4014A18")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private GestureCommands Binds__BackingField;

    [Token(Token = "0x4014A19")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private bool IsShowing__BackingField;

    [Token(Token = "0x4014A1A")]
    [FieldOffset(Offset = "0x139")]
    [CompilerGenerated]
    private bool HideOnlySituationalGroups__BackingField;

    [Token(Token = "0x17003CB9")]
    public GestureCommands Binds
    {
        [Token(Token = "0x6018429")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018429 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Binds__BackingField;
        }
        [Token(Token = "0x601842A")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601842A token=0x601842A RVA=0x7232A0"); }
    }

    [Token(Token = "0x17003CBA")]
    public bool IsShowing
    {
        [Token(Token = "0x601842B")]
        [Address(RVA = "0xD330F0", Offset = "0xD31AF0", VA = "0x180D330F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601842B nativeRVA=0xD330F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsShowing__BackingField;
        }
        [Token(Token = "0x601842C")]
        [Address(RVA = "0xD33100", Offset = "0xD31B00", VA = "0x180D33100")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601842C nativeRVA=0xD33100.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsShowing__BackingField = value;
        }
    }

    [Token(Token = "0x17003CBB")]
    public bool HideOnlySituationalGroups
    {
        [Token(Token = "0x601842D")]
        [Address(RVA = "0x18E13A0", Offset = "0x18DFDA0", VA = "0x1818E13A0")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x0601842D nativeRVA=0x18E13A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideOnlySituationalGroups__BackingField;
        }
        [Token(Token = "0x601842E")]
        [Address(RVA = "0x18E13B0", Offset = "0x18DFDB0", VA = "0x1818E13B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601842E nativeRVA=0x18E13B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HideOnlySituationalGroups__BackingField = value;
        }
    }

    [Token(Token = "0x601842F")]
    [Address(RVA = "0x18E13C0", Offset = "0x18DFDC0", VA = "0x1818E13C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601842F token=0x601842F RVA=0x18E13C0");
    }

    [Token(Token = "0x6018430")]
    [Address(RVA = "0x18E1450", Offset = "0x18DFE50", VA = "0x1818E1450")]
    public void Init(GesturesCommandsStorage gesturesStorage, HashSet<EPhraseTrigger> availablePhrases, EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018430 token=0x6018430 RVA=0x18E1450");
    }

    [Token(Token = "0x6018431")]
    [Address(RVA = "0x18E1730", Offset = "0x18E0130", VA = "0x1818E1730")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018431 token=0x6018431 RVA=0x18E1730");
    }

    [Token(Token = "0x6018432")]
    [Address(RVA = "0x18E20E0", Offset = "0x18E0AE0", VA = "0x1818E20E0")]
    public void SetPhraseActive(EPhraseTrigger phrase, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018432 token=0x6018432 RVA=0x18E20E0");
    }

    [Token(Token = "0x6018433")]
    [Address(RVA = "0x18E2400", Offset = "0x18E0E00", VA = "0x1818E2400", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018433 token=0x6018433 RVA=0x18E2400");
    }

    [Token(Token = "0x6018434")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018434 token=0x6018434 RVA=0x142C8A0");
    }

    [Token(Token = "0x6018435")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018435 token=0x6018435 RVA=0x90B070");
    }

    [Token(Token = "0x6018436")]
    [Address(RVA = "0x18E2500", Offset = "0x18E0F00", VA = "0x1818E2500")]
    public void CloseWithSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018436 token=0x6018436 RVA=0x18E2500");
    }

    [Token(Token = "0x6018437")]
    [Address(RVA = "0x18E28C0", Offset = "0x18E12C0", VA = "0x1818E28C0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018437 token=0x6018437 RVA=0x18E28C0");
    }

    [Token(Token = "0x6018438")]
    [Address(RVA = "0x18E2CA0", Offset = "0x18E16A0", VA = "0x1818E2CA0", Slot = "24")]
    protected virtual void CreateGesture(EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018438 token=0x6018438 RVA=0x18E2CA0");
    }

    [Token(Token = "0x6018439")]
    [Address(RVA = "0x18E2F90", Offset = "0x18E1990", VA = "0x1818E2F90")]
    protected GesturesAudioItem CreatePhraseGroup(string localizationKey, GesturesAudioItem groupTemplate, params EPhraseTrigger[] phrases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018439 token=0x6018439 RVA=0x18E2F90");
    }

    [Token(Token = "0x601843A")]
    [Address(RVA = "0x18E3820", Offset = "0x18E2220", VA = "0x1818E3820")]
    private void PointerClickedHandler(GestureBaseItem.PointerClick click, bool isSituational)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843A token=0x601843A RVA=0x18E3820");
    }

    [Token(Token = "0x601843B")]
    [Address(RVA = "0x18E3950", Offset = "0x18E2350", VA = "0x1818E3950")]
    private void ShowContextMenu(int index, Vector2 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843B token=0x601843B RVA=0x18E3950");
    }

    [Token(Token = "0x601843C")]
    [Address(RVA = "0x18E3BE0", Offset = "0x18E25E0", VA = "0x1818E3BE0")]
    private void CatchLastOpenGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843C token=0x601843C RVA=0x18E3BE0");
    }

    [Token(Token = "0x601843D")]
    [Address(RVA = "0x18E3E80", Offset = "0x18E2880", VA = "0x1818E3E80")]
    private void ReleaseLastOpenGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843D token=0x601843D RVA=0x18E3E80");
    }

    [Token(Token = "0x601843E")]
    [Address(RVA = "0x18E3FE0", Offset = "0x18E29E0", VA = "0x1818E3FE0")]
    private void Bind(ECommand command, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843E token=0x601843E RVA=0x18E3FE0");
    }

    [Token(Token = "0x601843F")]
    [Address(RVA = "0x18E4340", Offset = "0x18E2D40", VA = "0x1818E4340")]
    private void InitGestures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601843F token=0x601843F RVA=0x18E4340");
    }

    [Token(Token = "0x6018440")]
    [Address(RVA = "0x18E49C0", Offset = "0x18E33C0", VA = "0x1818E49C0", Slot = "25")]
    protected virtual void InitPhraseGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018440 token=0x6018440 RVA=0x18E49C0");
    }

    [Token(Token = "0x6018441")]
    [Address(RVA = "0x18E4E00", Offset = "0x18E3800", VA = "0x1818E4E00")]
    public GesturesMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018441 token=0x6018441 RVA=0x18E4E00");
    }

    [Token(Token = "0x6018442")]
    [Address(RVA = "0x18E5160", Offset = "0x18E3B60", VA = "0x1818E5160")]
    static GesturesMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018442 token=0x6018442 RVA=0x18E5160");
    }

    [Token(Token = "0x6018443")]
    [Address(RVA = "0x18E5220", Offset = "0x18E3C20", VA = "0x1818E5220")]
    [CompilerGenerated]
    private void _003CShow_003Eb__37_0(int item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018443 token=0x6018443 RVA=0x18E5220");
    }

    [Token(Token = "0x6018444")]
    [Address(RVA = "0x18E52B0", Offset = "0x18E3CB0", VA = "0x1818E52B0")]
    [CompilerGenerated]
    private void _003CCreateGesture_003Eb__44_0(GestureBaseItem.PointerClick x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018444 token=0x6018444 RVA=0x18E52B0");
    }
}
