using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Security.Authentication
{
	/// <summary>The exception that is thrown when authentication fails for an authentication stream.</summary>
	// Token: 0x0200012F RID: 303
	[Token(Token = "0x200012F")]
	[Serializable]
	public class AuthenticationException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Authentication.AuthenticationException" /> class with no message.</summary>
		// Token: 0x06000695 RID: 1685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000695")]
		[Address(RVA = "0x545040", Offset = "0x544440", VA = "0x10545040")]
		public AuthenticationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Authentication.AuthenticationException" /> class with the specified message and inner exception.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the authentication failure.</param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that is the cause of the current exception.</param>
		// Token: 0x06000696 RID: 1686 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000696")]
		[Address(RVA = "0x545080", Offset = "0x544480", VA = "0x10545080")]
		public AuthenticationException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Authentication.AuthenticationException" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance that contains the information required to deserialize the new <see cref="T:System.Security.Authentication.AuthenticationException" /> instance.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> instance.</param>
		// Token: 0x06000697 RID: 1687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x359D40", Offset = "0x359140", VA = "0x10359D40")]
		protected AuthenticationException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}
	}
}
