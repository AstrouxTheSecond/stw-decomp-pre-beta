using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>The exception thrown when an error occurs during serialization or deserialization.</summary>
	// Token: 0x0200040C RID: 1036
	[Token(Token = "0x200040C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class SerializationException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationException" /> class with default properties.</summary>
		// Token: 0x06002172 RID: 8562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002172")]
		[Address(RVA = "0x359D90", Offset = "0x359190", VA = "0x10359D90")]
		public SerializationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationException" /> class with a specified message.</summary>
		/// <param name="message">Indicates the reason why the exception occurred.</param>
		// Token: 0x06002173 RID: 8563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002173")]
		[Address(RVA = "0x359D60", Offset = "0x359160", VA = "0x10359D60")]
		public SerializationException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06002174 RID: 8564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002174")]
		[Address(RVA = "0x359E00", Offset = "0x359200", VA = "0x10359E00")]
		public SerializationException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationException" /> class from serialized data.</summary>
		/// <param name="info">The serialization information object holding the serialized object data in the name-value form.</param>
		/// <param name="context">The contextual information about the source or destination of the exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002175 RID: 8565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002175")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected SerializationException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002176")]
		[Address(RVA = "0x359D00", Offset = "0x359100", VA = "0x10359D00")]
		static SerializationException()
		{
		}

		// Token: 0x040012C5 RID: 4805
		[Token(Token = "0x40012C5")]
		private static string _nullMessage;
	}
}
