using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x0600025E RID: 606 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x37BC80", Offset = "0x37B080", VA = "0x1037BC80")]
		public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x37BC00", Offset = "0x37B000", VA = "0x1037BC00", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x37BBD0", Offset = "0x37AFD0", VA = "0x1037BBD0", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000269 RID: 617 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x17000094")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000269")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x37BC30", Offset = "0x37B030", VA = "0x1037BC30", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000270")]
		[Address(RVA = "0x37BC60", Offset = "0x37B060", VA = "0x1037BC60", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x37BC60", Offset = "0x37B060", VA = "0x1037BC60", Slot = "20")]
		public override void WriteString(string textBlock)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000272")]
		[Address(RVA = "0x37BC40", Offset = "0x37B040", VA = "0x1037BC40", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x37BC40", Offset = "0x37B040", VA = "0x1037BC40", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x37BC60", Offset = "0x37B060", VA = "0x1037BC60", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}
	}
}
