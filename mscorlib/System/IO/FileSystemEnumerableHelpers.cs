using System;
using Cpp2IlInjected;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x02000280 RID: 640
	[Token(Token = "0x2000280")]
	internal static class FileSystemEnumerableHelpers
	{
		// Token: 0x06001664 RID: 5732 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
		[Token(Token = "0x6001664")]
		[Address(RVA = "0x7ECB40", Offset = "0x7EBF40", VA = "0x107ECB40")]
		internal static bool IsDir(Win32Native.WIN32_FIND_DATA data)
		{
			return default(bool);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		[Token(Token = "0x6001665")]
		[Address(RVA = "0x7ECBC0", Offset = "0x7EBFC0", VA = "0x107ECBC0")]
		internal static bool IsFile(Win32Native.WIN32_FIND_DATA data)
		{
			return default(bool);
		}
	}
}
