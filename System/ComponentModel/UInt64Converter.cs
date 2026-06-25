using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x0200011D RID: 285
	[Token(Token = "0x200011D")]
	public class UInt64Converter : BaseNumberConverter
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F7")]
		internal override Type TargetType
		{
			[Token(Token = "0x6000657")]
			[Address(RVA = "0x8567B0", Offset = "0x855BB0", VA = "0x108567B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000658")]
		[Address(RVA = "0x856670", Offset = "0x855A70", VA = "0x10856670", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000659")]
		[Address(RVA = "0x8566E0", Offset = "0x855AE0", VA = "0x108566E0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x856730", Offset = "0x855B30", VA = "0x10856730", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}
	}
}
