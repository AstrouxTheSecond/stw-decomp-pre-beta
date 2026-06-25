using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200021D RID: 541
	[Token(Token = "0x200021D")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x358F0", Offset = "0x34CF0")]
	internal class BuiltinRuntimeReflectionSystem : IScriptableRuntimeReflectionSystem, IDisposable
	{
		// Token: 0x06000937 RID: 2359 RVA: 0x000069F0 File Offset: 0x00004BF0
		[Token(Token = "0x6000937")]
		[Address(RVA = "0xA8CFC0", Offset = "0xA8C3C0", VA = "0x10A8CFC0", Slot = "4")]
		public bool TickRealtimeProbes()
		{
			return default(bool);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public void Dispose()
		{
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00006A08 File Offset: 0x00004C08
		[Token(Token = "0x600093A")]
		[Address(RVA = "0xA8CFC0", Offset = "0xA8C3C0", VA = "0x10A8CFC0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x35990", Offset = "0x34D90")]
		private static bool BuiltinUpdate()
		{
			return default(bool);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600093B")]
		[Address(RVA = "0xA8CFE0", Offset = "0xA8C3E0", VA = "0x10A8CFE0")]
		[RequiredByNativeCode]
		private static BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New()
		{
			return null;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BuiltinRuntimeReflectionSystem()
		{
		}
	}
}
