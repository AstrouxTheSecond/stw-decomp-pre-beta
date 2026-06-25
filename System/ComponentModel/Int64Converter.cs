using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 64-bit signed integer objects to and from various other representations.</summary>
	// Token: 0x020000F0 RID: 240
	[Token(Token = "0x20000F0")]
	public class Int64Converter : BaseNumberConverter
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		internal override Type TargetType
		{
			[Token(Token = "0x6000515")]
			[Address(RVA = "0x7A3CC0", Offset = "0x7A30C0", VA = "0x107A3CC0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x7A3B80", Offset = "0x7A2F80", VA = "0x107A3B80", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x7A3BF0", Offset = "0x7A2FF0", VA = "0x107A3BF0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000518")]
		[Address(RVA = "0x7A3C40", Offset = "0x7A3040", VA = "0x107A3C40", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Int64Converter" /> class.</summary>
		// Token: 0x06000519 RID: 1305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000519")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public Int64Converter()
		{
		}
	}
}
