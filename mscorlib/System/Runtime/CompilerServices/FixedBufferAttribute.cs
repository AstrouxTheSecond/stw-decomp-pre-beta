using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates that a field should be treated as containing a fixed number of elements of the specified primitive type. This class cannot be inherited.</summary>
	// Token: 0x02000505 RID: 1285
	[Token(Token = "0x2000505")]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class FixedBufferAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.FixedBufferAttribute" /> class.</summary>
		/// <param name="elementType">The type of the elements contained in the buffer.</param>
		/// <param name="length">The number of elements in the buffer.</param>
		// Token: 0x060026B3 RID: 9907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026B3")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public FixedBufferAttribute(Type elementType, int length)
		{
		}

		/// <summary>Gets the type of the elements contained in the fixed buffer.</summary>
		/// <returns>The type of the elements.</returns>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005AE")]
		public Type ElementType
		{
			[Token(Token = "0x60026B4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of elements in the fixed buffer.</summary>
		/// <returns>The number of elements in the fixed buffer.</returns>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000152A0 File Offset: 0x000134A0
		[Token(Token = "0x170005AF")]
		public int Length
		{
			[Token(Token = "0x60026B5")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04001689 RID: 5769
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001689")]
		private Type elementType;

		// Token: 0x0400168A RID: 5770
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400168A")]
		private int length;
	}
}
