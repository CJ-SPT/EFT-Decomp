// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200022C")]
public abstract class RenderStackVolumeProperty : ISerializationCallbackReceiver
{
    [Token(Token = "0x200022D")]
    public sealed class MissingDependencyException : InvalidOperationException
    {
        [Token(Token = "0x4000F58")]
        [FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private readonly Type RequiredType__BackingField;

        [Token(Token = "0x1700065B")]
        public Type RequiredType
        {
            [Token(Token = "0x6000F59")]
            [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000F59 nativeRVA=0x702D30.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.RequiredType__BackingField;
            }
        }

        [Token(Token = "0x6000F5A")]
        [Address(RVA = "0x4B46670", Offset = "0x4B45070", VA = "0x184B46670")]
        public MissingDependencyException(Type requiredType)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5A token=0x6000F5A RVA=0x4B46670");
        }
    }

    [Serializable]
    [Token(Token = "0x200022E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__8<TEffect, TValue>
        where TEffect : class, IImageEffect
        where TValue : struct, IEquatable<TValue>
    {
        [Token(Token = "0x4000F59")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__8<TEffect, TValue> _003C_003E9;

        [Token(Token = "0x4000F5A")]
        [FieldOffset(Offset = "0x0")]
        public static Func<ImageEffectProfileBase, bool> _003C_003E9__8_0;

        [Token(Token = "0x4000F5B")]
        [FieldOffset(Offset = "0x0")]
        public static Func<CameraRenderer, TEffect> _003C_003E9__8_1;

        [Token(Token = "0x6000F5B")]
        static _003C_003Ec__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5B token=0x6000F5B RVA=unavailable");
        }

        [Token(Token = "0x6000F5C")]
        public _003C_003Ec__8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5C token=0x6000F5C RVA=unavailable");
        }

        [Token(Token = "0x6000F5D")]
        internal bool _003CBindImageEffect_003Eb__8_0(ImageEffectProfileBase profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5D token=0x6000F5D RVA=unavailable");
        }

        [Token(Token = "0x6000F5E")]
        internal TEffect _003CBindImageEffect_003Eb__8_1(CameraRenderer camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5E token=0x6000F5E RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x200022F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__9<TRenderer, TValue>
        where TRenderer : class, IFeatureRenderer
        where TValue : struct, IEquatable<TValue>
    {
        [Token(Token = "0x4000F5C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__9<TRenderer, TValue> _003C_003E9;

        [Token(Token = "0x4000F5D")]
        [FieldOffset(Offset = "0x0")]
        public static Func<CameraRenderer, TRenderer> _003C_003E9__9_0;

        [Token(Token = "0x6000F5F")]
        static _003C_003Ec__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F5F token=0x6000F5F RVA=unavailable");
        }

        [Token(Token = "0x6000F60")]
        public _003C_003Ec__9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F60 token=0x6000F60 RVA=unavailable");
        }

        [Token(Token = "0x6000F61")]
        internal TRenderer _003CBindRenderer_003Eb__9_0(CameraRenderer camera)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F61 token=0x6000F61 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000230")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0<TOwner, TValue>
        where TOwner : class
        where TValue : struct, IEquatable<TValue>
    {
        [Token(Token = "0x4000F5E")]
        [FieldOffset(Offset = "0x0")]
        public Func<CameraRenderer, TOwner> find;

        [Token(Token = "0x4000F5F")]
        [FieldOffset(Offset = "0x0")]
        public Func<TOwner, VolumeValue<TValue>> select;

        [Token(Token = "0x6000F62")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F62 token=0x6000F62 RVA=unavailable");
        }

        [Token(Token = "0x6000F63")]
        internal void _003CBindCameras_003Eb__0(RenderStack renderStack, List<VolumeValue<TValue>> values)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F63 token=0x6000F63 RVA=unavailable");
        }
    }

    [NonSerialized]
    [Token(Token = "0x4000F57")]
    [FieldOffset(Offset = "0x10")]
    private VolumeParameter[] _parameters;

    [Token(Token = "0x17000659")]
    internal VolumeParameter[] Parameters
    {
        [Token(Token = "0x6000F4B")]
        [Address(RVA = "0x4B46240", Offset = "0x4B44C40", VA = "0x184B46240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4B token=0x6000F4B RVA=0x4B46240"); }
    }

    [Token(Token = "0x1700065A")]
    internal VolumePropertyMask Fields
    {
        [Token(Token = "0x6000F4C")]
        [Address(RVA = "0x4B46260", Offset = "0x4B44C60", VA = "0x184B46260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4C token=0x6000F4C RVA=0x4B46260"); }
    }

    [Token(Token = "0x6000F4D")]
    internal abstract VolumePropertyState Bind(RenderStack renderStack);

    [Token(Token = "0x6000F4E")]
    protected abstract VolumeParameter[] GetParameters();

    [Token(Token = "0x6000F4F")]
    private protected VolumePropertyState BindValue<T>(VolumeValue<T> value, VolumePropertyState.Resolver<T> resolve)
        where T : struct, IEquatable<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F4F token=0x6000F4F RVA=unavailable");
    }

    [Token(Token = "0x6000F50")]
    private protected VolumePropertyState BindImageEffect<TEffect, TValue>(
        RenderStack stack,
        Func<TEffect, VolumeValue<TValue>> select,
        VolumePropertyState.Resolver<TValue> resolve
    )
        where TEffect : class, IImageEffect
        where TValue : struct, IEquatable<TValue>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F50 token=0x6000F50 RVA=unavailable");
    }

    [Token(Token = "0x6000F51")]
    private protected VolumePropertyState BindRenderer<TRenderer, TValue>(
        RenderStack stack,
        Func<TRenderer, VolumeValue<TValue>> select,
        VolumePropertyState.Resolver<TValue> resolve
    )
        where TRenderer : class, IFeatureRenderer
        where TValue : struct, IEquatable<TValue>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F51 token=0x6000F51 RVA=unavailable");
    }

    [Token(Token = "0x6000F52")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F52 token=0x6000F52 RVA=0x6C2000");
    }

    [Token(Token = "0x6000F53")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F53 token=0x6000F53 RVA=0xDFA340");
    }

    [Token(Token = "0x6000F54")]
    [Address(RVA = "0x4B46390", Offset = "0x4B44D90", VA = "0x184B46390")]
    internal VolumeParameter[] PrepareParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F54 token=0x6000F54 RVA=0x4B46390");
    }

    [Token(Token = "0x6000F55")]
    [Address(RVA = "0x4B46540", Offset = "0x4B44F40", VA = "0x184B46540")]
    internal bool Lerp(RenderStackVolumeProperty start, RenderStackVolumeProperty end, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F55 token=0x6000F55 RVA=0x4B46540");
    }

    [Token(Token = "0x6000F56")]
    protected T RequireFeature<T>(RenderStack renderStack)
        where T : class, IFeature
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F56 token=0x6000F56 RVA=unavailable");
    }

    [Token(Token = "0x6000F57")]
    private VolumePropertyState BindCameras<TOwner, TValue>(
        RenderStack stack,
        Func<CameraRenderer, TOwner> find,
        Func<TOwner, VolumeValue<TValue>> select,
        VolumePropertyState.Resolver<TValue> resolve
    )
        where TOwner : class
        where TValue : struct, IEquatable<TValue>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F57 token=0x6000F57 RVA=unavailable");
    }

    [Token(Token = "0x6000F58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected RenderStackVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F58 token=0x6000F58 RVA=0x6C2000");
    }
}
