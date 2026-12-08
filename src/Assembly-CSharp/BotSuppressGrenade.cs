// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000593")]
public class BotSuppressGrenade : BotSuppressData
{
    [Token(Token = "0x4001E9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<BotSuppressGrenade> m_OnSupressComplete;

    [Token(Token = "0x1400004C")]
    public event Action<BotSuppressGrenade> OnSupressComplete
    {
        [Token(Token = "0x6002982")]
        [Address(RVA = "0x1B21400", Offset = "0x1B1FE00", VA = "0x181B21400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002982 token=0x6002982 RVA=0x1B21400"); }
        [Token(Token = "0x6002983")]
        [Address(RVA = "0x1B21510", Offset = "0x1B1FF10", VA = "0x181B21510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002983 token=0x6002983 RVA=0x1B21510"); }
    }

    [Token(Token = "0x6002984")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotSuppressGrenade([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002984 token=0x6002984 RVA=0x700780");
    }

    [Token(Token = "0x6002985")]
    [Address(RVA = "0x1B21620", Offset = "0x1B20020", VA = "0x181B21620")]
    public bool Init(
        EnemyInfo enemyToSuppress,
        ThrowWeapType? grenadeType,
        CustomNavigationPoint posToDo,
        [Optional] [MetadataOffset(Offset = "0x104A42")] AIGreandeAng throwAngle
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002985 token=0x6002985 RVA=0x1B21620");
    }

    [Token(Token = "0x6002986")]
    [Address(RVA = "0x1B216D0", Offset = "0x1B200D0", VA = "0x181B216D0")]
    public bool Init(
        EnemyInfo enemyToSuppress,
        CustomNavigationPoint fromCurPos,
        [Optional] [MetadataOffset(Offset = "0x104A43")] AIGreandeAng throwAngle
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002986 token=0x6002986 RVA=0x1B216D0");
    }

    [Token(Token = "0x6002987")]
    [Address(RVA = "0x1B21930", Offset = "0x1B20330", VA = "0x181B21930")]
    public bool Init(Vector3 targetPosition, [Optional] [MetadataOffset(Offset = "0x104A44")] AIGreandeAng throwAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002987 token=0x6002987 RVA=0x1B21930");
    }

    [Token(Token = "0x6002988")]
    [Address(RVA = "0x1B21B20", Offset = "0x1B20520", VA = "0x181B21B20", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002988 token=0x6002988 RVA=0x1B21B20");
    }

    [Token(Token = "0x6002989")]
    [Address(RVA = "0x1B21BD0", Offset = "0x1B205D0", VA = "0x181B21BD0")]
    private void OnGrenadeThrowComplete(ThrowWeap throwWeap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002989 token=0x6002989 RVA=0x1B21BD0");
    }

    [Token(Token = "0x600298A")]
    [Address(RVA = "0x1B21D30", Offset = "0x1B20730", VA = "0x181B21D30", Slot = "6")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600298A token=0x600298A RVA=0x1B21D30");
    }
}
