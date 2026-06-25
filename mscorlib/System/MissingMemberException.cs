using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is an attempt to dynamically access a class member that does not exist or that is not declared as public. If a member in a class library has been removed or renamed, recompile any assemblies that reference that library.</summary>
	// Token: 0x02000113 RID: 275
	[Token(Token = "0x2000113")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MissingMemberException : MemberAccessException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMemberException" /> class.</summary>
		// Token: 0x060009B0 RID: 2480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B0")]
		[Address(RVA = "0x8321F0", Offset = "0x8315F0", VA = "0x108321F0")]
		public MissingMemberException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMemberException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060009B1 RID: 2481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B1")]
		[Address(RVA = "0x832250", Offset = "0x831650", VA = "0x10832250")]
		public MissingMemberException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMemberException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060009B2 RID: 2482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B2")]
		[Address(RVA = "0x832290", Offset = "0x831690", VA = "0x10832290")]
		protected MissingMemberException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the text string showing the class name, the member name, and the signature of the missing member.</summary>
		/// <returns>The error message string.</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C0")]
		public override string Message
		{
			[Token(Token = "0x60009B3")]
			[Address(RVA = "0x832370", Offset = "0x831770", VA = "0x10832370", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60009B4")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		internal static string FormatSignature(byte[] signature)
		{
			return null;
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the class name, the member name, the signature of the missing member, and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> object is <see langword="null" />.</exception>
		// Token: 0x060009B5 RID: 2485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B5")]
		[Address(RVA = "0x8320F0", Offset = "0x8314F0", VA = "0x108320F0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Holds the class name of the missing member.</summary>
		// Token: 0x04000450 RID: 1104
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000450")]
		protected string ClassName;

		/// <summary>Holds the name of the missing member.</summary>
		// Token: 0x04000451 RID: 1105
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000451")]
		protected string MemberName;

		/// <summary>Holds the signature of the missing member.</summary>
		// Token: 0x04000452 RID: 1106
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000452")]
		protected byte[] Signature;
	}
}
