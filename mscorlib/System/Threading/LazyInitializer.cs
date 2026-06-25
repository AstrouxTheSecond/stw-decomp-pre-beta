using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides lazy initialization routines.</summary>
	// Token: 0x020002FC RID: 764
	[Token(Token = "0x20002FC")]
	public static class LazyInitializer
	{
		/// <summary>Initializes a target reference type by using a specified function if it hasn't already been initialized.</summary>
		/// <param name="target">The reference of type T to initialize if it hasn't already been initialized.</param>
		/// <param name="valueFactory">The function that is called to initialize the reference.</param>
		/// <typeparam name="T">The reference type of the reference to be initialized.</typeparam>
		/// <returns>The initialized value of type <paramref name="T" />.</returns>
		/// <exception cref="T:System.MissingMemberException">Type <paramref name="T" /> does not have a default constructor.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="valueFactory" /> returned null (Nothing in Visual Basic).</exception>
		// Token: 0x06001B58 RID: 7000 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B58")]
		[Address(RVA = "0xBE1420", Offset = "0xBE0820", VA = "0x10BE1420")]
		public static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) where T : class
		{
			return null;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B59")]
		[Address(RVA = "0xBE1390", Offset = "0xBE0790", VA = "0x10BE1390")]
		private static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) where T : class
		{
			return null;
		}
	}
}
