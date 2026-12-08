// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026C4")]
public class PaperTargetControl : InteractiveShootingRange
{
    [Serializable]
    [Token(Token = "0x20026C5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D937")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D938")]
        [FieldOffset(Offset = "0x8")]
        public static Func<PaperTarget, bool> _003C_003E9__4_0;

        [Token(Token = "0x600F2DF")]
        [Address(RVA = "0xDE4AA0", Offset = "0xDE34A0", VA = "0x180DE4AA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2DF token=0x600F2DF RVA=0xDE4AA0");
        }

        [Token(Token = "0x600F2E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E0 token=0x600F2E0 RVA=0x6C2000");
        }

        [Token(Token = "0x600F2E1")]
        [Address(RVA = "0xDE4B40", Offset = "0xDE3540", VA = "0x180DE4B40")]
        internal bool _003CFindTargetsButton_003Eb__4_0(PaperTarget v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2E1 token=0x600F2E1 RVA=0xDE4B40");
        }
    }

    [Token(Token = "0x400D935")]
    [FieldOffset(Offset = "0x60")]
    [Space]
    [SerializeField]
    private PaperTarget[] _paperTargets;

    [Token(Token = "0x400D936")]
    [FieldOffset(Offset = "0x68")]
    [Space]
    [SerializeField]
    private AudioSource _replaceTargetsAudio;

    [Token(Token = "0x600F2DB")]
    [Address(RVA = "0xDE4580", Offset = "0xDE2F80", VA = "0x180DE4580", Slot = "22")]
    public override AvailableInteractionState InteractionStates(HideoutPlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2DB token=0x600F2DB RVA=0xDE4580");
    }

    [Token(Token = "0x600F2DC")]
    [Address(RVA = "0xDE4790", Offset = "0xDE3190", VA = "0x180DE4790")]
    private void ReplaceTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2DC token=0x600F2DC RVA=0xDE4790");
    }

    [Token(Token = "0x600F2DD")]
    [Address(RVA = "0xDE4810", Offset = "0xDE3210", VA = "0x180DE4810")]
    private void FindTargetsButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2DD token=0x600F2DD RVA=0xDE4810");
    }

    [Token(Token = "0x600F2DE")]
    [Address(RVA = "0xDE27D0", Offset = "0xDE11D0", VA = "0x180DE27D0")]
    public PaperTargetControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F2DE token=0x600F2DE RVA=0xDE27D0");
    }
}
