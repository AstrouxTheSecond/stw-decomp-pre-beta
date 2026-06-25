using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Wraps an exception that does not derive from the <see cref="T:System.Exception" /> class. This class cannot be inherited.</summary>
	// Token: 0x020004F3 RID: 1267
	[Token(Token = "0x20004F3")]
	[Serializable]
	public sealed class RuntimeWrappedException : Exception
	{
		// Token: 0x06002683 RID: 9859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002683")]
		[Address(RVA = "0x69F970", Offset = "0x69ED70", VA = "0x1069F970")]
		private RuntimeWrappedException(object thrownObject)
		{
		}

		/// <summary>Gets the object that was wrapped by the <see cref="T:System.Runtime.CompilerServices.RuntimeWrappedException" /> object.</summary>
		/// <returns>The object that was wrapped by the <see cref="T:System.Runtime.CompilerServices.RuntimeWrappedException" /> object.</returns>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005A3")]
		public object WrappedException
		{
			[Token(Token = "0x6002684")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002685 RID: 9861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002685")]
		[Address(RVA = "0x69F8B0", Offset = "0x69ECB0", VA = "0x1069F8B0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002686")]
		[Address(RVA = "0x69FA20", Offset = "0x69EE20", VA = "0x1069FA20")]
		internal RuntimeWrappedException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002687")]
		[Address(RVA = "0x69F9F0", Offset = "0x69EDF0", VA = "0x1069F9F0")]
		internal RuntimeWrappedException()
		{
		}

		// Token: 0x04001674 RID: 5748
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001674")]
		private object m_wrappedException;
	}
}
