using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x200003E")]
	[DisallowMultipleComponent]
	public class TMP_SpriteAnimator : MonoBehaviour
	{
		// Token: 0x06000313 RID: 787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x1A7700", Offset = "0x1A6B00", VA = "0x101A7700")]
		private void Awake()
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void OnEnable()
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void OnDisable()
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x1A7890", Offset = "0x1A6C90", VA = "0x101A7890")]
		public void StopAllAnimations()
		{
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x1A77B0", Offset = "0x1A6BB0", VA = "0x101A77B0")]
		public void DoSpriteAnimation(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate)
		{
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x1A7740", Offset = "0x1A6B40", VA = "0x101A7740")]
		private IEnumerator DoSpriteAnimationInternal(int currentCharacter, TMP_SpriteAsset spriteAsset, int start, int end, int framerate)
		{
			return null;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x1A78E0", Offset = "0x1A6CE0", VA = "0x101A78E0")]
		public TMP_SpriteAnimator()
		{
		}

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A8")]
		private Dictionary<int, bool> m_animations;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A9")]
		private TMP_Text m_TextComponent;

		// Token: 0x02000066 RID: 102
		[Token(Token = "0x200009D")]
		[CompilerGenerated]
		private sealed class <DoSpriteAnimationInternal>d__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600062E")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DoSpriteAnimationInternal>d__7(int <>1__state)
			{
			}

			// Token: 0x0600031B RID: 795 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600062F")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600031C RID: 796 RVA: 0x000033A8 File Offset: 0x000015A8
			[Token(Token = "0x6000630")]
			[Address(RVA = "0x1C88A0", Offset = "0x1C7CA0", VA = "0x101C88A0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x0600031D RID: 797 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700016A")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000631")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600031E RID: 798 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000632")]
			[Address(RVA = "0x1C94B0", Offset = "0x1C88B0", VA = "0x101C94B0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600031F RID: 799 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700016B")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000633")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000318 RID: 792
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005DD")]
			private int <>1__state;

			// Token: 0x04000319 RID: 793
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005DE")]
			private object <>2__current;

			// Token: 0x0400031A RID: 794
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005DF")]
			public TMP_SpriteAnimator <>4__this;

			// Token: 0x0400031B RID: 795
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005E0")]
			public int start;

			// Token: 0x0400031C RID: 796
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40005E1")]
			public int end;

			// Token: 0x0400031D RID: 797
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40005E2")]
			public TMP_SpriteAsset spriteAsset;

			// Token: 0x0400031E RID: 798
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40005E3")]
			public int currentCharacter;

			// Token: 0x0400031F RID: 799
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40005E4")]
			public int framerate;

			// Token: 0x04000320 RID: 800
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40005E5")]
			private int <currentFrame>5__2;

			// Token: 0x04000321 RID: 801
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40005E6")]
			private TMP_CharacterInfo <charInfo>5__3;

			// Token: 0x04000322 RID: 802
			[FieldOffset(Offset = "0x190")]
			[Token(Token = "0x40005E7")]
			private int <materialIndex>5__4;

			// Token: 0x04000323 RID: 803
			[FieldOffset(Offset = "0x194")]
			[Token(Token = "0x40005E8")]
			private int <vertexIndex>5__5;

			// Token: 0x04000324 RID: 804
			[FieldOffset(Offset = "0x198")]
			[Token(Token = "0x40005E9")]
			private TMP_MeshInfo <meshInfo>5__6;

			// Token: 0x04000325 RID: 805
			[FieldOffset(Offset = "0x1C0")]
			[Token(Token = "0x40005EA")]
			private float <baseSpriteScale>5__7;

			// Token: 0x04000326 RID: 806
			[FieldOffset(Offset = "0x1C4")]
			[Token(Token = "0x40005EB")]
			private float <elapsedTime>5__8;

			// Token: 0x04000327 RID: 807
			[FieldOffset(Offset = "0x1C8")]
			[Token(Token = "0x40005EC")]
			private float <targetTime>5__9;
		}
	}
}
