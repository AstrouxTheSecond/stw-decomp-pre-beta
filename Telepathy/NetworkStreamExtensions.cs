using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000A")]
	public static class NetworkStreamExtensions
	{
		// Token: 0x06000027 RID: 39 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1045250", Offset = "0x1044650", VA = "0x11045250")]
		public static int ReadSafely(this NetworkStream stream, byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1045210", Offset = "0x1044610", VA = "0x11045210")]
		public static bool ReadExactly(this NetworkStream stream, byte[] buffer, int amount)
		{
			return default(bool);
		}
	}
}
