using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>The exception that is thrown when an error is made adding a <see cref="T:System.Net.Cookie" /> to a <see cref="T:System.Net.CookieContainer" />.</summary>
	// Token: 0x020001A7 RID: 423
	[Token(Token = "0x20001A7")]
	[Serializable]
	public class CookieException : FormatException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.CookieException" /> class.</summary>
		// Token: 0x0600091B RID: 2331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091B")]
		[Address(RVA = "0x602C10", Offset = "0x602010", VA = "0x10602C10")]
		public CookieException()
		{
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091C")]
		[Address(RVA = "0x602C30", Offset = "0x602030", VA = "0x10602C30")]
		internal CookieException(string message)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091D")]
		[Address(RVA = "0x602C20", Offset = "0x602020", VA = "0x10602C20")]
		internal CookieException(string message, Exception inner)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.CookieException" /> class with specific values of <paramref name="serializationInfo" /> and <paramref name="streamingContext" />.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used.</param>
		/// <param name="streamingContext">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> to be used.</param>
		// Token: 0x0600091E RID: 2334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091E")]
		[Address(RVA = "0x3D82C0", Offset = "0x3D76C0", VA = "0x103D82C0")]
		protected CookieException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance with the data needed to serialize the <see cref="T:System.Net.CookieException" />.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used.</param>
		/// <param name="streamingContext">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> to be used.</param>
		// Token: 0x0600091F RID: 2335 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600091F")]
		[Address(RVA = "0x554A00", Offset = "0x553E00", VA = "0x10554A00", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance with the data needed to serialize the <see cref="T:System.Net.CookieException" />.</summary>
		/// <param name="serializationInfo">The object that holds the serialized object data. The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">The contextual information about the source or destination. A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000920 RID: 2336 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000920")]
		[Address(RVA = "0x554A00", Offset = "0x553E00", VA = "0x10554A00", Slot = "10")]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}
	}
}
