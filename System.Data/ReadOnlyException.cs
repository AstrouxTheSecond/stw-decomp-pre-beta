using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to change the value of a read-only column.</summary>
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	[Serializable]
	public class ReadOnlyException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ReadOnlyException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600014D RID: 333 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x4D6540", Offset = "0x4D5940", VA = "0x104D6540")]
		protected ReadOnlyException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ReadOnlyException" /> class.</summary>
		// Token: 0x0600014E RID: 334 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x4D65C0", Offset = "0x4D59C0", VA = "0x104D65C0")]
		public ReadOnlyException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ReadOnlyException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600014F RID: 335 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x4D65A0", Offset = "0x4D59A0", VA = "0x104D65A0")]
		public ReadOnlyException(string s)
		{
		}
	}
}
