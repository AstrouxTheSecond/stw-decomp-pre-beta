using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when an operation is performed on a disposed object.</summary>
	// Token: 0x0200011C RID: 284
	[Token(Token = "0x200011C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ObjectDisposedException : InvalidOperationException
	{
		// Token: 0x060009F4 RID: 2548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0xB06F50", Offset = "0xB06350", VA = "0x10B06F50")]
		private ObjectDisposedException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with a string containing the name of the disposed object.</summary>
		/// <param name="objectName">A string containing the name of the disposed object.</param>
		// Token: 0x060009F5 RID: 2549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0xB07010", Offset = "0xB06410", VA = "0x10B07010")]
		public ObjectDisposedException(string objectName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with the specified object name and message.</summary>
		/// <param name="objectName">The name of the disposed object.</param>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x060009F6 RID: 2550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0xB06F20", Offset = "0xB06320", VA = "0x10B06F20")]
		public ObjectDisposedException(string objectName, string message)
		{
		}

		/// <summary>Gets the message that describes the error.</summary>
		/// <returns>A string that describes the error.</returns>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C2")]
		public override string Message
		{
			[Token(Token = "0x60009F7")]
			[Address(RVA = "0xB07070", Offset = "0xB06470", VA = "0x10B07070", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the disposed object.</summary>
		/// <returns>A string containing the name of the disposed object.</returns>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C3")]
		public string ObjectName
		{
			[Token(Token = "0x60009F8")]
			[Address(RVA = "0xB07170", Offset = "0xB06570", VA = "0x10B07170")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ObjectDisposedException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x060009F9 RID: 2553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0xB06FB0", Offset = "0xB063B0", VA = "0x10B06FB0")]
		protected ObjectDisposedException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Retrieves the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the parameter name and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x060009FA RID: 2554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0xB06E50", Offset = "0xB06250", VA = "0x10B06E50", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0400045A RID: 1114
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400045A")]
		private string objectName;
	}
}
