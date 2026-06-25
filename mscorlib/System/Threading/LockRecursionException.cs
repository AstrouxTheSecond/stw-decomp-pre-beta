using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The exception that is thrown when recursive entry into a lock is not compatible with the recursion policy for the lock.</summary>
	// Token: 0x02000313 RID: 787
	[Token(Token = "0x2000313")]
	[Serializable]
	public class LockRecursionException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.LockRecursionException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06001BE3 RID: 7139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE3")]
		[Address(RVA = "0x886B30", Offset = "0x885F30", VA = "0x10886B30")]
		public LockRecursionException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.LockRecursionException" /> class with a specified message that describes the error.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor must make sure that this string has been localized for the current system culture.</param>
		// Token: 0x06001BE4 RID: 7140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE4")]
		[Address(RVA = "0x886B80", Offset = "0x885F80", VA = "0x10886B80")]
		public LockRecursionException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.LockRecursionException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x06001BE5 RID: 7141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BE5")]
		[Address(RVA = "0x886AD0", Offset = "0x885ED0", VA = "0x10886AD0")]
		protected LockRecursionException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
