// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D76")]
public sealed class FoodDrinkComponent : ItemComponent, IRelativeComponent, IItemComponent
{
    [Token(Token = "0x400F4E8")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public float HpPercent;

    [Token(Token = "0x400F4E9")]
    [FieldOffset(Offset = "0x20")]
    private readonly IFoodDrinkComponentTemplate _template;

    [Token(Token = "0x17002B61")]
    public float MaxResource
    {
        [Token(Token = "0x6011922")]
        [Address(RVA = "0x106B210", Offset = "0x1069C10", VA = "0x18106B210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011922 token=0x6011922 RVA=0x106B210"); }
    }

    [Token(Token = "0x17002B62")]
    public float RelativeValue
    {
        [Token(Token = "0x6011923")]
        [Address(RVA = "0x106B260", Offset = "0x1069C60", VA = "0x18106B260", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011923 token=0x6011923 RVA=0x106B260"); }
    }

    [Token(Token = "0x6011924")]
    [Address(RVA = "0x106B2D0", Offset = "0x1069CD0", VA = "0x18106B2D0")]
    public FoodDrinkComponent(Item item, IFoodDrinkComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011924 token=0x6011924 RVA=0x106B2D0");
    }
}
