// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Map;

[Token(Token = "0x20040D5")]
public class MapPoints : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x20040D6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015196")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015197")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EntryPoint, string> _003C_003E9__5_1;

        [Token(Token = "0x6018BBB")]
        [Address(RVA = "0x1998830", Offset = "0x1997230", VA = "0x181998830")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBB token=0x6018BBB RVA=0x1998830");
        }

        [Token(Token = "0x6018BBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBC token=0x6018BBC RVA=0x6C2000");
        }

        [Token(Token = "0x6018BBD")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal string _003CFillEligablePoints_003Eb__5_1(EntryPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBD token=0x6018BBD RVA=0xAD7900");
        }
    }

    [Token(Token = "0x20040D7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4015198")]
        [FieldOffset(Offset = "0x10")]
        public ExfiltrationPoint point;

        [Token(Token = "0x6018BBE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBE token=0x6018BBE RVA=0x6C2000");
        }

        [Token(Token = "0x6018BBF")]
        [Address(RVA = "0x19988D0", Offset = "0x19972D0", VA = "0x1819988D0")]
        internal bool _003CFillEligablePoints_003Eb__0(EntryPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBF token=0x6018BBF RVA=0x19988D0");
        }
    }

    [Token(Token = "0x4015192")]
    [FieldOffset(Offset = "0x18")]
    public List<EntryPoint> EntryPoints;

    [Token(Token = "0x4015193")]
    [FieldOffset(Offset = "0x20")]
    public List<ExtractionPoint> ExtractionPoints;

    [Token(Token = "0x4015194")]
    private const string MapPointPath = "MapPointConfigs/";

    [Token(Token = "0x4015195")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, MapPoints> Map;

    [Token(Token = "0x6018BB7")]
    [Address(RVA = "0x1997F90", Offset = "0x1996990", VA = "0x181997F90")]
    public static MapPoints Load(string locationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB7 token=0x6018BB7 RVA=0x1997F90");
    }

    [Token(Token = "0x6018BB8")]
    [Address(RVA = "0x1998140", Offset = "0x1996B40", VA = "0x181998140")]
    public static void FillEligablePoints(ExfiltrationPoint point, string locationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB8 token=0x6018BB8 RVA=0x1998140");
    }

    [Token(Token = "0x6018BB9")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public MapPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BB9 token=0x6018BB9 RVA=0x9624C0");
    }

    [Token(Token = "0x6018BBA")]
    [Address(RVA = "0x1998750", Offset = "0x1997150", VA = "0x181998750")]
    static MapPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BBA token=0x6018BBA RVA=0x1998750");
    }
}
