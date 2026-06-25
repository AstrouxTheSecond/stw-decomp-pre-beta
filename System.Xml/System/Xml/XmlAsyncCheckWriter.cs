using System;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000060 RID: 96
	[Token(Token = "0x2000060")]
	internal class XmlAsyncCheckWriter : XmlWriter
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x382010", Offset = "0x381410", VA = "0x10382010")]
		public XmlAsyncCheckWriter(XmlWriter writer)
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x381850", Offset = "0x380C50", VA = "0x10381850")]
		private void CheckAsync()
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x381E50", Offset = "0x381250", VA = "0x10381E50", Slot = "5")]
		public override void WriteStartDocument()
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x381E90", Offset = "0x381290", VA = "0x10381E90", Slot = "6")]
		public override void WriteStartDocument(bool standalone)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x381C10", Offset = "0x381010", VA = "0x10381C10", Slot = "7")]
		public override void WriteEndDocument()
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x381B80", Offset = "0x380F80", VA = "0x10381B80", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x381ED0", Offset = "0x3812D0", VA = "0x10381ED0", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x381C50", Offset = "0x381050", VA = "0x10381C50", Slot = "10")]
		public override void WriteEndElement()
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x381CD0", Offset = "0x3810D0", VA = "0x10381CD0", Slot = "11")]
		public override void WriteFullEndElement()
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x381E10", Offset = "0x381210", VA = "0x10381E10", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x381BD0", Offset = "0x380FD0", VA = "0x10381BD0", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x381A80", Offset = "0x380E80", VA = "0x10381A80", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0x381B40", Offset = "0x380F40", VA = "0x10381B40", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0x381D50", Offset = "0x381150", VA = "0x10381D50", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x381C90", Offset = "0x381090", VA = "0x10381C90", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x381AC0", Offset = "0x380EC0", VA = "0x10381AC0", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x381FD0", Offset = "0x3813D0", VA = "0x10381FD0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x381F10", Offset = "0x381310", VA = "0x10381F10", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x381F50", Offset = "0x381350", VA = "0x10381F50", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x381B00", Offset = "0x380F00", VA = "0x10381B00", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0x381D90", Offset = "0x381190", VA = "0x10381D90", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0x381DD0", Offset = "0x3811D0", VA = "0x10381DD0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x381A00", Offset = "0x380E00", VA = "0x10381A00", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x381A40", Offset = "0x380E40", VA = "0x10381A40", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x170000C2")]
		public override WriteState WriteState
		{
			[Token(Token = "0x60002EE")]
			[Address(RVA = "0x382080", Offset = "0x381480", VA = "0x10382080", Slot = "27")]
			get
			{
				return WriteState.Start;
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x3818D0", Offset = "0x380CD0", VA = "0x103818D0", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x381940", Offset = "0x380D40", VA = "0x10381940", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x381980", Offset = "0x380D80", VA = "0x10381980", Slot = "30")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x381F90", Offset = "0x381390", VA = "0x10381F90", Slot = "31")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x3819C0", Offset = "0x380DC0", VA = "0x103819C0", Slot = "32")]
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x381D10", Offset = "0x381110", VA = "0x10381D10", Slot = "33")]
		public override void WriteNode(XmlReader reader, bool defattr)
		{
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002F5")]
		[Address(RVA = "0x381910", Offset = "0x380D10", VA = "0x10381910", Slot = "34")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x04000205 RID: 517
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000205")]
		private readonly XmlWriter coreWriter;

		// Token: 0x04000206 RID: 518
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000206")]
		private Task lastTask;
	}
}
