// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20018FA")]
public static class ItemDeserializer
{
    [Token(Token = "0x20018FB")]
    private abstract class AbstractMemberMetaInfo
    {
        [Token(Token = "0x4009404")]
        [FieldOffset(Offset = "0x10")]
        public readonly string Name;

        [Token(Token = "0x4009405")]
        [FieldOffset(Offset = "0x18")]
        public readonly MemberInfo MemberInfo;

        [Token(Token = "0x4009406")]
        [FieldOffset(Offset = "0x20")]
        public readonly JsonPropertyAttribute JsonPropertyAttribute;

        [Token(Token = "0x4009407")]
        [FieldOffset(Offset = "0x28")]
        public readonly ComponentAttribute[] ComponentAtrributes;

        [Token(Token = "0x4009408")]
        [FieldOffset(Offset = "0x30")]
        public readonly DefaultValueAttribute DefaultValueAttribute;

        [Token(Token = "0x4009409")]
        [FieldOffset(Offset = "0x38")]
        public readonly DiffableAttribute DiffableAttribute;

        [Token(Token = "0x17001842")]
        public abstract Type MemberType
        {
            [Token(Token = "0x6009EE6")]
            get;
        }

        [Token(Token = "0x6009EE7")]
        [Address(RVA = "0x25990C0", Offset = "0x2597AC0", VA = "0x1825990C0")]
        protected AbstractMemberMetaInfo(MemberInfo memberInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE7 token=0x6009EE7 RVA=0x25990C0");
        }

        [Token(Token = "0x6009EE8")]
        public abstract object GetValue(object obj);

        [Token(Token = "0x6009EE9")]
        public abstract void SetValue(object obj, object value);
    }

    [Token(Token = "0x20018FC")]
    private abstract class MemberMetaInfo<TMemberInfo> : AbstractMemberMetaInfo
        where TMemberInfo : MemberInfo
    {
        [Token(Token = "0x400940A")]
        [FieldOffset(Offset = "0x0")]
        public new readonly TMemberInfo MemberInfo;

        [Token(Token = "0x6009EEA")]
        public MemberMetaInfo(TMemberInfo memberInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EEA token=0x6009EEA RVA=unavailable");
        }
    }

    [Token(Token = "0x20018FD")]
    private sealed class FieldMetaInfo : MemberMetaInfo<FieldInfo>
    {
        [Token(Token = "0x17001843")]
        public override Type MemberType
        {
            [Token(Token = "0x6009EEC")]
            [Address(RVA = "0x2599680", Offset = "0x2598080", VA = "0x182599680", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EEC token=0x6009EEC RVA=0x2599680"); }
        }

        [Token(Token = "0x6009EEB")]
        [Address(RVA = "0x2599630", Offset = "0x2598030", VA = "0x182599630")]
        public FieldMetaInfo(FieldInfo memberInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EEB token=0x6009EEB RVA=0x2599630");
        }

        [Token(Token = "0x6009EED")]
        [Address(RVA = "0x25996B0", Offset = "0x25980B0", VA = "0x1825996B0", Slot = "5")]
        public override object GetValue(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EED token=0x6009EED RVA=0x25996B0");
        }

        [Token(Token = "0x6009EEE")]
        [Address(RVA = "0x25996E0", Offset = "0x25980E0", VA = "0x1825996E0", Slot = "6")]
        public override void SetValue(object obj, object value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EEE token=0x6009EEE RVA=0x25996E0");
        }
    }

    [Token(Token = "0x20018FE")]
    private sealed class PropertyMetaInfo : MemberMetaInfo<PropertyInfo>
    {
        [Token(Token = "0x17001844")]
        public override Type MemberType
        {
            [Token(Token = "0x6009EF0")]
            [Address(RVA = "0x2599750", Offset = "0x2598150", VA = "0x182599750", Slot = "4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF0 token=0x6009EF0 RVA=0x2599750"); }
        }

        [Token(Token = "0x6009EEF")]
        [Address(RVA = "0x2599700", Offset = "0x2598100", VA = "0x182599700")]
        public PropertyMetaInfo(PropertyInfo memberInfo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EEF token=0x6009EEF RVA=0x2599700");
        }

        [Token(Token = "0x6009EF1")]
        [Address(RVA = "0x2599780", Offset = "0x2598180", VA = "0x182599780", Slot = "5")]
        public override object GetValue(object it)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF1 token=0x6009EF1 RVA=0x2599780");
        }

        [Token(Token = "0x6009EF2")]
        [Address(RVA = "0x25997B0", Offset = "0x25981B0", VA = "0x1825997B0", Slot = "6")]
        public override void SetValue(object obj, object value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF2 token=0x6009EF2 RVA=0x25997B0");
        }
    }

    [Token(Token = "0x20018FF")]
    private sealed class TypeMetaInfo
    {
        [Serializable]
        [Token(Token = "0x2001900")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4009411")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4009412")]
            [FieldOffset(Offset = "0x8")]
            public static Func<FieldInfo, FieldMetaInfo> _003C_003E9__6_0;

            [Token(Token = "0x4009413")]
            [FieldOffset(Offset = "0x10")]
            public static Func<PropertyInfo, PropertyMetaInfo> _003C_003E9__6_1;

            [Token(Token = "0x6009EF5")]
            [Address(RVA = "0x259A590", Offset = "0x2598F90", VA = "0x18259A590")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF5 token=0x6009EF5 RVA=0x259A590");
            }

            [Token(Token = "0x6009EF6")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF6 token=0x6009EF6 RVA=0x6C2000");
            }

            [Token(Token = "0x6009EF7")]
            [Address(RVA = "0x259A630", Offset = "0x2599030", VA = "0x18259A630")]
            internal FieldMetaInfo _003C_002Ector_003Eb__6_0(FieldInfo m)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF7 token=0x6009EF7 RVA=0x259A630");
            }

            [Token(Token = "0x6009EF8")]
            [Address(RVA = "0x259A6B0", Offset = "0x25990B0", VA = "0x18259A6B0")]
            internal PropertyMetaInfo _003C_002Ector_003Eb__6_1(PropertyInfo m)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF8 token=0x6009EF8 RVA=0x259A6B0");
            }
        }

        [Token(Token = "0x400940B")]
        [FieldOffset(Offset = "0x10")]
        private readonly Type _classType;

        [Token(Token = "0x400940C")]
        [FieldOffset(Offset = "0x18")]
        public readonly string Name;

        [Token(Token = "0x400940D")]
        [FieldOffset(Offset = "0x20")]
        public readonly FieldMetaInfo[] Fields;

        [Token(Token = "0x400940E")]
        [FieldOffset(Offset = "0x28")]
        public readonly PropertyMetaInfo[] Properties;

        [Token(Token = "0x400940F")]
        [FieldOffset(Offset = "0x30")]
        private readonly Dictionary<string, FieldMetaInfo> _fieldInfos;

        [Token(Token = "0x4009410")]
        [FieldOffset(Offset = "0x38")]
        private readonly Dictionary<string, PropertyMetaInfo> _propertyInfos;

        [Token(Token = "0x6009EF3")]
        [Address(RVA = "0x25997F0", Offset = "0x25981F0", VA = "0x1825997F0")]
        public TypeMetaInfo(Type classType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF3 token=0x6009EF3 RVA=0x25997F0");
        }

        [Token(Token = "0x6009EF4")]
        [Address(RVA = "0x259A210", Offset = "0x2598C10", VA = "0x18259A210")]
        public AbstractMemberMetaInfo GetMember(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF4 token=0x6009EF4 RVA=0x259A210");
        }
    }

    [Serializable]
    [Token(Token = "0x2001901")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009414")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x6009EF9")]
        [Address(RVA = "0x259A730", Offset = "0x2599130", VA = "0x18259A730")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EF9 token=0x6009EF9 RVA=0x259A730");
        }

        [Token(Token = "0x6009EFA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFA token=0x6009EFA RVA=0x6C2000");
        }

        [Token(Token = "0x6009EFB")]
        [Address(RVA = "0x259A7D0", Offset = "0x25991D0", VA = "0x18259A7D0")]
        internal bool _003C_002Ecctor_003Eb__7_0(Type t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFB token=0x6009EFB RVA=0x259A7D0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001902")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__10<TObject>
    {
        [Token(Token = "0x4009415")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__10<TObject> _003C_003E9;

        [Token(Token = "0x4009416")]
        [FieldOffset(Offset = "0x0")]
        public static Func<TObject, FieldMetaInfo, object> _003C_003E9__10_0;

        [Token(Token = "0x4009417")]
        [FieldOffset(Offset = "0x0")]
        public static Func<TObject, PropertyMetaInfo, object> _003C_003E9__10_1;

        [Token(Token = "0x6009EFC")]
        static _003C_003Ec__10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFC token=0x6009EFC RVA=unavailable");
        }

        [Token(Token = "0x6009EFD")]
        public _003C_003Ec__10()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFD token=0x6009EFD RVA=unavailable");
        }

        [Token(Token = "0x6009EFE")]
        internal object _003CGetProperties_003Eb__10_0(TObject it, FieldMetaInfo member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFE token=0x6009EFE RVA=unavailable");
        }

        [Token(Token = "0x6009EFF")]
        internal object _003CGetProperties_003Eb__10_1(TObject it, PropertyMetaInfo member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EFF token=0x6009EFF RVA=unavailable");
        }
    }

    [Token(Token = "0x2001903")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4009418")]
        [FieldOffset(Offset = "0x10")]
        public IItemComponent component;

        [Token(Token = "0x6009F00")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F00 token=0x6009F00 RVA=0x6C2000");
        }

        [Token(Token = "0x6009F01")]
        [Address(RVA = "0x259A920", Offset = "0x2599320", VA = "0x18259A920")]
        internal bool _003CGetItemProperties_003Eb__0(PropertyMetaInfo prop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F01 token=0x6009F01 RVA=0x259A920");
        }

        [Token(Token = "0x6009F02")]
        [Address(RVA = "0x259A9A0", Offset = "0x25993A0", VA = "0x18259A9A0")]
        internal bool _003CGetItemProperties_003Eb__1(FieldMetaInfo prop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009F02 token=0x6009F02 RVA=0x259A9A0");
        }
    }

    [Token(Token = "0x4009403")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, TypeMetaInfo> _typeMetaInfos;

    [Token(Token = "0x6009EDD")]
    [Address(RVA = "0x2597510", Offset = "0x2595F10", VA = "0x182597510")]
    private static TypeMetaInfo GetTypeMetaInfo(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EDD token=0x6009EDD RVA=0x2597510");
    }

    [Token(Token = "0x6009EDE")]
    [Address(RVA = "0x25977B0", Offset = "0x25961B0", VA = "0x1825977B0")]
    static ItemDeserializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EDE token=0x6009EDE RVA=0x25977B0");
    }

    [Token(Token = "0x6009EDF")]
    [Address(RVA = "0x2597BE0", Offset = "0x25965E0", VA = "0x182597BE0")]
    public static Item CreateItem(Item item, UnparsedData properties)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EDF token=0x6009EDF RVA=0x2597BE0");
    }

    [Token(Token = "0x6009EE0")]
    [Address(RVA = "0x2598940", Offset = "0x2597340", VA = "0x182598940")]
    public static Dictionary<string, object> GetItemProperties(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE0 token=0x6009EE0 RVA=0x2598940");
    }

    [Token(Token = "0x6009EE1")]
    private static Dictionary<string, object> GetProperties<TObject>(TObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE1 token=0x6009EE1 RVA=unavailable");
    }

    [Token(Token = "0x6009EE2")]
    private static void GetNonDefaultValues<TMember, TMemberInfo, TObject>(
        TObject item,
        TMember[] members,
        IDictionary<string, object> result,
        Func<TObject, TMember, object> getValue
    )
        where TMember : MemberMetaInfo<TMemberInfo>
        where TMemberInfo : MemberInfo
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE2 token=0x6009EE2 RVA=unavailable");
    }

    [Token(Token = "0x6009EE3")]
    [CanBeNull]
    public static T CreateItemLocation<T>([CanBeNull] UnparsedData locationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE3 token=0x6009EE3 RVA=unavailable");
    }

    [Token(Token = "0x6009EE4")]
    [Address(RVA = "0x2598E60", Offset = "0x2597860", VA = "0x182598E60")]
    public static UnparsedData SaveItemLocation(LocationInGrid itemLocation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE4 token=0x6009EE4 RVA=0x2598E60");
    }

    [Token(Token = "0x6009EE5")]
    [Address(RVA = "0x2598F00", Offset = "0x2597900", VA = "0x182598F00")]
    public static UnparsedData SaveItemLocation(int stackSlotPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EE5 token=0x6009EE5 RVA=0x2598F00");
    }
}
