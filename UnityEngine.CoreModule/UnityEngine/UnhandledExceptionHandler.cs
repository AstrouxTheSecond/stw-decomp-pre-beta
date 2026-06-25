using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x176D0", Offset = "0x16AD0")]
	internal sealed class UnhandledExceptionHandler
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000586")]
		[Address(RVA = "0xCA9F20", Offset = "0xCA9320", VA = "0x10CA9F20")]
		[RequiredByNativeCode]
		private static void RegisterUECatcher()
		{
		}

		// Token: 0x020000CB RID: 203
		[Token(Token = "0x20000CB")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000587 RID: 1415 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000587")]
			[Address(RVA = "0xCA9ED0", Offset = "0xCA92D0", VA = "0x10CA9ED0")]
			static <>c()
			{
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000588")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000589")]
			[Address(RVA = "0xCA9E30", Offset = "0xCA9230", VA = "0x10CA9E30")]
			internal void <RegisterUECatcher>b__0_0(object sender, UnhandledExceptionEventArgs e)
			{
			}

			// Token: 0x0400037E RID: 894
			[Token(Token = "0x400037E")]
			public static readonly UnhandledExceptionHandler.<>c <>9;

			// Token: 0x0400037F RID: 895
			[Token(Token = "0x400037F")]
			public static UnhandledExceptionEventHandler <>9__0_0;
		}
	}
}
