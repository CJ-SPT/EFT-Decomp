// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x200242A")]
public sealed class BattlePassReward : ISeasonalReward
{
    [Token(Token = "0x200242B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x400CD1C")]
        [FieldOffset(Offset = "0x10")]
        public MongoID templateId;

        [Token(Token = "0x600E460")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E460 token=0x600E460 RVA=0x6C2000");
        }

        [Token(Token = "0x600E461")]
        [Address(RVA = "0xCAA650", Offset = "0xCA9050", VA = "0x180CAA650")]
        internal bool _003Cget_Cost_003Eb__0(BattlePassDocumentScheme doc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E461 token=0x600E461 RVA=0xCAA650");
        }
    }

    [Token(Token = "0x400CD12")]
    [FieldOffset(Offset = "0x10")]
    private readonly BindableEvent _onClaimed;

    [Token(Token = "0x400CD13")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly MongoID Id__BackingField;

    [Token(Token = "0x400CD14")]
    [FieldOffset(Offset = "0x30")]
    public readonly BattlePassPage Page;

    [Token(Token = "0x400CD15")]
    [FieldOffset(Offset = "0x38")]
    private readonly BattlePassRewardData _template;

    [Token(Token = "0x400CD16")]
    [FieldOffset(Offset = "0x40")]
    private Dictionary<BattlePassDocumentScheme, Item> _cost;

    [Token(Token = "0x400CD17")]
    [FieldOffset(Offset = "0x48")]
    public readonly int Index;

    [Token(Token = "0x400CD18")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private bool Claimed__BackingField;

    [Token(Token = "0x400CD19")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly ImageData Icon__BackingField;

    [Token(Token = "0x400CD1A")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly ImageData Image__BackingField;

    [Token(Token = "0x400CD1B")]
    [FieldOffset(Offset = "0x60")]
    private EPlayerSide? _sides;

    [Token(Token = "0x170020E9")]
    public IBindableEvent OnClaimed
    {
        [Token(Token = "0x600E451")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E451 token=0x600E451 RVA=0x747140"); }
    }

    [Token(Token = "0x170020EA")]
    public MongoID Id
    {
        [Token(Token = "0x600E452")]
        [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E452 token=0x600E452 RVA=0x760320"); }
    }

    [Token(Token = "0x170020EB")]
    public bool Claimed
    {
        [Token(Token = "0x600E453")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E453 nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Claimed__BackingField;
        }
        [Token(Token = "0x600E454")]
        [Address(RVA = "0xCA9AB0", Offset = "0xCA84B0", VA = "0x180CA9AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E454 nativeRVA=0xCA9AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Claimed__BackingField = value;
        }
    }

    [Token(Token = "0x170020EC")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x600E455")]
        [Address(RVA = "0xCA9AC0", Offset = "0xCA84C0", VA = "0x180CA9AC0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E455 token=0x600E455 RVA=0xCA9AC0"); }
    }

    [Token(Token = "0x170020ED")]
    public string DescriptionLocalizationKey
    {
        [Token(Token = "0x600E456")]
        [Address(RVA = "0xCA9B80", Offset = "0xCA8580", VA = "0x180CA9B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E456 token=0x600E456 RVA=0xCA9B80"); }
    }

    [Token(Token = "0x170020EE")]
    public BattlePass BattlePass
    {
        [Token(Token = "0x600E457")]
        [Address(RVA = "0xCA9C40", Offset = "0xCA8640", VA = "0x180CA9C40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E457 token=0x600E457 RVA=0xCA9C40"); }
    }

    [Token(Token = "0x170020EF")]
    public RewardLocation Location
    {
        [Token(Token = "0x600E458")]
        [Address(RVA = "0xCA9C60", Offset = "0xCA8660", VA = "0x180CA9C60", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E458 token=0x600E458 RVA=0xCA9C60"); }
    }

    [Token(Token = "0x170020F0")]
    public ImageData Icon
    {
        [Token(Token = "0x600E459")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E459 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
    }

    [Token(Token = "0x170020F1")]
    public ImageData Image
    {
        [Token(Token = "0x600E45A")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E45A nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Image__BackingField;
        }
    }

    [Token(Token = "0x170020F2")]
    public PrestigeReward PrestigeReward
    {
        [Token(Token = "0x600E45B")]
        [Address(RVA = "0xCA9C90", Offset = "0xCA8690", VA = "0x180CA9C90", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E45B token=0x600E45B RVA=0xCA9C90"); }
    }

    [Token(Token = "0x170020F3")]
    public EPlayerSide Sides
    {
        [Token(Token = "0x600E45C")]
        [Address(RVA = "0xCA9CB0", Offset = "0xCA86B0", VA = "0x180CA9CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E45C token=0x600E45C RVA=0xCA9CB0"); }
    }

    [Token(Token = "0x170020F4")]
    public IReadOnlyDictionary<BattlePassDocumentScheme, Item> Cost
    {
        [Token(Token = "0x600E45E")]
        [Address(RVA = "0xCAA0F0", Offset = "0xCA8AF0", VA = "0x180CAA0F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E45E token=0x600E45E RVA=0xCAA0F0"); }
    }

    [Token(Token = "0x600E45D")]
    [Address(RVA = "0xCA9D70", Offset = "0xCA8770", VA = "0x180CA9D70")]
    public BattlePassReward(bool claimed, BattlePassRewardData template, BattlePassPage page, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E45D token=0x600E45D RVA=0xCA9D70");
    }

    [Token(Token = "0x600E45F")]
    [Address(RVA = "0xCAA5F0", Offset = "0xCA8FF0", VA = "0x180CAA5F0")]
    public bool Claim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E45F token=0x600E45F RVA=0xCAA5F0");
    }
}
