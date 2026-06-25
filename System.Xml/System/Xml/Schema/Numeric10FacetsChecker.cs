using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D2 RID: 466
	[Token(Token = "0x20001D2")]
	internal class Numeric10FacetsChecker : FacetsChecker
	{
		// Token: 0x060011E1 RID: 4577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011E1")]
		[Address(RVA = "0x1CCD50", Offset = "0x1CC150", VA = "0x101CCD50")]
		internal Numeric10FacetsChecker(decimal minVal, decimal maxVal)
		{
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E2")]
		[Address(RVA = "0x1CCAC0", Offset = "0x1CBEC0", VA = "0x101CCAC0", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E3")]
		[Address(RVA = "0x1CC420", Offset = "0x1CB820", VA = "0x101CC420", Slot = "6")]
		internal override Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E4")]
		[Address(RVA = "0x1CC390", Offset = "0x1CB790", VA = "0x101CC390", Slot = "7")]
		internal override Exception CheckValueFacets(long value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E5")]
		[Address(RVA = "0x1CCA40", Offset = "0x1CBE40", VA = "0x101CCA40", Slot = "8")]
		internal override Exception CheckValueFacets(int value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E6")]
		[Address(RVA = "0x1CC9C0", Offset = "0x1CBDC0", VA = "0x101CC9C0", Slot = "9")]
		internal override Exception CheckValueFacets(short value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00008730 File Offset: 0x00006930
		[Token(Token = "0x60011E7")]
		[Address(RVA = "0x1CCC40", Offset = "0x1CC040", VA = "0x101CCC40", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00008748 File Offset: 0x00006948
		[Token(Token = "0x60011E8")]
		[Address(RVA = "0x1CCB40", Offset = "0x1CBF40", VA = "0x101CCB40")]
		internal bool MatchEnumeration(decimal value, ArrayList enumeration, XmlValueConverter valueConverter)
		{
			return default(bool);
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011E9")]
		[Address(RVA = "0x1CC100", Offset = "0x1CB500", VA = "0x101CC100")]
		internal Exception CheckTotalAndFractionDigits(decimal value, int totalDigits, int fractionDigits, bool checkTotal, bool checkFraction)
		{
			return null;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60011EA")]
		[Address(RVA = "0x1CCCD0", Offset = "0x1CC0D0", VA = "0x101CCCD0")]
		static Numeric10FacetsChecker()
		{
		}

		// Token: 0x0400090E RID: 2318
		[Token(Token = "0x400090E")]
		private static readonly char[] signs;

		// Token: 0x0400090F RID: 2319
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400090F")]
		private decimal maxValue;

		// Token: 0x04000910 RID: 2320
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000910")]
		private decimal minValue;
	}
}
