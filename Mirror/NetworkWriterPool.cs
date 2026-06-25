using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x200004A")]
	public static class NetworkWriterPool
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x628C70", Offset = "0x628070", VA = "0x10628C70")]
		[Obsolete]
		public static NetworkWriterPooled GetWriter()
		{
			return null;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x628CC0", Offset = "0x6280C0", VA = "0x10628CC0")]
		public static NetworkWriterPooled Get()
		{
			return null;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x628D30", Offset = "0x628130", VA = "0x10628D30")]
		[Obsolete]
		public static void Recycle(NetworkWriterPooled writer)
		{
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x628D80", Offset = "0x628180", VA = "0x10628D80")]
		public static void Return(NetworkWriterPooled writer)
		{
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x628E00", Offset = "0x628200", VA = "0x10628E00")]
		static NetworkWriterPool()
		{
		}

		// Token: 0x0400011B RID: 283
		[Token(Token = "0x40000F5")]
		private static readonly Pool<NetworkWriterPooled> Pool;

		// Token: 0x0200005E RID: 94
		[Token(Token = "0x2000080")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060002F9 RID: 761 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003F9")]
			[Address(RVA = "0x62A910", Offset = "0x629D10", VA = "0x1062A910")]
			static <>c()
			{
			}

			// Token: 0x060002FA RID: 762 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003FA")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060002FB RID: 763 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x62A7D0", Offset = "0x629BD0", VA = "0x1062A7D0")]
			internal NetworkWriterPooled <.cctor>b__5_0()
			{
				return null;
			}

			// Token: 0x0400011C RID: 284
			[Token(Token = "0x4000166")]
			public static readonly NetworkWriterPool.<>c <>9;
		}
	}
}
