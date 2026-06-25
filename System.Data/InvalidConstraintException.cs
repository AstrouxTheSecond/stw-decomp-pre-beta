using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when incorrectly trying to create or access a relation.</summary>
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	[Serializable]
	public class InvalidConstraintException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidConstraintException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000147 RID: 327 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x4CF580", Offset = "0x4CE980", VA = "0x104CF580")]
		protected InvalidConstraintException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidConstraintException" /> class.</summary>
		// Token: 0x06000148 RID: 328 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x4CF5E0", Offset = "0x4CE9E0", VA = "0x104CF5E0")]
		public InvalidConstraintException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidConstraintException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000149 RID: 329 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x4CF560", Offset = "0x4CE960", VA = "0x104CF560")]
		public InvalidConstraintException(string s)
		{
		}
	}
}
