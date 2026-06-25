using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.LowLevel
{
	// Token: 0x02000144 RID: 324
	[Token(Token = "0x2000144")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x25BA0", Offset = "0x24FA0")]
	public class PlayerLoop
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x000062A0 File Offset: 0x000044A0
		[Token(Token = "0x6000804")]
		[Address(RVA = "0xA9B580", Offset = "0xA9A980", VA = "0x10A9B580")]
		public static PlayerLoopSystem GetCurrentPlayerLoop()
		{
			return default(PlayerLoopSystem);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000805")]
		[Address(RVA = "0xA9B880", Offset = "0xA9AC80", VA = "0x10A9B880")]
		public static void SetPlayerLoop(PlayerLoopSystem loop)
		{
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000062B8 File Offset: 0x000044B8
		[Token(Token = "0x6000806")]
		[Address(RVA = "0xA9B750", Offset = "0xA9AB50", VA = "0x10A9B750")]
		private static int PlayerLoopSystemToInternal(PlayerLoopSystem sys, ref List<PlayerLoopSystemInternal> internalSys)
		{
			return 0;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000062D0 File Offset: 0x000044D0
		[Token(Token = "0x6000807")]
		[Address(RVA = "0xA9B5F0", Offset = "0xA9A9F0", VA = "0x10A9B5F0")]
		private static PlayerLoopSystem InternalToPlayerLoopSystem(PlayerLoopSystemInternal[] internalSys, ref int offset)
		{
			return default(PlayerLoopSystem);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000808")]
		[Address(RVA = "0xA9B560", Offset = "0xA9A960", VA = "0x10A9B560")]
		[NativeMethod]
		private static PlayerLoopSystemInternal[] GetCurrentPlayerLoopInternal()
		{
			return null;
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000809")]
		[Address(RVA = "0xA9B850", Offset = "0xA9AC50", VA = "0x10A9B850")]
		[NativeMethod]
		private static void SetPlayerLoopInternal(PlayerLoopSystemInternal[] loop)
		{
		}
	}
}
