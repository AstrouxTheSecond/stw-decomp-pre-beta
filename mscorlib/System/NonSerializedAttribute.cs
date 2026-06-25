using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Indicates that a field of a serializable class should not be serialized. This class cannot be inherited.</summary>
	// Token: 0x02000116 RID: 278
	[Token(Token = "0x2000116")]
	[AttributeUsage(AttributeTargets.Field)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29530", Offset = "0x28930")]
	public sealed class NonSerializedAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.NonSerializedAttribute" /> class.</summary>
		// Token: 0x060009BF RID: 2495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009BF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public NonSerializedAttribute()
		{
		}
	}
}
