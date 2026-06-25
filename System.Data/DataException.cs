using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when errors are generated using ADO.NET components.</summary>
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[Serializable]
	public class DataException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified serialization information and context.</summary>
		/// <param name="info">The data necessary to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000137 RID: 311 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x9694B0", Offset = "0x9688B0", VA = "0x109694B0")]
		protected DataException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class. This is the default constructor.</summary>
		// Token: 0x06000138 RID: 312 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x969510", Offset = "0x968910", VA = "0x10969510")]
		public DataException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000139 RID: 313 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x969550", Offset = "0x968950", VA = "0x10969550")]
		public DataException(string s)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataException" /> class with the specified string and inner exception.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		/// <param name="innerException">A reference to an inner exception.</param>
		// Token: 0x0600013A RID: 314 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x545080", Offset = "0x544480", VA = "0x10545080")]
		public DataException(string s, Exception innerException)
		{
		}
	}
}
