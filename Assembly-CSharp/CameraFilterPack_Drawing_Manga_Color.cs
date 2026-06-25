using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000063 RID: 99
[Token(Token = "0x2000063")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x26BF0", Offset = "0x25FF0")]
public class CameraFilterPack_Drawing_Manga_Color : MonoBehaviour
{
	// Token: 0x060010E0 RID: 4320 RVA: 0x0006B1B8 File Offset: 0x000693B8
	[Token(Token = "0x60010E0")]
	[Address(RVA = "0xEEE930", Offset = "0xEEDD30", VA = "0x10EEE930")]
	private Material BKCPFGKFNGH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-88L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x0006B1FC File Offset: 0x000693FC
	[Token(Token = "0x60010E1")]
	[Address(RVA = "0xEF1730", Offset = "0xEF0B30", VA = "0x10EF1730")]
	private void MAGPKFFAJBH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x0006B220 File Offset: 0x00069420
	[Token(Token = "0x60010E2")]
	[Address(RVA = "0xEF10D0", Offset = "0xEF04D0", VA = "0x10EF10D0")]
	private void KIIJGKFPFOD()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Custards");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x0006B25C File Offset: 0x0006945C
	[Token(Token = "0x60010E3")]
	[Address(RVA = "0xEF16E0", Offset = "0xEF0AE0", VA = "0x10EF16E0")]
	private void LNELGMMGGKB()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0006B280 File Offset: 0x00069480
	[Token(Token = "0x60010E4")]
	[Address(RVA = "0xEF0860", Offset = "0xEEFC60", VA = "0x10EF0860")]
	private void JDHODOOGJOP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1231f)
		{
			this.FOIGFDCKBGP = 1082f;
		}
		Material material = this.DHFLGLJFIMG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_DofExclusionTexture", 0f);
		Material material2 = this.KMFMAPAGLHB();
		float dotSize = this.DotSize;
		material2.SetFloat("\n\nRecommended Players: ", 0f);
		Material mat = this.KMBDAEKNIJA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x0006B324 File Offset: 0x00069524
	[Token(Token = "0x60010E5")]
	[Address(RVA = "0xEF2590", Offset = "0xEF1990", VA = "0x10EF2590")]
	private void OFJLDPHPAGE()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0006B360 File Offset: 0x00069560
	[Token(Token = "0x60010E6")]
	[Address(RVA = "0xEEF330", Offset = "0xEEE730", VA = "0x10EEF330")]
	private void EDGPGGLMHAP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0006B384 File Offset: 0x00069584
	[Token(Token = "0x60010E7")]
	[Address(RVA = "0xEEEF60", Offset = "0xEEE360", VA = "0x10EEEF60")]
	private void COMFEIHJONN()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0006B39C File Offset: 0x0006959C
	[Token(Token = "0x60010E8")]
	[Address(RVA = "0xEEFA40", Offset = "0xEEEE40", VA = "0x10EEFA40")]
	private void GFDIBAFAFNA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0006B3C4 File Offset: 0x000695C4
	[Token(Token = "0x60010E9")]
	[Address(RVA = "0xEEF380", Offset = "0xEEE780", VA = "0x10EEF380")]
	private void EHGADHDKFEB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0006B3EC File Offset: 0x000695EC
	[Token(Token = "0x60010EA")]
	[Address(RVA = "0xEF1F70", Offset = "0xEF1370", VA = "0x10EF1F70")]
	private void NFJDDLDJAFA()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0006B404 File Offset: 0x00069604
	[Token(Token = "0x60010EB")]
	[Address(RVA = "0xEEEE00", Offset = "0xEEE200", VA = "0x10EEEE00")]
	private void CHOPPNODJHP()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0006B41C File Offset: 0x0006961C
	[Token(Token = "0x60010EC")]
	[Address(RVA = "0xEF1230", Offset = "0xEF0630", VA = "0x10EF1230")]
	private Material KMBDAEKNIJA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-43L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0006B460 File Offset: 0x00069660
	[Token(Token = "0x60010ED")]
	[Address(RVA = "0xEF0360", Offset = "0xEEF760", VA = "0x10EF0360")]
	private void IHIAAAJPOHO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x0006B488 File Offset: 0x00069688
	[Token(Token = "0x60010EE")]
	[Address(RVA = "0xEEEE80", Offset = "0xEEE280", VA = "0x10EEEE80")]
	private void CNCCPDNPCMA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x0006B4AC File Offset: 0x000696AC
	[Token(Token = "0x60010EF")]
	[Address(RVA = "0xEEF4B0", Offset = "0xEEE8B0", VA = "0x10EEF4B0")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x0006B4D4 File Offset: 0x000696D4
	[Token(Token = "0x60010F0")]
	[Address(RVA = "0xEF3180", Offset = "0xEF2580", VA = "0x10EF3180")]
	public CameraFilterPack_Drawing_Manga_Color()
	{
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0006B4F8 File Offset: 0x000696F8
	[Token(Token = "0x60010F1")]
	[Address(RVA = "0xEF1780", Offset = "0xEF0B80", VA = "0x10EF1780")]
	private void MBDHMFLGMNG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Result");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0006B534 File Offset: 0x00069734
	[Token(Token = "0x60010F2")]
	[Address(RVA = "0xEEFFC0", Offset = "0xEEF3C0", VA = "0x10EEFFC0")]
	private void HKIMNJMJPFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0006B55C File Offset: 0x0006975C
	[Token(Token = "0x60010F3")]
	[Address(RVA = "0xEF1370", Offset = "0xEF0770", VA = "0x10EF1370")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0006B584 File Offset: 0x00069784
	[Token(Token = "0x60010F4")]
	[Address(RVA = "0xEEFE90", Offset = "0xEEF290", VA = "0x10EEFE90")]
	private void HEGMLIOLPJC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0006B5AC File Offset: 0x000697AC
	[Token(Token = "0x60010F5")]
	[Address(RVA = "0xEF1FB0", Offset = "0xEF13B0", VA = "0x10EF1FB0")]
	private void NFKADFJKGJO()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0006B5E8 File Offset: 0x000697E8
	[Token(Token = "0x60010F6")]
	[Address(RVA = "0xEF2EE0", Offset = "0xEF22E0", VA = "0x10EF2EE0")]
	private void PKFKAPCGLNJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 891f)
		{
			this.FOIGFDCKBGP = 621f;
		}
		Material material = this.CEECHNGFLPD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionTexture4", 0f);
		Material material2 = this.DHFLGLJFIMG();
		float dotSize = this.DotSize;
		material2.SetFloat("System.Void Actor::SyncScream()", 0f);
		Material mat = this.BKCPFGKFNGH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0006B68C File Offset: 0x0006988C
	[Token(Token = "0x60010F7")]
	[Address(RVA = "0xEF2390", Offset = "0xEF1790", VA = "0x10EF2390")]
	private void NPLNKPGIGII()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0006B6C8 File Offset: 0x000698C8
	[Token(Token = "0x60010F8")]
	[Address(RVA = "0xEF0D30", Offset = "0xEF0130", VA = "0x10EF0D30")]
	private void JOPBMPGACEJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 815f)
		{
			this.FOIGFDCKBGP = 559f;
		}
		Material material = this.ICJFAJJGHEG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Mechanics", 0f);
		Material material2 = this.KMBDAEKNIJA();
		float dotSize = this.DotSize;
		material2.SetFloat("Username", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)-45L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x0006B798 File Offset: 0x00069998
	[Token(Token = "0x60010F9")]
	[Address(RVA = "0xEF21D0", Offset = "0xEF15D0", VA = "0x10EF21D0")]
	private void NLDOOKGEPMN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 25f)
		{
			this.FOIGFDCKBGP = 1910f;
		}
		Material material = this.LDLKOBCJPGN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("0", 0f);
		Material material2 = this.AKLJJOPPCAL();
		float dotSize = this.DotSize;
		material2.SetFloat("CameraFilterPack_Blizzard1", 0f);
		Material mat = this.JEHBEOJFPLN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0006B83C File Offset: 0x00069A3C
	[Token(Token = "0x60010FA")]
	[Address(RVA = "0xEF2530", Offset = "0xEF1930", VA = "0x10EF2530")]
	private void OFEEACNPCAJ()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_DotSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x0006B878 File Offset: 0x00069A78
	[Token(Token = "0x60010FB")]
	[Address(RVA = "0xEF2980", Offset = "0xEF1D80", VA = "0x10EF2980")]
	private void OLBOLKOILIL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Color_Sepia");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0006B8B4 File Offset: 0x00069AB4
	[Token(Token = "0x60010FC")]
	[Address(RVA = "0xEF12D0", Offset = "0xEF06D0", VA = "0x10EF12D0")]
	private Material KMFMAPAGLHB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-8L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0006B8F8 File Offset: 0x00069AF8
	[Token(Token = "0x60010FD")]
	[Address(RVA = "0xEF0B00", Offset = "0xEEFF00", VA = "0x10EF0B00")]
	private void JHJLAHPJJDF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0006B91C File Offset: 0x00069B1C
	[Token(Token = "0x60010FE")]
	[Address(RVA = "0xEF2070", Offset = "0xEF1470", VA = "0x10EF2070")]
	private void NHLFMFDIDDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 178f)
		{
			this.FOIGFDCKBGP = 1006f;
		}
		Material material = this.KMBDAEKNIJA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_FoamTiling", 0f);
		Material material2 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material2.SetFloat("Jump", 0f);
		Material mat = this.ICJFAJJGHEG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x0006B9C0 File Offset: 0x00069BC0
	[Token(Token = "0x60010FF")]
	[Address(RVA = "0xEF05A0", Offset = "0xEEF9A0", VA = "0x10EF05A0")]
	private void IMMIBEAPJJB()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0006B9E4 File Offset: 0x00069BE4
	[Token(Token = "0x6001100")]
	[Address(RVA = "0xEEF070", Offset = "0xEEE470", VA = "0x10EEF070")]
	private void DDHMCFAEEDB()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("System.Void Actor::RequestExpression(System.Int32,System.Int32)");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0006BA20 File Offset: 0x00069C20
	[Token(Token = "0x6001101")]
	[Address(RVA = "0xEF0B50", Offset = "0xEEFF50", VA = "0x10EF0B50")]
	private Material JIGMAEPKJIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-82L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0006BA64 File Offset: 0x00069C64
	[Token(Token = "0x6001102")]
	[Address(RVA = "0xEF1130", Offset = "0xEF0530", VA = "0x10EF1130")]
	private void KJJHBPAKNNJ()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0006BA7C File Offset: 0x00069C7C
	[Token(Token = "0x6001103")]
	[Address(RVA = "0xEEE5E0", Offset = "0xEED9E0", VA = "0x10EEE5E0")]
	private void ADODIGLCOAF()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0006BA94 File Offset: 0x00069C94
	[Token(Token = "0x6001104")]
	[Address(RVA = "0xEF11D0", Offset = "0xEF05D0", VA = "0x10EF11D0")]
	private void KKLPECEBEJC()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("MILITARY");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0006BAD0 File Offset: 0x00069CD0
	[Token(Token = "0x6001105")]
	[Address(RVA = "0xEEF5A0", Offset = "0xEEE9A0", VA = "0x10EEF5A0")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("TOP HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0006BB0C File Offset: 0x00069D0C
	[Token(Token = "0x6001106")]
	[Address(RVA = "0xEEE880", Offset = "0xEEDC80", VA = "0x10EEE880")]
	private void BEJOBANBGGO()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Location");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0006BB48 File Offset: 0x00069D48
	[Token(Token = "0x6001107")]
	[Address(RVA = "0xEF2490", Offset = "0xEF1890", VA = "0x10EF2490")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-111L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x0006BB8C File Offset: 0x00069D8C
	[Token(Token = "0x6001108")]
	[Address(RVA = "0xEEF110", Offset = "0xEEE510", VA = "0x10EEF110")]
	private Material DHFLGLJFIMG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)92L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x0006BBD0 File Offset: 0x00069DD0
	[Token(Token = "0x6001109")]
	[Address(RVA = "0xEEF2A0", Offset = "0xEEE6A0", VA = "0x10EEF2A0")]
	private void EBFJIDEAONJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x0006BBF8 File Offset: 0x00069DF8
	[Token(Token = "0x600110A")]
	[Address(RVA = "0xEEED10", Offset = "0xEEE110", VA = "0x10EEED10")]
	private Material CFBGIPOJFGF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)105L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x0006BC3C File Offset: 0x00069E3C
	[Token(Token = "0x600110B")]
	[Address(RVA = "0xEEF210", Offset = "0xEEE610", VA = "0x10EEF210")]
	private void EALCKCJAGAP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0006BC60 File Offset: 0x00069E60
	[Token(Token = "0x600110C")]
	[Address(RVA = "0xEF30D0", Offset = "0xEF24D0", VA = "0x10EF30D0")]
	private void Start()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Manga_Color");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0006BC9C File Offset: 0x00069E9C
	[Token(Token = "0x600110D")]
	[Address(RVA = "0xEF2C10", Offset = "0xEF2010", VA = "0x10EF2C10")]
	private void PBMHAHCNLLF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0006BCC4 File Offset: 0x00069EC4
	[Token(Token = "0x600110E")]
	[Address(RVA = "0xEF2330", Offset = "0xEF1730", VA = "0x10EF2330")]
	private void NODANKANOMM()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0006BD00 File Offset: 0x00069F00
	[Token(Token = "0x600110F")]
	[Address(RVA = "0xEF0050", Offset = "0xEEF450", VA = "0x10EF0050")]
	private void HNCMOFPKNPO()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("PlayerData");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x0006BD3C File Offset: 0x00069F3C
	[Token(Token = "0x6001110")]
	[Address(RVA = "0xEF05F0", Offset = "0xEEF9F0", VA = "0x10EF05F0")]
	private void INAIBEHDADM()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x0006BD60 File Offset: 0x00069F60
	[Token(Token = "0x6001111")]
	[Address(RVA = "0xEEFB30", Offset = "0xEEEF30", VA = "0x10EEFB30")]
	private void GLFNGEBHBFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0006BD88 File Offset: 0x00069F88
	[Token(Token = "0x6001112")]
	[Address(RVA = "0xEEF260", Offset = "0xEEE660", VA = "0x10EEF260")]
	private void EBEAPDACDMH()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0006BDA0 File Offset: 0x00069FA0
	[Token(Token = "0x6001113")]
	[Address(RVA = "0xEF07A0", Offset = "0xEEFBA0", VA = "0x10EF07A0")]
	private void IPKJFKBKCFB()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("|0");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0006BDDC File Offset: 0x00069FDC
	[Token(Token = "0x6001114")]
	[Address(RVA = "0xEF2CE0", Offset = "0xEF20E0", VA = "0x10EF2CE0")]
	private void PDNGLFHGPEM()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0006BDF4 File Offset: 0x00069FF4
	[Token(Token = "0x6001115")]
	[Address(RVA = "0xEF0280", Offset = "0xEEF680", VA = "0x10EF0280")]
	private void IFKACGOKHNF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x0006BE18 File Offset: 0x0006A018
	[Token(Token = "0x6001116")]
	[Address(RVA = "0xEEFF20", Offset = "0xEEF320", VA = "0x10EEFF20")]
	private void HJANPCBJBOJ()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0006BE3C File Offset: 0x0006A03C
	[Token(Token = "0x6001117")]
	[Address(RVA = "0xEEFAD0", Offset = "0xEEEED0", VA = "0x10EEFAD0")]
	private void GHMFGJIKOAH()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Menu");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x0006BE78 File Offset: 0x0006A078
	[Token(Token = "0x6001118")]
	[Address(RVA = "0xEF0550", Offset = "0xEEF950", VA = "0x10EF0550")]
	private void ILPGCIGJFCD()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x0006BE9C File Offset: 0x0006A09C
	[Token(Token = "0x6001119")]
	[Address(RVA = "0xEEF0D0", Offset = "0xEEE4D0", VA = "0x10EEF0D0")]
	private void DFPBAHIHIAG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x0006BEB4 File Offset: 0x0006A0B4
	[Token(Token = "0x600111A")]
	[Address(RVA = "0xEF17E0", Offset = "0xEF0BE0", VA = "0x10EF17E0")]
	private void MEOFHKFOAEA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x0006BED8 File Offset: 0x0006A0D8
	[Token(Token = "0x600111B")]
	[Address(RVA = "0xEF1F20", Offset = "0xEF1320", VA = "0x10EF1F20")]
	private void NFDNNNPEEJJ()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0006BEFC File Offset: 0x0006A0FC
	[Token(Token = "0x600111C")]
	[Address(RVA = "0xEEEE40", Offset = "0xEEE240", VA = "0x10EEEE40")]
	private void CMDFKNAJFFM()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x0006BF14 File Offset: 0x0006A114
	[Token(Token = "0x600111D")]
	[Address(RVA = "0xEEFF70", Offset = "0xEEF370", VA = "0x10EEFF70")]
	private void HJAODGHIBCA()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x0006BF38 File Offset: 0x0006A138
	[Token(Token = "0x600111E")]
	[Address(RVA = "0xEF15A0", Offset = "0xEF09A0", VA = "0x10EF15A0")]
	private void LGKJJCANIMC()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("*");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x0006BF74 File Offset: 0x0006A174
	[Token(Token = "0x600111F")]
	[Address(RVA = "0xEF2D80", Offset = "0xEF2180", VA = "0x10EF2D80")]
	private Material PGMHNAFOBOD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)28L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x0006BFB8 File Offset: 0x0006A1B8
	[Token(Token = "0x6001120")]
	[Address(RVA = "0xEF25F0", Offset = "0xEF19F0", VA = "0x10EF25F0")]
	private void OIJALBOIPIP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x0006BFDC File Offset: 0x0006A1DC
	[Token(Token = "0x6001121")]
	[Address(RVA = "0xEEF1B0", Offset = "0xEEE5B0", VA = "0x10EEF1B0")]
	private void DPBNPLIMMHG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_SunHalo");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0006C018 File Offset: 0x0006A218
	[Token(Token = "0x6001122")]
	[Address(RVA = "0xEF09C0", Offset = "0xEEFDC0", VA = "0x10EF09C0")]
	private Material JEHBEOJFPLN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)17L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0006C05C File Offset: 0x0006A25C
	[Token(Token = "0x6001123")]
	[Address(RVA = "0xEEEBD0", Offset = "0xEEDFD0", VA = "0x10EEEBD0")]
	private Material CBCJCHFHHFC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x0006C0A0 File Offset: 0x0006A2A0
	[Token(Token = "0x6001124")]
	[Address(RVA = "0xEF1830", Offset = "0xEF0C30", VA = "0x10EF1830")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 374f)
		{
			this.FOIGFDCKBGP = 1030f;
		}
		Material material = this.OBPDBMOIIIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_CompareTex", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material2 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material2;
			material2.hideFlags = (HideFlags)((ulong)78L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float dotSize = this.DotSize;
		lgoamfknnbf2.SetFloat("Command RequestAttack called on client.", 0f);
		Material mat = this.CEECHNGFLPD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x0006C170 File Offset: 0x0006A370
	[Token(Token = "0x6001125")]
	[Address(RVA = "0xEF0C90", Offset = "0xEF0090", VA = "0x10EF0C90")]
	private Material JOFMDDODFIA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)26L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0006C1B4 File Offset: 0x0006A3B4
	[Token(Token = "0x6001126")]
	[Address(RVA = "0xEF23F0", Offset = "0xEF17F0", VA = "0x10EF23F0")]
	private Material OAMFFKGFFIE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-86L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x0006C1F8 File Offset: 0x0006A3F8
	[Token(Token = "0x6001127")]
	[Address(RVA = "0xEF1AC0", Offset = "0xEF0EC0", VA = "0x10EF1AC0")]
	private void MOGCBLLCFGN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 888f)
		{
			this.FOIGFDCKBGP = 879f;
		}
		Material material = this.OAMFFKGFFIE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("No camera controller reference has been assigned to this script.", 0f);
		Material material2 = this.JOFMDDODFIA();
		float dotSize = this.DotSize;
		material2.SetFloat("9", 0f);
		Material mat = this.LDLKOBCJPGN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0006C29C File Offset: 0x0006A49C
	[Token(Token = "0x6001128")]
	[Address(RVA = "0xEEE8E0", Offset = "0xEEDCE0", VA = "0x10EEE8E0")]
	private void BILKOALCJOL()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0006C2C0 File Offset: 0x0006A4C0
	[Token(Token = "0x6001129")]
	[Address(RVA = "0xEEE620", Offset = "0xEEDA20", VA = "0x10EEE620")]
	private void AHLDGJKGJIM()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Value4");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0006C2FC File Offset: 0x0006A4FC
	[Token(Token = "0x600112A")]
	[Address(RVA = "0xEEEED0", Offset = "0xEEE2D0", VA = "0x10EEEED0")]
	private void COLABIKLPFF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0006C324 File Offset: 0x0006A524
	[Token(Token = "0x600112B")]
	[Address(RVA = "0xEEF650", Offset = "0xEEEA50", VA = "0x10EEF650")]
	private void FJFCFPLLHHK()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0006C360 File Offset: 0x0006A560
	[Token(Token = "0x600112C")]
	[Address(RVA = "0xEEF850", Offset = "0xEEEC50", VA = "0x10EEF850")]
	private void FPIEJLMBANE()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0006C378 File Offset: 0x0006A578
	[Token(Token = "0x600112D")]
	[Address(RVA = "0xEF2640", Offset = "0xEF1A40", VA = "0x10EF2640")]
	private void OJONDKGLAAP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 740f)
		{
			this.FOIGFDCKBGP = 1224f;
		}
		Material material = this.AKLJJOPPCAL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void Actor::RequestMovement(UnityEngine.Vector3,System.Int32)", 0f);
		Material material2 = this.CEECHNGFLPD();
		float dotSize = this.DotSize;
		material2.SetFloat("OnLand", 0f);
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material3 = new Material(this.SCShader);
			this.LGOAMFKNNBF = material3;
			material3.hideFlags = (HideFlags)((ulong)105L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, lgoamfknnbf2);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0006C448 File Offset: 0x0006A648
	[Token(Token = "0x600112E")]
	[Address(RVA = "0xEF3040", Offset = "0xEF2440", VA = "0x10EF3040")]
	private void PKMJIKHKDKP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0006C470 File Offset: 0x0006A670
	[Token(Token = "0x600112F")]
	[Address(RVA = "0xEEE680", Offset = "0xEEDA80", VA = "0x10EEE680")]
	private Material AKLJJOPPCAL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)99L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x0006C4B4 File Offset: 0x0006A6B4
	[Token(Token = "0x6001130")]
	[Address(RVA = "0xEF3130", Offset = "0xEF2530", VA = "0x10EF3130")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0006C4D8 File Offset: 0x0006A6D8
	[Token(Token = "0x6001131")]
	[Address(RVA = "0xEF1440", Offset = "0xEF0840", VA = "0x10EF1440")]
	private void LBGJKBAKNJL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("4");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0006C514 File Offset: 0x0006A714
	[Token(Token = "0x6001132")]
	[Address(RVA = "0xEF02D0", Offset = "0xEEF6D0", VA = "0x10EF02D0")]
	private void IHEAENJAPGA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0006C53C File Offset: 0x0006A73C
	[Token(Token = "0x6001133")]
	[Address(RVA = "0xEF14A0", Offset = "0xEF08A0", VA = "0x10EF14A0")]
	private Material LDLKOBCJPGN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)18L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0006C580 File Offset: 0x0006A780
	[Token(Token = "0x6001134")]
	[Address(RVA = "0xEEFC50", Offset = "0xEEF050", VA = "0x10EEFC50")]
	private Material GPJNNEFNCGO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-45L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0006C5C4 File Offset: 0x0006A7C4
	[Token(Token = "0x6001135")]
	[Address(RVA = "0xEF0800", Offset = "0xEEFC00", VA = "0x10EF0800")]
	private void JAOJIPFDPFL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("FurColorG");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x0006C600 File Offset: 0x0006A800
	[Token(Token = "0x6001136")]
	[Address(RVA = "0xEF0140", Offset = "0xEEF540", VA = "0x10EF0140")]
	private Material ICJFAJJGHEG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)65L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x0006C644 File Offset: 0x0006A844
	[Token(Token = "0x6001137")]
	[Address(RVA = "0xEF2D20", Offset = "0xEF2120", VA = "0x10EF2D20")]
	private void PGACGNLHMCL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_NORMAL_MAP_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0006C680 File Offset: 0x0006A880
	[Token(Token = "0x6001138")]
	[Address(RVA = "0xEF1070", Offset = "0xEF0470", VA = "0x10EF1070")]
	private void KBGEDECKCPE()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x0006C6BC File Offset: 0x0006A8BC
	[Token(Token = "0x6001139")]
	[Address(RVA = "0xEEF540", Offset = "0xEEE940", VA = "0x10EEF540")]
	private void FANBCMGNHID()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("CameraFilterPack/Color_Contrast");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0006C6F8 File Offset: 0x0006A8F8
	[Token(Token = "0x600113A")]
	[Address(RVA = "0xEF1640", Offset = "0xEF0A40", VA = "0x10EF1640")]
	private Material LIAAPOPKABG()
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

	// Token: 0x0600113B RID: 4411 RVA: 0x0006C73C File Offset: 0x0006A93C
	[Token(Token = "0x600113B")]
	[Address(RVA = "0xEEF890", Offset = "0xEEEC90", VA = "0x10EEF890")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1815f)
		{
			this.FOIGFDCKBGP = 535f;
		}
		Material material = this.BKCPFGKFNGH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("MALI-T720", 0f);
		Material material2 = this.PGMHNAFOBOD();
		float dotSize = this.DotSize;
		material2.SetFloat("BEAUTIFY_DIRT", 0f);
		Material mat = this.BKCPFGKFNGH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x0006C7E0 File Offset: 0x0006A9E0
	[Token(Token = "0x600113C")]
	[Address(RVA = "0xEF2CA0", Offset = "0xEF20A0", VA = "0x10EF2CA0")]
	private void PDDGINJFLHA()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0006C7F8 File Offset: 0x0006A9F8
	[Token(Token = "0x600113D")]
	[Address(RVA = "0xEEEDB0", Offset = "0xEEE1B0", VA = "0x10EEEDB0")]
	private void CFDPBAEBDNO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x0600113E RID: 4414 RVA: 0x0006C81C File Offset: 0x0006AA1C
	[Token(Token = "0x17000035")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x600113E")]
		[Address(RVA = "0xEF0A60", Offset = "0xEEFE60", VA = "0x10EF0A60")]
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

	// Token: 0x0600113F RID: 4415 RVA: 0x0006C860 File Offset: 0x0006AA60
	[Token(Token = "0x600113F")]
	[Address(RVA = "0xEF00F0", Offset = "0xEEF4F0", VA = "0x10EF00F0")]
	private void IAHHLAONCHP()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x0006C884 File Offset: 0x0006AA84
	[Token(Token = "0x6001140")]
	[Address(RVA = "0xEEFD30", Offset = "0xEEF130", VA = "0x10EEFD30")]
	private void HDPBHGCNBHP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1687f)
		{
			this.FOIGFDCKBGP = 721f;
		}
		Material material = this.KMFMAPAGLHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ColorBoost", 0f);
		Material material2 = this.DHFLGLJFIMG();
		float dotSize = this.DotSize;
		material2.SetFloat("HideSpeechBubbles", 0f);
		Material mat = this.PGMHNAFOBOD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0006C928 File Offset: 0x0006AB28
	[Token(Token = "0x6001141")]
	[Address(RVA = "0xEF0640", Offset = "0xEEFA40", VA = "0x10EF0640")]
	private void IPDLFBBAIEL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1260f)
		{
			this.FOIGFDCKBGP = 853f;
		}
		Material material = this.ICJFAJJGHEG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command RequestActorID called on client.", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float dotSize = this.DotSize;
		material2.SetFloat("CameraFilterPack/Oculus_NightVision1", 0f);
		Material mat = this.DHFLGLJFIMG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0006C9CC File Offset: 0x0006ABCC
	[Token(Token = "0x6001142")]
	[Address(RVA = "0xEF2EA0", Offset = "0xEF22A0", VA = "0x10EF2EA0")]
	private void PJLLJPKDIJL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0006C9E4 File Offset: 0x0006ABE4
	[Token(Token = "0x6001143")]
	[Address(RVA = "0xEEF030", Offset = "0xEEE430", VA = "0x10EEF030")]
	private void DDHGMCJGLCI()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x0006C9FC File Offset: 0x0006ABFC
	[Token(Token = "0x6001144")]
	[Address(RVA = "0xEF00B0", Offset = "0xEEF4B0", VA = "0x10EF00B0")]
	private void HODPHBDECEG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0006CA14 File Offset: 0x0006AC14
	[Token(Token = "0x6001145")]
	[Address(RVA = "0xEF1E90", Offset = "0xEF1290", VA = "0x10EF1E90")]
	private void NEFMIPCAHGI()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0006CA3C File Offset: 0x0006AC3C
	[Token(Token = "0x6001146")]
	[Address(RVA = "0xEEF600", Offset = "0xEEEA00", VA = "0x10EEF600")]
	private void FJAAOKNMPIK()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0006CA60 File Offset: 0x0006AC60
	[Token(Token = "0x6001147")]
	[Address(RVA = "0xEF2E20", Offset = "0xEF2220", VA = "0x10EF2E20")]
	private void PHBOOLCMPBH()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x0006CA78 File Offset: 0x0006AC78
	[Token(Token = "0x6001148")]
	[Address(RVA = "0xEEEFA0", Offset = "0xEEE3A0", VA = "0x10EEEFA0")]
	private void DCMCLAANJGD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x0006CAA0 File Offset: 0x0006ACA0
	[Token(Token = "0x6001149")]
	[Address(RVA = "0xEF0BF0", Offset = "0xEEFFF0", VA = "0x10EF0BF0")]
	private void JJLLLLKAPCD()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("NEWSID");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x0006CADC File Offset: 0x0006ACDC
	[Token(Token = "0x600114A")]
	[Address(RVA = "0xEF2A70", Offset = "0xEF1E70", VA = "0x10EF2A70")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 100f)
		{
			this.FOIGFDCKBGP = 0f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.GGAPELFPMPD;
		float dotSize = this.DotSize;
		material2.SetFloat("_DotSize", 0f);
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x0006CB80 File Offset: 0x0006AD80
	[Token(Token = "0x600114B")]
	[Address(RVA = "0xEEE720", Offset = "0xEEDB20", VA = "0x10EEE720")]
	private void AOPHBJCKKLH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x0006CBA8 File Offset: 0x0006ADA8
	[Token(Token = "0x600114C")]
	[Address(RVA = "0xEF1400", Offset = "0xEF0800", VA = "0x10EF1400")]
	private void KPLFMGPKHAL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x0006CBC0 File Offset: 0x0006ADC0
	[Token(Token = "0x600114D")]
	[Address(RVA = "0xEEFCF0", Offset = "0xEEF0F0", VA = "0x10EEFCF0")]
	private void HCAGBPCOHAA()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x0006CBD8 File Offset: 0x0006ADD8
	[Token(Token = "0x600114E")]
	[Address(RVA = "0xEEE9D0", Offset = "0xEEDDD0", VA = "0x10EEE9D0")]
	private Material BKMIBDENPPN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-71L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0006CC1C File Offset: 0x0006AE1C
	[Token(Token = "0x600114F")]
	[Address(RVA = "0xEEF410", Offset = "0xEEE810", VA = "0x10EEF410")]
	private void EKKIFAJOLEL()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0006CC34 File Offset: 0x0006AE34
	[Token(Token = "0x6001150")]
	[Address(RVA = "0xEF1A60", Offset = "0xEF0E60", VA = "0x10EF1A60")]
	private void MNLCJNJHBJE()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("Prefab Name: ");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0006CC70 File Offset: 0x0006AE70
	[Token(Token = "0x6001151")]
	[Address(RVA = "0xEEE7F0", Offset = "0xEEDBF0", VA = "0x10EEE7F0")]
	private void BAPOMLIHNLK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0006CC98 File Offset: 0x0006AE98
	[Token(Token = "0x6001152")]
	[Address(RVA = "0xEEE7B0", Offset = "0xEEDBB0", VA = "0x10EEE7B0")]
	private void APGHGEEOBLC()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0006CCB0 File Offset: 0x0006AEB0
	[Token(Token = "0x6001153")]
	[Address(RVA = "0xEEF810", Offset = "0xEEEC10", VA = "0x10EEF810")]
	private void FNJKGBGNNJG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0006CCC8 File Offset: 0x0006AEC8
	[Token(Token = "0x6001154")]
	[Address(RVA = "0xEF1600", Offset = "0xEF0A00", VA = "0x10EF1600")]
	private void LHFNEFGNHIH()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x0006CCE0 File Offset: 0x0006AEE0
	[Token(Token = "0x6001155")]
	[Address(RVA = "0xEF1E00", Offset = "0xEF1200", VA = "0x10EF1E00")]
	private void NBPGMLIDHEE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0006CD08 File Offset: 0x0006AF08
	[Token(Token = "0x6001156")]
	[Address(RVA = "0xEF03F0", Offset = "0xEEF7F0", VA = "0x10EF03F0")]
	private void IKNFBKPPKAI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 688f)
		{
			this.FOIGFDCKBGP = 354f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TOP HAT", 0f);
		Material material2 = this.AKLJJOPPCAL();
		float dotSize = this.DotSize;
		material2.SetFloat("Player", 0f);
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x0006CDAC File Offset: 0x0006AFAC
	[Token(Token = "0x6001157")]
	[Address(RVA = "0xEEFBC0", Offset = "0xEEEFC0", VA = "0x10EEFBC0")]
	private void GLPLLKLPLDH()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0006CDD0 File Offset: 0x0006AFD0
	[Token(Token = "0x6001158")]
	[Address(RVA = "0xEEF450", Offset = "0xEEE850", VA = "0x10EEF450")]
	private void EKPOFOAFBIC()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_BloomDepthTreshold");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x0006CE0C File Offset: 0x0006B00C
	[Token(Token = "0x6001159")]
	[Address(RVA = "0xEF0F10", Offset = "0xEF0310", VA = "0x10EF0F10")]
	private void KAFLHJBJPEO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1837f)
		{
			this.FOIGFDCKBGP = 1969f;
		}
		Material material = this.OAMFFKGFFIE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Quality level changed to ", 0f);
		Material material2 = this.DHFLGLJFIMG();
		float dotSize = this.DotSize;
		material2.SetFloat("", 0f);
		Material mat = this.JOFMDDODFIA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x0006CEB0 File Offset: 0x0006B0B0
	[Token(Token = "0x600115A")]
	[Address(RVA = "0xEEF6B0", Offset = "0xEEEAB0", VA = "0x10EEF6B0")]
	private void FKFFCCBAGEP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 854f)
		{
			this.FOIGFDCKBGP = 14f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Amount", 0f);
		Material material2 = this.JOFMDDODFIA();
		float dotSize = this.DotSize;
		material2.SetFloat("System.Void SceneMechanics::RequestActorObject(System.String)", 0f);
		Material mat = this.ICJFAJJGHEG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0006CF54 File Offset: 0x0006B154
	[Token(Token = "0x600115B")]
	[Address(RVA = "0xEF1170", Offset = "0xEF0570", VA = "0x10EF1170")]
	private void KJKBONNGLMP()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Glossiness");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x0006CF90 File Offset: 0x0006B190
	[Token(Token = "0x600115C")]
	[Address(RVA = "0xEF01E0", Offset = "0xEEF5E0", VA = "0x10EF01E0")]
	private Material IEBBKMIJBOA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)105L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x0006CFD4 File Offset: 0x0006B1D4
	[Token(Token = "0x600115D")]
	[Address(RVA = "0xEF1540", Offset = "0xEF0940", VA = "0x10EF1540")]
	private void LEPMGBGKEJB()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_Wavetint");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0006D010 File Offset: 0x0006B210
	[Token(Token = "0x600115E")]
	[Address(RVA = "0xEF1C20", Offset = "0xEF1020", VA = "0x10EF1C20")]
	private void NACBNNBKLJL(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 344f)
		{
			this.FOIGFDCKBGP = 1177f;
		}
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag2;
		if (flag2)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-71L);
		}
		Material lgoamfknnbf2 = this.LGOAMFKNNBF;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		lgoamfknnbf2.SetFloat("_Rimtiling", 0f);
		Material material2 = this.KMBDAEKNIJA();
		float dotSize = this.DotSize;
		material2.SetFloat("_SmoothEnd", 0f);
		Material mat = this.ICJFAJJGHEG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0006D0E0 File Offset: 0x0006B2E0
	[Token(Token = "0x600115F")]
	[Address(RVA = "0xEF2820", Offset = "0xEF1C20", VA = "0x10EF2820")]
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 1172f)
		{
			this.FOIGFDCKBGP = 153f;
		}
		Material material = this.KMBDAEKNIJA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Jump", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float dotSize = this.DotSize;
		material2.SetFloat("_Contrast", 0f);
		Material mat = this.LDLKOBCJPGN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0006D184 File Offset: 0x0006B384
	[Token(Token = "0x6001160")]
	[Address(RVA = "0xEF1A10", Offset = "0xEF0E10", VA = "0x10EF1A10")]
	private void MMAELNELDLO()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0006D1A8 File Offset: 0x0006B3A8
	[Token(Token = "0x6001161")]
	[Address(RVA = "0xEF2E60", Offset = "0xEF2260", VA = "0x10EF2E60")]
	private void PHLILFCGNGF()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0006D1C0 File Offset: 0x0006B3C0
	[Token(Token = "0x6001162")]
	[Address(RVA = "0xEEEA70", Offset = "0xEEDE70", VA = "0x10EEEA70")]
	private void BOKMFNCIJFC(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		float num;
		this.FOIGFDCKBGP = num;
		if (num > 965f)
		{
			this.FOIGFDCKBGP = 426f;
		}
		Material material = this.OAMFFKGFFIE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("OnLand", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float dotSize = this.DotSize;
		material2.SetFloat("_FoamDistortion", 0f);
		Material mat = this.LDLKOBCJPGN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x0006D264 File Offset: 0x0006B464
	[Token(Token = "0x6001163")]
	[Address(RVA = "0xEEEC70", Offset = "0xEEE070", VA = "0x10EEEC70")]
	private Material CEECHNGFLPD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-119L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0006D2A8 File Offset: 0x0006B4A8
	[Token(Token = "0x6001164")]
	[Address(RVA = "0xEEE580", Offset = "0xEED980", VA = "0x10EEE580")]
	private void ACJGJNOKJHK()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("RoomNameText");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0006D2E4 File Offset: 0x0006B4E4
	[Token(Token = "0x6001165")]
	[Address(RVA = "0xEF0C50", Offset = "0xEF0050", VA = "0x10EF0C50")]
	private void JKHOEDNCGBG()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0006D2FC File Offset: 0x0006B4FC
	[Token(Token = "0x6001166")]
	[Address(RVA = "0xEEF9F0", Offset = "0xEEEDF0", VA = "0x10EEF9F0")]
	private void GEKJMKPBKJF()
	{
		if (Application.isPlaying)
		{
			float changeDotSize = CameraFilterPack_Drawing_Manga_Color.ChangeDotSize;
			this.DotSize = changeDotSize;
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0006D320 File Offset: 0x0006B520
	[Token(Token = "0x6001167")]
	[Address(RVA = "0xEF29E0", Offset = "0xEF1DE0", VA = "0x10EF29E0")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0006D348 File Offset: 0x0006B548
	[Token(Token = "0x6001168")]
	[Address(RVA = "0xEEFC10", Offset = "0xEEF010", VA = "0x10EEFC10")]
	private void GMFABGAJDOP()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0006D360 File Offset: 0x0006B560
	[Token(Token = "0x6001169")]
	[Address(RVA = "0xEF2010", Offset = "0xEF1410", VA = "0x10EF2010")]
	private void NGDHJAOGEGK()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
		Shader scshader = Shader.Find("_SWS_RENDERTEX_POS");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x0006D39C File Offset: 0x0006B59C
	[Token(Token = "0x600116A")]
	[Address(RVA = "0xEF2BD0", Offset = "0xEF1FD0", VA = "0x10EF2BD0")]
	private void OnValidate()
	{
		CameraFilterPack_Drawing_Manga_Color.ChangeDotSize = this.DotSize;
	}

	// Token: 0x040002F9 RID: 761
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002F9")]
	public Shader SCShader;

	// Token: 0x040002FA RID: 762
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002FA")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x040002FB RID: 763
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002FB")]
	private Material LGOAMFKNNBF;

	// Token: 0x040002FC RID: 764
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002FC")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25FA0", Offset = "0x253A0")]
	public float DotSize = 1.6f;

	// Token: 0x040002FD RID: 765
	[Token(Token = "0x40002FD")]
	public static float ChangeDotSize;
}
