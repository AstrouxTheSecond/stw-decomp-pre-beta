using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is an attempt to dynamically access a field that does not exist. If a field in a class library has been removed or renamed, recompile any assemblies that reference that library.</summary>
	// Token: 0x02000112 RID: 274
	[Token(Token = "0x2000112")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MissingFieldException : MissingMemberException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.MissingFieldException" /> class.</summary>
		// Token: 0x060009AB RID: 2475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AB")]
		[Address(RVA = "0x831EF0", Offset = "0x8312F0", VA = "0x10831EF0")]
		public MissingFieldException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingFieldException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x060009AC RID: 2476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AC")]
		[Address(RVA = "0x831F80", Offset = "0x831380", VA = "0x10831F80")]
		public MissingFieldException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingFieldException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060009AD RID: 2477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AD")]
		[Address(RVA = "0x831F60", Offset = "0x831360", VA = "0x10831F60")]
		protected MissingFieldException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the text string showing the signature of the missing field, the class name, and the field name. This property is read-only.</summary>
		/// <returns>The error message string.</returns>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000BF")]
		public override string Message
		{
			[Token(Token = "0x60009AE")]
			[Address(RVA = "0x832000", Offset = "0x831400", VA = "0x10832000", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingFieldException" /> class with the specified class name and field name.</summary>
		/// <param name="className">The name of the class in which access to a nonexistent field was attempted.</param>
		/// <param name="fieldName">The name of the field that cannot be accessed.</param>
		// Token: 0x060009AF RID: 2479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x831FC0", Offset = "0x8313C0", VA = "0x10831FC0")]
		public MissingFieldException(string className, string fieldName)
		{
		}
	}
}
