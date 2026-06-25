using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x0200034B RID: 843
	[Token(Token = "0x200034B")]
	internal sealed class BeginEndAwaitableAdapter : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x06001D10 RID: 7440 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D10")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		public BeginEndAwaitableAdapter GetAwaiter()
		{
			return null;
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x00012E88 File Offset: 0x00011088
		[Token(Token = "0x170003ED")]
		public bool IsCompleted
		{
			[Token(Token = "0x6001D11")]
			[Address(RVA = "0x881E70", Offset = "0x881270", VA = "0x10881E70")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D12")]
		[Address(RVA = "0x881CE0", Offset = "0x8810E0", VA = "0x10881CE0", Slot = "4")]
		public void UnsafeOnCompleted(Action continuation)
		{
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D13")]
		[Address(RVA = "0x881CE0", Offset = "0x8810E0", VA = "0x10881CE0", Slot = "5")]
		public void OnCompleted(Action continuation)
		{
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001D14")]
		[Address(RVA = "0x881CC0", Offset = "0x8810C0", VA = "0x10881CC0")]
		public IAsyncResult GetResult()
		{
			return null;
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001D15")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BeginEndAwaitableAdapter()
		{
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001D16")]
		[Address(RVA = "0x881DC0", Offset = "0x8811C0", VA = "0x10881DC0")]
		static BeginEndAwaitableAdapter()
		{
		}

		// Token: 0x0400105B RID: 4187
		[Token(Token = "0x400105B")]
		private static readonly Action CALLBACK_RAN;

		// Token: 0x0400105C RID: 4188
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400105C")]
		private IAsyncResult _asyncResult;

		// Token: 0x0400105D RID: 4189
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400105D")]
		private Action _continuation;

		// Token: 0x0400105E RID: 4190
		[Token(Token = "0x400105E")]
		public static readonly AsyncCallback Callback;

		// Token: 0x0200034C RID: 844
		[Token(Token = "0x200034C")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001D17 RID: 7447 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001D17")]
			[Address(RVA = "0x896BB0", Offset = "0x895FB0", VA = "0x10896BB0")]
			static <>c()
			{
			}

			// Token: 0x06001D18 RID: 7448 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D18")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001D19 RID: 7449 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D19")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <.cctor>b__11_0()
			{
			}

			// Token: 0x06001D1A RID: 7450 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001D1A")]
			[Address(RVA = "0x896480", Offset = "0x895880", VA = "0x10896480")]
			internal void <.cctor>b__11_1(IAsyncResult asyncResult)
			{
			}

			// Token: 0x0400105F RID: 4191
			[Token(Token = "0x400105F")]
			public static readonly BeginEndAwaitableAdapter.<>c <>9;
		}
	}
}
