using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from a string.</summary>
	// Token: 0x02000106 RID: 262
	[Token(Token = "0x2000106")]
	public class SByteConverter : BaseNumberConverter
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000ED")]
		internal override Type TargetType
		{
			[Token(Token = "0x60005D7")]
			[Address(RVA = "0x84E300", Offset = "0x84D700", VA = "0x1084E300", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0x84E1D0", Offset = "0x84D5D0", VA = "0x1084E1D0", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x84E240", Offset = "0x84D640", VA = "0x1084E240", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x84E290", Offset = "0x84D690", VA = "0x1084E290", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}
	}
}
