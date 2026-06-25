using System;
using System.Collections;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Provides static methods to aid with remoting channel registration, resolution, and URL discovery. This class cannot be inherited.</summary>
	// Token: 0x0200048F RID: 1167
	[Token(Token = "0x200048F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class ChannelServices
	{
		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004FF")]
		internal static CrossContextChannel CrossContextChannel
		{
			[Token(Token = "0x60024AD")]
			[Address(RVA = "0x690270", Offset = "0x68F670", VA = "0x10690270")]
			get
			{
				return null;
			}
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024AE")]
		[Address(RVA = "0x68E2A0", Offset = "0x68D6A0", VA = "0x1068E2A0")]
		internal static IMessageSink CreateClientChannelSinkChain(string url, object remoteChannelData, out string objectUri)
		{
			return null;
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024AF")]
		[Address(RVA = "0x68E1C0", Offset = "0x68D5C0", VA = "0x1068E1C0")]
		internal static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, object[] channelDataArray, out string objectUri)
		{
			return null;
		}

		/// <summary>Registers a channel with the channel services. <see cref="M:System.Runtime.Remoting.Channels.ChannelServices.RegisterChannel(System.Runtime.Remoting.Channels.IChannel)" /> is obsolete. Please use <see cref="M:System.Runtime.Remoting.Channels.ChannelServices.RegisterChannel(System.Runtime.Remoting.Channels.IChannel,System.Boolean)" /> instead.</summary>
		/// <param name="chnl">The channel to register.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="chnl" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">The channel has already been registered.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x060024B0 RID: 9392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024B0")]
		[Address(RVA = "0x68FB10", Offset = "0x68EF10", VA = "0x1068FB10")]
		[Obsolete]
		public static void RegisterChannel(IChannel chnl)
		{
		}

		/// <summary>Registers a channel with the channel services.</summary>
		/// <param name="chnl">The channel to register.</param>
		/// <param name="ensureSecurity">
		///   <see langword="true" /> ensures that security is enabled; otherwise <see langword="false" />. Setting the value to <see langword="false" /> does not effect the security setting on the TCP or IPC channel.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="chnl" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Remoting.RemotingException">The channel has already been registered.</exception>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the call stack does not have permission to configure remoting types and channels.</exception>
		/// <exception cref="T:System.NotSupportedException">Not supported in Windows 98 for <see cref="T:System.Runtime.Remoting.Channels.Tcp.TcpServerChannel" /> and on all platforms for <see cref="T:System.Runtime.Remoting.Channels.Http.HttpServerChannel" />. Host the service using Internet Information Services (IIS) if you require a secure HTTP channel.</exception>
		// Token: 0x060024B1 RID: 9393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024B1")]
		[Address(RVA = "0x68FB60", Offset = "0x68EF60", VA = "0x1068FB60")]
		public static void RegisterChannel(IChannel chnl, bool ensureSecurity)
		{
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024B2")]
		[Address(RVA = "0x68EF20", Offset = "0x68E320", VA = "0x1068EF20")]
		internal static void RegisterChannelConfig(ChannelData channel)
		{
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024B3")]
		[Address(RVA = "0x68E910", Offset = "0x68DD10", VA = "0x1068E910")]
		private static object CreateProvider(ProviderData prov)
		{
			return null;
		}

		/// <summary>Synchronously dispatches the incoming message to the server-side chain(s) based on the URI embedded in the message.</summary>
		/// <param name="msg">The message to dispatch.</param>
		/// <returns>A reply message is returned by the call to the server-side chain.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="msg" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x060024B4 RID: 9396 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024B4")]
		[Address(RVA = "0x690050", Offset = "0x68F450", VA = "0x10690050")]
		public static IMessage SyncDispatchMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024B5")]
		[Address(RVA = "0x68DF40", Offset = "0x68D340", VA = "0x1068DF40")]
		private static ReturnMessage CheckIncomingMessage(IMessage msg)
		{
			return null;
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024B6")]
		[Address(RVA = "0x68E0B0", Offset = "0x68D4B0", VA = "0x1068E0B0")]
		internal static IMessage CheckReturnMessage(IMessage callMsg, IMessage retMsg)
		{
			return null;
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x00014DD8 File Offset: 0x00012FD8
		[Token(Token = "0x60024B7")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		private static bool IsLocalCall(IMessage callMsg)
		{
			return default(bool);
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60024B8")]
		[Address(RVA = "0x68EC40", Offset = "0x68E040", VA = "0x1068EC40")]
		internal static object[] GetCurrentChannelInfo()
		{
			return null;
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60024B9")]
		[Address(RVA = "0x690120", Offset = "0x68F520", VA = "0x10690120")]
		static ChannelServices()
		{
		}

		// Token: 0x04001591 RID: 5521
		[Token(Token = "0x4001591")]
		private static ArrayList registeredChannels;

		// Token: 0x04001592 RID: 5522
		[Token(Token = "0x4001592")]
		private static ArrayList delayedClientChannels;

		// Token: 0x04001593 RID: 5523
		[Token(Token = "0x4001593")]
		private static CrossContextChannel _crossContextSink;

		// Token: 0x04001594 RID: 5524
		[Token(Token = "0x4001594")]
		internal static string CrossContextUrl;

		// Token: 0x04001595 RID: 5525
		[Token(Token = "0x4001595")]
		private static IList oldStartModeTypes;
	}
}
