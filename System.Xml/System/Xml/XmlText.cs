using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents the text content of an element or attribute.</summary>
	// Token: 0x020000C6 RID: 198
	[Token(Token = "0x20000C6")]
	public class XmlText : XmlCharacterData
	{
		// Token: 0x06000A41 RID: 2625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A41")]
		[Address(RVA = "0x2126D0", Offset = "0x211AD0", VA = "0x102126D0")]
		internal XmlText(string strData)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlText" /> class.</summary>
		/// <param name="strData">The content of the node; see the <see cref="P:System.Xml.XmlText.Value" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06000A42 RID: 2626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x2126C0", Offset = "0x211AC0", VA = "0x102126C0")]
		protected internal XmlText(string strData, XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For text nodes, this property returns <see langword="#text" />.</returns>
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002EF")]
		public override string Name
		{
			[Token(Token = "0x6000A43")]
			[Address(RVA = "0x2126F0", Offset = "0x211AF0", VA = "0x102126F0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For text nodes, this property returns <see langword="#text" />.</returns>
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F0")]
		public override string LocalName
		{
			[Token(Token = "0x6000A44")]
			[Address(RVA = "0x2126F0", Offset = "0x211AF0", VA = "0x102126F0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For text nodes, this value is XmlNodeType.Text.</returns>
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x000059E8 File Offset: 0x00003BE8
		[Token(Token = "0x170002F1")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000A45")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the parent of this node (for nodes that can have parents).</summary>
		/// <returns>The <see langword="XmlNode" /> that is the parent of the current node. If a node has just been created and not yet added to the tree, or if it has been removed from the tree, the parent is <see langword="null" />. For all other nodes, the value returned depends on the <see cref="P:System.Xml.XmlNode.NodeType" /> of the node. The following table describes the possible return values for the <see langword="ParentNode" /> property.</returns>
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F2")]
		public override XmlNode ParentNode
		{
			[Token(Token = "0x6000A46")]
			[Address(RVA = "0x212730", Offset = "0x211B30", VA = "0x10212730", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06000A47 RID: 2631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A47")]
		[Address(RVA = "0x212660", Offset = "0x211A60", VA = "0x10212660", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The content of the text node.</returns>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002F3")]
		public override string Value
		{
			[Token(Token = "0x6000A48")]
			[Address(RVA = "0x1F4D90", Offset = "0x1F4190", VA = "0x101F4D90", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A49")]
			[Address(RVA = "0x2127B0", Offset = "0x211BB0", VA = "0x102127B0", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A4A RID: 2634 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x1F4BE0", Offset = "0x1F3FE0", VA = "0x101F4BE0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. <see langword="XmlText" /> nodes do not have children, so this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A4B RID: 2635 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00005A00 File Offset: 0x00003C00
		[Token(Token = "0x170002F4")]
		internal override bool IsText
		{
			[Token(Token = "0x6000A4C")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "54")]
			get
			{
				return default(bool);
			}
		}
	}
}
