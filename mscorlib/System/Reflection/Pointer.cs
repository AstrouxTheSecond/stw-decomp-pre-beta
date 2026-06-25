using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides a wrapper class for pointers.</summary>
	// Token: 0x02000226 RID: 550
	[Token(Token = "0x2000226")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x97E0", Offset = "0x8BE0")]
	[Serializable]
	public sealed class Pointer : ISerializable
	{
		// Token: 0x06001324 RID: 4900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001324")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private Pointer()
		{
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001325")]
		[Address(RVA = "0xB0A970", Offset = "0xB09D70", VA = "0x10B0A970")]
		private Pointer(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Boxes the supplied unmanaged memory pointer and the type associated with that pointer into a managed <see cref="T:System.Reflection.Pointer" /> wrapper object. The value and the type are saved so they can be accessed from the native code during an invocation.</summary>
		/// <param name="ptr">The supplied unmanaged memory pointer.</param>
		/// <param name="type">The type associated with the <paramref name="ptr" /> parameter.</param>
		/// <returns>A pointer object.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> is not a pointer.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06001326 RID: 4902 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001326")]
		[Address(RVA = "0xB0A790", Offset = "0xB09B90", VA = "0x10B0A790")]
		public unsafe static object Box(void* ptr, Type type)
		{
			return null;
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name, fusion log, and additional exception information.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		// Token: 0x06001327 RID: 4903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001327")]
		[Address(RVA = "0xB0A8F0", Offset = "0xB09CF0", VA = "0x10B0A8F0", Slot = "4")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000AAC RID: 2732
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AAC")]
		private unsafe void* _ptr;

		// Token: 0x04000AAD RID: 2733
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AAD")]
		private RuntimeType _ptrType;
	}
}
