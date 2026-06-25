using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.ComponentModel.Design
{
	/// <summary>The exception that is thrown when an attempt to check out a file that is checked into a source code management program is canceled or fails.</summary>
	// Token: 0x02000125 RID: 293
	[Token(Token = "0x2000125")]
	[Serializable]
	public class CheckoutException : ExternalException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.CheckoutException" /> class with no associated message or error code.</summary>
		// Token: 0x06000683 RID: 1667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000683")]
		[Address(RVA = "0x79D660", Offset = "0x79CA60", VA = "0x1079D660")]
		public CheckoutException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.CheckoutException" /> class with the specified message and error code.</summary>
		/// <param name="message">A message describing the exception.</param>
		/// <param name="errorCode">The error code to pass.</param>
		// Token: 0x06000684 RID: 1668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000684")]
		[Address(RVA = "0x79D670", Offset = "0x79CA70", VA = "0x1079D670")]
		public CheckoutException(string message, int errorCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.CheckoutException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		// Token: 0x06000685 RID: 1669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000685")]
		[Address(RVA = "0x3D82C0", Offset = "0x3D76C0", VA = "0x103D82C0")]
		protected CheckoutException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000686")]
		[Address(RVA = "0x79D600", Offset = "0x79CA00", VA = "0x1079D600")]
		static CheckoutException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.CheckoutException" /> class that specifies that the check out was canceled. This field is read-only.</summary>
		// Token: 0x0400041B RID: 1051
		[Token(Token = "0x400041B")]
		public static readonly CheckoutException Canceled;
	}
}
