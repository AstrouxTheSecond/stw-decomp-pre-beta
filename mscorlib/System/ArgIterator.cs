using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a variable-length argument list; that is, the parameters of a function that takes a variable number of arguments.</summary>
	// Token: 0x0200015F RID: 351
	[Token(Token = "0x200015F")]
	[StructLayout(3)]
	public struct ArgIterator
	{
		/// <summary>This method is not supported, and always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="o">An object to be compared to this instance.</param>
		/// <returns>This comparison is not supported. No value is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06000DFA RID: 3578 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		[Token(Token = "0x6000DFA")]
		[Address(RVA = "0x98AD90", Offset = "0x98A190", VA = "0x1098AD90", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code of this object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000DFB RID: 3579 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040005DB RID: 1499
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005DB")]
		private IntPtr sig;

		// Token: 0x040005DC RID: 1500
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005DC")]
		private IntPtr args;

		// Token: 0x040005DD RID: 1501
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005DD")]
		private int next_arg;

		// Token: 0x040005DE RID: 1502
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005DE")]
		private int num_args;
	}
}
