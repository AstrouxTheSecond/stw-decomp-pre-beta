using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	internal class XmlUtf8RawTextWriter : XmlRawWriter
	{
		// Token: 0x0600061B RID: 1563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x681100", Offset = "0x680500", VA = "0x10681100")]
		protected XmlUtf8RawTextWriter(XmlWriterSettings settings)
		{
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061C")]
		[Address(RVA = "0x680F50", Offset = "0x680350", VA = "0x10680F50")]
		public XmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061D")]
		[Address(RVA = "0x680DC0", Offset = "0x6801C0", VA = "0x10680DC0", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061E")]
		[Address(RVA = "0x680D70", Offset = "0x680170", VA = "0x10680D70", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600061F")]
		[Address(RVA = "0x67FA90", Offset = "0x67EE90", VA = "0x1067FA90", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000620")]
		[Address(RVA = "0x680A10", Offset = "0x67FE10", VA = "0x10680A10", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000621")]
		[Address(RVA = "0x67E7E0", Offset = "0x67DBE0", VA = "0x1067E7E0", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000622")]
		[Address(RVA = "0x680060", Offset = "0x67F460", VA = "0x10680060", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000623")]
		[Address(RVA = "0x6802F0", Offset = "0x67F6F0", VA = "0x106802F0", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x680900", Offset = "0x67FD00", VA = "0x10680900", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x680010", Offset = "0x67F410", VA = "0x10680010", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000626")]
		[Address(RVA = "0x5B2BB0", Offset = "0x5B1FB0", VA = "0x105B2BB0", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string namespaceName)
		{
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x17000182")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000627")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000628")]
		[Address(RVA = "0x680AD0", Offset = "0x67FED0", VA = "0x10680AD0", Slot = "44")]
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000629")]
		[Address(RVA = "0x6801F0", Offset = "0x67F5F0", VA = "0x106801F0", Slot = "45")]
		internal override void WriteEndNamespaceDeclaration()
		{
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062A")]
		[Address(RVA = "0x67F170", Offset = "0x67E570", VA = "0x1067F170", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062B")]
		[Address(RVA = "0x67F940", Offset = "0x67ED40", VA = "0x1067F940", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062C")]
		[Address(RVA = "0x680460", Offset = "0x67F860", VA = "0x10680460", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062D")]
		[Address(RVA = "0x680240", Offset = "0x67F640", VA = "0x10680240", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062E")]
		[Address(RVA = "0x67F3C0", Offset = "0x67E7C0", VA = "0x1067F3C0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062F")]
		[Address(RVA = "0x680BE0", Offset = "0x67FFE0", VA = "0x10680BE0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000630")]
		[Address(RVA = "0x680BE0", Offset = "0x67FFE0", VA = "0x10680BE0", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000631")]
		[Address(RVA = "0x680C30", Offset = "0x680030", VA = "0x10680C30", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000632")]
		[Address(RVA = "0x657C80", Offset = "0x657080", VA = "0x10657C80", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000633")]
		[Address(RVA = "0x680870", Offset = "0x67FC70", VA = "0x10680870", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000634")]
		[Address(RVA = "0x6808C0", Offset = "0x67FCC0", VA = "0x106808C0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000635")]
		[Address(RVA = "0x67DD60", Offset = "0x67D160", VA = "0x1067DD60", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000636")]
		[Address(RVA = "0x67E370", Offset = "0x67D770", VA = "0x1067E370", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000637")]
		[Address(RVA = "0x67E0E0", Offset = "0x67D4E0", VA = "0x1067E0E0", Slot = "48")]
		protected virtual void FlushBuffer()
		{
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000638")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void FlushEncoder()
		{
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000639")]
		[Address(RVA = "0x67EB40", Offset = "0x67DF40", VA = "0x1067EB40")]
		protected unsafe void WriteAttributeTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063A")]
		[Address(RVA = "0x67FD30", Offset = "0x67F130", VA = "0x1067FD30")]
		protected unsafe void WriteElementTextBlock(char* pSrc, char* pSrcEnd)
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063B")]
		[Address(RVA = "0x67E7A0", Offset = "0x67DBA0", VA = "0x1067E7A0")]
		protected void RawText(string s)
		{
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063C")]
		[Address(RVA = "0x67E5A0", Offset = "0x67D9A0", VA = "0x1067E5A0")]
		protected unsafe void RawText(char* pSrcBegin, char* pSrcEnd)
		{
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063D")]
		[Address(RVA = "0x680590", Offset = "0x67F990", VA = "0x10680590")]
		protected unsafe void WriteRawWithCharChecking(char* pSrcBegin, char* pSrcEnd)
		{
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063E")]
		[Address(RVA = "0x67F580", Offset = "0x67E980", VA = "0x1067F580")]
		protected void WriteCommentOrPi(string text, int stopChar)
		{
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063F")]
		[Address(RVA = "0x67EDB0", Offset = "0x67E1B0", VA = "0x1067EDB0")]
		protected void WriteCDataSection(string text)
		{
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000044A0 File Offset: 0x000026A0
		[Token(Token = "0x6000640")]
		[Address(RVA = "0x67E4F0", Offset = "0x67D8F0", VA = "0x1067E4F0")]
		private static bool IsSurrogateByte(byte b)
		{
			return default(bool);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000641")]
		[Address(RVA = "0x67DF90", Offset = "0x67D390", VA = "0x1067DF90")]
		private unsafe static byte* EncodeSurrogate(char* pSrc, char* pSrcEnd, byte* pDst)
		{
			return null;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000642")]
		[Address(RVA = "0x67E3D0", Offset = "0x67D7D0", VA = "0x1067E3D0")]
		private unsafe byte* InvalidXmlChar(int ch, byte* pDst, bool entitize)
		{
			return null;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000643")]
		[Address(RVA = "0x67DEC0", Offset = "0x67D2C0", VA = "0x1067DEC0")]
		internal unsafe void EncodeChar(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000644")]
		[Address(RVA = "0x67DF40", Offset = "0x67D340", VA = "0x1067DF40")]
		internal unsafe static byte* EncodeMultibyteUTF8(int ch, byte* pDst)
		{
			return null;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000645")]
		[Address(RVA = "0x67DCD0", Offset = "0x67D0D0", VA = "0x1067DCD0")]
		internal unsafe static void CharToUTF8(ref char* pSrc, char* pSrcEnd, ref byte* pDst)
		{
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000646")]
		[Address(RVA = "0x680400", Offset = "0x67F800", VA = "0x10680400")]
		protected unsafe byte* WriteNewLine(byte* pDst)
		{
			return null;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000647")]
		[Address(RVA = "0x67E520", Offset = "0x67D920", VA = "0x1067E520")]
		protected unsafe static byte* LtEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000648")]
		[Address(RVA = "0x67E3B0", Offset = "0x67D7B0", VA = "0x1067E3B0")]
		protected unsafe static byte* GtEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000649")]
		[Address(RVA = "0x67DC00", Offset = "0x67D000", VA = "0x1067DC00")]
		protected unsafe static byte* AmpEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064A")]
		[Address(RVA = "0x67E540", Offset = "0x67D940", VA = "0x1067E540")]
		protected unsafe static byte* QuoteEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064B")]
		[Address(RVA = "0x67E820", Offset = "0x67DC20", VA = "0x1067E820")]
		protected unsafe static byte* TabEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064C")]
		[Address(RVA = "0x67E500", Offset = "0x67D900", VA = "0x1067E500")]
		protected unsafe static byte* LineFeedEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064D")]
		[Address(RVA = "0x67DC20", Offset = "0x67D020", VA = "0x1067DC20")]
		protected unsafe static byte* CarriageReturnEntity(byte* pDst)
		{
			return null;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064E")]
		[Address(RVA = "0x67DC40", Offset = "0x67D040", VA = "0x1067DC40")]
		private unsafe static byte* CharEntity(byte* pDst, char ch)
		{
			return null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064F")]
		[Address(RVA = "0x67E580", Offset = "0x67D980", VA = "0x1067E580")]
		protected unsafe static byte* RawStartCData(byte* pDst)
		{
			return null;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x67E560", Offset = "0x67D960", VA = "0x1067E560")]
		protected unsafe static byte* RawEndCData(byte* pDst)
		{
			return null;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000651")]
		[Address(RVA = "0x67E840", Offset = "0x67DC40", VA = "0x1067E840")]
		protected void ValidateContentChars(string chars, string propertyName, bool allowOnlyWhitespace)
		{
		}

		// Token: 0x0400039F RID: 927
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400039F")]
		private readonly bool useAsync;

		// Token: 0x040003A0 RID: 928
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003A0")]
		protected byte[] bufBytes;

		// Token: 0x040003A1 RID: 929
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40003A1")]
		protected Stream stream;

		// Token: 0x040003A2 RID: 930
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003A2")]
		protected Encoding encoding;

		// Token: 0x040003A3 RID: 931
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40003A3")]
		protected XmlCharType xmlCharType;

		// Token: 0x040003A4 RID: 932
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003A4")]
		protected int bufPos;

		// Token: 0x040003A5 RID: 933
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40003A5")]
		protected int textPos;

		// Token: 0x040003A6 RID: 934
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40003A6")]
		protected int contentPos;

		// Token: 0x040003A7 RID: 935
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40003A7")]
		protected int cdataPos;

		// Token: 0x040003A8 RID: 936
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40003A8")]
		protected int attrEndPos;

		// Token: 0x040003A9 RID: 937
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40003A9")]
		protected int bufLen;

		// Token: 0x040003AA RID: 938
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40003AA")]
		protected bool writeToNull;

		// Token: 0x040003AB RID: 939
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x40003AB")]
		protected bool hadDoubleBracket;

		// Token: 0x040003AC RID: 940
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x40003AC")]
		protected bool inAttributeValue;

		// Token: 0x040003AD RID: 941
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40003AD")]
		protected NewLineHandling newLineHandling;

		// Token: 0x040003AE RID: 942
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40003AE")]
		protected bool closeOutput;

		// Token: 0x040003AF RID: 943
		[FieldOffset(Offset = "0x49")]
		[Token(Token = "0x40003AF")]
		protected bool omitXmlDeclaration;

		// Token: 0x040003B0 RID: 944
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40003B0")]
		protected string newLineChars;

		// Token: 0x040003B1 RID: 945
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40003B1")]
		protected bool checkCharacters;

		// Token: 0x040003B2 RID: 946
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40003B2")]
		protected XmlStandalone standalone;

		// Token: 0x040003B3 RID: 947
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40003B3")]
		protected XmlOutputMethod outputMethod;

		// Token: 0x040003B4 RID: 948
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40003B4")]
		protected bool autoXmlDeclaration;

		// Token: 0x040003B5 RID: 949
		[FieldOffset(Offset = "0x5D")]
		[Token(Token = "0x40003B5")]
		protected bool mergeCDataSections;
	}
}
