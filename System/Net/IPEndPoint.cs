using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Represents a network endpoint as an IP address and a port number.</summary>
	// Token: 0x0200016F RID: 367
	[Token(Token = "0x200016F")]
	[Serializable]
	public class IPEndPoint : EndPoint
	{
		/// <summary>Gets the Internet Protocol (IP) address family.</summary>
		/// <returns>Returns <see cref="F:System.Net.Sockets.AddressFamily.InterNetwork" />.</returns>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Token(Token = "0x17000146")]
		public override AddressFamily AddressFamily
		{
			[Token(Token = "0x60007D7")]
			[Address(RVA = "0x557280", Offset = "0x556680", VA = "0x10557280", Slot = "4")]
			get
			{
				return AddressFamily.Unspecified;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.IPEndPoint" /> class with the specified address and port number.</summary>
		/// <param name="address">An <see cref="T:System.Net.IPAddress" />.</param>
		/// <param name="port">The port number associated with the <paramref name="address" />, or 0 to specify any available port. <paramref name="port" /> is in host order.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="address" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="port" /> is less than <see cref="F:System.Net.IPEndPoint.MinPort" />.  
		/// -or-  
		/// <paramref name="port" /> is greater than <see cref="F:System.Net.IPEndPoint.MaxPort" />.  
		/// -or-  
		/// <paramref name="address" /> is less than 0 or greater than 0x00000000FFFFFFFF.</exception>
		// Token: 0x060007D8 RID: 2008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x73CEA0", Offset = "0x73C2A0", VA = "0x1073CEA0")]
		public IPEndPoint(IPAddress address, int port)
		{
		}

		/// <summary>Gets or sets the IP address of the endpoint.</summary>
		/// <returns>An <see cref="T:System.Net.IPAddress" /> instance containing the IP address of the endpoint.</returns>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000147")]
		public IPAddress Address
		{
			[Token(Token = "0x60007D9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the port number of the endpoint.</summary>
		/// <returns>An integer value in the range <see cref="F:System.Net.IPEndPoint.MinPort" /> to <see cref="F:System.Net.IPEndPoint.MaxPort" /> indicating the port number of the endpoint.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value that was specified for a set operation is less than <see cref="F:System.Net.IPEndPoint.MinPort" /> or greater than <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00004DB8 File Offset: 0x00002FB8
		[Token(Token = "0x17000148")]
		public int Port
		{
			[Token(Token = "0x60007DA")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns the IP address and port number of the specified endpoint.</summary>
		/// <returns>A string containing the IP address and the port number of the specified endpoint (for example, 192.168.1.2:80).</returns>
		// Token: 0x060007DB RID: 2011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x73CD70", Offset = "0x73C170", VA = "0x1073CD70", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Serializes endpoint information into a <see cref="T:System.Net.SocketAddress" /> instance.</summary>
		/// <returns>A <see cref="T:System.Net.SocketAddress" /> instance containing the socket address for the endpoint.</returns>
		// Token: 0x060007DC RID: 2012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x73CCD0", Offset = "0x73C0D0", VA = "0x1073CCD0", Slot = "5")]
		public override SocketAddress Serialize()
		{
			return null;
		}

		/// <summary>Creates an endpoint from a socket address.</summary>
		/// <param name="socketAddress">The <see cref="T:System.Net.SocketAddress" /> to use for the endpoint.</param>
		/// <returns>An <see cref="T:System.Net.EndPoint" /> instance using the specified socket address.</returns>
		/// <exception cref="T:System.ArgumentException">The AddressFamily of <paramref name="socketAddress" /> is not equal to the AddressFamily of the current instance.  
		///  -or-  
		///  <paramref name="socketAddress" />.Size &lt; 8.</exception>
		// Token: 0x060007DD RID: 2013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007DD")]
		[Address(RVA = "0x73C8A0", Offset = "0x73BCA0", VA = "0x1073C8A0", Slot = "6")]
		public override EndPoint Create(SocketAddress socketAddress)
		{
			return null;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />.</summary>
		/// <param name="comparand">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Object" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060007DE RID: 2014 RVA: 0x00004DD0 File Offset: 0x00002FD0
		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x73CBC0", Offset = "0x73BFC0", VA = "0x1073CBC0", Slot = "0")]
		public override bool Equals(object comparand)
		{
			return default(bool);
		}

		/// <summary>Returns a hash value for a <see cref="T:System.Net.IPEndPoint" /> instance.</summary>
		/// <returns>An integer hash value.</returns>
		// Token: 0x060007DF RID: 2015 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x73CCA0", Offset = "0x73C0A0", VA = "0x1073CCA0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007E0")]
		[Address(RVA = "0x73CE00", Offset = "0x73C200", VA = "0x1073CE00")]
		static IPEndPoint()
		{
		}

		/// <summary>Specifies the minimum value that can be assigned to the <see cref="P:System.Net.IPEndPoint.Port" /> property. This field is read-only.</summary>
		// Token: 0x04000572 RID: 1394
		[Token(Token = "0x4000572")]
		public const int MinPort = 0;

		/// <summary>Specifies the maximum value that can be assigned to the <see cref="P:System.Net.IPEndPoint.Port" /> property. The MaxPort value is set to 0x0000FFFF. This field is read-only.</summary>
		// Token: 0x04000573 RID: 1395
		[Token(Token = "0x4000573")]
		public const int MaxPort = 65535;

		// Token: 0x04000574 RID: 1396
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000574")]
		private IPAddress m_Address;

		// Token: 0x04000575 RID: 1397
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000575")]
		private int m_Port;

		// Token: 0x04000576 RID: 1398
		[Token(Token = "0x4000576")]
		internal const int AnyPort = 0;

		// Token: 0x04000577 RID: 1399
		[Token(Token = "0x4000577")]
		internal static IPEndPoint Any;

		// Token: 0x04000578 RID: 1400
		[Token(Token = "0x4000578")]
		internal static IPEndPoint IPv6Any;
	}
}
