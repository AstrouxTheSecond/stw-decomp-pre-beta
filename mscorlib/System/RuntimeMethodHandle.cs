using System;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>
	///   <see cref="T:System.RuntimeMethodHandle" /> is a handle to the internal metadata representation of a method.</summary>
	// Token: 0x0200018A RID: 394
	[Token(Token = "0x200018A")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct RuntimeMethodHandle : ISerializable
	{
		// Token: 0x06000F11 RID: 3857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F11")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal RuntimeMethodHandle(IntPtr v)
		{
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F12")]
		[Address(RVA = "0x34EBE0", Offset = "0x34DFE0", VA = "0x1034EBE0")]
		private RuntimeMethodHandle(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the value of this instance.</summary>
		/// <returns>A <see cref="T:System.RuntimeMethodHandle" /> that is the internal metadata representation of a method.</returns>
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0000C480 File Offset: 0x0000A680
		[Token(Token = "0x17000169")]
		public IntPtr Value
		{
			[Token(Token = "0x6000F13")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data necessary to deserialize the field represented by this instance.</summary>
		/// <param name="info">The object to populate with serialization information.</param>
		/// <param name="context">(Reserved) The place to store and retrieve serialized data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		///   <see cref="P:System.RuntimeMethodHandle.Value" /> is invalid.</exception>
		// Token: 0x06000F14 RID: 3860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F14")]
		[Address(RVA = "0x34EA00", Offset = "0x34DE00", VA = "0x1034EA00", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">A <see cref="T:System.Object" /> to compare to this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.RuntimeMethodHandle" /> and equal to the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000F15 RID: 3861 RVA: 0x0000C498 File Offset: 0x0000A698
		[Token(Token = "0x6000F15")]
		[Address(RVA = "0x34E920", Offset = "0x34DD20", VA = "0x1034E920", Slot = "0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000F16 RID: 3862 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		[Token(Token = "0x6000F16")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F17")]
		[Address(RVA = "0x34E830", Offset = "0x34DC30", VA = "0x1034E830")]
		internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format)
		{
			return null;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x34EBA0", Offset = "0x34DFA0", VA = "0x1034EBA0")]
		internal bool IsNullHandle()
		{
			return default(bool);
		}

		// Token: 0x04000656 RID: 1622
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000656")]
		private IntPtr value;
	}
}
