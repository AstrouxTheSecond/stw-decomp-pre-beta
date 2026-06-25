using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Implements the Berkeley sockets interface.</summary>
	// Token: 0x020001F1 RID: 497
	[Token(Token = "0x20001F1")]
	public class Socket : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.Socket" /> class using the specified address family, socket type and protocol.</summary>
		/// <param name="addressFamily">One of the <see cref="T:System.Net.Sockets.AddressFamily" /> values.</param>
		/// <param name="socketType">One of the <see cref="T:System.Net.Sockets.SocketType" /> values.</param>
		/// <param name="protocolType">One of the <see cref="T:System.Net.Sockets.ProtocolType" /> values.</param>
		/// <exception cref="T:System.Net.Sockets.SocketException">The combination of <paramref name="addressFamily" />, <paramref name="socketType" />, and <paramref name="protocolType" /> results in an invalid socket.</exception>
		// Token: 0x06000B9C RID: 2972 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B9C")]
		[Address(RVA = "0x74D3F0", Offset = "0x74C7F0", VA = "0x1074D3F0")]
		public Socket(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType)
		{
		}

		/// <summary>Gets a value indicating whether IPv4 support is available and enabled on the current host.</summary>
		/// <returns>
		///   <see langword="true" /> if the current host supports the IPv4 protocol; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x000062E8 File Offset: 0x000044E8
		[Token(Token = "0x1700024F")]
		[Obsolete]
		public static bool SupportsIPv4
		{
			[Token(Token = "0x6000B9D")]
			[Address(RVA = "0x74DCC0", Offset = "0x74D0C0", VA = "0x1074DCC0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates whether the underlying operating system and network adaptors support Internet Protocol version 4 (IPv4).</summary>
		/// <returns>
		///   <see langword="true" /> if the operating system and network adaptors support the IPv4 protocol; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00006300 File Offset: 0x00004500
		[Token(Token = "0x17000250")]
		public static bool OSSupportsIPv4
		{
			[Token(Token = "0x6000B9E")]
			[Address(RVA = "0x74DA40", Offset = "0x74CE40", VA = "0x1074DA40")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the Framework supports IPv6 for certain obsolete <see cref="T:System.Net.Dns" /> members.</summary>
		/// <returns>
		///   <see langword="true" /> if the Framework supports IPv6 for certain obsolete <see cref="T:System.Net.Dns" /> methods; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00006318 File Offset: 0x00004518
		[Token(Token = "0x17000251")]
		[Obsolete]
		public static bool SupportsIPv6
		{
			[Token(Token = "0x6000B9F")]
			[Address(RVA = "0x74DD20", Offset = "0x74D120", VA = "0x1074DD20")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Indicates whether the underlying operating system and network adaptors support Internet Protocol version 6 (IPv6).</summary>
		/// <returns>
		///   <see langword="true" /> if the operating system and network adaptors support the IPv6 protocol; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00006330 File Offset: 0x00004530
		[Token(Token = "0x17000252")]
		public static bool OSSupportsIPv6
		{
			[Token(Token = "0x6000BA0")]
			[Address(RVA = "0x74DAA0", Offset = "0x74CEA0", VA = "0x1074DAA0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the operating system handle for the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>An <see cref="T:System.IntPtr" /> that represents the operating system handle for the <see cref="T:System.Net.Sockets.Socket" />.</returns>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00006348 File Offset: 0x00004548
		[Token(Token = "0x17000253")]
		public IntPtr Handle
		{
			[Token(Token = "0x6000BA1")]
			[Address(RVA = "0x74D7C0", Offset = "0x74CBC0", VA = "0x1074D7C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the address family of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>One of the <see cref="T:System.Net.Sockets.AddressFamily" /> values.</returns>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00006360 File Offset: 0x00004560
		[Token(Token = "0x17000254")]
		public AddressFamily AddressFamily
		{
			[Token(Token = "0x6000BA2")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return AddressFamily.Unspecified;
			}
		}

		/// <summary>Gets the type of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>One of the <see cref="T:System.Net.Sockets.SocketType" /> values.</returns>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00006378 File Offset: 0x00004578
		[Token(Token = "0x17000255")]
		public SocketType SocketType
		{
			[Token(Token = "0x6000BA3")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return (SocketType)0;
			}
		}

		/// <summary>Gets the protocol type of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>One of the <see cref="T:System.Net.Sockets.ProtocolType" /> values.</returns>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00006390 File Offset: 0x00004590
		[Token(Token = "0x17000256")]
		public ProtocolType ProtocolType
		{
			[Token(Token = "0x6000BA4")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return ProtocolType.IP;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.Socket" /> allows only one process to bind to a port.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> allows only one socket to bind to a specific port; otherwise, <see langword="false" />. The default is <see langword="true" /> for Windows Server 2003 and Windows XP Service Pack 2, and <see langword="false" /> for all other versions.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" /> has been called for this <see cref="T:System.Net.Sockets.Socket" />.</exception>
		// Token: 0x17000257 RID: 599
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000257")]
		public bool ExclusiveAddressUse
		{
			[Token(Token = "0x6000BA5")]
			[Address(RVA = "0x74DFB0", Offset = "0x74D3B0", VA = "0x1074DFB0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that specifies the size of the receive buffer of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the size, in bytes, of the receive buffer. The default is 8192.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than 0.</exception>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x000063A8 File Offset: 0x000045A8
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000258")]
		public int ReceiveBufferSize
		{
			[Token(Token = "0x6000BA6")]
			[Address(RVA = "0x74DB00", Offset = "0x74CF00", VA = "0x1074DB00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000BA7")]
			[Address(RVA = "0x74E180", Offset = "0x74D580", VA = "0x1074E180")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that specifies the size of the send buffer of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the size, in bytes, of the send buffer. The default is 8192.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than 0.</exception>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x000063C0 File Offset: 0x000045C0
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000259")]
		public int SendBufferSize
		{
			[Token(Token = "0x6000BA8")]
			[Address(RVA = "0x74DC50", Offset = "0x74D050", VA = "0x1074DC50")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000BA9")]
			[Address(RVA = "0x74E1F0", Offset = "0x74D5F0", VA = "0x1074E1F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.Socket" /> allows Internet Protocol (IP) datagrams to be fragmented.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> allows datagram fragmentation; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This property can be set only for sockets in the <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" /> or <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" /> families.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x1700025A RID: 602
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700025A")]
		public bool DontFragment
		{
			[Token(Token = "0x6000BAA")]
			[Address(RVA = "0x74DE30", Offset = "0x74D230", VA = "0x1074DE30")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.Socket" /> is a dual-mode socket used for both IPv4 and IPv6.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> is a  dual-mode socket; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x000063D8 File Offset: 0x000045D8
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700025B")]
		public bool DualMode
		{
			[Token(Token = "0x6000BAB")]
			[Address(RVA = "0x74D680", Offset = "0x74CA80", VA = "0x1074D680")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000BAC")]
			[Address(RVA = "0x74DEB0", Offset = "0x74D2B0", VA = "0x1074DEB0")]
			set
			{
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000063F0 File Offset: 0x000045F0
		[Token(Token = "0x1700025C")]
		private bool IsDualMode
		{
			[Token(Token = "0x6000BAD")]
			[Address(RVA = "0x74D8B0", Offset = "0x74CCB0", VA = "0x1074D8B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Sends the set of buffers in the list to a connected <see cref="T:System.Net.Sockets.Socket" />, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffers">A list of <see cref="T:System.ArraySegment`1" />s of type <see cref="T:System.Byte" /> that contains the data to be sent.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <returns>The number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffers" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="buffers" /> is empty.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BAE RID: 2990 RVA: 0x00006408 File Offset: 0x00004608
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0x74BF30", Offset = "0x74B330", VA = "0x1074BF30")]
		public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return 0;
		}

		/// <summary>Sends the specified number of bytes of data to a connected <see cref="T:System.Net.Sockets.Socket" />, starting at the specified offset, and using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to be sent.</param>
		/// <param name="offset">The position in the data buffer at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <returns>The number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// An operating system error occurs while accessing the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BAF RID: 2991 RVA: 0x00006420 File Offset: 0x00004620
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0x74C110", Offset = "0x74B510", VA = "0x1074C110")]
		public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags)
		{
			return 0;
		}

		/// <summary>Receives data from a bound <see cref="T:System.Net.Sockets.Socket" /> into a receive buffer.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for the received data.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller in the call stack does not have the required permissions.</exception>
		// Token: 0x06000BB0 RID: 2992 RVA: 0x00006438 File Offset: 0x00004638
		[Token(Token = "0x6000BB0")]
		[Address(RVA = "0x74B690", Offset = "0x74AA90", VA = "0x1074B690")]
		public int Receive(byte[] buffer)
		{
			return 0;
		}

		/// <summary>Receives the specified number of bytes from a bound <see cref="T:System.Net.Sockets.Socket" /> into the specified offset position of the receive buffer, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for received data.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> to store the received data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// The <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> property was not set.  
		/// -or-  
		/// An operating system error occurs while accessing the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller in the call stack does not have the required permissions.</exception>
		// Token: 0x06000BB1 RID: 2993 RVA: 0x00006450 File Offset: 0x00004650
		[Token(Token = "0x6000BB1")]
		[Address(RVA = "0x74B6C0", Offset = "0x74AAC0", VA = "0x1074B6C0")]
		public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags)
		{
			return 0;
		}

		/// <summary>Receives data from a bound <see cref="T:System.Net.Sockets.Socket" /> into the list of receive buffers, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffers">A list of <see cref="T:System.ArraySegment`1" />s of type <see cref="T:System.Byte" /> that contains the received data.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffers" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="buffers" />.Count is zero.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred while attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BB2 RID: 2994 RVA: 0x00006468 File Offset: 0x00004668
		[Token(Token = "0x6000BB2")]
		[Address(RVA = "0x74B160", Offset = "0x74A560", VA = "0x1074B160")]
		public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags)
		{
			return 0;
		}

		/// <summary>Sets low-level operating modes for the <see cref="T:System.Net.Sockets.Socket" /> using the <see cref="T:System.Net.Sockets.IOControlCode" /> enumeration to specify control codes.</summary>
		/// <param name="ioControlCode">A <see cref="T:System.Net.Sockets.IOControlCode" /> value that specifies the control code of the operation to perform.</param>
		/// <param name="optionInValue">An array of type <see cref="T:System.Byte" /> that contains the input data required by the operation.</param>
		/// <param name="optionOutValue">An array of type <see cref="T:System.Byte" /> that contains the output data returned by the operation.</param>
		/// <returns>The number of bytes in the <paramref name="optionOutValue" /> parameter.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to change the blocking mode without using the <see cref="P:System.Net.Sockets.Socket.Blocking" /> property.</exception>
		// Token: 0x06000BB3 RID: 2995 RVA: 0x00006480 File Offset: 0x00004680
		[Token(Token = "0x6000BB3")]
		[Address(RVA = "0x749D50", Offset = "0x749150", VA = "0x10749D50")]
		public int IOControl(IOControlCode ioControlCode, byte[] optionInValue, byte[] optionOutValue)
		{
			return 0;
		}

		/// <summary>Set the IP protection level on a socket.</summary>
		/// <param name="level">The IP protection level to set on this socket.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="level" /> parameter cannot be <see cref="F:System.Net.Sockets.IPProtectionLevel.Unspecified" />. The IP protection level cannot be set to unspecified.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Net.Sockets.AddressFamily" /> of the socket must be either <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" /> or <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" />.</exception>
		// Token: 0x06000BB4 RID: 2996 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BB4")]
		[Address(RVA = "0x74C660", Offset = "0x74BA60", VA = "0x1074C660")]
		public void SetIPProtectionLevel(IPProtectionLevel level)
		{
		}

		/// <summary>Sends data asynchronously to a connected <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to send.</param>
		/// <param name="offset">The zero-based position in the <paramref name="buffer" /> parameter at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous send.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See remarks section below.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is less than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BB5 RID: 2997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB5")]
		[Address(RVA = "0x7482E0", Offset = "0x7476E0", VA = "0x107482E0")]
		public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous send.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information for this asynchronous operation.</param>
		/// <returns>If successful, the number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />; otherwise, an invalid <see cref="T:System.Net.Sockets.Socket" /> error.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginSend(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndSend(System.IAsyncResult)" /> was previously called for the asynchronous send.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BB6 RID: 2998 RVA: 0x00006498 File Offset: 0x00004698
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0x749840", Offset = "0x748C40", VA = "0x10749840")]
		public int EndSend(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Begins to asynchronously receive data from a connected <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for the received data.</param>
		/// <param name="offset">The zero-based position in the <paramref name="buffer" /> parameter at which to store the received data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="callback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the operation is complete.</param>
		/// <param name="state">A user-defined object that contains information about the receive operation. This object is passed to the <see cref="M:System.Net.Sockets.Socket.EndReceive(System.IAsyncResult)" /> delegate when the operation is complete.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous read.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		// Token: 0x06000BB7 RID: 2999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB7")]
		[Address(RVA = "0x7476A0", Offset = "0x746AA0", VA = "0x107476A0")]
		public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous read.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information and any user defined data for this asynchronous operation.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginReceive(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndReceive(System.IAsyncResult)" /> was previously called for the asynchronous read.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BB8 RID: 3000 RVA: 0x000064B0 File Offset: 0x000046B0
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0x7495F0", Offset = "0x7489F0", VA = "0x107495F0")]
		public int EndReceive(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025D")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x6000BB9")]
			[Address(RVA = "0x74D7E0", Offset = "0x74CBE0", VA = "0x1074D7E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x000064C8 File Offset: 0x000046C8
		[Token(Token = "0x1700025E")]
		internal bool CleanedUp
		{
			[Token(Token = "0x6000BBA")]
			[Address(RVA = "0x74D670", Offset = "0x74CA70", VA = "0x1074D670")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x749F70", Offset = "0x749370", VA = "0x10749F70")]
		internal static void InitializeSockets()
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Net.Sockets.Socket" /> class.</summary>
		// Token: 0x06000BBC RID: 3004 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x7491A0", Offset = "0x7485A0", VA = "0x107491A0", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Frees resources used by the <see cref="T:System.Net.Sockets.Socket" /> class.</summary>
		// Token: 0x06000BBD RID: 3005 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x74A280", Offset = "0x749680", VA = "0x1074A280")]
		internal void InternalShutdown(SocketShutdown how)
		{
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x74D330", Offset = "0x74C730", VA = "0x1074D330")]
		internal Socket(AddressFamily family, SocketType type, ProtocolType proto, SafeSocketHandle safe_handle)
		{
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0x74CAA0", Offset = "0x74BEA0", VA = "0x1074CAA0")]
		private void SocketDefaults()
		{
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000064E0 File Offset: 0x000046E0
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x74CCC0", Offset = "0x74C0C0", VA = "0x1074CCC0")]
		private IntPtr Socket_internal(AddressFamily family, SocketType type, ProtocolType proto, out int error)
		{
			return 0;
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the <see cref="T:System.Net.Sockets.Socket" /> can send or receive broadcast packets.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> allows broadcast packets; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">This option is valid for a datagram socket only.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x1700025F RID: 607
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700025F")]
		public bool EnableBroadcast
		{
			[Token(Token = "0x6000BC2")]
			[Address(RVA = "0x74DF30", Offset = "0x74D330", VA = "0x1074DF30")]
			set
			{
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Net.Sockets.Socket" /> is bound to a specific local port.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> is bound to a local port; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x17000260")]
		public bool IsBound
		{
			[Token(Token = "0x6000BC3")]
			[Address(RVA = "0x2CC040", Offset = "0x2CB440", VA = "0x102CC040")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value that specifies whether outgoing multicast packets are delivered to the sending application.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> receives outgoing multicast packets; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000261 RID: 609
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000261")]
		public bool MulticastLoopback
		{
			[Token(Token = "0x6000BC4")]
			[Address(RVA = "0x74E030", Offset = "0x74D430", VA = "0x1074E030")]
			set
			{
			}
		}

		/// <summary>Gets the local endpoint.</summary>
		/// <returns>The <see cref="T:System.Net.EndPoint" /> that the <see cref="T:System.Net.Sockets.Socket" /> is using for communications.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000262")]
		public EndPoint LocalEndPoint
		{
			[Token(Token = "0x6000BC5")]
			[Address(RVA = "0x74D960", Offset = "0x74CD60", VA = "0x1074D960")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x74A670", Offset = "0x749A70", VA = "0x1074A670")]
		private static SocketAddress LocalEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error)
		{
			return null;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x74A790", Offset = "0x749B90", VA = "0x1074A790")]
		private static SocketAddress LocalEndPoint_internal(IntPtr socket, int family, out int error)
		{
			return null;
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Net.Sockets.Socket" /> is in blocking mode.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> will block; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00006510 File Offset: 0x00004710
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000263")]
		public bool Blocking
		{
			[Token(Token = "0x6000BC8")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000BC9")]
			[Address(RVA = "0x74DD80", Offset = "0x74D180", VA = "0x1074DD80")]
			set
			{
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x7487E0", Offset = "0x747BE0", VA = "0x107487E0")]
		private static void Blocking_internal(SafeSocketHandle safeHandle, bool block, out int error)
		{
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0x7488F0", Offset = "0x747CF0", VA = "0x107488F0")]
		internal static void Blocking_internal(IntPtr socket, bool block, out int error)
		{
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Net.Sockets.Socket" /> is connected to a remote host as of the last <see cref="Overload:System.Net.Sockets.Socket.Send" /> or <see cref="Overload:System.Net.Sockets.Socket.Receive" /> operation.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> was connected to a remote resource as of the most recent operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x17000264")]
		public bool Connected
		{
			[Token(Token = "0x6000BCC")]
			[Address(RVA = "0x31F660", Offset = "0x31EA60", VA = "0x1031F660")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that specifies whether the stream <see cref="T:System.Net.Sockets.Socket" /> is using the Nagle algorithm.</summary>
		/// <returns>
		///   <see langword="false" /> if the <see cref="T:System.Net.Sockets.Socket" /> uses the Nagle algorithm; otherwise, <see langword="true" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000265 RID: 613
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000265")]
		public bool NoDelay
		{
			[Token(Token = "0x6000BCD")]
			[Address(RVA = "0x74E100", Offset = "0x74D500", VA = "0x1074E100")]
			set
			{
			}
		}

		/// <summary>Gets the remote endpoint.</summary>
		/// <returns>The <see cref="T:System.Net.EndPoint" /> with which the <see cref="T:System.Net.Sockets.Socket" /> is communicating.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000266")]
		public EndPoint RemoteEndPoint
		{
			[Token(Token = "0x6000BCE")]
			[Address(RVA = "0x74DB70", Offset = "0x74CF70", VA = "0x1074DB70")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0x74B8A0", Offset = "0x74ACA0", VA = "0x1074B8A0")]
		private static SocketAddress RemoteEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error)
		{
			return null;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x74B880", Offset = "0x74AC80", VA = "0x1074B880")]
		private static SocketAddress RemoteEndPoint_internal(IntPtr socket, int family, out int error)
		{
			return null;
		}

		/// <summary>Determines the status of the <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="microSeconds">The time to wait for a response, in microseconds.</param>
		/// <param name="mode">One of the <see cref="T:System.Net.Sockets.SelectMode" /> values.</param>
		/// <returns>The status of the <see cref="T:System.Net.Sockets.Socket" /> based on the polling mode value passed in the <paramref name="mode" /> parameter.  
		///   Mode  
		///
		///   Return Value  
		///
		///  <see cref="F:System.Net.Sockets.SelectMode.SelectRead" /><see langword="true" /> if <see cref="M:System.Net.Sockets.Socket.Listen(System.Int32)" /> has been called and a connection is pending;  
		///
		///  -or-  
		///
		///  <see langword="true" /> if data is available for reading;  
		///
		///  -or-  
		///
		///  <see langword="true" /> if the connection has been closed, reset, or terminated;  
		///
		///  otherwise, returns <see langword="false" />.  
		///
		///  <see cref="F:System.Net.Sockets.SelectMode.SelectWrite" /><see langword="true" />, if processing a <see cref="M:System.Net.Sockets.Socket.Connect(System.Net.EndPoint)" />, and the connection has succeeded;  
		///
		///  -or-  
		///
		///  <see langword="true" /> if data can be sent;  
		///
		///  otherwise, returns <see langword="false" />.  
		///
		///  <see cref="F:System.Net.Sockets.SelectMode.SelectError" /><see langword="true" /> if processing a <see cref="M:System.Net.Sockets.Socket.Connect(System.Net.EndPoint)" /> that does not block, and the connection has failed;  
		///
		///  -or-  
		///
		///  <see langword="true" /> if <see cref="F:System.Net.Sockets.SocketOptionName.OutOfBandInline" /> is not set and out-of-band data is available;  
		///
		///  otherwise, returns <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="mode" /> parameter is not one of the <see cref="T:System.Net.Sockets.SelectMode" /> values.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See remarks below.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BD1 RID: 3025 RVA: 0x00006540 File Offset: 0x00004740
		[Token(Token = "0x6000BD1")]
		[Address(RVA = "0x74A8F0", Offset = "0x749CF0", VA = "0x1074A8F0")]
		public bool Poll(int microSeconds, SelectMode mode)
		{
			return default(bool);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00006558 File Offset: 0x00004758
		[Token(Token = "0x6000BD2")]
		[Address(RVA = "0x74A7D0", Offset = "0x749BD0", VA = "0x1074A7D0")]
		private static bool Poll_internal(SafeSocketHandle safeHandle, SelectMode mode, int timeout, out int error)
		{
			return default(bool);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00006570 File Offset: 0x00004770
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0x74A7B0", Offset = "0x749BB0", VA = "0x1074A7B0")]
		private static bool Poll_internal(IntPtr socket, SelectMode mode, int timeout, out int error)
		{
			return default(bool);
		}

		/// <summary>Creates a new <see cref="T:System.Net.Sockets.Socket" /> for a newly created connection.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.Socket" /> for a newly created connection.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The accepting socket is not listening for connections. You must call <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" /> and <see cref="M:System.Net.Sockets.Socket.Listen(System.Int32)" /> before calling <see cref="M:System.Net.Sockets.Socket.Accept" />.</exception>
		// Token: 0x06000BD4 RID: 3028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD4")]
		[Address(RVA = "0x7470C0", Offset = "0x7464C0", VA = "0x107470C0")]
		public Socket Accept()
		{
			return null;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0x746FC0", Offset = "0x7463C0", VA = "0x10746FC0")]
		internal void Accept(Socket acceptSocket)
		{
		}

		/// <summary>Asynchronously accepts an incoming connection attempt and creates a new <see cref="T:System.Net.Sockets.Socket" /> to handle remote host communication.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information for this asynchronous operation as well as any user defined data.</param>
		/// <returns>A <see cref="T:System.Net.Sockets.Socket" /> to handle communication with the remote host.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not created by a call to <see cref="M:System.Net.Sockets.Socket.BeginAccept(System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See the Remarks section for more information.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndAccept(System.IAsyncResult)" /> method was previously called.</exception>
		/// <exception cref="T:System.NotSupportedException">Windows NT is required for this method.</exception>
		// Token: 0x06000BD6 RID: 3030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0x7492B0", Offset = "0x7486B0", VA = "0x107492B0")]
		public Socket EndAccept(IAsyncResult asyncResult)
		{
			return null;
		}

		/// <summary>Asynchronously accepts an incoming connection attempt and creates a new <see cref="T:System.Net.Sockets.Socket" /> object to handle remote host communication. This method returns a buffer that contains the initial data and the number of bytes transferred.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the bytes transferred.</param>
		/// <param name="bytesTransferred">The number of bytes transferred.</param>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> object that stores state information for this asynchronous operation as well as any user defined data.</param>
		/// <returns>A <see cref="T:System.Net.Sockets.Socket" /> object to handle communication with the remote host.</returns>
		/// <exception cref="T:System.NotSupportedException">Windows NT is required for this method.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> object has been closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is empty.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not created by a call to <see cref="M:System.Net.Sockets.Socket.BeginAccept(System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndAccept(System.IAsyncResult)" /> method was previously called.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		// Token: 0x06000BD7 RID: 3031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0x749210", Offset = "0x748610", VA = "0x10749210")]
		public Socket EndAccept(out byte[] buffer, out int bytesTransferred, IAsyncResult asyncResult)
		{
			return null;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0x746E90", Offset = "0x746290", VA = "0x10746E90")]
		private static SafeSocketHandle Accept_internal(SafeSocketHandle safeHandle, out int error, bool blocking)
		{
			return null;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00006588 File Offset: 0x00004788
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0x746E70", Offset = "0x746270", VA = "0x10746E70")]
		private static IntPtr Accept_internal(IntPtr sock, out int error, bool blocking)
		{
			return 0;
		}

		/// <summary>Associates a <see cref="T:System.Net.Sockets.Socket" /> with a local endpoint.</summary>
		/// <param name="localEP">The local <see cref="T:System.Net.EndPoint" /> to associate with the <see cref="T:System.Net.Sockets.Socket" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="localEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller higher in the call stack does not have permission for the requested operation.</exception>
		// Token: 0x06000BDA RID: 3034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDA")]
		[Address(RVA = "0x7486A0", Offset = "0x747AA0", VA = "0x107486A0")]
		public void Bind(EndPoint localEP)
		{
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDB")]
		[Address(RVA = "0x748570", Offset = "0x747970", VA = "0x10748570")]
		private static void Bind_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error)
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDC")]
		[Address(RVA = "0x748680", Offset = "0x747A80", VA = "0x10748680")]
		private static void Bind_internal(IntPtr sock, SocketAddress sa, out int error)
		{
		}

		/// <summary>Places a <see cref="T:System.Net.Sockets.Socket" /> in a listening state.</summary>
		/// <param name="backlog">The maximum length of the pending connections queue.</param>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BDD RID: 3037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0x74A5B0", Offset = "0x7499B0", VA = "0x1074A5B0")]
		public void Listen(int backlog)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0x74A4A0", Offset = "0x7498A0", VA = "0x1074A4A0")]
		private static void Listen_internal(SafeSocketHandle safeHandle, int backlog, out int error)
		{
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0x74A480", Offset = "0x749880", VA = "0x1074A480")]
		private static void Listen_internal(IntPtr sock, int backlog, out int error)
		{
		}

		/// <summary>Establishes a connection to a remote host. The host is specified by an IP address and a port number.</summary>
		/// <param name="address">The IP address of the remote host.</param>
		/// <param name="port">The port number of the remote host.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="address" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The port number is not valid.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.NotSupportedException">This method is valid for sockets in the <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" /> or <see cref="F:System.Net.Sockets.AddressFamily.InterNetworkV6" /> families.</exception>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="address" /> is zero.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Net.Sockets.Socket" /> has been placed in a listening state by calling <see cref="M:System.Net.Sockets.Socket.Listen(System.Int32)" />.</exception>
		// Token: 0x06000BE0 RID: 3040 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0x748DC0", Offset = "0x7481C0", VA = "0x10748DC0")]
		public void Connect(IPAddress address, int port)
		{
		}

		/// <summary>Establishes a connection to a remote host.</summary>
		/// <param name="remoteEP">An <see cref="T:System.Net.EndPoint" /> that represents the remote device.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="remoteEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller higher in the call stack does not have permission for the requested operation.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Net.Sockets.Socket" /> has been placed in a listening state by calling <see cref="M:System.Net.Sockets.Socket.Listen(System.Int32)" />.</exception>
		// Token: 0x06000BE1 RID: 3041 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0x748AA0", Offset = "0x747EA0", VA = "0x10748AA0")]
		public void Connect(EndPoint remoteEP)
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x7471D0", Offset = "0x7465D0", VA = "0x107471D0")]
		private static void BeginMConnect(SocketAsyncResult sockares)
		{
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x747840", Offset = "0x746C40", VA = "0x10747840")]
		private static void BeginSConnect(SocketAsyncResult sockares)
		{
		}

		/// <summary>Ends a pending asynchronous connection request.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information and any user defined data for this asynchronous operation.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginConnect(System.Net.EndPoint,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndConnect(System.IAsyncResult)" /> was previously called for the asynchronous connection.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BE4 RID: 3044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x749340", Offset = "0x748740", VA = "0x10749340")]
		public void EndConnect(IAsyncResult asyncResult)
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x748990", Offset = "0x747D90", VA = "0x10748990")]
		private static void Connect_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error, bool blocking)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x748970", Offset = "0x747D70", VA = "0x10748970")]
		private static void Connect_internal(IntPtr sock, SocketAddress sa, out int error, bool blocking)
		{
		}

		/// <summary>Closes the socket connection and allows reuse of the socket.</summary>
		/// <param name="reuseSocket">
		///   <see langword="true" /> if this socket can be reused after the current connection is closed; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">This method requires Windows 2000 or earlier, or the exception will be thrown.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> object has been closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x748F40", Offset = "0x748340", VA = "0x10748F40")]
		public void Disconnect(bool reuseSocket)
		{
		}

		/// <summary>Ends a pending asynchronous disconnect request.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> object that stores state information and any user-defined data for this asynchronous operation.</param>
		/// <exception cref="T:System.NotSupportedException">The operating system is Windows 2000 or earlier, and this method requires Windows XP.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> object has been closed.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginDisconnect(System.Boolean,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndDisconnect(System.IAsyncResult)" /> was previously called for the asynchronous connection.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.Net.WebException">The disconnect request has timed out.</exception>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0x7493D0", Offset = "0x7487D0", VA = "0x107493D0")]
		public void EndDisconnect(IAsyncResult asyncResult)
		{
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x748E10", Offset = "0x748210", VA = "0x10748E10")]
		private static void Disconnect_internal(SafeSocketHandle safeHandle, bool reuse, out int error)
		{
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x748F20", Offset = "0x748320", VA = "0x10748F20")]
		private static void Disconnect_internal(IntPtr sock, bool reuse, out int error)
		{
		}

		/// <summary>Receives data from a bound <see cref="T:System.Net.Sockets.Socket" /> into a receive buffer, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for the received data.</param>
		/// <param name="offset">The position in the <paramref name="buffer" /> parameter to store the received data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// The <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> property is not set.  
		/// -or-  
		/// An operating system error occurs while accessing the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller in the call stack does not have the required permissions.</exception>
		// Token: 0x06000BEB RID: 3051 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x74B570", Offset = "0x74A970", VA = "0x1074B570")]
		public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
		{
			return 0;
		}

		/// <summary>Receives data from a bound <see cref="T:System.Net.Sockets.Socket" /> into the list of receive buffers, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffers">A list of <see cref="T:System.ArraySegment`1" />s of type <see cref="T:System.Byte" /> that contains the received data.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffers" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="buffers" />.Count is zero.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred while attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BEC RID: 3052 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0x74B1E0", Offset = "0x74A5E0", VA = "0x1074B1E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
		{
			return 0;
		}

		/// <summary>Begins to asynchronously receive data from a connected <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for the received data.</param>
		/// <param name="offset">The location in <paramref name="buffer" /> to store the received data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <param name="callback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the operation is complete.</param>
		/// <param name="state">A user-defined object that contains information about the receive operation. This object is passed to the <see cref="M:System.Net.Sockets.Socket.EndReceive(System.IAsyncResult)" /> delegate when the operation is complete.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous read.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">
		///   <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		// Token: 0x06000BED RID: 3053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0x747510", Offset = "0x746910", VA = "0x10747510")]
		public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous read.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information and any user defined data for this asynchronous operation.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginReceive(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndReceive(System.IAsyncResult)" /> was previously called for the asynchronous read.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BEE RID: 3054 RVA: 0x000065D0 File Offset: 0x000047D0
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0x749530", Offset = "0x748930", VA = "0x10749530")]
		public int EndReceive(IAsyncResult asyncResult, out SocketError errorCode)
		{
			return 0;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0x74B000", Offset = "0x74A400", VA = "0x1074B000")]
		private unsafe static int Receive_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x6000BF0")]
		[Address(RVA = "0x74B120", Offset = "0x74A520", VA = "0x1074B120")]
		private unsafe static int Receive_internal(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x6000BF1")]
		[Address(RVA = "0x74AEE0", Offset = "0x74A2E0", VA = "0x1074AEE0")]
		private unsafe static int Receive_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0x74B140", Offset = "0x74A540", VA = "0x1074B140")]
		private unsafe static int Receive_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		/// <summary>Receives the specified number of bytes of data into the specified location of the data buffer, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />, and stores the endpoint.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for received data.</param>
		/// <param name="offset">The position in the <paramref name="buffer" /> parameter to store the received data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="remoteEP">An <see cref="T:System.Net.EndPoint" />, passed by reference, that represents the remote server.</param>
		/// <returns>The number of bytes received.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="remoteEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of the <paramref name="buffer" /> minus the value of the offset parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// The <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> property was not set.  
		/// -or-  
		/// An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BF3 RID: 3059 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x6000BF3")]
		[Address(RVA = "0x74AC80", Offset = "0x74A080", VA = "0x1074AC80")]
		public int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP)
		{
			return 0;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0x74ADA0", Offset = "0x74A1A0", VA = "0x1074ADA0")]
		internal int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode)
		{
			return 0;
		}

		/// <summary>Begins to asynchronously receive data from a specified network device.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that is the storage location for the received data.</param>
		/// <param name="offset">The zero-based position in the <paramref name="buffer" /> parameter at which to store the data.</param>
		/// <param name="size">The number of bytes to receive.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="remoteEP">An <see cref="T:System.Net.EndPoint" /> that represents the source of the data.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous read.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="remoteEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller higher in the call stack does not have permission for the requested operation.</exception>
		// Token: 0x06000BF5 RID: 3061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0x747340", Offset = "0x746740", VA = "0x10747340")]
		public IAsyncResult BeginReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous read from a specific endpoint.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information and any user defined data for this asynchronous operation.</param>
		/// <param name="endPoint">The source <see cref="T:System.Net.EndPoint" />.</param>
		/// <returns>If successful, the number of bytes received. If unsuccessful, returns 0.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginReceiveFrom(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.Net.EndPoint@,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndReceiveFrom(System.IAsyncResult,System.Net.EndPoint@)" /> was previously called for the asynchronous read.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0x749460", Offset = "0x748860", VA = "0x10749460")]
		public int EndReceiveFrom(IAsyncResult asyncResult, ref EndPoint endPoint)
		{
			return 0;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0x74AB60", Offset = "0x749F60", VA = "0x1074AB60")]
		private unsafe static int ReceiveFrom_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0x74AB30", Offset = "0x749F30", VA = "0x1074AB30")]
		private unsafe static int ReceiveFrom_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking)
		{
			return 0;
		}

		/// <summary>Sends the specified number of bytes of data to a connected <see cref="T:System.Net.Sockets.Socket" />, starting at the specified offset, and using the specified <see cref="T:System.Net.Sockets.SocketFlags" /></summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to be sent.</param>
		/// <param name="offset">The position in the data buffer at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>The number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// An operating system error occurs while accessing the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BF9 RID: 3065 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0x74BFB0", Offset = "0x74B3B0", VA = "0x1074BFB0")]
		public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode)
		{
			return 0;
		}

		/// <summary>Sends the set of buffers in the list to a connected <see cref="T:System.Net.Sockets.Socket" />, using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffers">A list of <see cref="T:System.ArraySegment`1" />s of type <see cref="T:System.Byte" /> that contains the data to be sent.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>The number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffers" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="buffers" /> is empty.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BFA RID: 3066 RVA: 0x000066D8 File Offset: 0x000048D8
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0x74C2A0", Offset = "0x74B6A0", VA = "0x1074C2A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode)
		{
			return 0;
		}

		/// <summary>Sends data asynchronously to a connected <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to send.</param>
		/// <param name="offset">The zero-based position in the <paramref name="buffer" /> parameter at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous send.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket. See remarks section below.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is less than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BFB RID: 3067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0x748370", Offset = "0x747770", VA = "0x10748370")]
		public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x747C90", Offset = "0x747090", VA = "0x10747C90")]
		private static void BeginSendCallback(SocketAsyncResult sockares, int sent_so_far)
		{
		}

		/// <summary>Ends a pending asynchronous send.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information for this asynchronous operation.</param>
		/// <param name="errorCode">A <see cref="T:System.Net.Sockets.SocketError" /> object that stores the socket error.</param>
		/// <returns>If successful, the number of bytes sent to the <see cref="T:System.Net.Sockets.Socket" />; otherwise, an invalid <see cref="T:System.Net.Sockets.Socket" /> error.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginSend(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndSend(System.IAsyncResult)" /> was previously called for the asynchronous send.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000BFD RID: 3069 RVA: 0x000066F0 File Offset: 0x000048F0
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x749780", Offset = "0x748B80", VA = "0x10749780")]
		public int EndSend(IAsyncResult asyncResult, out SocketError errorCode)
		{
			return 0;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00006708 File Offset: 0x00004908
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x74BDD0", Offset = "0x74B1D0", VA = "0x1074BDD0")]
		private unsafe static int Send_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x00006720 File Offset: 0x00004920
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x74BF10", Offset = "0x74B310", VA = "0x1074BF10")]
		private unsafe static int Send_internal(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00006738 File Offset: 0x00004938
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x74BCB0", Offset = "0x74B0B0", VA = "0x1074BCB0")]
		private unsafe static int Send_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00006750 File Offset: 0x00004950
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x74BEF0", Offset = "0x74B2F0", VA = "0x1074BEF0")]
		private unsafe static int Send_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking)
		{
			return 0;
		}

		/// <summary>Sends the specified number of bytes of data to the specified endpoint, starting at the specified location in the buffer, and using the specified <see cref="T:System.Net.Sockets.SocketFlags" />.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to be sent.</param>
		/// <param name="offset">The position in the data buffer at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="remoteEP">The <see cref="T:System.Net.EndPoint" /> that represents the destination location for the data.</param>
		/// <returns>The number of bytes sent.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="remoteEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">
		///   <paramref name="socketFlags" /> is not a valid combination of values.  
		/// -or-  
		/// An operating system error occurs while accessing the <see cref="T:System.Net.Sockets.Socket" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller in the call stack does not have the required permissions.</exception>
		// Token: 0x06000C02 RID: 3074 RVA: 0x00006768 File Offset: 0x00004968
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0x74BB10", Offset = "0x74AF10", VA = "0x1074BB10")]
		public int SendTo(byte[] buffer, int offset, int size, SocketFlags socketFlags, EndPoint remoteEP)
		{
			return 0;
		}

		/// <summary>Sends data asynchronously to a specific remote host.</summary>
		/// <param name="buffer">An array of type <see cref="T:System.Byte" /> that contains the data to send.</param>
		/// <param name="offset">The zero-based position in <paramref name="buffer" /> at which to begin sending data.</param>
		/// <param name="size">The number of bytes to send.</param>
		/// <param name="socketFlags">A bitwise combination of the <see cref="T:System.Net.Sockets.SocketFlags" /> values.</param>
		/// <param name="remoteEP">An <see cref="T:System.Net.EndPoint" /> that represents the remote device.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object that contains state information for this request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous send.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="remoteEP" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> is less than 0.  
		/// -or-  
		/// <paramref name="offset" /> is greater than the length of <paramref name="buffer" />.  
		/// -or-  
		/// <paramref name="size" /> is less than 0.  
		/// -or-  
		/// <paramref name="size" /> is greater than the length of <paramref name="buffer" /> minus the value of the <paramref name="offset" /> parameter.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller higher in the call stack does not have permission for the requested operation.</exception>
		// Token: 0x06000C03 RID: 3075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0x748100", Offset = "0x747500", VA = "0x10748100")]
		public IAsyncResult BeginSendTo(byte[] buffer, int offset, int size, SocketFlags socketFlags, EndPoint remoteEP, AsyncCallback callback, object state)
		{
			return null;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x747F10", Offset = "0x747310", VA = "0x10747F10")]
		private static void BeginSendToCallback(SocketAsyncResult sockares, int sent_so_far)
		{
		}

		/// <summary>Ends a pending asynchronous send to a specific location.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that stores state information and any user defined data for this asynchronous operation.</param>
		/// <returns>If successful, the number of bytes sent; otherwise, an invalid <see cref="T:System.Net.Sockets.Socket" /> error.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not returned by a call to the <see cref="M:System.Net.Sockets.Socket.BeginSendTo(System.Byte[],System.Int32,System.Int32,System.Net.Sockets.SocketFlags,System.Net.EndPoint,System.AsyncCallback,System.Object)" /> method.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.Sockets.Socket.EndSendTo(System.IAsyncResult)" /> was previously called for the asynchronous send.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000C05 RID: 3077 RVA: 0x00006780 File Offset: 0x00004980
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0x7496F0", Offset = "0x748AF0", VA = "0x107496F0")]
		public int EndSendTo(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x74B9C0", Offset = "0x74ADC0", VA = "0x1074B9C0")]
		private unsafe static int SendTo_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, SocketAddress sa, out int error, bool blocking)
		{
			return 0;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0x74BAE0", Offset = "0x74AEE0", VA = "0x1074BAE0")]
		private unsafe static int SendTo_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, SocketAddress sa, out int error, bool blocking)
		{
			return 0;
		}

		/// <summary>Returns the value of a specified <see cref="T:System.Net.Sockets.Socket" /> option, represented as an object.</summary>
		/// <param name="optionLevel">One of the <see cref="T:System.Net.Sockets.SocketOptionLevel" /> values.</param>
		/// <param name="optionName">One of the <see cref="T:System.Net.Sockets.SocketOptionName" /> values.</param>
		/// <returns>An object that represents the value of the option. When the <paramref name="optionName" /> parameter is set to <see cref="F:System.Net.Sockets.SocketOptionName.Linger" /> the return value is an instance of the <see cref="T:System.Net.Sockets.LingerOption" /> class. When <paramref name="optionName" /> is set to <see cref="F:System.Net.Sockets.SocketOptionName.AddMembership" /> or <see cref="F:System.Net.Sockets.SocketOptionName.DropMembership" />, the return value is an instance of the <see cref="T:System.Net.Sockets.MulticastOption" /> class. When <paramref name="optionName" /> is any other value, the return value is an integer.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.  
		///  -or-  
		///  <paramref name="optionName" /> was set to the unsupported value <see cref="F:System.Net.Sockets.SocketOptionName.MaxConnections" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000C08 RID: 3080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x749940", Offset = "0x748D40", VA = "0x10749940")]
		public object GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName)
		{
			return null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0x749B00", Offset = "0x748F00", VA = "0x10749B00")]
		private static void GetSocketOption_obj_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error)
		{
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0x749AE0", Offset = "0x748EE0", VA = "0x10749AE0")]
		private static void GetSocketOption_obj_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error)
		{
		}

		/// <summary>Sets the specified <see cref="T:System.Net.Sockets.Socket" /> option to the specified <see cref="T:System.Boolean" /> value.</summary>
		/// <param name="optionLevel">One of the <see cref="T:System.Net.Sockets.SocketOptionLevel" /> values.</param>
		/// <param name="optionName">One of the <see cref="T:System.Net.Sockets.SocketOptionName" /> values.</param>
		/// <param name="optionValue">The value of the option, represented as a <see cref="T:System.Boolean" />.</param>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> object has been closed.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		// Token: 0x06000C0B RID: 3083 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0x74C870", Offset = "0x74BC70", VA = "0x1074C870")]
		public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, bool optionValue)
		{
		}

		/// <summary>Sets the specified <see cref="T:System.Net.Sockets.Socket" /> option to the specified integer value.</summary>
		/// <param name="optionLevel">One of the <see cref="T:System.Net.Sockets.SocketOptionLevel" /> values.</param>
		/// <param name="optionName">One of the <see cref="T:System.Net.Sockets.SocketOptionName" /> values.</param>
		/// <param name="optionValue">A value of the option.</param>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		// Token: 0x06000C0C RID: 3084 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x74C890", Offset = "0x74BC90", VA = "0x1074C890")]
		public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue)
		{
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x74C730", Offset = "0x74BB30", VA = "0x1074C730")]
		private static void SetSocketOption_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error)
		{
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x74C840", Offset = "0x74BC40", VA = "0x1074C840")]
		private static void SetSocketOption_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error)
		{
		}

		/// <summary>Sets low-level operating modes for the <see cref="T:System.Net.Sockets.Socket" /> using numerical control codes.</summary>
		/// <param name="ioControlCode">An <see cref="T:System.Int32" /> value that specifies the control code of the operation to perform.</param>
		/// <param name="optionInValue">A <see cref="T:System.Byte" /> array that contains the input data required by the operation.</param>
		/// <param name="optionOutValue">A <see cref="T:System.Byte" /> array that contains the output data returned by the operation.</param>
		/// <returns>The number of bytes in the <paramref name="optionOutValue" /> parameter.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error occurred when attempting to access the socket.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Net.Sockets.Socket" /> has been closed.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to change the blocking mode without using the <see cref="P:System.Net.Sockets.Socket.Blocking" /> property.</exception>
		/// <exception cref="T:System.Security.SecurityException">A caller in the call stack does not have the required permissions.</exception>
		// Token: 0x06000C0F RID: 3087 RVA: 0x000067C8 File Offset: 0x000049C8
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x749E60", Offset = "0x749260", VA = "0x10749E60")]
		public int IOControl(int ioControlCode, byte[] optionInValue, byte[] optionOutValue)
		{
			return 0;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000067E0 File Offset: 0x000049E0
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0x749C10", Offset = "0x749010", VA = "0x10749C10")]
		private static int IOControl_internal(SafeSocketHandle safeHandle, int ioctl_code, byte[] input, byte[] output, out int error)
		{
			return 0;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x000067F8 File Offset: 0x000049F8
		[Token(Token = "0x6000C11")]
		[Address(RVA = "0x749D30", Offset = "0x749130", VA = "0x10749D30")]
		private static int IOControl_internal(IntPtr sock, int ioctl_code, byte[] input, byte[] output, out int error)
		{
			return 0;
		}

		/// <summary>Closes the <see cref="T:System.Net.Sockets.Socket" /> connection and releases all associated resources.</summary>
		// Token: 0x06000C12 RID: 3090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C12")]
		[Address(RVA = "0x748950", Offset = "0x747D50", VA = "0x10748950")]
		public void Close()
		{
		}

		/// <summary>Closes the <see cref="T:System.Net.Sockets.Socket" /> connection and releases all associated resources with a specified timeout to allow queued data to be sent.</summary>
		/// <param name="timeout">Wait up to <paramref name="timeout" /> seconds to send any remaining data, then close the socket.</param>
		// Token: 0x06000C13 RID: 3091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C13")]
		[Address(RVA = "0x748930", Offset = "0x747D30", VA = "0x10748930")]
		public void Close(int timeout)
		{
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C14")]
		[Address(RVA = "0x748910", Offset = "0x747D10", VA = "0x10748910")]
		internal static void Close_internal(IntPtr socket, out int error)
		{
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C15")]
		[Address(RVA = "0x74C970", Offset = "0x74BD70", VA = "0x1074C970")]
		private static void Shutdown_internal(SafeSocketHandle safeHandle, SocketShutdown how, out int error)
		{
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C16")]
		[Address(RVA = "0x74CA80", Offset = "0x74BE80", VA = "0x1074CA80")]
		internal static void Shutdown_internal(IntPtr socket, SocketShutdown how, out int error)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.Socket" />, and optionally disposes of the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to releases only unmanaged resources.</param>
		// Token: 0x06000C17 RID: 3095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0x749010", Offset = "0x748410", VA = "0x10749010", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C18")]
		[Address(RVA = "0x74A340", Offset = "0x749740", VA = "0x1074A340")]
		private void Linger(IntPtr handle)
		{
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C19")]
		[Address(RVA = "0x74CE20", Offset = "0x74C220", VA = "0x1074CE20")]
		private void ThrowIfDisposedAndClosed()
		{
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C1A")]
		[Address(RVA = "0x74CCE0", Offset = "0x74C0E0", VA = "0x1074CCE0")]
		private void ThrowIfBufferNull(byte[] buffer)
		{
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C1B")]
		[Address(RVA = "0x74CD40", Offset = "0x74C140", VA = "0x1074CD40")]
		private void ThrowIfBufferOutOfRange(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C1C")]
		[Address(RVA = "0x74CEA0", Offset = "0x74C2A0", VA = "0x1074CEA0")]
		private void ThrowIfUdp()
		{
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C1D")]
		[Address(RVA = "0x74CF00", Offset = "0x74C300", VA = "0x1074CF00")]
		private SocketAsyncResult ValidateEndIAsyncResult(IAsyncResult ares, string methodName, string argName)
		{
			return null;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0x74AA40", Offset = "0x749E40", VA = "0x1074AA40")]
		private void QueueIOSelectorJob(SemaphoreSlim sem, IntPtr handle, IOSelectorJob job)
		{
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C1F")]
		[Address(RVA = "0x74B740", Offset = "0x74AB40", VA = "0x1074B740")]
		private IPEndPoint RemapIPEndPoint(IPEndPoint input)
		{
			return null;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C20")]
		[Address(RVA = "0x74D660", Offset = "0x74CA60", VA = "0x1074D660")]
		internal static void cancel_blocking_socket_operation(Thread thread)
		{
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00006810 File Offset: 0x00004A10
		[Token(Token = "0x17000267")]
		internal static int FamilyHint
		{
			[Token(Token = "0x6000C21")]
			[Address(RVA = "0x74D730", Offset = "0x74CB30", VA = "0x1074D730")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00006828 File Offset: 0x00004A28
		[Token(Token = "0x6000C22")]
		[Address(RVA = "0x692BC0", Offset = "0x691FC0", VA = "0x10692BC0")]
		private static bool IsProtocolSupported_internal(NetworkInterfaceComponent networkInterface)
		{
			return default(bool);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00006840 File Offset: 0x00004A40
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x74A2F0", Offset = "0x7496F0", VA = "0x1074A2F0")]
		private static bool IsProtocolSupported(NetworkInterfaceComponent networkInterface)
		{
			return default(bool);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0x74CFF0", Offset = "0x74C3F0", VA = "0x1074CFF0")]
		static Socket()
		{
		}

		// Token: 0x0400085B RID: 2139
		[Token(Token = "0x400085B")]
		private static object s_InternalSyncObject;

		// Token: 0x0400085C RID: 2140
		[Token(Token = "0x400085C")]
		internal static bool s_SupportsIPv4;

		// Token: 0x0400085D RID: 2141
		[Token(Token = "0x400085D")]
		internal static bool s_SupportsIPv6;

		// Token: 0x0400085E RID: 2142
		[Token(Token = "0x400085E")]
		internal static bool s_OSSupportsIPv6;

		// Token: 0x0400085F RID: 2143
		[Token(Token = "0x400085F")]
		internal static bool s_Initialized;

		// Token: 0x04000860 RID: 2144
		[Token(Token = "0x4000860")]
		private static bool s_LoggingEnabled;

		// Token: 0x04000861 RID: 2145
		[Token(Token = "0x4000861")]
		internal static bool s_PerfCountersEnabled;

		// Token: 0x04000862 RID: 2146
		[Token(Token = "0x4000862")]
		internal const int DefaultCloseTimeout = -1;

		// Token: 0x04000863 RID: 2147
		[Token(Token = "0x4000863")]
		private const int SOCKET_CLOSED_CODE = 10004;

		// Token: 0x04000864 RID: 2148
		[Token(Token = "0x4000864")]
		private const string TIMEOUT_EXCEPTION_MSG = "A connection attempt failed because the connected party did not properly respondafter a period of time, or established connection failed because connected host has failed to respond";

		// Token: 0x04000865 RID: 2149
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000865")]
		private bool is_closed;

		// Token: 0x04000866 RID: 2150
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000866")]
		private bool is_listening;

		// Token: 0x04000867 RID: 2151
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000867")]
		private bool useOverlappedIO;

		// Token: 0x04000868 RID: 2152
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000868")]
		private int linger_timeout;

		// Token: 0x04000869 RID: 2153
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000869")]
		private AddressFamily addressFamily;

		// Token: 0x0400086A RID: 2154
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400086A")]
		private SocketType socketType;

		// Token: 0x0400086B RID: 2155
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400086B")]
		private ProtocolType protocolType;

		// Token: 0x0400086C RID: 2156
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400086C")]
		internal SafeSocketHandle m_Handle;

		// Token: 0x0400086D RID: 2157
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400086D")]
		internal EndPoint seed_endpoint;

		// Token: 0x0400086E RID: 2158
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400086E")]
		internal SemaphoreSlim ReadSem;

		// Token: 0x0400086F RID: 2159
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400086F")]
		internal SemaphoreSlim WriteSem;

		// Token: 0x04000870 RID: 2160
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000870")]
		internal bool is_blocking;

		// Token: 0x04000871 RID: 2161
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4000871")]
		internal bool is_bound;

		// Token: 0x04000872 RID: 2162
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x4000872")]
		internal bool is_connected;

		// Token: 0x04000873 RID: 2163
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000873")]
		private int m_IntCleanedUp;

		// Token: 0x04000874 RID: 2164
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000874")]
		internal bool connect_in_progress;

		// Token: 0x04000875 RID: 2165
		[Token(Token = "0x4000875")]
		private static AsyncCallback AcceptAsyncCallback;

		// Token: 0x04000876 RID: 2166
		[Token(Token = "0x4000876")]
		private static IOAsyncCallback BeginAcceptCallback;

		// Token: 0x04000877 RID: 2167
		[Token(Token = "0x4000877")]
		private static IOAsyncCallback BeginAcceptReceiveCallback;

		// Token: 0x04000878 RID: 2168
		[Token(Token = "0x4000878")]
		private static AsyncCallback ConnectAsyncCallback;

		// Token: 0x04000879 RID: 2169
		[Token(Token = "0x4000879")]
		private static IOAsyncCallback BeginConnectCallback;

		// Token: 0x0400087A RID: 2170
		[Token(Token = "0x400087A")]
		private static AsyncCallback DisconnectAsyncCallback;

		// Token: 0x0400087B RID: 2171
		[Token(Token = "0x400087B")]
		private static IOAsyncCallback BeginDisconnectCallback;

		// Token: 0x0400087C RID: 2172
		[Token(Token = "0x400087C")]
		private static AsyncCallback ReceiveAsyncCallback;

		// Token: 0x0400087D RID: 2173
		[Token(Token = "0x400087D")]
		private static IOAsyncCallback BeginReceiveCallback;

		// Token: 0x0400087E RID: 2174
		[Token(Token = "0x400087E")]
		private static IOAsyncCallback BeginReceiveGenericCallback;

		// Token: 0x0400087F RID: 2175
		[Token(Token = "0x400087F")]
		private static AsyncCallback ReceiveFromAsyncCallback;

		// Token: 0x04000880 RID: 2176
		[Token(Token = "0x4000880")]
		private static IOAsyncCallback BeginReceiveFromCallback;

		// Token: 0x04000881 RID: 2177
		[Token(Token = "0x4000881")]
		private static AsyncCallback SendAsyncCallback;

		// Token: 0x04000882 RID: 2178
		[Token(Token = "0x4000882")]
		private static IOAsyncCallback BeginSendGenericCallback;

		// Token: 0x04000883 RID: 2179
		[Token(Token = "0x4000883")]
		private static AsyncCallback SendToAsyncCallback;

		// Token: 0x020001F2 RID: 498
		[Token(Token = "0x20001F2")]
		private struct WSABUF
		{
			// Token: 0x04000884 RID: 2180
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000884")]
			public int len;

			// Token: 0x04000885 RID: 2181
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000885")]
			public IntPtr buf;
		}

		// Token: 0x020001F3 RID: 499
		[Token(Token = "0x20001F3")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000C25 RID: 3109 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000C25")]
			[Address(RVA = "0x752290", Offset = "0x751690", VA = "0x10752290")]
			static <>c()
			{
			}

			// Token: 0x06000C26 RID: 3110 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C26")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000C27 RID: 3111 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C27")]
			[Address(RVA = "0x74FE80", Offset = "0x74F280", VA = "0x1074FE80")]
			internal void <BeginSend>b__241_0(IOAsyncResult s)
			{
			}

			// Token: 0x06000C28 RID: 3112 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C28")]
			[Address(RVA = "0x74FE00", Offset = "0x74F200", VA = "0x1074FE00")]
			internal void <BeginSendTo>b__253_0(IOAsyncResult s)
			{
			}

			// Token: 0x06000C29 RID: 3113 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C29")]
			[Address(RVA = "0x74FF60", Offset = "0x74F360", VA = "0x1074FF60")]
			internal void <.cctor>b__309_0(IAsyncResult ares)
			{
			}

			// Token: 0x06000C2A RID: 3114 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2A")]
			[Address(RVA = "0x750D00", Offset = "0x750100", VA = "0x10750D00")]
			internal void <.cctor>b__309_1(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C2B RID: 3115 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2B")]
			[Address(RVA = "0x750E40", Offset = "0x750240", VA = "0x10750E40")]
			internal void <.cctor>b__309_2(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C2C RID: 3116 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2C")]
			[Address(RVA = "0x751030", Offset = "0x750430", VA = "0x10751030")]
			internal void <.cctor>b__309_3(IAsyncResult ares)
			{
			}

			// Token: 0x06000C2D RID: 3117 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2D")]
			[Address(RVA = "0x7512D0", Offset = "0x7506D0", VA = "0x107512D0")]
			internal void <.cctor>b__309_4(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C2E RID: 3118 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2E")]
			[Address(RVA = "0x751560", Offset = "0x750960", VA = "0x10751560")]
			internal void <.cctor>b__309_5(IAsyncResult ares)
			{
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C2F")]
			[Address(RVA = "0x751800", Offset = "0x750C00", VA = "0x10751800")]
			internal void <.cctor>b__309_6(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C30")]
			[Address(RVA = "0x7519E0", Offset = "0x750DE0", VA = "0x107519E0")]
			internal void <.cctor>b__309_7(IAsyncResult ares)
			{
			}

			// Token: 0x06000C31 RID: 3121 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C31")]
			[Address(RVA = "0x751C00", Offset = "0x751000", VA = "0x10751C00")]
			internal void <.cctor>b__309_8(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C32 RID: 3122 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C32")]
			[Address(RVA = "0x751DD0", Offset = "0x7511D0", VA = "0x10751DD0")]
			internal void <.cctor>b__309_9(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C33 RID: 3123 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C33")]
			[Address(RVA = "0x750240", Offset = "0x74F640", VA = "0x10750240")]
			internal void <.cctor>b__309_10(IAsyncResult ares)
			{
			}

			// Token: 0x06000C34 RID: 3124 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C34")]
			[Address(RVA = "0x750520", Offset = "0x74F920", VA = "0x10750520")]
			internal void <.cctor>b__309_11(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C35 RID: 3125 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C35")]
			[Address(RVA = "0x7506C0", Offset = "0x74FAC0", VA = "0x107506C0")]
			internal void <.cctor>b__309_12(IAsyncResult ares)
			{
			}

			// Token: 0x06000C36 RID: 3126 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C36")]
			[Address(RVA = "0x7508E0", Offset = "0x74FCE0", VA = "0x107508E0")]
			internal void <.cctor>b__309_13(IOAsyncResult ares)
			{
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C37")]
			[Address(RVA = "0x750A60", Offset = "0x74FE60", VA = "0x10750A60")]
			internal void <.cctor>b__309_14(IAsyncResult ares)
			{
			}

			// Token: 0x04000886 RID: 2182
			[Token(Token = "0x4000886")]
			public static readonly Socket.<>c <>9;

			// Token: 0x04000887 RID: 2183
			[Token(Token = "0x4000887")]
			public static IOAsyncCallback <>9__241_0;

			// Token: 0x04000888 RID: 2184
			[Token(Token = "0x4000888")]
			public static IOAsyncCallback <>9__253_0;
		}

		// Token: 0x020001F4 RID: 500
		[Token(Token = "0x20001F4")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass242_0
		{
			// Token: 0x06000C38 RID: 3128 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C38")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass242_0()
			{
			}

			// Token: 0x06000C39 RID: 3129 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C39")]
			[Address(RVA = "0x7520E0", Offset = "0x7514E0", VA = "0x107520E0")]
			internal void <BeginSendCallback>b__0(IOAsyncResult s)
			{
			}

			// Token: 0x04000889 RID: 2185
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000889")]
			public int sent_so_far;
		}

		// Token: 0x020001F5 RID: 501
		[Token(Token = "0x20001F5")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass254_0
		{
			// Token: 0x06000C3A RID: 3130 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C3A")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass254_0()
			{
			}

			// Token: 0x06000C3B RID: 3131 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C3B")]
			[Address(RVA = "0x752160", Offset = "0x751560", VA = "0x10752160")]
			internal void <BeginSendToCallback>b__0(IOAsyncResult s)
			{
			}

			// Token: 0x0400088A RID: 2186
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400088A")]
			public int sent_so_far;
		}

		// Token: 0x020001F6 RID: 502
		[Token(Token = "0x20001F6")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass298_0
		{
			// Token: 0x06000C3C RID: 3132 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C3C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass298_0()
			{
			}

			// Token: 0x06000C3D RID: 3133 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C3D")]
			[Address(RVA = "0x7521E0", Offset = "0x7515E0", VA = "0x107521E0")]
			internal void <QueueIOSelectorJob>b__0(Task t)
			{
			}

			// Token: 0x0400088B RID: 2187
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400088B")]
			public Socket <>4__this;

			// Token: 0x0400088C RID: 2188
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400088C")]
			public IOSelectorJob job;

			// Token: 0x0400088D RID: 2189
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400088D")]
			public IntPtr handle;
		}
	}
}
