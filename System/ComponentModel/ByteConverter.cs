using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 8-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	public class ByteConverter : BaseNumberConverter
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000096")]
		internal override Type TargetType
		{
			[Token(Token = "0x600045F")]
			[Address(RVA = "0x79D5B0", Offset = "0x79C9B0", VA = "0x1079D5B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000460")]
		[Address(RVA = "0x79D480", Offset = "0x79C880", VA = "0x1079D480", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x79D4F0", Offset = "0x79C8F0", VA = "0x1079D4F0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000462")]
		[Address(RVA = "0x79D540", Offset = "0x79C940", VA = "0x1079D540", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}
	}
}
