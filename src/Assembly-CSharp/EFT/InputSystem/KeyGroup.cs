// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.InputSystem;

[Serializable]
[Token(Token = "0x200234C")]
public sealed class KeyGroup
{
    [Serializable]
    [Token(Token = "0x200234D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CAAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CAAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<InputSource, bool> _003C_003E9__6_0;

        [Token(Token = "0x400CAAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Converter<InputSource, InputSource> _003C_003E9__7_0;

        [Token(Token = "0x600E14B")]
        [Address(RVA = "0xC7C400", Offset = "0xC7AE00", VA = "0x180C7C400")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E14B token=0x600E14B RVA=0xC7C400");
        }

        [Token(Token = "0x600E14C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E14C token=0x600E14C RVA=0x6C2000");
        }

        [Token(Token = "0x600E14D")]
        [Address(RVA = "0xC55990", Offset = "0xC54390", VA = "0x180C55990")]
        internal bool _003Cget_PressTypeAvailable_003Eb__6_0(InputSource keyVariant)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E14D token=0x600E14D RVA=0xC55990");
        }

        [Token(Token = "0x600E14E")]
        [Address(RVA = "0xC55A00", Offset = "0xC54400", VA = "0x180C55A00")]
        internal InputSource _003CClone_003Eb__7_0(InputSource x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E14E token=0x600E14E RVA=0xC55A00");
        }
    }

    [Token(Token = "0x400CAA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public EGameKey keyName;

    [Token(Token = "0x400CAA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public List<InputSource> variants;

    [Token(Token = "0x400CAA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public EPressType pressType;

    [Token(Token = "0x400CAAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    [DefaultValue(true)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool pressAvailable;

    [NonSerialized]
    [Token(Token = "0x400CAAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x25")]
    public bool IgnorePool;

    [Token(Token = "0x17002009")]
    [JsonIgnore]
    public bool PressTypeAvailable
    {
        [Token(Token = "0x600E13F")]
        [Address(RVA = "0xC7B900", Offset = "0xC7A300", VA = "0x180C7B900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E13F token=0x600E13F RVA=0xC7B900"); }
    }

    [Token(Token = "0x600E140")]
    [Address(RVA = "0xC7BA70", Offset = "0xC7A470", VA = "0x180C7BA70")]
    public KeyGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E140 token=0x600E140 RVA=0xC7BA70");
    }

    [Token(Token = "0x600E141")]
    [Address(RVA = "0xC6A010", Offset = "0xC68A10", VA = "0x180C6A010", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E141 token=0x600E141 RVA=0xC6A010");
    }

    [Token(Token = "0x600E142")]
    [Address(RVA = "0xC7BC80", Offset = "0xC7A680", VA = "0x180C7BC80", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E142 token=0x600E142 RVA=0xC7BC80");
    }

    [Token(Token = "0x600E143")]
    [Address(RVA = "0xC7BCF0", Offset = "0xC7A6F0", VA = "0x180C7BCF0")]
    public bool Equals(KeyGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E143 token=0x600E143 RVA=0xC7BCF0");
    }

    [Token(Token = "0x600E144")]
    [Address(RVA = "0xC7BE40", Offset = "0xC7A840", VA = "0x180C7BE40")]
    public static bool EqualityCheck(KeyGroup x, KeyGroup y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E144 token=0x600E144 RVA=0xC7BE40");
    }

    [Token(Token = "0x600E145")]
    [Address(RVA = "0xC7BE60", Offset = "0xC7A860", VA = "0x180C7BE60")]
    public static KeyGroup CopyItem(KeyGroup item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E145 token=0x600E145 RVA=0xC7BE60");
    }

    [Token(Token = "0x600E146")]
    [Address(RVA = "0xC7BE80", Offset = "0xC7A880", VA = "0x180C7BE80")]
    public static KeyGroup Create(EGameKey gameKey, EPressType press, KeyCode main, [Optional] KeyCode? alt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E146 token=0x600E146 RVA=0xC7BE80");
    }

    [Token(Token = "0x600E147")]
    [Address(RVA = "0xC7C070", Offset = "0xC7AA70", VA = "0x180C7C070")]
    public static KeyGroup CreateFrom(KeyGroup source, EGameKey gameKey, EPressType pressType, bool ignorePool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E147 token=0x600E147 RVA=0xC7C070");
    }

    [Token(Token = "0x600E148")]
    [Address(RVA = "0xC7C0C0", Offset = "0xC7AAC0", VA = "0x180C7C0C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E148 token=0x600E148 RVA=0xC7C0C0");
    }

    [Token(Token = "0x600E149")]
    [Address(RVA = "0xC7C210", Offset = "0xC7AC10", VA = "0x180C7C210")]
    public KeyGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E149 token=0x600E149 RVA=0xC7C210");
    }

    [Token(Token = "0x600E14A")]
    [Address(RVA = "0xC7C220", Offset = "0xC7AC20", VA = "0x180C7C220")]
    [CompilerGenerated]
    internal static InputSource _003CCreate_003Eg__GetSource_007C13_0(KeyCode keyCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E14A token=0x600E14A RVA=0xC7C220");
    }
}
