using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Creates client channel sinks for the client channel through which remoting messages flow.</summary>
	// Token: 0x0200049A RID: 1178
	[Token(Token = "0x200049A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IClientChannelSinkProvider
	{
		/// <summary>Gets or sets the next sink provider in the channel sink provider chain.</summary>
		/// <returns>The next sink provider in the channel sink provider chain.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000509 RID: 1289
		// (set) Token: 0x060024D9 RID: 9433
		[Token(Token = "0x17000509")]
		IClientChannelSinkProvider Next { [Token(Token = "0x60024D9")] [Address(Slot = "0")] set; }
	}
}
