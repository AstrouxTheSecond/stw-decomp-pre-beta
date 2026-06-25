using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Provides conduits for messages that cross remoting boundaries.</summary>
	// Token: 0x02000496 RID: 1174
	[Token(Token = "0x2000496")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IChannel
	{
		/// <summary>Gets the name of the channel.</summary>
		/// <returns>The name of the channel.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060024D4 RID: 9428
		[Token(Token = "0x17000506")]
		string ChannelName { [Token(Token = "0x60024D4")] [Address(Slot = "0")] get; }

		/// <summary>Gets the priority of the channel.</summary>
		/// <returns>An integer that indicates the priority of the channel.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060024D5 RID: 9429
		[Token(Token = "0x17000507")]
		int ChannelPriority { [Token(Token = "0x60024D5")] [Address(Slot = "1")] get; }
	}
}
