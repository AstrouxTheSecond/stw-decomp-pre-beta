using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a pseudo-random number generator, which is a device that produces a sequence of numbers that meet certain statistical requirements for randomness.</summary>
	// Token: 0x02000124 RID: 292
	[Token(Token = "0x2000124")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class Random
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Random" /> class, using a time-dependent default seed value.</summary>
		// Token: 0x06000A18 RID: 2584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A18")]
		[Address(RVA = "0xB0B290", Offset = "0xB0A690", VA = "0x10B0B290")]
		public Random()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Random" /> class, using the specified seed value.</summary>
		/// <param name="Seed">A number used to calculate a starting value for the pseudo-random number sequence. If a negative number is specified, the absolute value of the number is used.</param>
		// Token: 0x06000A19 RID: 2585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0xB0B2B0", Offset = "0xB0A6B0", VA = "0x10B0B2B0")]
		public Random(int Seed)
		{
		}

		/// <summary>Returns a random floating-point number between 0.0 and 1.0.</summary>
		/// <returns>A double-precision floating point number that is greater than or equal to 0.0, and less than 1.0.</returns>
		// Token: 0x06000A1A RID: 2586 RVA: 0x00009150 File Offset: 0x00007350
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0xB0B260", Offset = "0xB0A660", VA = "0x10B0B260", Slot = "4")]
		protected virtual double Sample()
		{
			return 0.0;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00009168 File Offset: 0x00007368
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0xB0AEB0", Offset = "0xB0A2B0", VA = "0x10B0AEB0")]
		private int InternalSample()
		{
			return 0;
		}

		/// <summary>Returns a non-negative random integer.</summary>
		/// <returns>A 32-bit signed integer that is greater than or equal to 0 and less than <see cref="F:System.Int32.MaxValue" />.</returns>
		// Token: 0x06000A1C RID: 2588 RVA: 0x00009180 File Offset: 0x00007380
		[Token(Token = "0x6000A1C")]
		[Address(RVA = "0xB0AFE0", Offset = "0xB0A3E0", VA = "0x10B0AFE0", Slot = "5")]
		public virtual int Next()
		{
			return 0;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00009198 File Offset: 0x00007398
		[Token(Token = "0x6000A1D")]
		[Address(RVA = "0xB0AE50", Offset = "0xB0A250", VA = "0x10B0AE50")]
		private double GetSampleForLargeRange()
		{
			return 0.0;
		}

		/// <summary>Returns a random integer that is within a specified range.</summary>
		/// <param name="minValue">The inclusive lower bound of the random number returned.</param>
		/// <param name="maxValue">The exclusive upper bound of the random number returned. <paramref name="maxValue" /> must be greater than or equal to <paramref name="minValue" />.</param>
		/// <returns>A 32-bit signed integer greater than or equal to <paramref name="minValue" /> and less than <paramref name="maxValue" />; that is, the range of return values includes <paramref name="minValue" /> but not <paramref name="maxValue" />. If <paramref name="minValue" /> equals <paramref name="maxValue" />, <paramref name="minValue" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="minValue" /> is greater than <paramref name="maxValue" />.</exception>
		// Token: 0x06000A1E RID: 2590 RVA: 0x000091B0 File Offset: 0x000073B0
		[Token(Token = "0x6000A1E")]
		[Address(RVA = "0xB0AFF0", Offset = "0xB0A3F0", VA = "0x10B0AFF0", Slot = "6")]
		public virtual int Next(int minValue, int maxValue)
		{
			return 0;
		}

		/// <summary>Returns a non-negative random integer that is less than the specified maximum.</summary>
		/// <param name="maxValue">The exclusive upper bound of the random number to be generated. <paramref name="maxValue" /> must be greater than or equal to 0.</param>
		/// <returns>A 32-bit signed integer that is greater than or equal to 0, and less than <paramref name="maxValue" />; that is, the range of return values ordinarily includes 0 but not <paramref name="maxValue" />. However, if <paramref name="maxValue" /> equals 0, <paramref name="maxValue" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="maxValue" /> is less than 0.</exception>
		// Token: 0x06000A1F RID: 2591 RVA: 0x000091C8 File Offset: 0x000073C8
		[Token(Token = "0x6000A1F")]
		[Address(RVA = "0xB0B180", Offset = "0xB0A580", VA = "0x10B0B180", Slot = "7")]
		public virtual int Next(int maxValue)
		{
			return 0;
		}

		/// <summary>Returns a random floating-point number that is greater than or equal to 0.0, and less than 1.0.</summary>
		/// <returns>A double-precision floating point number that is greater than or equal to 0.0, and less than 1.0.</returns>
		// Token: 0x06000A20 RID: 2592 RVA: 0x000091E0 File Offset: 0x000073E0
		[Token(Token = "0x6000A20")]
		[Address(RVA = "0x4508F0", Offset = "0x44FCF0", VA = "0x104508F0", Slot = "8")]
		public virtual double NextDouble()
		{
			return 0.0;
		}

		/// <summary>Fills the elements of a specified array of bytes with random numbers.</summary>
		/// <param name="buffer">An array of bytes to contain random numbers.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="buffer" /> is <see langword="null" />.</exception>
		// Token: 0x06000A21 RID: 2593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A21")]
		[Address(RVA = "0xB0AF40", Offset = "0xB0A340", VA = "0x10B0AF40", Slot = "9")]
		public virtual void NextBytes(byte[] buffer)
		{
		}

		// Token: 0x04000465 RID: 1125
		[Token(Token = "0x4000465")]
		private const int MBIG = 2147483647;

		// Token: 0x04000466 RID: 1126
		[Token(Token = "0x4000466")]
		private const int MSEED = 161803398;

		// Token: 0x04000467 RID: 1127
		[Token(Token = "0x4000467")]
		private const int MZ = 0;

		// Token: 0x04000468 RID: 1128
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000468")]
		private int inext;

		// Token: 0x04000469 RID: 1129
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000469")]
		private int inextp;

		// Token: 0x0400046A RID: 1130
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400046A")]
		private int[] SeedArray;
	}
}
