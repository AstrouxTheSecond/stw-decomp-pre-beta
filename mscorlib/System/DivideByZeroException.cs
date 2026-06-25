using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is an attempt to divide an integral or <see cref="T:System.Decimal" /> value by zero.</summary>
	// Token: 0x020000D3 RID: 211
	[Token(Token = "0x20000D3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class DivideByZeroException : ArithmeticException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.DivideByZeroException" /> class.</summary>
		// Token: 0x06000789 RID: 1929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000789")]
		[Address(RVA = "0x3D8280", Offset = "0x3D7680", VA = "0x103D8280")]
		public DivideByZeroException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DivideByZeroException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x0600078A RID: 1930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078A")]
		[Address(RVA = "0x3D82E0", Offset = "0x3D76E0", VA = "0x103D82E0")]
		public DivideByZeroException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.DivideByZeroException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x0600078B RID: 1931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078B")]
		[Address(RVA = "0x3D82C0", Offset = "0x3D76C0", VA = "0x103D82C0")]
		protected DivideByZeroException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
