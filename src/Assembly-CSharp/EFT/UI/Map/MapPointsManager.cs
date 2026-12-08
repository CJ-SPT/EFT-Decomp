// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Map;

[Token(Token = "0x20040DD")]
public class MapPointsManager : UIElement
{
    [Serializable]
    [Token(Token = "0x20040DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40151D3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40151D4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ExtractionPoint, string> _003C_003E9__15_0;

        [Token(Token = "0x6018BEF")]
        [Address(RVA = "0x199DF60", Offset = "0x199C960", VA = "0x18199DF60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BEF token=0x6018BEF RVA=0x199DF60");
        }

        [Token(Token = "0x6018BF0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF0 token=0x6018BF0 RVA=0x6C2000");
        }

        [Token(Token = "0x6018BF1")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CSelectPoint_003Eb__15_0(ExtractionPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF1 token=0x6018BF1 RVA=0x9381A0");
        }
    }

    [Token(Token = "0x20040DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40151D5")]
        [FieldOffset(Offset = "0x10")]
        public EntryPoint entryPoint;

        [Token(Token = "0x6018BF2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF2 token=0x6018BF2 RVA=0x6C2000");
        }

        [Token(Token = "0x6018BF3")]
        [Address(RVA = "0x199E000", Offset = "0x199CA00", VA = "0x18199E000")]
        internal bool _003CEntryPointExtractions_003Eb__0(ExtractionPoint extraction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF3 token=0x6018BF3 RVA=0x199E000");
        }
    }

    [Token(Token = "0x20040E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40151D6")]
        [FieldOffset(Offset = "0x10")]
        public ExtractionPoint exfil;

        [Token(Token = "0x6018BF4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF4 token=0x6018BF4 RVA=0x6C2000");
        }

        [Token(Token = "0x6018BF5")]
        [Address(RVA = "0x199E070", Offset = "0x199CA70", VA = "0x18199E070")]
        internal bool _003CEligibleEntryPoints_003Eb__0(KeyValuePair<EntryPoint, EntryPointView> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BF5 token=0x6018BF5 RVA=0x199E070");
        }
    }

    [Token(Token = "0x40151CA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SimplePocketMap _pocketMap;

    [Token(Token = "0x40151CB")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private SelectEntryPointPanel _entryPointPanel;

    [Token(Token = "0x40151CC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private EntryPointView _entryPointTemplate;

    [Token(Token = "0x40151CD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ExtractionPointView _extractionPointTemplate;

    [Token(Token = "0x40151CE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private bool _editPointPositions;

    [Token(Token = "0x40151CF")]
    [FieldOffset(Offset = "0x91")]
    private bool _allowSelection;

    [Token(Token = "0x40151D0")]
    [FieldOffset(Offset = "0x98")]
    private MapPoints _pointsConfig;

    [Token(Token = "0x40151D1")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<EntryPoint, EntryPointView> _entryPoints;

    [Token(Token = "0x40151D2")]
    [FieldOffset(Offset = "0xA8")]
    private readonly List<ExtractionPointView> _extractionPoints;

    [Token(Token = "0x6018BE2")]
    [Address(RVA = "0x199B4E0", Offset = "0x1999EE0", VA = "0x18199B4E0")]
    public void Show(bool allowSelection, [CanBeNull] MapPoints mapPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE2 token=0x6018BE2 RVA=0x199B4E0");
    }

    [Token(Token = "0x6018BE3")]
    [Address(RVA = "0x199B580", Offset = "0x1999F80", VA = "0x18199B580")]
    private void CreateEntryMapPoint(EntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE3 token=0x6018BE3 RVA=0x199B580");
    }

    [Token(Token = "0x6018BE4")]
    [Address(RVA = "0x199BA30", Offset = "0x199A430", VA = "0x18199BA30")]
    private void OnEntryPointDisable(EntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE4 token=0x6018BE4 RVA=0x199BA30");
    }

    [Token(Token = "0x6018BE5")]
    [Address(RVA = "0x199BAB0", Offset = "0x199A4B0", VA = "0x18199BAB0")]
    private void CreateExtractionMapPoint(ExtractionPoint extractionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE5 token=0x6018BE5 RVA=0x199BAB0");
    }

    [Token(Token = "0x6018BE6")]
    [Address(RVA = "0x199BC20", Offset = "0x199A620", VA = "0x18199BC20")]
    private IEnumerable<ExtractionPoint> EntryPointExtractions(EntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE6 token=0x6018BE6 RVA=0x199BC20");
    }

    [Token(Token = "0x6018BE7")]
    [Address(RVA = "0x199BD50", Offset = "0x199A750", VA = "0x18199BD50")]
    private int EligibleEntryPoints(ExtractionPoint exfil)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE7 token=0x6018BE7 RVA=0x199BD50");
    }

    [Token(Token = "0x6018BE8")]
    [Address(RVA = "0x199BE80", Offset = "0x199A880", VA = "0x18199BE80")]
    public void SelectPoint([CanBeNull] EntryPoint entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE8 token=0x6018BE8 RVA=0x199BE80");
    }

    [Token(Token = "0x6018BE9")]
    [Address(RVA = "0x199C8A0", Offset = "0x199B2A0", VA = "0x18199C8A0")]
    public void Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BE9 token=0x6018BE9 RVA=0x199C8A0");
    }

    [Token(Token = "0x6018BEA")]
    [Address(RVA = "0x199D770", Offset = "0x199C170", VA = "0x18199D770")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BEA token=0x6018BEA RVA=0x199D770");
    }

    [Token(Token = "0x6018BEB")]
    [Address(RVA = "0x199DCA0", Offset = "0x199C6A0", VA = "0x18199DCA0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BEB token=0x6018BEB RVA=0x199DCA0");
    }

    [Token(Token = "0x6018BEC")]
    [Address(RVA = "0x199DCF0", Offset = "0x199C6F0", VA = "0x18199DCF0")]
    public MapPointsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BEC token=0x6018BEC RVA=0x199DCF0");
    }

    [Token(Token = "0x6018BED")]
    [Address(RVA = "0x199DE70", Offset = "0x199C870", VA = "0x18199DE70")]
    [CompilerGenerated]
    private void _003CCreateEntryMapPoint_003Eb__10_0(EntryPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BED token=0x6018BED RVA=0x199DE70");
    }

    [Token(Token = "0x6018BEE")]
    [Address(RVA = "0x199DEF0", Offset = "0x199C8F0", VA = "0x18199DEF0")]
    [CompilerGenerated]
    private void _003CCreateEntryMapPoint_003Eb__10_1(EntryPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018BEE token=0x6018BEE RVA=0x199DEF0");
    }
}
