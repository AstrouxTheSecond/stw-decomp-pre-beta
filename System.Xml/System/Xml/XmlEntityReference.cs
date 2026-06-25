using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents an entity reference node.</summary>
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	public class XmlEntityReference : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlEntityReference" /> class.</summary>
		/// <param name="name">The name of the entity reference; see the <see cref="P:System.Xml.XmlEntityReference.Name" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x0600090C RID: 2316 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x5B4060", Offset = "0x5B3460", VA = "0x105B4060")]
		protected internal XmlEntityReference(string name, XmlDocument doc)
		{
		}

		/// <summary>Gets the name of the node.</summary>
		/// <returns>The name of the entity referenced.</returns>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000279")]
		public override string Name
		{
			[Token(Token = "0x600090D")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For <see langword="XmlEntityReference" /> nodes, this property returns the name of the entity referenced.</returns>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700027A")]
		public override string LocalName
		{
			[Token(Token = "0x600090E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The value of the node. For <see langword="XmlEntityReference" /> nodes, this property returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		/// <exception cref="T:System.InvalidOperationException">Setting the property. </exception>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700027B")]
		public override string Value
		{
			[Token(Token = "0x600090F")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000910")]
			[Address(RVA = "0x5B4310", Offset = "0x5B3710", VA = "0x105B4310", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>The node type. For <see langword="XmlEntityReference" /> nodes, the value is XmlNodeType.EntityReference.</returns>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x000052C8 File Offset: 0x000034C8
		[Token(Token = "0x1700027C")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000911")]
			[Address(RVA = "0x451220", Offset = "0x450620", VA = "0x10451220", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For <see langword="XmlEntityReference" /> nodes, this method always returns an entity reference node with no children. The replacement text is set when the node is inserted into a parent. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06000912 RID: 2322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000912")]
		[Address(RVA = "0x5B3C90", Offset = "0x5B3090", VA = "0x105B3C90", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the node is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is read-only; otherwise <see langword="false" />.Because <see langword="XmlEntityReference" /> nodes are read-only, this property always returns <see langword="true" />.</returns>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x000052E0 File Offset: 0x000034E0
		[Token(Token = "0x1700027D")]
		public override bool IsReadOnly
		{
			[Token(Token = "0x6000913")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "37")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000052F8 File Offset: 0x000034F8
		[Token(Token = "0x1700027E")]
		internal override bool IsContainer
		{
			[Token(Token = "0x6000914")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000915")]
		[Address(RVA = "0x5B3DA0", Offset = "0x5B31A0", VA = "0x105B3DA0", Slot = "46")]
		internal override void SetParent(XmlNode node)
		{
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x5B3D80", Offset = "0x5B3180", VA = "0x105B3D80", Slot = "47")]
		internal override void SetParentForLoad(XmlNode node)
		{
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700027F")]
		internal override XmlLinkedNode LastNode
		{
			[Token(Token = "0x6000917")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000918")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00005310 File Offset: 0x00003510
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x5AE6E0", Offset = "0x5ADAE0", VA = "0x105AE6E0", Slot = "27")]
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return default(bool);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x0600091A RID: 2330 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091A")]
		[Address(RVA = "0x5B4030", Offset = "0x5B3430", VA = "0x105B4030", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x0600091B RID: 2331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091B")]
		[Address(RVA = "0x5B3E50", Offset = "0x5B3250", VA = "0x105B3E50", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		/// <summary>Gets the base Uniform Resource Identifier (URI) of the current node.</summary>
		/// <returns>The location from which the node was loaded.</returns>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000280")]
		public override string BaseURI
		{
			[Token(Token = "0x600091C")]
			[Address(RVA = "0x5B4190", Offset = "0x5B3590", VA = "0x105B4190", Slot = "42")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600091D")]
		[Address(RVA = "0x5B3CE0", Offset = "0x5B30E0", VA = "0x105B3CE0")]
		private string ConstructBaseURI(string baseURI, string systemId)
		{
			return null;
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000281")]
		internal string ChildBaseURI
		{
			[Token(Token = "0x600091E")]
			[Address(RVA = "0x5B41D0", Offset = "0x5B35D0", VA = "0x105B41D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400051E RID: 1310
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400051E")]
		private string name;

		// Token: 0x0400051F RID: 1311
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400051F")]
		private XmlLinkedNode lastChild;
	}
}
