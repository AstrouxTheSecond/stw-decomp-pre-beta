using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to a method, specifies that the method is during serialization of an object in an object graph. The order of serialization relative to other objects in the graph is non-deterministic.</summary>
	// Token: 0x02000405 RID: 1029
	[Token(Token = "0x2000405")]
	[AttributeUsage(AttributeTargets.Method)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24B60", Offset = "0x23F60")]
	public sealed class OnSerializingAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.OnSerializingAttribute" /> class.</summary>
		// Token: 0x06002162 RID: 8546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002162")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public OnSerializingAttribute()
		{
		}
	}
}
