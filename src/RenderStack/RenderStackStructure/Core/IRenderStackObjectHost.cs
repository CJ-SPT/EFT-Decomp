// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003AC")]
public interface IRenderStackObjectHost : IFeature
{
    [Token(Token = "0x60018B0")]
    void Collect();

    [Token(Token = "0x60018B1")]
    void Flush();
}

[Token(Token = "0x20003AD")]
public interface IRenderStackObjectHost<T> : IRenderStackObjectHost, IFeature
    where T : RenderStackObject
{
    [Token(Token = "0x60018B2")]
    void Register(T item);

    [Token(Token = "0x60018B3")]
    void Unregister(T item);

    [Token(Token = "0x60018B4")]
    void Changed(T item);

    [Token(Token = "0x60018B5")]
    private virtual void RenderStackStructure_002ECore_002EIRenderStackObjectHost_002ECollect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B5 token=0x60018B5 RVA=unavailable");
    }
}
