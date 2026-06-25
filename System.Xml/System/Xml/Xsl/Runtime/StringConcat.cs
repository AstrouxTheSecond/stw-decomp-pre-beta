using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000288 RID: 648
	[Token(Token = "0x2000288")]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
	public struct StringConcat
	{
		// Token: 0x06001A1D RID: 6685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A1D")]
		[Address(RVA = "0x102CBF0", Offset = "0x102BFF0", VA = "0x1102CBF0")]
		public void Clear()
		{
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0000AE30 File Offset: 0x00009030
		[Token(Token = "0x170006D7")]
		internal int Count
		{
			[Token(Token = "0x6001A1E")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A1F")]
		[Address(RVA = "0x102CD40", Offset = "0x102C140", VA = "0x1102CD40")]
		public string GetResult()
		{
			return null;
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001A20")]
		[Address(RVA = "0x102CC10", Offset = "0x102C010", VA = "0x1102CC10")]
		internal void ConcatNoDelimiter(string s)
		{
		}

		// Token: 0x04000E6C RID: 3692
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E6C")]
		private string s1;

		// Token: 0x04000E6D RID: 3693
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000E6D")]
		private string s2;

		// Token: 0x04000E6E RID: 3694
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E6E")]
		private string s3;

		// Token: 0x04000E6F RID: 3695
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000E6F")]
		private string s4;

		// Token: 0x04000E70 RID: 3696
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E70")]
		private string delimiter;

		// Token: 0x04000E71 RID: 3697
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000E71")]
		private List<string> strList;

		// Token: 0x04000E72 RID: 3698
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E72")]
		private int idxStr;
	}
}
