using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.IO
{
	/// <summary>Provides the base class for both <see cref="T:System.IO.FileInfo" /> and <see cref="T:System.IO.DirectoryInfo" /> objects.</summary>
	// Token: 0x02000281 RID: 641
	[Token(Token = "0x2000281")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileSystemInfo" /> class.</summary>
		// Token: 0x06001666 RID: 5734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001666")]
		[Address(RVA = "0x7ECD80", Offset = "0x7EC180", VA = "0x107ECD80")]
		protected FileSystemInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileSystemInfo" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> is null.</exception>
		// Token: 0x06001667 RID: 5735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001667")]
		[Address(RVA = "0x7ECDD0", Offset = "0x7EC1D0", VA = "0x107ECDD0")]
		protected FileSystemInfo(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the full path of the directory or file.</summary>
		/// <returns>A string containing the full path.</returns>
		/// <exception cref="T:System.IO.PathTooLongException">The fully qualified path and file name exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001668 RID: 5736 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700029B")]
		public virtual string FullName
		{
			[Token(Token = "0x6001668")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>For files, gets the name of the file. For directories, gets the name of the last directory in the hierarchy if a hierarchy exists. Otherwise, the <see langword="Name" /> property gets the name of the directory.</summary>
		/// <returns>A string that is the name of the parent directory, the name of the last directory in the hierarchy, or the name of a file, including the file name extension.</returns>
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001669 RID: 5737
		[Token(Token = "0x1700029C")]
		public abstract string Name { [Token(Token = "0x6001669")] [Address(Slot = "8")] get; }

		/// <summary>Gets a value indicating whether the file or directory exists.</summary>
		/// <returns>
		///   <see langword="true" /> if the file or directory exists; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600166A RID: 5738
		[Token(Token = "0x1700029D")]
		public abstract bool Exists { [Token(Token = "0x600166A")] [Address(Slot = "9")] get; }

		/// <summary>Refreshes the state of the object.</summary>
		/// <exception cref="T:System.IO.IOException">A device such as a disk drive is not ready.</exception>
		// Token: 0x0600166B RID: 5739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600166B")]
		[Address(RVA = "0x7ECC90", Offset = "0x7EC090", VA = "0x107ECC90")]
		public void Refresh()
		{
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x0600166C RID: 5740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600166C")]
		[Address(RVA = "0x7ECBE0", Offset = "0x7EBFE0", VA = "0x107ECBE0", Slot = "10")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000BB9 RID: 3001
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BB9")]
		internal MonoIOStat _data;

		// Token: 0x04000BBA RID: 3002
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BBA")]
		internal int _dataInitialised;

		/// <summary>Represents the fully qualified path of the directory or file.</summary>
		/// <exception cref="T:System.IO.PathTooLongException">The fully qualified path exceeds the system-defined maximum length.</exception>
		// Token: 0x04000BBB RID: 3003
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000BBB")]
		protected string FullPath;

		/// <summary>The path originally specified by the user, whether relative or absolute.</summary>
		// Token: 0x04000BBC RID: 3004
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BBC")]
		protected string OriginalPath;

		// Token: 0x04000BBD RID: 3005
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000BBD")]
		private string _displayPath;
	}
}
