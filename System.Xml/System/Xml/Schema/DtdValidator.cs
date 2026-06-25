using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001CD RID: 461
	[Token(Token = "0x20001CD")]
	internal sealed class DtdValidator : BaseValidator
	{
		// Token: 0x0600119A RID: 4506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600119A")]
		[Address(RVA = "0x828EA0", Offset = "0x8282A0", VA = "0x10828EA0")]
		internal DtdValidator(XmlValidatingReaderImpl reader, IValidationEventHandling eventHandling, bool processIdentityConstraints)
		{
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600119B")]
		[Address(RVA = "0x8275C0", Offset = "0x8269C0", VA = "0x108275C0")]
		private void Init()
		{
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600119C")]
		[Address(RVA = "0x828A40", Offset = "0x827E40", VA = "0x10828A40", Slot = "5")]
		public override void Validate()
		{
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000086A0 File Offset: 0x000068A0
		[Token(Token = "0x600119D")]
		[Address(RVA = "0x827690", Offset = "0x826A90", VA = "0x10827690")]
		private bool MeetsStandAloneConstraint()
		{
			return default(bool);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600119E")]
		[Address(RVA = "0x8285B0", Offset = "0x8279B0", VA = "0x108285B0")]
		private void ValidatePIComment()
		{
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600119F")]
		[Address(RVA = "0x827F10", Offset = "0x827310", VA = "0x10827F10")]
		private void ValidateElement()
		{
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A0")]
		[Address(RVA = "0x827DD0", Offset = "0x8271D0", VA = "0x10827DD0")]
		private void ValidateChildElement()
		{
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A1")]
		[Address(RVA = "0x828640", Offset = "0x827A40", VA = "0x10828640")]
		private void ValidateStartElement()
		{
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A2")]
		[Address(RVA = "0x8283F0", Offset = "0x8277F0", VA = "0x108283F0")]
		private void ValidateEndStartElement()
		{
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A3")]
		[Address(RVA = "0x827790", Offset = "0x826B90", VA = "0x10827790")]
		private void ProcessElement()
		{
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A4")]
		[Address(RVA = "0x827260", Offset = "0x826660", VA = "0x10827260", Slot = "6")]
		public override void CompleteValidation()
		{
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A5")]
		[Address(RVA = "0x828250", Offset = "0x827650", VA = "0x10828250")]
		private void ValidateEndElement()
		{
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x000086B8 File Offset: 0x000068B8
		[Token(Token = "0x17000507")]
		public override bool PreserveWhitespace
		{
			[Token(Token = "0x60011A6")]
			[Address(RVA = "0x828FD0", Offset = "0x8283D0", VA = "0x10828FD0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A7")]
		[Address(RVA = "0x827890", Offset = "0x826C90", VA = "0x10827890")]
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name)
		{
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A8")]
		[Address(RVA = "0x826DF0", Offset = "0x8261F0", VA = "0x10826DF0")]
		private void CheckValue(string value, SchemaAttDef attdef)
		{
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0x8269F0", Offset = "0x825DF0", VA = "0x108269F0")]
		internal void AddID(string name, object node)
		{
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011AA")]
		[Address(RVA = "0x827370", Offset = "0x826770", VA = "0x10827370", Slot = "7")]
		public override object FindId(string name)
		{
			return null;
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000086D0 File Offset: 0x000068D0
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0x8273A0", Offset = "0x8267A0", VA = "0x108273A0")]
		private bool GenEntity(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011AC")]
		[Address(RVA = "0x827510", Offset = "0x826910", VA = "0x10827510")]
		private SchemaEntity GetEntity(XmlQualifiedName qname, bool fParameterEntity)
		{
			return null;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011AD")]
		[Address(RVA = "0x826D20", Offset = "0x826120", VA = "0x10826D20")]
		private void CheckForwardRefs()
		{
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011AE")]
		[Address(RVA = "0x827A90", Offset = "0x826E90", VA = "0x10827A90")]
		private void Push(XmlQualifiedName elementName)
		{
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x000086E8 File Offset: 0x000068E8
		[Token(Token = "0x60011AF")]
		[Address(RVA = "0x827710", Offset = "0x826B10", VA = "0x10827710")]
		private bool Pop()
		{
			return default(bool);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011B0")]
		[Address(RVA = "0x827B70", Offset = "0x826F70", VA = "0x10827B70")]
		public static void SetDefaultTypedValue(SchemaAttDef attdef, IDtdParserAdapter readerAdapter)
		{
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60011B1")]
		[Address(RVA = "0x826A60", Offset = "0x825E60", VA = "0x10826A60")]
		public static void CheckDefaultValue(SchemaAttDef attdef, SchemaInfo sinfo, IValidationEventHandling eventHandling, string baseUriStr)
		{
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60011B2")]
		[Address(RVA = "0x828E50", Offset = "0x828250", VA = "0x10828E50")]
		static DtdValidator()
		{
		}

		// Token: 0x040008F9 RID: 2297
		[Token(Token = "0x40008F9")]
		private static DtdValidator.NamespaceManager namespaceManager;

		// Token: 0x040008FA RID: 2298
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40008FA")]
		private HWStack validationStack;

		// Token: 0x040008FB RID: 2299
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40008FB")]
		private Hashtable attPresence;

		// Token: 0x040008FC RID: 2300
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40008FC")]
		private XmlQualifiedName name;

		// Token: 0x040008FD RID: 2301
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40008FD")]
		private Hashtable IDs;

		// Token: 0x040008FE RID: 2302
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40008FE")]
		private IdRefNode idRefListHead;

		// Token: 0x040008FF RID: 2303
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40008FF")]
		private bool processIdentityConstraints;

		// Token: 0x020001CE RID: 462
		[Token(Token = "0x20001CE")]
		private class NamespaceManager : XmlNamespaceManager
		{
			// Token: 0x060011B3 RID: 4531 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011B3")]
			[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "15")]
			public override string LookupNamespace(string prefix)
			{
				return null;
			}

			// Token: 0x060011B4 RID: 4532 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60011B4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NamespaceManager()
			{
			}
		}
	}
}
