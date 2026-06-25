using System;
using System.IO;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a file system implementation of the <see cref="T:System.Net.WebResponse" /> class.</summary>
	// Token: 0x020001AB RID: 427
	[Token(Token = "0x20001AB")]
	[Serializable]
	public class FileWebResponse : WebResponse, ISerializable, ICloseEx
	{
		// Token: 0x06000945 RID: 2373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000945")]
		[Address(RVA = "0x608530", Offset = "0x607930", VA = "0x10608530")]
		internal FileWebResponse(FileWebRequest request, Uri uri, FileAccess access, bool asyncHint)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.FileWebResponse" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance that contains the information required to serialize the new <see cref="T:System.Net.FileWebResponse" /> instance.</param>
		/// <param name="streamingContext">An instance of the <see cref="T:System.Runtime.Serialization.StreamingContext" /> class that contains the source of the serialized stream associated with the new <see cref="T:System.Net.FileWebResponse" /> instance.</param>
		// Token: 0x06000946 RID: 2374 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000946")]
		[Address(RVA = "0x6083E0", Offset = "0x6077E0", VA = "0x106083E0")]
		[Obsolete]
		protected FileWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance with the data needed to serialize the <see cref="T:System.Net.FileWebResponse" />.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> , which will hold the serialized data for the <see cref="T:System.Net.FileWebResponse" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> containing the destination of the serialized stream associated with the new <see cref="T:System.Net.FileWebResponse" />.</param>
		// Token: 0x06000947 RID: 2375 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000947")]
		[Address(RVA = "0x558310", Offset = "0x557710", VA = "0x10558310", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000948 RID: 2376 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000948")]
		[Address(RVA = "0x608120", Offset = "0x607520", VA = "0x10608120", Slot = "8")]
		protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets a collection of header name/value pairs associated with the response.</summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the header name/value pairs associated with the response.</returns>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A7")]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x6000949")]
			[Address(RVA = "0x608780", Offset = "0x607B80", VA = "0x10608780", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the URI of the file system resource that provided the response.</summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the file system resource that provided the response.</returns>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A8")]
		public override Uri ResponseUri
		{
			[Token(Token = "0x600094A")]
			[Address(RVA = "0x6087A0", Offset = "0x607BA0", VA = "0x106087A0", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600094B")]
		[Address(RVA = "0x608070", Offset = "0x607470", VA = "0x10608070")]
		private void CheckDisposed()
		{
		}

		/// <summary>Closes the response stream.</summary>
		// Token: 0x0600094C RID: 2380 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600094C")]
		[Address(RVA = "0x6080E0", Offset = "0x6074E0", VA = "0x106080E0", Slot = "9")]
		public override void Close()
		{
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600094D")]
		[Address(RVA = "0x6082B0", Offset = "0x6076B0", VA = "0x106082B0", Slot = "14")]
		void ICloseEx.CloseEx(CloseExState closeState)
		{
		}

		/// <summary>Returns the data stream from the file system resource.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> for reading data from the file system resource.</returns>
		// Token: 0x0600094E RID: 2382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094E")]
		[Address(RVA = "0x608220", Offset = "0x607620", VA = "0x10608220", Slot = "11")]
		public override Stream GetResponseStream()
		{
			return null;
		}

		// Token: 0x04000677 RID: 1655
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000677")]
		private bool m_closed;

		// Token: 0x04000678 RID: 1656
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000678")]
		private long m_contentLength;

		// Token: 0x04000679 RID: 1657
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000679")]
		private FileAccess m_fileAccess;

		// Token: 0x0400067A RID: 1658
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400067A")]
		private WebHeaderCollection m_headers;

		// Token: 0x0400067B RID: 1659
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400067B")]
		private Stream m_stream;

		// Token: 0x0400067C RID: 1660
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400067C")]
		private Uri m_uri;
	}
}
