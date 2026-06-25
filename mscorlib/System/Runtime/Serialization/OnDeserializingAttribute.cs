using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to a method, specifies that the method is called during deserialization of an object in an object graph. The order of deserialization relative to other objects in the graph is non-deterministic.</summary>
	// Token: 0x02000407 RID: 1031
	[Token(Token = "0x2000407")]
	[AttributeUsage(AttributeTargets.Method)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24B60", Offset = "0x23F60")]
	public sealed class OnDeserializingAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.OnDeserializingAttribute" /> class.</summary>
		// Token: 0x06002163 RID: 8547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002163")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public OnDeserializingAttribute()
		{
		}
	}
}
