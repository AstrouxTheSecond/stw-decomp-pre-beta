using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000062 RID: 98
	[Token(Token = "0x2000062")]
	internal class XmlEncodedRawTextWriter : XmlRawWriter
	{
		// Token: 0x0600031B RID: 795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031B")]
		[Address(RVA = "0x5B3BD0", Offset = "0x5B2FD0", VA = "0x105B3BD0")]
		protected XmlEncodedRawTextWriter(XmlWriterSettings settings)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031C")]
		[Address(RVA = "0x5B38C0", Offset = "0x5B2CC0", VA = "0x105B38C0")]
		public XmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031D")]
		[Address(RVA = "0x5B3980", Offset = "0x5B2D80", VA = "0x105B3980")]
		public XmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031E")]
		[Address(RVA = "0x5B36C0", Offset = "0x5B2AC0", VA = "0x105B36C0", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x5B3870", Offset = "0x5B2C70", VA = "0x105B3870", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x5B2180", Offset = "0x5B1580", VA = "0x105B2180", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x5B3250", Offset = "0x5B2650", VA = "0x105B3250", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000322")]
		[Address(RVA = "0x5B0E10", Offset = "0x5B0210", VA = "0x105B0E10", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000323")]
		[Address(RVA = "0x5B2780", Offset = "0x5B1B80", VA = "0x105B2780", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x5B2A70", Offset = "0x5B1E70", VA = "0x105B2A70", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000325")]
		[Address(RVA = "0x5B3110", Offset = "0x5B2510", VA = "0x105B3110", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x5B2720", Offset = "0x5B1B20", VA = "0x105B2720", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x5B2BB0", Offset = "0x5B1FB0", VA = "0x105B2BB0", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000328 RID: 808 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x170000C5")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000328")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x5B3330", Offset = "0x5B2730", VA = "0x105B3330", Slot = "44")]
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x5B2940", Offset = "0x5B1D40", VA = "0x105B2940", Slot = "45")]
		internal override void WriteEndNamespaceDeclaration()
		{
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x5B1770", Offset = "0x5B0B70", VA = "0x105B1770", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x5B2000", Offset = "0x5B1400", VA = "0x105B2000", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032D")]
		[Address(RVA = "0x5B2C60", Offset = "0x5B2060", VA = "0x105B2C60", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x5B29A0", Offset = "0x5B1DA0", VA = "0x105B29A0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x5B1A10", Offset = "0x5B0E10", VA = "0x105B1A10", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x5B3650", Offset = "0x5B2A50", VA = "0x105B3650", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x5B3470", Offset = "0x5B2870", VA = "0x105B3470", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x5B34E0", Offset = "0x5B28E0", VA = "0x105B34E0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x5B1C00", Offset = "0x5B1000", VA = "0x105B1C00", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x5B30A0", Offset = "0x5B24A0", VA = "0x105B30A0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x5B3040", Offset = "0x5B2440", VA = "0x105B3040", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x5B00A0", Offset = "0x5AF4A0", VA = "0x105B00A0", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x5B0980", Offset = "0x5AFD80", VA = "0x105B0980", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x5B05B0", Offset = "0x5AF9B0", VA = "0x105B05B0", Slot = "48")]
		protected virtual void FlushBuffer()
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x5B0380", Offset = "0x5AF780", VA = "0x105B0380")]
		private void EncodeChars(int startOffset, int endOffset, bool writeAllToStream)
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x5B08E0", Offset = "0x5AFCE0", VA = "0x105B08E0")]
		private void FlushEncoder()
		{
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x5B1190", Offset = "0x5B0590", VA = "0x105B1190")]
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x5B2440", Offset = "0x5B1840", VA = "0x105B2440")]
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x5B0C50", Offset = "0x5B0050", VA = "0x105B0C50")]
		protected void RawText(string s)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x5B0C90", Offset = "0x5B0090", VA = "0x105B0C90")]
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x5B2DC0", Offset = "0x5B21C0", VA = "0x105B2DC0")]
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x5B1C80", Offset = "0x5B1080", VA = "0x105B1C80")]
		protected void WriteCommentOrPi(string text, int stopChar)
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x5B1440", Offset = "0x5B0840", VA = "0x105B1440")]
		protected void WriteCDataSection(string text)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x5B0490", Offset = "0x5AF890", VA = "0x105B0490")]
		private unsafe static char* EncodeSurrogate(char* pSrc, char* pSrcEnd, char* pDst)
		{
			return null;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x5B0A70", Offset = "0x5AFE70", VA = "0x105B0A70")]
		private unsafe char* InvalidXmlChar(int ch, char* pDst, bool entitize)
		{
			return null;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x5B0300", Offset = "0x5AF700", VA = "0x105B0300")]
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref char* pDst)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x5AFF50", Offset = "0x5AF350", VA = "0x105AFF50")]
		protected void ChangeTextContentMark(bool value)
		{
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x5B09E0", Offset = "0x5AFDE0", VA = "0x105B09E0")]
		private void GrowTextContentMarks()
		{
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x5B2C00", Offset = "0x5B2000", VA = "0x105B2C00")]
		protected unsafe char* WriteNewLine(char* pDst)
		{
			return null;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x5B0BB0", Offset = "0x5AFFB0", VA = "0x105B0BB0")]
		protected unsafe static char* LtEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x5B0A50", Offset = "0x5AFE50", VA = "0x105B0A50")]
		protected unsafe static char* GtEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x5AFEF0", Offset = "0x5AF2F0", VA = "0x105AFEF0")]
		protected unsafe static char* AmpEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x5B0BD0", Offset = "0x5AFFD0", VA = "0x105B0BD0")]
		protected unsafe static char* QuoteEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034C")]
		[Address(RVA = "0x5B0E60", Offset = "0x5B0260", VA = "0x105B0E60")]
		protected unsafe static char* TabEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x5B0B80", Offset = "0x5AFF80", VA = "0x105B0B80")]
		protected unsafe static char* LineFeedEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034E")]
		[Address(RVA = "0x5AFF20", Offset = "0x5AF320", VA = "0x105AFF20")]
		protected unsafe static char* CarriageReturnEntity(char* pDst)
		{
			return null;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034F")]
		[Address(RVA = "0x5B0000", Offset = "0x5AF400", VA = "0x105B0000")]
		private unsafe static char* CharEntity(char* pDst, char ch)
		{
			return null;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x5B0C10", Offset = "0x5B0010", VA = "0x105B0C10")]
		protected unsafe static char* RawStartCData(char* pDst)
		{
			return null;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000351")]
		[Address(RVA = "0x5B0BF0", Offset = "0x5AFFF0", VA = "0x105B0BF0")]
		protected unsafe static char* RawEndCData(char* pDst)
		{
			return null;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000352")]
		[Address(RVA = "0x5B0E90", Offset = "0x5B0290", VA = "0x105B0E90")]
		protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace)
		{
		}

		// Token: 0x0400020D RID: 525
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400020D")]
		private readonly bool useAsync;

		// Token: 0x0400020E RID: 526
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400020E")]
		protected byte[] bufBytes;

		// Token: 0x0400020F RID: 527
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400020F")]
		protected Stream stream;

		// Token: 0x04000210 RID: 528
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000210")]
		protected Encoding encoding;

		// Token: 0x04000211 RID: 529
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000211")]
		protected XmlCharType xmlCharType;

		// Token: 0x04000212 RID: 530
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000212")]
		protected int bufPos;

		// Token: 0x04000213 RID: 531
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000213")]
		protected int textPos;

		// Token: 0x04000214 RID: 532
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000214")]
		protected int contentPos;

		// Token: 0x04000215 RID: 533
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000215")]
		protected int cdataPos;

		// Token: 0x04000216 RID: 534
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000216")]
		protected int attrEndPos;

		// Token: 0x04000217 RID: 535
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000217")]
		protected int bufLen;

		// Token: 0x04000218 RID: 536
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000218")]
		protected bool writeToNull;

		// Token: 0x04000219 RID: 537
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x4000219")]
		protected bool hadDoubleBracket;

		// Token: 0x0400021A RID: 538
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x400021A")]
		protected bool inAttributeValue;

		// Token: 0x0400021B RID: 539
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400021B")]
		protected int bufBytesUsed;

		// Token: 0x0400021C RID: 540
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400021C")]
		protected char[] bufChars;

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400021D")]
		protected Encoder encoder;

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400021E")]
		protected TextWriter writer;

		// Token: 0x0400021F RID: 543
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400021F")]
		protected bool trackTextContent;

		// Token: 0x04000220 RID: 544
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x4000220")]
		protected bool inTextContent;

		// Token: 0x04000221 RID: 545
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000221")]
		private int lastMarkPos;

		// Token: 0x04000222 RID: 546
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000222")]
		private int[] textContentMarks;

		// Token: 0x04000223 RID: 547
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000223")]
		private CharEntityEncoderFallback charEntityFallback;

		// Token: 0x04000224 RID: 548
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000224")]
		protected NewLineHandling newLineHandling;

		// Token: 0x04000225 RID: 549
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000225")]
		protected bool closeOutput;

		// Token: 0x04000226 RID: 550
		[FieldOffset(Offset = "0x69")]
		[Token(Token = "0x4000226")]
		protected bool omitXmlDeclaration;

		// Token: 0x04000227 RID: 551
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000227")]
		protected string newLineChars;

		// Token: 0x04000228 RID: 552
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000228")]
		protected bool checkCharacters;

		// Token: 0x04000229 RID: 553
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000229")]
		protected XmlStandalone standalone;

		// Token: 0x0400022A RID: 554
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400022A")]
		protected XmlOutputMethod outputMethod;

		// Token: 0x0400022B RID: 555
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400022B")]
		protected bool autoXmlDeclaration;

		// Token: 0x0400022C RID: 556
		[FieldOffset(Offset = "0x7D")]
		[Token(Token = "0x400022C")]
		protected bool mergeCDataSections;
	}
}
