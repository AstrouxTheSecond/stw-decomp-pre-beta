using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x2000016")]
	internal class TweenRunner<T> where T : struct, ITweenValue
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x95A870", Offset = "0x959C70", VA = "0x1095A870")]
		private static IEnumerator Start(T tweenInfo)
		{
			return null;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		public void Init(MonoBehaviour coroutineContainer)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x95A740", Offset = "0x959B40", VA = "0x1095A740")]
		public void StartTween(T info)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x95A920", Offset = "0x959D20", VA = "0x1095A920")]
		public void StopTween()
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public TweenRunner()
		{
		}

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006A")]
		protected MonoBehaviour m_CoroutineContainer;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006B")]
		protected IEnumerator m_Tween;

		// Token: 0x0200001B RID: 27
		[Token(Token = "0x200007A")]
		[CompilerGenerated]
		private sealed class <Start>d__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D4")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <Start>d__2(int <>1__state)
			{
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D5")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600007E RID: 126 RVA: 0x000024F0 File Offset: 0x000006F0
			[Token(Token = "0x60005D6")]
			[Address(RVA = "0x95A960", Offset = "0x959D60", VA = "0x1095A960", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700015B")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60005D7")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D8")]
			[Address(RVA = "0x95AAA0", Offset = "0x959EA0", VA = "0x1095AAA0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700015C")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60005D9")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400007C RID: 124
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400057F")]
			private int <>1__state;

			// Token: 0x0400007D RID: 125
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000580")]
			private object <>2__current;

			// Token: 0x0400007E RID: 126
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000581")]
			public T tweenInfo;

			// Token: 0x0400007F RID: 127
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000582")]
			private float <elapsedTime>5__2;
		}
	}
}
