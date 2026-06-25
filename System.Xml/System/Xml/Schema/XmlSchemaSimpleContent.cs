using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="simpleContent" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class is for simple and complex types with simple content model.</summary>
	// Token: 0x02000254 RID: 596
	[Token(Token = "0x2000254")]
	public class XmlSchemaSimpleContent : XmlSchemaContentModel
	{
		/// <summary>Gets one of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleContentRestriction" /> or <see cref="T:System.Xml.Schema.XmlSchemaSimpleContentExtension" />.</summary>
		/// <returns>The content contained within the <see langword="XmlSchemaSimpleContentRestriction" /> or <see langword="XmlSchemaSimpleContentExtension" /> class.</returns>
		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001718 RID: 5912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000686")]
		public override XmlSchemaContent Content
		{
			[Token(Token = "0x6001717")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001718")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleContent" /> class.</summary>
		// Token: 0x06001719 RID: 5913 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001719")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public XmlSchemaSimpleContent()
		{
		}

		// Token: 0x04000C82 RID: 3202
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C82")]
		private XmlSchemaContent content;
	}
}
