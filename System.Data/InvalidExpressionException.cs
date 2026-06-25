using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to add a <see cref="T:System.Data.DataColumn" /> that contains an invalid <see cref="P:System.Data.DataColumn.Expression" /> to a <see cref="T:System.Data.DataColumnCollection" />.</summary>
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000058")]
	[Serializable]
	public class InvalidExpressionException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidExpressionException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a given serialized stream.</param>
		// Token: 0x06000552 RID: 1362 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x4CF630", Offset = "0x4CEA30", VA = "0x104CF630")]
		protected InvalidExpressionException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidExpressionException" /> class.</summary>
		// Token: 0x06000553 RID: 1363 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x4CF690", Offset = "0x4CEA90", VA = "0x104CF690")]
		public InvalidExpressionException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InvalidExpressionException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000554 RID: 1364 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x4CF620", Offset = "0x4CEA20", VA = "0x104CF620")]
		public InvalidExpressionException(string s)
		{
		}
	}
}
