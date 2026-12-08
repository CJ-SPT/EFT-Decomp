// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002667")]
public abstract class Requirement
{
    [Token(Token = "0x400D740")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EAreaType SourceAreaType__BackingField;

    [Token(Token = "0x400D741")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int SourceAreaLevel__BackingField;

    [Token(Token = "0x400D742")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool Fulfilled__BackingField;

    [Token(Token = "0x400D743")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private InventoryError Error__BackingField;

    [NonSerialized]
    [Token(Token = "0x400D744")]
    [FieldOffset(Offset = "0x28")]
    [JsonIgnore]
    public readonly BindableEvent OnFulfillmentChange;

    [Token(Token = "0x400D745")]
    [FieldOffset(Offset = "0x30")]
    private int _userValue;

    [Token(Token = "0x170022DF")]
    [JsonProperty("type")]
    public abstract ERequirementType Type
    {
        [Token(Token = "0x600F0A2")]
        get;
    }

    [Token(Token = "0x170022E0")]
    [JsonIgnore]
    public EAreaType SourceAreaType
    {
        [Token(Token = "0x600F0A3")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0A3 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceAreaType__BackingField;
        }
        [Token(Token = "0x600F0A4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0A4 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SourceAreaType__BackingField = value;
        }
    }

    [Token(Token = "0x170022E1")]
    [JsonIgnore]
    public int SourceAreaLevel
    {
        [Token(Token = "0x600F0A5")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0A5 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceAreaLevel__BackingField;
        }
        [Token(Token = "0x600F0A6")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0A6 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SourceAreaLevel__BackingField = value;
        }
    }

    [Token(Token = "0x170022E2")]
    [JsonIgnore]
    public virtual bool Fulfilled
    {
        [Token(Token = "0x600F0A7")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0A7 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Fulfilled__BackingField;
        }
        [Token(Token = "0x600F0A8")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600F0A8 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Fulfilled__BackingField = value;
        }
    }

    [Token(Token = "0x170022E3")]
    [JsonIgnore]
    public InventoryError Error
    {
        [Token(Token = "0x600F0A9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F0A9 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Error__BackingField;
        }
        [Token(Token = "0x600F0AA")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0AA token=0x600F0AA RVA=0x710A20"); }
    }

    [Token(Token = "0x600F0AB")]
    [Address(RVA = "0xCE50F0", Offset = "0xCE3AF0", VA = "0x180CE50F0")]
    public void Init(EAreaType sourceAreaType, int sourceAreaLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0AB token=0x600F0AB RVA=0xCE50F0");
    }

    [Token(Token = "0x600F0AC")]
    [Address(RVA = "0xDBE040", Offset = "0xDBCA40", VA = "0x180DBE040")]
    protected void TestRequirement(int userValue, int targetValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0AC token=0x600F0AC RVA=0xDBE040");
    }

    [Token(Token = "0x600F0AD")]
    [Address(RVA = "0xDBE0F0", Offset = "0xDBCAF0", VA = "0x180DBE0F0")]
    protected void SetFulfillment(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0AD token=0x600F0AD RVA=0xDBE0F0");
    }

    [Token(Token = "0x600F0AE")]
    [Address(RVA = "0xDBE150", Offset = "0xDBCB50", VA = "0x180DBE150")]
    protected Requirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0AE token=0x600F0AE RVA=0xDBE150");
    }
}
