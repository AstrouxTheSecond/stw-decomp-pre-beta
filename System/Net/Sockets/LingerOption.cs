using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Specifies whether a <see cref="T:System.Net.Sockets.Socket" /> will remain connected after a call to the <see cref="M:System.Net.Sockets.Socket.Close" /> or <see cref="M:System.Net.Sockets.TcpClient.Close" /> methods and the length of time it will remain connected, if data remains to be sent.</summary>
	// Token: 0x020001EC RID: 492
	[Token(Token = "0x20001EC")]
	public class LingerOption
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Sockets.LingerOption" /> class.</summary>
		/// <param name="enable">
		///   <see langword="true" /> to remain connected after the <see cref="M:System.Net.Sockets.Socket.Close" /> method is called; otherwise, <see langword="false" />.</param>
		/// <param name="seconds">The number of seconds to remain connected after the <see cref="M:System.Net.Sockets.Socket.Close" /> method is called.</param>
		// Token: 0x06000B82 RID: 2946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0x73E020", Offset = "0x73D420", VA = "0x1073E020")]
		public LingerOption(bool enable, int seconds)
		{
		}

		/// <summary>Gets or sets a value that indicates whether to linger after the <see cref="T:System.Net.Sockets.Socket" /> is closed.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Net.Sockets.Socket" /> should linger after <see cref="M:System.Net.Sockets.Socket.Close" /> is called; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000246 RID: 582
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000246")]
		public bool Enabled
		{
			[Token(Token = "0x6000B83")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			set
			{
			}
		}

		/// <summary>Gets or sets the amount of time to remain connected after calling the <see cref="M:System.Net.Sockets.Socket.Close" /> method if data remains to be sent.</summary>
		/// <returns>The amount of time, in seconds, to remain connected after calling <see cref="M:System.Net.Sockets.Socket.Close" />.</returns>
		// Token: 0x17000247 RID: 583
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000247")]
		public int LingerTime
		{
			[Token(Token = "0x6000B84")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x04000833 RID: 2099
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000833")]
		private bool enabled;

		// Token: 0x04000834 RID: 2100
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000834")]
		private int lingerTime;
	}
}
