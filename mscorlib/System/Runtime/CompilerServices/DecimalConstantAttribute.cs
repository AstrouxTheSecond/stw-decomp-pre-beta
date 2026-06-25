using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Stores the value of a <see cref="T:System.Decimal" /> constant in metadata. This class cannot be inherited.</summary>
	// Token: 0x02000503 RID: 1283
	[Token(Token = "0x2000503")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x27670", Offset = "0x26A70")]
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter)]
	[Serializable]
	public sealed class DecimalConstantAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.DecimalConstantAttribute" /> class with the specified unsigned integer values.</summary>
		/// <param name="scale">The power of 10 scaling factor that indicates the number of digits to the right of the decimal point. Valid values are 0 through 28 inclusive.</param>
		/// <param name="sign">A value of 0 indicates a positive value, and a value of 1 indicates a negative value.</param>
		/// <param name="hi">The high 32 bits of the 96-bit <see cref="P:System.Runtime.CompilerServices.DecimalConstantAttribute.Value" />.</param>
		/// <param name="mid">The middle 32 bits of the 96-bit <see cref="P:System.Runtime.CompilerServices.DecimalConstantAttribute.Value" />.</param>
		/// <param name="low">The low 32 bits of the 96-bit <see cref="P:System.Runtime.CompilerServices.DecimalConstantAttribute.Value" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="scale" /> &gt; 28.</exception>
		// Token: 0x060026B0 RID: 9904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026B0")]
		[Address(RVA = "0x691690", Offset = "0x690A90", VA = "0x10691690")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low)
		{
		}

		/// <summary>Gets the decimal constant stored in this attribute.</summary>
		/// <returns>The decimal constant stored in this attribute.</returns>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x00015288 File Offset: 0x00013488
		[Token(Token = "0x170005AD")]
		public decimal Value
		{
			[Token(Token = "0x60026B1")]
			[Address(RVA = "0x6916E0", Offset = "0x690AE0", VA = "0x106916E0")]
			get
			{
				return 0m;
			}
		}

		// Token: 0x04001688 RID: 5768
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001688")]
		private decimal dec;
	}
}
