using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides an Internet Protocol (IP) address.</summary>
	// Token: 0x0200016E RID: 366
	[Token(Token = "0x200016E")]
	[Serializable]
	public class IPAddress
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.IPAddress" /> class with the address specified as an <see cref="T:System.Int64" />.</summary>
		/// <param name="newAddress">The long value of the IP address. For example, the value 0x2414188f in big-endian format would be the IP address "143.24.20.36".</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="newAddress" /> &lt; 0 or  
		/// <paramref name="newAddress" /> &gt; 0x00000000FFFFFFFF</exception>
		// Token: 0x060007C5 RID: 1989 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0x617680", Offset = "0x616A80", VA = "0x10617680")]
		public IPAddress(long newAddress)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.IPAddress" /> class with the address specified as a <see cref="T:System.Byte" /> array and the specified scope identifier.</summary>
		/// <param name="address">The byte array value of the IP address.</param>
		/// <param name="scopeid">The long value of the scope identifier.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="address" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="address" /> contains a bad IP address.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="scopeid" /> &lt; 0 or  
		/// <paramref name="scopeid" /> &gt; 0x00000000FFFFFFFF</exception>
		// Token: 0x060007C6 RID: 1990 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0x6173F0", Offset = "0x6167F0", VA = "0x106173F0")]
		public IPAddress(byte[] address, long scopeid)
		{
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x6175B0", Offset = "0x6169B0", VA = "0x106175B0")]
		private IPAddress(ushort[] address, uint scopeid)
		{
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x617620", Offset = "0x616A20", VA = "0x10617620")]
		internal IPAddress(int newAddress)
		{
		}

		/// <summary>Determines whether a string is a valid IP address.</summary>
		/// <param name="ipString">The string to validate.</param>
		/// <param name="address">The <see cref="T:System.Net.IPAddress" /> version of the string.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="ipString" /> was able to be parsed as an IP address; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="ipString" /> is null.</exception>
		// Token: 0x060007C9 RID: 1993 RVA: 0x00004CE0 File Offset: 0x00002EE0
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x6171A0", Offset = "0x6165A0", VA = "0x106171A0")]
		public static bool TryParse(string ipString, out IPAddress address)
		{
			return default(bool);
		}

		/// <summary>Converts an IP address string to an <see cref="T:System.Net.IPAddress" /> instance.</summary>
		/// <param name="ipString">A string that contains an IP address in dotted-quad notation for IPv4 and in colon-hexadecimal notation for IPv6.</param>
		/// <returns>An <see cref="T:System.Net.IPAddress" /> instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="ipString" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="ipString" /> is not a valid IP address.</exception>
		// Token: 0x060007CA RID: 1994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x616F50", Offset = "0x616350", VA = "0x10616F50")]
		public static IPAddress Parse(string ipString)
		{
			return null;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x616A60", Offset = "0x615E60", VA = "0x10616A60")]
		private static IPAddress InternalParse(string ipString, bool tryParse)
		{
			return null;
		}

		/// <summary>Provides a copy of the <see cref="T:System.Net.IPAddress" /> as an array of bytes.</summary>
		/// <returns>A <see cref="T:System.Byte" /> array.</returns>
		// Token: 0x060007CC RID: 1996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x616830", Offset = "0x615C30", VA = "0x10616830")]
		public byte[] GetAddressBytes()
		{
			return null;
		}

		/// <summary>Gets the address family of the IP address.</summary>
		/// <returns>Returns <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" /> for IPv4 or <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" /> for IPv6.</returns>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[Token(Token = "0x17000143")]
		public AddressFamily AddressFamily
		{
			[Token(Token = "0x60007CD")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return AddressFamily.Unspecified;
			}
		}

		/// <summary>Gets or sets the IPv6 address scope identifier.</summary>
		/// <returns>A long integer that specifies the scope of the address.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <see langword="AddressFamily" /> = <see langword="InterNetwork" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="scopeId" /> &lt; 0  
		/// -or-
		///
		/// <paramref name="scopeId" /> &gt; 0x00000000FFFFFFFF</exception>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x17000144")]
		public long ScopeId
		{
			[Token(Token = "0x60007CE")]
			[Address(RVA = "0x617790", Offset = "0x616B90", VA = "0x10617790")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Converts an Internet address to its standard notation.</summary>
		/// <returns>A string that contains the IP address in either IPv4 dotted-quad or in IPv6 colon-hexadecimal notation.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">The address family is <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" /> and the address is bad.</exception>
		// Token: 0x060007CF RID: 1999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x616FA0", Offset = "0x6163A0", VA = "0x10616FA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Indicates whether the specified IP address is the loopback address.</summary>
		/// <param name="address">An IP address.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="address" /> is the loopback address; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007D0 RID: 2000 RVA: 0x00004D28 File Offset: 0x00002F28
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x616D50", Offset = "0x616150", VA = "0x10616D50")]
		public static bool IsLoopback(IPAddress address)
		{
			return default(bool);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00004D40 File Offset: 0x00002F40
		[Token(Token = "0x17000145")]
		internal bool IsBroadcast
		{
			[Token(Token = "0x60007D1")]
			[Address(RVA = "0x617710", Offset = "0x616B10", VA = "0x10617710")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00004D58 File Offset: 0x00002F58
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x616650", Offset = "0x615A50", VA = "0x10616650")]
		internal bool Equals(object comparandObj, bool compareScopeId)
		{
			return default(bool);
		}

		/// <summary>Compares two IP addresses.</summary>
		/// <param name="comparand">An <see cref="T:System.Net.IPAddress" /> instance to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the two addresses are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007D3 RID: 2003 RVA: 0x00004D70 File Offset: 0x00002F70
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x616740", Offset = "0x615B40", VA = "0x10616740", Slot = "0")]
		public override bool Equals(object comparand)
		{
			return default(bool);
		}

		/// <summary>Returns a hash value for an IP address.</summary>
		/// <returns>An integer hash value.</returns>
		// Token: 0x060007D4 RID: 2004 RVA: 0x00004D88 File Offset: 0x00002F88
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x616980", Offset = "0x615D80", VA = "0x10616980", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Maps the <see cref="T:System.Net.IPAddress" /> object to an IPv6 address.</summary>
		/// <returns>Returns <see cref="T:System.Net.IPAddress" />.  
		///  An IPv6 address.</returns>
		// Token: 0x060007D5 RID: 2005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x616E40", Offset = "0x616240", VA = "0x10616E40")]
		public IPAddress MapToIPv6()
		{
			return null;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x617200", Offset = "0x616600", VA = "0x10617200")]
		static IPAddress()
		{
		}

		/// <summary>Provides an IP address that indicates that the server must listen for client activity on all network interfaces. This field is read-only.</summary>
		// Token: 0x04000561 RID: 1377
		[Token(Token = "0x4000561")]
		public static readonly IPAddress Any;

		/// <summary>Provides the IP loopback address. This field is read-only.</summary>
		// Token: 0x04000562 RID: 1378
		[Token(Token = "0x4000562")]
		public static readonly IPAddress Loopback;

		/// <summary>Provides the IP broadcast address. This field is read-only.</summary>
		// Token: 0x04000563 RID: 1379
		[Token(Token = "0x4000563")]
		public static readonly IPAddress Broadcast;

		/// <summary>Provides an IP address that indicates that no network interface should be used. This field is read-only.</summary>
		// Token: 0x04000564 RID: 1380
		[Token(Token = "0x4000564")]
		public static readonly IPAddress None;

		// Token: 0x04000565 RID: 1381
		[Token(Token = "0x4000565")]
		internal const long LoopbackMask = 255L;

		// Token: 0x04000566 RID: 1382
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000566")]
		internal long m_Address;

		// Token: 0x04000567 RID: 1383
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000567")]
		[NonSerialized]
		internal string m_ToString;

		/// <summary>The <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" /> method uses the <see cref="F:System.Net.IPAddress.IPv6Any" /> field to indicate that a <see cref="T:System.Net.Sockets.Socket" /> must listen for client activity on all network interfaces.</summary>
		// Token: 0x04000568 RID: 1384
		[Token(Token = "0x4000568")]
		public static readonly IPAddress IPv6Any;

		/// <summary>Provides the IP loopback address. This property is read-only.</summary>
		// Token: 0x04000569 RID: 1385
		[Token(Token = "0x4000569")]
		public static readonly IPAddress IPv6Loopback;

		/// <summary>Provides an IP address that indicates that no network interface should be used. This property is read-only.</summary>
		// Token: 0x0400056A RID: 1386
		[Token(Token = "0x400056A")]
		public static readonly IPAddress IPv6None;

		// Token: 0x0400056B RID: 1387
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400056B")]
		private AddressFamily m_Family;

		// Token: 0x0400056C RID: 1388
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400056C")]
		private ushort[] m_Numbers;

		// Token: 0x0400056D RID: 1389
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400056D")]
		private long m_ScopeId;

		// Token: 0x0400056E RID: 1390
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400056E")]
		private int m_HashCode;

		// Token: 0x0400056F RID: 1391
		[Token(Token = "0x400056F")]
		internal const int IPv4AddressBytes = 4;

		// Token: 0x04000570 RID: 1392
		[Token(Token = "0x4000570")]
		internal const int IPv6AddressBytes = 16;

		// Token: 0x04000571 RID: 1393
		[Token(Token = "0x4000571")]
		internal const int NumberOfLabels = 8;
	}
}
