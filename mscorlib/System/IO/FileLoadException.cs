using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when a managed assembly is found but cannot be loaded.</summary>
	// Token: 0x02000278 RID: 632
	[Token(Token = "0x2000278")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class FileLoadException : IOException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileLoadException" /> class, setting the <see cref="P:System.Exception.Message" /> property of the new instance to a system-supplied message that describes the error, such as "Could not load the specified file." This message takes into account the current system culture.</summary>
		// Token: 0x06001631 RID: 5681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001631")]
		[Address(RVA = "0x7E8FC0", Offset = "0x7E83C0", VA = "0x107E8FC0")]
		public FileLoadException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileLoadException" /> class with the specified error message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x06001632 RID: 5682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001632")]
		[Address(RVA = "0x7E8F80", Offset = "0x7E8380", VA = "0x107E8F80")]
		public FileLoadException(string message)
		{
		}

		/// <summary>Gets the error message and the name of the file that caused this exception.</summary>
		/// <returns>A string containing the error message and the name of the file that caused this exception.</returns>
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000293")]
		public override string Message
		{
			[Token(Token = "0x6001633")]
			[Address(RVA = "0x7E9130", Offset = "0x7E8530", VA = "0x107E9130", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001634")]
		[Address(RVA = "0x7E8CF0", Offset = "0x7E80F0", VA = "0x107E8CF0")]
		private void SetMessageField()
		{
		}

		/// <summary>Returns the fully qualified name of the current exception, and possibly the error message, the name of the inner exception, and the stack trace.</summary>
		/// <returns>A string containing the fully qualified name of this exception, and possibly the error message, the name of the inner exception, and the stack trace, depending on which <see cref="T:System.IO.FileLoadException" /> constructor is used.</returns>
		// Token: 0x06001635 RID: 5685 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001635")]
		[Address(RVA = "0x7E8D20", Offset = "0x7E8120", VA = "0x107E8D20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileLoadException" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001636 RID: 5686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001636")]
		[Address(RVA = "0x7E9020", Offset = "0x7E8420", VA = "0x107E9020")]
		protected FileLoadException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the log file that describes why an assembly load failed.</summary>
		/// <returns>A string containing errors reported by the assembly cache.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000294")]
		public string FusionLog
		{
			[Token(Token = "0x6001637")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the file name and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06001638 RID: 5688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001638")]
		[Address(RVA = "0x7E8B80", Offset = "0x7E7F80", VA = "0x107E8B80", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001639")]
		[Address(RVA = "0x7E8B20", Offset = "0x7E7F20", VA = "0x107E8B20")]
		internal static string FormatFileLoadExceptionMessage(string fileName, int hResult)
		{
			return null;
		}

		// Token: 0x04000BA1 RID: 2977
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BA1")]
		private string _fileName;

		// Token: 0x04000BA2 RID: 2978
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000BA2")]
		private string _fusionLog;
	}
}
