// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200263A")]
public sealed class MannequinVisualSwitcher : UIElement
{
    [Serializable]
    [Token(Token = "0x200263B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D69E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D69F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CustomizationHideoutMannequinPose, string> _003C_003E9__7_0;

        [Token(Token = "0x400D6A0")]
        [FieldOffset(Offset = "0x10")]
        public static Func<CustomizationSuite, string> _003C_003E9__8_0;

        [Token(Token = "0x600EFD8")]
        [Address(RVA = "0xD92E00", Offset = "0xD91800", VA = "0x180D92E00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD8 token=0x600EFD8 RVA=0xD92E00");
        }

        [Token(Token = "0x600EFD9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD9 token=0x600EFD9 RVA=0x6C2000");
        }

        [Token(Token = "0x600EFDA")]
        [Address(RVA = "0xD92EA0", Offset = "0xD918A0", VA = "0x180D92EA0")]
        internal string _003CPreparePosesDropdown_003Eb__7_0(CustomizationHideoutMannequinPose pose)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDA token=0x600EFDA RVA=0xD92EA0");
        }

        [Token(Token = "0x600EFDB")]
        [Address(RVA = "0xD92F60", Offset = "0xD91960", VA = "0x180D92F60")]
        internal string _003CPreparePantsDropdown_003Eb__8_0(CustomizationSuite suite)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDB token=0x600EFDB RVA=0xD92F60");
        }
    }

    [Token(Token = "0x200263C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400D6A1")]
        [FieldOffset(Offset = "0x10")]
        public MannequinVisualSwitcher _003C_003E4__this;

        [Token(Token = "0x400D6A2")]
        [FieldOffset(Offset = "0x18")]
        public IReadOnlyList<CustomizationHideoutMannequinPose> poses;

        [Token(Token = "0x600EFDC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDC token=0x600EFDC RVA=0x6C2000");
        }

        [Token(Token = "0x600EFDD")]
        [Address(RVA = "0xD92FF0", Offset = "0xD919F0", VA = "0x180D92FF0")]
        internal void _003CPreparePosesDropdown_003Eb__1(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDD token=0x600EFDD RVA=0xD92FF0");
        }
    }

    [Token(Token = "0x200263D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400D6A3")]
        [FieldOffset(Offset = "0x10")]
        public MannequinVisualSwitcher _003C_003E4__this;

        [Token(Token = "0x400D6A4")]
        [FieldOffset(Offset = "0x18")]
        public IList<CustomizationSuite> suites;

        [Token(Token = "0x600EFDE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDE token=0x600EFDE RVA=0x6C2000");
        }

        [Token(Token = "0x600EFDF")]
        [Address(RVA = "0xD93100", Offset = "0xD91B00", VA = "0x180D93100")]
        internal void _003CPreparePantsDropdown_003Eb__1(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFDF token=0x600EFDF RVA=0xD93100");
        }
    }

    [Token(Token = "0x400D698")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x400D699")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DropDownBox _pantsDropdown;

    [Token(Token = "0x400D69A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private DropDownBox _poseDropdown;

    [Token(Token = "0x400D69B")]
    [FieldOffset(Offset = "0x88")]
    private Action<Item, CustomizationSuite> _onPantsChangedEvent;

    [Token(Token = "0x400D69C")]
    [FieldOffset(Offset = "0x90")]
    private Action<Item, CustomizationHideoutMannequinPose> _onPoseChangedEvent;

    [Token(Token = "0x400D69D")]
    [FieldOffset(Offset = "0x98")]
    private Item _mannequin;

    [Token(Token = "0x600EFD4")]
    [Address(RVA = "0xD923E0", Offset = "0xD90DE0", VA = "0x180D923E0")]
    public void Show(
        Item mannequin,
        string titleText,
        Action<Item, CustomizationSuite> onPantsChanged,
        Action<Item, CustomizationHideoutMannequinPose> onPoseChanged,
        List<CustomizationSuite> suites,
        CustomizationSuite currentSuite,
        List<CustomizationHideoutMannequinPose> poses,
        CustomizationHideoutMannequinPose currentPose
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD4 token=0x600EFD4 RVA=0xD923E0");
    }

    [Token(Token = "0x600EFD5")]
    [Address(RVA = "0xD92570", Offset = "0xD90F70", VA = "0x180D92570")]
    private void PreparePosesDropdown(IReadOnlyList<CustomizationHideoutMannequinPose> poses, CustomizationHideoutMannequinPose currentPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD5 token=0x600EFD5 RVA=0xD92570");
    }

    [Token(Token = "0x600EFD6")]
    [Address(RVA = "0xD92980", Offset = "0xD91380", VA = "0x180D92980")]
    private void PreparePantsDropdown(IList<CustomizationSuite> suites, CustomizationSuite currentSuite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD6 token=0x600EFD6 RVA=0xD92980");
    }

    [Token(Token = "0x600EFD7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public MannequinVisualSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EFD7 token=0x600EFD7 RVA=0xBD6320");
    }
}
