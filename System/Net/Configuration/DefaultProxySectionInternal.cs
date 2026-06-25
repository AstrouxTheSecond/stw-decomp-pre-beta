using System;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	// Token: 0x02000219 RID: 537
	[Token(Token = "0x2000219")]
	internal sealed class DefaultProxySectionInternal
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD2")]
		[Address(RVA = "0x845FB0", Offset = "0x8453B0", VA = "0x10845FB0")]
		private static IWebProxy GetDefaultProxy_UsingOldMonoCode()
		{
			return null;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD3")]
		[Address(RVA = "0x845FB0", Offset = "0x8453B0", VA = "0x10845FB0")]
		private static IWebProxy GetSystemWebProxy()
		{
			return null;
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028A")]
		internal static object ClassSyncObject
		{
			[Token(Token = "0x6000CD4")]
			[Address(RVA = "0x846130", Offset = "0x845530", VA = "0x10846130")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CD5")]
		[Address(RVA = "0x845FC0", Offset = "0x8453C0", VA = "0x10845FC0")]
		internal static DefaultProxySectionInternal GetSection()
		{
			return null;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028B")]
		internal IWebProxy WebProxy
		{
			[Token(Token = "0x6000CD6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CD7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DefaultProxySectionInternal()
		{
		}

		// Token: 0x04000977 RID: 2423
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000977")]
		private IWebProxy webProxy;

		// Token: 0x04000978 RID: 2424
		[Token(Token = "0x4000978")]
		private static object classSyncObject;
	}
}
