using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xCF80", Offset = "0xC380")]
	[RequireComponent(typeof(Transform))]
	public sealed class AudioSource : AudioBehaviour
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1070210", Offset = "0x106F610", VA = "0x11070210")]
		private static void PlayHelper([NotNull] AudioSource source, ulong delay)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1070240", Offset = "0x106F640", VA = "0x11070240")]
		private static void PlayOneShotHelper([NotNull] AudioSource source, AudioClip clip, float volumeScale)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x10703A0", Offset = "0x106F7A0", VA = "0x110703A0")]
		private void Stop(bool stopOneShots)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002054 File Offset: 0x00000254
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public float volume
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x1070430", Offset = "0x106F830", VA = "0x11070430")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x1070490", Offset = "0x106F890", VA = "0x11070490")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000206A File Offset: 0x0000026A
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		[NativeProperty]
		public AudioClip clip
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x10703D0", Offset = "0x106F7D0", VA = "0x110703D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x1070460", Offset = "0x106F860", VA = "0x11070460")]
			set
			{
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1070340", Offset = "0x106F740", VA = "0x11070340")]
		[ExcludeFromDocs]
		public void Play()
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1070280", Offset = "0x106F680", VA = "0x11070280")]
		public void PlayOneShot(AudioClip clip, [Attribute(Name = "DefaultValueAttribute", RVA = "0xD130", Offset = "0xC530")] float volumeScale)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1070370", Offset = "0x106F770", VA = "0x11070370")]
		public void Stop()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x17000003")]
		public bool isPlaying
		{
			[Token(Token = "0x600001B")]
			[Address(RVA = "0x1070400", Offset = "0x106F800", VA = "0x11070400")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0xD1C0", Offset = "0xC5C0")]
			get
			{
				return default(bool);
			}
		}
	}
}
