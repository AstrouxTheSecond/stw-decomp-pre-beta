using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown as a wrapper around the exception thrown by the class initializer. This class cannot be inherited.</summary>
	// Token: 0x02000148 RID: 328
	[Token(Token = "0x2000148")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class TypeInitializationException : SystemException
	{
		// Token: 0x06000D08 RID: 3336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D08")]
		[Address(RVA = "0xFF4560", Offset = "0xFF3960", VA = "0x10FF4560")]
		private TypeInitializationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TypeInitializationException" /> class with the default error message, the specified type name, and a reference to the inner exception that is the root cause of this exception.</summary>
		/// <param name="fullTypeName">The fully qualified name of the type that fails to initialize.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not a null reference (<see langword="Nothing" /> in Visual Basic), the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06000D09 RID: 3337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D09")]
		[Address(RVA = "0xFF44B0", Offset = "0xFF38B0", VA = "0x10FF44B0")]
		public TypeInitializationException(string fullTypeName, Exception innerException)
		{
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0A")]
		[Address(RVA = "0xFF45B0", Offset = "0xFF39B0", VA = "0x10FF45B0")]
		internal TypeInitializationException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the fully qualified name of the type that fails to initialize.</summary>
		/// <returns>The fully qualified name of the type that fails to initialize.</returns>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000138")]
		public string TypeName
		{
			[Token(Token = "0x6000D0B")]
			[Address(RVA = "0xFF4610", Offset = "0xFF3A10", VA = "0x10FF4610")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the type name and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06000D0C RID: 3340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0xFF43F0", Offset = "0xFF37F0", VA = "0x10FF43F0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000547 RID: 1351
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000547")]
		private string _typeName;
	}
}
