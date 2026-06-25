using System;
using System.Xml;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x6593E0", Offset = "0x6587E0", VA = "0x106593E0")]
		public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent)
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000026")]
		public override string Value
		{
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x6596B0", Offset = "0x658AB0", VA = "0x106596B0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x658F20", Offset = "0x658320", VA = "0x10658F20", Slot = "23")]
		public override XPathNavigator Clone()
		{
			return null;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x17000027")]
		public override XPathNodeType NodeType
		{
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x659630", Offset = "0x658A30", VA = "0x10659630", Slot = "24")]
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000028")]
		public override string LocalName
		{
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x659570", Offset = "0x658970", VA = "0x10659570", Slot = "25")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000029")]
		public override string NamespaceURI
		{
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x6595F0", Offset = "0x6589F0", VA = "0x106595F0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002A")]
		public override string Prefix
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x659670", Offset = "0x658A70", VA = "0x10659670", Slot = "27")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002B")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x6595B0", Offset = "0x6589B0", VA = "0x106595B0", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x659050", Offset = "0x658450", VA = "0x10659050", Slot = "30")]
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return default(bool);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x659210", Offset = "0x658610", VA = "0x10659210", Slot = "31")]
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			return default(bool);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x659360", Offset = "0x658760", VA = "0x10659360", Slot = "32")]
		public override bool MoveToParent()
		{
			return default(bool);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x658FE0", Offset = "0x6583E0", VA = "0x10658FE0", Slot = "33")]
		public override bool IsSamePosition(XPathNavigator other)
		{
			return default(bool);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002C")]
		public override object UnderlyingObject
		{
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x37F3C0", Offset = "0x37E7C0", VA = "0x1037F3C0", Slot = "28")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x1700002D")]
		public int LineNumber
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x659450", Offset = "0x658850", VA = "0x10659450", Slot = "35")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x1700002E")]
		public int LinePosition
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x6594D0", Offset = "0x6588D0", VA = "0x106594D0", Slot = "36")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x658FD0", Offset = "0x6583D0", VA = "0x10658FD0")]
		public int GetPositionHashCode()
		{
			return 0;
		}

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000099")]
		private XPathNode[] pageCurrent;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400009A")]
		private XPathNode[] pageParent;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009B")]
		private int idxCurrent;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400009C")]
		private int idxParent;
	}
}
