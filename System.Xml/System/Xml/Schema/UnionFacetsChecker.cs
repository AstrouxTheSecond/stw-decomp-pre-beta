using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001DB RID: 475
	[Token(Token = "0x20001DB")]
	internal class UnionFacetsChecker : FacetsChecker
	{
		// Token: 0x06001211 RID: 4625 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001211")]
		[Address(RVA = "0x3A7540", Offset = "0x3A6940", VA = "0x103A7540", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00008898 File Offset: 0x00006A98
		[Token(Token = "0x6001212")]
		[Address(RVA = "0x1CA390", Offset = "0x1C9790", VA = "0x101CA390", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001213")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public UnionFacetsChecker()
		{
		}
	}
}
