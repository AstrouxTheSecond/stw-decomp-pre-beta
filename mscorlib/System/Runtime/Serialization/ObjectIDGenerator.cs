using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Generates IDs for objects.</summary>
	// Token: 0x020003F8 RID: 1016
	[Token(Token = "0x20003F8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class ObjectIDGenerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" /> class.</summary>
		// Token: 0x060020EF RID: 8431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020EF")]
		[Address(RVA = "0x34B590", Offset = "0x34A990", VA = "0x1034B590")]
		public ObjectIDGenerator()
		{
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000141A8 File Offset: 0x000123A8
		[Token(Token = "0x60020F0")]
		[Address(RVA = "0x34AFA0", Offset = "0x34A3A0", VA = "0x1034AFA0")]
		private int FindElement(object obj, out bool found)
		{
			return 0;
		}

		/// <summary>Returns the ID for the specified object, generating a new ID if the specified object has not already been identified by the <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" />.</summary>
		/// <param name="obj">The object you want an ID for.</param>
		/// <param name="firstTime">
		///   <see langword="true" /> if <paramref name="obj" /> was not previously known to the <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" />; otherwise, <see langword="false" />.</param>
		/// <returns>The object's ID is used for serialization. <paramref name="firstTime" /> is set to <see langword="true" /> if this is the first time the object has been identified; otherwise, it is set to <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" /> has been asked to keep track of too many objects.</exception>
		// Token: 0x060020F1 RID: 8433 RVA: 0x000141C0 File Offset: 0x000123C0
		[Token(Token = "0x60020F1")]
		[Address(RVA = "0x34B060", Offset = "0x34A460", VA = "0x1034B060", Slot = "4")]
		public virtual long GetId(object obj, out bool firstTime)
		{
			return 0L;
		}

		/// <summary>Determines whether an object has already been assigned an ID.</summary>
		/// <param name="obj">The object you are asking for.</param>
		/// <param name="firstTime">
		///   <see langword="true" /> if <paramref name="obj" /> was not previously known to the <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" />; otherwise, <see langword="false" />.</param>
		/// <returns>The object ID of <paramref name="obj" /> if previously known to the <see cref="T:System.Runtime.Serialization.ObjectIDGenerator" />; otherwise, zero.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060020F2 RID: 8434 RVA: 0x000141D8 File Offset: 0x000123D8
		[Token(Token = "0x60020F2")]
		[Address(RVA = "0x34B200", Offset = "0x34A600", VA = "0x1034B200", Slot = "5")]
		public virtual long HasId(object obj, out bool firstTime)
		{
			return 0L;
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020F3")]
		[Address(RVA = "0x34B2D0", Offset = "0x34A6D0", VA = "0x1034B2D0")]
		private void Rehash()
		{
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60020F4")]
		[Address(RVA = "0x34B540", Offset = "0x34A940", VA = "0x1034B540")]
		static ObjectIDGenerator()
		{
		}

		// Token: 0x0400128C RID: 4748
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400128C")]
		internal int m_currentCount;

		// Token: 0x0400128D RID: 4749
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400128D")]
		internal int m_currentSize;

		// Token: 0x0400128E RID: 4750
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400128E")]
		internal long[] m_ids;

		// Token: 0x0400128F RID: 4751
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400128F")]
		internal object[] m_objs;

		// Token: 0x04001290 RID: 4752
		[Token(Token = "0x4001290")]
		private static readonly int[] sizes;
	}
}
