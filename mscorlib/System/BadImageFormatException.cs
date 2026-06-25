using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when the file image of a dynamic link library (DLL) or an executable program is invalid.</summary>
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class BadImageFormatException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.BadImageFormatException" /> class.</summary>
		// Token: 0x060004DF RID: 1247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x993740", Offset = "0x992B40", VA = "0x10993740")]
		public BadImageFormatException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.BadImageFormatException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x9938A0", Offset = "0x992CA0", VA = "0x109938A0")]
		public BadImageFormatException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.BadImageFormatException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If the <paramref name="inner" /> parameter is not a null reference, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x060004E1 RID: 1249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x993710", Offset = "0x992B10", VA = "0x10993710")]
		public BadImageFormatException(string message, Exception inner)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.BadImageFormatException" /> class with a specified error message and file name.</summary>
		/// <param name="message">A message that describes the error.</param>
		/// <param name="fileName">The full name of the file with the invalid image.</param>
		// Token: 0x060004E2 RID: 1250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x9936E0", Offset = "0x992AE0", VA = "0x109936E0")]
		public BadImageFormatException(string message, string fileName)
		{
		}

		/// <summary>Gets the error message and the name of the file that caused this exception.</summary>
		/// <returns>A string containing the error message and the name of the file that caused this exception.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700008F")]
		public override string Message
		{
			[Token(Token = "0x60004E3")]
			[Address(RVA = "0x9938D0", Offset = "0x992CD0", VA = "0x109938D0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x993410", Offset = "0x992810", VA = "0x10993410")]
		private void SetMessageField()
		{
		}

		/// <summary>Returns the fully qualified name of this exception and possibly the error message, the name of the inner exception, and the stack trace.</summary>
		/// <returns>A string containing the fully qualified name of this exception and possibly the error message, the name of the inner exception, and the stack trace.</returns>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x993480", Offset = "0x992880", VA = "0x10993480", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.BadImageFormatException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x993790", Offset = "0x992B90", VA = "0x10993790")]
		protected BadImageFormatException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the log file that describes why an assembly load failed.</summary>
		/// <returns>A <see langword="String" /> containing errors reported by the assembly cache.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000090")]
		public string FusionLog
		{
			[Token(Token = "0x60004E7")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name, assembly cache log, and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060004E8 RID: 1256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x9932A0", Offset = "0x9926A0", VA = "0x109932A0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000206 RID: 518
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000206")]
		private string _fileName;

		// Token: 0x04000207 RID: 519
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000207")]
		private string _fusionLog;
	}
}
