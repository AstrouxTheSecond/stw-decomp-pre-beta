using System;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000D0 RID: 208
	[Token(Token = "0x20000D0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	internal class XAttributeWrapper : XObjectWrapper
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000120")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private XAttribute Attribute
		{
			[Token(Token = "0x60004C1")]
			[Address(RVA = "0x2AB9F0", Offset = "0x2AADF0", VA = "0x102AB9F0")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XAttributeWrapper(XAttribute attribute)
		{
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000121")]
		public override string Value
		{
			[Token(Token = "0x60004C3")]
			[Address(RVA = "0x2ABB10", Offset = "0x2AAF10", VA = "0x102ABB10", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000122")]
		public override string LocalName
		{
			[Token(Token = "0x60004C4")]
			[Address(RVA = "0x2ABA50", Offset = "0x2AAE50", VA = "0x102ABA50", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000123")]
		public override string NamespaceUri
		{
			[Token(Token = "0x60004C5")]
			[Address(RVA = "0x2ABA80", Offset = "0x2AAE80", VA = "0x102ABA80", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000124")]
		public override IXmlNode ParentNode
		{
			[Token(Token = "0x60004C6")]
			[Address(RVA = "0x2ABAB0", Offset = "0x2AAEB0", VA = "0x102ABAB0", Slot = "16")]
			get
			{
				return null;
			}
		}
	}
}
