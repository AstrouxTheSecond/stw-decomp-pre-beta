using System;
using System.Collections;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000191 RID: 401
	[Token(Token = "0x2000191")]
	internal class ByteMatcher
	{
		// Token: 0x06000F72 RID: 3954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F72")]
		[Address(RVA = "0x996C80", Offset = "0x996080", VA = "0x10996C80")]
		public void AddMapping(TermInfoStrings key, byte[] val)
		{
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F73")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Sort()
		{
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0000C8B8 File Offset: 0x0000AAB8
		[Token(Token = "0x6000F74")]
		[Address(RVA = "0x997000", Offset = "0x996400", VA = "0x10997000")]
		public bool StartsWith(int c)
		{
			return default(bool);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		[Token(Token = "0x6000F75")]
		[Address(RVA = "0x996D70", Offset = "0x996170", VA = "0x10996D70")]
		public TermInfoStrings Match(char[] buffer, int offset, int length, out int used)
		{
			return TermInfoStrings.BackTab;
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F76")]
		[Address(RVA = "0x997070", Offset = "0x996470", VA = "0x10997070")]
		public ByteMatcher()
		{
		}

		// Token: 0x04000690 RID: 1680
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000690")]
		private Hashtable map;

		// Token: 0x04000691 RID: 1681
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000691")]
		private Hashtable starts;
	}
}
