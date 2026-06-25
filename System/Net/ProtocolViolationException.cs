using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>The exception that is thrown when an error is made while using a network protocol.</summary>
	// Token: 0x02000179 RID: 377
	[Token(Token = "0x2000179")]
	[Serializable]
	public class ProtocolViolationException : InvalidOperationException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.ProtocolViolationException" /> class.</summary>
		// Token: 0x06000807 RID: 2055 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x742310", Offset = "0x741710", VA = "0x10742310")]
		public ProtocolViolationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.ProtocolViolationException" /> class with the specified message.</summary>
		/// <param name="message">The error message string.</param>
		// Token: 0x06000808 RID: 2056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000808")]
		[Address(RVA = "0x742300", Offset = "0x741700", VA = "0x10742300")]
		public ProtocolViolationException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.ProtocolViolationException" /> class from the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> instances.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that contains the information that is required to deserialize the <see cref="T:System.Net.ProtocolViolationException" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source of the serialized stream that is associated with the new <see cref="T:System.Net.ProtocolViolationException" />.</param>
		// Token: 0x06000809 RID: 2057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000809")]
		[Address(RVA = "0x3D82C0", Offset = "0x3D76C0", VA = "0x103D82C0")]
		protected ProtocolViolationException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Serializes this instance into the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</summary>
		/// <param name="serializationInfo">The object into which this <see cref="T:System.Net.ProtocolViolationException" /> will be serialized.</param>
		/// <param name="streamingContext">The destination of the serialization.</param>
		// Token: 0x0600080A RID: 2058 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600080A")]
		[Address(RVA = "0x554A00", Offset = "0x553E00", VA = "0x10554A00", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data required to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x0600080B RID: 2059 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600080B")]
		[Address(RVA = "0x554A00", Offset = "0x553E00", VA = "0x10554A00", Slot = "10")]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}
	}
}
