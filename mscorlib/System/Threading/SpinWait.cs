using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Provides support for spin-based waiting.</summary>
	// Token: 0x02000303 RID: 771
	[Token(Token = "0x2000303")]
	public struct SpinWait
	{
		/// <summary>Gets whether the next call to <see cref="M:System.Threading.SpinWait.SpinOnce" /> will yield the processor, triggering a forced context switch.</summary>
		/// <returns>Whether the next call to <see cref="M:System.Threading.SpinWait.SpinOnce" /> will yield the processor, triggering a forced context switch.</returns>
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000124C8 File Offset: 0x000106C8
		[Token(Token = "0x170003C2")]
		public bool NextSpinWillYield
		{
			[Token(Token = "0x6001B95")]
			[Address(RVA = "0x88C050", Offset = "0x88B450", VA = "0x1088C050")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Performs a single spin.</summary>
		// Token: 0x06001B96 RID: 7062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B96")]
		[Address(RVA = "0x88BF90", Offset = "0x88B390", VA = "0x1088BF90")]
		public void SpinOnce()
		{
		}

		// Token: 0x04000F7F RID: 3967
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F7F")]
		private int m_count;
	}
}
