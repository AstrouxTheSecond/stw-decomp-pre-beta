using System;
using System.Collections;
using System.Text.RegularExpressions;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D6 RID: 470
	[Token(Token = "0x20001D6")]
	internal class StringFacetsChecker : FacetsChecker
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000508")]
		private static Regex LanguagePattern
		{
			[Token(Token = "0x60011FB")]
			[Address(RVA = "0x3A5F50", Offset = "0x3A5350", VA = "0x103A5F50")]
			get
			{
				return null;
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011FC")]
		[Address(RVA = "0x3A5D10", Offset = "0x3A5110", VA = "0x103A5D10", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011FD")]
		[Address(RVA = "0x3A5B20", Offset = "0x3A4F20", VA = "0x103A5B20", Slot = "13")]
		internal override Exception CheckValueFacets(string value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011FE")]
		[Address(RVA = "0x3A5B40", Offset = "0x3A4F40", VA = "0x103A5B40")]
		internal Exception CheckValueFacets(string value, XmlSchemaDatatype datatype, bool verifyUri)
		{
			return null;
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x000087F0 File Offset: 0x000069F0
		[Token(Token = "0x60011FF")]
		[Address(RVA = "0x3A5EF0", Offset = "0x3A52F0", VA = "0x103A5EF0", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00008808 File Offset: 0x00006A08
		[Token(Token = "0x6001200")]
		[Address(RVA = "0x3A5D70", Offset = "0x3A5170", VA = "0x103A5D70")]
		private bool MatchEnumeration(string value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001201")]
		[Address(RVA = "0x3A5870", Offset = "0x3A4C70", VA = "0x103A5870")]
		private Exception CheckBuiltInFacets(string s, XmlTypeCode typeCode, bool verifyUri)
		{
			return null;
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001202")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public StringFacetsChecker()
		{
		}

		// Token: 0x04000911 RID: 2321
		[Token(Token = "0x4000911")]
		private static Regex languagePattern;
	}
}
