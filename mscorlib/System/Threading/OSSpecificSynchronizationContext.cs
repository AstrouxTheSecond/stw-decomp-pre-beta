using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x0200031B RID: 795
	[Token(Token = "0x200031B")]
	internal class OSSpecificSynchronizationContext : SynchronizationContext
	{
		// Token: 0x06001C0C RID: 7180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C0C")]
		[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
		private OSSpecificSynchronizationContext(object osContext)
		{
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C0D")]
		[Address(RVA = "0x888BE0", Offset = "0x887FE0", VA = "0x10888BE0")]
		public static OSSpecificSynchronizationContext Get()
		{
			return null;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C0E")]
		[Address(RVA = "0x888B80", Offset = "0x887F80", VA = "0x10888B80", Slot = "6")]
		public override SynchronizationContext CreateCopy()
		{
			return null;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C0F")]
		[Address(RVA = "0x888F90", Offset = "0x888390", VA = "0x10888F90", Slot = "4")]
		public override void Send(SendOrPostCallback d, object state)
		{
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C10")]
		[Address(RVA = "0x888EB0", Offset = "0x8882B0", VA = "0x10888EB0", Slot = "5")]
		public override void Post(SendOrPostCallback d, object state)
		{
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C11")]
		[Address(RVA = "0x888D10", Offset = "0x888110", VA = "0x10888D10")]
		[OSSpecificSynchronizationContext.MonoPInvokeCallbackAttribute(typeof(OSSpecificSynchronizationContext.InvocationEntryDelegate))]
		private static void InvocationEntry(IntPtr arg)
		{
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001C12")]
		[Address(RVA = "0x888BD0", Offset = "0x887FD0", VA = "0x10888BD0")]
		private static object GetOSContext()
		{
			return null;
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001C13")]
		[Address(RVA = "0x888E90", Offset = "0x888290", VA = "0x10888E90")]
		private static void PostInternal(object osSynchronizationContext, IntPtr callback, IntPtr arg)
		{
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001C14")]
		[Address(RVA = "0x888FE0", Offset = "0x8883E0", VA = "0x10888FE0")]
		static OSSpecificSynchronizationContext()
		{
		}

		// Token: 0x04000FAA RID: 4010
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000FAA")]
		private object m_OSSynchronizationContext;

		// Token: 0x04000FAB RID: 4011
		[Token(Token = "0x4000FAB")]
		private static readonly ConditionalWeakTable<object, OSSpecificSynchronizationContext> s_ContextCache;

		// Token: 0x0200031C RID: 796
		// (Invoke) Token: 0x06001C16 RID: 7190
		[Token(Token = "0x200031C")]
		private delegate void InvocationEntryDelegate(IntPtr arg);

		// Token: 0x0200031D RID: 797
		[Token(Token = "0x200031D")]
		private sealed class MonoPInvokeCallbackAttribute : Attribute
		{
			// Token: 0x06001C19 RID: 7193 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C19")]
			[Address(RVA = "0x435B70", Offset = "0x434F70", VA = "0x10435B70")]
			public MonoPInvokeCallbackAttribute(Type t)
			{
			}
		}

		// Token: 0x0200031E RID: 798
		[Token(Token = "0x200031E")]
		private class InvocationContext
		{
			// Token: 0x06001C1A RID: 7194 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C1A")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public InvocationContext(SendOrPostCallback d, object state)
			{
			}

			// Token: 0x06001C1B RID: 7195 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C1B")]
			[Address(RVA = "0x886410", Offset = "0x885810", VA = "0x10886410")]
			public void Invoke()
			{
			}

			// Token: 0x04000FAC RID: 4012
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000FAC")]
			private SendOrPostCallback m_Delegate;

			// Token: 0x04000FAD RID: 4013
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000FAD")]
			private object m_State;
		}

		// Token: 0x0200031F RID: 799
		[Token(Token = "0x200031F")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06001C1C RID: 7196 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6001C1C")]
			[Address(RVA = "0x896AC0", Offset = "0x895EC0", VA = "0x10896AC0")]
			static <>c()
			{
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001C1D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06001C1E RID: 7198 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001C1E")]
			[Address(RVA = "0x8962E0", Offset = "0x8956E0", VA = "0x108962E0")]
			internal OSSpecificSynchronizationContext <Get>b__3_0(object _osContext)
			{
				return null;
			}

			// Token: 0x04000FAE RID: 4014
			[Token(Token = "0x4000FAE")]
			public static readonly OSSpecificSynchronizationContext.<>c <>9;

			// Token: 0x04000FAF RID: 4015
			[Token(Token = "0x4000FAF")]
			public static ConditionalWeakTable<object, OSSpecificSynchronizationContext>.CreateValueCallback <>9__3_0;
		}
	}
}
