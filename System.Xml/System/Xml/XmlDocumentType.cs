using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents the document type declaration.</summary>
	// Token: 0x020000AF RID: 175
	[Token(Token = "0x20000AF")]
	public class XmlDocumentType : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlDocumentType" /> class.</summary>
		/// <param name="name">The qualified name; see the <see cref="P:System.Xml.XmlDocumentType.Name" /> property.</param>
		/// <param name="publicId">The public identifier; see the <see cref="P:System.Xml.XmlDocumentType.PublicId" /> property.</param>
		/// <param name="systemId">The system identifier; see the <see cref="P:System.Xml.XmlDocumentType.SystemId" /> property.</param>
		/// <param name="internalSubset">The DTD internal subset; see the <see cref="P:System.Xml.XmlDocumentType.InternalSubset" /> property.</param>
		/// <param name="doc">The parent document.</param>
		// Token: 0x060008BE RID: 2238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x5AD5E0", Offset = "0x5AC9E0", VA = "0x105AD5E0")]
		protected internal XmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000253")]
		public override string Name
		{
			[Token(Token = "0x60008BF")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For DocumentType nodes, this property returns the name of the document type.</returns>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000254")]
		public override string LocalName
		{
			[Token(Token = "0x60008C0")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For DocumentType nodes, this value is XmlNodeType.DocumentType.</returns>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00005190 File Offset: 0x00003390
		[Token(Token = "0x17000255")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x60008C1")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For document type nodes, the cloned node always includes the subtree, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x060008C2 RID: 2242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x5AD550", Offset = "0x5AC950", VA = "0x105AD550", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because DocumentType nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x000051A8 File Offset: 0x000033A8
		[Token(Token = "0x17000256")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x60008C3")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "37")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlEntity" /> nodes declared in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the <see langword="XmlEntity" /> nodes. The returned <see langword="XmlNamedNodeMap" /> is read-only.</returns>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000257")]
		public XmlNamedNodeMap Entities
		{
			[Token(Token = "0x60008C4")]
			[Address(RVA = "0x5AD710", Offset = "0x5ACB10", VA = "0x105AD710")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Xml.XmlNotation" /> nodes present in the document type declaration.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlNamedNodeMap" /> containing the <see langword="XmlNotation" /> nodes. The returned <see langword="XmlNamedNodeMap" /> is read-only.</returns>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000258")]
		public XmlNamedNodeMap Notations
		{
			[Token(Token = "0x60008C5")]
			[Address(RVA = "0x5AD770", Offset = "0x5ACB70", VA = "0x105AD770")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the public identifier on the DOCTYPE declaration.</summary>
		/// <returns>The public identifier on the DOCTYPE. If there is no public identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000259")]
		public string PublicId
		{
			[Token(Token = "0x60008C6")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the system identifier on the DOCTYPE declaration.</summary>
		/// <returns>The system identifier on the DOCTYPE. If there is no system identifier, <see langword="null" /> is returned.</returns>
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025A")]
		public string SystemId
		{
			[Token(Token = "0x60008C7")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the document type definition (DTD) internal subset on the DOCTYPE declaration.</summary>
		/// <returns>The DTD internal subset on the DOCTYPE. If there is no DTD internal subset, String.Empty is returned.</returns>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025B")]
		public string InternalSubset
		{
			[Token(Token = "0x60008C8")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x000051C0 File Offset: 0x000033C0
		[Token(Token = "0x1700025C")]
		internal bool ParseWithNamespaces
		{
			[Token(Token = "0x60008C9")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060008CA RID: 2250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CA")]
		[Address(RVA = "0x5AD5A0", Offset = "0x5AC9A0", VA = "0x105AD5A0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. For <see langword="XmlDocumentType" /> nodes, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x060008CB RID: 2251 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008CB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700025D")]
		internal SchemaInfo DtdSchemaInfo
		{
			[Token(Token = "0x60008CC")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60008CD")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x0400050B RID: 1291
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400050B")]
		private string name;

		// Token: 0x0400050C RID: 1292
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400050C")]
		private string publicId;

		// Token: 0x0400050D RID: 1293
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400050D")]
		private string systemId;

		// Token: 0x0400050E RID: 1294
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400050E")]
		private string internalSubset;

		// Token: 0x0400050F RID: 1295
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400050F")]
		private bool namespaces;

		// Token: 0x04000510 RID: 1296
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000510")]
		private XmlNamedNodeMap entities;

		// Token: 0x04000511 RID: 1297
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000511")]
		private XmlNamedNodeMap notations;

		// Token: 0x04000512 RID: 1298
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000512")]
		private SchemaInfo schemaInfo;
	}
}
