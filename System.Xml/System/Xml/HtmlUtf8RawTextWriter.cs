using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	internal class HtmlUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x060001AE RID: 430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x658BE0", Offset = "0x657FE0", VA = "0x10658BE0")]
		public HtmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x657CE0", Offset = "0x6570E0", VA = "0x10657CE0", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x658710", Offset = "0x657B10", VA = "0x10658710", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x657B30", Offset = "0x656F30", VA = "0x10657B30", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x657ED0", Offset = "0x6572D0", VA = "0x10657ED0", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x658040", Offset = "0x657440", VA = "0x10658040", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x6585E0", Offset = "0x6579E0", VA = "0x106585E0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x657E70", Offset = "0x657270", VA = "0x10657E70", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x6584F0", Offset = "0x6578F0", VA = "0x106584F0", Slot = "16")]
		public override void WriteProcessingInstruction(string target, string text)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x6587E0", Offset = "0x657BE0", VA = "0x106587E0", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x657FE0", Offset = "0x6573E0", VA = "0x10657FE0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x657C20", Offset = "0x657020", VA = "0x10657C20", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x658880", Offset = "0x657C80", VA = "0x10658880", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x657C80", Offset = "0x657080", VA = "0x10657C80", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x657940", Offset = "0x656D40", VA = "0x10657940")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x658440", Offset = "0x657840", VA = "0x10658440")]
		protected void WriteMetaElement()
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x658410", Offset = "0x657810", VA = "0x10658410")]
		protected unsafe void WriteHtmlElementTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x658150", Offset = "0x657550", VA = "0x10658150")]
		protected unsafe void WriteHtmlAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x6581B0", Offset = "0x6575B0", VA = "0x106581B0")]
		private unsafe void WriteHtmlAttributeText(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x6588E0", Offset = "0x657CE0", VA = "0x106588E0")]
		private unsafe void WriteUriAttributeText(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x657A80", Offset = "0x656E80", VA = "0x10657A80")]
		private void OutputRestAmps()
		{
		}

		// Token: 0x040001AA RID: 426
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40001AA")]
		protected ByteStack elementScope;

		// Token: 0x040001AB RID: 427
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40001AB")]
		protected ElementProperties currentElementProperties;

		// Token: 0x040001AC RID: 428
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40001AC")]
		private AttributeProperties currentAttributeProperties;

		// Token: 0x040001AD RID: 429
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40001AD")]
		private bool endsWithAmpersand;

		// Token: 0x040001AE RID: 430
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40001AE")]
		private byte[] uriEscapingBuffer;

		// Token: 0x040001AF RID: 431
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40001AF")]
		private string mediaType;

		// Token: 0x040001B0 RID: 432
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40001B0")]
		private bool doNotEscapeUriAttributes;

		// Token: 0x040001B1 RID: 433
		[Token(Token = "0x40001B1")]
		protected static TernaryTreeReadOnly elementPropertySearch;

		// Token: 0x040001B2 RID: 434
		[Token(Token = "0x40001B2")]
		protected static TernaryTreeReadOnly attributePropertySearch;
	}
}
