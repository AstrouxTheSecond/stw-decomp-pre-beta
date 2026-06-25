using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal class AndroidJavaRunnableProxy : AndroidJavaProxy
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1039450", Offset = "0x1038850", VA = "0x11039450")]
		public AndroidJavaRunnableProxy(AndroidJavaRunnable runnable)
		{
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000004")]
		private AndroidJavaRunnable mRunnable;
	}
}
