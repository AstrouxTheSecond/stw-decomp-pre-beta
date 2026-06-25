using System;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Provides a simple structure that stores Boolean values and small integers in 32 bits of memory.</summary>
	// Token: 0x02000221 RID: 545
	[Token(Token = "0x2000221")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public struct BitVector32
	{
		/// <summary>Gets or sets the state of the bit flag indicated by the specified mask.</summary>
		/// <param name="bit">A mask that indicates the bit to get or set.</param>
		/// <returns>
		///   <see langword="true" /> if the specified bit flag is on (1); otherwise, <see langword="false" />.</returns>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00006AC8 File Offset: 0x00004CC8
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000291")]
		public bool Item
		{
			[Token(Token = "0x6000CE2")]
			[Address(RVA = "0x79D010", Offset = "0x79C410", VA = "0x1079D010")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000CE3")]
			[Address(RVA = "0x79D040", Offset = "0x79C440", VA = "0x1079D040")]
			set
			{
			}
		}

		/// <summary>Creates the first mask in a series of masks that can be used to retrieve individual bits in a <see cref="T:System.Collections.Specialized.BitVector32" /> that is set up as bit flags.</summary>
		/// <returns>A mask that isolates the first bit flag in the <see cref="T:System.Collections.Specialized.BitVector32" />.</returns>
		// Token: 0x06000CE4 RID: 3300 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Token(Token = "0x6000CE4")]
		[Address(RVA = "0x79CD30", Offset = "0x79C130", VA = "0x1079CD30")]
		public static int CreateMask()
		{
			return 0;
		}

		/// <summary>Creates an additional mask following the specified mask in a series of masks that can be used to retrieve individual bits in a <see cref="T:System.Collections.Specialized.BitVector32" /> that is set up as bit flags.</summary>
		/// <param name="previous">The mask that indicates the previous bit flag.</param>
		/// <returns>A mask that isolates the bit flag following the one that <paramref name="previous" /> points to in <see cref="T:System.Collections.Specialized.BitVector32" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="previous" /> indicates the last bit flag in the <see cref="T:System.Collections.Specialized.BitVector32" />.</exception>
		// Token: 0x06000CE5 RID: 3301 RVA: 0x00006AF8 File Offset: 0x00004CF8
		[Token(Token = "0x6000CE5")]
		[Address(RVA = "0x79CD60", Offset = "0x79C160", VA = "0x1079CD60")]
		public static int CreateMask(int previous)
		{
			return 0;
		}

		/// <summary>Determines whether the specified object is equal to the <see cref="T:System.Collections.Specialized.BitVector32" />.</summary>
		/// <param name="o">The object to compare with the current <see cref="T:System.Collections.Specialized.BitVector32" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object is equal to the <see cref="T:System.Collections.Specialized.BitVector32" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CE6 RID: 3302 RVA: 0x00006B10 File Offset: 0x00004D10
		[Token(Token = "0x6000CE6")]
		[Address(RVA = "0x79CDE0", Offset = "0x79C1E0", VA = "0x1079CDE0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for the <see cref="T:System.Collections.Specialized.BitVector32" />.</summary>
		/// <returns>A hash code for the <see cref="T:System.Collections.Specialized.BitVector32" />.</returns>
		// Token: 0x06000CE7 RID: 3303 RVA: 0x00006B28 File Offset: 0x00004D28
		[Token(Token = "0x6000CE7")]
		[Address(RVA = "0x79CE50", Offset = "0x79C250", VA = "0x1079CE50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns a string that represents the specified <see cref="T:System.Collections.Specialized.BitVector32" />.</summary>
		/// <param name="value">The <see cref="T:System.Collections.Specialized.BitVector32" /> to represent.</param>
		/// <returns>A string that represents the specified <see cref="T:System.Collections.Specialized.BitVector32" />.</returns>
		// Token: 0x06000CE8 RID: 3304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CE8")]
		[Address(RVA = "0x79CEB0", Offset = "0x79C2B0", VA = "0x1079CEB0")]
		public static string ToString(BitVector32 value)
		{
			return null;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Collections.Specialized.BitVector32" />.</summary>
		/// <returns>A string that represents the current <see cref="T:System.Collections.Specialized.BitVector32" />.</returns>
		// Token: 0x06000CE9 RID: 3305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CE9")]
		[Address(RVA = "0x79CF60", Offset = "0x79C360", VA = "0x1079CF60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000988 RID: 2440
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000988")]
		private uint data;
	}
}
