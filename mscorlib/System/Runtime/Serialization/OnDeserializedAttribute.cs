using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to a method, specifies that the method is called immediately after deserialization of an object in an object graph. The order of deserialization relative to other objects in the graph is non-deterministic.</summary>
	// Token: 0x02000408 RID: 1032
	[Token(Token = "0x2000408")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24C60", Offset = "0x24060")]
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class OnDeserializedAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.OnDeserializedAttribute" /> class.</summary>
		// Token: 0x06002164 RID: 8548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002164")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public OnDeserializedAttribute()
		{
		}
	}
}
