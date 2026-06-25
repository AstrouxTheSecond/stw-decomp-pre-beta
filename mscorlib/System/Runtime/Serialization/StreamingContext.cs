using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Describes the source and destination of a given serialized stream, and provides an additional caller-defined context.</summary>
	// Token: 0x02000412 RID: 1042
	[Token(Token = "0x2000412")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct StreamingContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.StreamingContext" /> class with a given context state.</summary>
		/// <param name="state">A bitwise combination of the <see cref="T:System.Runtime.Serialization.StreamingContextStates" /> values that specify the source or destination context for this <see cref="T:System.Runtime.Serialization.StreamingContext" />.</param>
		// Token: 0x060021BC RID: 8636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021BC")]
		[Address(RVA = "0x35D0E0", Offset = "0x35C4E0", VA = "0x1035D0E0")]
		public StreamingContext(StreamingContextStates state)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.StreamingContext" /> class with a given context state, and some additional information.</summary>
		/// <param name="state">A bitwise combination of the <see cref="T:System.Runtime.Serialization.StreamingContextStates" /> values that specify the source or destination context for this <see cref="T:System.Runtime.Serialization.StreamingContext" />.</param>
		/// <param name="additional">Any additional information to be associated with the <see cref="T:System.Runtime.Serialization.StreamingContext" />. This information is available to any object that implements <see cref="T:System.Runtime.Serialization.ISerializable" /> or any serialization surrogate. Most users do not need to set this parameter.</param>
		// Token: 0x060021BD RID: 8637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021BD")]
		[Address(RVA = "0x35D100", Offset = "0x35C500", VA = "0x1035D100")]
		public StreamingContext(StreamingContextStates state, object additional)
		{
		}

		/// <summary>Gets context specified as part of the additional context.</summary>
		/// <returns>The context specified as part of the additional context.</returns>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004A4")]
		public object Context
		{
			[Token(Token = "0x60021BE")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether two <see cref="T:System.Runtime.Serialization.StreamingContext" /> instances contain the same values.</summary>
		/// <param name="obj">An object to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object is an instance of <see cref="T:System.Runtime.Serialization.StreamingContext" /> and equals the value of the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060021BF RID: 8639 RVA: 0x00014610 File Offset: 0x00012810
		[Token(Token = "0x60021BF")]
		[Address(RVA = "0x35D050", Offset = "0x35C450", VA = "0x1035D050", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a hash code of this object.</summary>
		/// <returns>The <see cref="T:System.Runtime.Serialization.StreamingContextStates" /> value that contains the source or destination of the serialization for this <see cref="T:System.Runtime.Serialization.StreamingContext" />.</returns>
		// Token: 0x060021C0 RID: 8640 RVA: 0x00014628 File Offset: 0x00012828
		[Token(Token = "0x60021C0")]
		[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the source or destination of the transmitted data.</summary>
		/// <returns>During serialization, the destination of the transmitted data. During deserialization, the source of the data.</returns>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x00014640 File Offset: 0x00012840
		[Token(Token = "0x170004A5")]
		public StreamingContextStates State
		{
			[Token(Token = "0x60021C1")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return (StreamingContextStates)0;
			}
		}

		// Token: 0x040012E3 RID: 4835
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012E3")]
		internal object m_additionalContext;

		// Token: 0x040012E4 RID: 4836
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40012E4")]
		internal StreamingContextStates m_state;
	}
}
