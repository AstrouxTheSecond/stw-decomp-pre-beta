using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000063 RID: 99
	[Token(Token = "0x2000063")]
	internal class XmlEncodedRawTextWriterIndent : XmlEncodedRawTextWriter
	{
		// Token: 0x06000353 RID: 851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000353")]
		[Address(RVA = "0x5AFE30", Offset = "0x5AF230", VA = "0x105AFE30")]
		public XmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000354")]
		[Address(RVA = "0x5AFE00", Offset = "0x5AF200", VA = "0x105AFE00")]
		public XmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x5AF830", Offset = "0x5AEC30", VA = "0x105AF830", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x5AFBE0", Offset = "0x5AEFE0", VA = "0x105AFBE0", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x5AF690", Offset = "0x5AEA90", VA = "0x105AF690", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x442170", Offset = "0x441570", VA = "0x10442170", Slot = "39")]
		internal override void OnRootElement(ConformanceLevel currentConformanceLevel)
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000359")]
		[Address(RVA = "0x5AF870", Offset = "0x5AEC70", VA = "0x105AF870", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035A")]
		[Address(RVA = "0x5AF9B0", Offset = "0x5AEDB0", VA = "0x105AF9B0", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x5AFBA0", Offset = "0x5AEFA0", VA = "0x105AFBA0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x5AF730", Offset = "0x5AEB30", VA = "0x105AF730", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035D")]
		[Address(RVA = "0x5AF7F0", Offset = "0x5AEBF0", VA = "0x105AF7F0", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035E")]
		[Address(RVA = "0x5AFA90", Offset = "0x5AEE90", VA = "0x105AFA90", Slot = "16")]
		public override void WriteProcessingInstruction(string target, string text)
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035F")]
		[Address(RVA = "0x5AF8E0", Offset = "0x5AECE0", VA = "0x105AF8E0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x5AF750", Offset = "0x5AEB50", VA = "0x105AF750", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x5AFD70", Offset = "0x5AF170", VA = "0x105AFD70", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x5AFD90", Offset = "0x5AF190", VA = "0x105AFD90", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x5AFD00", Offset = "0x5AF100", VA = "0x105AFD00", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x5AF770", Offset = "0x5AEB70", VA = "0x105AF770", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x5AFAD0", Offset = "0x5AEED0", VA = "0x105AFAD0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x5AFB40", Offset = "0x5AEF40", VA = "0x105AFB40", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x5AF710", Offset = "0x5AEB10", VA = "0x105AF710", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x5AF5A0", Offset = "0x5AE9A0", VA = "0x105AF5A0")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x5AFA20", Offset = "0x5AEE20", VA = "0x105AFA20")]
		private void WriteIndent()
		{
		}

		// Token: 0x0400022D RID: 557
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400022D")]
		protected int indentLevel;

		// Token: 0x0400022E RID: 558
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400022E")]
		protected bool newLineOnAttributes;

		// Token: 0x0400022F RID: 559
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400022F")]
		protected string indentChars;

		// Token: 0x04000230 RID: 560
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000230")]
		protected bool mixedContent;

		// Token: 0x04000231 RID: 561
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000231")]
		private BitStack mixedContentStack;

		// Token: 0x04000232 RID: 562
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000232")]
		protected ConformanceLevel conformanceLevel;
	}
}
