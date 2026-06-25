using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E5 RID: 485
	[Token(Token = "0x20001E5")]
	internal class RedefineEntry
	{
		// Token: 0x0600125C RID: 4700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600125C")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public RedefineEntry(XmlSchemaRedefine external, XmlSchema schema)
		{
		}

		// Token: 0x04000953 RID: 2387
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000953")]
		internal XmlSchemaRedefine redefine;

		// Token: 0x04000954 RID: 2388
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000954")]
		internal XmlSchema schemaToUpdate;
	}
}
