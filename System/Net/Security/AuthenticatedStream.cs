using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Net.Security
{
	/// <summary>Provides methods for passing credentials across a stream and requesting or performing authentication for client-server applications.</summary>
	// Token: 0x02000206 RID: 518
	[Token(Token = "0x2000206")]
	public abstract class AuthenticatedStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Security.AuthenticatedStream" /> class.</summary>
		/// <param name="innerStream">A <see cref="T:System.IO.Stream" /> object used by the <see cref="T:System.Net.Security.AuthenticatedStream" /> for sending and receiving data.</param>
		/// <param name="leaveInnerStreamOpen">A <see cref="T:System.Boolean" /> that indicates whether closing this <see cref="T:System.Net.Security.AuthenticatedStream" /> object also closes <paramref name="innerStream" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="innerStream" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="innerStream" /> is equal to <see cref="F:System.IO.Stream.Null" />.</exception>
		// Token: 0x06000C92 RID: 3218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x73C4D0", Offset = "0x73B8D0", VA = "0x1073C4D0")]
		protected AuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen)
		{
		}

		/// <summary>Gets the stream used by this <see cref="T:System.Net.Security.AuthenticatedStream" /> for sending and receiving data.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> object.</returns>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000279")]
		protected Stream InnerStream
		{
			[Token(Token = "0x6000C93")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Security.AuthenticatedStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000C94 RID: 3220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0x73C3E0", Offset = "0x73B7E0", VA = "0x1073C3E0", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether authentication was successful.</summary>
		/// <returns>
		///   <see langword="true" /> if successful authentication occurred; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000C95 RID: 3221
		[Token(Token = "0x1700027A")]
		public abstract bool IsAuthenticated { [Token(Token = "0x6000C95")] [Address(Slot = "31")] get; }

		// Token: 0x0400094A RID: 2378
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400094A")]
		private Stream _InnerStream;

		// Token: 0x0400094B RID: 2379
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400094B")]
		private bool _LeaveStreamOpen;
	}
}
