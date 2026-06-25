using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Provides required functions and properties for the sender channels.</summary>
	// Token: 0x02000499 RID: 1177
	[Token(Token = "0x2000499")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IChannelSender : IChannel
	{
		/// <summary>Returns a channel message sink that delivers messages to the specified URL or channel data object.</summary>
		/// <param name="url">The URL to which the new sink will deliver messages. Can be <see langword="null" />.</param>
		/// <param name="remoteChannelData">The channel data object of the remote host to which the new sink will deliver messages. Can be <see langword="null" />.</param>
		/// <param name="objectURI">When this method returns, contains a URI of the new channel message sink that delivers messages to the specified URL or channel data object. This parameter is passed uninitialized.</param>
		/// <returns>A channel message sink that delivers messages to the specified URL or channel data object, or <see langword="null" /> if the channel cannot connect to the given endpoint.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060024D8 RID: 9432
		[Token(Token = "0x60024D8")]
		[Address(Slot = "0")]
		IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI);
	}
}
