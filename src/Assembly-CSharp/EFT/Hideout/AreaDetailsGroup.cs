// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20025DC")]
public sealed class AreaDetailsGroup : IEnumerable<AreaDetailsData>, IEnumerable
{
    [Token(Token = "0x20025DD")]
    public struct DetailsEnumerator : IEnumerator<AreaDetailsData>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400D4A9")]
        [FieldOffset(Offset = "0x0")]
        private List<AreaDetailsData> _list;

        [Token(Token = "0x400D4AA")]
        [FieldOffset(Offset = "0x8")]
        private int _index;

        [Token(Token = "0x400D4AB")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private AreaDetailsData Current__BackingField;

        [Token(Token = "0x17002290")]
        public AreaDetailsData Current
        {
            [Token(Token = "0x600EE2E")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2E token=0x600EE2E RVA=0x747140");
            }
            [Token(Token = "0x600EE2F")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2F token=0x600EE2F RVA=0x700780"); }
        }

        [Token(Token = "0x17002291")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600EE30")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE30 token=0x600EE30 RVA=0x747140"); }
        }

        [Token(Token = "0x600EE31")]
        [Address(RVA = "0xD64110", Offset = "0xD62B10", VA = "0x180D64110")]
        internal DetailsEnumerator(List<AreaDetailsData> list)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE31 token=0x600EE31 RVA=0xD64110");
        }

        [Token(Token = "0x600EE32")]
        [Address(RVA = "0xD641C0", Offset = "0xD62BC0", VA = "0x180D641C0", Slot = "6")]
        public bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE32 token=0x600EE32 RVA=0xD641C0");
        }

        [Token(Token = "0x600EE33")]
        [Address(RVA = "0xD64260", Offset = "0xD62C60", VA = "0x180D64260", Slot = "8")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE33 token=0x600EE33 RVA=0xD64260");
        }

        [Token(Token = "0x600EE34")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE34 token=0x600EE34 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20025DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x400D4AC")]
        [FieldOffset(Offset = "0x10")]
        public EDetailsType type;

        [Token(Token = "0x600EE35")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE35 token=0x600EE35 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE36")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003CContainsType_003Eb__0(AreaDetailsData details)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE36 token=0x600EE36 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x20025DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400D4AD")]
        [FieldOffset(Offset = "0x10")]
        public EDetailsType type;

        [Token(Token = "0x600EE37")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE37 token=0x600EE37 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE38")]
        [Address(RVA = "0x907DB0", Offset = "0x9067B0", VA = "0x180907DB0")]
        internal bool _003Cget_Item_003Eb__0(AreaDetailsData details)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE38 token=0x600EE38 RVA=0x907DB0");
        }
    }

    [Token(Token = "0x400D4A7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<AreaDetailsGroup, AreaDetailsData, AreaDetailsCache, EDetailsChangeType> m_OnDetailsChanged;

    [Token(Token = "0x400D4A8")]
    [FieldOffset(Offset = "0x18")]
    private List<AreaDetailsData> _details;

    [Token(Token = "0x1700228E")]
    public int Count
    {
        [Token(Token = "0x600EE23")]
        [Address(RVA = "0xD636B0", Offset = "0xD620B0", VA = "0x180D636B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE23 token=0x600EE23 RVA=0xD636B0"); }
    }

    [Token(Token = "0x1700228F")]
    public AreaDetailsData this[EDetailsType type]
    {
        [Token(Token = "0x600EE24")]
        [Address(RVA = "0xD63700", Offset = "0xD62100", VA = "0x180D63700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE24 token=0x600EE24 RVA=0xD63700"); }
    }

    [Token(Token = "0x140002D2")]
    public event Action<AreaDetailsGroup, AreaDetailsData, AreaDetailsCache, EDetailsChangeType> OnDetailsChanged
    {
        [Token(Token = "0x600EE21")]
        [Address(RVA = "0xD63490", Offset = "0xD61E90", VA = "0x180D63490")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE21 token=0x600EE21 RVA=0xD63490"); }
        [Token(Token = "0x600EE22")]
        [Address(RVA = "0xD635A0", Offset = "0xD61FA0", VA = "0x180D635A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE22 token=0x600EE22 RVA=0xD635A0"); }
    }

    [Token(Token = "0x600EE25")]
    [Address(RVA = "0xD637F0", Offset = "0xD621F0", VA = "0x180D637F0")]
    public AreaDetailsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE25 token=0x600EE25 RVA=0xD637F0");
    }

    [Token(Token = "0x600EE26")]
    [Address(RVA = "0xD638B0", Offset = "0xD622B0", VA = "0x180D638B0")]
    public void Add(AreaDetailsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE26 token=0x600EE26 RVA=0xD638B0");
    }

    [Token(Token = "0x600EE27")]
    [Address(RVA = "0xD63A60", Offset = "0xD62460", VA = "0x180D63A60")]
    public bool Remove(AreaDetailsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE27 token=0x600EE27 RVA=0xD63A60");
    }

    [Token(Token = "0x600EE28")]
    [Address(RVA = "0xD63B80", Offset = "0xD62580", VA = "0x180D63B80")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE28 token=0x600EE28 RVA=0xD63B80");
    }

    [Token(Token = "0x600EE29")]
    [Address(RVA = "0xD63DA0", Offset = "0xD627A0", VA = "0x180D63DA0")]
    private void DetailsDataChangedHandler(AreaDetailsData data, AreaDetailsCache oldData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE29 token=0x600EE29 RVA=0xD63DA0");
    }

    [Token(Token = "0x600EE2A")]
    [Address(RVA = "0xD63DF0", Offset = "0xD627F0", VA = "0x180D63DF0")]
    public bool ContainsType(EDetailsType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2A token=0x600EE2A RVA=0xD63DF0");
    }

    [Token(Token = "0x600EE2B")]
    [Address(RVA = "0xD63ED0", Offset = "0xD628D0", VA = "0x180D63ED0")]
    public bool TryGetDetails(EDetailsType type, out AreaDetailsData result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2B token=0x600EE2B RVA=0xD63ED0");
    }

    [Token(Token = "0x600EE2C")]
    [Address(RVA = "0xD64010", Offset = "0xD62A10", VA = "0x180D64010", Slot = "4")]
    public IEnumerator<AreaDetailsData> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2C token=0x600EE2C RVA=0xD64010");
    }

    [Token(Token = "0x600EE2D")]
    [Address(RVA = "0xD64090", Offset = "0xD62A90", VA = "0x180D64090", Slot = "5")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE2D token=0x600EE2D RVA=0xD64090");
    }
}
