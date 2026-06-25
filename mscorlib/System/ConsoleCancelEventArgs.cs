using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides data for the <see cref="E:System.Console.CancelKeyPress" /> event. This class cannot be inherited.</summary>
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	[Serializable]
	public sealed class ConsoleCancelEventArgs : EventArgs
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059B")]
		[Address(RVA = "0x723D10", Offset = "0x723110", VA = "0x10723D10")]
		internal ConsoleCancelEventArgs(ConsoleSpecialKey type)
		{
		}

		/// <summary>Gets or sets a value that indicates whether simultaneously pressing the <see cref="F:System.ConsoleModifiers.Control" /> modifier key and the <see cref="F:System.ConsoleKey.C" /> console key (Ctrl+C) or the Ctrl+Break keys terminates the current process. The default is <see langword="false" />, which terminates the current process.</summary>
		/// <returns>
		///   <see langword="true" /> if the current process should resume when the event handler concludes; <see langword="false" /> if the current process should terminate. The default value is <see langword="false" />; the current process terminates when the event handler returns. If <see langword="true" />, the current process continues.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00004C50 File Offset: 0x00002E50
		[Token(Token = "0x17000093")]
		public bool Cancel
		{
			[Token(Token = "0x600059C")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059D")]
		[Address(RVA = "0x723CE0", Offset = "0x7230E0", VA = "0x10723CE0")]
		internal ConsoleCancelEventArgs()
		{
		}

		// Token: 0x04000220 RID: 544
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000220")]
		private ConsoleSpecialKey _type;

		// Token: 0x04000221 RID: 545
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000221")]
		private bool _cancel;
	}
}
