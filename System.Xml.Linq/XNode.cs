using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	/// <summary>Represents the abstract concept of a node (element, comment, document type, processing instruction, or text node) in the XML tree.</summary>
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	public abstract class XNode : XObject
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal XNode()
		{
		}

		/// <summary>Returns the indented XML for this node.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the indented XML.</returns>
		// Token: 0x06000039 RID: 57 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x104ADB0", Offset = "0x104A1B0", VA = "0x1104ADB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Writes this node to an <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">An <see cref="T:System.Xml.XmlWriter" /> into which this method will write.</param>
		// Token: 0x0600003A RID: 58
		[Token(Token = "0x600003A")]
		[Address(Slot = "7")]
		public abstract void WriteTo(XmlWriter writer);

		// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		internal virtual void AppendText(StringBuilder sb)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x104AB10", Offset = "0x1049F10", VA = "0x1104AB10")]
		private string GetXmlString(SaveOptions o)
		{
			return null;
		}

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000018")]
		internal XNode next;
	}
}
