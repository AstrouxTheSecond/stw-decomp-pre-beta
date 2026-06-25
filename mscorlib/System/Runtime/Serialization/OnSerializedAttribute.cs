using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to a method, specifies that the method is called after serialization of an object in an object graph. The order of serialization relative to other objects in the graph is non-deterministic.</summary>
	// Token: 0x02000406 RID: 1030
	[Token(Token = "0x2000406")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24C60", Offset = "0x24060")]
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class OnSerializedAttribute : Attribute
	{
	}
}
