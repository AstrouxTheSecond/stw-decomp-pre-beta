using System;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace System.Threading
{
	// Token: 0x0200033C RID: 828
	[Token(Token = "0x200033C")]
	internal static class NativeEventCalls
	{
		// Token: 0x06001CD8 RID: 7384 RVA: 0x00012D20 File Offset: 0x00010F20
		[Token(Token = "0x6001CD8")]
		[Address(RVA = "0x8889A0", Offset = "0x887DA0", VA = "0x108889A0")]
		public static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out int errorCode)
		{
			return 0;
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00012D38 File Offset: 0x00010F38
		[Token(Token = "0x6001CD9")]
		[Address(RVA = "0x888AB0", Offset = "0x887EB0", VA = "0x10888AB0")]
		public static bool SetEvent(SafeWaitHandle handle)
		{
			return default(bool);
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00012D50 File Offset: 0x00010F50
		[Token(Token = "0x6001CDA")]
		[Address(RVA = "0x888AA0", Offset = "0x887EA0", VA = "0x10888AA0")]
		private static bool SetEvent_internal(IntPtr handle)
		{
			return default(bool);
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x00012D68 File Offset: 0x00010F68
		[Token(Token = "0x6001CDB")]
		[Address(RVA = "0x8889D0", Offset = "0x887DD0", VA = "0x108889D0")]
		public static bool ResetEvent(SafeWaitHandle handle)
		{
			return default(bool);
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x00012D80 File Offset: 0x00010F80
		[Token(Token = "0x6001CDC")]
		[Address(RVA = "0x8889C0", Offset = "0x887DC0", VA = "0x108889C0")]
		private static bool ResetEvent_internal(IntPtr handle)
		{
			return default(bool);
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CDD")]
		[Address(RVA = "0x888990", Offset = "0x887D90", VA = "0x10888990")]
		public static void CloseEvent_internal(IntPtr handle)
		{
		}
	}
}
