using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000218 RID: 536
	[Token(Token = "0x2000218")]
	internal sealed class XmlSchemaCollectionNode
	{
		// Token: 0x170005D9 RID: 1497
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005D9")]
		internal string NamespaceURI
		{
			[Token(Token = "0x6001552")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005DA")]
		internal SchemaInfo SchemaInfo
		{
			[Token(Token = "0x6001553")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001554")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005DB")]
		internal XmlSchema Schema
		{
			[Token(Token = "0x6001555")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001556")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001557")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaCollectionNode()
		{
		}

		// Token: 0x04000BBE RID: 3006
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BBE")]
		private string namespaceUri;

		// Token: 0x04000BBF RID: 3007
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000BBF")]
		private SchemaInfo schemaInfo;

		// Token: 0x04000BC0 RID: 3008
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BC0")]
		private XmlSchema schema;
	}
}
