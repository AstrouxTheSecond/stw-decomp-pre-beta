using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000058 RID: 88
	[Token(Token = "0x2000058")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4ED90", Offset = "0x4E190")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4ED90", Offset = "0x4E190")]
	public class Material : Object
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0xA966A0", Offset = "0xA95AA0", VA = "0x10A966A0")]
		[FreeFunction]
		private static void CreateWithShader([Writable] Material self, [NotNull] Shader shader)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0xA96670", Offset = "0xA95A70", VA = "0x10A96670")]
		[FreeFunction]
		private static void CreateWithMaterial([Writable] Material self, [NotNull] Material source)
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0xA966D0", Offset = "0xA95AD0", VA = "0x10A966D0")]
		[FreeFunction]
		private static void CreateWithString([Writable] Material self)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0xA975E0", Offset = "0xA969E0", VA = "0x10A975E0")]
		public Material(Shader shader)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0xA974F0", Offset = "0xA968F0", VA = "0x10A974F0")]
		[RequiredByNativeCode]
		public Material(Material source)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0xA97570", Offset = "0xA96970", VA = "0x10A97570")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4F490", Offset = "0x4E890")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x4F490", Offset = "0x4E890")]
		public Material(string contents)
		{
		}

		// Token: 0x17000086 RID: 134
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000086")]
		public Shader shader
		{
			[Token(Token = "0x60001EB")]
			[Address(RVA = "0xA97950", Offset = "0xA96D50", VA = "0x10A97950")]
			set
			{
			}
		}

		// Token: 0x17000087 RID: 135
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000087")]
		public Color color
		{
			[Token(Token = "0x60001EC")]
			[Address(RVA = "0xA97750", Offset = "0xA96B50", VA = "0x10A97750")]
			set
			{
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000088")]
		public Texture mainTexture
		{
			[Token(Token = "0x60001ED")]
			[Address(RVA = "0xA97660", Offset = "0xA96A60", VA = "0x10A97660")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001EE")]
			[Address(RVA = "0xA97890", Offset = "0xA96C90", VA = "0x10A97890")]
			set
			{
			}
		}

		// Token: 0x17000089 RID: 137
		// (set) Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000089")]
		public Vector2 mainTextureOffset
		{
			[Token(Token = "0x60001EF")]
			[Address(RVA = "0xA977F0", Offset = "0xA96BF0", VA = "0x10A977F0")]
			set
			{
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0xA96880", Offset = "0xA95C80", VA = "0x10A96880")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4F5D0", Offset = "0x4E9D0")]
		private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag)
		{
			return 0;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0xA96B90", Offset = "0xA95F90", VA = "0x10A96B90")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4F640", Offset = "0x4EA40")]
		public bool HasProperty(int nameID)
		{
			return default(bool);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0xA96B50", Offset = "0xA95F50", VA = "0x10A96B50")]
		public bool HasProperty(string name)
		{
			return default(bool);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000030A8 File Offset: 0x000012A8
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008A")]
		public int renderQueue
		{
			[Token(Token = "0x60001F3")]
			[Address(RVA = "0xA97720", Offset = "0xA96B20", VA = "0x10A97720")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4F740", Offset = "0x4EB40")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001F4")]
			[Address(RVA = "0xA97920", Offset = "0xA96D20", VA = "0x10A97920")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4F7A0", Offset = "0x4EBA0")]
			set
			{
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0xA96730", Offset = "0xA95B30", VA = "0x10A96730")]
		public void EnableKeyword(string keyword)
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xA96700", Offset = "0xA95B00", VA = "0x10A96700")]
		public void DisableKeyword(string keyword)
		{
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0xA96BC0", Offset = "0xA95FC0", VA = "0x10A96BC0")]
		public bool IsKeywordEnabled(string keyword)
		{
			return default(bool);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x1700008B")]
		public int passCount
		{
			[Token(Token = "0x60001F8")]
			[Address(RVA = "0xA976F0", Offset = "0xA96AF0", VA = "0x10A976F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0xA96950", Offset = "0xA95D50", VA = "0x10A96950")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4F840", Offset = "0x4EC40")]
		private string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue)
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0xA96990", Offset = "0xA95D90", VA = "0x10A96990")]
		public string GetTag(string tag, bool searchFallbacks)
		{
			return null;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xA97170", Offset = "0xA96570", VA = "0x10A97170")]
		[FreeFunction]
		public bool SetPass(int pass)
		{
			return default(bool);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0xA96640", Offset = "0xA95A40", VA = "0x10A96640")]
		[FreeFunction]
		public void CopyPropertiesFromMaterial(Material mat)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xA96920", Offset = "0xA95D20", VA = "0x10A96920")]
		[FreeFunction]
		private string[] GetShaderKeywords()
		{
			return null;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xA971A0", Offset = "0xA965A0", VA = "0x10A971A0")]
		[FreeFunction]
		private void SetShaderKeywords(string[] names)
		{
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008C")]
		public string[] shaderKeywords
		{
			[Token(Token = "0x60001FF")]
			[Address(RVA = "0xA96920", Offset = "0xA95D20", VA = "0x10A96920")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000200")]
			[Address(RVA = "0xA971A0", Offset = "0xA965A0", VA = "0x10A971A0")]
			set
			{
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x6000201")]
		[Address(RVA = "0xA96610", Offset = "0xA95A10", VA = "0x10A96610")]
		public int ComputeCRC()
		{
			return 0;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000202")]
		[Address(RVA = "0xA96F10", Offset = "0xA96310", VA = "0x10A96F10")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4FD70", Offset = "0x4F170")]
		private void SetFloatImpl(int name, float value)
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000203")]
		[Address(RVA = "0xA96C90", Offset = "0xA96090", VA = "0x10A96C90")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4FE50", Offset = "0x4F250")]
		private void SetColorImpl(int name, Color value)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000204")]
		[Address(RVA = "0xA97070", Offset = "0xA96470", VA = "0x10A97070")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4FF10", Offset = "0x4F310")]
		private void SetMatrixImpl(int name, Matrix4x4 value)
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000205")]
		[Address(RVA = "0xA971D0", Offset = "0xA965D0", VA = "0x10A971D0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x500F0", Offset = "0x4F4F0")]
		private void SetTextureImpl(int name, Texture value)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000206")]
		[Address(RVA = "0xA96BF0", Offset = "0xA95FF0", VA = "0x10A96BF0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x50190", Offset = "0x4F590")]
		private void SetBufferImpl(int name, ComputeBuffer value)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xA968B0", Offset = "0xA95CB0", VA = "0x10A968B0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x50280", Offset = "0x4F680")]
		private float GetFloatImpl(int name)
		{
			return 0f;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xA96790", Offset = "0xA95B90", VA = "0x10A96790")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x50350", Offset = "0x4F750")]
		private Color GetColorImpl(int name)
		{
			return default(Color);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000209")]
		[Address(RVA = "0xA969F0", Offset = "0xA95DF0", VA = "0x10A969F0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x50410", Offset = "0x4F810")]
		private Texture GetTextureImpl(int name)
		{
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0xA96D50", Offset = "0xA96150", VA = "0x10A96D50")]
		[FreeFunction]
		private void SetFloatArrayImpl(int name, float[] values, int count)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xA97330", Offset = "0xA96730", VA = "0x10A97330")]
		[FreeFunction]
		private void SetVectorArrayImpl(int name, Vector4[] values, int count)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020C")]
		[Address(RVA = "0xA97230", Offset = "0xA96630", VA = "0x10A97230")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x505E0", Offset = "0x4F9E0")]
		private void SetTextureOffsetImpl(int name, Vector2 offset)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020D")]
		[Address(RVA = "0xA96E40", Offset = "0xA96240", VA = "0x10A96E40")]
		private void SetFloatArray(int name, float[] values, int count)
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020E")]
		[Address(RVA = "0xA97420", Offset = "0xA96820", VA = "0x10A97420")]
		private void SetVectorArray(int name, Vector4[] values, int count)
		{
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020F")]
		[Address(RVA = "0xA96F50", Offset = "0xA96350", VA = "0x10A96F50")]
		public void SetFloat(string name, float value)
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000210")]
		[Address(RVA = "0xA96F10", Offset = "0xA96310", VA = "0x10A96F10")]
		public void SetFloat(int nameID, float value)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000211")]
		[Address(RVA = "0xA96FA0", Offset = "0xA963A0", VA = "0x10A96FA0")]
		public void SetInt(string name, int value)
		{
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000212")]
		[Address(RVA = "0xA97000", Offset = "0xA96400", VA = "0x10A97000")]
		public void SetInt(int nameID, int value)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000213")]
		[Address(RVA = "0xA96D00", Offset = "0xA96100", VA = "0x10A96D00")]
		public void SetColor(string name, Color value)
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000214")]
		[Address(RVA = "0xA96CC0", Offset = "0xA960C0", VA = "0x10A96CC0")]
		public void SetColor(int nameID, Color value)
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000215")]
		[Address(RVA = "0xA96D00", Offset = "0xA96100", VA = "0x10A96D00")]
		public void SetVector(string name, Vector4 value)
		{
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000216")]
		[Address(RVA = "0xA96CC0", Offset = "0xA960C0", VA = "0x10A96CC0")]
		public void SetVector(int nameID, Vector4 value)
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000217")]
		[Address(RVA = "0xA97100", Offset = "0xA96500", VA = "0x10A97100")]
		public void SetMatrix(string name, Matrix4x4 value)
		{
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0xA970A0", Offset = "0xA964A0", VA = "0x10A970A0")]
		public void SetMatrix(int nameID, Matrix4x4 value)
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000219")]
		[Address(RVA = "0xA972F0", Offset = "0xA966F0", VA = "0x10A972F0")]
		public void SetTexture(string name, Texture value)
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021A")]
		[Address(RVA = "0xA971D0", Offset = "0xA965D0", VA = "0x10A971D0")]
		public void SetTexture(int nameID, Texture value)
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021B")]
		[Address(RVA = "0xA96C20", Offset = "0xA96020", VA = "0x10A96C20")]
		public void SetBuffer(string name, ComputeBuffer value)
		{
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021C")]
		[Address(RVA = "0xA96D90", Offset = "0xA96190", VA = "0x10A96D90")]
		public void SetFloatArray(int nameID, float[] values)
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021D")]
		[Address(RVA = "0xA97370", Offset = "0xA96770", VA = "0x10A97370")]
		public void SetVectorArray(int nameID, Vector4[] values)
		{
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x600021E")]
		[Address(RVA = "0xA968E0", Offset = "0xA95CE0", VA = "0x10A968E0")]
		public float GetFloat(string name)
		{
			return 0f;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x600021F")]
		[Address(RVA = "0xA968B0", Offset = "0xA95CB0", VA = "0x10A968B0")]
		public float GetFloat(int nameID)
		{
			return 0f;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x6000220")]
		[Address(RVA = "0xA96820", Offset = "0xA95C20", VA = "0x10A96820")]
		public Color GetColor(string name)
		{
			return default(Color);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x6000221")]
		[Address(RVA = "0xA967D0", Offset = "0xA95BD0", VA = "0x10A967D0")]
		public Color GetColor(int nameID)
		{
			return default(Color);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x6000222")]
		[Address(RVA = "0xA96A60", Offset = "0xA95E60", VA = "0x10A96A60")]
		public Vector4 GetVector(string name)
		{
			return default(Vector4);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x6000223")]
		[Address(RVA = "0xA96AE0", Offset = "0xA95EE0", VA = "0x10A96AE0")]
		public Vector4 GetVector(int nameID)
		{
			return default(Vector4);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000224")]
		[Address(RVA = "0xA96A20", Offset = "0xA95E20", VA = "0x10A96A20")]
		public Texture GetTexture(string name)
		{
			return null;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000225")]
		[Address(RVA = "0xA969F0", Offset = "0xA95DF0", VA = "0x10A969F0")]
		public Texture GetTexture(int nameID)
		{
			return null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000226")]
		[Address(RVA = "0xA972A0", Offset = "0xA966A0", VA = "0x10A972A0")]
		public void SetTextureOffset(string name, Vector2 value)
		{
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000227")]
		[Address(RVA = "0xA97260", Offset = "0xA96660", VA = "0x10A97260")]
		public void SetTextureOffset(int nameID, Vector2 value)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000228")]
		[Address(RVA = "0xA96C60", Offset = "0xA96060", VA = "0x10A96C60")]
		private void SetColorImpl_Injected(int name, ref Color value)
		{
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000229")]
		[Address(RVA = "0xA97040", Offset = "0xA96440", VA = "0x10A97040")]
		private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value)
		{
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022A")]
		[Address(RVA = "0xA96760", Offset = "0xA95B60", VA = "0x10A96760")]
		private void GetColorImpl_Injected(int name, out Color ret)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022B")]
		[Address(RVA = "0xA97200", Offset = "0xA96600", VA = "0x10A97200")]
		private void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset)
		{
		}
	}
}
