using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit signed integer objects to and from other representations.</summary>
	// Token: 0x020000EF RID: 239
	[Token(Token = "0x20000EF")]
	public class Int32Converter : BaseNumberConverter
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		internal override Type TargetType
		{
			[Token(Token = "0x6000510")]
			[Address(RVA = "0x7A3B30", Offset = "0x7A2F30", VA = "0x107A3B30", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x7A3A00", Offset = "0x7A2E00", VA = "0x107A3A00", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x7A3A70", Offset = "0x7A2E70", VA = "0x107A3A70", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000513")]
		[Address(RVA = "0x7A3AC0", Offset = "0x7A2EC0", VA = "0x107A3AC0", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Int32Converter" /> class.</summary>
		// Token: 0x06000514 RID: 1300 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public Int32Converter()
		{
		}
	}
}
