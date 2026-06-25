using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when there is an attempt to dynamically access a method that does not exist.</summary>
	// Token: 0x02000114 RID: 276
	[Token(Token = "0x2000114")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class MissingMethodException : MissingMemberException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMethodException" /> class.</summary>
		// Token: 0x060009B6 RID: 2486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B6")]
		[Address(RVA = "0x8324C0", Offset = "0x8318C0", VA = "0x108324C0")]
		public MissingMethodException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMethodException" /> class with a specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x060009B7 RID: 2487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B7")]
		[Address(RVA = "0x832530", Offset = "0x831930", VA = "0x10832530")]
		public MissingMethodException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMethodException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060009B8 RID: 2488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B8")]
		[Address(RVA = "0x831F60", Offset = "0x831360", VA = "0x10831F60")]
		protected MissingMethodException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the text string showing the class name, the method name, and the signature of the missing method. This property is read-only.</summary>
		/// <returns>The error message string.</returns>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C1")]
		public override string Message
		{
			[Token(Token = "0x60009B9")]
			[Address(RVA = "0x832570", Offset = "0x831970", VA = "0x10832570", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.MissingMethodException" /> class with the specified class name and method name.</summary>
		/// <param name="className">The name of the class in which access to a nonexistent method was attempted.</param>
		/// <param name="methodName">The name of the method that cannot be accessed.</param>
		// Token: 0x060009BA RID: 2490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009BA")]
		[Address(RVA = "0x831FC0", Offset = "0x8313C0", VA = "0x10831FC0")]
		public MissingMethodException(string className, string methodName)
		{
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x832470", Offset = "0x831870", VA = "0x10832470")]
		private MissingMethodException(string className, string methodName, string signature, string message)
		{
		}

		// Token: 0x04000453 RID: 1107
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000453")]
		[NonSerialized]
		private string signature;
	}
}
