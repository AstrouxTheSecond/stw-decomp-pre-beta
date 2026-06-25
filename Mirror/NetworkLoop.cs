using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.LowLevel;

namespace Mirror
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x2000036")]
	public static class NetworkLoop
	{
		// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x640AD0", Offset = "0x63FED0", VA = "0x10640AD0")]
		[RuntimeInitializeOnLoadMethod]
		private static void ResetStatics()
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x640890", Offset = "0x63FC90", VA = "0x10640890")]
		internal static int FindPlayerLoopEntryIndex(PlayerLoopSystem.UpdateFunction function, PlayerLoopSystem playerLoop, Type playerLoopSystemType)
		{
			return 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x640700", Offset = "0x63FB00", VA = "0x10640700")]
		internal static bool AddToPlayerLoop(PlayerLoopSystem.UpdateFunction function, Type ownerType, ref PlayerLoopSystem playerLoop, Type playerLoopSystemType, NetworkLoop.AddMode addMode)
		{
			return default(bool);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x640B10", Offset = "0x63FF10", VA = "0x10640B10")]
		[RuntimeInitializeOnLoadMethod]
		private static void RuntimeInitializeOnLoad()
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x6409B0", Offset = "0x63FDB0", VA = "0x106409B0")]
		private static void NetworkEarlyUpdate()
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x640A40", Offset = "0x63FE40", VA = "0x10640A40")]
		private static void NetworkLateUpdate()
		{
		}

		// Token: 0x040000B7 RID: 183
		[Token(Token = "0x40000A6")]
		public static Action OnEarlyUpdate;

		// Token: 0x040000B8 RID: 184
		[Token(Token = "0x40000A7")]
		public static Action OnLateUpdate;

		// Token: 0x02000040 RID: 64
		[Token(Token = "0x2000076")]
		internal enum AddMode
		{
			// Token: 0x040000BA RID: 186
			[Token(Token = "0x4000152")]
			Beginning,
			// Token: 0x040000BB RID: 187
			[Token(Token = "0x4000153")]
			End
		}

		// Token: 0x02000041 RID: 65
		[Token(Token = "0x2000077")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003E6")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x06000172 RID: 370 RVA: 0x000026D0 File Offset: 0x000008D0
			[Token(Token = "0x60003E7")]
			[Address(RVA = "0x645A20", Offset = "0x644E20", VA = "0x10645A20")]
			internal bool <FindPlayerLoopEntryIndex>b__0(PlayerLoopSystem elem)
			{
				return default(bool);
			}

			// Token: 0x040000BC RID: 188
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000154")]
			public PlayerLoopSystem.UpdateFunction function;
		}
	}
}
