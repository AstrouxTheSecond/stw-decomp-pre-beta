using System;
using Cpp2IlInjected;

namespace System.Net.Cache
{
	/// <summary>Defines an application's caching requirements for resources obtained by using <see cref="T:System.Net.WebRequest" /> objects.</summary>
	// Token: 0x0200021F RID: 543
	[Token(Token = "0x200021F")]
	public class RequestCachePolicy
	{
		/// <summary>Gets the <see cref="T:System.Net.Cache.RequestCacheLevel" /> value specified when this instance was constructed.</summary>
		/// <returns>A <see cref="T:System.Net.Cache.RequestCacheLevel" /> value that specifies the cache behavior for resources obtained using <see cref="T:System.Net.WebRequest" /> objects.</returns>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00006AB0 File Offset: 0x00004CB0
		[Token(Token = "0x17000290")]
		public RequestCacheLevel Level
		{
			[Token(Token = "0x6000CE0")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return RequestCacheLevel.Default;
			}
		}

		// Token: 0x04000987 RID: 2439
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000987")]
		private RequestCacheLevel m_Level;
	}
}
