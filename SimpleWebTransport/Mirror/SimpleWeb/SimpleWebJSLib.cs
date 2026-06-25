using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000007")]
	internal static class SimpleWebJSLib
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xFEFCF0", Offset = "0xFEF0F0", VA = "0x10FEFCF0")]
		internal static bool IsConnected(int index)
		{
			return default(bool);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xFEFC50", Offset = "0xFEF050", VA = "0x10FEFC50")]
		internal static int Connect(string address, Action<int> openCallback, Action<int> closeCallBack, Action<int, IntPtr, int> messageCallback, Action<int> errorCallback)
		{
			return 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xFEFCA0", Offset = "0xFEF0A0", VA = "0x10FEFCA0")]
		internal static void Disconnect(int index)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000021")]
		[Address(RVA = "0xFEFD40", Offset = "0xFEF140", VA = "0x10FEFD40")]
		internal static bool Send(int index, byte[] array, int offset, int length)
		{
			return default(bool);
		}
	}
}
