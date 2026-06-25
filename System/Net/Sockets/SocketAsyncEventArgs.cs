using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Represents an asynchronous socket operation.</summary>
	// Token: 0x02000202 RID: 514
	[Token(Token = "0x2000202")]
	public class SocketAsyncEventArgs : EventArgs, IDisposable
	{
		/// <summary>Gets or sets the socket to use or the socket created for accepting a connection with an asynchronous socket method.</summary>
		/// <returns>The <see cref="T:System.Net.Sockets.Socket" /> to use or the socket created for accepting a connection with an asynchronous socket method.</returns>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000274")]
		public Socket AcceptSocket
		{
			[Token(Token = "0x6000C7B")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000C7C")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets the number of bytes transferred in the socket operation.</summary>
		/// <returns>An <see cref="T:System.Int32" /> that contains the number of bytes transferred in the socket operation.</returns>
		// Token: 0x17000275 RID: 629
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000275")]
		internal int BytesTransferred
		{
			[Token(Token = "0x6000C7D")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the result of the asynchronous socket operation.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.SocketError" /> that represents the result of the asynchronous socket operation.</returns>
		// Token: 0x17000276 RID: 630
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000276")]
		public SocketError SocketError
		{
			[Token(Token = "0x6000C7E")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C7F")]
		[Address(RVA = "0x746780", Offset = "0x745B80", VA = "0x10746780")]
		private void Dispose(bool disposing)
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Sockets.SocketAsyncEventArgs" /> instance and optionally disposes of the managed resources.</summary>
		// Token: 0x06000C80 RID: 3200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0x7467A0", Offset = "0x745BA0", VA = "0x107467A0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x746760", Offset = "0x745B60", VA = "0x10746760")]
		internal void Complete()
		{
		}

		/// <summary>Represents a method that is called when an asynchronous operation completes.</summary>
		/// <param name="e">The event that is signaled.</param>
		// Token: 0x06000C82 RID: 3202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0x746800", Offset = "0x745C00", VA = "0x10746800", Slot = "5")]
		protected virtual void OnCompleted(SocketAsyncEventArgs e)
		{
		}

		// Token: 0x04000921 RID: 2337
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000921")]
		private bool disposed;

		// Token: 0x04000922 RID: 2338
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000922")]
		internal int in_progress;

		// Token: 0x04000923 RID: 2339
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000923")]
		internal EndPoint remote_ep;

		// Token: 0x04000924 RID: 2340
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000924")]
		internal Socket current_socket;

		// Token: 0x04000925 RID: 2341
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000925")]
		[CompilerGenerated]
		private Socket <AcceptSocket>k__BackingField;

		// Token: 0x04000926 RID: 2342
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000926")]
		[CompilerGenerated]
		private int <BytesTransferred>k__BackingField;

		// Token: 0x04000927 RID: 2343
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000927")]
		[CompilerGenerated]
		private SocketError <SocketError>k__BackingField;

		// Token: 0x04000928 RID: 2344
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000928")]
		[CompilerGenerated]
		private EventHandler<SocketAsyncEventArgs> Completed;
	}
}
