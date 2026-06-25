using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to insert a null value into a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is set to <see langword="false" />.</summary>
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	[Serializable]
	public class NoNullAllowedException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600014A RID: 330 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x4D5260", Offset = "0x4D4660", VA = "0x104D5260")]
		protected NoNullAllowedException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class.</summary>
		// Token: 0x0600014B RID: 331 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x4D5220", Offset = "0x4D4620", VA = "0x104D5220")]
		public NoNullAllowedException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.NoNullAllowedException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600014C RID: 332 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x4D5200", Offset = "0x4D4600", VA = "0x104D5200")]
		public NoNullAllowedException(string s)
		{
		}
	}
}
