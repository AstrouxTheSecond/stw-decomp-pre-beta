using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the root class for the Xml schema object model hierarchy and serves as a base class for classes such as the <see cref="T:System.Xml.Schema.XmlSchema" /> class.</summary>
	// Token: 0x02000245 RID: 581
	[Token(Token = "0x2000245")]
	public abstract class XmlSchemaObject
	{
		/// <summary>Gets or sets the line number in the file to which the <see langword="schema" /> element refers.</summary>
		/// <returns>The line number.</returns>
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x00009A80 File Offset: 0x00007C80
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000657")]
		[XmlIgnore]
		public int LineNumber
		{
			[Token(Token = "0x6001687")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001688")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the line position in the file to which the <see langword="schema" /> element refers.</summary>
		/// <returns>The line position.</returns>
		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x00009A98 File Offset: 0x00007C98
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000658")]
		[XmlIgnore]
		public int LinePosition
		{
			[Token(Token = "0x6001689")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600168A")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Gets or sets the source location for the file that loaded the schema.</summary>
		/// <returns>The source location (URI) for the file.</returns>
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000659")]
		[XmlIgnore]
		public string SourceUri
		{
			[Token(Token = "0x600168B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600168C")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the parent of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</summary>
		/// <returns>The parent <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600168E RID: 5774 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065A")]
		[XmlIgnore]
		public XmlSchemaObject Parent
		{
			[Token(Token = "0x600168D")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x600168E")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> to use with this schema object.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> property for the schema object.</returns>
		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001690 RID: 5776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065B")]
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			[Token(Token = "0x600168F")]
			[Address(RVA = "0x4B2200", Offset = "0x4B1600", VA = "0x104B2200")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001690")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001691")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		internal virtual void OnAdd(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001692")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		internal virtual void OnRemove(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001693")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		internal virtual void OnClear(XmlSchemaObjectCollection container)
		{
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065C")]
		[XmlIgnore]
		internal virtual string IdAttribute
		{
			[Token(Token = "0x6001694")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001695")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001696")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001697")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		internal virtual void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065D")]
		[XmlIgnore]
		internal virtual string NameAttribute
		{
			[Token(Token = "0x6001698")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001699")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x00009AB0 File Offset: 0x00007CB0
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700065E")]
		[XmlIgnore]
		internal bool IsProcessing
		{
			[Token(Token = "0x600169A")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600169B")]
			[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
			set
			{
			}
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600169C")]
		[Address(RVA = "0x4B2190", Offset = "0x4B1590", VA = "0x104B2190", Slot = "13")]
		internal virtual XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaObject" /> class.</summary>
		// Token: 0x0600169D RID: 5789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600169D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlSchemaObject()
		{
		}

		// Token: 0x04000C49 RID: 3145
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C49")]
		private int lineNum;

		// Token: 0x04000C4A RID: 3146
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C4A")]
		private int linePos;

		// Token: 0x04000C4B RID: 3147
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C4B")]
		private string sourceUri;

		// Token: 0x04000C4C RID: 3148
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C4C")]
		private XmlSerializerNamespaces namespaces;

		// Token: 0x04000C4D RID: 3149
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C4D")]
		private XmlSchemaObject parent;

		// Token: 0x04000C4E RID: 3150
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C4E")]
		private bool isProcessing;
	}
}
