// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003439")]
public sealed class TraderDialogHistory : IEnumerable<TraderDialogHistory.DialogHistoryLine>, IEnumerable, IDisposable
{
    [Token(Token = "0x200343A")]
    public readonly struct DialogHistoryLine
    {
        [Token(Token = "0x4010B3E")]
        [FieldOffset(Offset = "0x0")]
        public readonly EDialogSide DialogSide;

        [Token(Token = "0x4010B3F")]
        [FieldOffset(Offset = "0x8")]
        private readonly DialogLineTextConstructor _lineTextConstructor;

        [Token(Token = "0x4010B40")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private readonly string SpeakerName__BackingField;

        [Token(Token = "0x4010B41")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly MongoID Id__BackingField;

        [Token(Token = "0x170033E8")]
        public string Line
        {
            [Token(Token = "0x6013CF0")]
            [Address(RVA = "0x12A0140", Offset = "0x129EB40", VA = "0x1812A0140")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF0 token=0x6013CF0 RVA=0x12A0140"); }
        }

        [Token(Token = "0x170033E9")]
        public string SpeakerName
        {
            [Token(Token = "0x6013CF1")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF1 token=0x6013CF1 RVA=0x747140"); }
        }

        [Token(Token = "0x170033EA")]
        public MongoID Id
        {
            [Token(Token = "0x6013CF2")]
            [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF2 token=0x6013CF2 RVA=0x760320"); }
        }

        [Token(Token = "0x6013CF3")]
        [Address(RVA = "0x12A0270", Offset = "0x129EC70", VA = "0x1812A0270")]
        public DialogHistoryLine(EDialogSide dialogSide, string speakerName, DialogLineTextConstructor textConstructor, MongoID id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF3 token=0x6013CF3 RVA=0x12A0270");
        }
    }

    [Serializable]
    [Token(Token = "0x200343B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010B42")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010B43")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DialogHistoryLine, string> _003C_003E9__17_0;

        [Token(Token = "0x6013CF4")]
        [Address(RVA = "0x12A03A0", Offset = "0x129EDA0", VA = "0x1812A03A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF4 token=0x6013CF4 RVA=0x12A03A0");
        }

        [Token(Token = "0x6013CF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF5 token=0x6013CF5 RVA=0x6C2000");
        }

        [Token(Token = "0x6013CF6")]
        [Address(RVA = "0x12A0440", Offset = "0x129EE40", VA = "0x1812A0440")]
        internal string _003CToString_003Eb__17_0(DialogHistoryLine l)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF6 token=0x6013CF6 RVA=0x12A0440");
        }
    }

    [Token(Token = "0x4010B39")]
    private const int HISTORY_SIZE = 100;

    [Token(Token = "0x4010B3A")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _capacity;

    [Token(Token = "0x4010B3B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Queue<DialogHistoryLine> _lines;

    [Token(Token = "0x4010B3C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private MongoID SourceId__BackingField;

    [Token(Token = "0x4010B3D")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action<DialogHistoryLine> m_OnLineAdded;

    [Token(Token = "0x170033E7")]
    public MongoID SourceId
    {
        [Token(Token = "0x6013CE5")]
        [Address(RVA = "0x129F5D0", Offset = "0x129DFD0", VA = "0x18129F5D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE5 token=0x6013CE5 RVA=0x129F5D0"); }
        [Token(Token = "0x6013CE6")]
        [Address(RVA = "0x129F5F0", Offset = "0x129DFF0", VA = "0x18129F5F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE6 token=0x6013CE6 RVA=0x129F5F0"); }
    }

    [Token(Token = "0x140003E6")]
    public event Action<DialogHistoryLine> OnLineAdded
    {
        [Token(Token = "0x6013CE7")]
        [Address(RVA = "0x129F660", Offset = "0x129E060", VA = "0x18129F660")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE7 token=0x6013CE7 RVA=0x129F660"); }
        [Token(Token = "0x6013CE8")]
        [Address(RVA = "0x129F770", Offset = "0x129E170", VA = "0x18129F770")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE8 token=0x6013CE8 RVA=0x129F770"); }
    }

    [Token(Token = "0x6013CE9")]
    [Address(RVA = "0x129F880", Offset = "0x129E280", VA = "0x18129F880")]
    public TraderDialogHistory(int capacity = 100)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CE9 token=0x6013CE9 RVA=0x129F880");
    }

    [Token(Token = "0x6013CEA")]
    [Address(RVA = "0x129FA30", Offset = "0x129E430", VA = "0x18129FA30")]
    public void Init(MongoID sourceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CEA token=0x6013CEA RVA=0x129FA30");
    }

    [Token(Token = "0x6013CEB")]
    [Address(RVA = "0x129FB50", Offset = "0x129E550", VA = "0x18129FB50")]
    public void AddLine(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CEB token=0x6013CEB RVA=0x129FB50");
    }

    [Token(Token = "0x6013CEC")]
    [Address(RVA = "0x129FDF0", Offset = "0x129E7F0", VA = "0x18129FDF0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CEC token=0x6013CEC RVA=0x129FDF0");
    }

    [Token(Token = "0x6013CED")]
    [Address(RVA = "0x129FE90", Offset = "0x129E890", VA = "0x18129FE90", Slot = "4")]
    public IEnumerator<DialogHistoryLine> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CED token=0x6013CED RVA=0x129FE90");
    }

    [Token(Token = "0x6013CEE")]
    [Address(RVA = "0x129FF90", Offset = "0x129E990", VA = "0x18129FF90", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CEE token=0x6013CEE RVA=0x129FF90");
    }

    [Token(Token = "0x6013CEF")]
    [Address(RVA = "0x129FFA0", Offset = "0x129E9A0", VA = "0x18129FFA0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CEF token=0x6013CEF RVA=0x129FFA0");
    }
}
