using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Identifies a network address. This is an <see langword="abstract" /> class.</summary>
	// Token: 0x02000165 RID: 357
	[Token(Token = "0x2000165")]
	[Serializable]
	public abstract class EndPoint
	{
		/// <summary>Gets the address family to which the endpoint belongs.</summary>
		/// <returns>One of the <see cref="T:System.Net.Sockets.AddressFamily" /> values.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[Token(Token = "0x17000140")]
		public virtual AddressFamily AddressFamily
		{
			[Token(Token = "0x60007B9")]
			[Address(RVA = "0x6069C0", Offset = "0x605DC0", VA = "0x106069C0", Slot = "4")]
			get
			{
				return AddressFamily.Unspecified;
			}
		}

		/// <summary>Serializes endpoint information into a <see cref="T:System.Net.SocketAddress" /> instance.</summary>
		/// <returns>A <see cref="T:System.Net.SocketAddress" /> instance that contains the endpoint information.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class.</exception>
		// Token: 0x060007BA RID: 1978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BA")]
		[Address(RVA = "0x606980", Offset = "0x605D80", VA = "0x10606980", Slot = "5")]
		public virtual SocketAddress Serialize()
		{
			return null;
		}

		/// <summary>Creates an <see cref="T:System.Net.EndPoint" /> instance from a <see cref="T:System.Net.SocketAddress" /> instance.</summary>
		/// <param name="socketAddress">The socket address that serves as the endpoint for a connection.</param>
		/// <returns>A new <see cref="T:System.Net.EndPoint" /> instance that is initialized from the specified <see cref="T:System.Net.SocketAddress" /> instance.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method when the method is not overridden in a descendant class.</exception>
		// Token: 0x060007BB RID: 1979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x606940", Offset = "0x605D40", VA = "0x10606940", Slot = "6")]
		public virtual EndPoint Create(SocketAddress socketAddress)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.EndPoint" /> class.</summary>
		// Token: 0x060007BC RID: 1980 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected EndPoint()
		{
		}
	}
}
