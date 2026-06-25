using System;
using System.Collections.Generic;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000C3 RID: 195
	[Token(Token = "0x20000C3")]
	[Attribute(Name = "NullableAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	internal class XmlNodeWrapper : IXmlNode
	{
		// Token: 0x0600047D RID: 1149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047D")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XmlNodeWrapper(XmlNode node)
		{
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x170000E7")]
		public XmlNodeType NodeType
		{
			[Token(Token = "0x600047E")]
			[Address(RVA = "0x2121C0", Offset = "0x2115C0", VA = "0x102121C0", Slot = "4")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E8")]
		public virtual string LocalName
		{
			[Token(Token = "0x600047F")]
			[Address(RVA = "0x212130", Offset = "0x211530", VA = "0x10212130", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000E9")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public List<IXmlNode> ChildNodes
		{
			[Token(Token = "0x6000480")]
			[Address(RVA = "0x2AF7A0", Offset = "0x2AEBA0", VA = "0x102AF7A0", Slot = "6")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000481")]
		[Address(RVA = "0x2AF230", Offset = "0x2AE630", VA = "0x102AF230")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		internal static IXmlNode WrapNode(XmlNode node)
		{
			return null;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000EA")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public List<IXmlNode> Attributes
		{
			[Token(Token = "0x6000482")]
			[Address(RVA = "0x2AF320", Offset = "0x2AE720", VA = "0x102AF320", Slot = "7")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x170000EB")]
		private bool HasAttributes
		{
			[Token(Token = "0x6000483")]
			[Address(RVA = "0x2AFBA0", Offset = "0x2AEFA0", VA = "0x102AFBA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000EC")]
		public IXmlNode ParentNode
		{
			[Token(Token = "0x6000484")]
			[Address(RVA = "0x2AFC50", Offset = "0x2AF050", VA = "0x102AFC50", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000ED")]
		public string Value
		{
			[Token(Token = "0x6000485")]
			[Address(RVA = "0x212160", Offset = "0x211560", VA = "0x10212160", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000EE")]
		public string NamespaceUri
		{
			[Token(Token = "0x6000486")]
			[Address(RVA = "0x1EF920", Offset = "0x1EED20", VA = "0x101EF920", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400029A RID: 666
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400029A")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private readonly XmlNode _node;

		// Token: 0x0400029B RID: 667
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400029B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x4F230", Offset = "0x4E630")]
		private List<IXmlNode> _childNodes;

		// Token: 0x0400029C RID: 668
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400029C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x4F370", Offset = "0x4E770")]
		private List<IXmlNode> _attributes;
	}
}
