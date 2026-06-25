using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D5 RID: 469
	[Token(Token = "0x20001D5")]
	internal class DateTimeFacetsChecker : FacetsChecker
	{
		// Token: 0x060011F6 RID: 4598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011F6")]
		[Address(RVA = "0x8261F0", Offset = "0x8255F0", VA = "0x108261F0", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011F7")]
		[Address(RVA = "0x825E50", Offset = "0x825250", VA = "0x10825E50", Slot = "10")]
		internal override Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x000087C0 File Offset: 0x000069C0
		[Token(Token = "0x60011F8")]
		[Address(RVA = "0x826360", Offset = "0x825760", VA = "0x10826360", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000087D8 File Offset: 0x000069D8
		[Token(Token = "0x60011F9")]
		[Address(RVA = "0x826250", Offset = "0x825650", VA = "0x10826250")]
		private bool MatchEnumeration(DateTime value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011FA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DateTimeFacetsChecker()
		{
		}
	}
}
