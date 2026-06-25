using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides atomic operations for variables that are shared by multiple threads.</summary>
	// Token: 0x02000339 RID: 825
	[Token(Token = "0x2000339")]
	public static class Interlocked
	{
		/// <summary>Compares two 32-bit signed integers for equality and, if they are equal, replaces the first value.</summary>
		/// <param name="location1">The destination, whose value is compared with <paramref name="comparand" /> and possibly replaced.</param>
		/// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
		/// <param name="comparand">The value that is compared to the value at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC0 RID: 7360 RVA: 0x00012B70 File Offset: 0x00010D70
		[Token(Token = "0x6001CC0")]
		[Address(RVA = "0x8861B0", Offset = "0x8855B0", VA = "0x108861B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int CompareExchange(ref int location1, int value, int comparand)
		{
			return 0;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00012B88 File Offset: 0x00010D88
		[Token(Token = "0x6001CC1")]
		[Address(RVA = "0x886230", Offset = "0x885630", VA = "0x10886230")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded)
		{
			return 0;
		}

		/// <summary>Compares two objects for reference equality and, if they are equal, replaces the first object.</summary>
		/// <param name="location1">The destination object that is compared by reference with <paramref name="comparand" /> and possibly replaced.</param>
		/// <param name="value">The object that replaces the destination object if the reference comparison results in equality.</param>
		/// <param name="comparand">The object that is compared by reference to the object at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC2 RID: 7362 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001CC2")]
		[Address(RVA = "0x8861B0", Offset = "0x8855B0", VA = "0x108861B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static object CompareExchange(ref object location1, object value, object comparand)
		{
			return null;
		}

		/// <summary>Compares two single-precision floating point numbers for equality and, if they are equal, replaces the first value.</summary>
		/// <param name="location1">The destination, whose value is compared with <paramref name="comparand" /> and possibly replaced.</param>
		/// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
		/// <param name="comparand">The value that is compared to the value at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC3 RID: 7363 RVA: 0x00012BA0 File Offset: 0x00010DA0
		[Token(Token = "0x6001CC3")]
		[Address(RVA = "0x8861D0", Offset = "0x8855D0", VA = "0x108861D0")]
		public static float CompareExchange(ref float location1, float value, float comparand)
		{
			return 0f;
		}

		/// <summary>Decrements a specified variable and stores the result, as an atomic operation.</summary>
		/// <param name="location">The variable whose value is to be decremented.</param>
		/// <returns>The decremented value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The address of <paramref name="location" /> is a null pointer.</exception>
		// Token: 0x06001CC4 RID: 7364 RVA: 0x00012BB8 File Offset: 0x00010DB8
		[Token(Token = "0x6001CC4")]
		[Address(RVA = "0x886270", Offset = "0x885670", VA = "0x10886270")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Decrement(ref int location)
		{
			return 0;
		}

		/// <summary>Increments a specified variable and stores the result, as an atomic operation.</summary>
		/// <param name="location">The variable whose value is to be incremented.</param>
		/// <returns>The incremented value.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location" /> is a null pointer.</exception>
		// Token: 0x06001CC5 RID: 7365 RVA: 0x00012BD0 File Offset: 0x00010DD0
		[Token(Token = "0x6001CC5")]
		[Address(RVA = "0x886300", Offset = "0x885700", VA = "0x10886300")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Increment(ref int location)
		{
			return 0;
		}

		/// <summary>Increments a specified variable and stores the result, as an atomic operation.</summary>
		/// <param name="location">The variable whose value is to be incremented.</param>
		/// <returns>The incremented value.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location" /> is a null pointer.</exception>
		// Token: 0x06001CC6 RID: 7366 RVA: 0x00012BE8 File Offset: 0x00010DE8
		[Token(Token = "0x6001CC6")]
		[Address(RVA = "0x886310", Offset = "0x885710", VA = "0x10886310")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static long Increment(ref long location)
		{
			return 0L;
		}

		/// <summary>Sets a 32-bit signed integer to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC7 RID: 7367 RVA: 0x00012C00 File Offset: 0x00010E00
		[Token(Token = "0x6001CC7")]
		[Address(RVA = "0x886280", Offset = "0x885680", VA = "0x10886280")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Exchange(ref int location1, int value)
		{
			return 0;
		}

		/// <summary>Sets an object to a specified value and returns a reference to the original object, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC8 RID: 7368 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001CC8")]
		[Address(RVA = "0x886280", Offset = "0x885680", VA = "0x10886280")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static object Exchange(ref object location1, object value)
		{
			return null;
		}

		/// <summary>Sets a single-precision floating point number to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CC9 RID: 7369 RVA: 0x00012C18 File Offset: 0x00010E18
		[Token(Token = "0x6001CC9")]
		[Address(RVA = "0x8862C0", Offset = "0x8856C0", VA = "0x108862C0")]
		public static float Exchange(ref float location1, float value)
		{
			return 0f;
		}

		/// <summary>Compares two 64-bit signed integers for equality and, if they are equal, replaces the first value.</summary>
		/// <param name="location1">The destination, whose value is compared with <paramref name="comparand" /> and possibly replaced.</param>
		/// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
		/// <param name="comparand">The value that is compared to the value at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCA RID: 7370 RVA: 0x00012C30 File Offset: 0x00010E30
		[Token(Token = "0x6001CCA")]
		[Address(RVA = "0x886250", Offset = "0x885650", VA = "0x10886250")]
		public static long CompareExchange(ref long location1, long value, long comparand)
		{
			return 0L;
		}

		/// <summary>Compares two platform-specific handles or pointers for equality and, if they are equal, replaces the first one.</summary>
		/// <param name="location1">The destination <see cref="T:System.IntPtr" />, whose value is compared with the value of <paramref name="comparand" /> and possibly replaced by <paramref name="value" />.</param>
		/// <param name="value">The <see cref="T:System.IntPtr" /> that replaces the destination value if the comparison results in equality.</param>
		/// <param name="comparand">The <see cref="T:System.IntPtr" /> that is compared to the value at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCB RID: 7371 RVA: 0x00012C48 File Offset: 0x00010E48
		[Token(Token = "0x6001CCB")]
		[Address(RVA = "0x8861B0", Offset = "0x8855B0", VA = "0x108861B0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static IntPtr CompareExchange(ref IntPtr location1, IntPtr value, IntPtr comparand)
		{
			return 0;
		}

		/// <summary>Compares two double-precision floating point numbers for equality and, if they are equal, replaces the first value.</summary>
		/// <param name="location1">The destination, whose value is compared with <paramref name="comparand" /> and possibly replaced.</param>
		/// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
		/// <param name="comparand">The value that is compared to the value at <paramref name="location1" />.</param>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCC RID: 7372 RVA: 0x00012C60 File Offset: 0x00010E60
		[Token(Token = "0x6001CCC")]
		[Address(RVA = "0x886200", Offset = "0x885600", VA = "0x10886200")]
		public static double CompareExchange(ref double location1, double value, double comparand)
		{
			return 0.0;
		}

		/// <summary>Compares two instances of the specified reference type <paramref name="T" /> for reference equality and, if they are equal, replaces the first one.</summary>
		/// <param name="location1">The destination, whose value is compared by reference with <paramref name="comparand" /> and possibly replaced. This is a reference parameter (<see langword="ref" /> in C#, <see langword="ByRef" /> in Visual Basic).</param>
		/// <param name="value">The value that replaces the destination value if the comparison by reference results in equality.</param>
		/// <param name="comparand">The value that is compared by reference to the value at <paramref name="location1" />.</param>
		/// <typeparam name="T">The type to be used for <paramref name="location1" />, <paramref name="value" />, and <paramref name="comparand" />. This type must be a reference type.</typeparam>
		/// <returns>The original value in <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCD RID: 7373 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001CCD")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x1EA50", Offset = "0x1DE50")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1EA50", Offset = "0x1DE50")]
		public static T CompareExchange<T>(ref T location1, T value, T comparand) where T : class
		{
			return null;
		}

		/// <summary>Sets a 64-bit signed integer to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCE RID: 7374 RVA: 0x00012C78 File Offset: 0x00010E78
		[Token(Token = "0x6001CCE")]
		[Address(RVA = "0x8862A0", Offset = "0x8856A0", VA = "0x108862A0")]
		public static long Exchange(ref long location1, long value)
		{
			return 0L;
		}

		/// <summary>Sets a platform-specific handle or pointer to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CCF RID: 7375 RVA: 0x00012C90 File Offset: 0x00010E90
		[Token(Token = "0x6001CCF")]
		[Address(RVA = "0x886280", Offset = "0x885680", VA = "0x10886280")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static IntPtr Exchange(ref IntPtr location1, IntPtr value)
		{
			return 0;
		}

		/// <summary>Sets a double-precision floating point number to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value.</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CD0 RID: 7376 RVA: 0x00012CA8 File Offset: 0x00010EA8
		[Token(Token = "0x6001CD0")]
		[Address(RVA = "0x8862E0", Offset = "0x8856E0", VA = "0x108862E0")]
		public static double Exchange(ref double location1, double value)
		{
			return 0.0;
		}

		/// <summary>Sets a variable of the specified type <paramref name="T" /> to a specified value and returns the original value, as an atomic operation.</summary>
		/// <param name="location1">The variable to set to the specified value. This is a reference parameter (<see langword="ref" /> in C#, <see langword="ByRef" /> in Visual Basic).</param>
		/// <param name="value">The value to which the <paramref name="location1" /> parameter is set.</param>
		/// <typeparam name="T">The type to be used for <paramref name="location1" /> and <paramref name="value" />. This type must be a reference type.</typeparam>
		/// <returns>The original value of <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CD1 RID: 7377 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001CD1")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x1EA50", Offset = "0x1DE50")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1EA50", Offset = "0x1DE50")]
		public static T Exchange<T>(ref T location1, T value) where T : class
		{
			return null;
		}

		/// <summary>Returns a 64-bit value, loaded as an atomic operation.</summary>
		/// <param name="location">The 64-bit value to be loaded.</param>
		/// <returns>The loaded value.</returns>
		// Token: 0x06001CD2 RID: 7378 RVA: 0x00012CC0 File Offset: 0x00010EC0
		[Token(Token = "0x6001CD2")]
		[Address(RVA = "0x886320", Offset = "0x885720", VA = "0x10886320")]
		public static long Read(ref long location)
		{
			return 0L;
		}

		/// <summary>Adds two 32-bit integers and replaces the first integer with the sum, as an atomic operation.</summary>
		/// <param name="location1">A variable containing the first value to be added. The sum of the two values is stored in <paramref name="location1" />.</param>
		/// <param name="value">The value to be added to the integer at <paramref name="location1" />.</param>
		/// <returns>The new value stored at <paramref name="location1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The address of <paramref name="location1" /> is a null pointer.</exception>
		// Token: 0x06001CD3 RID: 7379 RVA: 0x00012CD8 File Offset: 0x00010ED8
		[Token(Token = "0x6001CD3")]
		[Address(RVA = "0x886190", Offset = "0x885590", VA = "0x10886190")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static int Add(ref int location1, int value)
		{
			return 0;
		}
	}
}
