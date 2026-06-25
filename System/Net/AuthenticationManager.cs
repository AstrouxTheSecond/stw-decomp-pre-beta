using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Manages the authentication modules called during the client authentication process.</summary>
	// Token: 0x020001B6 RID: 438
	[Token(Token = "0x20001B6")]
	public class AuthenticationManager
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x841F20", Offset = "0x841320", VA = "0x10841F20")]
		private static void EnsureModules()
		{
		}

		/// <summary>Calls each registered authentication module to find the first module that can respond to the authentication request.</summary>
		/// <param name="challenge">The challenge returned by the Internet resource.</param>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> that initiated the authentication challenge.</param>
		/// <param name="credentials">The <see cref="T:System.Net.ICredentials" /> associated with this request.</param>
		/// <returns>An instance of the <see cref="T:System.Net.Authorization" /> class containing the result of the authorization attempt. If there is no authentication module to respond to the challenge, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="challenge" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="request" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="credentials" /> is <see langword="null" />.</exception>
		// Token: 0x06000975 RID: 2421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000975")]
		[Address(RVA = "0x841B70", Offset = "0x840F70", VA = "0x10841B70")]
		public static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000976")]
		[Address(RVA = "0x841C30", Offset = "0x841030", VA = "0x10841C30")]
		private static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials)
		{
			return null;
		}

		/// <summary>Preauthenticates a request.</summary>
		/// <param name="request">A <see cref="T:System.Net.WebRequest" /> to an Internet resource.</param>
		/// <param name="credentials">The <see cref="T:System.Net.ICredentials" /> associated with the request.</param>
		/// <returns>An instance of the <see cref="T:System.Net.Authorization" /> class if the request can be preauthenticated; otherwise, <see langword="null" />. If <paramref name="credentials" /> is <see langword="null" />, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="request" /> is <see langword="null" />.</exception>
		// Token: 0x06000977 RID: 2423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000977")]
		[Address(RVA = "0x842160", Offset = "0x841560", VA = "0x10842160")]
		public static Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000978")]
		[Address(RVA = "0x842490", Offset = "0x841890", VA = "0x10842490")]
		static AuthenticationManager()
		{
		}

		// Token: 0x04000690 RID: 1680
		[Token(Token = "0x4000690")]
		private static ArrayList modules;

		// Token: 0x04000691 RID: 1681
		[Token(Token = "0x4000691")]
		private static object locker;

		// Token: 0x04000692 RID: 1682
		[Token(Token = "0x4000692")]
		private static ICredentialPolicy credential_policy;
	}
}
