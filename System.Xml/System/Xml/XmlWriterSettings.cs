using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Specifies a set of features to support on the <see cref="T:System.Xml.XmlWriter" /> object created by the <see cref="Overload:System.Xml.XmlWriter.Create" /> method.</summary>
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x200009D")]
	public sealed class XmlWriterSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlWriterSettings" /> class.</summary>
		// Token: 0x0600073C RID: 1852 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600073C")]
		[Address(RVA = "0x689000", Offset = "0x688400", VA = "0x10689000")]
		public XmlWriterSettings()
		{
		}

		/// <summary>Gets or sets a value that indicates whether asynchronous <see cref="T:System.Xml.XmlWriter" /> methods can be used on a particular <see cref="T:System.Xml.XmlWriter" /> instance.</summary>
		/// <returns>
		///     <see langword="true" /> if asynchronous methods can be used; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x170001B6")]
		public bool Async
		{
			[Token(Token = "0x600073D")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the type of text encoding to use.</summary>
		/// <returns>The text encoding to use. The default is <see langword="Encoding.UTF8" />.</returns>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B7")]
		public Encoding Encoding
		{
			[Token(Token = "0x600073E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating whether to omit an XML declaration.</summary>
		/// <returns>
		///     <see langword="true" /> to omit the XML declaration; otherwise, <see langword="false" />. The default is <see langword="false" />, an XML declaration is written.</returns>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000048C0 File Offset: 0x00002AC0
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001B8")]
		public bool OmitXmlDeclaration
		{
			[Token(Token = "0x600073F")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000740")]
			[Address(RVA = "0x6892B0", Offset = "0x6886B0", VA = "0x106892B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether to normalize line breaks in the output.</summary>
		/// <returns>One of the <see cref="T:System.Xml.NewLineHandling" /> values. The default is <see cref="F:System.Xml.NewLineHandling.Replace" />.</returns>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x170001B9")]
		public NewLineHandling NewLineHandling
		{
			[Token(Token = "0x6000741")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return NewLineHandling.Replace;
			}
		}

		/// <summary>Gets or sets the character string to use for line breaks.</summary>
		/// <returns>The character string to use for line breaks. This can be set to any string value. However, to ensure valid XML, you should specify only valid white space characters, such as space characters, tabs, carriage returns, or line feeds. The default is \r\n (carriage return, new line).</returns>
		/// <exception cref="T:System.ArgumentNullException">The value assigned to the <see cref="P:System.Xml.XmlWriterSettings.NewLineChars" /> is <see langword="null" />.</exception>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BA")]
		public string NewLineChars
		{
			[Token(Token = "0x6000742")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating whether to indent elements.</summary>
		/// <returns>
		///     <see langword="true" /> to write individual elements on new lines and indent; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000048F0 File Offset: 0x00002AF0
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001BB")]
		public bool Indent
		{
			[Token(Token = "0x6000743")]
			[Address(RVA = "0x689110", Offset = "0x688510", VA = "0x10689110")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000744")]
			[Address(RVA = "0x6891F0", Offset = "0x6885F0", VA = "0x106891F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the character string to use when indenting. This setting is used when the <see cref="P:System.Xml.XmlWriterSettings.Indent" /> property is set to <see langword="true" />.</summary>
		/// <returns>The character string to use when indenting. This can be set to any string value. However, to ensure valid XML, you should specify only valid white space characters, such as space characters, tabs, carriage returns, or line feeds. The default is two spaces.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value assigned to the <see cref="P:System.Xml.XmlWriterSettings.IndentChars" /> is <see langword="null" />.</exception>
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001BC")]
		public string IndentChars
		{
			[Token(Token = "0x6000745")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating whether to write attributes on a new line.</summary>
		/// <returns>
		///     <see langword="true" /> to write attributes on individual lines; otherwise, <see langword="false" />. The default is <see langword="false" />.This setting has no effect when the <see cref="P:System.Xml.XmlWriterSettings.Indent" /> property value is <see langword="false" />.When <see cref="P:System.Xml.XmlWriterSettings.NewLineOnAttributes" /> is set to <see langword="true" />, each attribute is pre-pended with a new line and one extra level of indentation.</returns>
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00004908 File Offset: 0x00002B08
		[Token(Token = "0x170001BD")]
		public bool NewLineOnAttributes
		{
			[Token(Token = "0x6000746")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.XmlWriter" /> should also close the underlying stream or <see cref="T:System.IO.TextWriter" /> when the <see cref="M:System.Xml.XmlWriter.Close" /> method is called.</summary>
		/// <returns>
		///     <see langword="true" /> to also close the underlying stream or <see cref="T:System.IO.TextWriter" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x00004920 File Offset: 0x00002B20
		[Token(Token = "0x170001BE")]
		public bool CloseOutput
		{
			[Token(Token = "0x6000747")]
			[Address(RVA = "0x2AA7F0", Offset = "0x2A9BF0", VA = "0x102AA7F0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the level of conformance that the XML writer checks the XML output for.</summary>
		/// <returns>One of the enumeration values that specifies the level of conformance (document, fragment, or automatic detection). The default is <see cref="F:System.Xml.ConformanceLevel.Document" />.</returns>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00004938 File Offset: 0x00002B38
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001BF")]
		public ConformanceLevel ConformanceLevel
		{
			[Token(Token = "0x6000748")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return ConformanceLevel.Auto;
			}
			[Token(Token = "0x6000749")]
			[Address(RVA = "0x689180", Offset = "0x688580", VA = "0x10689180")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that indicates whether the XML writer should check to ensure that all characters in the document conform to the "2.2 Characters" section of the W3C XML 1.0 Recommendation.</summary>
		/// <returns>
		///     <see langword="true" /> to do character checking; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00004950 File Offset: 0x00002B50
		[Token(Token = "0x170001C0")]
		public bool CheckCharacters
		{
			[Token(Token = "0x600074A")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> should remove duplicate namespace declarations when writing XML content. The default behavior is for the writer to output all namespace declarations that are present in the writer's namespace resolver.</summary>
		/// <returns>The <see cref="T:System.Xml.NamespaceHandling" /> enumeration used to specify whether to remove duplicate namespace declarations in the <see cref="T:System.Xml.XmlWriter" />.</returns>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00004968 File Offset: 0x00002B68
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001C1")]
		public NamespaceHandling NamespaceHandling
		{
			[Token(Token = "0x600074B")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return NamespaceHandling.Default;
			}
			[Token(Token = "0x600074C")]
			[Address(RVA = "0x689240", Offset = "0x688640", VA = "0x10689240")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> will add closing tags to all unclosed element tags when the <see cref="M:System.Xml.XmlWriter.Close" /> method is called.</summary>
		/// <returns>
		///     <see langword="true" /> if all unclosed element tags will be closed out; otherwise, <see langword="false" />. The default value is <see langword="true" />. </returns>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00004980 File Offset: 0x00002B80
		[Token(Token = "0x170001C2")]
		public bool WriteEndDocumentOnClose
		{
			[Token(Token = "0x600074D")]
			[Address(RVA = "0x4A45E0", Offset = "0x4A39E0", VA = "0x104A45E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the method used to serialize the <see cref="T:System.Xml.XmlWriter" /> output.</summary>
		/// <returns>One of the <see cref="T:System.Xml.XmlOutputMethod" /> values. The default is <see cref="F:System.Xml.XmlOutputMethod.Xml" />.</returns>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00004998 File Offset: 0x00002B98
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001C3")]
		public XmlOutputMethod OutputMethod
		{
			[Token(Token = "0x600074E")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return XmlOutputMethod.Xml;
			}
			[Token(Token = "0x600074F")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			internal set
			{
			}
		}

		/// <summary>Creates a copy of the <see cref="T:System.Xml.XmlWriterSettings" /> instance.</summary>
		/// <returns>The cloned <see cref="T:System.Xml.XmlWriterSettings" /> object.</returns>
		// Token: 0x06000750 RID: 1872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000750")]
		[Address(RVA = "0x688920", Offset = "0x687D20", VA = "0x10688920")]
		public XmlWriterSettings Clone()
		{
			return null;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C4")]
		internal List<XmlQualifiedName> CDataSectionElements
		{
			[Token(Token = "0x6000751")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> does not escape URI attributes.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.XmlWriter" /> do not escape URI attributes; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x000049B0 File Offset: 0x00002BB0
		[Token(Token = "0x170001C5")]
		public bool DoNotEscapeUriAttributes
		{
			[Token(Token = "0x6000752")]
			[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x000049C8 File Offset: 0x00002BC8
		[Token(Token = "0x170001C6")]
		internal bool MergeCDataSections
		{
			[Token(Token = "0x6000753")]
			[Address(RVA = "0x689170", Offset = "0x688570", VA = "0x10689170")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C7")]
		internal string MediaType
		{
			[Token(Token = "0x6000754")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C8")]
		internal string DocTypeSystem
		{
			[Token(Token = "0x6000755")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C9")]
		internal string DocTypePublic
		{
			[Token(Token = "0x6000756")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000049E0 File Offset: 0x00002BE0
		[Token(Token = "0x170001CA")]
		internal XmlStandalone Standalone
		{
			[Token(Token = "0x6000757")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return XmlStandalone.Omit;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x000049F8 File Offset: 0x00002BF8
		[Token(Token = "0x170001CB")]
		internal bool AutoXmlDeclaration
		{
			[Token(Token = "0x6000758")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00004A10 File Offset: 0x00002C10
		[Token(Token = "0x170001CC")]
		internal TriState IndentInternal
		{
			[Token(Token = "0x6000759")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return TriState.False;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00004A28 File Offset: 0x00002C28
		[Token(Token = "0x170001CD")]
		internal bool IsQuerySpecific
		{
			[Token(Token = "0x600075A")]
			[Address(RVA = "0x689120", Offset = "0x688520", VA = "0x10689120")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600075B")]
		[Address(RVA = "0x688BA0", Offset = "0x687FA0", VA = "0x10688BA0")]
		internal XmlWriter CreateWriter(Stream output)
		{
			return null;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600075C")]
		[Address(RVA = "0x6889C0", Offset = "0x687DC0", VA = "0x106889C0")]
		internal XmlWriter CreateWriter(TextWriter output)
		{
			return null;
		}

		// Token: 0x170001CE RID: 462
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001CE")]
		internal bool ReadOnly
		{
			[Token(Token = "0x600075D")]
			[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
			set
			{
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075E")]
		[Address(RVA = "0x688890", Offset = "0x687C90", VA = "0x10688890")]
		private void CheckReadOnly(string propertyName)
		{
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075F")]
		[Address(RVA = "0x688F30", Offset = "0x688330", VA = "0x10688F30")]
		private void Initialize()
		{
		}

		// Token: 0x04000469 RID: 1129
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000469")]
		private bool useAsync;

		// Token: 0x0400046A RID: 1130
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400046A")]
		private Encoding encoding;

		// Token: 0x0400046B RID: 1131
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400046B")]
		private bool omitXmlDecl;

		// Token: 0x0400046C RID: 1132
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400046C")]
		private NewLineHandling newLineHandling;

		// Token: 0x0400046D RID: 1133
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400046D")]
		private string newLineChars;

		// Token: 0x0400046E RID: 1134
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400046E")]
		private TriState indent;

		// Token: 0x0400046F RID: 1135
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400046F")]
		private string indentChars;

		// Token: 0x04000470 RID: 1136
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000470")]
		private bool newLineOnAttributes;

		// Token: 0x04000471 RID: 1137
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000471")]
		private bool closeOutput;

		// Token: 0x04000472 RID: 1138
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000472")]
		private NamespaceHandling namespaceHandling;

		// Token: 0x04000473 RID: 1139
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000473")]
		private ConformanceLevel conformanceLevel;

		// Token: 0x04000474 RID: 1140
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000474")]
		private bool checkCharacters;

		// Token: 0x04000475 RID: 1141
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x4000475")]
		private bool writeEndDocumentOnClose;

		// Token: 0x04000476 RID: 1142
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000476")]
		private XmlOutputMethod outputMethod;

		// Token: 0x04000477 RID: 1143
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000477")]
		private List<XmlQualifiedName> cdataSections;

		// Token: 0x04000478 RID: 1144
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000478")]
		private bool doNotEscapeUriAttributes;

		// Token: 0x04000479 RID: 1145
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x4000479")]
		private bool mergeCDataSections;

		// Token: 0x0400047A RID: 1146
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400047A")]
		private string mediaType;

		// Token: 0x0400047B RID: 1147
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400047B")]
		private string docTypeSystem;

		// Token: 0x0400047C RID: 1148
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400047C")]
		private string docTypePublic;

		// Token: 0x0400047D RID: 1149
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400047D")]
		private XmlStandalone standalone;

		// Token: 0x0400047E RID: 1150
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400047E")]
		private bool autoXmlDecl;

		// Token: 0x0400047F RID: 1151
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x400047F")]
		private bool isReadOnly;
	}
}
