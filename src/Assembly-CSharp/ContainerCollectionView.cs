// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20008F7")]
public class ContainerCollectionView : IDisposable
{
    [Token(Token = "0x20008F8")]
    public class SlotView
    {
        [Token(Token = "0x400348A")]
        [FieldOffset(Offset = "0x10")]
        public Transform Bone;

        [Token(Token = "0x400348B")]
        [FieldOffset(Offset = "0x18")]
        public Item Item;

        [Token(Token = "0x400348C")]
        [FieldOffset(Offset = "0x20")]
        public Transform ItemView;

        [Token(Token = "0x60040B1")]
        [Address(RVA = "0x1D3FAA0", Offset = "0x1D3E4A0", VA = "0x181D3FAA0")]
        public void InsertItem(Item item, GameObject itemView)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B1 token=0x60040B1 RVA=0x1D3FAA0");
        }

        [Token(Token = "0x60040B2")]
        [Address(RVA = "0x1D401F0", Offset = "0x1D3EBF0", VA = "0x181D401F0")]
        public void RemoveItem()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B2 token=0x60040B2 RVA=0x1D401F0");
        }

        [Token(Token = "0x60040B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SlotView()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B3 token=0x60040B3 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20008F9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400348D")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400348E")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IContainer, string> _003C_003E9__10_0;

        [Token(Token = "0x400348F")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IContainer, string> _003C_003E9__12_0;

        [Token(Token = "0x60040B4")]
        [Address(RVA = "0x1D404B0", Offset = "0x1D3EEB0", VA = "0x181D404B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B4 token=0x60040B4 RVA=0x1D404B0");
        }

        [Token(Token = "0x60040B5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B5 token=0x60040B5 RVA=0x6C2000");
        }

        [Token(Token = "0x60040B6")]
        [Address(RVA = "0x1D40550", Offset = "0x1D3EF50", VA = "0x181D40550")]
        internal string _003CGetViewForSlot_003Eb__10_0(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B6 token=0x60040B6 RVA=0x1D40550");
        }

        [Token(Token = "0x60040B7")]
        [Address(RVA = "0x1D40610", Offset = "0x1D3F010", VA = "0x181D40610")]
        internal string _003CLogEverything_003Eb__12_0(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B7 token=0x60040B7 RVA=0x1D40610");
        }
    }

    [Serializable]
    [Token(Token = "0x20008FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__11<TContainer>
        where TContainer : IContainer
    {
        [Token(Token = "0x4003490")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__11<TContainer> _003C_003E9;

        [Token(Token = "0x4003491")]
        [FieldOffset(Offset = "0x0")]
        public static Func<KeyValuePair<IContainer, SlotView>, SlotView> _003C_003E9__11_1;

        [Token(Token = "0x60040B8")]
        static _003C_003Ec__11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B8 token=0x60040B8 RVA=unavailable");
        }

        [Token(Token = "0x60040B9")]
        public _003C_003Ec__11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B9 token=0x60040B9 RVA=unavailable");
        }

        [Token(Token = "0x60040BA")]
        internal SlotView _003CGetBonesWhereSlot_003Eb__11_1(KeyValuePair<IContainer, SlotView> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BA token=0x60040BA RVA=unavailable");
        }
    }

    [Token(Token = "0x20008FB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0<TContainer>
        where TContainer : IContainer
    {
        [Token(Token = "0x4003492")]
        [FieldOffset(Offset = "0x0")]
        public Func<TContainer, bool> whereFunc;

        [Token(Token = "0x60040BB")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BB token=0x60040BB RVA=unavailable");
        }

        [Token(Token = "0x60040BC")]
        internal bool _003CGetBonesWhereSlot_003Eb__0(KeyValuePair<IContainer, SlotView> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BC token=0x60040BC RVA=unavailable");
        }
    }

    [Token(Token = "0x4003487")]
    [FieldOffset(Offset = "0x10")]
    public readonly Dictionary<IContainer, SlotView> ContainerBones;

    [Token(Token = "0x4003488")]
    [FieldOffset(Offset = "0x18")]
    private AssetPoolObject _poolObject;

    [Token(Token = "0x4003489")]
    [FieldOffset(Offset = "0x20")]
    public GameObject GameObject;

    [Token(Token = "0x60040A7")]
    [Address(RVA = "0x1D3E510", Offset = "0x1D3CF10", VA = "0x181D3E510")]
    public ContainerCollectionView(AssetPoolObject poolObject, GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A7 token=0x60040A7 RVA=0x1D3E510");
    }

    [Token(Token = "0x60040A8")]
    [Address(RVA = "0x1D3E700", Offset = "0x1D3D100", VA = "0x181D3E700")]
    public void AddBone(IContainer container, Transform bone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A8 token=0x60040A8 RVA=0x1D3E700");
    }

    [Token(Token = "0x60040A9")]
    [Address(RVA = "0x1D3E810", Offset = "0x1D3D210", VA = "0x181D3E810")]
    public void AddChildBones(Transform childRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040A9 token=0x60040A9 RVA=0x1D3E810");
    }

    [Token(Token = "0x60040AA")]
    [Address(RVA = "0x1D3EB30", Offset = "0x1D3D530", VA = "0x181D3EB30")]
    public void RemoveBone(IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AA token=0x60040AA RVA=0x1D3EB30");
    }

    [Token(Token = "0x60040AB")]
    [Address(RVA = "0x1D3EB90", Offset = "0x1D3D590", VA = "0x181D3EB90")]
    public void RemoveBones(IEnumerable<IContainer> containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AB token=0x60040AB RVA=0x1D3EB90");
    }

    [Token(Token = "0x60040AC")]
    [Address(RVA = "0x1D3EDA0", Offset = "0x1D3D7A0", VA = "0x181D3EDA0")]
    public Transform GetBoneForSlot(IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AC token=0x60040AC RVA=0x1D3EDA0");
    }

    [Token(Token = "0x60040AD")]
    [Address(RVA = "0x1D3EDC0", Offset = "0x1D3D7C0", VA = "0x181D3EDC0")]
    [CanBeNull]
    public SlotView GetViewForSlot(IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AD token=0x60040AD RVA=0x1D3EDC0");
    }

    [Token(Token = "0x60040AE")]
    public IEnumerable<SlotView> GetBonesWhereSlot<TContainer>(Func<TContainer, bool> whereFunc)
        where TContainer : IContainer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AE token=0x60040AE RVA=unavailable");
    }

    [Token(Token = "0x60040AF")]
    [Address(RVA = "0x1D3F250", Offset = "0x1D3DC50", VA = "0x181D3F250")]
    public void LogEverything()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040AF token=0x60040AF RVA=0x1D3F250");
    }

    [Token(Token = "0x60040B0")]
    [Address(RVA = "0x1D3F560", Offset = "0x1D3DF60", VA = "0x181D3F560", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040B0 token=0x60040B0 RVA=0x1D3F560");
    }
}
