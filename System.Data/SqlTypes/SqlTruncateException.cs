using System;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>The exception that is thrown when you set a value into a <see cref="N:System.Data.SqlTypes" /> structure would truncate that value.</summary>
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	[Serializable]
	public sealed class SqlTruncateException : SqlTypeException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTruncateException" /> class.</summary>
		// Token: 0x06000A09 RID: 2569 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A09")]
		[Address(RVA = "0x24F590", Offset = "0x24E990", VA = "0x1024F590")]
		public SqlTruncateException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTruncateException" /> class with a specified error message and a reference to the <see cref="T:System.Exception" />.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="e">A reference to an inner <see cref="T:System.Exception" />.</param>
		// Token: 0x06000A0A RID: 2570 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A0A")]
		[Address(RVA = "0x24F5C0", Offset = "0x24E9C0", VA = "0x1024F5C0")]
		public SqlTruncateException(string message, Exception e)
		{
		}
	}
}
