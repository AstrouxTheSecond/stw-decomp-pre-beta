using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class XsdCachingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000760")]
		[Address(RVA = "0x68B0E0", Offset = "0x68A4E0", VA = "0x1068B0E0")]
		internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod)
		{
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000761")]
		[Address(RVA = "0x68A330", Offset = "0x689730", VA = "0x1068A330")]
		private void Init()
		{
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000762")]
		[Address(RVA = "0x68ADB0", Offset = "0x68A1B0", VA = "0x1068ADB0")]
		internal void Reset(XmlReader reader)
		{
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CF")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x6000763")]
			[Address(RVA = "0x452670", Offset = "0x451A70", VA = "0x10452670", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00004A40 File Offset: 0x00002C40
		[Token(Token = "0x170001D0")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x6000764")]
			[Address(RVA = "0x68B240", Offset = "0x68A640", VA = "0x1068B240", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D1")]
		public override string Name
		{
			[Token(Token = "0x6000765")]
			[Address(RVA = "0x68B1F0", Offset = "0x68A5F0", VA = "0x1068B1F0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D2")]
		public override string LocalName
		{
			[Token(Token = "0x6000766")]
			[Address(RVA = "0x68B1D0", Offset = "0x68A5D0", VA = "0x1068B1D0", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D3")]
		public override string NamespaceURI
		{
			[Token(Token = "0x6000767")]
			[Address(RVA = "0x68B220", Offset = "0x68A620", VA = "0x1068B220", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D4")]
		public override string Prefix
		{
			[Token(Token = "0x6000768")]
			[Address(RVA = "0x68B260", Offset = "0x68A660", VA = "0x1068B260", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D5")]
		public override string Value
		{
			[Token(Token = "0x6000769")]
			[Address(RVA = "0x68B280", Offset = "0x68A680", VA = "0x1068B280", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00004A58 File Offset: 0x00002C58
		[Token(Token = "0x170001D6")]
		public override int Depth
		{
			[Token(Token = "0x600076A")]
			[Address(RVA = "0x68B170", Offset = "0x68A570", VA = "0x1068B170", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D7")]
		public override string BaseURI
		{
			[Token(Token = "0x600076B")]
			[Address(RVA = "0x211FB0", Offset = "0x2113B0", VA = "0x10211FB0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00004A70 File Offset: 0x00002C70
		[Token(Token = "0x170001D8")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x600076C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x170001D9")]
		public override bool IsDefault
		{
			[Token(Token = "0x600076D")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x170001DA")]
		public override char QuoteChar
		{
			[Token(Token = "0x600076E")]
			[Address(RVA = "0x212260", Offset = "0x211660", VA = "0x10212260", Slot = "16")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[Token(Token = "0x170001DB")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x600076F")]
			[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001DC")]
		public override string XmlLang
		{
			[Token(Token = "0x6000770")]
			[Address(RVA = "0x2122C0", Offset = "0x2116C0", VA = "0x102122C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00004AD0 File Offset: 0x00002CD0
		[Token(Token = "0x170001DD")]
		public override int AttributeCount
		{
			[Token(Token = "0x6000771")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000772")]
		[Address(RVA = "0x68A130", Offset = "0x689530", VA = "0x1068A130", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000773")]
		[Address(RVA = "0x68A230", Offset = "0x689630", VA = "0x1068A230", Slot = "23")]
		public override string GetAttribute(string name, string namespaceURI)
		{
			return null;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000774")]
		[Address(RVA = "0x68A1A0", Offset = "0x6895A0", VA = "0x1068A1A0", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00004AE8 File Offset: 0x00002CE8
		[Token(Token = "0x6000775")]
		[Address(RVA = "0x68A520", Offset = "0x689920", VA = "0x1068A520", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000776")]
		[Address(RVA = "0x68A490", Offset = "0x689890", VA = "0x1068A490", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00004B00 File Offset: 0x00002D00
		[Token(Token = "0x6000777")]
		[Address(RVA = "0x68A5E0", Offset = "0x6899E0", VA = "0x1068A5E0", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00004B18 File Offset: 0x00002D18
		[Token(Token = "0x6000778")]
		[Address(RVA = "0x68A630", Offset = "0x689A30", VA = "0x1068A630", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00004B30 File Offset: 0x00002D30
		[Token(Token = "0x6000779")]
		[Address(RVA = "0x68A590", Offset = "0x689990", VA = "0x1068A590", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00004B48 File Offset: 0x00002D48
		[Token(Token = "0x600077A")]
		[Address(RVA = "0x68A700", Offset = "0x689B00", VA = "0x1068A700", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x68AD60", Offset = "0x68A160", VA = "0x1068AD60")]
		internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos)
		{
			return null;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x68AF70", Offset = "0x68A370", VA = "0x1068AF70")]
		internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue)
		{
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x68AC40", Offset = "0x68A040", VA = "0x1068AC40")]
		internal void RecordEndElementNode()
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00004B60 File Offset: 0x00002D60
		[Token(Token = "0x170001DE")]
		public override bool EOF
		{
			[Token(Token = "0x600077E")]
			[Address(RVA = "0x68B190", Offset = "0x68A590", VA = "0x1068B190", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077F")]
		[Address(RVA = "0x689F30", Offset = "0x689330", VA = "0x10689F30", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00004B78 File Offset: 0x00002D78
		[Token(Token = "0x170001DF")]
		public override ReadState ReadState
		{
			[Token(Token = "0x6000780")]
			[Address(RVA = "0x1EF990", Offset = "0x1EED90", VA = "0x101EF990", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000781")]
		[Address(RVA = "0x68AE60", Offset = "0x68A260", VA = "0x1068AE60", Slot = "35")]
		public override void Skip()
		{
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E0")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x6000782")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000783")]
		[Address(RVA = "0x211B90", Offset = "0x210F90", VA = "0x10211B90", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x68ADD0", Offset = "0x68A1D0", VA = "0x1068ADD0", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00004B90 File Offset: 0x00002D90
		[Token(Token = "0x6000785")]
		[Address(RVA = "0x68A670", Offset = "0x689A70", VA = "0x1068A670", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00004BA8 File Offset: 0x00002DA8
		[Token(Token = "0x170001E1")]
		int IXmlLineInfo.LineNumber
		{
			[Token(Token = "0x6000786")]
			[Address(RVA = "0x68B0A0", Offset = "0x68A4A0", VA = "0x1068B0A0", Slot = "53")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x170001E2")]
		int IXmlLineInfo.LinePosition
		{
			[Token(Token = "0x6000787")]
			[Address(RVA = "0x68B0C0", Offset = "0x68A4C0", VA = "0x1068B0C0", Slot = "54")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000788")]
		[Address(RVA = "0x68AE20", Offset = "0x68A220", VA = "0x1068AE20")]
		internal void SetToReplayMode()
		{
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000789")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal XmlReader GetCoreReader()
		{
			return null;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078A")]
		[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
		internal IXmlLineInfo GetLineInfo()
		{
			return null;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078B")]
		[Address(RVA = "0x689F10", Offset = "0x689310", VA = "0x10689F10")]
		private void ClearAttributesInfo()
		{
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078C")]
		[Address(RVA = "0x689C80", Offset = "0x689080", VA = "0x10689C80")]
		private ValidatingReaderNodeData AddAttribute(int attIndex)
		{
			return null;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078D")]
		[Address(RVA = "0x689DC0", Offset = "0x6891C0", VA = "0x10689DC0")]
		private ValidatingReaderNodeData AddContent(XmlNodeType nodeType)
		{
			return null;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078E")]
		[Address(RVA = "0x68A9A0", Offset = "0x689DA0", VA = "0x1068A9A0")]
		private void RecordAttributes()
		{
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x68A080", Offset = "0x689480", VA = "0x1068A080")]
		private int GetAttributeIndexWithoutPrefix(string name)
		{
			return 0;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00004BF0 File Offset: 0x00002DF0
		[Token(Token = "0x6000790")]
		[Address(RVA = "0x689FE0", Offset = "0x6893E0", VA = "0x10689FE0")]
		private int GetAttributeIndexWithPrefix(string name)
		{
			return 0;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000791")]
		[Address(RVA = "0x689F70", Offset = "0x689370", VA = "0x10689F70")]
		private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth)
		{
			return null;
		}

		// Token: 0x04000480 RID: 1152
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000480")]
		private XmlReader coreReader;

		// Token: 0x04000481 RID: 1153
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000481")]
		private XmlNameTable coreReaderNameTable;

		// Token: 0x04000482 RID: 1154
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000482")]
		private ValidatingReaderNodeData[] contentEvents;

		// Token: 0x04000483 RID: 1155
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000483")]
		private ValidatingReaderNodeData[] attributeEvents;

		// Token: 0x04000484 RID: 1156
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000484")]
		private ValidatingReaderNodeData cachedNode;

		// Token: 0x04000485 RID: 1157
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000485")]
		private XsdCachingReader.CachingReaderState cacheState;

		// Token: 0x04000486 RID: 1158
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000486")]
		private int contentIndex;

		// Token: 0x04000487 RID: 1159
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000487")]
		private int attributeCount;

		// Token: 0x04000488 RID: 1160
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000488")]
		private bool returnOriginalStringValues;

		// Token: 0x04000489 RID: 1161
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000489")]
		private CachingEventHandler cacheHandler;

		// Token: 0x0400048A RID: 1162
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400048A")]
		private int currentAttrIndex;

		// Token: 0x0400048B RID: 1163
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400048B")]
		private int currentContentIndex;

		// Token: 0x0400048C RID: 1164
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400048C")]
		private bool readAhead;

		// Token: 0x0400048D RID: 1165
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400048D")]
		private IXmlLineInfo lineInfo;

		// Token: 0x0400048E RID: 1166
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400048E")]
		private ValidatingReaderNodeData textNode;

		// Token: 0x0200009F RID: 159
		[Token(Token = "0x200009F")]
		private enum CachingReaderState
		{
			// Token: 0x04000490 RID: 1168
			[Token(Token = "0x4000490")]
			None,
			// Token: 0x04000491 RID: 1169
			[Token(Token = "0x4000491")]
			Init,
			// Token: 0x04000492 RID: 1170
			[Token(Token = "0x4000492")]
			Record,
			// Token: 0x04000493 RID: 1171
			[Token(Token = "0x4000493")]
			Replay,
			// Token: 0x04000494 RID: 1172
			[Token(Token = "0x4000494")]
			ReaderClosed,
			// Token: 0x04000495 RID: 1173
			[Token(Token = "0x4000495")]
			Error
		}
	}
}
