using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when the value of an argument is outside the allowable range of values as defined by the invoked method.</summary>
	// Token: 0x020000AD RID: 173
	[Token(Token = "0x20000AD")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ArgumentOutOfRangeException : ArgumentException, ISerializable
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000082")]
		private static string RangeMessage
		{
			[Token(Token = "0x600048C")]
			[Address(RVA = "0x98B660", Offset = "0x98AA60", VA = "0x1098B660")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class.</summary>
		// Token: 0x0600048D RID: 1165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x98B300", Offset = "0x98A700", VA = "0x1098B300")]
		public ArgumentOutOfRangeException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class with the name of the parameter that causes this exception.</summary>
		/// <param name="paramName">The name of the parameter that causes this exception.</param>
		// Token: 0x0600048E RID: 1166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x98B380", Offset = "0x98A780", VA = "0x1098B380")]
		public ArgumentOutOfRangeException(string paramName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class with the name of the parameter that causes this exception and a specified error message.</summary>
		/// <param name="paramName">The name of the parameter that caused the exception.</param>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x0600048F RID: 1167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x98B340", Offset = "0x98A740", VA = "0x1098B340")]
		public ArgumentOutOfRangeException(string paramName, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class with the parameter name, the value of the argument, and a specified error message.</summary>
		/// <param name="paramName">The name of the parameter that caused the exception.</param>
		/// <param name="actualValue">The value of the argument that causes this exception.</param>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06000490 RID: 1168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x98B480", Offset = "0x98A880", VA = "0x1098B480")]
		public ArgumentOutOfRangeException(string paramName, object actualValue, string message)
		{
		}

		/// <summary>Gets the error message and the string representation of the invalid argument value, or only the error message if the argument value is null.</summary>
		/// <returns>The text message for this exception. The value of this property takes one of two forms, as follows.  
		///   Condition  
		///
		///   Value  
		///
		///   The <paramref name="actualValue" /> is <see langword="null" />.  
		///
		///   The <paramref name="message" /> string passed to the constructor.  
		///
		///   The <paramref name="actualValue" /> is not <see langword="null" />.  
		///
		///   The <paramref name="message" /> string appended with the string representation of the invalid argument value.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000083")]
		public override string Message
		{
			[Token(Token = "0x6000491")]
			[Address(RVA = "0x98B4C0", Offset = "0x98A8C0", VA = "0x1098B4C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the invalid argument value and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">An object that describes the source or destination of the serialized data.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> object is <see langword="null" />.</exception>
		// Token: 0x06000492 RID: 1170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x98B1E0", Offset = "0x98A5E0", VA = "0x1098B1E0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">An object that describes the source or destination of the serialized data.</param>
		// Token: 0x06000493 RID: 1171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x98B3C0", Offset = "0x98A7C0", VA = "0x1098B3C0")]
		protected ArgumentOutOfRangeException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x040001E8 RID: 488
		[Token(Token = "0x40001E8")]
		private static string _rangeMessage;

		// Token: 0x040001E9 RID: 489
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40001E9")]
		private object m_actualValue;
	}
}
