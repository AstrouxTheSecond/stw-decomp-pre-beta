using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 32-bit unsigned integer objects to and from various other representations.</summary>
	// Token: 0x0200011C RID: 284
	[Token(Token = "0x200011C")]
	public class UInt32Converter : BaseNumberConverter
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F6")]
		internal override Type TargetType
		{
			[Token(Token = "0x6000653")]
			[Address(RVA = "0x856620", Offset = "0x855A20", VA = "0x10856620", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x856540", Offset = "0x855940", VA = "0x10856540", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000655")]
		[Address(RVA = "0x8564F0", Offset = "0x8558F0", VA = "0x108564F0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000656")]
		[Address(RVA = "0x8565B0", Offset = "0x8559B0", VA = "0x108565B0", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}
	}
}
