using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Listens for connections from TCP network clients.</summary>
	// Token: 0x020001FE RID: 510
	[Token(Token = "0x20001FE")]
	public class TcpListener
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.TcpListener" /> class that listens for incoming connection attempts on the specified local IP address and port number.</summary>
		/// <param name="localaddr">An <see cref="T:System.Net.IPAddress" /> that represents the local IP address.</param>
		/// <param name="port">The port on which to listen for incoming connection attempts.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="localaddr" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="port" /> is not between <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x06000C4F RID: 3151 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x549950", Offset = "0x548D50", VA = "0x10549950")]
		public TcpListener(IPAddress localaddr, int port)
		{
		}

		/// <summary>Creates a new <see cref="T:System.Net.Sockets.TcpListener" /> instance to listen on the specified port.</summary>
		/// <param name="port">The port on which to listen for incoming connection attempts.</param>
		/// <returns>A new <see cref="T:System.Net.Sockets.TcpListener" /> instance to listen on the specified port.</returns>
		// Token: 0x06000C50 RID: 3152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C50")]
		[Address(RVA = "0x549570", Offset = "0x548970", VA = "0x10549570")]
		public static TcpListener Create(int port)
		{
			return null;
		}

		/// <summary>Gets the underlying network <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>The underlying <see cref="T:System.Net.Sockets.Socket" />.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700026D")]
		public Socket Server
		{
			[Token(Token = "0x6000C51")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Starts listening for incoming connection requests.</summary>
		/// <exception cref="T:System.Net.Sockets.SocketException">Use the <see cref="P:System.Net.Sockets.SocketException.ErrorCode" /> property to obtain the specific error code. When you have obtained this code, you can refer to the Windows Sockets version 2 API error code documentation for a detailed description of the error.</exception>
		// Token: 0x06000C52 RID: 3154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C52")]
		[Address(RVA = "0x549890", Offset = "0x548C90", VA = "0x10549890")]
		public void Start()
		{
		}

		/// <summary>Starts listening for incoming connection requests with a maximum number of pending connection.</summary>
		/// <param name="backlog">The maximum length of the pending connections queue.</param>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred while accessing the socket.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="backlog" /> parameter is less than zero or exceeds the maximum number of permitted connections.</exception>
		/// <exception cref="T:System.InvalidOperationException">The underlying <see cref="T:System.Net.Sockets.Socket" /> is null.</exception>
		// Token: 0x06000C53 RID: 3155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0x549720", Offset = "0x548B20", VA = "0x10549720")]
		public void Start(int backlog)
		{
		}

		/// <summary>Closes the listener.</summary>
		/// <exception cref="T:System.Net.Sockets.SocketException">Use the <see cref="P:System.Net.Sockets.SocketException.ErrorCode" /> property to obtain the specific error code. When you have obtained this code, you can refer to the Windows Sockets version 2 API error code documentation for a detailed description of the error.</exception>
		// Token: 0x06000C54 RID: 3156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C54")]
		[Address(RVA = "0x5498B0", Offset = "0x548CB0", VA = "0x105498B0")]
		public void Stop()
		{
		}

		/// <summary>Accepts a pending connection request.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.TcpClient" /> used to send and receive data.</returns>
		/// <exception cref="T:System.InvalidOperationException">The listener has not been started with a call to <see cref="M:System.Net.Sockets.TcpListener.Start" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">Use the <see cref="P:System.Net.Sockets.SocketException.ErrorCode" /> property to obtain the specific error code. When you have obtained this code, you can refer to the Windows Sockets version 2 API error code documentation for a detailed description of the error.</exception>
		// Token: 0x06000C55 RID: 3157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C55")]
		[Address(RVA = "0x5494D0", Offset = "0x5488D0", VA = "0x105494D0")]
		public TcpClient AcceptTcpClient()
		{
			return null;
		}

		// Token: 0x0400090E RID: 2318
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400090E")]
		private IPEndPoint m_ServerSocketEP;

		// Token: 0x0400090F RID: 2319
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400090F")]
		private Socket m_ServerSocket;

		// Token: 0x04000910 RID: 2320
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000910")]
		private bool m_Active;

		// Token: 0x04000911 RID: 2321
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000911")]
		private bool m_ExclusiveAddressUse;
	}
}
