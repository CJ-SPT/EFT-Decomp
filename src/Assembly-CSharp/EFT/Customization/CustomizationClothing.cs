// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Customization;

[Token(Token = "0x2003470")]
public class CustomizationClothing : BaseCustomizationItem
{
    [Token(Token = "0x2003471")]
    [CompilerGenerated]
    private sealed class _003Cget_AllResources_003Ed__9
        : IEnumerable<ResourceKey>,
            IEnumerable,
            IEnumerator<ResourceKey>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010C3D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010C3E")]
        [FieldOffset(Offset = "0x18")]
        private ResourceKey _003C_003E2__current;

        [Token(Token = "0x4010C3F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010C40")]
        [FieldOffset(Offset = "0x28")]
        public CustomizationClothing _003C_003E4__this;

        [Token(Token = "0x1700340D")]
        private ResourceKey System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EResourceKey_003E_002ECurrent
        {
            [Token(Token = "0x6013DE0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE0 token=0x6013DE0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700340E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6013DE2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE2 token=0x6013DE2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013DDD")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_AllResources_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDD token=0x6013DDD RVA=0x76B320");
        }

        [Token(Token = "0x6013DDE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDE token=0x6013DDE RVA=0x6C2000");
        }

        [Token(Token = "0x6013DDF")]
        [Address(RVA = "0x12B6490", Offset = "0x12B4E90", VA = "0x1812B6490", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDF token=0x6013DDF RVA=0x12B6490");
        }

        [Token(Token = "0x6013DE1")]
        [Address(RVA = "0x12B6550", Offset = "0x12B4F50", VA = "0x1812B6550", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE1 token=0x6013DE1 RVA=0x12B6550");
        }

        [Token(Token = "0x6013DE3")]
        [Address(RVA = "0x12B6590", Offset = "0x12B4F90", VA = "0x1812B6590", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<ResourceKey> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EResourceKey_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE3 token=0x6013DE3 RVA=0x12B6590");
        }

        [Token(Token = "0x6013DE4")]
        [Address(RVA = "0x12B6590", Offset = "0x12B4F90", VA = "0x1812B6590", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DE4 token=0x6013DE4 RVA=0x12B6590");
        }
    }

    [Token(Token = "0x4010C37")]
    [FieldOffset(Offset = "0x58")]
    public EBodyModelPart BodyPart;

    [Token(Token = "0x4010C38")]
    [FieldOffset(Offset = "0x60")]
    public ResourceKey Prefab;

    [Token(Token = "0x4010C39")]
    [FieldOffset(Offset = "0x68")]
    public ResourceKey WatchPrefab;

    [Token(Token = "0x4010C3A")]
    [FieldOffset(Offset = "0x70")]
    public Vector3 WatchPosition;

    [Token(Token = "0x4010C3B")]
    [FieldOffset(Offset = "0x7C")]
    public Vector3 WatchRotation;

    [Token(Token = "0x4010C3C")]
    [FieldOffset(Offset = "0x88")]
    public bool IntegratedArmorVest;

    [Token(Token = "0x1700340B")]
    public override ECustomizationItemCategory Category
    {
        [Token(Token = "0x6013DD9")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DD9 token=0x6013DD9 RVA=0x90B070"); }
    }

    [Token(Token = "0x1700340C")]
    public IEnumerable<ResourceKey> AllResources
    {
        [Token(Token = "0x6013DDA")]
        [Address(RVA = "0x12B5ED0", Offset = "0x12B48D0", VA = "0x1812B5ED0")]
        [IteratorStateMachine(typeof(_003Cget_AllResources_003Ed__9))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDA token=0x6013DDA RVA=0x12B5ED0"); }
    }

    [Token(Token = "0x6013DDB")]
    [Address(RVA = "0x12B5F80", Offset = "0x12B4980", VA = "0x1812B5F80", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDB token=0x6013DDB RVA=0x12B5F80");
    }

    [Token(Token = "0x6013DDC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CustomizationClothing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DDC token=0x6013DDC RVA=0x6C2000");
    }
}
