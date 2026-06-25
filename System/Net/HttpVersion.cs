using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Defines the HTTP version numbers that are supported by the <see cref="T:System.Net.HttpWebRequest" /> and <see cref="T:System.Net.HttpWebResponse" /> classes.</summary>
	// Token: 0x0200016A RID: 362
	[Token(Token = "0x200016A")]
	public class HttpVersion
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0x6119C0", Offset = "0x610DC0", VA = "0x106119C0")]
		static HttpVersion()
		{
		}

		/// <summary>Defines a <see cref="T:System.Version" /> instance for HTTP 1.0.</summary>
		// Token: 0x0400055F RID: 1375
		[Token(Token = "0x400055F")]
		public static readonly Version Version10;

		/// <summary>Defines a <see cref="T:System.Version" /> instance for HTTP 1.1.</summary>
		// Token: 0x04000560 RID: 1376
		[Token(Token = "0x4000560")]
		public static readonly Version Version11;
	}
}
