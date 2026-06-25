using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace System.Net.Sockets
{
	// Token: 0x02000201 RID: 513
	[Token(Token = "0x2000201")]
	internal sealed class SafeSocketHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06000C76 RID: 3190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C76")]
		[Address(RVA = "0x742E30", Offset = "0x742230", VA = "0x10742E30")]
		public SafeSocketHandle(IntPtr preexistingHandle, bool ownsHandle)
		{
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00006918 File Offset: 0x00004B18
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0x7427E0", Offset = "0x741BE0", VA = "0x107427E0", Slot = "7")]
		protected override bool ReleaseHandle()
		{
			return default(bool);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C78")]
		[Address(RVA = "0x7425A0", Offset = "0x7419A0", VA = "0x107425A0")]
		public void RegisterForBlockingSyscall()
		{
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C79")]
		[Address(RVA = "0x742C60", Offset = "0x742060", VA = "0x10742C60")]
		public void UnRegisterForBlockingSyscall()
		{
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C7A")]
		[Address(RVA = "0x742DE0", Offset = "0x7421E0", VA = "0x10742DE0")]
		static SafeSocketHandle()
		{
		}

		// Token: 0x0400091B RID: 2331
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400091B")]
		private List<Thread> blocking_threads;

		// Token: 0x0400091C RID: 2332
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400091C")]
		private Dictionary<Thread, StackTrace> threads_stacktraces;

		// Token: 0x0400091D RID: 2333
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400091D")]
		private bool in_cleanup;

		// Token: 0x0400091E RID: 2334
		[Token(Token = "0x400091E")]
		private const int SOCKET_CLOSED = 10004;

		// Token: 0x0400091F RID: 2335
		[Token(Token = "0x400091F")]
		private const int ABORT_RETRIES = 10;

		// Token: 0x04000920 RID: 2336
		[Token(Token = "0x4000920")]
		private static bool THROW_ON_ABORT_RETRIES;
	}
}
