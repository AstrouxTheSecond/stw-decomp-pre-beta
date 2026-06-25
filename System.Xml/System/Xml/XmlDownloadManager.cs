using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E0 RID: 224
	[Token(Token = "0x20000E0")]
	internal class XmlDownloadManager
	{
		// Token: 0x06000B83 RID: 2947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B83")]
		[Address(RVA = "0x5ADE30", Offset = "0x5AD230", VA = "0x105ADE30")]
		internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			return null;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B84")]
		[Address(RVA = "0x5AD8A0", Offset = "0x5ACCA0", VA = "0x105AD8A0")]
		private Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			return null;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B85")]
		[Address(RVA = "0x5ADED0", Offset = "0x5AD2D0", VA = "0x105ADED0")]
		internal void Remove(string host)
		{
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B86")]
		[Address(RVA = "0x5ADC90", Offset = "0x5AD090", VA = "0x105ADC90")]
		internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			return null;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B87")]
		[Address(RVA = "0x5AD7D0", Offset = "0x5ACBD0", VA = "0x105AD7D0")]
		private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			return null;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B88")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlDownloadManager()
		{
		}

		// Token: 0x04000611 RID: 1553
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000611")]
		private Hashtable connections;

		// Token: 0x020000E1 RID: 225
		[Token(Token = "0x20000E1")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x06000B89 RID: 2953 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B89")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x06000B8A RID: 2954 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B8A")]
			[Address(RVA = "0x5ACFD0", Offset = "0x5AC3D0", VA = "0x105ACFD0")]
			internal Stream <GetStreamAsync>b__0()
			{
				return null;
			}

			// Token: 0x04000612 RID: 1554
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000612")]
			public Uri uri;
		}

		// Token: 0x020000E2 RID: 226
		[Token(Token = "0x20000E2")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <GetNonFileStreamAsync>d__5 : IAsyncStateMachine
		{
			// Token: 0x06000B8B RID: 2955 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B8B")]
			[Address(RVA = "0x5AC890", Offset = "0x5ABC90", VA = "0x105AC890", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000B8C RID: 2956 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B8C")]
			[Address(RVA = "0x5ACF90", Offset = "0x5AC390", VA = "0x105ACF90", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000613 RID: 1555
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000613")]
			public int <>1__state;

			// Token: 0x04000614 RID: 1556
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000614")]
			public AsyncTaskMethodBuilder<Stream> <>t__builder;

			// Token: 0x04000615 RID: 1557
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000615")]
			public Uri uri;

			// Token: 0x04000616 RID: 1558
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000616")]
			public ICredentials credentials;

			// Token: 0x04000617 RID: 1559
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000617")]
			public IWebProxy proxy;

			// Token: 0x04000618 RID: 1560
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000618")]
			public RequestCachePolicy cachePolicy;

			// Token: 0x04000619 RID: 1561
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000619")]
			private WebRequest <req>5__1;

			// Token: 0x0400061A RID: 1562
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x400061A")]
			public XmlDownloadManager <>4__this;

			// Token: 0x0400061B RID: 1563
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400061B")]
			private ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter <>u__1;
		}
	}
}
