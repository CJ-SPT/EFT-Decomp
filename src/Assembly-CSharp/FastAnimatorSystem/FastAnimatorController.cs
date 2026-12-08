// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E1")]
public class FastAnimatorController : AbstractStateMachine
{
    [Serializable]
    [Token(Token = "0x20013E2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__21<T>
    {
        [Token(Token = "0x400790E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__21<T> _003C_003E9;

        [Token(Token = "0x400790F")]
        [FieldOffset(Offset = "0x0")]
        public static Func<AbstractState, IEnumerable<FastStateBehavior>> _003C_003E9__21_0;

        [Token(Token = "0x60080E7")]
        static _003C_003Ec__21()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E7 token=0x60080E7 RVA=unavailable");
        }

        [Token(Token = "0x60080E8")]
        public _003C_003Ec__21()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E8 token=0x60080E8 RVA=unavailable");
        }

        [Token(Token = "0x60080E9")]
        internal IEnumerable<FastStateBehavior> _003CGetBehaviors_003Eb__21_0(AbstractState s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E9 token=0x60080E9 RVA=unavailable");
        }
    }

    [Token(Token = "0x400790A")]
    [FieldOffset(Offset = "0x30")]
    private readonly string _unityAnimatorControllerObjectHash;

    [Token(Token = "0x400790B")]
    [FieldOffset(Offset = "0x38")]
    internal List<AnimatorParameter> _parameters;

    [Token(Token = "0x400790C")]
    [FieldOffset(Offset = "0x40")]
    internal List<LayerStateMachine> _layerStateMachines;

    [Token(Token = "0x400790D")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private List<AbstractState> AllStates__BackingField;

    [Token(Token = "0x170012EE")]
    public List<AbstractState> AllStates
    {
        [Token(Token = "0x60080D5")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060080D5 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllStates__BackingField;
        }
        [Token(Token = "0x60080D6")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D6 token=0x60080D6 RVA=0x718790"); }
    }

    [Token(Token = "0x170012EF")]
    public int LayersCount
    {
        [Token(Token = "0x60080D7")]
        [Address(RVA = "0x232F610", Offset = "0x232E010", VA = "0x18232F610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D7 token=0x60080D7 RVA=0x232F610"); }
    }

    [Token(Token = "0x170012F0")]
    public int ParametersCount
    {
        [Token(Token = "0x60080D8")]
        [Address(RVA = "0x232F660", Offset = "0x232E060", VA = "0x18232F660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080D8 token=0x60080D8 RVA=0x232F660"); }
    }

    [Token(Token = "0x170012F1")]
    public string UnityAnimatorControllerObjectHash
    {
        [Token(Token = "0x60080D9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060080D9 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._unityAnimatorControllerObjectHash;
        }
    }

    [Token(Token = "0x60080DA")]
    [Address(RVA = "0x232F6B0", Offset = "0x232E0B0", VA = "0x18232F6B0")]
    public FastAnimatorController(string name, int hash, string unityAnimatorControllerObjectHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DA token=0x60080DA RVA=0x232F6B0");
    }

    [Token(Token = "0x60080DB")]
    [Address(RVA = "0x232F890", Offset = "0x232E290", VA = "0x18232F890")]
    public void RefreshAllStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DB token=0x60080DB RVA=0x232F890");
    }

    [Token(Token = "0x60080DC")]
    [Address(RVA = "0x232FBE0", Offset = "0x232E5E0", VA = "0x18232FBE0")]
    public LayerStateMachine GetLayerStateMachine(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DC token=0x60080DC RVA=0x232FBE0");
    }

    [Token(Token = "0x60080DD")]
    [Address(RVA = "0x232FC60", Offset = "0x232E660", VA = "0x18232FC60")]
    public AnimatorParameter GetParameter(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DD token=0x60080DD RVA=0x232FC60");
    }

    [Token(Token = "0x60080DE")]
    [Address(RVA = "0x232FCE0", Offset = "0x232E6E0", VA = "0x18232FCE0")]
    public AnimatorParameter FindParameter(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DE token=0x60080DE RVA=0x232FCE0");
    }

    [Token(Token = "0x60080DF")]
    [Address(RVA = "0x232FE60", Offset = "0x232E860", VA = "0x18232FE60")]
    public AnimatorParameter FindParameter(int nameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080DF token=0x60080DF RVA=0x232FE60");
    }

    [Token(Token = "0x60080E0")]
    [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
    public IEnumerable<LayerStateMachine> GetLayerStateMachinesEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E0 token=0x60080E0 RVA=0x7397A0");
    }

    [Token(Token = "0x60080E1")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    public IEnumerable<AnimatorParameter> GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E1 token=0x60080E1 RVA=0x72C150");
    }

    [Token(Token = "0x60080E2")]
    public T[] GetBehaviors<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E2 token=0x60080E2 RVA=unavailable");
    }

    [Token(Token = "0x60080E3")]
    [Address(RVA = "0x232FF20", Offset = "0x232E920", VA = "0x18232FF20", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E3 token=0x60080E3 RVA=0x232FF20");
    }

    [Token(Token = "0x60080E4")]
    [Address(RVA = "0x23302D0", Offset = "0x232ECD0", VA = "0x1823302D0", Slot = "6")]
    public override void ResetCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E4 token=0x60080E4 RVA=0x23302D0");
    }

    [Token(Token = "0x60080E5")]
    [Address(RVA = "0x23303B0", Offset = "0x232EDB0", VA = "0x1823303B0")]
    private void RefreshAllStatesRec(AbstractInnerStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E5 token=0x60080E5 RVA=0x23303B0");
    }

    [Token(Token = "0x60080E6")]
    [Address(RVA = "0x2330560", Offset = "0x232EF60", VA = "0x182330560")]
    private int GetAllStateCountRec(AbstractInnerStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080E6 token=0x60080E6 RVA=0x2330560");
    }
}
