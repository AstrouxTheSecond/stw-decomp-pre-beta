using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001ED RID: 493
	[Token(Token = "0x20001ED")]
	internal class ResourceFallbackManager : IEnumerable<CultureInfo>, IEnumerable
	{
		// Token: 0x0600123C RID: 4668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600123C")]
		[Address(RVA = "0x696F40", Offset = "0x696340", VA = "0x10696F40")]
		internal ResourceFallbackManager(CultureInfo startingCulture, CultureInfo neutralResourcesCulture, bool useParents)
		{
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x696EF0", Offset = "0x6962F0", VA = "0x10696EF0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x696EF0", Offset = "0x6962F0", VA = "0x10696EF0", Slot = "4")]
		public IEnumerator<CultureInfo> GetEnumerator()
		{
			return null;
		}

		// Token: 0x0400098B RID: 2443
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400098B")]
		private CultureInfo m_startingCulture;

		// Token: 0x0400098C RID: 2444
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400098C")]
		private CultureInfo m_neutralResourcesCulture;

		// Token: 0x0400098D RID: 2445
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400098D")]
		private bool m_useParents;

		// Token: 0x020001EE RID: 494
		[Token(Token = "0x20001EE")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__5 : IEnumerator<CultureInfo>, IDisposable, IEnumerator
		{
			// Token: 0x0600123F RID: 4671 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600123F")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetEnumerator>d__5(int <>1__state)
			{
			}

			// Token: 0x06001240 RID: 4672 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001240")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06001241 RID: 4673 RVA: 0x0000E418 File Offset: 0x0000C618
			[Token(Token = "0x6001241")]
			[Address(RVA = "0x6A0FE0", Offset = "0x6A03E0", VA = "0x106A0FE0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06001242 RID: 4674 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001C5")]
			CultureInfo IEnumerator<CultureInfo>.Current
			{
				[Token(Token = "0x6001242")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06001243 RID: 4675 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001243")]
			[Address(RVA = "0x6A11D0", Offset = "0x6A05D0", VA = "0x106A11D0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06001244 RID: 4676 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001C6")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6001244")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400098E RID: 2446
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400098E")]
			private int <>1__state;

			// Token: 0x0400098F RID: 2447
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400098F")]
			private CultureInfo <>2__current;

			// Token: 0x04000990 RID: 2448
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000990")]
			public ResourceFallbackManager <>4__this;

			// Token: 0x04000991 RID: 2449
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000991")]
			private CultureInfo <currentCulture>5__1;

			// Token: 0x04000992 RID: 2450
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000992")]
			private bool <reachedNeutralResourcesCulture>5__2;
		}
	}
}
