using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000286 RID: 646
	[Token(Token = "0x2000286")]
	internal sealed class XsdValidator : BaseValidator
	{
		// Token: 0x060019F6 RID: 6646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019F6")]
		[Address(RVA = "0x51E4B0", Offset = "0x51D8B0", VA = "0x1051E4B0")]
		internal XsdValidator(BaseValidator validator)
		{
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019F7")]
		[Address(RVA = "0x51E4E0", Offset = "0x51D8E0", VA = "0x1051E4E0")]
		internal XsdValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling)
		{
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019F8")]
		[Address(RVA = "0x51B410", Offset = "0x51A810", VA = "0x1051B410")]
		private void Init()
		{
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019F9")]
		[Address(RVA = "0x51E360", Offset = "0x51D760", VA = "0x1051E360", Slot = "5")]
		public override void Validate()
		{
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019FA")]
		[Address(RVA = "0x51A170", Offset = "0x519570", VA = "0x1051A170", Slot = "6")]
		public override void CompleteValidation()
		{
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x0000AD88 File Offset: 0x00008F88
		[Token(Token = "0x170006D1")]
		private bool IsInlineSchemaStarted
		{
			[Token(Token = "0x60019FB")]
			[Address(RVA = "0x51E540", Offset = "0x51D940", VA = "0x1051E540")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019FC")]
		[Address(RVA = "0x51C3A0", Offset = "0x51B7A0", VA = "0x1051C3A0")]
		private void ProcessInlineSchema()
		{
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019FD")]
		[Address(RVA = "0x51D5A0", Offset = "0x51C9A0", VA = "0x1051D5A0")]
		private void ValidateElement()
		{
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019FE")]
		[Address(RVA = "0x51D3D0", Offset = "0x51C7D0", VA = "0x1051D3D0")]
		private object ValidateChildElement()
		{
			return null;
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019FF")]
		[Address(RVA = "0x51BD60", Offset = "0x51B160", VA = "0x1051BD60")]
		private void ProcessElement(object particle)
		{
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A00")]
		[Address(RVA = "0x51C830", Offset = "0x51BC30", VA = "0x1051C830")]
		private void ProcessXsiAttributes(out XmlQualifiedName xsiType, out string xsiNil)
		{
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A01")]
		[Address(RVA = "0x51D710", Offset = "0x51CB10", VA = "0x1051D710")]
		private void ValidateEndElement()
		{
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A02")]
		[Address(RVA = "0x51B340", Offset = "0x51A740", VA = "0x1051B340")]
		private SchemaElementDecl FastGetElementDecl(object particle)
		{
			return null;
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A03")]
		[Address(RVA = "0x51CFD0", Offset = "0x51C3D0", VA = "0x1051CFD0")]
		private SchemaElementDecl ThoroughGetElementDecl(SchemaElementDecl elementDecl, XmlQualifiedName xsiType, string xsiNil)
		{
			return null;
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A04")]
		[Address(RVA = "0x51DD90", Offset = "0x51D190", VA = "0x1051DD90")]
		private void ValidateStartElement()
		{
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A05")]
		[Address(RVA = "0x51D980", Offset = "0x51CD80", VA = "0x1051D980")]
		private void ValidateEndStartElement()
		{
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A06")]
		[Address(RVA = "0x51B6B0", Offset = "0x51AAB0", VA = "0x1051B6B0")]
		private void LoadSchemaFromLocation(string uri, string url)
		{
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A07")]
		[Address(RVA = "0x51BB60", Offset = "0x51AF60", VA = "0x1051BB60")]
		private void LoadSchema(string uri, string url)
		{
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		[Token(Token = "0x170006D2")]
		private bool HasSchema
		{
			[Token(Token = "0x6001A08")]
			[Address(RVA = "0x51E520", Offset = "0x51D920", VA = "0x1051E520")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		[Token(Token = "0x170006D3")]
		public override bool PreserveWhitespace
		{
			[Token(Token = "0x6001A09")]
			[Address(RVA = "0x51E550", Offset = "0x51D950", VA = "0x1051E550", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A0A")]
		[Address(RVA = "0x51C610", Offset = "0x51BA10", VA = "0x1051C610")]
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name)
		{
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A0B")]
		[Address(RVA = "0x51A240", Offset = "0x519640", VA = "0x1051A240")]
		private void CheckValue(string value, SchemaAttDef attdef)
		{
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A0C")]
		[Address(RVA = "0x519A70", Offset = "0x518E70", VA = "0x10519A70")]
		internal void AddID(string name, object node)
		{
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A0D")]
		[Address(RVA = "0x51B3E0", Offset = "0x51A7E0", VA = "0x1051B3E0", Slot = "7")]
		public override object FindId(string name)
		{
			return null;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x0000ADD0 File Offset: 0x00008FD0
		[Token(Token = "0x6001A0E")]
		[Address(RVA = "0x51B670", Offset = "0x51AA70", VA = "0x1051B670")]
		public bool IsXSDRoot(string localName, string ns)
		{
			return default(bool);
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A0F")]
		[Address(RVA = "0x51CED0", Offset = "0x51C2D0", VA = "0x1051CED0")]
		private void Push(XmlQualifiedName elementName)
		{
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A10")]
		[Address(RVA = "0x51BCC0", Offset = "0x51B0C0", VA = "0x1051BCC0")]
		private void Pop()
		{
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A11")]
		[Address(RVA = "0x51A170", Offset = "0x519570", VA = "0x1051A170")]
		private void CheckForwardRefs()
		{
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A12")]
		[Address(RVA = "0x51DD50", Offset = "0x51D150", VA = "0x1051DD50")]
		private void ValidateStartElementIdentityConstraints()
		{
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		[Token(Token = "0x170006D4")]
		private bool HasIdentityConstraints
		{
			[Token(Token = "0x6001A13")]
			[Address(RVA = "0x51E510", Offset = "0x51D910", VA = "0x1051E510")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A14")]
		[Address(RVA = "0x519AE0", Offset = "0x518EE0", VA = "0x10519AE0")]
		private void AddIdentityConstraints()
		{
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A15")]
		[Address(RVA = "0x51A630", Offset = "0x519A30", VA = "0x1051A630")]
		private void ElementIdentityConstraints()
		{
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A16")]
		[Address(RVA = "0x519F20", Offset = "0x519320", VA = "0x10519F20")]
		private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, SchemaAttDef attdef)
		{
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A17")]
		[Address(RVA = "0x51D370", Offset = "0x51C770", VA = "0x1051D370")]
		private object UnWrapUnion(object typedValue)
		{
			return null;
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A18")]
		[Address(RVA = "0x51A920", Offset = "0x519D20", VA = "0x1051A920")]
		private void EndElementIdentityConstraints()
		{
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A19")]
		[Address(RVA = "0x51E430", Offset = "0x51D830", VA = "0x1051E430")]
		static XsdValidator()
		{
		}

		// Token: 0x04000E58 RID: 3672
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000E58")]
		private int startIDConstraint;

		// Token: 0x04000E59 RID: 3673
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000E59")]
		private HWStack validationStack;

		// Token: 0x04000E5A RID: 3674
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000E5A")]
		private Hashtable attPresence;

		// Token: 0x04000E5B RID: 3675
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000E5B")]
		private XmlNamespaceManager nsManager;

		// Token: 0x04000E5C RID: 3676
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000E5C")]
		private bool bManageNamespaces;

		// Token: 0x04000E5D RID: 3677
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000E5D")]
		private Hashtable IDs;

		// Token: 0x04000E5E RID: 3678
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000E5E")]
		private IdRefNode idRefListHead;

		// Token: 0x04000E5F RID: 3679
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000E5F")]
		private Parser inlineSchemaParser;

		// Token: 0x04000E60 RID: 3680
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000E60")]
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000E61 RID: 3681
		[Token(Token = "0x4000E61")]
		private static readonly XmlSchemaDatatype dtCDATA;

		// Token: 0x04000E62 RID: 3682
		[Token(Token = "0x4000E62")]
		private static readonly XmlSchemaDatatype dtQName;

		// Token: 0x04000E63 RID: 3683
		[Token(Token = "0x4000E63")]
		private static readonly XmlSchemaDatatype dtStringArray;

		// Token: 0x04000E64 RID: 3684
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000E64")]
		private string NsXmlNs;

		// Token: 0x04000E65 RID: 3685
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000E65")]
		private string NsXs;

		// Token: 0x04000E66 RID: 3686
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000E66")]
		private string NsXsi;

		// Token: 0x04000E67 RID: 3687
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000E67")]
		private string XsiType;

		// Token: 0x04000E68 RID: 3688
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000E68")]
		private string XsiNil;

		// Token: 0x04000E69 RID: 3689
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000E69")]
		private string XsiSchemaLocation;

		// Token: 0x04000E6A RID: 3690
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000E6A")]
		private string XsiNoNamespaceSchemaLocation;

		// Token: 0x04000E6B RID: 3691
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000E6B")]
		private string XsdSchema;
	}
}
