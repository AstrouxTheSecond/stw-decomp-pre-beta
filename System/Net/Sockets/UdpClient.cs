using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Provides User Datagram Protocol (UDP) network services.</summary>
	// Token: 0x020001FF RID: 511
	[Token(Token = "0x20001FF")]
	public class UdpClient : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.UdpClient" /> class.</summary>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C56 RID: 3158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C56")]
		[Address(RVA = "0x54B830", Offset = "0x54AC30", VA = "0x1054B830")]
		public UdpClient()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.UdpClient" /> class.</summary>
		/// <param name="family">One of the <see cref="T:System.Net.Sockets.AddressFamily" /> values that specifies the addressing scheme of the socket.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="family" /> is not <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" /> or <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C57 RID: 3159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C57")]
		[Address(RVA = "0x54B710", Offset = "0x54AB10", VA = "0x1054B710")]
		public UdpClient(AddressFamily family)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.UdpClient" /> class and binds it to the local port number provided.</summary>
		/// <param name="port">The local port number from which you intend to communicate.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="port" /> parameter is greater than <see cref="F:System.Net.IPEndPoint.MaxPort" /> or less than <see cref="F:System.Net.IPEndPoint.MinPort" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C58 RID: 3160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C58")]
		[Address(RVA = "0x54B550", Offset = "0x54A950", VA = "0x1054B550")]
		public UdpClient(int port)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.UdpClient" /> class and binds it to the local port number provided.</summary>
		/// <param name="port">The port on which to listen for incoming connection attempts.</param>
		/// <param name="family">One of the <see cref="T:System.Net.Sockets.AddressFamily" /> values that specifies the addressing scheme of the socket.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="family" /> is not <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" /> or <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="port" /> is greater than <see cref="F:System.Net.IPEndPoint.MaxPort" /> or less than <see cref="F:System.Net.IPEndPoint.MinPort" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C59 RID: 3161 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C59")]
		[Address(RVA = "0x54B570", Offset = "0x54A970", VA = "0x1054B570")]
		public UdpClient(int port, AddressFamily family)
		{
		}

		/// <summary>Gets or sets the underlying network <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>The underlying Network <see cref="T:System.Net.Sockets.Socket" />.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026E")]
		public Socket Client
		{
			[Token(Token = "0x6000C5A")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000C5B")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether outgoing multicast packets are delivered to the sending application.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.UdpClient" /> receives outgoing multicast packets; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700026F RID: 623
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026F")]
		public bool MulticastLoopback
		{
			[Token(Token = "0x6000C5C")]
			[Address(RVA = "0x54B980", Offset = "0x54AD80", VA = "0x1054B980")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.UdpClient" /> may send or receive broadcast packets.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.UdpClient" /> allows broadcast packets; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000270 RID: 624
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000270")]
		public bool EnableBroadcast
		{
			[Token(Token = "0x6000C5D")]
			[Address(RVA = "0x54B920", Offset = "0x54AD20", VA = "0x1054B920")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.UdpClient" /> allows only one client to use a port.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.UdpClient" /> allows only one client to use a specific port; otherwise, <see langword="false" />. The default is <see langword="true" /> for Windows Server 2003 and Windows XP Service Pack 2 and later, and <see langword="false" /> for all other versions.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the underlying socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The underlying <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000271 RID: 625
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000271")]
		public bool ExclusiveAddressUse
		{
			[Token(Token = "0x6000C5E")]
			[Address(RVA = "0x54B950", Offset = "0x54AD50", VA = "0x1054B950")]
			set
			{
			}
		}

		/// <summary>Closes the UDP connection.</summary>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C5F RID: 3167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0x54AAA0", Offset = "0x549EA0", VA = "0x1054AAA0")]
		public void Close()
		{
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x54AEC0", Offset = "0x54A2C0", VA = "0x1054AEC0")]
		private void FreeResources()
		{
		}

		/// <summary>Releases the managed and unmanaged resources used by the <see cref="T:System.Net.Sockets.UdpClient" />.</summary>
		// Token: 0x06000C61 RID: 3169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x54AAA0", Offset = "0x549EA0", VA = "0x1054AAA0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.UdpClient" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000C62 RID: 3170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x54ABD0", Offset = "0x549FD0", VA = "0x1054ABD0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Establishes a default remote host using the specified network endpoint.</summary>
		/// <param name="endPoint">An <see cref="T:System.Net.IPEndPoint" /> that specifies the network endpoint to which you intend to send data.</param>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="endPoint" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.UdpClient" /> is closed.</exception>
		// Token: 0x06000C63 RID: 3171 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0x54AAC0", Offset = "0x549EC0", VA = "0x1054AAC0")]
		public void Connect(IPEndPoint endPoint)
		{
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0x54AA40", Offset = "0x549E40", VA = "0x1054AA40")]
		private void CheckForBroadcast(IPAddress ipAddress)
		{
		}

		/// <summary>Sends a UDP datagram to the host at the specified remote endpoint.</summary>
		/// <param name="dgram">An array of type <see cref="T:System.Byte" /> that specifies the UDP datagram that you intend to send, represented as an array of bytes.</param>
		/// <param name="bytes">The number of bytes in the datagram.</param>
		/// <param name="endPoint">An <see cref="T:System.Net.IPEndPoint" /> that represents the host and port to which to send the datagram.</param>
		/// <returns>The number of bytes sent.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dgram" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="T:System.Net.Sockets.UdpClient" /> has already established a default remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="T:System.Net.Sockets.UdpClient" /> is closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C65 RID: 3173 RVA: 0x00006870 File Offset: 0x00004A70
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0x54B320", Offset = "0x54A720", VA = "0x1054B320")]
		public int Send(byte[] dgram, int bytes, IPEndPoint endPoint)
		{
			return 0;
		}

		/// <summary>Sends a UDP datagram to a remote host.</summary>
		/// <param name="dgram">An array of type <see cref="T:System.Byte" /> that specifies the UDP datagram that you intend to send represented as an array of bytes.</param>
		/// <param name="bytes">The number of bytes in the datagram.</param>
		/// <returns>The number of bytes sent.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dgram" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Net.Sockets.UdpClient" /> has already established a default remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.UdpClient" /> is closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C66 RID: 3174 RVA: 0x00006888 File Offset: 0x00004A88
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0x54B220", Offset = "0x54A620", VA = "0x1054B220")]
		public int Send(byte[] dgram, int bytes)
		{
			return 0;
		}

		/// <summary>Sends a datagram to a destination asynchronously. The destination is specified by a <see cref="T:System.Net.EndPoint" />.</summary>
		/// <param name="datagram">A <see cref="T:System.Byte" /> array that contains the data to be sent.</param>
		/// <param name="bytes">The number of bytes to send.</param>
		/// <param name="endPoint">The <see cref="T:System.Net.EndPoint" /> that represents the destination for the data.</param>
		/// <param name="requestCallback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the operation is complete.</param>
		/// <param name="state">A user-defined object that contains information about the send operation. This object is passed to the <paramref name="requestCallback" /> delegate when the operation is complete.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that references the asynchronous send.</returns>
		// Token: 0x06000C67 RID: 3175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0x54A8A0", Offset = "0x549CA0", VA = "0x1054A8A0")]
		public IAsyncResult BeginSend(byte[] datagram, int bytes, IPEndPoint endPoint, AsyncCallback requestCallback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous send.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> object returned by a call to <see cref="Overload:System.Net.Sockets.UdpClient.BeginSend" />.</param>
		/// <returns>If successful, the number of bytes sent to the <see cref="T:System.Net.Sockets.UdpClient" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginSend(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndSend(System.IAsyncResult)" /> was previously called for the asynchronous read.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the underlying socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The underlying <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000C68 RID: 3176 RVA: 0x000068A0 File Offset: 0x00004AA0
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x54AE10", Offset = "0x54A210", VA = "0x1054AE10")]
		public int EndSend(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Receives a datagram from a remote host asynchronously.</summary>
		/// <param name="requestCallback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the operation is complete.</param>
		/// <param name="state">A user-defined object that contains information about the receive operation. This object is passed to the <paramref name="requestCallback" /> delegate when the operation is complete.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that references the asynchronous receive.</returns>
		// Token: 0x06000C69 RID: 3177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x54A7A0", Offset = "0x549BA0", VA = "0x1054A7A0")]
		public IAsyncResult BeginReceive(AsyncCallback requestCallback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous receive.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> object returned by a call to <see cref="M:System.Net.Sockets.UdpClient.BeginReceive(System.AsyncCallback,System.Object)" />.</param>
		/// <param name="remoteEP">The specified remote endpoint.</param>
		/// <returns>If successful, an array of bytes that contains datagram data.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.UdpClient.BeginReceive(System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.UdpClient.EndReceive(System.IAsyncResult,System.Net.IPEndPoint@)" /> was previously called for the asynchronous read.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the underlying <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The underlying <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000C6A RID: 3178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x54AC60", Offset = "0x54A060", VA = "0x1054AC60")]
		public byte[] EndReceive(IAsyncResult asyncResult, ref IPEndPoint remoteEP)
		{
			return null;
		}

		/// <summary>Sends a UDP datagram asynchronously to a remote host.</summary>
		/// <param name="datagram">An array of type <see cref="T:System.Byte" /> that specifies the UDP datagram that you intend to send represented as an array of bytes.</param>
		/// <param name="bytes">The number of bytes in the datagram.</param>
		/// <param name="endPoint">An <see cref="T:System.Net.IPEndPoint" /> that represents the host and port to which to send the datagram.</param>
		/// <returns>Returns <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dgram" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="T:System.Net.Sockets.UdpClient" /> has already established a default remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="T:System.Net.Sockets.UdpClient" /> is closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C6B RID: 3179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x54B090", Offset = "0x54A490", VA = "0x1054B090")]
		public Task<int> SendAsync(byte[] datagram, int bytes, IPEndPoint endPoint)
		{
			return null;
		}

		/// <summary>Returns a UDP datagram asynchronously that was sent by a remote host.</summary>
		/// <returns>The task object representing the asynchronous operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The underlying <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		// Token: 0x06000C6C RID: 3180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x54AF00", Offset = "0x54A300", VA = "0x1054AF00")]
		public Task<UdpReceiveResult> ReceiveAsync()
		{
			return null;
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x54B8D0", Offset = "0x54ACD0", VA = "0x1054B8D0")]
		private void createClientSocket()
		{
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6E")]
		[Address(RVA = "0x54A7A0", Offset = "0x549BA0", VA = "0x1054A7A0")]
		[CompilerGenerated]
		private IAsyncResult <ReceiveAsync>b__64_0(AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000068B8 File Offset: 0x00004AB8
		[Token(Token = "0x6000C6F")]
		[Address(RVA = "0x54B4B0", Offset = "0x54A8B0", VA = "0x1054B4B0")]
		[CompilerGenerated]
		private UdpReceiveResult <ReceiveAsync>b__64_1(IAsyncResult ar)
		{
			return default(UdpReceiveResult);
		}

		// Token: 0x04000912 RID: 2322
		[Token(Token = "0x4000912")]
		private const int MaxUDPSize = 65536;

		// Token: 0x04000913 RID: 2323
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000913")]
		private Socket m_ClientSocket;

		// Token: 0x04000914 RID: 2324
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000914")]
		private bool m_Active;

		// Token: 0x04000915 RID: 2325
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000915")]
		private byte[] m_Buffer;

		// Token: 0x04000916 RID: 2326
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000916")]
		private AddressFamily m_Family;

		// Token: 0x04000917 RID: 2327
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000917")]
		private bool m_CleanedUp;

		// Token: 0x04000918 RID: 2328
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000918")]
		private bool m_IsBroadcast;
	}
}
