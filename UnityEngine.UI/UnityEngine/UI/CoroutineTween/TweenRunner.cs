using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200004B")]
	internal class TweenRunner<T> where T : struct, ITweenValue
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0xFA3CC0", Offset = "0xFA30C0", VA = "0x10FA3CC0")]
		private static IEnumerator Start(T tweenInfo)
		{
			return null;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
		public void Init(MonoBehaviour coroutineContainer)
		{
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0xFA3A50", Offset = "0xFA2E50", VA = "0x10FA3A50")]
		public void StartTween(T info)
		{
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x95A920", Offset = "0x959D20", VA = "0x1095A920")]
		public void StopTween()
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public TweenRunner()
		{
		}

		// Token: 0x0400027A RID: 634
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019D")]
		protected MonoBehaviour m_CoroutineContainer;

		// Token: 0x0400027B RID: 635
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019E")]
		protected IEnumerator m_Tween;

		// Token: 0x02000090 RID: 144
		[Token(Token = "0x20000B8")]
		[CompilerGenerated]
		private sealed class <Start>d__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600055E RID: 1374 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A3")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <Start>d__2(int <>1__state)
			{
			}

			// Token: 0x0600055F RID: 1375 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A4")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000560 RID: 1376 RVA: 0x000040F8 File Offset: 0x000022F8
			[Token(Token = "0x60006A5")]
			[Address(RVA = "0xFA3EC0", Offset = "0xFA32C0", VA = "0x10FA3EC0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BF")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60006A6")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000562 RID: 1378 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A7")]
			[Address(RVA = "0xFA4000", Offset = "0xFA3400", VA = "0x10FA4000", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000563 RID: 1379 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001C0")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60006A8")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400027C RID: 636
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000302")]
			private int <>1__state;

			// Token: 0x0400027D RID: 637
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000303")]
			private object <>2__current;

			// Token: 0x0400027E RID: 638
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000304")]
			public T tweenInfo;

			// Token: 0x0400027F RID: 639
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000305")]
			private float <elapsedTime>5__2;
		}
	}
}
