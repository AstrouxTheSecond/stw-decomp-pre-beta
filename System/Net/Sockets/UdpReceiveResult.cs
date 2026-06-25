using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Presents UDP receive result information from a call to the <see cref="M:System.Net.Sockets.UdpClient.ReceiveAsync" /> method.</summary>
	// Token: 0x02000200 RID: 512
	[Token(Token = "0x2000200")]
	public struct UdpReceiveResult : IEquatable<UdpReceiveResult>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.UdpReceiveResult" /> class.</summary>
		/// <param name="buffer">A buffer for data to receive in the UDP packet.</param>
		/// <param name="remoteEndPoint">The remote endpoint of the UDP packet.</param>
		// Token: 0x06000C70 RID: 3184 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C70")]
		[Address(RVA = "0x54BAC0", Offset = "0x54AEC0", VA = "0x1054BAC0")]
		public UdpReceiveResult(byte[] buffer, IPEndPoint remoteEndPoint)
		{
		}

		/// <summary>Gets a buffer with the data received in the UDP packet.</summary>
		/// <returns>A <see cref="T:System.Byte" /> array with the data received in the UDP packet.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000272")]
		public byte[] Buffer
		{
			[Token(Token = "0x6000C71")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the remote endpoint from which the UDP packet was received.</summary>
		/// <returns>The remote endpoint from which the UDP packet was received.</returns>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000273")]
		public IPEndPoint RemoteEndPoint
		{
			[Token(Token = "0x6000C72")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x06000C73 RID: 3187 RVA: 0x000068D0 File Offset: 0x00004AD0
		[Token(Token = "0x6000C73")]
		[Address(RVA = "0x54BA70", Offset = "0x54AE70", VA = "0x1054BA70", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Net.Sockets.UdpReceiveResult" /> and equals the value of the instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C74 RID: 3188 RVA: 0x000068E8 File Offset: 0x00004AE8
		[Token(Token = "0x6000C74")]
		[Address(RVA = "0x54B9E0", Offset = "0x54ADE0", VA = "0x1054B9E0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="other" /> is an instance of <see cref="T:System.Net.Sockets.UdpReceiveResult" /> and equals the value of the instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000C75 RID: 3189 RVA: 0x00006900 File Offset: 0x00004B00
		[Token(Token = "0x6000C75")]
		[Address(RVA = "0x54B9B0", Offset = "0x54ADB0", VA = "0x1054B9B0", Slot = "4")]
		public bool Equals(UdpReceiveResult other)
		{
			return default(bool);
		}

		// Token: 0x04000919 RID: 2329
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000919")]
		private byte[] m_buffer;

		// Token: 0x0400091A RID: 2330
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400091A")]
		private IPEndPoint m_remoteEndPoint;
	}
}
