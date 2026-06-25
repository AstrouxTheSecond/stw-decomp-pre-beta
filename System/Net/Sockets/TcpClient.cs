using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Provides client connections for TCP network services.</summary>
	// Token: 0x020001FD RID: 509
	[Token(Token = "0x20001FD")]
	public class TcpClient : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.TcpClient" /> class.</summary>
		// Token: 0x06000C3E RID: 3134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C3E")]
		[Address(RVA = "0x74FAE0", Offset = "0x74EEE0", VA = "0x1074FAE0")]
		public TcpClient()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.TcpClient" /> class with the specified family.</summary>
		/// <param name="family">The <see cref="P:System.Net.IPAddress.AddressFamily" /> of the IP protocol.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="family" /> parameter is not equal to AddressFamily.InterNetwork  
		///  -or-  
		///  The <paramref name="family" /> parameter is not equal to AddressFamily.InterNetworkV6</exception>
		// Token: 0x06000C3F RID: 3135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0x74FB90", Offset = "0x74EF90", VA = "0x1074FB90")]
		public TcpClient(AddressFamily family)
		{
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C40")]
		[Address(RVA = "0x74FCA0", Offset = "0x74F0A0", VA = "0x1074FCA0")]
		internal TcpClient(Socket acceptedSocket)
		{
		}

		/// <summary>Gets or sets the underlying <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>The underlying network <see cref="T:System.Net.Sockets.Socket" />.</returns>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000268")]
		public Socket Client
		{
			[Token(Token = "0x6000C41")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000C42")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets a value indicating whether the underlying <see cref="T:System.Net.Sockets.Socket" /> for a <see cref="T:System.Net.Sockets.TcpClient" /> is connected to a remote host.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Net.Sockets.TcpClient.Client" /> socket was connected to a remote resource as of the most recent operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00006858 File Offset: 0x00004A58
		[Token(Token = "0x17000269")]
		public bool Connected
		{
			[Token(Token = "0x6000C43")]
			[Address(RVA = "0x74FCF0", Offset = "0x74F0F0", VA = "0x1074FCF0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Connects the client to the specified port on the specified host.</summary>
		/// <param name="hostname">The DNS name of the remote host to which you intend to connect.</param>
		/// <param name="port">The port number of the remote host to which you intend to connect.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="hostname" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="port" /> parameter is not between <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="T:System.Net.Sockets.TcpClient" /> is closed.</exception>
		// Token: 0x06000C44 RID: 3140 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0x74F310", Offset = "0x74E710", VA = "0x1074F310")]
		public void Connect(string hostname, int port)
		{
		}

		/// <summary>Connects the client to a remote TCP host using the specified remote network endpoint.</summary>
		/// <param name="remoteEP">The <see cref="T:System.Net.IPEndPoint" /> to which you intend to connect.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="remoteEp" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when accessing the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.TcpClient" /> is closed.</exception>
		// Token: 0x06000C45 RID: 3141 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0x74F250", Offset = "0x74E650", VA = "0x1074F250")]
		public void Connect(IPEndPoint remoteEP)
		{
		}

		/// <summary>Returns the <see cref="T:System.Net.Sockets.NetworkStream" /> used to send and receive data.</summary>
		/// <returns>The underlying <see cref="T:System.Net.Sockets.NetworkStream" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Net.Sockets.TcpClient" /> is not connected to a remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.TcpClient" /> has been closed.</exception>
		// Token: 0x06000C46 RID: 3142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C46")]
		[Address(RVA = "0x74F990", Offset = "0x74ED90", VA = "0x1074F990")]
		public NetworkStream GetStream()
		{
			return null;
		}

		/// <summary>Disposes this <see cref="T:System.Net.Sockets.TcpClient" /> instance and requests that the underlying TCP connection be closed.</summary>
		// Token: 0x06000C47 RID: 3143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C47")]
		[Address(RVA = "0x74F210", Offset = "0x74E610", VA = "0x1074F210")]
		public void Close()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.TcpClient" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">Set to <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000C48 RID: 3144 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C48")]
		[Address(RVA = "0x74F830", Offset = "0x74EC30", VA = "0x1074F830", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Releases the managed and unmanaged resources used by the <see cref="T:System.Net.Sockets.TcpClient" />.</summary>
		// Token: 0x06000C49 RID: 3145 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C49")]
		[Address(RVA = "0x54AAA0", Offset = "0x549EA0", VA = "0x1054AAA0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Frees resources used by the <see cref="T:System.Net.Sockets.TcpClient" /> class.</summary>
		// Token: 0x06000C4A RID: 3146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Gets or sets the amount of time a <see cref="T:System.Net.Sockets.TcpClient" /> will wait to receive data once a read operation is initiated.</summary>
		/// <returns>The time-out value of the connection in milliseconds. The default value is 0.</returns>
		// Token: 0x1700026A RID: 618
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026A")]
		public int ReceiveTimeout
		{
			[Token(Token = "0x6000C4B")]
			[Address(RVA = "0x74FDA0", Offset = "0x74F1A0", VA = "0x1074FDA0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the amount of time a <see cref="T:System.Net.Sockets.TcpClient" /> will wait for a send operation to complete successfully.</summary>
		/// <returns>The send time-out value, in milliseconds. The default is 0.</returns>
		// Token: 0x1700026B RID: 619
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026B")]
		public int SendTimeout
		{
			[Token(Token = "0x6000C4C")]
			[Address(RVA = "0x74FDD0", Offset = "0x74F1D0", VA = "0x1074FDD0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that disables a delay when send or receive buffers are not full.</summary>
		/// <returns>
		///   <see langword="true" /> if the delay is disabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x1700026C RID: 620
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700026C")]
		public bool NoDelay
		{
			[Token(Token = "0x6000C4D")]
			[Address(RVA = "0x74FD70", Offset = "0x74F170", VA = "0x1074FD70")]
			set
			{
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C4E")]
		[Address(RVA = "0x74FD10", Offset = "0x74F110", VA = "0x1074FD10")]
		private void initialize()
		{
		}

		// Token: 0x04000909 RID: 2313
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000909")]
		private Socket m_ClientSocket;

		// Token: 0x0400090A RID: 2314
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400090A")]
		private bool m_Active;

		// Token: 0x0400090B RID: 2315
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400090B")]
		private NetworkStream m_DataStream;

		// Token: 0x0400090C RID: 2316
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400090C")]
		private AddressFamily m_Family;

		// Token: 0x0400090D RID: 2317
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400090D")]
		private bool m_CleanedUp;
	}
}
