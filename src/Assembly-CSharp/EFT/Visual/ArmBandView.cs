// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022CF")]
public sealed class ArmBandView : Dress
{
    [Serializable]
    [Token(Token = "0x20022D0")]
    private sealed class MeshCustomizationIdPair
    {
        [Token(Token = "0x400C806")]
        [FieldOffset(Offset = "0x10")]
        public string CustomizationId;

        [Token(Token = "0x400C807")]
        [FieldOffset(Offset = "0x18")]
        public Mesh[] Meshes;

        [Token(Token = "0x600DEF8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MeshCustomizationIdPair()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF8 token=0x600DEF8 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20022D1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C808")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C809")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MeshCustomizationIdPair, string> _003C_003E9__4_0;

        [Token(Token = "0x400C80A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<MeshCustomizationIdPair, Mesh[]> _003C_003E9__4_1;

        [Token(Token = "0x600DEF9")]
        [Address(RVA = "0xC5A630", Offset = "0xC59030", VA = "0x180C5A630")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF9 token=0x600DEF9 RVA=0xC5A630");
        }

        [Token(Token = "0x600DEFA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFA token=0x600DEFA RVA=0x6C2000");
        }

        [Token(Token = "0x600DEFB")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CInit_003Eb__4_0(MeshCustomizationIdPair p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFB token=0x600DEFB RVA=0x9381A0");
        }

        [Token(Token = "0x600DEFC")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal Mesh[] _003CInit_003Eb__4_1(MeshCustomizationIdPair p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFC token=0x600DEFC RVA=0xAD7900");
        }
    }

    [Token(Token = "0x20022D2")]
    [CompilerGenerated]
    private sealed class _003CGetRenderers_003Ed__8 : IEnumerable<Renderer>, IEnumerable, IEnumerator<Renderer>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400C80B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400C80C")]
        [FieldOffset(Offset = "0x18")]
        private Renderer _003C_003E2__current;

        [Token(Token = "0x400C80D")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400C80E")]
        [FieldOffset(Offset = "0x28")]
        public ArmBandView _003C_003E4__this;

        [Token(Token = "0x400C80F")]
        [FieldOffset(Offset = "0x30")]
        private Skin[] _003C_003E7__wrap1;

        [Token(Token = "0x400C810")]
        [FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17001FD8")]
        private Renderer System_002ECollections_002EGeneric_002EIEnumerator_003CUnityEngine_002ERenderer_003E_002ECurrent
        {
            [Token(Token = "0x600DF00")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF00 token=0x600DF00 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001FD9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600DF02")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF02 token=0x600DF02 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600DEFD")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetRenderers_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFD token=0x600DEFD RVA=0x76B320");
        }

        [Token(Token = "0x600DEFE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFE token=0x600DEFE RVA=0x6C2000");
        }

        [Token(Token = "0x600DEFF")]
        [Address(RVA = "0xC5A6D0", Offset = "0xC590D0", VA = "0x180C5A6D0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEFF token=0x600DEFF RVA=0xC5A6D0");
        }

        [Token(Token = "0x600DF01")]
        [Address(RVA = "0xC5A890", Offset = "0xC59290", VA = "0x180C5A890", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF01 token=0x600DF01 RVA=0xC5A890");
        }

        [Token(Token = "0x600DF03")]
        [Address(RVA = "0xC5A8D0", Offset = "0xC592D0", VA = "0x180C5A8D0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Renderer> System_002ECollections_002EGeneric_002EIEnumerable_003CUnityEngine_002ERenderer_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF03 token=0x600DF03 RVA=0xC5A8D0");
        }

        [Token(Token = "0x600DF04")]
        [Address(RVA = "0xC5A8D0", Offset = "0xC592D0", VA = "0x180C5A8D0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF04 token=0x600DF04 RVA=0xC5A8D0");
        }
    }

    [Token(Token = "0x400C803")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private MeshCustomizationIdPair[] _customizationIdPair;

    [Token(Token = "0x400C804")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<string, Mesh[]> _dict;

    [Token(Token = "0x400C805")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Skin[] _main;

    [Token(Token = "0x600DEF2")]
    [Address(RVA = "0xC59BE0", Offset = "0xC585E0", VA = "0x180C59BE0", Slot = "6")]
    public override void Init(PlayerBody playerBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF2 token=0x600DEF2 RVA=0xC59BE0");
    }

    [Token(Token = "0x600DEF3")]
    [Address(RVA = "0xC59FA0", Offset = "0xC589A0", VA = "0x180C59FA0")]
    public void SetBodyHandler(string bodyCustomizationId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF3 token=0x600DEF3 RVA=0xC59FA0");
    }

    [Token(Token = "0x600DEF4")]
    [Address(RVA = "0xC5A250", Offset = "0xC58C50", VA = "0x180C5A250", Slot = "9")]
    protected override void OnSkin(Transform playerTransform, Transform meshTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF4 token=0x600DEF4 RVA=0xC5A250");
    }

    [Token(Token = "0x600DEF5")]
    [Address(RVA = "0xC5A3C0", Offset = "0xC58DC0", VA = "0x180C5A3C0", Slot = "10")]
    public override void Unskin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF5 token=0x600DEF5 RVA=0xC5A3C0");
    }

    [Token(Token = "0x600DEF6")]
    [Address(RVA = "0xC5A4B0", Offset = "0xC58EB0", VA = "0x180C5A4B0", Slot = "11")]
    [IteratorStateMachine(typeof(_003CGetRenderers_003Ed__8))]
    protected override IEnumerable<Renderer> GetRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF6 token=0x600DEF6 RVA=0xC5A4B0");
    }

    [Token(Token = "0x600DEF7")]
    [Address(RVA = "0xC5A560", Offset = "0xC58F60", VA = "0x180C5A560")]
    public ArmBandView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF7 token=0x600DEF7 RVA=0xC5A560");
    }
}
