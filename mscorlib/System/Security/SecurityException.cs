using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>The exception that is thrown when a security error is detected.</summary>
	// Token: 0x02000381 RID: 897
	[Token(Token = "0x2000381")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class SecurityException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityException" /> class with default properties.</summary>
		// Token: 0x06001E79 RID: 7801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E79")]
		[Address(RVA = "0xABA6E0", Offset = "0xAB9AE0", VA = "0x10ABA6E0")]
		public SecurityException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001E7A RID: 7802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E7A")]
		[Address(RVA = "0xABA760", Offset = "0xAB9B60", VA = "0x10ABA760")]
		public SecurityException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06001E7B RID: 7803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E7B")]
		[Address(RVA = "0xABA780", Offset = "0xAB9B80", VA = "0x10ABA780")]
		protected SecurityException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.SecurityException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001E7C RID: 7804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E7C")]
		[Address(RVA = "0xABA730", Offset = "0xAB9B30", VA = "0x10ABA730")]
		public SecurityException(string message, Exception inner)
		{
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the <see cref="T:System.Security.SecurityException" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06001E7D RID: 7805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E7D")]
		[Address(RVA = "0xABA5E0", Offset = "0xAB99E0", VA = "0x10ABA5E0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns a representation of the current <see cref="T:System.Security.SecurityException" />.</summary>
		/// <returns>A string representation of the current <see cref="T:System.Security.SecurityException" />.</returns>
		// Token: 0x06001E7E RID: 7806 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E7E")]
		[Address(RVA = "0xABA6D0", Offset = "0xAB9AD0", VA = "0x10ABA6D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400111F RID: 4383
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400111F")]
		private string permissionState;
	}
}
