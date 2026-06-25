using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000056 RID: 86
	[Token(Token = "0x2000056")]
	internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x06000246 RID: 582 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x37BC20", Offset = "0x37B020", VA = "0x1037BC20")]
		public TextEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x37BC10", Offset = "0x37B010", VA = "0x1037BC10")]
		public TextEncodedRawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x37BC00", Offset = "0x37B000", VA = "0x1037BC00", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000250")]
		[Address(RVA = "0x37BBD0", Offset = "0x37AFD0", VA = "0x1037BBD0", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000251")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x17000093")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000252")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000253")]
		[Address(RVA = "0x37BBA0", Offset = "0x37AFA0", VA = "0x1037BBA0", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000256")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000257")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x37BBE0", Offset = "0x37AFE0", VA = "0x1037BBE0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x37BBE0", Offset = "0x37AFE0", VA = "0x1037BBE0", Slot = "20")]
		public override void WriteString(string textBlock)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x37BBB0", Offset = "0x37AFB0", VA = "0x1037BBB0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x37BBB0", Offset = "0x37AFB0", VA = "0x1037BBB0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x37BBE0", Offset = "0x37AFE0", VA = "0x1037BBE0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}
	}
}
