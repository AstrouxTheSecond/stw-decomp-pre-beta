using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents a processing instruction, which XML defines to keep processor-specific information in the text of the document.</summary>
	// Token: 0x020000C4 RID: 196
	[Token(Token = "0x20000C4")]
	public class XmlProcessingInstruction : XmlLinkedNode
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlProcessingInstruction" /> class.</summary>
		/// <param name="target">The target of the processing instruction; see the <see cref="P:System.Xml.XmlProcessingInstruction.Target" /> property.</param>
		/// <param name="data">The content of the instruction; see the <see cref="P:System.Xml.XmlProcessingInstruction.Data" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06000A2A RID: 2602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A2A")]
		[Address(RVA = "0x1F0330", Offset = "0x1EF730", VA = "0x101F0330")]
		protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For processing instruction nodes, this property returns the target of the processing instruction.</returns>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002E3")]
		public override string Name
		{
			[Token(Token = "0x6000A2B")]
			[Address(RVA = "0x1F0380", Offset = "0x1EF780", VA = "0x101F0380", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For processing instruction nodes, this property returns the target of the processing instruction.</returns>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002E4")]
		public override string LocalName
		{
			[Token(Token = "0x6000A2C")]
			[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The entire content of the processing instruction, excluding the target.</returns>
		/// <exception cref="T:System.ArgumentException">Node is read-only. </exception>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002E5")]
		public override string Value
		{
			[Token(Token = "0x6000A2D")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A2E")]
			[Address(RVA = "0x1F0450", Offset = "0x1EF850", VA = "0x101F0450", Slot = "8")]
			set
			{
			}
		}

		/// <summary>Gets or sets the content of the processing instruction, excluding the target.</summary>
		/// <returns>The content of the processing instruction, excluding the target.</returns>
		// Token: 0x170002E6 RID: 742
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002E6")]
		public string Data
		{
			[Token(Token = "0x6000A2F")]
			[Address(RVA = "0x1F03D0", Offset = "0x1EF7D0", VA = "0x101F03D0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the concatenated values of the node and all its children.</summary>
		/// <returns>The concatenated values of the node and all its children.</returns>
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002E7")]
		public override string InnerText
		{
			[Token(Token = "0x6000A30")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A31")]
			[Address(RVA = "0x1F0450", Offset = "0x1EF850", VA = "0x101F0450", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For <see langword="XmlProcessingInstruction" /> nodes, this value is XmlNodeType.ProcessingInstruction.</returns>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x000059A0 File Offset: 0x00003BA0
		[Token(Token = "0x170002E8")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000A32")]
			[Address(RVA = "0x1F03C0", Offset = "0x1EF7C0", VA = "0x101F03C0", Slot = "9")]
			get
			{
				return XmlNodeType.None;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. </param>
		/// <returns>The duplicate node.</returns>
		// Token: 0x06000A33 RID: 2611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A33")]
		[Address(RVA = "0x1F02B0", Offset = "0x1EF6B0", VA = "0x101F02B0", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A34 RID: 2612 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x1F0300", Offset = "0x1EF700", VA = "0x101F0300", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. Because ProcessingInstruction nodes do not have children, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x06000A35 RID: 2613 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "44")]
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x0400055F RID: 1375
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400055F")]
		private string target;

		// Token: 0x04000560 RID: 1376
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000560")]
		private string data;
	}
}
