using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000086")]
	internal class XmlUtf8RawTextWriterIndent : XmlUtf8RawTextWriter
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x67DB10", Offset = "0x67CF10", VA = "0x1067DB10")]
		public XmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x67D290", Offset = "0x67C690", VA = "0x1067D290", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000654")]
		[Address(RVA = "0x67D890", Offset = "0x67CC90", VA = "0x1067D890", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000655")]
		[Address(RVA = "0x67D120", Offset = "0x67C520", VA = "0x1067D120", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000656")]
		[Address(RVA = "0x1AB190", Offset = "0x1AA590", VA = "0x101AB190", Slot = "39")]
		internal override void OnRootElement(ConformanceLevel currentConformanceLevel)
		{
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000657")]
		[Address(RVA = "0x67D2D0", Offset = "0x67C6D0", VA = "0x1067D2D0", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000658")]
		[Address(RVA = "0x67D3E0", Offset = "0x67C7E0", VA = "0x1067D3E0", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000659")]
		[Address(RVA = "0x67D770", Offset = "0x67CB70", VA = "0x1067D770", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x67D1B0", Offset = "0x67C5B0", VA = "0x1067D1B0", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065B")]
		[Address(RVA = "0x67D250", Offset = "0x67C650", VA = "0x1067D250", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065C")]
		[Address(RVA = "0x67D5A0", Offset = "0x67C9A0", VA = "0x1067D5A0", Slot = "16")]
		public override void WriteProcessingInstruction(string target, string text)
		{
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065D")]
		[Address(RVA = "0x67D330", Offset = "0x67C730", VA = "0x1067D330", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065E")]
		[Address(RVA = "0x67D1D0", Offset = "0x67C5D0", VA = "0x1067D1D0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600065F")]
		[Address(RVA = "0x67D9D0", Offset = "0x67CDD0", VA = "0x1067D9D0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000660")]
		[Address(RVA = "0x67D980", Offset = "0x67CD80", VA = "0x1067D980", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000661")]
		[Address(RVA = "0x67D980", Offset = "0x67CD80", VA = "0x1067D980", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000662")]
		[Address(RVA = "0x67D1F0", Offset = "0x67C5F0", VA = "0x1067D1F0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000663")]
		[Address(RVA = "0x67D720", Offset = "0x67CB20", VA = "0x1067D720", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000664")]
		[Address(RVA = "0x67D6E0", Offset = "0x67CAE0", VA = "0x1067D6E0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000665")]
		[Address(RVA = "0x67D190", Offset = "0x67C590", VA = "0x1067D190", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x67D040", Offset = "0x67C440", VA = "0x1067D040")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000667")]
		[Address(RVA = "0x67D530", Offset = "0x67C930", VA = "0x1067D530")]
		private void WriteIndent()
		{
		}

		// Token: 0x040003B6 RID: 950
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40003B6")]
		protected int indentLevel;

		// Token: 0x040003B7 RID: 951
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40003B7")]
		protected bool newLineOnAttributes;

		// Token: 0x040003B8 RID: 952
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40003B8")]
		protected string indentChars;

		// Token: 0x040003B9 RID: 953
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40003B9")]
		protected bool mixedContent;

		// Token: 0x040003BA RID: 954
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40003BA")]
		private BitStack mixedContentStack;

		// Token: 0x040003BB RID: 955
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40003BB")]
		protected ConformanceLevel conformanceLevel;
	}
}
