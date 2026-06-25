using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001D9 RID: 473
	[Token(Token = "0x20001D9")]
	internal class BinaryFacetsChecker : FacetsChecker
	{
		// Token: 0x06001209 RID: 4617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001209")]
		[Address(RVA = "0x3BDD20", Offset = "0x3BD120", VA = "0x103BDD20", Slot = "5")]
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600120A")]
		[Address(RVA = "0x3BDD90", Offset = "0x3BD190", VA = "0x103BDD90", Slot = "14")]
		internal override Exception CheckValueFacets(byte[] value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00008850 File Offset: 0x00006A50
		[Token(Token = "0x600120B")]
		[Address(RVA = "0x3BDF00", Offset = "0x3BD300", VA = "0x103BDF00", Slot = "17")]
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00008868 File Offset: 0x00006A68
		[Token(Token = "0x600120C")]
		[Address(RVA = "0x3BDF70", Offset = "0x3BD370", VA = "0x103BDF70")]
		private bool MatchEnumeration(byte[] value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600120D")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public BinaryFacetsChecker()
		{
		}
	}
}
