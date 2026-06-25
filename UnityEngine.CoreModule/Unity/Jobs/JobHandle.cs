using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace Unity.Jobs
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[NativeType]
	public struct JobHandle
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0xA945B0", Offset = "0xA939B0", VA = "0x10A945B0")]
		[NativeMethod]
		public static void ScheduleBatchedJobs()
		{
		}

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000C")]
		internal IntPtr jobGroup;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400000D")]
		internal int version;
	}
}
