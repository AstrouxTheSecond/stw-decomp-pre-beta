using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when a duplicate database object name is encountered during an add operation in a <see cref="T:System.Data.DataSet" /> -related object.</summary>
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	[Serializable]
	public class DuplicateNameException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000141 RID: 321 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x773430", Offset = "0x772830", VA = "0x10773430")]
		protected DuplicateNameException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class.</summary>
		// Token: 0x06000142 RID: 322 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x7734B0", Offset = "0x7728B0", VA = "0x107734B0")]
		public DuplicateNameException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DuplicateNameException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000143 RID: 323 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x773490", Offset = "0x772890", VA = "0x10773490")]
		public DuplicateNameException(string s)
		{
		}
	}
}
