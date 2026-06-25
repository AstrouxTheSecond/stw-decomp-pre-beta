using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D4 RID: 468
	[Token(Token = "0x20001D4")]
	internal class DurationFacetsChecker : FacetsChecker
	{
		// Token: 0x060011F1 RID: 4593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011F1")]
		[Address(RVA = "0x829010", Offset = "0x828410", VA = "0x10829010", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011F2")]
		[Address(RVA = "0x8290F0", Offset = "0x8284F0", VA = "0x108290F0", Slot = "15")]
		internal override Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00008790 File Offset: 0x00006990
		[Token(Token = "0x60011F3")]
		[Address(RVA = "0x829410", Offset = "0x828810", VA = "0x10829410", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x000087A8 File Offset: 0x000069A8
		[Token(Token = "0x60011F4")]
		[Address(RVA = "0x829480", Offset = "0x828880", VA = "0x10829480")]
		private bool MatchEnumeration(TimeSpan value, ArrayList enumeration)
		{
			return default(bool);
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011F5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DurationFacetsChecker()
		{
		}
	}
}
