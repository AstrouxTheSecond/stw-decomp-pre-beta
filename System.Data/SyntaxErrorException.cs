using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when the <see cref="P:System.Data.DataColumn.Expression" /> property of a <see cref="T:System.Data.DataColumn" /> contains a syntax error.</summary>
	// Token: 0x0200005A RID: 90
	[Token(Token = "0x200005A")]
	[Serializable]
	public class SyntaxErrorException : InvalidExpressionException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SyntaxErrorException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a specific serialized stream.</param>
		// Token: 0x06000558 RID: 1368 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x250E70", Offset = "0x250270", VA = "0x10250E70")]
		protected SyntaxErrorException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SyntaxErrorException" /> class.</summary>
		// Token: 0x06000559 RID: 1369 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000559")]
		[Address(RVA = "0x250E60", Offset = "0x250260", VA = "0x10250E60")]
		public SyntaxErrorException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SyntaxErrorException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600055A RID: 1370 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x250ED0", Offset = "0x2502D0", VA = "0x10250ED0")]
		public SyntaxErrorException(string s)
		{
		}
	}
}
