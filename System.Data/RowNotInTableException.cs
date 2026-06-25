using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to perform an operation on a <see cref="T:System.Data.DataRow" /> that is not in a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	[Serializable]
	public class RowNotInTableException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.RowNotInTableException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000150 RID: 336 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x4D7450", Offset = "0x4D6850", VA = "0x104D7450")]
		protected RowNotInTableException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.RowNotInTableException" /> class.</summary>
		// Token: 0x06000151 RID: 337 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x4D74B0", Offset = "0x4D68B0", VA = "0x104D74B0")]
		public RowNotInTableException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.RowNotInTableException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000152 RID: 338 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x4D74F0", Offset = "0x4D68F0", VA = "0x104D74F0")]
		public RowNotInTableException(string s)
		{
		}
	}
}
