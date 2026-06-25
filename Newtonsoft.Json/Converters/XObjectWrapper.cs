using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XObjectWrapper : IXmlNode
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B8")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public XObjectWrapper(XObject xmlObject)
		{
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000118")]
		public object WrappedNode
		{
			[Token(Token = "0x60004B9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x17000119")]
		public virtual XmlNodeType NodeType
		{
			[Token(Token = "0x60004BA")]
			[Address(RVA = "0x2ACB40", Offset = "0x2ABF40", VA = "0x102ACB40", Slot = "12")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011A")]
		public virtual string LocalName
		{
			[Token(Token = "0x60004BB")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public virtual List<IXmlNode> ChildNodes
		{
			[Token(Token = "0x60004BC")]
			[Address(RVA = "0x2ACAF0", Offset = "0x2ABEF0", VA = "0x102ACAF0", Slot = "14")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		public virtual List<IXmlNode> Attributes
		{
			[Token(Token = "0x60004BD")]
			[Address(RVA = "0x2ACAA0", Offset = "0x2ABEA0", VA = "0x102ACAA0", Slot = "15")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011D")]
		public virtual IXmlNode ParentNode
		{
			[Token(Token = "0x60004BE")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011E")]
		public virtual string Value
		{
			[Token(Token = "0x60004BF")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011F")]
		public virtual string NamespaceUri
		{
			[Token(Token = "0x60004C0")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x040002A0 RID: 672
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A0")]
		private readonly XObject _xmlObject;
	}
}
