using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	internal struct BinXmlSqlDecimal
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x1700004D")]
		public bool IsPositive
		{
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0x649A50", Offset = "0x648E50", VA = "0x10649A50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x649810", Offset = "0x648C10", VA = "0x10649810")]
		public BinXmlSqlDecimal(byte[] data, int offset, bool trim)
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x35A170", Offset = "0x359570", VA = "0x1035A170")]
		private static uint UIntFromByteArray(byte[] data, int offset)
		{
			return 0U;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x649120", Offset = "0x648520", VA = "0x10649120")]
		private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x4E0670", Offset = "0x4DFA70", VA = "0x104E0670")]
		private static void MpNormalize(uint[] rgulU, ref int ciulU)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x4DEA70", Offset = "0x4DDE70", VA = "0x104DEA70")]
		private static char ChFromDigit(uint uiDigit)
		{
			return '\0';
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x649200", Offset = "0x648600", VA = "0x10649200")]
		public decimal ToDecimal()
		{
			return 0m;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x649510", Offset = "0x648910", VA = "0x10649510")]
		private void TrimTrailingZeros()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x6492A0", Offset = "0x6486A0", VA = "0x106492A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x6496C0", Offset = "0x648AC0", VA = "0x106496C0")]
		static BinXmlSqlDecimal()
		{
		}

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000105")]
		internal byte m_bLen;

		// Token: 0x04000106 RID: 262
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000106")]
		internal byte m_bPrec;

		// Token: 0x04000107 RID: 263
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000107")]
		internal byte m_bScale;

		// Token: 0x04000108 RID: 264
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000108")]
		internal byte m_bSign;

		// Token: 0x04000109 RID: 265
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000109")]
		internal uint m_data1;

		// Token: 0x0400010A RID: 266
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400010A")]
		internal uint m_data2;

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400010B")]
		internal uint m_data3;

		// Token: 0x0400010C RID: 268
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010C")]
		internal uint m_data4;

		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		private static readonly byte NUMERIC_MAX_PRECISION;

		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		private static readonly byte MaxPrecision;

		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		private static readonly byte MaxScale;

		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		private static readonly int x_cNumeMax;

		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		private static readonly long x_lInt32Base;

		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		private static readonly ulong x_ulInt32Base;

		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		private static readonly ulong x_ulInt32BaseForMod;

		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		internal static readonly ulong x_llMax;

		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		private static readonly double DUINT_BASE;

		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		private static readonly double DUINT_BASE2;

		// Token: 0x04000117 RID: 279
		[Token(Token = "0x4000117")]
		private static readonly double DUINT_BASE3;

		// Token: 0x04000118 RID: 280
		[Token(Token = "0x4000118")]
		private static readonly uint[] x_rgulShiftBase;

		// Token: 0x04000119 RID: 281
		[Token(Token = "0x4000119")]
		private static readonly byte[] rgCLenFromPrec;
	}
}
