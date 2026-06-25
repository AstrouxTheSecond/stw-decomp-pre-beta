using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D3 RID: 467
	[Token(Token = "0x20001D3")]
	internal class Numeric2FacetsChecker : FacetsChecker
	{
		// Token: 0x060011EB RID: 4587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011EB")]
		[Address(RVA = "0x1CCDB0", Offset = "0x1CC1B0", VA = "0x101CCDB0", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011EC")]
		[Address(RVA = "0x1CCE30", Offset = "0x1CC230", VA = "0x101CCE30", Slot = "11")]
		internal override Exception CheckValueFacets(double value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011ED")]
		[Address(RVA = "0x1CCD80", Offset = "0x1CC180", VA = "0x101CCD80", Slot = "12")]
		internal override Exception CheckValueFacets(float value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00008760 File Offset: 0x00006960
		[Token(Token = "0x60011EE")]
		[Address(RVA = "0x1CD150", Offset = "0x1CC550", VA = "0x101CD150", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00008778 File Offset: 0x00006978
		[Token(Token = "0x60011EF")]
		[Address(RVA = "0x1CD0B0", Offset = "0x1CC4B0", VA = "0x101CD0B0")]
		private bool MatchEnumeration(double value, ArrayList enumeration, XmlValueConverter valueConverter)
		{
			return default(bool);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011F0")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public Numeric2FacetsChecker()
		{
		}
	}
}
