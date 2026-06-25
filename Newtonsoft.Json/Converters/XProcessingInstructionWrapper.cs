using System;
using System.Xml.Linq;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000CD RID: 205
	[Token(Token = "0x20000CD")]
	[Attribute(Name = "NullableAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x3F620", Offset = "0x3EA20")]
	internal class XProcessingInstructionWrapper : XObjectWrapper
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000111")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		private XProcessingInstruction ProcessingInstruction
		{
			[Token(Token = "0x60004AE")]
			[Address(RVA = "0x2ACB90", Offset = "0x2ABF90", VA = "0x102ACB90")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction)
		{
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000112")]
		public override string LocalName
		{
			[Token(Token = "0x60004B0")]
			[Address(RVA = "0x2ACB70", Offset = "0x2ABF70", VA = "0x102ACB70", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000113")]
		public override string Value
		{
			[Token(Token = "0x60004B1")]
			[Address(RVA = "0x2ACBF0", Offset = "0x2ABFF0", VA = "0x102ACBF0", Slot = "17")]
			get
			{
				return null;
			}
		}
	}
}
