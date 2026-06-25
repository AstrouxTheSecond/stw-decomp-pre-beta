using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a type converter to convert 16-bit signed integer objects to and from other representations.</summary>
	// Token: 0x020000EE RID: 238
	[Token(Token = "0x20000EE")]
	public class Int16Converter : BaseNumberConverter
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		internal override Type TargetType
		{
			[Token(Token = "0x600050B")]
			[Address(RVA = "0x7A39B0", Offset = "0x7A2DB0", VA = "0x107A39B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x7A3880", Offset = "0x7A2C80", VA = "0x107A3880", Slot = "10")]
		internal override object FromString(string value, int radix)
		{
			return null;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x7A38F0", Offset = "0x7A2CF0", VA = "0x107A38F0", Slot = "11")]
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050E")]
		[Address(RVA = "0x7A3940", Offset = "0x7A2D40", VA = "0x107A3940", Slot = "13")]
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Int16Converter" /> class.</summary>
		// Token: 0x0600050F RID: 1295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600050F")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public Int16Converter()
		{
		}
	}
}
