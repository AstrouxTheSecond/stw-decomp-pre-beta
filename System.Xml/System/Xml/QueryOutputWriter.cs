using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200004D")]
	internal class QueryOutputWriter : XmlRawWriter
	{
		// Token: 0x0600021A RID: 538 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x3D2490", Offset = "0x3D1890", VA = "0x103D2490")]
		public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x17000091 RID: 145
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000091")]
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			[Token(Token = "0x600021B")]
			[Address(RVA = "0x3D26C0", Offset = "0x3D1AC0", VA = "0x103D26C0", Slot = "35")]
			set
			{
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021C")]
		[Address(RVA = "0x3D2460", Offset = "0x3D1860", VA = "0x103D2460", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021D")]
		[Address(RVA = "0x3D2430", Offset = "0x3D1830", VA = "0x103D2430", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021E")]
		[Address(RVA = "0x3D1E20", Offset = "0x3D1220", VA = "0x103D1E20", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x3D2150", Offset = "0x3D1550", VA = "0x103D2150", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x3D1E90", Offset = "0x3D1290", VA = "0x103D1E90", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000221")]
		[Address(RVA = "0x3D1F20", Offset = "0x3D1320", VA = "0x103D1F20", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x384350", Offset = "0x383750", VA = "0x10384350", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x3D2110", Offset = "0x3D1510", VA = "0x103D2110", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x3D1E60", Offset = "0x3D1260", VA = "0x103D1E60", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x3D1F80", Offset = "0x3D1380", VA = "0x103D1F80", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x17000092")]
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x6000226")]
			[Address(RVA = "0x384C60", Offset = "0x384060", VA = "0x10384C60", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x3D22C0", Offset = "0x3D16C0", VA = "0x103D22C0", Slot = "44")]
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x384630", Offset = "0x383A30", VA = "0x10384630", Slot = "45")]
		internal override void WriteEndNamespaceDeclaration()
		{
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x3D1CF0", Offset = "0x3D10F0", VA = "0x103D1CF0", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x3D1DF0", Offset = "0x3D11F0", VA = "0x103D1DF0", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x3D1FB0", Offset = "0x3D13B0", VA = "0x103D1FB0", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x3D23B0", Offset = "0x3D17B0", VA = "0x103D23B0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x3D22F0", Offset = "0x3D16F0", VA = "0x103D22F0", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x3D1D50", Offset = "0x3D1150", VA = "0x103D1D50", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x3D1EF0", Offset = "0x3D12F0", VA = "0x103D1EF0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x3D1D20", Offset = "0x3D1120", VA = "0x103D1D20", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x3D2370", Offset = "0x3D1770", VA = "0x103D2370", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000232")]
		[Address(RVA = "0x3D2070", Offset = "0x3D1470", VA = "0x103D2070", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x3D1FF0", Offset = "0x3D13F0", VA = "0x103D1FF0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x3D1BD0", Offset = "0x3D0FD0", VA = "0x103D1BD0", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x3D1C80", Offset = "0x3D1080", VA = "0x103D1C80", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x3D1CB0", Offset = "0x3D10B0", VA = "0x103D1CB0")]
		private bool StartCDataSection()
		{
			return default(bool);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x3D1C70", Offset = "0x3D1070", VA = "0x103D1C70")]
		private void EndCDataSection()
		{
		}

		// Token: 0x040001BE RID: 446
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001BE")]
		private XmlRawWriter wrapped;

		// Token: 0x040001BF RID: 447
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001BF")]
		private bool inCDataSection;

		// Token: 0x040001C0 RID: 448
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001C0")]
		private Dictionary<XmlQualifiedName, int> lookupCDataElems;

		// Token: 0x040001C1 RID: 449
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001C1")]
		private BitStack bitsCData;

		// Token: 0x040001C2 RID: 450
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001C2")]
		private XmlQualifiedName qnameCData;

		// Token: 0x040001C3 RID: 451
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001C3")]
		private bool outputDocType;

		// Token: 0x040001C4 RID: 452
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C4")]
		private bool checkWellFormedDoc;

		// Token: 0x040001C5 RID: 453
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C5")]
		private bool hasDocElem;

		// Token: 0x040001C6 RID: 454
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C6")]
		private bool inAttr;

		// Token: 0x040001C7 RID: 455
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C7")]
		private string systemId;

		// Token: 0x040001C8 RID: 456
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001C8")]
		private string publicId;

		// Token: 0x040001C9 RID: 457
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40001C9")]
		private int depth;
	}
}
