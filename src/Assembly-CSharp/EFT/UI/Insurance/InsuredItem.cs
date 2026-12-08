// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.Insurance;

[Token(Token = "0x200409F")]
public sealed class InsuredItem : IUpdatable<InsuredItem>
{
    [Token(Token = "0x401505B")]
    [FieldOffset(Offset = "0x10")]
    public readonly string Id;

    [Token(Token = "0x401505C")]
    [FieldOffset(Offset = "0x18")]
    public string TemplateId;

    [Token(Token = "0x401505D")]
    [FieldOffset(Offset = "0x20")]
    public string Name;

    [Token(Token = "0x401505E")]
    [FieldOffset(Offset = "0x28")]
    public string ShortName;

    [Token(Token = "0x401505F")]
    [FieldOffset(Offset = "0x30")]
    public Item Item;

    [Token(Token = "0x4015060")]
    [FieldOffset(Offset = "0x38")]
    public readonly UpdatableBindableList<InsuredItem> ChildrenToInsure;

    [Token(Token = "0x4015061")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private InsuredItem Parent__BackingField;

    [Token(Token = "0x4015062")]
    [FieldOffset(Offset = "0x48")]
    public string InsurerId;

    [Token(Token = "0x4015063")]
    [FieldOffset(Offset = "0x50")]
    public Type Type;

    [Token(Token = "0x17003D8E")]
    public InsuredItem Parent
    {
        [Token(Token = "0x6018A79")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018A79 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Parent__BackingField;
        }
        [Token(Token = "0x6018A7A")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7A token=0x6018A7A RVA=0x7397B0"); }
    }

    [Token(Token = "0x6018A7B")]
    [Address(RVA = "0x197B2F0", Offset = "0x1979CF0", VA = "0x18197B2F0")]
    private InsuredItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7B token=0x6018A7B RVA=0x197B2F0");
    }

    [Token(Token = "0x6018A7C")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void SetParent(InsuredItem parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7C token=0x6018A7C RVA=0x7397B0");
    }

    [Token(Token = "0x6018A7D")]
    [Address(RVA = "0x197B6D0", Offset = "0x197A0D0", VA = "0x18197B6D0")]
    public static InsuredItem FindOrCreate(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7D token=0x6018A7D RVA=0x197B6D0");
    }

    [Token(Token = "0x6018A7E")]
    [Address(RVA = "0x197B850", Offset = "0x197A250", VA = "0x18197B850", Slot = "4")]
    public bool Compare(InsuredItem other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7E token=0x6018A7E RVA=0x197B850");
    }

    [Token(Token = "0x6018A7F")]
    [Address(RVA = "0x197B8B0", Offset = "0x197A2B0", VA = "0x18197B8B0", Slot = "5")]
    public void UpdateFromAnotherItem(InsuredItem other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018A7F token=0x6018A7F RVA=0x197B8B0");
    }
}
