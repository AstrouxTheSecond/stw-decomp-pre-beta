using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Stores serialized information from <see cref="T:System.Net.EndPoint" /> derived classes.</summary>
	// Token: 0x0200017A RID: 378
	[Token(Token = "0x200017A")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class SocketAddress
	{
		/// <summary>Gets the <see cref="T:System.Net.Sockets.AddressFamily" /> enumerated value of the current <see cref="T:System.Net.SocketAddress" />.</summary>
		/// <returns>One of the <see cref="T:System.Net.Sockets.AddressFamily" /> enumerated values.</returns>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00004E48 File Offset: 0x00003048
		[Token(Token = "0x17000155")]
		public AddressFamily Family
		{
			[Token(Token = "0x600080C")]
			[Address(RVA = "0x746690", Offset = "0x745A90", VA = "0x10746690")]
			get
			{
				return AddressFamily.Unspecified;
			}
		}

		/// <summary>Gets the underlying buffer size of the <see cref="T:System.Net.SocketAddress" />.</summary>
		/// <returns>The underlying buffer size of the <see cref="T:System.Net.SocketAddress" />.</returns>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x17000156")]
		public int Size
		{
			[Token(Token = "0x600080D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the specified index element in the underlying buffer.</summary>
		/// <param name="offset">The array index element of the desired information.</param>
		/// <returns>The value of the specified index element in the underlying buffer.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The specified index does not exist in the buffer.</exception>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x17000157")]
		public byte Item
		{
			[Token(Token = "0x600080E")]
			[Address(RVA = "0x7466E0", Offset = "0x745AE0", VA = "0x107466E0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.SocketAddress" /> class using the specified address family and buffer size.</summary>
		/// <param name="family">An <see cref="T:System.Net.Sockets.AddressFamily" /> enumerated value.</param>
		/// <param name="size">The number of bytes to allocate for the underlying buffer.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="size" /> is less than 2. These 2 bytes are needed to store <paramref name="family" />.</exception>
		// Token: 0x0600080F RID: 2063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x746210", Offset = "0x745610", VA = "0x10746210")]
		public SocketAddress(AddressFamily family, int size)
		{
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x746300", Offset = "0x745700", VA = "0x10746300")]
		internal SocketAddress(IPAddress ipAddress)
		{
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000811")]
		[Address(RVA = "0x7461B0", Offset = "0x7455B0", VA = "0x107461B0")]
		internal SocketAddress(IPAddress ipaddress, int port)
		{
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000812")]
		[Address(RVA = "0x745B50", Offset = "0x744F50", VA = "0x10745B50")]
		internal IPAddress GetIPAddress()
		{
			return null;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x745DA0", Offset = "0x7451A0", VA = "0x10745DA0")]
		internal IPEndPoint GetIPEndPoint()
		{
			return null;
		}

		/// <summary>Determines whether the specified <see langword="Object" /> is equal to the current <see langword="Object" />.</summary>
		/// <param name="comparand">The <see cref="T:System.Object" /> to compare with the current <see langword="Object" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see langword="Object" /> is equal to the current <see langword="Object" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000814 RID: 2068 RVA: 0x00004E90 File Offset: 0x00003090
		[Token(Token = "0x6000814")]
		[Address(RVA = "0x7459B0", Offset = "0x744DB0", VA = "0x107459B0", Slot = "0")]
		public override bool Equals(object comparand)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for a particular type, suitable for use in hashing algorithms and data structures like a hash table.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Object" />.</returns>
		// Token: 0x06000815 RID: 2069 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x6000815")]
		[Address(RVA = "0x745A50", Offset = "0x744E50", VA = "0x10745A50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns information about the socket address.</summary>
		/// <returns>A string that contains information about the <see cref="T:System.Net.SocketAddress" />.</returns>
		// Token: 0x06000816 RID: 2070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000816")]
		[Address(RVA = "0x745E40", Offset = "0x745240", VA = "0x10745E40", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000589 RID: 1417
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000589")]
		internal int m_Size;

		// Token: 0x0400058A RID: 1418
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400058A")]
		internal byte[] m_Buffer;

		// Token: 0x0400058B RID: 1419
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400058B")]
		private bool m_changed;

		// Token: 0x0400058C RID: 1420
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400058C")]
		private int m_hash;
	}
}
