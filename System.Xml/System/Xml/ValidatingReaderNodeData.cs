using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000058")]
	internal class ValidatingReaderNodeData
	{
		// Token: 0x06000275 RID: 629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000275")]
		[Address(RVA = "0x37E390", Offset = "0x37D790", VA = "0x1037E390")]
		public ValidatingReaderNodeData()
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x37E370", Offset = "0x37D770", VA = "0x1037E370")]
		public ValidatingReaderNodeData(XmlNodeType nodeType)
		{
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000095")]
		public string LocalName
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000278")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000096")]
		public string Namespace
		{
			[Token(Token = "0x6000279")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600027A")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000097")]
		public string Prefix
		{
			[Token(Token = "0x600027B")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600027C")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x37E1E0", Offset = "0x37D5E0", VA = "0x1037E1E0")]
		public string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			return null;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600027E RID: 638 RVA: 0x000030C0 File Offset: 0x000012C0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000098")]
		public int Depth
		{
			[Token(Token = "0x600027E")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600027F")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000281 RID: 641 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000099")]
		public string RawValue
		{
			[Token(Token = "0x6000280")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000281")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009A")]
		public string OriginalStringValue
		{
			[Token(Token = "0x6000282")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000283 RID: 643 RVA: 0x000030D8 File Offset: 0x000012D8
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009B")]
		public XmlNodeType NodeType
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return XmlNodeType.None;
			}
			[Token(Token = "0x6000284")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009C")]
		public AttributePSVIInfo AttInfo
		{
			[Token(Token = "0x6000285")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000286")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000287 RID: 647 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x1700009D")]
		public int LineNumber
		{
			[Token(Token = "0x6000287")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x1700009E")]
		public int LinePosition
		{
			[Token(Token = "0x6000288")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x37E150", Offset = "0x37D550", VA = "0x1037E150")]
		internal void Clear(XmlNodeType nodeType)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x37E2F0", Offset = "0x37D6F0", VA = "0x1037E2F0")]
		internal void SetLineInfo(int lineNo, int linePos)
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x37E310", Offset = "0x37D710", VA = "0x1037E310")]
		internal void SetLineInfo(IXmlLineInfo lineInfo)
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x37E2A0", Offset = "0x37D6A0", VA = "0x1037E2A0")]
		internal void SetItemData(string localName, string prefix, string ns, int depth)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x37E260", Offset = "0x37D660", VA = "0x1037E260")]
		internal void SetItemData(string value)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x37E280", Offset = "0x37D680", VA = "0x1037E280")]
		internal void SetItemData(string value, string originalStringValue)
		{
		}

		// Token: 0x040001EA RID: 490
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EA")]
		private string localName;

		// Token: 0x040001EB RID: 491
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001EB")]
		private string namespaceUri;

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001EC")]
		private string prefix;

		// Token: 0x040001ED RID: 493
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001ED")]
		private string nameWPrefix;

		// Token: 0x040001EE RID: 494
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001EE")]
		private string rawValue;

		// Token: 0x040001EF RID: 495
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001EF")]
		private string originalStringValue;

		// Token: 0x040001F0 RID: 496
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001F0")]
		private int depth;

		// Token: 0x040001F1 RID: 497
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001F1")]
		private AttributePSVIInfo attributePSVIInfo;

		// Token: 0x040001F2 RID: 498
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001F2")]
		private XmlNodeType nodeType;

		// Token: 0x040001F3 RID: 499
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001F3")]
		private int lineNo;

		// Token: 0x040001F4 RID: 500
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001F4")]
		private int linePos;
	}
}
