using System;
using System.Threading.Tasks;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200005B RID: 91
	[Token(Token = "0x200005B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class XmlAsyncCheckReader : XmlReader
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009F")]
		internal XmlReader CoreReader
		{
			[Token(Token = "0x600028F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x3809E0", Offset = "0x37FDE0", VA = "0x103809E0")]
		public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader)
		{
			return null;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x381140", Offset = "0x380540", VA = "0x10381140")]
		public XmlAsyncCheckReader(XmlReader reader)
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x380920", Offset = "0x37FD20", VA = "0x10380920")]
		private void CheckAsync()
		{
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A0")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x6000293")]
			[Address(RVA = "0x3816C0", Offset = "0x380AC0", VA = "0x103816C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x170000A1")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000294")]
			[Address(RVA = "0x381580", Offset = "0x380980", VA = "0x10381580", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A2")]
		public override string Name
		{
			[Token(Token = "0x6000295")]
			[Address(RVA = "0x3814C0", Offset = "0x3808C0", VA = "0x103814C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A3")]
		public override string LocalName
		{
			[Token(Token = "0x6000296")]
			[Address(RVA = "0x381440", Offset = "0x380840", VA = "0x10381440", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A4")]
		public override string NamespaceURI
		{
			[Token(Token = "0x6000297")]
			[Address(RVA = "0x381540", Offset = "0x380940", VA = "0x10381540", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A5")]
		public override string Prefix
		{
			[Token(Token = "0x6000298")]
			[Address(RVA = "0x3815C0", Offset = "0x3809C0", VA = "0x103815C0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A6")]
		public override string Value
		{
			[Token(Token = "0x6000299")]
			[Address(RVA = "0x381790", Offset = "0x380B90", VA = "0x10381790", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x170000A7")]
		public override int Depth
		{
			[Token(Token = "0x600029A")]
			[Address(RVA = "0x3812C0", Offset = "0x3806C0", VA = "0x103812C0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A8")]
		public override string BaseURI
		{
			[Token(Token = "0x600029B")]
			[Address(RVA = "0x381200", Offset = "0x380600", VA = "0x10381200", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x170000A9")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x600029C")]
			[Address(RVA = "0x381400", Offset = "0x380800", VA = "0x10381400", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x170000AA")]
		public override bool IsDefault
		{
			[Token(Token = "0x600029D")]
			[Address(RVA = "0x3813C0", Offset = "0x3807C0", VA = "0x103813C0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x170000AB")]
		public override char QuoteChar
		{
			[Token(Token = "0x600029E")]
			[Address(RVA = "0x381600", Offset = "0x380A00", VA = "0x10381600", Slot = "16")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x170000AC")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x600029F")]
			[Address(RVA = "0x381810", Offset = "0x380C10", VA = "0x10381810", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AD")]
		public override string XmlLang
		{
			[Token(Token = "0x60002A0")]
			[Address(RVA = "0x3817D0", Offset = "0x380BD0", VA = "0x103817D0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AE")]
		public override IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x60002A1")]
			[Address(RVA = "0x381680", Offset = "0x380A80", VA = "0x10381680", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AF")]
		public override Type ValueType
		{
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0x381750", Offset = "0x380B50", VA = "0x10381750", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x170000B0")]
		public override int AttributeCount
		{
			[Token(Token = "0x60002A3")]
			[Address(RVA = "0x3811C0", Offset = "0x3805C0", VA = "0x103811C0", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x380C00", Offset = "0x380000", VA = "0x10380C00", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x380C40", Offset = "0x380040", VA = "0x10380C40", Slot = "23")]
		public override string GetAttribute(string name, string namespaceURI)
		{
			return null;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x380C80", Offset = "0x380080", VA = "0x10380C80", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x380D80", Offset = "0x380180", VA = "0x10380D80", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x380D40", Offset = "0x380140", VA = "0x10380D40", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x380E40", Offset = "0x380240", VA = "0x10380E40", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x380E80", Offset = "0x380280", VA = "0x10380E80", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00003210 File Offset: 0x00001410
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x380E00", Offset = "0x380200", VA = "0x10380E00", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x380EC0", Offset = "0x3802C0", VA = "0x10380EC0", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x381080", Offset = "0x380480", VA = "0x10381080", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x170000B1")]
		public override bool EOF
		{
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0x381340", Offset = "0x380740", VA = "0x10381340", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x3809A0", Offset = "0x37FDA0", VA = "0x103809A0", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x170000B2")]
		public override ReadState ReadState
		{
			[Token(Token = "0x60002B0")]
			[Address(RVA = "0x381640", Offset = "0x380A40", VA = "0x10381640", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x381100", Offset = "0x380500", VA = "0x10381100", Slot = "35")]
		public override void Skip()
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x60002B2")]
			[Address(RVA = "0x381480", Offset = "0x380880", VA = "0x10381480", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x380D00", Offset = "0x380100", VA = "0x10380D00", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x170000B4")]
		public override bool CanResolveEntity
		{
			[Token(Token = "0x60002B4")]
			[Address(RVA = "0x381280", Offset = "0x380680", VA = "0x10381280", Slot = "38")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x3810C0", Offset = "0x3804C0", VA = "0x103810C0", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x170000B5")]
		public override bool CanReadValueChunk
		{
			[Token(Token = "0x60002B6")]
			[Address(RVA = "0x381240", Offset = "0x380640", VA = "0x10381240", Slot = "40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x381040", Offset = "0x380440", VA = "0x10381040", Slot = "41")]
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			return 0;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x381000", Offset = "0x380400", VA = "0x10381000", Slot = "42")]
		public override string ReadString()
		{
			return null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x380DC0", Offset = "0x3801C0", VA = "0x10380DC0", Slot = "43")]
		public override XmlNodeType MoveToContent()
		{
			return XmlNodeType.None;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x380FC0", Offset = "0x3803C0", VA = "0x10380FC0", Slot = "44")]
		public override void ReadStartElement()
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x380F00", Offset = "0x380300", VA = "0x10380F00", Slot = "45")]
		public override string ReadElementString()
		{
			return null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x380F40", Offset = "0x380340", VA = "0x10380F40", Slot = "46")]
		public override void ReadEndElement()
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x380CC0", Offset = "0x3800C0", VA = "0x10380CC0", Slot = "47")]
		public override bool IsStartElement(string localname, string ns)
		{
			return default(bool);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x380F80", Offset = "0x380380", VA = "0x10380F80", Slot = "48")]
		public override string ReadInnerXml()
		{
			return null;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x170000B6")]
		public override bool HasAttributes
		{
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0x381380", Offset = "0x380780", VA = "0x10381380", Slot = "49")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x380BD0", Offset = "0x37FFD0", VA = "0x10380BD0", Slot = "50")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		internal override XmlNamespaceManager NamespaceManager
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x381500", Offset = "0x380900", VA = "0x10381500", Slot = "51")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		internal override IDtdInfo DtdInfo
		{
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0x381300", Offset = "0x380700", VA = "0x10381300", Slot = "52")]
			get
			{
				return null;
			}
		}

		// Token: 0x040001FF RID: 511
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001FF")]
		private readonly XmlReader coreReader;

		// Token: 0x04000200 RID: 512
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000200")]
		private Task lastTask;
	}
}
