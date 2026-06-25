using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	internal class HtmlEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x657860", Offset = "0x656C60", VA = "0x10657860")]
		public HtmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x657890", Offset = "0x656C90", VA = "0x10657890")]
		public HtmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x656750", Offset = "0x655B50", VA = "0x10656750", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x6572E0", Offset = "0x6566E0", VA = "0x106572E0", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x656690", Offset = "0x655A90", VA = "0x10656690", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x656990", Offset = "0x655D90", VA = "0x10656990", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x656B30", Offset = "0x655F30", VA = "0x10656B30", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x657170", Offset = "0x656570", VA = "0x10657170", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x656900", Offset = "0x655D00", VA = "0x10656900", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x657050", Offset = "0x656450", VA = "0x10657050", Slot = "16")]
		public override void WriteProcessingInstruction(string target, string text)
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x6573E0", Offset = "0x6567E0", VA = "0x106573E0", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x656AD0", Offset = "0x655ED0", VA = "0x10656AD0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x6566F0", Offset = "0x655AF0", VA = "0x106566F0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x6574B0", Offset = "0x6568B0", VA = "0x106574B0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x5B1C00", Offset = "0x5B1000", VA = "0x105B1C00", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x656480", Offset = "0x655880", VA = "0x10656480")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x656F90", Offset = "0x656390", VA = "0x10656F90")]
		protected void WriteMetaElement()
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x656F60", Offset = "0x656360", VA = "0x10656F60")]
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x656C70", Offset = "0x656070", VA = "0x10656C70")]
		protected unsafe void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x656CD0", Offset = "0x6560D0", VA = "0x10656CD0")]
		private unsafe void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x657510", Offset = "0x656910", VA = "0x10657510")]
		private unsafe void WriteUriAttributeText(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x6565D0", Offset = "0x6559D0", VA = "0x106565D0")]
		private void OutputRestAmps()
		{
		}

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400019B")]
		protected ByteStack elementScope;

		// Token: 0x0400019C RID: 412
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400019C")]
		protected ElementProperties currentElementProperties;

		// Token: 0x0400019D RID: 413
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400019D")]
		private AttributeProperties currentAttributeProperties;

		// Token: 0x0400019E RID: 414
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400019E")]
		private bool endsWithAmpersand;

		// Token: 0x0400019F RID: 415
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400019F")]
		private byte[] uriEscapingBuffer;

		// Token: 0x040001A0 RID: 416
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40001A0")]
		private string mediaType;

		// Token: 0x040001A1 RID: 417
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40001A1")]
		private bool doNotEscapeUriAttributes;

		// Token: 0x040001A2 RID: 418
		[Token(Token = "0x40001A2")]
		protected static TernaryTreeReadOnly elementPropertySearch;

		// Token: 0x040001A3 RID: 419
		[Token(Token = "0x40001A3")]
		protected static TernaryTreeReadOnly attributePropertySearch;
	}
}
