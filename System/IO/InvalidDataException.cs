using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when a data stream is in an invalid format.</summary>
	// Token: 0x02000158 RID: 344
	[Token(Token = "0x2000158")]
	[Serializable]
	public sealed class InvalidDataException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InvalidDataException" /> class.</summary>
		// Token: 0x06000762 RID: 1890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000762")]
		[Address(RVA = "0x84BF60", Offset = "0x84B360", VA = "0x1084BF60")]
		public InvalidDataException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InvalidDataException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06000763 RID: 1891 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000763")]
		[Address(RVA = "0x84BFB0", Offset = "0x84B3B0", VA = "0x1084BFB0")]
		public InvalidDataException(string message)
		{
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000764")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		private InvalidDataException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
