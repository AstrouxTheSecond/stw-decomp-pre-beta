using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents white space in element content.</summary>
	// Token: 0x020000C8 RID: 200
	[Token(Token = "0x20000C8")]
	public class XmlWhitespace : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlWhitespace" /> class.</summary>
		/// <param name="strData">The white space characters of the node.</param>
		/// <param name="doc">The <see cref="T:System.Xml.XmlDocument" /> object.</param>
		// Token: 0x06000A57 RID: 2647 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x688730", Offset = "0x687B30", VA = "0x10688730")]
		protected internal XmlWhitespace(string strData, XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For <see langword="XmlWhitespace" /> nodes, this property returns <see langword="#whitespace" />.</returns>
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F7")]
		public override string Name
		{
			[Token(Token = "0x6000A58")]
			[Address(RVA = "0x6887D0", Offset = "0x687BD0", VA = "0x106887D0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For <see langword="XmlWhitespace" /> nodes, this property returns <see langword="#whitespace" />.</returns>
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F8")]
		public override string LocalName
		{
			[Token(Token = "0x6000A59")]
			[Address(RVA = "0x6887D0", Offset = "0x687BD0", VA = "0x106887D0", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the node.</summary>
		/// <returns>For <see langword="XmlWhitespace" /> nodes, the value is <see cref="F:System.Xml.XmlNodeType.Whitespace" />.</returns>
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00005A30 File Offset: 0x00003C30
		[Token(Token = "0x170002F9")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000A5A")]
			[Address(RVA = "0x40AF90", Offset = "0x40A390", VA = "0x1040AF90", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Gets the parent of the current node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> parent node of the current node.</returns>
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002FA")]
		public override XmlNode ParentNode
		{
			[Token(Token = "0x6000A5B")]
			[Address(RVA = "0x1F4D00", Offset = "0x1F4100", VA = "0x101F4D00", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The white space characters found in the node.</returns>
		/// <exception cref="T:System.ArgumentException">Setting <see cref="P:System.Xml.XmlWhitespace.Value" /> to invalid white space characters. </exception>
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002FB")]
		public override string Value
		{
			[Token(Token = "0x6000A5C")]
			[Address(RVA = "0x1F4D90", Offset = "0x1F4190", VA = "0x101F4D90", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A5D")]
			[Address(RVA = "0x688800", Offset = "0x687C00", VA = "0x10688800", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. For white space nodes, the cloned node always includes the data value, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x06000A5E RID: 2654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x688690", Offset = "0x687A90", VA = "0x10688690", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see cref="T:System.Xml.XmlWriter" /> to which you want to save.</param>
		// Token: 0x06000A5F RID: 2655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x6886F0", Offset = "0x687AF0", VA = "0x106886F0", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see cref="T:System.Xml.XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A60 RID: 2656 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00005A48 File Offset: 0x00003C48
		[Token(Token = "0x170002FC")]
		internal override bool IsText
		{
			[Token(Token = "0x6000A61")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "54")]
			get
			{
				return default(bool);
			}
		}
	}
}
