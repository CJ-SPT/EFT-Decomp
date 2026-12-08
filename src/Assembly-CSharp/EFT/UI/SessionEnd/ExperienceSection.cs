// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.SessionEnd;

[Token(Token = "0x2003D9E")]
public class ExperienceSection : IEnumerable<ExperienceArticle>, IEnumerable
{
    [Serializable]
    [Token(Token = "0x2003D9F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013E62")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013E63")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ExperienceArticle, int> _003C_003E9__10_0;

        [Token(Token = "0x60176AB")]
        [Address(RVA = "0x17C6880", Offset = "0x17C5280", VA = "0x1817C6880")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176AB token=0x60176AB RVA=0x17C6880");
        }

        [Token(Token = "0x60176AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176AC token=0x60176AC RVA=0x6C2000");
        }

        [Token(Token = "0x60176AD")]
        [Address(RVA = "0xCB5110", Offset = "0xCB3B10", VA = "0x180CB5110")]
        internal int _003Cget_Sum_003Eb__10_0(ExperienceArticle x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176AD token=0x60176AD RVA=0xCB5110");
        }
    }

    [Token(Token = "0x4013E5F")]
    [FieldOffset(Offset = "0x10")]
    public readonly string Name;

    [Token(Token = "0x4013E60")]
    [FieldOffset(Offset = "0x18")]
    public readonly List<ExperienceArticle> Articles;

    [Token(Token = "0x4013E61")]
    [FieldOffset(Offset = "0x20")]
    private readonly EStatGroupId _groupId;

    [Token(Token = "0x17003B2A")]
    public Sprite Icon
    {
        [Token(Token = "0x60176A3")]
        [Address(RVA = "0x17C61F0", Offset = "0x17C4BF0", VA = "0x1817C61F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A3 token=0x60176A3 RVA=0x17C61F0"); }
    }

    [Token(Token = "0x17003B2B")]
    public int Sum
    {
        [Token(Token = "0x60176A8")]
        [Address(RVA = "0x17C6530", Offset = "0x17C4F30", VA = "0x1817C6530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A8 token=0x60176A8 RVA=0x17C6530"); }
    }

    [Token(Token = "0x60176A4")]
    [Address(RVA = "0x17C6230", Offset = "0x17C4C30", VA = "0x1817C6230")]
    public ExperienceSection(string name, EStatGroupId groupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A4 token=0x60176A4 RVA=0x17C6230");
    }

    [Token(Token = "0x60176A5")]
    [Address(RVA = "0x17C6370", Offset = "0x17C4D70", VA = "0x1817C6370")]
    public void Add(string name, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A5 token=0x60176A5 RVA=0x17C6370");
    }

    [Token(Token = "0x60176A6")]
    [Address(RVA = "0x17C6450", Offset = "0x17C4E50", VA = "0x1817C6450", Slot = "4")]
    public IEnumerator<ExperienceArticle> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A6 token=0x60176A6 RVA=0x17C6450");
    }

    [Token(Token = "0x60176A7")]
    [Address(RVA = "0x17C6450", Offset = "0x17C4E50", VA = "0x1817C6450", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A7 token=0x60176A7 RVA=0x17C6450");
    }

    [Token(Token = "0x60176A9")]
    [Address(RVA = "0x17C66C0", Offset = "0x17C50C0", VA = "0x1817C66C0", Slot = "6")]
    public virtual string SumText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176A9 token=0x60176A9 RVA=0x17C66C0");
    }

    [Token(Token = "0x60176AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void ValidateExpIcon(PlayerExperienceIcon expIcon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176AA token=0x60176AA RVA=0x6C2000");
    }
}
