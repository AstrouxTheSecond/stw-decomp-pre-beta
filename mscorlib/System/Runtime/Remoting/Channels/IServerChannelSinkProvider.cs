using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Creates server channel sinks for the server channel through which remoting messages flow.</summary>
	// Token: 0x0200049C RID: 1180
	[Token(Token = "0x200049C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IServerChannelSinkProvider
	{
		/// <summary>Gets or sets the next sink provider in the channel sink provider chain.</summary>
		/// <returns>The next sink provider in the channel sink provider chain.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x1700050B RID: 1291
		// (set) Token: 0x060024DB RID: 9435
		[Token(Token = "0x1700050B")]
		IServerChannelSinkProvider Next { [Token(Token = "0x60024DB")] [Address(Slot = "0")] set; }
	}
}
