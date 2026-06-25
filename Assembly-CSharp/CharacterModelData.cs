using System;
using System.Collections.Generic;
using System.Security;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000016 RID: 22
[Token(Token = "0x2000016")]
public class CharacterModelData : MonoBehaviour
{
	// Token: 0x060003E1 RID: 993 RVA: 0x0002111C File Offset: 0x0001F31C
	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x6BB110", Offset = "0x6BA510", VA = "0x106BB110")]
	public CharacterModelData()
	{
		float z = Vector3.zero.z;
		this.cameraOffsetOverride.z = z;
	}

	// Token: 0x04000102 RID: 258
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000102")]
	public string charName;

	// Token: 0x04000103 RID: 259
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000103")]
	public int maxHealth = (int)((ulong)100L);

	// Token: 0x04000104 RID: 260
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000104")]
	public CharacterModelData.OOPHADGKOMG characterType;

	// Token: 0x04000105 RID: 261
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000105")]
	public Transform hatRoot;

	// Token: 0x04000106 RID: 262
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000106")]
	public Transform equipRoot;

	// Token: 0x04000107 RID: 263
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000107")]
	public bool canUseEquipment;

	// Token: 0x04000108 RID: 264
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000108")]
	public bool isAlly;

	// Token: 0x04000109 RID: 265
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000109")]
	public int runSpeed = (int)((ulong)4L);

	// Token: 0x0400010A RID: 266
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400010A")]
	public int sprintSpeed = (int)((ulong)6L);

	// Token: 0x0400010B RID: 267
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400010B")]
	public Vector3 cameraOffsetOverride;

	// Token: 0x0400010C RID: 268
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400010C")]
	public List<CharacterModelData.expression> expressions;

	// Token: 0x0400010D RID: 269
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400010D")]
	public List<CharacterModelData.attackData> attacks;

	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	public enum OOPHADGKOMG
	{
		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		Default,
		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		Boss
	}

	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[Serializable]
	public class expression
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0002115C File Offset: 0x0001F35C
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x6C71F0", Offset = "0x6C65F0", VA = "0x106C71F0")]
		public expression()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x04000111 RID: 273
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000111")]
		public string name;

		// Token: 0x04000112 RID: 274
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000112")]
		public Sprite emoteSprite;

		// Token: 0x04000113 RID: 275
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000113")]
		public KeyCode keyCode;

		// Token: 0x04000114 RID: 276
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000114")]
		public float time = 3f;

		// Token: 0x04000115 RID: 277
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000115")]
		public AudioClip[] maleVoices;

		// Token: 0x04000116 RID: 278
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000116")]
		public AudioClip[] femaleVoices;
	}

	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	public enum BEFLEOBNDFF
	{
		// Token: 0x04000118 RID: 280
		[Token(Token = "0x4000118")]
		MELEE,
		// Token: 0x04000119 RID: 281
		[Token(Token = "0x4000119")]
		AOE,
		// Token: 0x0400011A RID: 282
		[Token(Token = "0x400011A")]
		CAST
	}

	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	[Serializable]
	public class attackData
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x0002117C File Offset: 0x0001F37C
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public attackData()
		{
			SecurityManager.EnsureElevatedPermissions();
		}

		// Token: 0x0400011B RID: 283
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400011B")]
		public string animName;

		// Token: 0x0400011C RID: 284
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400011C")]
		public CharacterModelData.BEFLEOBNDFF attackType;

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400011D")]
		public Transform attackPrefab;

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400011E")]
		public bool spawnOnTarget;

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400011F")]
		public float attackTime;

		// Token: 0x04000120 RID: 288
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000120")]
		public float damageTime;

		// Token: 0x04000121 RID: 289
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000121")]
		public float attackRadius;

		// Token: 0x04000122 RID: 290
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000122")]
		public int damage;

		// Token: 0x04000123 RID: 291
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000123")]
		public Transform impactPrefab;
	}
}
