using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001CF RID: 463
	[Token(Token = "0x20001CF")]
	internal abstract class FacetsChecker
	{
		// Token: 0x060011B5 RID: 4533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011B5")]
		[Address(RVA = "0x829570", Offset = "0x828970", VA = "0x10829570", Slot = "4")]
		internal virtual Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011B6")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011B7")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		internal virtual Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011B8")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
		internal virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011B9")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
		internal virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BA")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
		internal virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BB")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "10")]
		internal virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BC")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
		internal virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BD")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "12")]
		internal virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BE")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
		internal virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011BF")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
		internal virtual Exception CheckValueFacets(byte[] value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011C0")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
		internal virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011C1")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
		internal virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011C2")]
		[Address(RVA = "0x829870", Offset = "0x828C70", VA = "0x10829870")]
		internal void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype)
		{
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011C3")]
		[Address(RVA = "0x829760", Offset = "0x828B60", VA = "0x10829760")]
		internal Exception CheckPatternFacets(RestrictionFacets restriction, string value)
		{
			return null;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00008700 File Offset: 0x00006900
		[Token(Token = "0x60011C4")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "17")]
		internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011C5")]
		[Address(RVA = "0x829950", Offset = "0x828D50", VA = "0x10829950", Slot = "18")]
		internal virtual RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable)
		{
			return null;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00008718 File Offset: 0x00006918
		[Token(Token = "0x60011C6")]
		[Address(RVA = "0x829C90", Offset = "0x829090", VA = "0x10829C90")]
		internal static decimal Power(int x, int y)
		{
			return 0m;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011C7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected FacetsChecker()
		{
		}

		// Token: 0x020001D0 RID: 464
		[Token(Token = "0x20001D0")]
		private struct FacetsCompiler
		{
			// Token: 0x060011C8 RID: 4552 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011C8")]
			[Address(RVA = "0x82CD40", Offset = "0x82C140", VA = "0x1082CD40")]
			public FacetsCompiler(DatatypeImplementation baseDatatype, RestrictionFacets restriction)
			{
			}

			// Token: 0x060011C9 RID: 4553 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011C9")]
			[Address(RVA = "0x82A9E0", Offset = "0x829DE0", VA = "0x1082A9E0")]
			internal void CompileLengthFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011CA RID: 4554 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CA")]
			[Address(RVA = "0x82B630", Offset = "0x82AA30", VA = "0x1082B630")]
			internal void CompileMinLengthFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CB")]
			[Address(RVA = "0x82B020", Offset = "0x82A420", VA = "0x1082B020")]
			internal void CompileMaxLengthFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CC")]
			[Address(RVA = "0x82B900", Offset = "0x82AD00", VA = "0x1082B900")]
			internal void CompilePatternFacet(XmlSchemaPatternFacet facet)
			{
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CD")]
			[Address(RVA = "0x82A300", Offset = "0x829700", VA = "0x1082A300")]
			internal void CompileEnumerationFacet(XmlSchemaFacet facet, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CE")]
			[Address(RVA = "0x82BD00", Offset = "0x82B100", VA = "0x1082BD00")]
			internal void CompileWhitespaceFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011CF RID: 4559 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011CF")]
			[Address(RVA = "0x82AE90", Offset = "0x82A290", VA = "0x1082AE90")]
			internal void CompileMaxInclusiveFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D0 RID: 4560 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D0")]
			[Address(RVA = "0x82ACF0", Offset = "0x82A0F0", VA = "0x1082ACF0")]
			internal void CompileMaxExclusiveFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D1 RID: 4561 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D1")]
			[Address(RVA = "0x82B490", Offset = "0x82A890", VA = "0x1082B490")]
			internal void CompileMinInclusiveFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D2 RID: 4562 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D2")]
			[Address(RVA = "0x82B2F0", Offset = "0x82A6F0", VA = "0x1082B2F0")]
			internal void CompileMinExclusiveFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D3 RID: 4563 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D3")]
			[Address(RVA = "0x82BA10", Offset = "0x82AE10", VA = "0x1082BA10")]
			internal void CompileTotalDigitsFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D4 RID: 4564 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D4")]
			[Address(RVA = "0x82A790", Offset = "0x829B90", VA = "0x1082A790")]
			internal void CompileFractionDigitsFacet(XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D5")]
			[Address(RVA = "0x82C420", Offset = "0x82B820", VA = "0x1082C420")]
			internal void FinishFacetCompile()
			{
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D6")]
			[Address(RVA = "0x829E90", Offset = "0x829290", VA = "0x10829E90")]
			private void CheckValue(object value, XmlSchemaFacet facet)
			{
			}

			// Token: 0x060011D7 RID: 4567 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D7")]
			[Address(RVA = "0x82A3F0", Offset = "0x8297F0", VA = "0x1082A3F0")]
			internal void CompileFacetCombinations()
			{
			}

			// Token: 0x060011D8 RID: 4568 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011D8")]
			[Address(RVA = "0x82C020", Offset = "0x82B420", VA = "0x1082C020")]
			private void CopyFacetsFromBaseType()
			{
			}

			// Token: 0x060011D9 RID: 4569 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011D9")]
			[Address(RVA = "0x82C700", Offset = "0x82BB00", VA = "0x1082C700")]
			private object ParseFacetValue(XmlSchemaDatatype datatype, XmlSchemaFacet facet, string code, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
				return null;
			}

			// Token: 0x060011DA RID: 4570 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011DA")]
			[Address(RVA = "0x82C820", Offset = "0x82BC20", VA = "0x1082C820")]
			private static string Preprocess(string pattern)
			{
				return null;
			}

			// Token: 0x060011DB RID: 4571 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011DB")]
			[Address(RVA = "0x829E10", Offset = "0x829210", VA = "0x10829E10")]
			private void CheckProhibitedFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
			}

			// Token: 0x060011DC RID: 4572 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011DC")]
			[Address(RVA = "0x829DA0", Offset = "0x8291A0", VA = "0x10829DA0")]
			private void CheckDupFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
			}

			// Token: 0x060011DD RID: 4573 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011DD")]
			[Address(RVA = "0x82CA70", Offset = "0x82BE70", VA = "0x1082CA70")]
			private void SetFlag(XmlSchemaFacet facet, RestrictionFlags flag)
			{
			}

			// Token: 0x060011DE RID: 4574 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011DE")]
			[Address(RVA = "0x82CAC0", Offset = "0x82BEC0", VA = "0x1082CAC0")]
			private void SetFlag(RestrictionFlags flag)
			{
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60011DF")]
			[Address(RVA = "0x82CAF0", Offset = "0x82BEF0", VA = "0x1082CAF0")]
			static FacetsCompiler()
			{
			}

			// Token: 0x04000900 RID: 2304
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000900")]
			private DatatypeImplementation datatype;

			// Token: 0x04000901 RID: 2305
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000901")]
			private RestrictionFacets derivedRestriction;

			// Token: 0x04000902 RID: 2306
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000902")]
			private RestrictionFlags baseFlags;

			// Token: 0x04000903 RID: 2307
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000903")]
			private RestrictionFlags baseFixedFlags;

			// Token: 0x04000904 RID: 2308
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000904")]
			private RestrictionFlags validRestrictionFlags;

			// Token: 0x04000905 RID: 2309
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000905")]
			private XmlSchemaDatatype nonNegativeInt;

			// Token: 0x04000906 RID: 2310
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000906")]
			private XmlSchemaDatatype builtInType;

			// Token: 0x04000907 RID: 2311
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000907")]
			private XmlTypeCode builtInEnum;

			// Token: 0x04000908 RID: 2312
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000908")]
			private bool firstPattern;

			// Token: 0x04000909 RID: 2313
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000909")]
			private StringBuilder regStr;

			// Token: 0x0400090A RID: 2314
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400090A")]
			private XmlSchemaPatternFacet pattern_facet;

			// Token: 0x0400090B RID: 2315
			[Token(Token = "0x400090B")]
			private static readonly FacetsChecker.FacetsCompiler.Map[] c_map;

			// Token: 0x020001D1 RID: 465
			[Token(Token = "0x20001D1")]
			private struct Map
			{
				// Token: 0x060011E0 RID: 4576 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x60011E0")]
				[Address(RVA = "0x1CA460", Offset = "0x1C9860", VA = "0x101CA460")]
				internal Map(char m, string r)
				{
				}

				// Token: 0x0400090C RID: 2316
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400090C")]
				internal char match;

				// Token: 0x0400090D RID: 2317
				[FieldOffset(Offset = "0x4")]
				[Token(Token = "0x400090D")]
				internal string replacement;
			}
		}
	}
}
