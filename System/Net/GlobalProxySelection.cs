using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Contains a global default proxy instance for all HTTP requests.</summary>
	// Token: 0x02000167 RID: 359
	[Token(Token = "0x2000167")]
	[Obsolete]
	public class GlobalProxySelection
	{
		/// <summary>Gets or sets the global HTTP proxy.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> that every call to <see cref="M:System.Net.HttpWebRequest.GetResponse" /> uses.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value specified for a set operation was <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have permission for the requested operation.</exception>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000141")]
		public static IWebProxy Select
		{
			[Token(Token = "0x60007BD")]
			[Address(RVA = "0x60F2F0", Offset = "0x60E6F0", VA = "0x1060F2F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an empty proxy instance.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> that contains no information.</returns>
		// Token: 0x060007BE RID: 1982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BE")]
		[Address(RVA = "0x60F2B0", Offset = "0x60E6B0", VA = "0x1060F2B0")]
		public static IWebProxy GetEmptyWebProxy()
		{
			return null;
		}
	}
}
