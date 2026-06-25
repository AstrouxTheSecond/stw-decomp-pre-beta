using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x2000061")]
	internal class XmlAutoDetectWriter : XmlRawWriter
	{
		// Token: 0x060002F6 RID: 758 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x384BD0", Offset = "0x383FD0", VA = "0x10384BD0")]
		private XmlAutoDetectWriter(XmlWriterSettings writerSettings)
		{
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x384B90", Offset = "0x383F90", VA = "0x10384B90")]
		public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings)
		{
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x384BB0", Offset = "0x383FB0", VA = "0x10384BB0")]
		public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings)
		{
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0x384570", Offset = "0x383970", VA = "0x10384570", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x384860", Offset = "0x383C60", VA = "0x10384860", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x384810", Offset = "0x383C10", VA = "0x10384810", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x3845C0", Offset = "0x3839C0", VA = "0x103845C0", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x384470", Offset = "0x383870", VA = "0x10384470", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x384520", Offset = "0x383920", VA = "0x10384520", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x384730", Offset = "0x383B30", VA = "0x10384730", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x384AC0", Offset = "0x383EC0", VA = "0x10384AC0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x3849C0", Offset = "0x383DC0", VA = "0x103849C0", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000302")]
		[Address(RVA = "0x1F11D0", Offset = "0x1F05D0", VA = "0x101F11D0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x3847E0", Offset = "0x383BE0", VA = "0x103847E0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x384770", Offset = "0x383B70", VA = "0x10384770", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000305")]
		[Address(RVA = "0x384660", Offset = "0x383A60", VA = "0x10384660", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x3844E0", Offset = "0x3838E0", VA = "0x103844E0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x384A30", Offset = "0x383E30", VA = "0x10384A30", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000308")]
		[Address(RVA = "0x3843D0", Offset = "0x3837D0", VA = "0x103843D0", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x384420", Offset = "0x383820", VA = "0x10384420", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x384090", Offset = "0x383490", VA = "0x10384090", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x384240", Offset = "0x383640", VA = "0x10384240", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x384A80", Offset = "0x383E80", VA = "0x10384A80", Slot = "31")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x170000C3 RID: 195
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000C3")]
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			[Token(Token = "0x600030D")]
			[Address(RVA = "0x384C90", Offset = "0x384090", VA = "0x10384C90", Slot = "35")]
			set
			{
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x384B50", Offset = "0x383F50", VA = "0x10384B50", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x384B10", Offset = "0x383F10", VA = "0x10384B10", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x384350", Offset = "0x383750", VA = "0x10384350", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x3845F0", Offset = "0x3839F0", VA = "0x103845F0", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x3846A0", Offset = "0x383AA0", VA = "0x103846A0", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x3846E0", Offset = "0x383AE0", VA = "0x103846E0", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x170000C4")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000314")]
			[Address(RVA = "0x384C60", Offset = "0x384060", VA = "0x10384C60", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000315")]
		[Address(RVA = "0x384980", Offset = "0x383D80", VA = "0x10384980", Slot = "44")]
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x384630", Offset = "0x383A30", VA = "0x10384630", Slot = "45")]
		internal override void WriteEndNamespaceDeclaration()
		{
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x384280", Offset = "0x383680", VA = "0x10384280")]
		private static bool IsHtmlTag(string tagName)
		{
			return default(bool);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x384220", Offset = "0x383620", VA = "0x10384220")]
		private void EnsureWrappedWriter(XmlOutputMethod outMethod)
		{
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x384380", Offset = "0x383780", VA = "0x10384380")]
		private bool TextBlockCreatesWriter(string textBlock)
		{
			return default(bool);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031A")]
		[Address(RVA = "0x3840D0", Offset = "0x3834D0", VA = "0x103840D0")]
		private void CreateWrappedWriter(XmlOutputMethod outMethod)
		{
		}

		// Token: 0x04000207 RID: 519
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000207")]
		private XmlRawWriter wrapped;

		// Token: 0x04000208 RID: 520
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000208")]
		private OnRemoveWriter onRemove;

		// Token: 0x04000209 RID: 521
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000209")]
		private XmlWriterSettings writerSettings;

		// Token: 0x0400020A RID: 522
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400020A")]
		private XmlEventCache eventCache;

		// Token: 0x0400020B RID: 523
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400020B")]
		private TextWriter textWriter;

		// Token: 0x0400020C RID: 524
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400020C")]
		private Stream strm;
	}
}
