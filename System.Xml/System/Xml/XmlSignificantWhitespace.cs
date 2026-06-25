using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents white space between markup in a mixed content node or white space within an xml:space= 'preserve' scope. This is also referred to as significant white space.</summary>
	// Token: 0x020000C5 RID: 197
	[Token(Token = "0x20000C5")]
	public class XmlSignificantWhitespace : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlSignificantWhitespace" /> class.</summary>
		/// <param name="strData">The white space characters of the node.</param>
		/// <param name="doc">The <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x06000A36 RID: 2614 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x1F4C20", Offset = "0x1F4020", VA = "0x101F4C20")]
		protected internal XmlSignificantWhitespace(string strData, XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For <see langword="XmlSignificantWhitespace" /> nodes, this property returns <see langword="#significant-whitespace" />.</returns>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002E9")]
		public override string Name
		{
			[Token(Token = "0x6000A37")]
			[Address(RVA = "0x1F4CC0", Offset = "0x1F40C0", VA = "0x101F4CC0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For <see langword="XmlSignificantWhitespace" /> nodes, this property returns <see langword="#significant-whitespace" />.</returns>
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002EA")]
		public override string LocalName
		{
			[Token(Token = "0x6000A38")]
			[Address(RVA = "0x1F4CC0", Offset = "0x1F40C0", VA = "0x101F4CC0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For <see langword="XmlSignificantWhitespace" /> nodes, this value is XmlNodeType.SignificantWhitespace.</returns>
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x000059B8 File Offset: 0x00003BB8
		[Token(Token = "0x170002EB")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000A39")]
			[Address(RVA = "0x1F4CF0", Offset = "0x1F40F0", VA = "0x101F4CF0", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the parent of the current node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> parent node of the current node.</returns>
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002EC")]
		public override XmlNode ParentNode
		{
			[Token(Token = "0x6000A3A")]
			[Address(RVA = "0x1F4D00", Offset = "0x1F4100", VA = "0x101F4D00", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For significant white space nodes, the cloned node always includes the data value, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06000A3B RID: 2619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x1F4B80", Offset = "0x1F3F80", VA = "0x101F4B80", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The white space characters found in the node.</returns>
		/// <exception cref="T:System.ArgumentException">Setting <see langword="Value" /> to invalid white space characters. </exception>
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002ED")]
		public override string Value
		{
			[Token(Token = "0x6000A3C")]
			[Address(RVA = "0x1F4D90", Offset = "0x1F4190", VA = "0x101F4D90", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A3D")]
			[Address(RVA = "0x1F4DB0", Offset = "0x1F41B0", VA = "0x101F4DB0", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A3E RID: 2622 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A3E")]
		[Address(RVA = "0x1F4BE0", Offset = "0x1F3FE0", VA = "0x101F4BE0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A3F RID: 2623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A3F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x000059D0 File Offset: 0x00003BD0
		[Token(Token = "0x170002EE")]
		internal override bool IsText
		{
			[Token(Token = "0x6000A40")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "54")]
			get
			{
				return default(bool);
			}
		}
	}
}
