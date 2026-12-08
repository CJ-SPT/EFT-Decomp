// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F2A")]
public sealed class ResourceComponent : ItemComponent, IResourceComponent, IItemComponent, IRelativeComponent
{
    [Serializable]
    [Token(Token = "0x2002F2B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F933")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F934")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__9_2;

        [Token(Token = "0x6012133")]
        [Address(RVA = "0x10EE220", Offset = "0x10ECC20", VA = "0x1810EE220")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012133 token=0x6012133 RVA=0x10EE220");
        }

        [Token(Token = "0x6012134")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012134 token=0x6012134 RVA=0x6C2000");
        }

        [Token(Token = "0x6012135")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__9_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012135 token=0x6012135 RVA=0x90B070");
        }
    }

    [Token(Token = "0x400F931")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Value__BackingField;

    [Token(Token = "0x400F932")]
    [FieldOffset(Offset = "0x20")]
    private readonly IResourceItemTemplate _template;

    [Token(Token = "0x17002DD5")]
    [Diffable]
    public float Value
    {
        [Token(Token = "0x601212C")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601212C nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
        [Token(Token = "0x601212D")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "8")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601212D nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Value__BackingField = value;
        }
    }

    [Token(Token = "0x17002DD6")]
    public float MaxResource
    {
        [Token(Token = "0x601212E")]
        [Address(RVA = "0x10EDBD0", Offset = "0x10EC5D0", VA = "0x1810EDBD0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601212E token=0x601212E RVA=0x10EDBD0"); }
    }

    [Token(Token = "0x17002DD7")]
    public float RelativeValue
    {
        [Token(Token = "0x601212F")]
        [Address(RVA = "0x10EDC20", Offset = "0x10EC620", VA = "0x1810EDC20", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601212F token=0x601212F RVA=0x10EDC20"); }
    }

    [Token(Token = "0x6012130")]
    [Address(RVA = "0x10EDC90", Offset = "0x10EC690", VA = "0x1810EDC90")]
    public ResourceComponent(Item item, IResourceItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012130 token=0x6012130 RVA=0x10EDC90");
    }

    [Token(Token = "0x6012131")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
    [CompilerGenerated]
    private float _003C_002Ector_003Eb__9_0()
    {
        // Reimplemented token=0x06012131 nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Value__BackingField;
    }

    [Token(Token = "0x6012132")]
    [Address(RVA = "0x10EE180", Offset = "0x10ECB80", VA = "0x1810EE180")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__9_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012132 token=0x6012132 RVA=0x10EE180");
    }
}
