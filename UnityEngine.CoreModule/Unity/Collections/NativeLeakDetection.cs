using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Unity.Collections
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	public static class NativeLeakDetection
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0xA9AA80", Offset = "0xA99E80", VA = "0x10A9AA80")]
		[RuntimeInitializeOnLoadMethod]
		private static void Initialize()
		{
		}

		// Token: 0x04000015 RID: 21
		[Token(Token = "0x4000015")]
		private static int s_NativeLeakDetectionMode;
	}
}
