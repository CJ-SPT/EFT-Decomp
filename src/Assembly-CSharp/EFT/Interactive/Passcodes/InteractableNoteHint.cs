// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Passcodes;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive.Passcodes;

[Token(Token = "0x2003613")]
public class InteractableNoteHint : InteractableObject, IHintObject
{
    [Serializable]
    [Token(Token = "0x2003614")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011515")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011516")]
        [FieldOffset(Offset = "0x8")]
        public static Predicate<TutorialHintLine> _003C_003E9__6_0;

        [Token(Token = "0x6014BF0")]
        [Address(RVA = "0x13FE6E0", Offset = "0x13FD0E0", VA = "0x1813FE6E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF0 token=0x6014BF0 RVA=0x13FE6E0");
        }

        [Token(Token = "0x6014BF1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF1 token=0x6014BF1 RVA=0x6C2000");
        }

        [Token(Token = "0x6014BF2")]
        [Address(RVA = "0x13FE780", Offset = "0x13FD180", VA = "0x1813FE780")]
        internal bool _003CApplyHint_003Eb__6_0(TutorialHintLine x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BF2 token=0x6014BF2 RVA=0x13FE780");
        }
    }

    [Token(Token = "0x4011513")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private TutorialHintData _hintData;

    [Token(Token = "0x4011514")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _localizationInteractionText;

    [Token(Token = "0x17003653")]
    public TutorialHintData HintData
    {
        [Token(Token = "0x6014BEC")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06014BEC nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hintData;
        }
    }

    [Token(Token = "0x17003654")]
    public string LocalizationInteractionText
    {
        [Token(Token = "0x6014BED")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06014BED nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._localizationInteractionText;
        }
    }

    [Token(Token = "0x6014BEE")]
    [Address(RVA = "0x13FE0F0", Offset = "0x13FCAF0", VA = "0x1813FE0F0", Slot = "20")]
    public void ApplyHint(string formattedHintData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BEE token=0x6014BEE RVA=0x13FE0F0");
    }

    [Token(Token = "0x6014BEF")]
    [Address(RVA = "0x13FE400", Offset = "0x13FCE00", VA = "0x1813FE400")]
    public InteractableNoteHint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BEF token=0x6014BEF RVA=0x13FE400");
    }
}
