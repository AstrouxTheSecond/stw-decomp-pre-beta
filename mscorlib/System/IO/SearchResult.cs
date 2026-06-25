using System;
using Cpp2IlInjected;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x0200027F RID: 639
	[Token(Token = "0x200027F")]
	internal sealed class SearchResult
	{
		// Token: 0x06001661 RID: 5729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001661")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		internal SearchResult(string fullPath, string userPath, Win32Native.WIN32_FIND_DATA findData)
		{
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000299")]
		internal string UserPath
		{
			[Token(Token = "0x6001662")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700029A")]
		internal Win32Native.WIN32_FIND_DATA FindData
		{
			[Token(Token = "0x6001663")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000BB6 RID: 2998
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BB6")]
		private string fullPath;

		// Token: 0x04000BB7 RID: 2999
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000BB7")]
		private string userPath;

		// Token: 0x04000BB8 RID: 3000
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BB8")]
		private Win32Native.WIN32_FIND_DATA findData;
	}
}
