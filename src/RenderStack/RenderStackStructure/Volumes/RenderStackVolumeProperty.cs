// MIXED GAME SOURCE. Reviewed volume-property methods and native leaves; abstract declarations retain their contracts.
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
            : base(requiredType.Name + " is missing")
        {
            // Reimplemented token=0x06000F5A; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            RequiredType__BackingField = requiredType;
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
            // Reimplemented token=0x06000F5B; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            _003C_003E9 = new _003C_003Ec__8<TEffect, TValue>();
        }

        [Token(Token = "0x6000F5C")]
        public _003C_003Ec__8()
        {
            // Reimplemented token=0x06000F5C; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
        }

        [Token(Token = "0x6000F5D")]
        internal bool _003CBindImageEffect_003Eb__8_0(ImageEffectProfileBase profile)
        {
            // Reimplemented token=0x06000F5D; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            return typeof(TEffect).IsAssignableFrom(profile.EffectType);
        }

        [Token(Token = "0x6000F5E")]
        internal TEffect _003CBindImageEffect_003Eb__8_1(CameraRenderer camera)
        {
            // Reimplemented token=0x06000F5E; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            return camera.GetImageEffect<TEffect>();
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
            // Reimplemented token=0x06000F5F; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            _003C_003E9 = new _003C_003Ec__9<TRenderer, TValue>();
        }

        [Token(Token = "0x6000F60")]
        public _003C_003Ec__9()
        {
            // Reimplemented token=0x06000F60; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
        }

        [Token(Token = "0x6000F61")]
        internal TRenderer _003CBindRenderer_003Eb__9_0(CameraRenderer camera)
        {
            // Reimplemented token=0x06000F61; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            return camera.GetFeatureRenderer<TRenderer>();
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
            // Reimplemented token=0x06000F62; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
        }

        [Token(Token = "0x6000F63")]
        internal void _003CBindCameras_003Eb__0(RenderStack renderStack, List<VolumeValue<TValue>> values)
        {
            // Reimplemented token=0x06000F63; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            foreach (CameraRenderer camera in renderStack.Renderers)
            {
                TOwner owner = find(camera);
                if (owner != null)
                {
                    values.Add(select(owner));
                }
            }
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
        get
        {
            // Reimplemented token=0x06000F4B; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            return _parameters ?? PrepareParameters();
        }
    }

    [Token(Token = "0x1700065A")]
    internal VolumePropertyMask Fields
    {
        [Token(Token = "0x6000F4C")]
        [Address(RVA = "0x4B46260", Offset = "0x4B44C60", VA = "0x184B46260")]
        get
        {
            // Reimplemented token=0x06000F4C; native variants in evidence/renderstack-volume-property-native.json.
            // Evidence: evidence/renderstack-volume-property-recovery.json.
            VolumeParameter[] parameters = Parameters;
            uint overrides = 0,
                add = 0,
                discrete = 0;
            for (int i = 0; i < parameters.Length; i++)
            {
                VolumeParameter parameter = parameters[i];
                if (parameter.Override)
                {
                    uint bit = 1u << i;
                    bool choice = parameter.IsChoice;
                    overrides |= bit;
                    if (choice)
                    {
                        discrete |= bit;
                    }
                    else if (parameter.Operation == RenderStackVolumeOperation.Add)
                    {
                        add |= bit;
                    }
                }
            }
            return new VolumePropertyMask(overrides, add, discrete);
        }
    }

    [Token(Token = "0x6000F4D")]
    internal abstract VolumePropertyState Bind(RenderStack renderStack);

    [Token(Token = "0x6000F4E")]
    protected abstract VolumeParameter[] GetParameters();

    [Token(Token = "0x6000F4F")]
    private protected VolumePropertyState BindValue<T>(VolumeValue<T> value, VolumePropertyState.Resolver<T> resolve)
        where T : struct, IEquatable<T>
    {
        // Reimplemented token=0x06000F4F; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        var state = new VolumePropertyState(this);
        state.Add(value, resolve);
        return state;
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
        // Reimplemented token=0x06000F50; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        IEnumerable<ImageEffectProfileBase> profiles = stack.Profile.ImageEffects;
        var predicate = _003C_003Ec__8<TEffect, TValue>._003C_003E9__8_0 ??= _003C_003Ec__8<TEffect, TValue>
            ._003C_003E9
            ._003CBindImageEffect_003Eb__8_0;
        if (profiles == null)
        {
            throw new ArgumentNullException("source");
        }
        bool present = false;
        foreach (ImageEffectProfileBase profile in profiles)
        {
            if (predicate(profile))
            {
                present = true;
                break;
            }
        }
        if (!present)
        {
            throw new MissingDependencyException(typeof(TEffect));
        }
        var find = _003C_003Ec__8<TEffect, TValue>._003C_003E9__8_1 ??= _003C_003Ec__8<TEffect, TValue>
            ._003C_003E9
            ._003CBindImageEffect_003Eb__8_1;
        return BindCameras(stack, find, select, resolve);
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
        // Reimplemented token=0x06000F51; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        var find = _003C_003Ec__9<TRenderer, TValue>._003C_003E9__9_0 ??= _003C_003Ec__9<TRenderer, TValue>
            ._003C_003E9
            ._003CBindRenderer_003Eb__9_0;
        return BindCameras(stack, find, select, resolve);
    }

    [Token(Token = "0x6000F52")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    void ISerializationCallbackReceiver.OnBeforeSerialize()
    {
        // Reimplemented token=0x06000F52; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
    }

    [Token(Token = "0x6000F53")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "5")]
    void ISerializationCallbackReceiver.OnAfterDeserialize()
    {
        // Reimplemented token=0x06000F53; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        _parameters = null;
    }

    [Token(Token = "0x6000F54")]
    [Address(RVA = "0x4B46390", Offset = "0x4B44D90", VA = "0x184B46390")]
    internal VolumeParameter[] PrepareParameters()
    {
        // Reimplemented token=0x06000F54; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        VolumeParameter[] parameters = GetParameters();
        if (parameters == null || parameters.Length == 0 || parameters.Length > 32)
        {
            throw new InvalidOperationException("Volume property " + GetType().Name + " must contain between 1 and 32 fields");
        }
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i] == null)
            {
                throw new InvalidOperationException(
                    string.Format("Volume property {0} has a missing parameter at index {1}", GetType().Name, i)
                );
            }
            parameters[i].Index = i;
        }
        _parameters = parameters;
        return parameters;
    }

    [Token(Token = "0x6000F55")]
    [Address(RVA = "0x4B46540", Offset = "0x4B44F40", VA = "0x184B46540")]
    internal bool Lerp(RenderStackVolumeProperty start, RenderStackVolumeProperty end, float t)
    {
        // Reimplemented token=0x06000F55; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        VolumeParameter[] parameters = Parameters;
        VolumeParameter[] from = start?.Parameters;
        VolumeParameter[] to = end?.Parameters;
        bool changed = false;
        for (int i = 0; i < parameters.Length; i++)
        {
            changed |= parameters[i].Lerp(from == null ? null : from[i], to == null ? null : to[i], t);
        }
        return changed;
    }

    [Token(Token = "0x6000F56")]
    protected T RequireFeature<T>(RenderStack renderStack)
        where T : class, IFeature
    {
        // Reimplemented token=0x06000F56; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        T feature = renderStack.GetFeature<T>();
        if (feature != null)
        {
            return feature;
        }
        throw new MissingDependencyException(typeof(T));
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
        // Reimplemented token=0x06000F57; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
        var closure = new _003C_003Ec__DisplayClass16_0<TOwner, TValue>();
        closure.find = find;
        closure.select = select;
        var state = new VolumePropertyState(this);
        state.Add(resolve, closure._003CBindCameras_003Eb__0);
        state.Bind(stack);
        return state;
    }

    [Token(Token = "0x6000F58")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected RenderStackVolumeProperty()
    {
        // Reimplemented token=0x06000F58; native variants in evidence/renderstack-volume-property-native.json.
        // Evidence: evidence/renderstack-volume-property-recovery.json.
    }
}
