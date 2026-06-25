using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xC9D0", Offset = "0xBDD0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xC9D0", Offset = "0xBDD0")]
	public sealed class AudioSettings
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x10701D0", Offset = "0x106F5D0", VA = "0x110701D0")]
		[RequiredByNativeCode]
		internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged)
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static AudioSettings.AudioConfigurationChangeHandler OnAudioConfigurationChanged;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000003 RID: 3
		[Token(Token = "0x2000003")]
		public delegate void AudioConfigurationChangeHandler(bool deviceWasChanged);
	}
}
