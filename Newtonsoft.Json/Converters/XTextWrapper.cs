using System;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CB RID: 203
	[Token(Token = "0x20000CB")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class XTextWrapper : XObjectWrapper
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private XText Text
		{
			[Token(Token = "0x60004A6")]
			[Address(RVA = "0x2ACC70", Offset = "0x2AC070", VA = "0x102ACC70")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XTextWrapper(XText text)
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010C")]
		public override string Value
		{
			[Token(Token = "0x60004A8")]
			[Address(RVA = "0x2ACCD0", Offset = "0x2AC0D0", VA = "0x102ACCD0", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010D")]
		public override IXmlNode ParentNode
		{
			[Token(Token = "0x60004A9")]
			[Address(RVA = "0x2ACC10", Offset = "0x2AC010", VA = "0x102ACC10", Slot = "16")]
			get
			{
				return null;
			}
		}
	}
}
