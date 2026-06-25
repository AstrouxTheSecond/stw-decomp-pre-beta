using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000032")]
	public static class NetworkDiagnostics
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600011D RID: 285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public static event Action<NetworkDiagnostics.MessageInfo> OutMessageEvent
		{
			[Token(Token = "0x6000107")]
			[Address(RVA = "0x63D500", Offset = "0x63C900", VA = "0x1063D500")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000108")]
			[Address(RVA = "0x63D610", Offset = "0x63CA10", VA = "0x1063D610")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		public static event Action<NetworkDiagnostics.MessageInfo> InMessageEvent
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0x63D470", Offset = "0x63C870", VA = "0x1063D470")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0x63D580", Offset = "0x63C980", VA = "0x1063D580")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x63D430", Offset = "0x63C830", VA = "0x1063D430")]
		[RuntimeInitializeOnLoadMethod]
		private static void ResetStatics()
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x2E87E0", Offset = "0x2E7BE0", VA = "0x102E87E0")]
		internal static void OnSend<T>(T message, int channel, int bytes, int count) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x2E79D0", Offset = "0x2E6DD0", VA = "0x102E79D0")]
		internal static void OnReceive<T>(T message, int channel, int bytes) where T : struct, NetworkMessage
		{
		}

		// Token: 0x04000092 RID: 146
		[Token(Token = "0x4000085")]
		[CompilerGenerated]
		private static Action<NetworkDiagnostics.MessageInfo> OutMessageEvent;

		// Token: 0x04000093 RID: 147
		[Token(Token = "0x4000086")]
		[CompilerGenerated]
		private static Action<NetworkDiagnostics.MessageInfo> InMessageEvent;

		// Token: 0x0200003A RID: 58
		[Token(Token = "0x2000074")]
		public readonly struct MessageInfo
		{
			// Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003E1")]
			[Address(RVA = "0x5AC2D0", Offset = "0x5AB6D0", VA = "0x105AC2D0")]
			internal MessageInfo(NetworkMessage message, int channel, int bytes, int count)
			{
			}

			// Token: 0x04000094 RID: 148
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400014D")]
			public readonly NetworkMessage message;

			// Token: 0x04000095 RID: 149
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400014E")]
			public readonly int channel;

			// Token: 0x04000096 RID: 150
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400014F")]
			public readonly int bytes;

			// Token: 0x04000097 RID: 151
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000150")]
			public readonly int count;
		}
	}
}
