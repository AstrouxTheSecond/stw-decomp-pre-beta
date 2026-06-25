using System;
using System.IO;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000098 RID: 152
	[Token(Token = "0x2000098")]
	internal sealed class DataTextWriter : XmlWriter
	{
		// Token: 0x060007EB RID: 2027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x76F640", Offset = "0x76EA40", VA = "0x1076F640")]
		internal static XmlWriter CreateWriter(XmlWriter xw)
		{
			return null;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007EC")]
		[Address(RVA = "0x76FB20", Offset = "0x76EF20", VA = "0x1076FB20")]
		private DataTextWriter(XmlWriter w)
		{
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000115")]
		internal Stream BaseStream
		{
			[Token(Token = "0x60007ED")]
			[Address(RVA = "0x76FB40", Offset = "0x76EF40", VA = "0x1076FB40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x44EF10", Offset = "0x44E310", VA = "0x1044EF10", Slot = "5")]
		public override void WriteStartDocument()
		{
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x76FA20", Offset = "0x76EE20", VA = "0x1076FA20", Slot = "6")]
		public override void WriteStartDocument(bool standalone)
		{
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F0")]
		[Address(RVA = "0x76F8B0", Offset = "0x76ECB0", VA = "0x1076F8B0", Slot = "7")]
		public override void WriteEndDocument()
		{
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F1")]
		[Address(RVA = "0x76F840", Offset = "0x76EC40", VA = "0x1076F840", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F2")]
		[Address(RVA = "0x76FA50", Offset = "0x76EE50", VA = "0x1076FA50", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F3")]
		[Address(RVA = "0x6786D0", Offset = "0x677AD0", VA = "0x106786D0", Slot = "10")]
		public override void WriteEndElement()
		{
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F4")]
		[Address(RVA = "0x76F910", Offset = "0x76ED10", VA = "0x1076F910", Slot = "11")]
		public override void WriteFullEndElement()
		{
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F5")]
		[Address(RVA = "0x76F9E0", Offset = "0x76EDE0", VA = "0x1076F9E0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F6")]
		[Address(RVA = "0x76F880", Offset = "0x76EC80", VA = "0x1076F880", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x76F770", Offset = "0x76EB70", VA = "0x1076F770", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F8")]
		[Address(RVA = "0x76F810", Offset = "0x76EC10", VA = "0x1076F810", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007F9")]
		[Address(RVA = "0x76F940", Offset = "0x76ED40", VA = "0x1076F940", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x76F8E0", Offset = "0x76ECE0", VA = "0x1076F8E0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FB")]
		[Address(RVA = "0x76F7A0", Offset = "0x76EBA0", VA = "0x1076F7A0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FC")]
		[Address(RVA = "0x76FAF0", Offset = "0x76EEF0", VA = "0x1076FAF0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FD")]
		[Address(RVA = "0x76FA90", Offset = "0x76EE90", VA = "0x1076FA90", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FE")]
		[Address(RVA = "0x76FAC0", Offset = "0x76EEC0", VA = "0x1076FAC0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x76F7D0", Offset = "0x76EBD0", VA = "0x1076F7D0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000800")]
		[Address(RVA = "0x76F970", Offset = "0x76ED70", VA = "0x1076F970", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000801")]
		[Address(RVA = "0x76F9B0", Offset = "0x76EDB0", VA = "0x1076F9B0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000802")]
		[Address(RVA = "0x76F6F0", Offset = "0x76EAF0", VA = "0x1076F6F0", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000803")]
		[Address(RVA = "0x76F730", Offset = "0x76EB30", VA = "0x1076F730", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00004A24 File Offset: 0x00002C24
		[Token(Token = "0x17000116")]
		public override WriteState WriteState
		{
			[Token(Token = "0x6000804")]
			[Address(RVA = "0x76FBB0", Offset = "0x76EFB0", VA = "0x1076FBB0", Slot = "27")]
			get
			{
				return WriteState.Start;
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000805")]
		[Address(RVA = "0x76F610", Offset = "0x76EA10", VA = "0x1076F610", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000806")]
		[Address(RVA = "0x76F690", Offset = "0x76EA90", VA = "0x1076F690", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x76F6C0", Offset = "0x76EAC0", VA = "0x1076F6C0", Slot = "30")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x04000326 RID: 806
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000326")]
		private XmlWriter _xmltextWriter;
	}
}
