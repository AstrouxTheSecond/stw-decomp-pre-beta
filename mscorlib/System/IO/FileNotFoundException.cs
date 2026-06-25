using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>The exception that is thrown when an attempt to access a file that does not exist on disk fails.</summary>
	// Token: 0x02000279 RID: 633
	[Token(Token = "0x2000279")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class FileNotFoundException : IOException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileNotFoundException" /> class with its message string set to a system-supplied message.</summary>
		// Token: 0x0600163A RID: 5690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600163A")]
		[Address(RVA = "0x7E95A0", Offset = "0x7E89A0", VA = "0x107E95A0")]
		public FileNotFoundException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileNotFoundException" /> class with a specified error message.</summary>
		/// <param name="message">A description of the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x0600163B RID: 5691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600163B")]
		[Address(RVA = "0x7E9600", Offset = "0x7E8A00", VA = "0x107E9600")]
		public FileNotFoundException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileNotFoundException" /> class with a specified error message, and the file name that cannot be found.</summary>
		/// <param name="message">A description of the error. The content of <paramref name="message" /> is intended to be understood by humans. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="fileName">The full name of the file with the invalid image.</param>
		// Token: 0x0600163C RID: 5692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600163C")]
		[Address(RVA = "0x7E9640", Offset = "0x7E8A40", VA = "0x107E9640")]
		public FileNotFoundException(string message, string fileName)
		{
		}

		/// <summary>Gets the error message that explains the reason for the exception.</summary>
		/// <returns>The error message.</returns>
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000295")]
		public override string Message
		{
			[Token(Token = "0x600163D")]
			[Address(RVA = "0x7E9790", Offset = "0x7E8B90", VA = "0x107E9790", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600163E")]
		[Address(RVA = "0x7E92D0", Offset = "0x7E86D0", VA = "0x107E92D0")]
		private void SetMessageField()
		{
		}

		/// <summary>Returns the fully qualified name of this exception and possibly the error message, the name of the inner exception, and the stack trace.</summary>
		/// <returns>The fully qualified name of this exception and possibly the error message, the name of the inner exception, and the stack trace.</returns>
		// Token: 0x0600163F RID: 5695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600163F")]
		[Address(RVA = "0x7E9340", Offset = "0x7E8740", VA = "0x107E9340", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileNotFoundException" /> class with the specified serialization and context information.</summary>
		/// <param name="info">An object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">An object that contains contextual information about the source or destination.</param>
		// Token: 0x06001640 RID: 5696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001640")]
		[Address(RVA = "0x7E9680", Offset = "0x7E8A80", VA = "0x107E9680")]
		protected FileNotFoundException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the log file that describes why loading of an assembly failed.</summary>
		/// <returns>The errors reported by the assembly cache.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001641 RID: 5697 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000296")]
		public string FusionLog
		{
			[Token(Token = "0x6001641")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The object that contains contextual information about the source or destination.</param>
		// Token: 0x06001642 RID: 5698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001642")]
		[Address(RVA = "0x7E9160", Offset = "0x7E8560", VA = "0x107E9160", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000BA3 RID: 2979
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BA3")]
		private string _fileName;

		// Token: 0x04000BA4 RID: 2980
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000BA4")]
		private string _fusionLog;
	}
}
