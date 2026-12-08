// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C1F")]
public sealed class Encyclopedia
{
    [Serializable]
    [Token(Token = "0x2001C20")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A44A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A44B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, bool>, MongoID> _003C_003E9__11_0;

        [Token(Token = "0x400A44C")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, bool>, bool> _003C_003E9__11_1;

        [Token(Token = "0x600BAF7")]
        [Address(RVA = "0x8E4C80", Offset = "0x8E3680", VA = "0x1808E4C80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF7 token=0x600BAF7 RVA=0x8E4C80");
        }

        [Token(Token = "0x600BAF8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF8 token=0x600BAF8 RVA=0x6C2000");
        }

        [Token(Token = "0x600BAF9")]
        [Address(RVA = "0x8E4D20", Offset = "0x8E3720", VA = "0x1808E4D20")]
        internal MongoID _003CToDescriptor_003Eb__11_0(KeyValuePair<MongoID, bool> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF9 token=0x600BAF9 RVA=0x8E4D20");
        }

        [Token(Token = "0x600BAFA")]
        [Address(RVA = "0x8E4D70", Offset = "0x8E3770", VA = "0x1808E4D70")]
        internal bool _003CToDescriptor_003Eb__11_1(KeyValuePair<MongoID, bool> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAFA token=0x600BAFA RVA=0x8E4D70");
        }
    }

    [Token(Token = "0x400A447")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<MongoID> m_OnExamine;

    [Token(Token = "0x400A448")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<MongoID, bool> _examineData;

    [Token(Token = "0x400A449")]
    [FieldOffset(Offset = "0x20")]
    private readonly IReadOnlyDictionary<MongoID, bool> _completableDataReference;

    [Token(Token = "0x14000217")]
    public event Action<MongoID> OnExamine
    {
        [Token(Token = "0x600BAEE")]
        [Address(RVA = "0x8E4240", Offset = "0x8E2C40", VA = "0x1808E4240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAEE token=0x600BAEE RVA=0x8E4240"); }
        [Token(Token = "0x600BAEF")]
        [Address(RVA = "0x8E4350", Offset = "0x8E2D50", VA = "0x1808E4350")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAEF token=0x600BAEF RVA=0x8E4350"); }
    }

    [Token(Token = "0x600BAF0")]
    [Address(RVA = "0x8E4460", Offset = "0x8E2E60", VA = "0x1808E4460")]
    public Encyclopedia(Dictionary<MongoID, bool> examineData, IReadOnlyDictionary<MongoID, bool> completableData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF0 token=0x600BAF0 RVA=0x8E4460");
    }

    [Token(Token = "0x600BAF1")]
    [Address(RVA = "0x8E4590", Offset = "0x8E2F90", VA = "0x1808E4590")]
    public bool Examined(ItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF1 token=0x600BAF1 RVA=0x8E4590");
    }

    [Token(Token = "0x600BAF2")]
    [Address(RVA = "0x8E4640", Offset = "0x8E3040", VA = "0x1808E4640")]
    public bool Viewed(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF2 token=0x600BAF2 RVA=0x8E4640");
    }

    [Token(Token = "0x600BAF3")]
    [Address(RVA = "0x8E4700", Offset = "0x8E3100", VA = "0x1808E4700")]
    public bool Available(ItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF3 token=0x600BAF3 RVA=0x8E4700");
    }

    [Token(Token = "0x600BAF4")]
    [Address(RVA = "0x8E4860", Offset = "0x8E3260", VA = "0x1808E4860")]
    public bool Forget(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF4 token=0x600BAF4 RVA=0x8E4860");
    }

    [Token(Token = "0x600BAF5")]
    [Address(RVA = "0x8E4930", Offset = "0x8E3330", VA = "0x1808E4930")]
    public void Learn(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF5 token=0x600BAF5 RVA=0x8E4930");
    }

    [Token(Token = "0x600BAF6")]
    [Address(RVA = "0x8E49F0", Offset = "0x8E33F0", VA = "0x1808E49F0")]
    public Dictionary<MongoID, bool> ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BAF6 token=0x600BAF6 RVA=0x8E49F0");
    }
}
