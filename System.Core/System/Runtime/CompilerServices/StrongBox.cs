using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Holds a reference to a value.</summary>
	/// <typeparam name="T">The type of the value that the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> references.</typeparam>
	// Token: 0x0200024F RID: 591
	[Token(Token = "0x200024F")]
	public class StrongBox<T> : IStrongBox
	{
		/// <summary>Initializes a new StrongBox which can receive a value when used in a reference call.</summary>
		// Token: 0x06000B39 RID: 2873 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B39")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public StrongBox()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> class by using the supplied value. </summary>
		/// <param name="value">A value that the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> will reference.</param>
		// Token: 0x06000B3A RID: 2874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B3A")]
		[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
		public StrongBox(T value)
		{
		}

		/// <summary>Gets or sets the value that the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> references.</summary>
		/// <returns>The value that the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> references.</returns>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000252")]
		object IStrongBox.Value
		{
			[Token(Token = "0x6000B3B")]
			[Address(RVA = "0xB44BA0", Offset = "0xB43FA0", VA = "0x10B44BA0", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B3C")]
			[Address(RVA = "0xB44BE0", Offset = "0xB43FE0", VA = "0x10B44BE0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Represents the value that the <see cref="T:System.Runtime.CompilerServices.StrongBox`1" /> references.</summary>
		// Token: 0x04000406 RID: 1030
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000406")]
		public T Value;
	}
}
