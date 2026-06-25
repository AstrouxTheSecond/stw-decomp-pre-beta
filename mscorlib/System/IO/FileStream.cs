using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;
using Microsoft.Win32.SafeHandles;

namespace System.IO
{
	/// <summary>Provides a <see cref="T:System.IO.Stream" /> for a file, supporting both synchronous and asynchronous read and write operations.</summary>
	// Token: 0x020002A3 RID: 675
	[Token(Token = "0x20002A3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class FileStream : Stream
	{
		// Token: 0x060017C5 RID: 6085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C5")]
		[Address(RVA = "0x7EBF40", Offset = "0x7EB340", VA = "0x107EBF40")]
		internal FileStream(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileStream" /> class with the specified path, creation mode, and read/write permission.</summary>
		/// <param name="path">A relative or absolute path for the file that the current <see langword="FileStream" /> object will encapsulate.</param>
		/// <param name="mode">A constant that determines how to open or create the file.</param>
		/// <param name="access">A constant that determines how the file can be accessed by the <see langword="FileStream" /> object. This also determines the values returned by the <see cref="P:System.IO.FileStream.CanRead" /> and <see cref="P:System.IO.FileStream.CanWrite" /> properties of the <see langword="FileStream" /> object. <see cref="P:System.IO.FileStream.CanSeek" /> is <see langword="true" /> if <paramref name="path" /> specifies a disk file.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// -or-  
		/// <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in an NTFS environment.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in a non-NTFS environment.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.  
		///  -or-  
		///  The stream has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <paramref name="access" /> is <see langword="Write" /> or <see langword="ReadWrite" /> and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="mode" /> contains an invalid value.</exception>
		// Token: 0x060017C6 RID: 6086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C6")]
		[Address(RVA = "0x7EBE60", Offset = "0x7EB260", VA = "0x107EBE60")]
		public FileStream(string path, FileMode mode, FileAccess access)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileStream" /> class with the specified path, creation mode, read/write permission, and sharing permission.</summary>
		/// <param name="path">A relative or absolute path for the file that the current <see langword="FileStream" /> object will encapsulate.</param>
		/// <param name="mode">A constant that determines how to open or create the file.</param>
		/// <param name="access">A constant that determines how the file can be accessed by the <see langword="FileStream" /> object. This also determines the values returned by the <see cref="P:System.IO.FileStream.CanRead" /> and <see cref="P:System.IO.FileStream.CanWrite" /> properties of the <see langword="FileStream" /> object. <see cref="P:System.IO.FileStream.CanSeek" /> is <see langword="true" /> if <paramref name="path" /> specifies a disk file.</param>
		/// <param name="share">A constant that determines how the file will be shared by processes.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// -or-  
		/// <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in an NTFS environment.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in a non-NTFS environment.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.  
		///  -or-  
		///  The system is running Windows 98 or Windows 98 Second Edition and <paramref name="share" /> is set to <see langword="FileShare.Delete" />.  
		///  -or-  
		///  The stream has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <paramref name="access" /> is <see langword="Write" /> or <see langword="ReadWrite" /> and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="mode" /> contains an invalid value.</exception>
		// Token: 0x060017C7 RID: 6087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C7")]
		[Address(RVA = "0x7EBF10", Offset = "0x7EB310", VA = "0x107EBF10")]
		public FileStream(string path, FileMode mode, FileAccess access, FileShare share)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileStream" /> class with the specified path, creation mode, read/write and sharing permission, and buffer size.</summary>
		/// <param name="path">A relative or absolute path for the file that the current <see langword="FileStream" /> object will encapsulate.</param>
		/// <param name="mode">A constant that determines how to open or create the file.</param>
		/// <param name="access">A constant that determines how the file can be accessed by the <see langword="FileStream" /> object. This also determines the values returned by the <see cref="P:System.IO.FileStream.CanRead" /> and <see cref="P:System.IO.FileStream.CanWrite" /> properties of the <see langword="FileStream" /> object. <see cref="P:System.IO.FileStream.CanSeek" /> is <see langword="true" /> if <paramref name="path" /> specifies a disk file.</param>
		/// <param name="share">A constant that determines how the file will be shared by processes.</param>
		/// <param name="bufferSize">A positive <see cref="T:System.Int32" /> value greater than 0 indicating the buffer size. The default buffer size is 4096.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// -or-  
		/// <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in an NTFS environment.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in a non-NTFS environment.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative or zero.  
		/// -or-  
		/// <paramref name="mode" />, <paramref name="access" />, or <paramref name="share" /> contain an invalid value.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.  
		///  -or-  
		///  The system is running Windows 98 or Windows 98 Second Edition and <paramref name="share" /> is set to <see langword="FileShare.Delete" />.  
		///  -or-  
		///  The stream has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <paramref name="access" /> is <see langword="Write" /> or <see langword="ReadWrite" /> and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x060017C8 RID: 6088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C8")]
		[Address(RVA = "0x7EBEA0", Offset = "0x7EB2A0", VA = "0x107EBEA0")]
		public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileStream" /> class with the specified path, creation mode, read/write and sharing permission, buffer size, and synchronous or asynchronous state.</summary>
		/// <param name="path">A relative or absolute path for the file that the current <see langword="FileStream" /> object will encapsulate.</param>
		/// <param name="mode">A constant that determines how to open or create the file.</param>
		/// <param name="access">A constant that determines how the file can be accessed by the <see langword="FileStream" /> object. This also determines the values returned by the <see cref="P:System.IO.FileStream.CanRead" /> and <see cref="P:System.IO.FileStream.CanWrite" /> properties of the <see langword="FileStream" /> object. <see cref="P:System.IO.FileStream.CanSeek" /> is <see langword="true" /> if <paramref name="path" /> specifies a disk file.</param>
		/// <param name="share">A constant that determines how the file will be shared by processes.</param>
		/// <param name="bufferSize">A positive <see cref="T:System.Int32" /> value greater than 0 indicating the buffer size. The default buffer size is 4096.</param>
		/// <param name="useAsync">Specifies whether to use asynchronous I/O or synchronous I/O. However, note that the underlying operating system might not support asynchronous I/O, so when specifying <see langword="true" />, the handle might be opened synchronously depending on the platform. When opened asynchronously, the <see cref="M:System.IO.FileStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> and <see cref="M:System.IO.FileStream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> methods perform better on large reads or writes, but they might be much slower for small reads or writes. If the application is designed to take advantage of asynchronous I/O, set the <paramref name="useAsync" /> parameter to <see langword="true" />. Using asynchronous I/O correctly can speed up applications by as much as a factor of 10, but using it without redesigning the application for asynchronous I/O can decrease performance by as much as a factor of 10.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// -or-  
		/// <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in an NTFS environment.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in a non-NTFS environment.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative or zero.  
		/// -or-  
		/// <paramref name="mode" />, <paramref name="access" />, or <paramref name="share" /> contain an invalid value.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.  
		///  -or-  
		///  The system is running Windows 98 or Windows 98 Second Edition and <paramref name="share" /> is set to <see langword="FileShare.Delete" />.  
		///  -or-  
		///  The stream has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <paramref name="access" /> is <see langword="Write" /> or <see langword="ReadWrite" /> and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x060017C9 RID: 6089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017C9")]
		[Address(RVA = "0x7EBED0", Offset = "0x7EB2D0", VA = "0x107EBED0")]
		public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool useAsync)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.FileStream" /> class with the specified path, creation mode, read/write and sharing permission, the access other FileStreams can have to the same file, the buffer size, and additional file options.</summary>
		/// <param name="path">A relative or absolute path for the file that the current <see langword="FileStream" /> object will encapsulate.</param>
		/// <param name="mode">A constant that determines how to open or create the file.</param>
		/// <param name="access">A constant that determines how the file can be accessed by the <see langword="FileStream" /> object. This also determines the values returned by the <see cref="P:System.IO.FileStream.CanRead" /> and <see cref="P:System.IO.FileStream.CanWrite" /> properties of the <see langword="FileStream" /> object. <see cref="P:System.IO.FileStream.CanSeek" /> is <see langword="true" /> if <paramref name="path" /> specifies a disk file.</param>
		/// <param name="share">A constant that determines how the file will be shared by processes.</param>
		/// <param name="bufferSize">A positive <see cref="T:System.Int32" /> value greater than 0 indicating the buffer size. The default buffer size is 4096.</param>
		/// <param name="options">A value that specifies additional file options.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// -or-  
		/// <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in an NTFS environment.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="path" /> refers to a non-file device, such as "con:", "com1:", "lpt1:", etc. in a non-NTFS environment.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is negative or zero.  
		/// -or-  
		/// <paramref name="mode" />, <paramref name="access" />, or <paramref name="share" /> contain an invalid value.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see langword="FileMode.Truncate" /> or <see langword="FileMode.Open" />, and the file specified by <paramref name="path" /> does not exist. The file must already exist in these modes.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as specifying <see langword="FileMode.CreateNew" /> when the file specified by <paramref name="path" /> already exists, occurred.  
		///  -or-  
		///  The stream has been closed.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <paramref name="path" />, such as when <paramref name="access" /> is <see langword="Write" /> or <see langword="ReadWrite" /> and the file or directory is set for read-only access.  
		///  -or-  
		///  <see cref="F:System.IO.FileOptions.Encrypted" /> is specified for <paramref name="options" />, but file encryption is not supported on the current platform.</exception>
		/// <exception cref="T:System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
		// Token: 0x060017CA RID: 6090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017CA")]
		[Address(RVA = "0x7EBE30", Offset = "0x7EB230", VA = "0x107EBE30")]
		public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options)
		{
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017CB")]
		[Address(RVA = "0x7EBE30", Offset = "0x7EB230", VA = "0x107EBE30")]
		internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options, string msgPath, bool bFromProxy, bool useLongPath = false, bool checkHost = false)
		{
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017CC")]
		[Address(RVA = "0x7EBDF0", Offset = "0x7EB1F0", VA = "0x107EBDF0")]
		internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool isAsync, bool anonymous)
		{
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017CD")]
		[Address(RVA = "0x7EC050", Offset = "0x7EB450", VA = "0x107EC050")]
		internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options)
		{
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017CE")]
		[Address(RVA = "0x7EAB50", Offset = "0x7E9F50", VA = "0x107EAB50")]
		private void Init(SafeFileHandle safeHandle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper)
		{
		}

		/// <summary>Gets a value that indicates whether the current stream supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports reading; <see langword="false" /> if the stream is closed or was opened with write-only access.</returns>
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		[Token(Token = "0x170002D1")]
		public override bool CanRead
		{
			[Token(Token = "0x60017CF")]
			[Address(RVA = "0x7EC6D0", Offset = "0x7EBAD0", VA = "0x107EC6D0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports writing; <see langword="false" /> if the stream is closed or was opened with read-only access.</returns>
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x0000FFC0 File Offset: 0x0000E1C0
		[Token(Token = "0x170002D2")]
		public override bool CanWrite
		{
			[Token(Token = "0x60017D0")]
			[Address(RVA = "0x7EC6F0", Offset = "0x7EBAF0", VA = "0x107EC6F0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current stream supports seeking.</summary>
		/// <returns>
		///   <see langword="true" /> if the stream supports seeking; <see langword="false" /> if the stream is closed or if the <see langword="FileStream" /> was constructed from an operating-system handle such as a pipe or output to the console.</returns>
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		[Token(Token = "0x170002D3")]
		public override bool CanSeek
		{
			[Token(Token = "0x60017D1")]
			[Address(RVA = "0x394060", Offset = "0x393460", VA = "0x10394060", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the absolute path of the file opened in the <see langword="FileStream" />.</summary>
		/// <returns>A string that is the absolute path of the file.</returns>
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002D4")]
		public string Name
		{
			[Token(Token = "0x60017D2")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the length in bytes of the stream.</summary>
		/// <returns>A long value representing the length of the stream in bytes.</returns>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="P:System.IO.FileStream.CanSeek" /> for this stream is <see langword="false" />.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error, such as the file being closed, occurred.</exception>
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
		[Token(Token = "0x170002D5")]
		public override long Length
		{
			[Token(Token = "0x60017D3")]
			[Address(RVA = "0x7EC710", Offset = "0x7EBB10", VA = "0x107EC710", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the current position of this stream.</summary>
		/// <returns>The current position of this stream.</returns>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.  
		/// -or-
		///  The position was set to a very large value beyond the end of the stream in Windows 98 or earlier.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Attempted to set the position to a negative value.</exception>
		/// <exception cref="T:System.IO.EndOfStreamException">Attempted seeking past the end of a stream that does not support this.</exception>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060017D4 RID: 6100 RVA: 0x00010008 File Offset: 0x0000E208
		// (set) Token: 0x060017D5 RID: 6101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D6")]
		public override long Position
		{
			[Token(Token = "0x60017D4")]
			[Address(RVA = "0x7EC870", Offset = "0x7EBC70", VA = "0x107EC870", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60017D5")]
			[Address(RVA = "0x7ECA10", Offset = "0x7EBE10", VA = "0x107ECA10", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Gets a <see cref="T:Microsoft.Win32.SafeHandles.SafeFileHandle" /> object that represents the operating system file handle for the file that the current <see cref="T:System.IO.FileStream" /> object encapsulates.</summary>
		/// <returns>An object that represents the operating system file handle for the file that the current <see cref="T:System.IO.FileStream" /> object encapsulates.</returns>
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060017D6 RID: 6102 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002D7")]
		public virtual SafeFileHandle SafeFileHandle
		{
			[Token(Token = "0x60017D6")]
			[Address(RVA = "0x7EC9E0", Offset = "0x7EBDE0", VA = "0x107EC9E0", Slot = "31")]
			get
			{
				return null;
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017D7")]
		[Address(RVA = "0x7EA360", Offset = "0x7E9760", VA = "0x107EA360")]
		private void ExposeHandle()
		{
		}

		/// <summary>Reads a byte from the file and advances the read position one byte.</summary>
		/// <returns>The byte, cast to an <see cref="T:System.Int32" />, or -1 if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.NotSupportedException">The current stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The current stream is closed.</exception>
		// Token: 0x060017D8 RID: 6104 RVA: 0x00010020 File Offset: 0x0000E220
		[Token(Token = "0x60017D8")]
		[Address(RVA = "0x7EADF0", Offset = "0x7EA1F0", VA = "0x107EADF0", Slot = "28")]
		public override int ReadByte()
		{
			return 0;
		}

		/// <summary>Writes a byte to the current position in the file stream.</summary>
		/// <param name="value">A byte to write to the stream.</param>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		// Token: 0x060017D9 RID: 6105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017D9")]
		[Address(RVA = "0x7EB840", Offset = "0x7EAC40", VA = "0x107EB840", Slot = "30")]
		public override void WriteByte(byte value)
		{
		}

		/// <summary>Reads a block of bytes from the stream and writes the data in a given buffer.</summary>
		/// <param name="array">When this method returns, contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the bytes read from the current source.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which the read bytes will be placed.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <returns>The total number of bytes read into the buffer. This might be less than the number of bytes requested if that number of bytes are not currently available, or zero if the end of the stream is reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> and <paramref name="count" /> describe an invalid range in <paramref name="array" />.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060017DA RID: 6106 RVA: 0x00010038 File Offset: 0x0000E238
		[Token(Token = "0x60017DA")]
		[Address(RVA = "0x7EB170", Offset = "0x7EA570", VA = "0x107EB170", Slot = "27")]
		public override int Read([In] [Out] byte[] array, int offset, int count)
		{
			return 0;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00010050 File Offset: 0x0000E250
		[Token(Token = "0x60017DB")]
		[Address(RVA = "0x7EB040", Offset = "0x7EA440", VA = "0x107EB040")]
		private int ReadInternal(byte[] dest, int offset, int count)
		{
			return 0;
		}

		/// <summary>Begins an asynchronous read operation. Consider using <see cref="M:System.IO.FileStream.ReadAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.</summary>
		/// <param name="array">The buffer to read data into.</param>
		/// <param name="offset">The byte offset in <paramref name="array" /> at which to begin reading.</param>
		/// <param name="numBytes">The maximum number of bytes to read.</param>
		/// <param name="userCallback">The method to be called when the asynchronous read operation is completed.</param>
		/// <param name="stateObject">A user-provided object that distinguishes this particular asynchronous read request from other requests.</param>
		/// <returns>An object that references the asynchronous read.</returns>
		/// <exception cref="T:System.ArgumentException">The array length minus <paramref name="offset" /> is less than <paramref name="numBytes" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="numBytes" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An asynchronous read was attempted past the end of the file.</exception>
		// Token: 0x060017DC RID: 6108 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017DC")]
		[Address(RVA = "0x7E9910", Offset = "0x7E8D10", VA = "0x107E9910", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
		{
			return null;
		}

		/// <summary>Waits for the pending asynchronous read operation to complete. (Consider using <see cref="M:System.IO.FileStream.ReadAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to wait for.</param>
		/// <returns>The number of bytes read from the stream, between 0 and the number of bytes you requested. Streams only return 0 at the end of the stream, otherwise, they should block until at least 1 byte is available.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">This <see cref="T:System.IAsyncResult" /> object was not created by calling <see cref="M:System.IO.FileStream.BeginRead(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> on this class.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.IO.FileStream.EndRead(System.IAsyncResult)" /> is called multiple times.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed or an internal error has occurred.</exception>
		// Token: 0x060017DD RID: 6109 RVA: 0x00010068 File Offset: 0x0000E268
		[Token(Token = "0x60017DD")]
		[Address(RVA = "0x7EA140", Offset = "0x7E9540", VA = "0x107EA140", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		/// <summary>Writes a block of bytes to the file stream.</summary>
		/// <param name="array">The buffer containing data to write to the stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="array" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> and <paramref name="count" /> describe an invalid range in <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.  
		/// -or-
		///  Another thread may have caused an unexpected change in the position of the operating system's file handle.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The current stream instance does not support writing.</exception>
		// Token: 0x060017DE RID: 6110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017DE")]
		[Address(RVA = "0x7EBBF0", Offset = "0x7EAFF0", VA = "0x107EBBF0", Slot = "29")]
		public override void Write(byte[] array, int offset, int count)
		{
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017DF")]
		[Address(RVA = "0x7EB990", Offset = "0x7EAD90", VA = "0x107EB990")]
		private void WriteInternal(byte[] src, int offset, int count)
		{
		}

		/// <summary>Begins an asynchronous write operation. Consider using <see cref="M:System.IO.FileStream.WriteAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.</summary>
		/// <param name="array">The buffer containing data to write to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="array" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="numBytes">The maximum number of bytes to write.</param>
		/// <param name="userCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="stateObject">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An object that references the asynchronous write.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> length minus <paramref name="offset" /> is less than <paramref name="numBytes" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="numBytes" /> is negative.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		// Token: 0x060017E0 RID: 6112 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017E0")]
		[Address(RVA = "0x7E9B40", Offset = "0x7E8F40", VA = "0x107E9B40", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
		{
			return null;
		}

		/// <summary>Ends an asynchronous write operation and blocks until the I/O operation is complete. (Consider using <see cref="M:System.IO.FileStream.WriteAsync(System.Byte[],System.Int32,System.Int32,System.Threading.CancellationToken)" /> instead.)</summary>
		/// <param name="asyncResult">The pending asynchronous I/O request.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">This <see cref="T:System.IAsyncResult" /> object was not created by calling <see cref="M:System.IO.Stream.BeginWrite(System.Byte[],System.Int32,System.Int32,System.AsyncCallback,System.Object)" /> on this class.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.IO.FileStream.EndWrite(System.IAsyncResult)" /> is called multiple times.</exception>
		/// <exception cref="T:System.IO.IOException">The stream is closed or an internal error has occurred.</exception>
		// Token: 0x060017E1 RID: 6113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017E1")]
		[Address(RVA = "0x7EA260", Offset = "0x7E9660", VA = "0x107EA260", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		/// <summary>Sets the current position of this stream to the given value.</summary>
		/// <param name="offset">The point relative to <paramref name="origin" /> from which to begin seeking.</param>
		/// <param name="origin">Specifies the beginning, the end, or the current position as a reference point for <paramref name="offset" />, using a value of type <see cref="T:System.IO.SeekOrigin" />.</param>
		/// <returns>The new position in the stream.</returns>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking, such as if the <see langword="FileStream" /> is constructed from a pipe or console output.</exception>
		/// <exception cref="T:System.ArgumentException">Seeking is attempted before the beginning of the stream.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x060017E2 RID: 6114 RVA: 0x00010080 File Offset: 0x0000E280
		[Token(Token = "0x60017E2")]
		[Address(RVA = "0x7EB3E0", Offset = "0x7EA7E0", VA = "0x107EB3E0", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		/// <summary>Sets the length of this stream to the given value.</summary>
		/// <param name="value">The new length of the stream.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error has occurred.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Attempted to set the <paramref name="value" /> parameter to less than 0.</exception>
		// Token: 0x060017E3 RID: 6115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017E3")]
		[Address(RVA = "0x7EB630", Offset = "0x7EAA30", VA = "0x107EB630", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		/// <summary>Clears buffers for this stream and causes any buffered data to be written to the file.</summary>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream is closed.</exception>
		// Token: 0x060017E4 RID: 6116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017E4")]
		[Address(RVA = "0x7EA770", Offset = "0x7E9B70", VA = "0x107EA770", Slot = "17")]
		public override void Flush()
		{
		}

		/// <summary>Ensures that resources are freed and other cleanup operations are performed when the garbage collector reclaims the <see langword="FileStream" />.</summary>
		// Token: 0x060017E5 RID: 6117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017E5")]
		[Address(RVA = "0x609A30", Offset = "0x608E30", VA = "0x10609A30", Slot = "1")]
		protected override void Finalize()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.IO.FileStream" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x060017E6 RID: 6118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017E6")]
		[Address(RVA = "0x7E9E10", Offset = "0x7E9210", VA = "0x107E9E10", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		/// <summary>Asynchronously clears all buffers for this stream, causes any buffered data to be written to the underlying device, and monitors cancellation requests.</summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous flush operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		// Token: 0x060017E7 RID: 6119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017E7")]
		[Address(RVA = "0x7EA390", Offset = "0x7E9790", VA = "0x107EA390", Slot = "18")]
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Asynchronously reads a sequence of bytes from the current stream, advances the position within the stream by the number of bytes read, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous read operation. The value of the <paramref name="TResult" /> parameter contains the total number of bytes read into the buffer. The result value can be less than the number of bytes requested if the number of bytes currently available is less than the requested number, or it can be 0 (zero) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous read operation.</exception>
		// Token: 0x060017E8 RID: 6120 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017E8")]
		[Address(RVA = "0x7EADE0", Offset = "0x7EA1E0", VA = "0x107EADE0", Slot = "21")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		/// <summary>Asynchronously writes a sequence of bytes to the current stream, advances the current position within this stream by the number of bytes written, and monitors cancellation requests.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> from which to begin copying bytes to the stream.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>A task that represents the asynchronous write operation.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The stream has been disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The stream is currently in use by a previous write operation.</exception>
		// Token: 0x060017E9 RID: 6121 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017E9")]
		[Address(RVA = "0x7EB830", Offset = "0x7EAC30", VA = "0x107EB830", Slot = "24")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x00010098 File Offset: 0x0000E298
		[Token(Token = "0x60017EA")]
		[Address(RVA = "0x7EB0E0", Offset = "0x7EA4E0", VA = "0x107EB0E0")]
		private int ReadSegment(byte[] dest, int dest_offset, int count)
		{
			return 0;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000100B0 File Offset: 0x0000E2B0
		[Token(Token = "0x60017EB")]
		[Address(RVA = "0x7EBBA0", Offset = "0x7EAFA0", VA = "0x107EBBA0")]
		private int WriteSegment(byte[] src, int src_offset, int count)
		{
			return 0;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017EC")]
		[Address(RVA = "0x7EA5C0", Offset = "0x7E99C0", VA = "0x107EA5C0")]
		private void FlushBuffer()
		{
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017ED")]
		[Address(RVA = "0x7EA5A0", Offset = "0x7E99A0", VA = "0x107EA5A0")]
		private void FlushBufferIfDirty()
		{
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017EE")]
		[Address(RVA = "0x7EB3B0", Offset = "0x7EA7B0", VA = "0x107EB3B0")]
		private void RefillBuffer()
		{
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x000100C8 File Offset: 0x0000E2C8
		[Token(Token = "0x60017EF")]
		[Address(RVA = "0x7EAF40", Offset = "0x7EA340", VA = "0x107EAF40")]
		private int ReadData(SafeHandle safeHandle, byte[] buf, int offset, int count)
		{
			return 0;
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60017F0")]
		[Address(RVA = "0x7EA900", Offset = "0x7E9D00", VA = "0x107EA900")]
		private void InitBuffer(int size, bool isZeroSize)
		{
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017F1")]
		[Address(RVA = "0x7EA7F0", Offset = "0x7E9BF0", VA = "0x107EA7F0")]
		private string GetSecureFileName(string filename)
		{
			return null;
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60017F2")]
		[Address(RVA = "0x7EA870", Offset = "0x7E9C70", VA = "0x107EA870")]
		private string GetSecureFileName(string filename, bool full)
		{
			return null;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60017F3")]
		[Address(RVA = "0x7EBDA0", Offset = "0x7EB1A0", VA = "0x107EBDA0")]
		static FileStream()
		{
		}

		// Token: 0x04000C59 RID: 3161
		[Token(Token = "0x4000C59")]
		private static byte[] buf_recycle;

		// Token: 0x04000C5A RID: 3162
		[Token(Token = "0x4000C5A")]
		private static readonly object buf_recycle_lock;

		// Token: 0x04000C5B RID: 3163
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C5B")]
		private byte[] buf;

		// Token: 0x04000C5C RID: 3164
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C5C")]
		private string name;

		// Token: 0x04000C5D RID: 3165
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C5D")]
		private SafeFileHandle safeHandle;

		// Token: 0x04000C5E RID: 3166
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C5E")]
		private bool isExposed;

		// Token: 0x04000C5F RID: 3167
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C5F")]
		private long append_startpos;

		// Token: 0x04000C60 RID: 3168
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C60")]
		private FileAccess access;

		// Token: 0x04000C61 RID: 3169
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C61")]
		private bool owner;

		// Token: 0x04000C62 RID: 3170
		[Cpp2IlInjected.FieldOffset(Offset = "0x35")]
		[Token(Token = "0x4000C62")]
		private bool async;

		// Token: 0x04000C63 RID: 3171
		[Cpp2IlInjected.FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000C63")]
		private bool canseek;

		// Token: 0x04000C64 RID: 3172
		[Cpp2IlInjected.FieldOffset(Offset = "0x37")]
		[Token(Token = "0x4000C64")]
		private bool anonymous;

		// Token: 0x04000C65 RID: 3173
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C65")]
		private bool buf_dirty;

		// Token: 0x04000C66 RID: 3174
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C66")]
		private int buf_size;

		// Token: 0x04000C67 RID: 3175
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C67")]
		private int buf_length;

		// Token: 0x04000C68 RID: 3176
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C68")]
		private int buf_offset;

		// Token: 0x04000C69 RID: 3177
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C69")]
		private long buf_start;

		// Token: 0x020002A4 RID: 676
		// (Invoke) Token: 0x060017F5 RID: 6133
		[Token(Token = "0x20002A4")]
		private delegate int ReadDelegate(byte[] buffer, int offset, int count);

		// Token: 0x020002A5 RID: 677
		// (Invoke) Token: 0x060017F9 RID: 6137
		[Token(Token = "0x20002A5")]
		private delegate void WriteDelegate(byte[] buffer, int offset, int count);
	}
}
