// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.Map;

[Token(Token = "0x20040E1")]
public class SelectEntryPointController
{
    [Serializable]
    [Token(Token = "0x20040E2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40151DB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40151DC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EntryPoint, bool> _003C_003E9__5_0;

        [Token(Token = "0x40151DD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EntryPoint, int> _003C_003E9__9_0;

        [Token(Token = "0x6018BFE")]
        [Address(RVA = "0x199E9C0", Offset = "0x199D3C0", VA = "0x18199E9C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFE token=0x6018BFE RVA=0x199E9C0");
        }

        [Token(Token = "0x6018BFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFF token=0x6018BFF RVA=0x6C2000");
        }

        [Token(Token = "0x6018C00")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003Cget_SelectedPoint_003Eb__5_0(EntryPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C00 token=0x6018C00 RVA=0x76A2A0");
        }

        [Token(Token = "0x6018C01")]
        [Address(RVA = "0xAD7380", Offset = "0xAD5D80", VA = "0x180AD7380")]
        internal int _003C_002Ector_003Eb__9_0(EntryPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018C01 token=0x6018C01 RVA=0xAD7380");
        }
    }

    [Token(Token = "0x40151D7")]
    [FieldOffset(Offset = "0x10")]
    private int _selectedIndex;

    [Token(Token = "0x40151D8")]
    [FieldOffset(Offset = "0x14")]
    private bool _allowSelection;

    [Token(Token = "0x40151D9")]
    [FieldOffset(Offset = "0x18")]
    private List<EntryPoint> _entryPoints;

    [Token(Token = "0x40151DA")]
    [FieldOffset(Offset = "0x20")]
    private EntryPoint _selectedPoint;

    [Token(Token = "0x17003DB1")]
    public EntryPoint SelectedPoint
    {
        [Token(Token = "0x6018BF6")]
        [Address(RVA = "0x199E0F0", Offset = "0x199CAF0", VA = "0x18199E0F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF6 token=0x6018BF6 RVA=0x199E0F0"); }
        [Token(Token = "0x6018BF7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF7 token=0x6018BF7 RVA=0x710A20"); }
    }

    [Token(Token = "0x17003DB2")]
    public EntryPoint LastPoint
    {
        [Token(Token = "0x6018BF8")]
        [Address(RVA = "0x199E370", Offset = "0x199CD70", VA = "0x18199E370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF8 token=0x6018BF8 RVA=0x199E370"); }
    }

    [Token(Token = "0x6018BF9")]
    [Address(RVA = "0x199E3B0", Offset = "0x199CDB0", VA = "0x18199E3B0")]
    public SelectEntryPointController(bool allowSelection, EntryPoint[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF9 token=0x6018BF9 RVA=0x199E3B0");
    }

    [Token(Token = "0x6018BFA")]
    [Address(RVA = "0x199E6F0", Offset = "0x199D0F0", VA = "0x18199E6F0")]
    public void SelectPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFA token=0x6018BFA RVA=0x199E6F0");
    }

    [Token(Token = "0x6018BFB")]
    [Address(RVA = "0x199E7A0", Offset = "0x199D1A0", VA = "0x18199E7A0")]
    public void SelectNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFB token=0x6018BFB RVA=0x199E7A0");
    }

    [Token(Token = "0x6018BFC")]
    [Address(RVA = "0x199E840", Offset = "0x199D240", VA = "0x18199E840")]
    public void Select(EntryPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFC token=0x6018BFC RVA=0x199E840");
    }

    [Token(Token = "0x6018BFD")]
    [Address(RVA = "0x199E910", Offset = "0x199D310", VA = "0x18199E910")]
    public void Free()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BFD token=0x6018BFD RVA=0x199E910");
    }
}
