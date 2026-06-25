using System;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a field using an internal metadata token.</summary>
	// Token: 0x02000189 RID: 393
	[Token(Token = "0x2000189")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct RuntimeFieldHandle : ISerializable
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F08")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal RuntimeFieldHandle(IntPtr v)
		{
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F09")]
		[Address(RVA = "0x34E6F0", Offset = "0x34DAF0", VA = "0x1034E6F0")]
		private RuntimeFieldHandle(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets a handle to the field represented by the current instance.</summary>
		/// <returns>An <see cref="T:System.IntPtr" /> that contains the handle to the field represented by the current instance.</returns>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x0000C438 File Offset: 0x0000A638
		[Token(Token = "0x17000168")]
		public IntPtr Value
		{
			[Token(Token = "0x6000F0A")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data necessary to deserialize the field represented by the current instance.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with serialization information.</param>
		/// <param name="context">(Reserved) The place to store and retrieve serialized data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="P:System.RuntimeFieldHandle.Value" /> property of the current instance is not a valid handle.</exception>
		// Token: 0x06000F0B RID: 3851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F0B")]
		[Address(RVA = "0x34E510", Offset = "0x34D910", VA = "0x1034E510", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Indicates whether the current instance is equal to the specified object.</summary>
		/// <param name="obj">The object to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.RuntimeFieldHandle" /> and equal to the value of the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000F0C RID: 3852 RVA: 0x0000C450 File Offset: 0x0000A650
		[Token(Token = "0x6000F0C")]
		[Address(RVA = "0x34E420", Offset = "0x34D820", VA = "0x1034E420", Slot = "0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
		// Token: 0x06000F0D RID: 3853 RVA: 0x0000C468 File Offset: 0x0000A668
		[Token(Token = "0x6000F0D")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F0E")]
		[Address(RVA = "0x34E6D0", Offset = "0x34DAD0", VA = "0x1034E6D0")]
		private static void SetValueInternal(FieldInfo fi, object obj, object value)
		{
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F0F")]
		[Address(RVA = "0x34E6D0", Offset = "0x34DAD0", VA = "0x1034E6D0")]
		internal static void SetValue(RtFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized)
		{
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F10")]
		[Address(RVA = "0x34E6B0", Offset = "0x34DAB0", VA = "0x1034E6B0")]
		internal unsafe static void SetValueDirect(RtFieldInfo field, RuntimeType fieldType, void* pTypedRef, object value, RuntimeType contextType)
		{
		}

		// Token: 0x04000655 RID: 1621
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000655")]
		private IntPtr value;
	}
}
