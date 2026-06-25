using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Provides required functions and properties for the receiver channels.</summary>
	// Token: 0x02000498 RID: 1176
	[Token(Token = "0x2000498")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IChannelReceiver : IChannel
	{
		/// <summary>Gets the channel-specific data.</summary>
		/// <returns>The channel data.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060024D6 RID: 9430
		[Token(Token = "0x17000508")]
		object ChannelData { [Token(Token = "0x60024D6")] [Address(Slot = "0")] get; }

		/// <summary>Instructs the current channel to start listening for requests.</summary>
		/// <param name="data">Optional initialization information.</param>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060024D7 RID: 9431
		[Token(Token = "0x60024D7")]
		[Address(Slot = "1")]
		void StartListening(object data);
	}
}
