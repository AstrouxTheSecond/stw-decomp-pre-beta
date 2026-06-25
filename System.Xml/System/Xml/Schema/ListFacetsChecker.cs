using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001DA RID: 474
	[Token(Token = "0x20001DA")]
	internal class ListFacetsChecker : FacetsChecker
	{
		// Token: 0x0600120E RID: 4622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600120E")]
		[Address(RVA = "0x1CA1D0", Offset = "0x1C95D0", VA = "0x101CA1D0", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00008880 File Offset: 0x00006A80
		[Token(Token = "0x600120F")]
		[Address(RVA = "0x1CA390", Offset = "0x1C9790", VA = "0x101CA390", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001210")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ListFacetsChecker()
		{
		}
	}
}
