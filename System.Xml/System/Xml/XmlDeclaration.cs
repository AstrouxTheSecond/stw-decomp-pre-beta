using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents the XML declaration node &lt;?xml version='1.0'...?&gt;.</summary>
	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	public class XmlDeclaration : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlDeclaration" /> class.</summary>
		/// <param name="version">The XML version; see the <see cref="P:System.Xml.XmlDeclaration.Version" /> property.</param>
		/// <param name="encoding">The encoding scheme; see the <see cref="P:System.Xml.XmlDeclaration.Encoding" /> property.</param>
		/// <param name="standalone">Indicates whether the XML document depends on an external DTD; see the <see cref="P:System.Xml.XmlDeclaration.Standalone" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06000843 RID: 2115 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000843")]
		[Address(RVA = "0x38C610", Offset = "0x38BA10", VA = "0x1038C610")]
		protected internal XmlDeclaration(string version, string encoding, string standalone, XmlDocument doc)
		{
		}

		/// <summary>Gets the XML version of the document.</summary>
		/// <returns>The value is always <see langword="1.0" />.</returns>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000228")]
		public string Version
		{
			[Token(Token = "0x6000844")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000845")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			internal set
			{
			}
		}

		/// <summary>Gets or sets the encoding level of the XML document.</summary>
		/// <returns>The valid character encoding name. The most commonly supported character encoding names for XML are the following: Category Encoding Names Unicode UTF-8, UTF-16 ISO 10646 ISO-10646-UCS-2, ISO-10646-UCS-4 ISO 8859 ISO-8859-n (where "n" is a digit from 1 to 9) JIS X-0208-1997 ISO-2022-JP, Shift_JIS, EUC-JP This value is optional. If a value is not set, this property returns String.Empty.If an encoding attribute is not included, UTF-8 encoding is assumed when the document is written or saved out.</returns>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000229")]
		public string Encoding
		{
			[Token(Token = "0x6000846")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000847")]
			[Address(RVA = "0x38C8B0", Offset = "0x38BCB0", VA = "0x1038C8B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the value of the standalone attribute.</summary>
		/// <returns>Valid values are <see langword="yes" /> if all entity declarations required by the XML document are contained within the document or <see langword="no" /> if an external document type definition (DTD) is required. If a standalone attribute is not present in the XML declaration, this property returns String.Empty.</returns>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700022A")]
		public string Standalone
		{
			[Token(Token = "0x6000848")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000849")]
			[Address(RVA = "0x38CC10", Offset = "0x38C010", VA = "0x1038CC10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the value of the <see langword="XmlDeclaration" />.</summary>
		/// <returns>The contents of the <see langword="XmlDeclaration" /> (that is, everything between &lt;?xml and ?&gt;).</returns>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700022B")]
		public override string Value
		{
			[Token(Token = "0x600084A")]
			[Address(RVA = "0x383E20", Offset = "0x383220", VA = "0x10383E20", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x600084B")]
			[Address(RVA = "0x384070", Offset = "0x383470", VA = "0x10384070", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets or sets the concatenated values of the <see langword="XmlDeclaration" />.</summary>
		/// <returns>The concatenated values of the <see langword="XmlDeclaration" /> (that is, everything between &lt;?xml and ?&gt;).</returns>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700022C")]
		public override string InnerText
		{
			[Token(Token = "0x600084C")]
			[Address(RVA = "0x38C780", Offset = "0x38BB80", VA = "0x1038C780", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x600084D")]
			[Address(RVA = "0x38C900", Offset = "0x38BD00", VA = "0x1038C900", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For <see langword="XmlDeclaration" /> nodes, the name is <see langword="xml" />.</returns>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022D")]
		public override string Name
		{
			[Token(Token = "0x600084E")]
			[Address(RVA = "0x38C880", Offset = "0x38BC80", VA = "0x1038C880", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For <see langword="XmlDeclaration" /> nodes, the local name is <see langword="xml" />.</returns>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022E")]
		public override string LocalName
		{
			[Token(Token = "0x600084F")]
			[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For <see langword="XmlDeclaration" /> nodes, this value is XmlNodeType.XmlDeclaration.</returns>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00004FB0 File Offset: 0x000031B0
		[Token(Token = "0x1700022F")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000850")]
			[Address(RVA = "0x2AC120", Offset = "0x2AB520", VA = "0x102AC120", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. Because <see langword="XmlDeclaration" /> nodes do not have children, the cloned node always includes the data value, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06000851 RID: 2129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x38C4E0", Offset = "0x38B8E0", VA = "0x1038C4E0", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000852 RID: 2130 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000852")]
		[Address(RVA = "0x38C5B0", Offset = "0x38B9B0", VA = "0x1038C5B0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. Because <see langword="XmlDeclaration" /> nodes do not have children, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000853 RID: 2131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00004FC8 File Offset: 0x000031C8
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x38C530", Offset = "0x38B930", VA = "0x1038C530")]
		private bool IsValidXmlVersion(string ver)
		{
			return default(bool);
		}

		// Token: 0x040004DB RID: 1243
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004DB")]
		private string version;

		// Token: 0x040004DC RID: 1244
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004DC")]
		private string encoding;

		// Token: 0x040004DD RID: 1245
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004DD")]
		private string standalone;
	}
}
