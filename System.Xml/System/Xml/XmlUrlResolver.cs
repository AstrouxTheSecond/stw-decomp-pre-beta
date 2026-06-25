using System;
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
	/// <summary>Resolves external XML resources named by a Uniform Resource Identifier (URI).</summary>
	// Token: 0x020000FB RID: 251
	[Token(Token = "0x20000FB")]
	public class XmlUrlResolver : XmlResolver
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700032A")]
		private static XmlDownloadManager DownloadManager
		{
			[Token(Token = "0x6000C22")]
			[Address(RVA = "0x67CFA0", Offset = "0x67C3A0", VA = "0x1067CFA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlUrlResolver" /> class.</summary>
		// Token: 0x06000C23 RID: 3107 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public XmlUrlResolver()
		{
		}

		/// <summary>Maps a URI to an object that contains the actual resource.</summary>
		/// <param name="absoluteUri">The URI returned from <see cref="M:System.Xml.XmlResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">Currently not used.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The current implementation only returns <see cref="T:System.IO.Stream" /> objects.</param>
		/// <returns>A stream object or <see langword="null" /> if a type other than stream is specified.</returns>
		/// <exception cref="T:System.Xml.XmlException">
		///         <paramref name="ofObjectToReturn" /> is neither <see langword="null" /> nor a <see langword="Stream" /> type.</exception>
		/// <exception cref="T:System.UriFormatException">The specified URI is not an absolute URI.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="absoluteUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Exception">There is a runtime error (for example, an interrupted server connection).</exception>
		// Token: 0x06000C24 RID: 3108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0x67CE50", Offset = "0x67C250", VA = "0x1067CE50", Slot = "4")]
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			return null;
		}

		/// <summary>Resolves the absolute URI from the base and relative URIs.</summary>
		/// <param name="baseUri">The base URI used to resolve the relative URI.</param>
		/// <param name="relativeUri">The URI to resolve. The URI can be absolute or relative. If absolute, this value effectively replaces the <paramref name="baseUri" /> value. If relative, it combines with the <paramref name="baseUri" /> to make an absolute URI.</param>
		/// <returns>The absolute URI, or <see langword="null" /> if the relative URI cannot be resolved.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="baseUri" /> is <see langword="null" /> or <paramref name="relativeUri" /> is <see langword="null" />.</exception>
		// Token: 0x06000C25 RID: 3109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C25")]
		[Address(RVA = "0x67CF90", Offset = "0x67C390", VA = "0x1067CF90", Slot = "5")]
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return null;
		}

		/// <summary>Asynchronously maps a URI to an object that contains the actual resource.</summary>
		/// <param name="absoluteUri">The URI returned from <see cref="M:System.Xml.XmlResolver.ResolveUri(System.Uri,System.String)" />.</param>
		/// <param name="role">Currently not used.</param>
		/// <param name="ofObjectToReturn">The type of object to return. The current implementation only returns <see cref="T:System.IO.Stream" /> objects.</param>
		/// <returns>A stream object or <see langword="null" /> if a type other than stream is specified.</returns>
		// Token: 0x06000C26 RID: 3110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C26")]
		[Address(RVA = "0x67CD90", Offset = "0x67C190", VA = "0x1067CD90", Slot = "7")]
		public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			return null;
		}

		// Token: 0x04000654 RID: 1620
		[Token(Token = "0x4000654")]
		private static object s_DownloadManager;

		// Token: 0x04000655 RID: 1621
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000655")]
		private ICredentials _credentials;

		// Token: 0x04000656 RID: 1622
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000656")]
		private IWebProxy _proxy;

		// Token: 0x04000657 RID: 1623
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000657")]
		private RequestCachePolicy _cachePolicy;

		// Token: 0x020000FC RID: 252
		[Token(Token = "0x20000FC")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <GetEntityAsync>d__15 : IAsyncStateMachine
		{
			// Token: 0x06000C27 RID: 3111 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C27")]
			[Address(RVA = "0x677910", Offset = "0x676D10", VA = "0x10677910", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000C28 RID: 3112 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C28")]
			[Address(RVA = "0x677BF0", Offset = "0x676FF0", VA = "0x10677BF0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000658 RID: 1624
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000658")]
			public int <>1__state;

			// Token: 0x04000659 RID: 1625
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000659")]
			public AsyncTaskMethodBuilder<object> <>t__builder;

			// Token: 0x0400065A RID: 1626
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400065A")]
			public Type ofObjectToReturn;

			// Token: 0x0400065B RID: 1627
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400065B")]
			public Uri absoluteUri;

			// Token: 0x0400065C RID: 1628
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400065C")]
			public XmlUrlResolver <>4__this;

			// Token: 0x0400065D RID: 1629
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400065D")]
			private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter <>u__1;
		}
	}
}
