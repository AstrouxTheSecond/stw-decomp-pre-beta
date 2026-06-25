using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Encapsulates access to a public or private key pair used to sign strong name assemblies.</summary>
	// Token: 0x0200025A RID: 602
	[Token(Token = "0x200025A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class StrongNameKeyPair : ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.StrongNameKeyPair" /> class, building the key pair from serialized data.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.</param>
		// Token: 0x0600150D RID: 5389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600150D")]
		[Address(RVA = "0x6A02A0", Offset = "0x69F6A0", VA = "0x106A02A0")]
		protected StrongNameKeyPair(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with all the data required to reinstantiate the current <see cref="T:System.Reflection.StrongNameKeyPair" /> object.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">The destination context of the serialization.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x0600150E RID: 5390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600150E")]
		[Address(RVA = "0x6A01D0", Offset = "0x69F5D0", VA = "0x106A01D0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Runs when the entire object graph has been deserialized.</summary>
		/// <param name="sender">The object that initiated the callback.</param>
		// Token: 0x0600150F RID: 5391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600150F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x04000B50 RID: 2896
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B50")]
		private byte[] _publicKey;

		// Token: 0x04000B51 RID: 2897
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B51")]
		private string _keyPairContainer;

		// Token: 0x04000B52 RID: 2898
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B52")]
		private bool _keyPairExported;

		// Token: 0x04000B53 RID: 2899
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B53")]
		private byte[] _keyPairArray;
	}
}
