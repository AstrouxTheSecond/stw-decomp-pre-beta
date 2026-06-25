using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Defines a constant value that a compiler can persist for a field or method parameter.</summary>
	// Token: 0x02000501 RID: 1281
	[Token(Token = "0x2000501")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x27670", Offset = "0x26A70")]
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
	[Serializable]
	public abstract class CustomConstantAttribute : Attribute
	{
		/// <summary>Gets the constant value stored by this attribute.</summary>
		/// <returns>The constant value stored by this attribute.</returns>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060026AD RID: 9901
		[Token(Token = "0x170005AB")]
		public abstract object Value { [Token(Token = "0x60026AD")] [Address(Slot = "7")] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.CustomConstantAttribute" /> class.</summary>
		// Token: 0x060026AE RID: 9902 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026AE")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected CustomConstantAttribute()
		{
		}
	}
}
