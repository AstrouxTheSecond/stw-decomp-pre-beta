using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000046 RID: 70
	[Token(Token = "0x2000046")]
	internal class CFRunLoop : CFObject
	{
		// Token: 0x060000ED RID: 237
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x5D5570", Offset = "0x5D4970", VA = "0x105D5570")]
		private static extern void CFRunLoopAddSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x060000EE RID: 238
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x5D5630", Offset = "0x5D4A30", VA = "0x105D5630")]
		private static extern void CFRunLoopRemoveSource(IntPtr rl, IntPtr source, IntPtr mode);

		// Token: 0x060000EF RID: 239
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x5D5690", Offset = "0x5D4A90", VA = "0x105D5690")]
		private static extern int CFRunLoopRunInMode(IntPtr mode, double seconds, bool returnAfterSourceHandled);

		// Token: 0x060000F0 RID: 240
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x5D55D0", Offset = "0x5D49D0", VA = "0x105D55D0")]
		private static extern IntPtr CFRunLoopGetCurrent();

		// Token: 0x060000F1 RID: 241
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x5D5700", Offset = "0x5D4B00", VA = "0x105D5700")]
		private static extern void CFRunLoopStop(IntPtr rl);

		// Token: 0x060000F2 RID: 242 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x5D2650", Offset = "0x5D1A50", VA = "0x105D2650")]
		public CFRunLoop(IntPtr handle, bool own)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000010")]
		public static CFRunLoop CurrentRunLoop
		{
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0x5D58C0", Offset = "0x5D4CC0", VA = "0x105D58C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x5D54F0", Offset = "0x5D48F0", VA = "0x105D54F0")]
		public void AddSource(IntPtr source, CFString mode)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x5D5760", Offset = "0x5D4B60", VA = "0x105D5760")]
		public void RemoveSource(IntPtr source, CFString mode)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x5D57E0", Offset = "0x5D4BE0", VA = "0x105D57E0")]
		public int RunInMode(CFString mode, double seconds, bool returnAfterSourceHandled)
		{
			return 0;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x5D5860", Offset = "0x5D4C60", VA = "0x105D5860")]
		public void Stop()
		{
		}
	}
}
