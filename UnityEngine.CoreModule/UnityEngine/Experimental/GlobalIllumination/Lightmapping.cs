using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Collections;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000216 RID: 534
	[Token(Token = "0x2000216")]
	public static class Lightmapping
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000925")]
		[Address(RVA = "0xA95A40", Offset = "0xA94E40", VA = "0x10A95A40")]
		[RequiredByNativeCode]
		public static void SetDelegate(Lightmapping.RequestLightsDelegate del)
		{
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000926")]
		[Address(RVA = "0xA958F0", Offset = "0xA94CF0", VA = "0x10A958F0")]
		[RequiredByNativeCode]
		public static Lightmapping.RequestLightsDelegate GetDelegate()
		{
			return null;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000927")]
		[Address(RVA = "0xA959F0", Offset = "0xA94DF0", VA = "0x10A959F0")]
		[RequiredByNativeCode]
		public static void ResetDelegate()
		{
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000928")]
		[Address(RVA = "0xA95940", Offset = "0xA94D40", VA = "0x10A95940")]
		[RequiredByNativeCode]
		internal static void RequestLights(Light[] lights, IntPtr outLightsPtr, int outLightsCount)
		{
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000929")]
		[Address(RVA = "0xA95AC0", Offset = "0xA94EC0", VA = "0x10A95AC0")]
		static Lightmapping()
		{
		}

		// Token: 0x04000663 RID: 1635
		[Token(Token = "0x4000663")]
		[RequiredByNativeCode]
		private static readonly Lightmapping.RequestLightsDelegate s_DefaultDelegate;

		// Token: 0x04000664 RID: 1636
		[Token(Token = "0x4000664")]
		[RequiredByNativeCode]
		private static Lightmapping.RequestLightsDelegate s_RequestLightsDelegate;

		// Token: 0x02000217 RID: 535
		// (Invoke) Token: 0x0600092B RID: 2347
		[Token(Token = "0x2000217")]
		public delegate void RequestLightsDelegate(Light[] requests, NativeArray<LightDataGI> lightsOutput);

		// Token: 0x02000218 RID: 536
		[Token(Token = "0x2000218")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600092E RID: 2350 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600092E")]
			[Address(RVA = "0xA9C4B0", Offset = "0xA9B8B0", VA = "0x10A9C4B0")]
			static <>c()
			{
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600092F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000930 RID: 2352 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000930")]
			[Address(RVA = "0xA9C290", Offset = "0xA9B690", VA = "0x10A9C290")]
			internal void <.cctor>b__7_0(Light[] requests, NativeArray<LightDataGI> lightsOutput)
			{
			}

			// Token: 0x04000665 RID: 1637
			[Token(Token = "0x4000665")]
			public static readonly Lightmapping.<>c <>9;
		}
	}
}
