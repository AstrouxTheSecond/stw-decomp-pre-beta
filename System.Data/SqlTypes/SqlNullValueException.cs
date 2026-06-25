using System;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>The exception that is thrown when the <see langword="Value" /> property of a <see cref="N:System.Data.SqlTypes" /> structure is set to null.</summary>
	// Token: 0x020000AF RID: 175
	[Token(Token = "0x20000AF")]
	[Serializable]
	public sealed class SqlNullValueException : SqlTypeException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlNullValueException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06000A07 RID: 2567 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A07")]
		[Address(RVA = "0x24C800", Offset = "0x24BC00", VA = "0x1024C800")]
		public SqlNullValueException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlNullValueException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="e">The exception that is the cause of the current exception. If the innerException parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06000A08 RID: 2568 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A08")]
		[Address(RVA = "0x24C7D0", Offset = "0x24BBD0", VA = "0x1024C7D0")]
		public SqlNullValueException(string message, Exception e)
		{
		}
	}
}
