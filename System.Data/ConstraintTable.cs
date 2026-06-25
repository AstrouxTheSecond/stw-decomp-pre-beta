using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	internal sealed class ConstraintTable
	{
		// Token: 0x0600072F RID: 1839 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public ConstraintTable(DataTable t, XmlSchemaIdentityConstraint c)
		{
		}

		// Token: 0x040002B8 RID: 696
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002B8")]
		public DataTable table;

		// Token: 0x040002B9 RID: 697
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002B9")]
		public XmlSchemaIdentityConstraint constraint;
	}
}
