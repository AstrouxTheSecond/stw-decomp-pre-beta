using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D7 RID: 471
	[Token(Token = "0x20001D7")]
	internal class QNameFacetsChecker : FacetsChecker
	{
		// Token: 0x06001203 RID: 4611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001203")]
		[Address(RVA = "0x1DC020", Offset = "0x1DB420", VA = "0x101DC020", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001204")]
		[Address(RVA = "0x1DBE90", Offset = "0x1DB290", VA = "0x101DBE90", Slot = "16")]
		internal override Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00008820 File Offset: 0x00006A20
		[Token(Token = "0x6001205")]
		[Address(RVA = "0x1DC200", Offset = "0x1DB600", VA = "0x101DC200", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00008838 File Offset: 0x00006A38
		[Token(Token = "0x6001206")]
		[Address(RVA = "0x1DC110", Offset = "0x1DB510", VA = "0x101DC110")]
		private bool MatchEnumeration(XmlQualifiedName value, ArrayList enumeration)
		{
			return default(bool);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001207")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public QNameFacetsChecker()
		{
		}
	}
}
