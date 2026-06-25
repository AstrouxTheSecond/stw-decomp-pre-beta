using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert double-precision, floating point number objects to and from various other representations.</summary>
	// Token: 0x020000D9 RID: 217
	[Token(Token = "0x20000D9")]
	public class DoubleConverter : BaseNumberConverter
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00003F78 File Offset: 0x00002178
		[Token(Token = "0x170000A9")]
		internal override bool AllowHex
		{
			[Token(Token = "0x60004BD")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AA")]
		internal override Type TargetType
		{
			[Token(Token = "0x60004BE")]
			[Address(RVA = "0x79F760", Offset = "0x79EB60", VA = "0x1079F760", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0x79F640", Offset = "0x79EA40", VA = "0x1079F640", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C0")]
		[Address(RVA = "0x79F5D0", Offset = "0x79E9D0", VA = "0x1079F5D0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C1")]
		[Address(RVA = "0x79F6E0", Offset = "0x79EAE0", VA = "0x1079F6E0", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DoubleConverter" /> class.</summary>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public DoubleConverter()
		{
		}
	}
}
