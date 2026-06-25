using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit unsigned integer objects to and from other representations.</summary>
	// Token: 0x0200011B RID: 283
	[Token(Token = "0x200011B")]
	public class UInt16Converter : BaseNumberConverter
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F5")]
		internal override Type TargetType
		{
			[Token(Token = "0x600064F")]
			[Address(RVA = "0x8564A0", Offset = "0x8558A0", VA = "0x108564A0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x8563C0", Offset = "0x8557C0", VA = "0x108563C0", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000651")]
		[Address(RVA = "0x856370", Offset = "0x855770", VA = "0x10856370", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x856430", Offset = "0x855830", VA = "0x10856430", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}
	}
}
