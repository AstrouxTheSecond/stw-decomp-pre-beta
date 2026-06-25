using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x2000065")]
	internal static class MonoTlsProviderFactory
	{
		// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x5D9F70", Offset = "0x5D9370", VA = "0x105D9F70")]
		internal static MonoTlsProvider GetProviderInternal()
		{
			return null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x5DA120", Offset = "0x5D9520", VA = "0x105DA120")]
		internal static void InitializeInternal()
		{
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x5DA8A0", Offset = "0x5D9CA0", VA = "0x105DA8A0")]
		private static MonoTlsProvider LookupProvider(string name, bool throwOnError)
		{
			return null;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x5DA4D0", Offset = "0x5D98D0", VA = "0x105DA4D0")]
		private static void InitializeProviderRegistration()
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x5D9F00", Offset = "0x5D9300", VA = "0x105D9F00")]
		private static MonoTlsProvider CreateDefaultProviderImpl()
		{
			return null;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x5DA0A0", Offset = "0x5D94A0", VA = "0x105DA0A0")]
		internal static MonoTlsProvider GetProvider()
		{
			return null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x5DAD00", Offset = "0x5DA100", VA = "0x105DAD00")]
		static MonoTlsProviderFactory()
		{
		}

		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		private static object locker;

		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		private static bool initialized;

		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		private static MonoTlsProvider defaultProvider;

		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		private static Dictionary<string, Tuple<Guid, string>> providerRegistration;

		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		private static Dictionary<Guid, MonoTlsProvider> providerCache;

		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		internal static readonly Guid UnityTlsId;

		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		internal static readonly Guid AppleTlsId;

		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		internal static readonly Guid BtlsId;

		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		internal static readonly Guid LegacyId;
	}
}
