using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000329 RID: 809
	[Token(Token = "0x2000329")]
	internal static class ThreadPoolGlobals
	{
		// Token: 0x06001C6D RID: 7277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C6D")]
		[Address(RVA = "0x9D59F0", Offset = "0x9D4DF0", VA = "0x109D59F0")]
		static ThreadPoolGlobals()
		{
		}

		// Token: 0x04000FC8 RID: 4040
		[Token(Token = "0x4000FC8")]
		public static uint tpQuantum;

		// Token: 0x04000FC9 RID: 4041
		[Token(Token = "0x4000FC9")]
		public static int processorCount;

		// Token: 0x04000FCA RID: 4042
		[Token(Token = "0x4000FCA")]
		public static bool tpHosted;

		// Token: 0x04000FCB RID: 4043
		[Token(Token = "0x4000FCB")]
		public static bool vmTpInitialized;

		// Token: 0x04000FCC RID: 4044
		[Token(Token = "0x4000FCC")]
		public static bool enableWorkerTracking;

		// Token: 0x04000FCD RID: 4045
		[Token(Token = "0x4000FCD")]
		public static ThreadPoolWorkQueue workQueue;
	}
}
