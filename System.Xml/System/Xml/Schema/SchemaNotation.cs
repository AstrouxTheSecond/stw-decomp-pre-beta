using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F6 RID: 502
	[Token(Token = "0x20001F6")]
	internal sealed class SchemaNotation
	{
		// Token: 0x060013A7 RID: 5031 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013A7")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal SchemaNotation(XmlQualifiedName name)
		{
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000575")]
		internal XmlQualifiedName Name
		{
			[Token(Token = "0x60013A8")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000576")]
		internal string SystemLiteral
		{
			[Token(Token = "0x60013A9")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60013AA")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000577")]
		internal string Pubid
		{
			[Token(Token = "0x60013AB")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60013AC")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x04000AD8 RID: 2776
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AD8")]
		private XmlQualifiedName name;

		// Token: 0x04000AD9 RID: 2777
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AD9")]
		private string systemLiteral;

		// Token: 0x04000ADA RID: 2778
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000ADA")]
		private string pubid;
	}
}
