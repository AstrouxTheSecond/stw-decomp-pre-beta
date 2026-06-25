using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200003D")]
	public static class NetworkMessages
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x1700003E")]
		[Obsolete]
		public static int HeaderSize
		{
			[Token(Token = "0x60001B6")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001DB RID: 475 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x1700003F")]
		public static int MaxContentSize
		{
			[Token(Token = "0x60001B7")]
			[Address(RVA = "0x619B00", Offset = "0x618F00", VA = "0x10619B00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x5A4D40", Offset = "0x5A4140", VA = "0x105A4D40")]
		public static ushort GetId<T>() where T : struct, NetworkMessage
		{
			return 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x2E9660", Offset = "0x2E8A60", VA = "0x102E9660")]
		public static void Pack<T>(T message, NetworkWriter writer) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x619AF0", Offset = "0x618EF0", VA = "0x10619AF0")]
		[Obsolete]
		public static bool Unpack(NetworkReader reader, out ushort messageId)
		{
			return default(bool);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x6198D0", Offset = "0x618CD0", VA = "0x106198D0")]
		public static bool UnpackId(NetworkReader reader, out ushort messageId)
		{
			return default(bool);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0xB81FB0", Offset = "0xB813B0", VA = "0x10B81FB0")]
		internal static NetworkMessageDelegate WrapHandler<C, T>(Action<C, T, int> handler, bool requireAuthentication) where C : NetworkConnection where T : struct, NetworkMessage
		{
			return null;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0xB81F20", Offset = "0xB81320", VA = "0x10B81F20")]
		internal static NetworkMessageDelegate WrapHandler<C, T>(Action<C, T> handler, bool requireAuthentication) where C : NetworkConnection where T : struct, NetworkMessage
		{
			return null;
		}

		// Token: 0x040000E9 RID: 233
		[Token(Token = "0x40000CD")]
		public const int IdSize = 2;

		// Token: 0x0200004B RID: 75
		[Token(Token = "0x200007A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0<T, C> where T : struct, NetworkMessage where C : NetworkConnection
		{
			// Token: 0x060001E2 RID: 482 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F0")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass9_0()
			{
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F1")]
			[Address(RVA = "0x87E9D0", Offset = "0x87DDD0", VA = "0x1087E9D0")]
			internal void <WrapHandler>b__0(NetworkConnection conn, NetworkReader reader, int channelId)
			{
			}

			// Token: 0x040000EA RID: 234
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015C")]
			public bool requireAuthentication;

			// Token: 0x040000EB RID: 235
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015D")]
			public Action<C, T, int> handler;
		}

		// Token: 0x0200004C RID: 76
		[Token(Token = "0x200007B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0<T, C> where T : struct, NetworkMessage where C : NetworkConnection
		{
			// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F2")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass10_0()
			{
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F3")]
			[Address(RVA = "0x87A720", Offset = "0x879B20", VA = "0x1087A720")]
			internal void <WrapHandler>g__Wrapped|0(C conn, T msg, int _)
			{
			}

			// Token: 0x040000EC RID: 236
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015E")]
			public Action<C, T> handler;
		}
	}
}
