using System;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CC RID: 204
	[Token(Token = "0x20000CC")]
	[Attribute(Name = "NullableAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	internal class XCommentWrapper : XObjectWrapper
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010E")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private XComment Text
		{
			[Token(Token = "0x60004AA")]
			[Address(RVA = "0x2ABB90", Offset = "0x2AAF90", VA = "0x102ABB90")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XCommentWrapper(XComment text)
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700010F")]
		public override string Value
		{
			[Token(Token = "0x60004AC")]
			[Address(RVA = "0x2ABBF0", Offset = "0x2AAFF0", VA = "0x102ABBF0", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000110")]
		public override IXmlNode ParentNode
		{
			[Token(Token = "0x60004AD")]
			[Address(RVA = "0x2ABB30", Offset = "0x2AAF30", VA = "0x102ABB30", Slot = "16")]
			get
			{
				return null;
			}
		}
	}
}
