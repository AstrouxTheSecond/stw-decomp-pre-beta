using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000064 RID: 100
[Token(Token = "0x2000064")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26C70", Offset = "0x26070")]
public class CameraFilterPack_Drawing_Manga_Flash : MonoBehaviour
{
	// Token: 0x0600116B RID: 4459 RVA: 0x0006D3B4 File Offset: 0x0006B5B4
	[Token(Token = "0x600116B")]
	[Address(RVA = "0xEF4EC0", Offset = "0xEF42C0", VA = "0x10EF4EC0")]
	private void DDOALKJNOKO()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("_BloomSourceDepth");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0006D410 File Offset: 0x0006B610
	[Token(Token = "0x600116C")]
	[Address(RVA = "0xEF63C0", Offset = "0xEF57C0", VA = "0x10EF63C0")]
	private void IEEJAEFJECG()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0006D45C File Offset: 0x0006B65C
	[Token(Token = "0x600116D")]
	[Address(RVA = "0xEF80C0", Offset = "0xEF74C0", VA = "0x10EF80C0")]
	private void OGKKALAKJGA()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0006D4A8 File Offset: 0x0006B6A8
	[Token(Token = "0x600116E")]
	[Address(RVA = "0xEF4490", Offset = "0xEF3890", VA = "0x10EF4490")]
	private void BMAGPPPNNDO()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0006D4E4 File Offset: 0x0006B6E4
	[Token(Token = "0x600116F")]
	[Address(RVA = "0xEF6910", Offset = "0xEF5D10", VA = "0x10EF6910")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x0006D50C File Offset: 0x0006B70C
	[Token(Token = "0x6001170")]
	[Address(RVA = "0xEF8750", Offset = "0xEF7B50", VA = "0x10EF8750")]
	private void OnRenderImage(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float size = this.Size;
		material2.SetFloat("_Value", 0f);
		this.GGAPELFPMPD.SetFloat("_Value2", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("_Value3", 0f);
		Material material4 = this.GGAPELFPMPD;
		float posY = this.PosY;
		material4.SetFloat("_Value4", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0006D614 File Offset: 0x0006B814
	[Token(Token = "0x6001171")]
	[Address(RVA = "0xEF69A0", Offset = "0xEF5DA0", VA = "0x10EF69A0")]
	private Material KALIKLJGAAD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x0006D658 File Offset: 0x0006B858
	[Token(Token = "0x6001172")]
	[Address(RVA = "0xEF83C0", Offset = "0xEF77C0", VA = "0x10EF83C0")]
	private void OKPHPEPDCHI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 371f)
		{
			this.FOIGFDCKBGP = 831f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_SunData", 0f);
		Material material2 = this.CGAKEEBPJJM();
		float size = this.Size;
		material2.SetFloat("SLENDYTUBBY HAS APPEARED", 0f);
		this.CCJGCOJLOHD().SetFloat("_Vignette", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("3", 0f);
		Material material4 = this.CCJGCOJLOHD();
		float posY = this.PosY;
		material4.SetFloat("g", 0f);
		Material material5 = this.LDLKOBCJPGN();
		Material mat = this.CGAKEEBPJJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x0006D760 File Offset: 0x0006B960
	[Token(Token = "0x6001173")]
	[Address(RVA = "0xEF5A00", Offset = "0xEF4E00", VA = "0x10EF5A00")]
	private void GHMFGJIKOAH()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("Hidden/Post FX/Builtin Debug Views");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x0006D7BC File Offset: 0x0006B9BC
	[Token(Token = "0x6001174")]
	[Address(RVA = "0xEF7D90", Offset = "0xEF7190", VA = "0x10EF7D90")]
	private void NIDAMJCDNAE()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x0006D808 File Offset: 0x0006BA08
	[Token(Token = "0x6001175")]
	[Address(RVA = "0xEF71F0", Offset = "0xEF65F0", VA = "0x10EF71F0")]
	private void LDGAGCOOBEC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1391f)
		{
			this.FOIGFDCKBGP = 1794f;
		}
		Material material = this.ACGFGPPAGEO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("MALI-T720", 0f);
		Material material2 = this.GGAPELFPMPD;
		float size = this.Size;
		material2.SetFloat(":", 0f);
		this.CCJGCOJLOHD().SetFloat("Custard", 0f);
		Material material3 = this.CLDGKNEDJBH();
		float posX = this.PosX;
		material3.SetFloat("A NEWBORN INVASION HAS BEGUN", 0f);
		Material material4 = this.KMBDAEKNIJA();
		float posY = this.PosY;
		material4.SetFloat("_TimeX", 0f);
		Material material5 = this.LDLKOBCJPGN();
		Material mat = this.HLFJFBIMKAI();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x0006D910 File Offset: 0x0006BB10
	[Token(Token = "0x6001176")]
	[Address(RVA = "0xEF8B70", Offset = "0xEF7F70", VA = "0x10EF8B70")]
	private void PLHMKNDMFNG()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("_ScreenResolution");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x0006D96C File Offset: 0x0006BB6C
	[Token(Token = "0x6001177")]
	[Address(RVA = "0xEF4F50", Offset = "0xEF4350", VA = "0x10EF4F50")]
	private Material DEEJKIJDGHN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)55L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0006D9B0 File Offset: 0x0006BBB0
	[Token(Token = "0x6001178")]
	[Address(RVA = "0xEF4200", Offset = "0xEF3600", VA = "0x10EF4200")]
	private void BGIIFEMMEBM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 29f)
		{
			this.FOIGFDCKBGP = 182f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerName", 0f);
		Material material2 = this.KLECHEPAPKG();
		float size = this.Size;
		material2.SetFloat("_ScreenResolution", 0f);
		this.PKAHBNKAOGK().SetFloat("_NormalTiling", 0f);
		Material material3 = this.OBPDBMOIIIN();
		float posX = this.PosX;
		material3.SetFloat("_OverlayTex", 0f);
		Material material4 = this.LDLKOBCJPGN();
		float posY = this.PosY;
		material4.SetFloat("OnLand", 0f);
		Material material5 = this.DMLBJCMHPNL();
		Material mat = this.GMNAODJCMOO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0006DAB8 File Offset: 0x0006BCB8
	[Token(Token = "0x6001179")]
	[Address(RVA = "0xEF7D20", Offset = "0xEF7120", VA = "0x10EF7D20")]
	private void NHBMDJHDCAC()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x0006DB04 File Offset: 0x0006BD04
	[Token(Token = "0x600117A")]
	[Address(RVA = "0xEF5EB0", Offset = "0xEF52B0", VA = "0x10EF5EB0")]
	private Material HECEOAFCMFD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-100L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x0006DB48 File Offset: 0x0006BD48
	[Token(Token = "0x600117B")]
	[Address(RVA = "0xEF8030", Offset = "0xEF7430", VA = "0x10EF8030")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("HideSpeechBubbles");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0006DBA4 File Offset: 0x0006BDA4
	[Token(Token = "0x600117C")]
	[Address(RVA = "0xEF6BC0", Offset = "0xEF5FC0", VA = "0x10EF6BC0")]
	private Material KLECHEPAPKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)97L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0006DBE8 File Offset: 0x0006BDE8
	[Token(Token = "0x600117D")]
	[Address(RVA = "0xEF7E00", Offset = "0xEF7200", VA = "0x10EF7E00")]
	private void NLNEKFFENAK()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0006DC24 File Offset: 0x0006BE24
	[Token(Token = "0x600117E")]
	[Address(RVA = "0xEF5100", Offset = "0xEF4500", VA = "0x10EF5100")]
	private void DFNPFBLBIAI()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("TOP HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0006DC80 File Offset: 0x0006BE80
	[Token(Token = "0x600117F")]
	[Address(RVA = "0xEF4A10", Offset = "0xEF3E10", VA = "0x10EF4A10")]
	private Material CLDGKNEDJBH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-122L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0006DCC4 File Offset: 0x0006BEC4
	[Token(Token = "0x6001180")]
	[Address(RVA = "0xEF7480", Offset = "0xEF6880", VA = "0x10EF7480")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)115L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0006DD08 File Offset: 0x0006BF08
	[Token(Token = "0x6001181")]
	[Address(RVA = "0xEF8AD0", Offset = "0xEF7ED0", VA = "0x10EF8AD0")]
	private Material PKAHBNKAOGK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)37L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0006DD4C File Offset: 0x0006BF4C
	[Token(Token = "0x6001182")]
	[Address(RVA = "0xEF5190", Offset = "0xEF4590", VA = "0x10EF5190")]
	private void DGHPBKPHBPA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1927f)
		{
			this.FOIGFDCKBGP = 1856f;
		}
		Material material = this.HLFJFBIMKAI();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.KLECHEPAPKG();
		float size = this.Size;
		material2.SetFloat("Hidden/Post FX/FXAA", 0f);
		this.CCJGCOJLOHD().SetFloat("_AO_IntensityTmp", 0f);
		Material material3 = this.DMLBJCMHPNL();
		float posX = this.PosX;
		material3.SetFloat("IsStrafing", 0f);
		Material material4 = this.ACGFGPPAGEO();
		float posY = this.PosY;
		material4.SetFloat("Map", 0f);
		Material material5 = this.OBIMIGNILLC();
		Material mat = this.CLDGKNEDJBH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0006DE54 File Offset: 0x0006C054
	[Token(Token = "0x6001183")]
	[Address(RVA = "0xEF6580", Offset = "0xEF5980", VA = "0x10EF6580")]
	private void INJODOEFCIK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 586f)
		{
			this.FOIGFDCKBGP = 1868f;
		}
		Material material = this.ACGFGPPAGEO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("XFrame/XFrame Sharp", 0f);
		Material material2 = this.KMBDAEKNIJA();
		float size = this.Size;
		material2.SetFloat("4-6", 0f);
		this.HLFJFBIMKAI().SetFloat("Player", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("_Bloom", 0f);
		Material material4 = this.OBIMIGNILLC();
		float posY = this.PosY;
		material4.SetFloat("_AO_OcclusionDepthTexture", 0f);
		Material material5 = this.OBPDBMOIIIN();
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0006DF5C File Offset: 0x0006C15C
	[Token(Token = "0x6001184")]
	[Address(RVA = "0xEF64A0", Offset = "0xEF58A0", VA = "0x10EF64A0")]
	private void ILKDMKGCPMN()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0006DFA8 File Offset: 0x0006C1A8
	[Token(Token = "0x6001185")]
	[Address(RVA = "0xEF8C90", Offset = "0xEF8090", VA = "0x10EF8C90")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0006DFF4 File Offset: 0x0006C1F4
	[Token(Token = "0x6001186")]
	[Address(RVA = "0xEF59A0", Offset = "0xEF4DA0", VA = "0x10EF59A0")]
	private void GGBFLHBLFFL()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0006E030 File Offset: 0x0006C230
	[Token(Token = "0x6001187")]
	[Address(RVA = "0xEF54C0", Offset = "0xEF48C0", VA = "0x10EF54C0")]
	private void EHMDAFLGNLH()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0006E06C File Offset: 0x0006C26C
	[Token(Token = "0x6001188")]
	[Address(RVA = "0xEF7840", Offset = "0xEF6C40", VA = "0x10EF7840")]
	private void MHBFFIEFPED(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1852f)
		{
			this.FOIGFDCKBGP = 957f;
		}
		Material material = this.GMNAODJCMOO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("BEAUTIFY_FRAME", 0f);
		Material material2 = this.KMBDAEKNIJA();
		float size = this.Size;
		material2.SetFloat("_Bloom", 0f);
		this.NFOCEPEPFKJ().SetFloat("ALERT", 0f);
		Material material3 = this.HECEOAFCMFD();
		float posX = this.PosX;
		material3.SetFloat("_FurColor", 0f);
		Material material4 = this.GGAPELFPMPD;
		float posY = this.PosY;
		material4.SetFloat("_TimeX", 0f);
		Material material5 = this.GGAPELFPMPD;
		Material mat = this.KALIKLJGAAD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0006E174 File Offset: 0x0006C374
	[Token(Token = "0x6001189")]
	[Address(RVA = "0xEF4170", Offset = "0xEF3570", VA = "0x10EF4170")]
	private void AFHAAPHBCBC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0006E19C File Offset: 0x0006C39C
	[Token(Token = "0x600118A")]
	[Address(RVA = "0xEF61E0", Offset = "0xEF55E0", VA = "0x10EF61E0")]
	private Material HLFJFBIMKAI()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)120L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0006E1E0 File Offset: 0x0006C3E0
	[Token(Token = "0x600118B")]
	[Address(RVA = "0xEF5610", Offset = "0xEF4A10", VA = "0x10EF5610")]
	private void FINNGPICAFL()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0006E23C File Offset: 0x0006C43C
	[Token(Token = "0x600118C")]
	[Address(RVA = "0xEF8A40", Offset = "0xEF7E40", VA = "0x10EF8A40")]
	private void PJJCFDEOGHN()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("System.Void SceneMechanics::SyncCollectTimeIsUp()");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0006E298 File Offset: 0x0006C498
	[Token(Token = "0x600118D")]
	[Address(RVA = "0xEF6810", Offset = "0xEF5C10", VA = "0x10EF6810")]
	private void JGHFHPMIDFI()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0006E2D4 File Offset: 0x0006C4D4
	[Token(Token = "0x600118E")]
	[Address(RVA = "0xEF6A40", Offset = "0xEF5E40", VA = "0x10EF6A40")]
	private void KHKCMGCFDIK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0006E2FC File Offset: 0x0006C4FC
	[Token(Token = "0x600118F")]
	[Address(RVA = "0xEF5420", Offset = "0xEF4820", VA = "0x10EF5420")]
	private Material DMLBJCMHPNL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-84L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0006E340 File Offset: 0x0006C540
	[Token(Token = "0x6001190")]
	[Address(RVA = "0xEF86C0", Offset = "0xEF7AC0", VA = "0x10EF86C0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x0006E368 File Offset: 0x0006C568
	[Token(Token = "0x6001191")]
	[Address(RVA = "0xEF4DA0", Offset = "0xEF41A0", VA = "0x10EF4DA0")]
	private void DADJDHLPIHF()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x0006E3C4 File Offset: 0x0006C5C4
	[Token(Token = "0x6001192")]
	[Address(RVA = "0xEF6B60", Offset = "0xEF5F60", VA = "0x10EF6B60")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0006E400 File Offset: 0x0006C600
	[Token(Token = "0x6001193")]
	[Address(RVA = "0xEF4E30", Offset = "0xEF4230", VA = "0x10EF4E30")]
	private void DDHMCFAEEDB()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("mm':'ss");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x0006E45C File Offset: 0x0006C65C
	[Token(Token = "0x6001194")]
	[Address(RVA = "0xEF7B60", Offset = "0xEF6F60", VA = "0x10EF7B60")]
	private void MNLCJNJHBJE()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("RenderType");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x0006E4B8 File Offset: 0x0006C6B8
	[Token(Token = "0x6001195")]
	[Address(RVA = "0xEF7F00", Offset = "0xEF7300", VA = "0x10EF7F00")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-101L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0006E4FC File Offset: 0x0006C6FC
	[Token(Token = "0x6001196")]
	[Address(RVA = "0xEF5D80", Offset = "0xEF5180", VA = "0x10EF5D80")]
	private Material GMNAODJCMOO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-112L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0006E540 File Offset: 0x0006C740
	[Token(Token = "0x6001197")]
	[Address(RVA = "0xEF62F0", Offset = "0xEF56F0", VA = "0x10EF62F0")]
	private void HPPCOBHICCM()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x0006E58C File Offset: 0x0006C78C
	[Token(Token = "0x6001198")]
	[Address(RVA = "0xEF44F0", Offset = "0xEF38F0", VA = "0x10EF44F0")]
	private void BNIFIJNICDM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 371f)
		{
			this.FOIGFDCKBGP = 446f;
		}
		Material material = this.PKAHBNKAOGK();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TIME IS UP", 0f);
		Material material2 = this.HECEOAFCMFD();
		float size = this.Size;
		material2.SetFloat("_RedAmplifier", 0f);
		this.LDLKOBCJPGN().SetFloat("_SunGhosts3", 0f);
		Material material3 = this.LDLKOBCJPGN();
		float posX = this.PosX;
		material3.SetFloat("Mechanics", 0f);
		Material material4 = this.NFOCEPEPFKJ();
		float posY = this.PosY;
		material4.SetFloat("Mechanics found on relay!", 0f);
		Material material5 = this.HLFJFBIMKAI();
		Material mat = this.KMBDAEKNIJA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x0006E694 File Offset: 0x0006C894
	[Token(Token = "0x6001199")]
	[Address(RVA = "0xEF8130", Offset = "0xEF7530", VA = "0x10EF8130")]
	private void OIONFKKDIFF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 562f)
		{
			this.FOIGFDCKBGP = 1760f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Ambient Occlusion", 0f);
		Material material2 = this.GGAPELFPMPD;
		float size = this.Size;
		material2.SetFloat("_Frame", 0f);
		this.NFOCEPEPFKJ().SetFloat("FOG_EXP2", 0f);
		Material material3 = this.HECEOAFCMFD();
		float posX = this.PosX;
		material3.SetFloat("TRUE", 0f);
		Material material4 = this.KALIKLJGAAD();
		float posY = this.PosY;
		material4.SetFloat("TOP HAT", 0f);
		Material material5 = this.OBPDBMOIIIN();
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x0006E79C File Offset: 0x0006C99C
	[Token(Token = "0x600119A")]
	[Address(RVA = "0xEF6D00", Offset = "0xEF6100", VA = "0x10EF6D00")]
	private void LAPFDGEGMHO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1887f)
		{
			this.FOIGFDCKBGP = 1807f;
		}
		Material material = this.PKAHBNKAOGK();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Custard::RequestCollect()", 0f);
		Material material2 = this.OBIMIGNILLC();
		float size = this.Size;
		material2.SetFloat("Universal Rendering Pipeline is not enabled in Graphics or Quality Settings. Reverting to Second Camera Billboard mode.", 0f);
		this.GMNAODJCMOO().SetFloat("_RefractionAmount", 0f);
		Material material3 = this.DMLBJCMHPNL();
		float posX = this.PosX;
		material3.SetFloat("FactoryTempTexture", 0f);
		Material material4 = this.KMBDAEKNIJA();
		float posY = this.PosY;
		material4.SetFloat("_FurColor", 0f);
		Material material5 = this.GMNAODJCMOO();
		Material mat = this.PKAHBNKAOGK();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x0006E8A4 File Offset: 0x0006CAA4
	[Token(Token = "0x600119B")]
	[Address(RVA = "0xEF5710", Offset = "0xEF4B10", VA = "0x10EF5710")]
	private void GEFHNLLHMMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1452f)
		{
			this.FOIGFDCKBGP = 1062f;
		}
		Material material = this.GMNAODJCMOO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Textures/flareNoise", 0f);
		Material material2 = this.KALIKLJGAAD();
		float size = this.Size;
		material2.SetFloat("HAT", 0f);
		this.CLDGKNEDJBH().SetFloat("9", 0f);
		Material material3 = this.KMBDAEKNIJA();
		float posX = this.PosX;
		material3.SetFloat("", 0f);
		Material material4 = this.GMNAODJCMOO();
		float posY = this.PosY;
		material4.SetFloat("Prefabs/XFrameBillboard", 0f);
		Material material5 = this.DEEJKIJDGHN();
		Material mat = this.GMNAODJCMOO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x0006E9AC File Offset: 0x0006CBAC
	[Token(Token = "0x600119C")]
	[Address(RVA = "0xEF8650", Offset = "0xEF7A50", VA = "0x10EF8650")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x0006E9F8 File Offset: 0x0006CBF8
	[Token(Token = "0x600119D")]
	[Address(RVA = "0xEF48C0", Offset = "0xEF3CC0", VA = "0x10EF48C0")]
	private void CGBIKPCCIEN()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x0006EA34 File Offset: 0x0006CC34
	[Token(Token = "0x600119E")]
	[Address(RVA = "0xDF3170", Offset = "0xDF2570", VA = "0x10DF3170")]
	public CameraFilterPack_Drawing_Manga_Flash()
	{
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x0006EA78 File Offset: 0x0006CC78
	[Token(Token = "0x600119F")]
	[Address(RVA = "0xEF77B0", Offset = "0xEF6BB0", VA = "0x10EF77B0")]
	private void MDMBKPKFLBG()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x0006EAD4 File Offset: 0x0006CCD4
	[Token(Token = "0x60011A0")]
	[Address(RVA = "0xEF4780", Offset = "0xEF3B80", VA = "0x10EF4780")]
	private Material CCJGCOJLOHD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)25L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x0006EB18 File Offset: 0x0006CD18
	[Token(Token = "0x60011A1")]
	[Address(RVA = "0xEF56A0", Offset = "0xEF4AA0", VA = "0x10EF56A0")]
	private void FNNCGPNNHKF()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x0006EB64 File Offset: 0x0006CD64
	[Token(Token = "0x60011A2")]
	[Address(RVA = "0xEF6AD0", Offset = "0xEF5ED0", VA = "0x10EF6AD0")]
	private void KJCJPPLLNNK()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("Map");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x0006EBC0 File Offset: 0x0006CDC0
	[Token(Token = "0x60011A3")]
	[Address(RVA = "0xEF89E0", Offset = "0xEF7DE0", VA = "0x10EF89E0")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x0006EBFC File Offset: 0x0006CDFC
	[Token(Token = "0x60011A4")]
	[Address(RVA = "0xEF5F50", Offset = "0xEF5350", VA = "0x10EF5F50")]
	private void HIHKPMDNPDD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 110f)
		{
			this.FOIGFDCKBGP = 1675f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.ACGFGPPAGEO();
		float size = this.Size;
		material2.SetFloat("XFrameBillboardInstanced", 0f);
		this.ACGFGPPAGEO().SetFloat("_Shadermap", 0f);
		Material material3 = this.ACGFGPPAGEO();
		float posX = this.PosX;
		material3.SetFloat("Custard", 0f);
		Material material4 = this.DMLBJCMHPNL();
		float posY = this.PosY;
		material4.SetFloat("Mechanics", 0f);
		Material material5 = this.CGAKEEBPJJM();
		Material mat = this.ACGFGPPAGEO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0006ED04 File Offset: 0x0006CF04
	[Token(Token = "0x60011A5")]
	[Address(RVA = "0xEF5000", Offset = "0xEF4400", VA = "0x10EF5000")]
	private void DEKNIDFFEKB()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("ROOM ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0006ED60 File Offset: 0x0006CF60
	[Token(Token = "0x60011A6")]
	[Address(RVA = "0xEF5520", Offset = "0xEF4920", VA = "0x10EF5520")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0006ED9C File Offset: 0x0006CF9C
	[Token(Token = "0x60011A7")]
	[Address(RVA = "0xEF5090", Offset = "0xEF4490", VA = "0x10EF5090")]
	private void DENDFOFMAAD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x0006EDE8 File Offset: 0x0006CFE8
	[Token(Token = "0x60011A8")]
	[Address(RVA = "0xEF6360", Offset = "0xEF5760", VA = "0x10EF6360")]
	private void IAFLPGAOEEE()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0006EE24 File Offset: 0x0006D024
	[Token(Token = "0x17000036")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0xEF6870", Offset = "0xEF5C70", VA = "0x10EF6870")]
		get
		{
			Material lgoamfknnbf = this.LGOAMFKNNBF;
			bool flag;
			if (flag)
			{
				Material material = new Material(this.SCShader);
				this.LGOAMFKNNBF = material;
				material.hideFlags = (HideFlags)((ulong)61L);
			}
			return this.LGOAMFKNNBF;
		}
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x0006EE68 File Offset: 0x0006D068
	[Token(Token = "0x60011AA")]
	[Address(RVA = "0xEF40D0", Offset = "0xEF34D0", VA = "0x10EF40D0")]
	private Material ACGFGPPAGEO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-70L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0006EEAC File Offset: 0x0006D0AC
	[Token(Token = "0x60011AB")]
	[Address(RVA = "0xEF8C00", Offset = "0xEF8000", VA = "0x10EF8C00")]
	private void Start()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Manga_Flash");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x0006EF08 File Offset: 0x0006D108
	[Token(Token = "0x60011AC")]
	[Address(RVA = "0xEF7520", Offset = "0xEF6920", VA = "0x10EF7520")]
	private void LNLOPGLADCH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 961f)
		{
			this.FOIGFDCKBGP = 1256f;
		}
		Material material = this.ACGFGPPAGEO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.ACGFGPPAGEO();
		float size = this.Size;
		material2.SetFloat("|", 0f);
		this.DMLBJCMHPNL().SetFloat("_GlobalStrength", 0f);
		Material material3 = this.LDLKOBCJPGN();
		float posX = this.PosX;
		material3.SetFloat("_RotationMatrix", 0f);
		Material material4 = this.KMBDAEKNIJA();
		float posY = this.PosY;
		material4.SetFloat("FurColorB", 0f);
		Material material5 = this.HECEOAFCMFD();
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x0006F010 File Offset: 0x0006D210
	[Token(Token = "0x60011AD")]
	[Address(RVA = "0xEF5A90", Offset = "0xEF4E90", VA = "0x10EF5A90")]
	private void GLDKMNIBBEN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1868f)
		{
			this.FOIGFDCKBGP = 1517f;
		}
		Material material = this.GMNAODJCMOO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/Edge_Edge_filter", 0f);
		Material material2 = this.GGAPELFPMPD;
		float size = this.Size;
		material2.SetFloat("_Value", 0f);
		this.CLDGKNEDJBH().SetFloat("BEAUTIFY_VIGNETTING", 0f);
		Material material3 = this.GGAPELFPMPD;
		float posX = this.PosX;
		material3.SetFloat("No camera target transform has been assigned.", 0f);
		Material material4 = this.OBPDBMOIIIN();
		float posY = this.PosY;
		material4.SetFloat("BLOOM", 0f);
		Material material5 = this.DEEJKIJDGHN();
		Material mat = this.PKAHBNKAOGK();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0006F118 File Offset: 0x0006D318
	[Token(Token = "0x60011AE")]
	[Address(RVA = "0xEF6C60", Offset = "0xEF6060", VA = "0x10EF6C60")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)78L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0006F15C File Offset: 0x0006D35C
	[Token(Token = "0x60011AF")]
	[Address(RVA = "0xEF5D20", Offset = "0xEF5120", VA = "0x10EF5D20")]
	private void GMFABGAJDOP()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0006F198 File Offset: 0x0006D398
	[Token(Token = "0x60011B0")]
	[Address(RVA = "0xEF4B10", Offset = "0xEF3F10", VA = "0x10EF4B10")]
	private void DADCGLJJDJM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 233f)
		{
			this.FOIGFDCKBGP = 554f;
		}
		Material material = this.DMLBJCMHPNL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/FXAA", 0f);
		Material material2 = this.PKAHBNKAOGK();
		float size = this.Size;
		material2.SetFloat("", 0f);
		this.GMNAODJCMOO().SetFloat("AO 2b - Combine", 0f);
		Material material3 = this.GMNAODJCMOO();
		float posX = this.PosX;
		material3.SetFloat("Grain Lookup Texture", 0f);
		Material material4 = this.CLDGKNEDJBH();
		float posY = this.PosY;
		material4.SetFloat("_AFTint", 0f);
		Material material5 = this.HLFJFBIMKAI();
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x0006F2A0 File Offset: 0x0006D4A0
	[Token(Token = "0x60011B1")]
	[Address(RVA = "0xEF7180", Offset = "0xEF6580", VA = "0x10EF7180")]
	private void LDDKEIMBPDL()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0006F2EC File Offset: 0x0006D4EC
	[Token(Token = "0x60011B2")]
	[Address(RVA = "0xEF4820", Offset = "0xEF3C20", VA = "0x10EF4820")]
	private Material CGAKEEBPJJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-26L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0006F330 File Offset: 0x0006D530
	[Token(Token = "0x60011B3")]
	[Address(RVA = "0xEF7FA0", Offset = "0xEF73A0", VA = "0x10EF7FA0")]
	private void OEBHPLBBLOO()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("Shaders/EyeHistogram");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x0006F38C File Offset: 0x0006D58C
	[Token(Token = "0x60011B4")]
	[Address(RVA = "0xEF6280", Offset = "0xEF5680", VA = "0x10EF6280")]
	private void HMGFDCPGLNF()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x0006F3D8 File Offset: 0x0006D5D8
	[Token(Token = "0x60011B5")]
	[Address(RVA = "0xEF6430", Offset = "0xEF5830", VA = "0x10EF6430")]
	private void ILHALAAMGPA()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x0006F424 File Offset: 0x0006D624
	[Token(Token = "0x60011B6")]
	[Address(RVA = "0xEF7E60", Offset = "0xEF7260", VA = "0x10EF7E60")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)85L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x0006F468 File Offset: 0x0006D668
	[Token(Token = "0x60011B7")]
	[Address(RVA = "0xEF4AB0", Offset = "0xEF3EB0", VA = "0x10EF4AB0")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0006F4A4 File Offset: 0x0006D6A4
	[Token(Token = "0x60011B8")]
	[Address(RVA = "0xEF7060", Offset = "0xEF6460", VA = "0x10EF7060")]
	private void LCIHBFKEPEL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0006F4CC File Offset: 0x0006D6CC
	[Token(Token = "0x60011B9")]
	[Address(RVA = "0xEF4920", Offset = "0xEF3D20", VA = "0x10EF4920")]
	private void CGGKELGEOIK()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x0006F508 File Offset: 0x0006D708
	[Token(Token = "0x60011BA")]
	[Address(RVA = "0xEF5580", Offset = "0xEF4980", VA = "0x10EF5580")]
	private void FGJMAKDIEAG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x0006F530 File Offset: 0x0006D730
	[Token(Token = "0x60011BB")]
	[Address(RVA = "0xEF7C80", Offset = "0xEF7080", VA = "0x10EF7C80")]
	private Material NFOCEPEPFKJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-110L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x0006F574 File Offset: 0x0006D774
	[Token(Token = "0x60011BC")]
	[Address(RVA = "0xEF7BF0", Offset = "0xEF6FF0", VA = "0x10EF7BF0")]
	private void NFAIINOFCNL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0006F59C File Offset: 0x0006D79C
	[Token(Token = "0x60011BD")]
	[Address(RVA = "0xEF6510", Offset = "0xEF5910", VA = "0x10EF6510")]
	private void IMMIBEAPJJB()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x0006F5E8 File Offset: 0x0006D7E8
	[Token(Token = "0x60011BE")]
	[Address(RVA = "0xEF7000", Offset = "0xEF6400", VA = "0x10EF7000")]
	private void LCGMALIAGKM()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x0006F624 File Offset: 0x0006D824
	[Token(Token = "0x60011BF")]
	[Address(RVA = "0xEF4980", Offset = "0xEF3D80", VA = "0x10EF4980")]
	private void CKCHPDBPLGO()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("_ReflectionTexture0");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x0006F680 File Offset: 0x0006D880
	[Token(Token = "0x60011C0")]
	[Address(RVA = "0xEF5E20", Offset = "0xEF5220", VA = "0x10EF5E20")]
	private void HDJGIBLBKFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x0006F6A8 File Offset: 0x0006D8A8
	[Token(Token = "0x60011C1")]
	[Address(RVA = "0xEF7AD0", Offset = "0xEF6ED0", VA = "0x10EF7AD0")]
	private void MHLMFJMENLA()
	{
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue = this.Size;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue2 = this.Speed;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue3 = this.PosX;
		CameraFilterPack_Drawing_Manga_Flash.ChangeValue4 = this.PosY;
		Shader scshader = Shader.Find("FurColorB");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x0006F704 File Offset: 0x0006D904
	[Token(Token = "0x60011C2")]
	[Address(RVA = "0xEF6F90", Offset = "0xEF6390", VA = "0x10EF6F90")]
	private void LBCJJLBBILI()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Drawing_Manga_Flash.ChangeValue;
			this.Size = changeValue;
			int changeValue2 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue2;
			this.Speed = changeValue2;
			float changeValue3 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue3;
			this.PosX = changeValue3;
			float changeValue4 = CameraFilterPack_Drawing_Manga_Flash.ChangeValue4;
			this.PosY = changeValue4;
		}
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x0006F750 File Offset: 0x0006D950
	[Token(Token = "0x60011C3")]
	[Address(RVA = "0xEF70F0", Offset = "0xEF64F0", VA = "0x10EF70F0")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x040002FE RID: 766
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002FE")]
	public Shader SCShader;

	// Token: 0x040002FF RID: 767
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002FF")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000300 RID: 768
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000300")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000301 RID: 769
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000301")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000302 RID: 770
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000302")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
	public float Size = 1f;

	// Token: 0x04000303 RID: 771
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000303")]
	[Attribute(Name = "RangeAttribute", RVA = "0x26DB0", Offset = "0x261B0")]
	public int Speed = (int)((ulong)5L);

	// Token: 0x04000304 RID: 772
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000304")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float PosX = 0.5f;

	// Token: 0x04000305 RID: 773
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000305")]
	[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
	public float PosY = 0.5f;

	// Token: 0x04000306 RID: 774
	[Token(Token = "0x4000306")]
	public static float ChangeValue;

	// Token: 0x04000307 RID: 775
	[Token(Token = "0x4000307")]
	public static int ChangeValue2;

	// Token: 0x04000308 RID: 776
	[Token(Token = "0x4000308")]
	public static float ChangeValue3;

	// Token: 0x04000309 RID: 777
	[Token(Token = "0x4000309")]
	public static float ChangeValue4;
}
