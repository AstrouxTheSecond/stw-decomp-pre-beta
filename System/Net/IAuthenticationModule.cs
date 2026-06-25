using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides the base authentication interface for Web client authentication modules.</summary>
	// Token: 0x0200016B RID: 363
	[Token(Token = "0x200016B")]
	public interface IAuthenticationModule
	{
		/// <summary>Returns an instance of the <see cref="T:System.Net.Authorization" /> class in response to an authentication challenge from a server.</summary>
		/// <param name="challenge">The authentication challenge sent by the server.</param>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> instance associated with the challenge.</param>
		/// <param name="credentials">The credentials associated with the challenge.</param>
		/// <returns>An <see cref="T:System.Net.Authorization" /> instance containing the authorization message for the request, or <see langword="null" /> if the challenge cannot be handled.</returns>
		// Token: 0x060007C0 RID: 1984
		[Token(Token = "0x60007C0")]
		[Address(Slot = "0")]
		Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials);

		/// <summary>Returns an instance of the <see cref="T:System.Net.Authorization" /> class for an authentication request to a server.</summary>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> instance associated with the authentication request.</param>
		/// <param name="credentials">The credentials associated with the authentication request.</param>
		/// <returns>An <see cref="T:System.Net.Authorization" /> instance containing the authorization message for the request.</returns>
		// Token: 0x060007C1 RID: 1985
		[Token(Token = "0x60007C1")]
		[Address(Slot = "1")]
		Authorization PreAuthenticate(WebRequest request, ICredentials credentials);

		/// <summary>Gets the authentication type provided by this authentication module.</summary>
		/// <returns>A string indicating the authentication type provided by this authentication module.</returns>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060007C2 RID: 1986
		[Token(Token = "0x17000142")]
		string AuthenticationType { [Token(Token = "0x60007C2")] [Address(Slot = "2")] get; }
	}
}
