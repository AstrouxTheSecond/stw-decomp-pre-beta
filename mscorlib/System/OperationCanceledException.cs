using System;
using System.Runtime.Serialization;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown in a thread upon cancellation of an operation that the thread was executing.</summary>
	// Token: 0x0200011E RID: 286
	[Token(Token = "0x200011E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class OperationCanceledException : SystemException
	{
		/// <summary>Gets a token associated with the operation that was canceled.</summary>
		/// <returns>A token associated with the operation that was canceled, or a default token.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x00009120 File Offset: 0x00007320
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C5")]
		public CancellationToken CancellationToken
		{
			[Token(Token = "0x60009FF")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return default(CancellationToken);
			}
			[Token(Token = "0x6000A00")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			private set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a system-supplied error message.</summary>
		// Token: 0x06000A01 RID: 2561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A01")]
		[Address(RVA = "0xB07760", Offset = "0xB06B60", VA = "0x10B07760")]
		public OperationCanceledException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x06000A02 RID: 2562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A02")]
		[Address(RVA = "0xB077B0", Offset = "0xB06BB0", VA = "0x10B077B0")]
		public OperationCanceledException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with a specified error message and a cancellation token.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="token">A cancellation token associated with the operation that was canceled.</param>
		// Token: 0x06000A03 RID: 2563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A03")]
		[Address(RVA = "0xB077E0", Offset = "0xB06BE0", VA = "0x10B077E0")]
		public OperationCanceledException(string message, CancellationToken token)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.OperationCanceledException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06000A04 RID: 2564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A04")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected OperationCanceledException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0400045D RID: 1117
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400045D")]
		[NonSerialized]
		private CancellationToken _cancellationToken;
	}
}
