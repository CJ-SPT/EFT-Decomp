// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004018")]
public sealed class Offer : IExchangeable
{
    [Token(Token = "0x2004019")]
    public sealed class Merchant
    {
        [Token(Token = "0x4014CCE")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Id")]
        public MongoID Id;

        [Token(Token = "0x4014CCF")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("Aid")]
        public int Aid;

        [Token(Token = "0x4014CD0")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("Nickname")]
        public string Nickname;

        [Token(Token = "0x4014CD1")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("Rating")]
        public float Rating;

        [Token(Token = "0x4014CD2")]
        [FieldOffset(Offset = "0x3C")]
        [JsonProperty("MemberType")]
        public EMemberCategory MemberType;

        [Token(Token = "0x4014CD3")]
        [FieldOffset(Offset = "0x40")]
        [JsonProperty("Avatar")]
        public string Avatar;

        [Token(Token = "0x4014CD4")]
        [FieldOffset(Offset = "0x48")]
        [JsonProperty("IsRatingGrowing")]
        public bool IsRatingGrowing;

        [Token(Token = "0x4014CD5")]
        [FieldOffset(Offset = "0x4C")]
        [JsonProperty("selectedMemberCategory")]
        public EMemberCategory SelectedMemberType;

        [Token(Token = "0x17003D1A")]
        public string CorrectedNickname
        {
            [Token(Token = "0x6018718")]
            [Address(RVA = "0x1927A70", Offset = "0x1926470", VA = "0x181927A70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018718 token=0x6018718 RVA=0x1927A70"); }
        }

        [Token(Token = "0x6018719")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Merchant()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018719 token=0x6018719 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4014CB7")]
    private const int RENEW_MODIFIER = 25;

    [Token(Token = "0x4014CB8")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<Offer, bool> m_OnSelectToPurchase;

    [Token(Token = "0x4014CB9")]
    [FieldOffset(Offset = "0x18")]
    public long IntId;

    [Token(Token = "0x4014CBA")]
    [FieldOffset(Offset = "0x20")]
    public int ItemsCost;

    [Token(Token = "0x4014CBB")]
    [FieldOffset(Offset = "0x24")]
    public int RequirementsCost;

    [Token(Token = "0x4014CBC")]
    [FieldOffset(Offset = "0x28")]
    public DateTime StartTime;

    [Token(Token = "0x4014CBD")]
    [FieldOffset(Offset = "0x30")]
    public string Name;

    [Token(Token = "0x4014CBE")]
    [FieldOffset(Offset = "0x38")]
    public string ShortName;

    [Token(Token = "0x4014CBF")]
    [FieldOffset(Offset = "0x40")]
    public int LoyaltyLevel;

    [Token(Token = "0x4014CC0")]
    [FieldOffset(Offset = "0x44")]
    public bool Locked;

    [Token(Token = "0x4014CC1")]
    [FieldOffset(Offset = "0x45")]
    public bool UnlimitedCount;

    [Token(Token = "0x4014CC2")]
    [FieldOffset(Offset = "0x48")]
    public int SummaryCost;

    [Token(Token = "0x4014CC3")]
    [FieldOffset(Offset = "0x50")]
    [JsonIgnore]
    public Merchant User;

    [Token(Token = "0x4014CC4")]
    [FieldOffset(Offset = "0x58")]
    [JsonIgnore]
    public bool NotAvailable;

    [Token(Token = "0x4014CC5")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x4014CC6")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Item Item__BackingField;

    [Token(Token = "0x4014CC7")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private IExchangeRequirement[] Requirements__BackingField;

    [Token(Token = "0x4014CC8")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private bool SellInOnePiece__BackingField;

    [Token(Token = "0x4014CC9")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private DateTime EndTime__BackingField;

    [Token(Token = "0x4014CCA")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private int Quantity__BackingField;

    [Token(Token = "0x4014CCB")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private int BuyRestrictionMax__BackingField;

    [Token(Token = "0x4014CCC")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private int BuyRestrictionCurrent__BackingField;

    [Token(Token = "0x4014CCD")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private bool AvailableTimePassed__BackingField;

    [Token(Token = "0x17003D08")]
    public int TotalItemCount
    {
        [Token(Token = "0x60186F9")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        get
        {
            // Reimplemented token=0x060186F9 nativeRVA=0xD02510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Quantity__BackingField;
        }
    }

    [Token(Token = "0x17003D09")]
    [JsonIgnore]
    public bool OnlyMoney
    {
        [Token(Token = "0x60186FA")]
        [Address(RVA = "0x1927440", Offset = "0x1925E40", VA = "0x181927440", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186FA token=0x60186FA RVA=0x1927440"); }
    }

    [Token(Token = "0x17003D0A")]
    public string Id
    {
        [Token(Token = "0x60186FB")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186FB nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x60186FC")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186FC token=0x60186FC RVA=0x7227D0"); }
    }

    [Token(Token = "0x17003D0B")]
    public EMemberCategory MemberType
    {
        [Token(Token = "0x60186FD")]
        [Address(RVA = "0x1927550", Offset = "0x1925F50", VA = "0x181927550", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186FD token=0x60186FD RVA=0x1927550"); }
    }

    [Token(Token = "0x17003D0C")]
    public Item Item
    {
        [Token(Token = "0x60186FE")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060186FE nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
        [Token(Token = "0x60186FF")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186FF token=0x60186FF RVA=0x722840"); }
    }

    [Token(Token = "0x17003D0D")]
    public IExchangeRequirement[] Requirements
    {
        [Token(Token = "0x6018700")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018700 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Requirements__BackingField;
        }
        [Token(Token = "0x6018701")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018701 token=0x6018701 RVA=0x7228A0"); }
    }

    [Token(Token = "0x17003D0E")]
    public bool SellInOnePiece
    {
        [Token(Token = "0x6018702")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018702 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SellInOnePiece__BackingField;
        }
        [Token(Token = "0x6018703")]
        [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018703 nativeRVA=0xA8CCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SellInOnePiece__BackingField = value;
        }
    }

    [Token(Token = "0x17003D0F")]
    public DateTime EndTime
    {
        [Token(Token = "0x6018704")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "11")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018704 token=0x6018704 RVA=0x702D60"); }
        [Token(Token = "0x6018705")]
        [Address(RVA = "0xDC1F80", Offset = "0xDC0980", VA = "0x180DC1F80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018705 token=0x6018705 RVA=0xDC1F80"); }
    }

    [Token(Token = "0x17003D10")]
    public int Quantity
    {
        [Token(Token = "0x6018706")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018706 nativeRVA=0xD02510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Quantity__BackingField;
        }
        [Token(Token = "0x6018707")]
        [Address(RVA = "0xDC1F90", Offset = "0xDC0990", VA = "0x180DC1F90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018707 nativeRVA=0xDC1F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Quantity__BackingField = value;
        }
    }

    [Token(Token = "0x17003D11")]
    public int BuyRestrictionMax
    {
        [Token(Token = "0x6018708")]
        [Address(RVA = "0x1927570", Offset = "0x1925F70", VA = "0x181927570", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018708 nativeRVA=0x1927570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BuyRestrictionMax__BackingField;
        }
        [Token(Token = "0x6018709")]
        [Address(RVA = "0x1927580", Offset = "0x1925F80", VA = "0x181927580")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018709 nativeRVA=0x1927580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BuyRestrictionMax__BackingField = value;
        }
    }

    [Token(Token = "0x17003D12")]
    [JsonIgnore]
    public int BuyRestrictionCurrent
    {
        [Token(Token = "0x601870A")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601870A nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BuyRestrictionCurrent__BackingField;
        }
        [Token(Token = "0x601870B")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040", Slot = "14")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601870B nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BuyRestrictionCurrent__BackingField = value;
        }
    }

    [Token(Token = "0x17003D13")]
    public bool Expired
    {
        [Token(Token = "0x601870C")]
        [Address(RVA = "0x1927590", Offset = "0x1925F90", VA = "0x181927590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601870C token=0x601870C RVA=0x1927590"); }
    }

    [Token(Token = "0x17003D14")]
    public bool LimitsReached
    {
        [Token(Token = "0x601870D")]
        [Address(RVA = "0x19276A0", Offset = "0x19260A0", VA = "0x1819276A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601870D token=0x601870D RVA=0x19276A0"); }
    }

    [Token(Token = "0x17003D15")]
    public bool CanBeBought
    {
        [Token(Token = "0x601870E")]
        [Address(RVA = "0x19276C0", Offset = "0x19260C0", VA = "0x1819276C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601870E token=0x601870E RVA=0x19276C0"); }
    }

    [Token(Token = "0x17003D16")]
    public int RenewPercent
    {
        [Token(Token = "0x601870F")]
        [Address(RVA = "0x1927710", Offset = "0x1926110", VA = "0x181927710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601870F token=0x601870F RVA=0x1927710"); }
    }

    [Token(Token = "0x17003D17")]
    public int CurrentItemCount
    {
        [Token(Token = "0x6018710")]
        [Address(RVA = "0x1927830", Offset = "0x1926230", VA = "0x181927830", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018710 token=0x6018710 RVA=0x1927830"); }
    }

    [Token(Token = "0x17003D18")]
    public ECurrencyType MoneyType
    {
        [Token(Token = "0x6018711")]
        [Address(RVA = "0x1927860", Offset = "0x1926260", VA = "0x181927860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018711 token=0x6018711 RVA=0x1927860"); }
    }

    [Token(Token = "0x17003D19")]
    public bool AvailableTimePassed
    {
        [Token(Token = "0x6018712")]
        [Address(RVA = "0xDA8300", Offset = "0xDA6D00", VA = "0x180DA8300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018712 nativeRVA=0xDA8300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AvailableTimePassed__BackingField;
        }
        [Token(Token = "0x6018713")]
        [Address(RVA = "0xDA8310", Offset = "0xDA6D10", VA = "0x180DA8310")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018713 nativeRVA=0xDA8310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AvailableTimePassed__BackingField = value;
        }
    }

    [Token(Token = "0x140004F9")]
    public event Action<Offer, bool> OnSelectToPurchase
    {
        [Token(Token = "0x60186F7")]
        [Address(RVA = "0x1927220", Offset = "0x1925C20", VA = "0x181927220")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186F7 token=0x60186F7 RVA=0x1927220"); }
        [Token(Token = "0x60186F8")]
        [Address(RVA = "0x1927330", Offset = "0x1925D30", VA = "0x181927330")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186F8 token=0x60186F8 RVA=0x1927330"); }
    }

    [Token(Token = "0x60186F6")]
    [Address(RVA = "0x1926F70", Offset = "0x1925970", VA = "0x181926F70")]
    public static Offer CreateUnavailableOffer(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060186F6 token=0x60186F6 RVA=0x1926F70");
    }

    [Token(Token = "0x6018714")]
    [Address(RVA = "0x1927970", Offset = "0x1926370", VA = "0x181927970")]
    public void SelectToPurchase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018714 token=0x6018714 RVA=0x1927970");
    }

    [Token(Token = "0x6018715")]
    [Address(RVA = "0x1927990", Offset = "0x1926390", VA = "0x181927990")]
    public void DeselectFromPurchase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018715 token=0x6018715 RVA=0x1927990");
    }

    [Token(Token = "0x6018716")]
    [Address(RVA = "0x19279B0", Offset = "0x19263B0", VA = "0x1819279B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018716 token=0x6018716 RVA=0x19279B0");
    }

    [Token(Token = "0x6018717")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Offer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018717 token=0x6018717 RVA=0x6C2000");
    }
}
