using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert single-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x02000107 RID: 263
	[Token(Token = "0x2000107")]
	public class SingleConverter : BaseNumberConverter
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x170000EE")]
		internal override bool AllowHex
		{
			[Token(Token = "0x60005DB")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EF")]
		internal override Type TargetType
		{
			[Token(Token = "0x60005DC")]
			[Address(RVA = "0x84E6D0", Offset = "0x84DAD0", VA = "0x1084E6D0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x84E5D0", Offset = "0x84D9D0", VA = "0x1084E5D0", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x84E580", Offset = "0x84D980", VA = "0x1084E580", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x84E660", Offset = "0x84DA60", VA = "0x1084E660", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.SingleConverter" /> class.</summary>
		// Token: 0x060005E0 RID: 1504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x3A5700", Offset = "0x3A4B00", VA = "0x103A5700")]
		public SingleConverter()
		{
		}
	}
}
