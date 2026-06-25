using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000041")]
	public static class NetworkReaderPool
	{
		// Token: 0x06000237 RID: 567 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x61D9D0", Offset = "0x61CDD0", VA = "0x1061D9D0")]
		[Obsolete]
		public static NetworkReaderPooled GetReader(byte[] bytes)
		{
			return null;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x61DAF0", Offset = "0x61CEF0", VA = "0x1061DAF0")]
		public static NetworkReaderPooled Get(byte[] bytes)
		{
			return null;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x61D970", Offset = "0x61CD70", VA = "0x1061D970")]
		[Obsolete]
		public static NetworkReaderPooled GetReader(ArraySegment<byte> segment)
		{
			return null;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x61DBD0", Offset = "0x61CFD0", VA = "0x1061DBD0")]
		public static NetworkReaderPooled Get(ArraySegment<byte> segment)
		{
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x61DCD0", Offset = "0x61D0D0", VA = "0x1061DCD0")]
		[Obsolete]
		public static void Recycle(NetworkReaderPooled reader)
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x61DD20", Offset = "0x61D120", VA = "0x1061DD20")]
		public static void Return(NetworkReaderPooled reader)
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x61DE20", Offset = "0x61D220", VA = "0x1061DE20")]
		static NetworkReaderPool()
		{
		}

		// Token: 0x040000F1 RID: 241
		[Token(Token = "0x40000D2")]
		private static readonly Pool<NetworkReaderPooled> Pool;

		// Token: 0x02000051 RID: 81
		[Token(Token = "0x200007C")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003F4")]
			[Address(RVA = "0x62A8C0", Offset = "0x629CC0", VA = "0x1062A8C0")]
			static <>c()
			{
			}

			// Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000240 RID: 576 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x60003F6")]
			[Address(RVA = "0x62A810", Offset = "0x629C10", VA = "0x1062A810")]
			internal NetworkReaderPooled <.cctor>b__7_0()
			{
				return null;
			}

			// Token: 0x040000F2 RID: 242
			[Token(Token = "0x400015F")]
			public static readonly NetworkReaderPool.<>c <>9;
		}
	}
}
