using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when the <see cref="P:System.Data.DataColumn.Expression" /> property of a <see cref="T:System.Data.DataColumn" /> cannot be evaluated.</summary>
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000059")]
	[Serializable]
	public class EvaluateException : InvalidExpressionException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.EvaluateException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a particular serialized stream.</param>
		// Token: 0x06000555 RID: 1365 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x7734F0", Offset = "0x7728F0", VA = "0x107734F0")]
		protected EvaluateException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.EvaluateException" /> class.</summary>
		// Token: 0x06000556 RID: 1366 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x250E60", Offset = "0x250260", VA = "0x10250E60")]
		public EvaluateException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.EvaluateException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000557 RID: 1367 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x250ED0", Offset = "0x2502D0", VA = "0x10250ED0")]
		public EvaluateException(string s)
		{
		}
	}
}
