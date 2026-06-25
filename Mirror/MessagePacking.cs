using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x200003C")]
	[Obsolete]
	public static class MessagePacking
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x1700003B")]
		public static int HeaderSize
		{
			[Token(Token = "0x60001AD")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x1700003C")]
		public static int IdSize
		{
			[Token(Token = "0x60001AE")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x1700003D")]
		public static int MaxContentSize
		{
			[Token(Token = "0x60001AF")]
			[Address(RVA = "0x62EF40", Offset = "0x62E340", VA = "0x1062EF40")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x60001B0")]
		public static ushort GetId<T>() where T : struct, NetworkMessage
		{
			return 0;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B1")]
		public static void Pack<T>(T message, NetworkWriter writer) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x619AF0", Offset = "0x618EF0", VA = "0x10619AF0")]
		public static bool Unpack(NetworkReader reader, out ushort messageId)
		{
			return default(bool);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x619AF0", Offset = "0x618EF0", VA = "0x10619AF0")]
		public static bool UnpackId(NetworkReader reader, out ushort messageId)
		{
			return default(bool);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001B4")]
		internal static NetworkMessageDelegate WrapHandler<C, T>(Action<C, T, int> handler, bool requireAuthentication) where C : NetworkConnection where T : struct, NetworkMessage
		{
			return null;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001B5")]
		internal static NetworkMessageDelegate WrapHandler<C, T>(Action<C, T> handler, bool requireAuthentication) where C : NetworkConnection where T : struct, NetworkMessage
		{
			return null;
		}

		// Token: 0x02000049 RID: 73
		[Token(Token = "0x2000079")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0<T, C> where T : struct, NetworkMessage where C : NetworkConnection
		{
			// Token: 0x060001D8 RID: 472 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003EE")]
			public <>c__DisplayClass10_0()
			{
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003EF")]
			internal void <WrapHandler>b__0(NetworkConnection conn, NetworkReader reader, int channelId)
			{
			}

			// Token: 0x040000E7 RID: 231
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015A")]
			public Action<C, T, int> handler;

			// Token: 0x040000E8 RID: 232
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015B")]
			public bool requireAuthentication;
		}
	}
}
