using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000208 RID: 520
	[Token(Token = "0x2000208")]
	internal sealed class XdrValidator : BaseValidator
	{
		// Token: 0x06001471 RID: 5233 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001471")]
		[Address(RVA = "0x755610", Offset = "0x754A10", VA = "0x10755610")]
		internal XdrValidator(BaseValidator validator)
		{
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001472")]
		[Address(RVA = "0x7555A0", Offset = "0x7549A0", VA = "0x107555A0")]
		internal XdrValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling)
		{
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001473")]
		[Address(RVA = "0x7535B0", Offset = "0x7529B0", VA = "0x107535B0")]
		private void Init()
		{
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001474")]
		[Address(RVA = "0x7554D0", Offset = "0x7548D0", VA = "0x107554D0", Slot = "5")]
		public override void Validate()
		{
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001475")]
		[Address(RVA = "0x754820", Offset = "0x753C20", VA = "0x10754820")]
		private void ValidateElement()
		{
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001476")]
		[Address(RVA = "0x7546E0", Offset = "0x753AE0", VA = "0x107546E0")]
		private void ValidateChildElement()
		{
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x000093C0 File Offset: 0x000075C0
		[Token(Token = "0x1700057B")]
		private bool IsInlineSchemaStarted
		{
			[Token(Token = "0x6001477")]
			[Address(RVA = "0x51E540", Offset = "0x51D940", VA = "0x1051E540")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001478")]
		[Address(RVA = "0x753E40", Offset = "0x753240", VA = "0x10753E40")]
		private void ProcessInlineSchema()
		{
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001479")]
		[Address(RVA = "0x753D90", Offset = "0x753190", VA = "0x10753D90")]
		private void ProcessElement()
		{
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600147A")]
		[Address(RVA = "0x754B70", Offset = "0x753F70", VA = "0x10754B70")]
		private void ValidateEndElement()
		{
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600147B")]
		[Address(RVA = "0x754390", Offset = "0x753790", VA = "0x10754390")]
		private SchemaElementDecl ThoroughGetElementDecl()
		{
			return null;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600147C")]
		[Address(RVA = "0x7550B0", Offset = "0x7544B0", VA = "0x107550B0")]
		private void ValidateStartElement()
		{
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600147D")]
		[Address(RVA = "0x754DA0", Offset = "0x7541A0", VA = "0x10754DA0")]
		private void ValidateEndStartElement()
		{
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600147E")]
		[Address(RVA = "0x7536E0", Offset = "0x752AE0", VA = "0x107536E0")]
		private void LoadSchemaFromLocation(string uri)
		{
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600147F")]
		[Address(RVA = "0x753BE0", Offset = "0x752FE0", VA = "0x10753BE0")]
		private void LoadSchema(string uri)
		{
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x000093D8 File Offset: 0x000075D8
		[Token(Token = "0x1700057C")]
		private bool HasSchema
		{
			[Token(Token = "0x6001480")]
			[Address(RVA = "0x51E520", Offset = "0x51D920", VA = "0x1051E520")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x000093F0 File Offset: 0x000075F0
		[Token(Token = "0x1700057D")]
		public override bool PreserveWhitespace
		{
			[Token(Token = "0x6001481")]
			[Address(RVA = "0x51E550", Offset = "0x51D950", VA = "0x1051E550", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001482")]
		[Address(RVA = "0x754020", Offset = "0x753420", VA = "0x10754020")]
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name)
		{
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001483")]
		[Address(RVA = "0x753470", Offset = "0x752870", VA = "0x10753470", Slot = "6")]
		public override void CompleteValidation()
		{
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001484")]
		[Address(RVA = "0x752FA0", Offset = "0x7523A0", VA = "0x10752FA0")]
		private void CheckValue(string value, SchemaAttDef attdef)
		{
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001485")]
		[Address(RVA = "0x752B80", Offset = "0x751F80", VA = "0x10752B80")]
		public static void CheckDefaultValue(string value, SchemaAttDef attdef, SchemaInfo sinfo, XmlNamespaceManager nsManager, XmlNameTable NameTable, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNo, int linePos)
		{
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001486")]
		[Address(RVA = "0x752B10", Offset = "0x751F10", VA = "0x10752B10")]
		internal void AddID(string name, object node)
		{
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001487")]
		[Address(RVA = "0x51B3E0", Offset = "0x51A7E0", VA = "0x1051B3E0", Slot = "7")]
		public override object FindId(string name)
		{
			return null;
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001488")]
		[Address(RVA = "0x754240", Offset = "0x753640", VA = "0x10754240")]
		private void Push(XmlQualifiedName elementName)
		{
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001489")]
		[Address(RVA = "0x753D10", Offset = "0x753110", VA = "0x10753D10")]
		private void Pop()
		{
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600148A")]
		[Address(RVA = "0x752ED0", Offset = "0x7522D0", VA = "0x10752ED0")]
		private void CheckForwardRefs()
		{
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600148B")]
		[Address(RVA = "0x754320", Offset = "0x753720", VA = "0x10754320")]
		private XmlQualifiedName QualifiedName(string name, string ns)
		{
			return null;
		}

		// Token: 0x04000B60 RID: 2912
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B60")]
		private HWStack validationStack;

		// Token: 0x04000B61 RID: 2913
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000B61")]
		private Hashtable attPresence;

		// Token: 0x04000B62 RID: 2914
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B62")]
		private XmlQualifiedName name;

		// Token: 0x04000B63 RID: 2915
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000B63")]
		private XmlNamespaceManager nsManager;

		// Token: 0x04000B64 RID: 2916
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B64")]
		private bool isProcessContents;

		// Token: 0x04000B65 RID: 2917
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000B65")]
		private Hashtable IDs;

		// Token: 0x04000B66 RID: 2918
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B66")]
		private IdRefNode idRefListHead;

		// Token: 0x04000B67 RID: 2919
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000B67")]
		private Parser inlineSchemaParser;
	}
}
