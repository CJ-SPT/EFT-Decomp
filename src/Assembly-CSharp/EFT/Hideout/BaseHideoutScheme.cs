// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002585")]
public abstract class BaseHideoutScheme
{
    [Serializable]
    [Token(Token = "0x2002586")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D367")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D368")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<Requirement> _003C_003E9__29_0;

        [Token(Token = "0x600EC3C")]
        [Address(RVA = "0xD472C0", Offset = "0xD45CC0", VA = "0x180D472C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC3C token=0x600EC3C RVA=0xD472C0");
        }

        [Token(Token = "0x600EC3D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC3D token=0x600EC3D RVA=0x6C2000");
        }

        [Token(Token = "0x600EC3E")]
        [Address(RVA = "0xD47360", Offset = "0xD45D60", VA = "0x180D47360")]
        internal int _003COnDeserializedMethod_003Eb__29_0(Requirement x, Requirement y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC3E token=0x600EC3E RVA=0xD47360");
        }
    }

    [Token(Token = "0x400D359")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<BaseHideoutScheme> m_OnAddToFavorite;

    [Token(Token = "0x400D35A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<BaseHideoutScheme> m_OnRemoveFromFavorite;

    [Token(Token = "0x400D35B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<string> _itemDuplicates;

    [Token(Token = "0x400D35C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("_id")]
    public string _id;

    [Token(Token = "0x400D35D")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("count")]
    public int count;

    [Token(Token = "0x400D35E")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("continuous")]
    public bool continuous;

    [Token(Token = "0x400D35F")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("productionLimitCount")]
    public int productionLimitCount;

    [Token(Token = "0x400D360")]
    [FieldOffset(Offset = "0x34")]
    [JsonProperty("isCodeProduction")]
    public bool isCodeProduction;

    [Token(Token = "0x400D361")]
    [FieldOffset(Offset = "0x38")]
    public int areaType;

    [Token(Token = "0x400D362")]
    [FieldOffset(Offset = "0x3C")]
    public float productionTime;

    [Token(Token = "0x400D363")]
    [FieldOffset(Offset = "0x40")]
    public bool needFuelForAllProductionTime;

    [Token(Token = "0x400D364")]
    [FieldOffset(Offset = "0x41")]
    public bool locked;

    [Token(Token = "0x400D365")]
    [FieldOffset(Offset = "0x44")]
    public int Level;

    [Token(Token = "0x400D366")]
    [FieldOffset(Offset = "0x48")]
    public Requirement[] requirements;

    [Token(Token = "0x17002216")]
    public bool HasRequirements
    {
        [Token(Token = "0x600EC30")]
        [Address(RVA = "0xD46620", Offset = "0xD45020", VA = "0x180D46620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC30 token=0x600EC30 RVA=0xD46620"); }
    }

    [Token(Token = "0x17002217")]
    public int FavoriteIndex
    {
        [Token(Token = "0x600EC31")]
        [Address(RVA = "0xD46640", Offset = "0xD45040", VA = "0x180D46640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC31 token=0x600EC31 RVA=0xD46640"); }
    }

    [Token(Token = "0x17002218")]
    public bool FavoriteScheme
    {
        [Token(Token = "0x600EC32")]
        [Address(RVA = "0xD466B0", Offset = "0xD450B0", VA = "0x180D466B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC32 token=0x600EC32 RVA=0xD466B0"); }
        [Token(Token = "0x600EC33")]
        [Address(RVA = "0xD46720", Offset = "0xD45120", VA = "0x180D46720")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC33 token=0x600EC33 RVA=0xD46720"); }
    }

    [Token(Token = "0x17002219")]
    public IEnumerable<ItemRequirement> RequiredItems
    {
        [Token(Token = "0x600EC34")]
        [Address(RVA = "0xD469C0", Offset = "0xD453C0", VA = "0x180D469C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC34 token=0x600EC34 RVA=0xD469C0"); }
    }

    [Token(Token = "0x1700221A")]
    public virtual EOwnerType SchemeOwnerType
    {
        [Token(Token = "0x600EC35")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC35 token=0x600EC35 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x140002C6")]
    public event Action<BaseHideoutScheme> OnAddToFavorite
    {
        [Token(Token = "0x600EC2C")]
        [Address(RVA = "0xD461E0", Offset = "0xD44BE0", VA = "0x180D461E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2C token=0x600EC2C RVA=0xD461E0"); }
        [Token(Token = "0x600EC2D")]
        [Address(RVA = "0xD462F0", Offset = "0xD44CF0", VA = "0x180D462F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2D token=0x600EC2D RVA=0xD462F0"); }
    }

    [Token(Token = "0x140002C7")]
    public event Action<BaseHideoutScheme> OnRemoveFromFavorite
    {
        [Token(Token = "0x600EC2E")]
        [Address(RVA = "0xD46400", Offset = "0xD44E00", VA = "0x180D46400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2E token=0x600EC2E RVA=0xD46400"); }
        [Token(Token = "0x600EC2F")]
        [Address(RVA = "0xD46510", Offset = "0xD44F10", VA = "0x180D46510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC2F token=0x600EC2F RVA=0xD46510"); }
    }

    [Token(Token = "0x600EC36")]
    [Address(RVA = "0xD46A00", Offset = "0xD45400", VA = "0x180D46A00")]
    [OnDeserialized]
    private void OnDeserializedMethod(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC36 token=0x600EC36 RVA=0xD46A00");
    }

    [Token(Token = "0x600EC37")]
    [Address(RVA = "0xD46D40", Offset = "0xD45740", VA = "0x180D46D40")]
    public ProducingItemController GetProducingItem(float speedCoefficient, float reductionCoefficient = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC37 token=0x600EC37 RVA=0xD46D40");
    }

    [Token(Token = "0x600EC38")]
    [Address(RVA = "0xD46EF0", Offset = "0xD458F0", VA = "0x180D46EF0")]
    private void CheckItemDuplicates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC38 token=0x600EC38 RVA=0xD46EF0");
    }

    [Token(Token = "0x600EC39")]
    [Address(RVA = "0xD47150", Offset = "0xD45B50", VA = "0x180D47150")]
    private void SetSchemeLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC39 token=0x600EC39 RVA=0xD47150");
    }

    [Token(Token = "0x600EC3A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseHideoutScheme()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC3A token=0x600EC3A RVA=0x6C2000");
    }

    [Token(Token = "0x600EC3B")]
    [Address(RVA = "0xD471E0", Offset = "0xD45BE0", VA = "0x180D471E0")]
    static BaseHideoutScheme()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC3B token=0x600EC3B RVA=0xD471E0");
    }
}
