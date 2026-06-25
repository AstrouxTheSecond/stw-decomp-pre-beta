using System;
using Cpp2IlInjected;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.Profiling
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C4D0", Offset = "0x3B8D0")]
	public struct ProfilerMarker
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0xA9B9F0", Offset = "0xA9ADF0", VA = "0x10A9B9F0")]
		public ProfilerMarker(string name)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x6000008")]
		[Address(RVA = "0xA9B930", Offset = "0xA9AD30", VA = "0x10A9B930")]
		public ProfilerMarker.AutoScope Auto()
		{
			return default(ProfilerMarker.AutoScope);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000009")]
		[Address(RVA = "0xA9B990", Offset = "0xA9AD90", VA = "0x10A9B990")]
		[ThreadSafe]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x3C590", Offset = "0x3B990")]
		internal static IntPtr Internal_Create(string name, ushort flags)
		{
			return 0;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0xA9B960", Offset = "0xA9AD60", VA = "0x10A9B960")]
		[ThreadSafe]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x3C680", Offset = "0x3BA80")]
		internal static void Internal_Begin(IntPtr markerPtr)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0xA9B9C0", Offset = "0xA9ADC0", VA = "0x10A9B9C0")]
		[ThreadSafe]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x3C590", Offset = "0x3B990")]
		internal static void Internal_End(IntPtr markerPtr)
		{
		}

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000A")]
		[NativeDisableUnsafePtrRestriction]
		internal readonly IntPtr m_Ptr;

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000008")]
		[UsedByNativeCode]
		public struct AutoScope : IDisposable
		{
			// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000C")]
			[Address(RVA = "0xA8C0F0", Offset = "0xA8B4F0", VA = "0x10A8C0F0")]
			internal AutoScope(IntPtr markerPtr)
			{
			}

			// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000D")]
			[Address(RVA = "0xA8C0C0", Offset = "0xA8B4C0", VA = "0x10A8C0C0", Slot = "4")]
			public void Dispose()
			{
			}

			// Token: 0x0400000B RID: 11
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400000B")]
			[NativeDisableUnsafePtrRestriction]
			internal readonly IntPtr m_Ptr;
		}
	}
}
