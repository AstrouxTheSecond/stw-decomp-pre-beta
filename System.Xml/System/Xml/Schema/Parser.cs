using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E3 RID: 483
	[Token(Token = "0x20001E3")]
	internal sealed class Parser
	{
		// Token: 0x0600124E RID: 4686 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600124E")]
		[Address(RVA = "0x1CE8F0", Offset = "0x1CDCF0", VA = "0x101CE8F0")]
		public Parser(SchemaType schemaType, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler)
		{
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00008988 File Offset: 0x00006B88
		[Token(Token = "0x600124F")]
		[Address(RVA = "0x1CE2C0", Offset = "0x1CD6C0", VA = "0x101CE2C0")]
		public SchemaType Parse(XmlReader reader, string targetNamespace)
		{
			return SchemaType.None;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001250")]
		[Address(RVA = "0x1CE570", Offset = "0x1CD970", VA = "0x101CE570")]
		public void StartParsing(XmlReader reader, string targetNamespace)
		{
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000089A0 File Offset: 0x00006BA0
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x1CD1D0", Offset = "0x1CC5D0", VA = "0x101CD1D0")]
		private bool CheckSchemaRoot(SchemaType rootType, out string code)
		{
			return default(bool);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000089B8 File Offset: 0x00006BB8
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		public SchemaType FinishParsing()
		{
			return SchemaType.None;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000515")]
		public XmlSchema XmlSchema
		{
			[Token(Token = "0x6001253")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000516")]
		internal XmlResolver XmlResolver
		{
			[Token(Token = "0x6001254")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000517")]
		public SchemaInfo XdrSchema
		{
			[Token(Token = "0x6001255")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000089D0 File Offset: 0x00006BD0
		[Token(Token = "0x6001256")]
		[Address(RVA = "0x1CDB10", Offset = "0x1CCF10", VA = "0x101CDB10")]
		public bool ParseReaderNode()
		{
			return default(bool);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001257")]
		[Address(RVA = "0x1CE320", Offset = "0x1CD720", VA = "0x101CE320")]
		private void ProcessAppInfoDocMarkup(bool root)
		{
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001258")]
		[Address(RVA = "0x1CD4C0", Offset = "0x1CC8C0", VA = "0x101CD4C0")]
		private XmlElement LoadElementNode(bool root)
		{
			return null;
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001259")]
		[Address(RVA = "0x1CD270", Offset = "0x1CC670", VA = "0x101CD270")]
		private XmlAttribute CreateXmlNsAttribute(string prefix, string value)
		{
			return null;
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600125A")]
		[Address(RVA = "0x1CD360", Offset = "0x1CC760", VA = "0x101CD360")]
		private XmlAttribute LoadAttributeNode()
		{
			return null;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600125B")]
		[Address(RVA = "0x1CD920", Offset = "0x1CCD20", VA = "0x101CD920")]
		private XmlEntityReference LoadEntityReferenceInAttribute()
		{
			return null;
		}

		// Token: 0x0400093A RID: 2362
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400093A")]
		private SchemaType schemaType;

		// Token: 0x0400093B RID: 2363
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400093B")]
		private XmlNameTable nameTable;

		// Token: 0x0400093C RID: 2364
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400093C")]
		private SchemaNames schemaNames;

		// Token: 0x0400093D RID: 2365
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400093D")]
		private ValidationEventHandler eventHandler;

		// Token: 0x0400093E RID: 2366
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400093E")]
		private XmlNamespaceManager namespaceManager;

		// Token: 0x0400093F RID: 2367
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400093F")]
		private XmlReader reader;

		// Token: 0x04000940 RID: 2368
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000940")]
		private PositionInfo positionInfo;

		// Token: 0x04000941 RID: 2369
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000941")]
		private bool isProcessNamespaces;

		// Token: 0x04000942 RID: 2370
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000942")]
		private int schemaXmlDepth;

		// Token: 0x04000943 RID: 2371
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000943")]
		private int markupDepth;

		// Token: 0x04000944 RID: 2372
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000944")]
		private SchemaBuilder builder;

		// Token: 0x04000945 RID: 2373
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000945")]
		private XmlSchema schema;

		// Token: 0x04000946 RID: 2374
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000946")]
		private SchemaInfo xdrSchema;

		// Token: 0x04000947 RID: 2375
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000947")]
		private XmlResolver xmlResolver;

		// Token: 0x04000948 RID: 2376
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000948")]
		private XmlDocument dummyDocument;

		// Token: 0x04000949 RID: 2377
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000949")]
		private bool processMarkup;

		// Token: 0x0400094A RID: 2378
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400094A")]
		private XmlNode parentNode;

		// Token: 0x0400094B RID: 2379
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400094B")]
		private XmlNamespaceManager annotationNSManager;

		// Token: 0x0400094C RID: 2380
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400094C")]
		private string xmlns;

		// Token: 0x0400094D RID: 2381
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400094D")]
		private XmlCharType xmlCharType;
	}
}
