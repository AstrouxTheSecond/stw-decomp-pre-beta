using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000057 RID: 87
[Token(Token = "0x2000057")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x25EE0", Offset = "0x252E0")]
public class CameraFilterPack_Blur_Blurry : MonoBehaviour
{
	// Token: 0x06000CEE RID: 3310 RVA: 0x0005734C File Offset: 0x0005554C
	[Token(Token = "0x6000CEE")]
	[Address(RVA = "0xCBD930", Offset = "0xCBCD30", VA = "0x10CBD930")]
	private void PBLMFHGCHKE()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0005737C File Offset: 0x0005557C
	[Token(Token = "0x6000CEF")]
	[Address(RVA = "0xCBDD80", Offset = "0xCBD180", VA = "0x10CBDD80")]
	private void Start()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("CameraFilterPack/Blur_Blurry");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x000573C4 File Offset: 0x000555C4
	[Token(Token = "0x6000CF0")]
	[Address(RVA = "0xCBC320", Offset = "0xCBB720", VA = "0x10CBC320")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1548f)
		{
			this.FOIGFDCKBGP = 1029f;
		}
		Material material = this.DCFFPGBNFFF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Beautify/Beautify", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat(" Center = ", 0f);
		Material material3 = this.GMNAODJCMOO();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x000574BC File Offset: 0x000556BC
	[Token(Token = "0x6000CF1")]
	[Address(RVA = "0xCB90A0", Offset = "0xCB84A0", VA = "0x10CB90A0")]
	private void EBKCOAGKMDN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 886f)
		{
			this.FOIGFDCKBGP = 651f;
		}
		Material material = this.DECPOPMJJPF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Ally", 0f);
		Material material2 = this.OBIMIGNILLC();
		float amount = this.Amount;
		material2.SetFloat("_NormalTiling", 0f);
		Material material3 = this.PCOABKKOCMN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DIFIHDBOGJM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x000575B4 File Offset: 0x000557B4
	[Token(Token = "0x6000CF2")]
	[Address(RVA = "0xCBDD30", Offset = "0xCBD130", VA = "0x10CBDD30")]
	private void PNHCOEMKBLH()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x000575E4 File Offset: 0x000557E4
	[Token(Token = "0x6000CF3")]
	[Address(RVA = "0xCBDC60", Offset = "0xCBD060", VA = "0x10CBDC60")]
	private void PKJDOLHMHHM()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000CF4 RID: 3316 RVA: 0x00057608 File Offset: 0x00055808
	[Token(Token = "0x6000CF4")]
	[Address(RVA = "0xCB7A20", Offset = "0xCB6E20", VA = "0x10CB7A20")]
	private void AFGLDOGHLJG()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0005762C File Offset: 0x0005582C
	[Token(Token = "0x6000CF5")]
	[Address(RVA = "0xCB96C0", Offset = "0xCB8AC0", VA = "0x10CB96C0")]
	private void GIEKHMFODMG(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 441f)
		{
			this.FOIGFDCKBGP = 300f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float amount = this.Amount;
		material2.SetFloat("/", 0f);
		Material material3 = this.MIBDFGDFFFM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x00057724 File Offset: 0x00055924
	[Token(Token = "0x6000CF6")]
	[Address(RVA = "0xCB9580", Offset = "0xCB8980", VA = "0x10CB9580")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0005776C File Offset: 0x0005596C
	[Token(Token = "0x6000CF7")]
	[Address(RVA = "0xCBB890", Offset = "0xCBAC90", VA = "0x10CBB890")]
	private void LKICKCEDLPI()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("_FXColor");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x000577B4 File Offset: 0x000559B4
	[Token(Token = "0x6000CF8")]
	[Address(RVA = "0xCBA050", Offset = "0xCB9450", VA = "0x10CBA050")]
	private Material GMNAODJCMOO()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-102L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x000577F8 File Offset: 0x000559F8
	[Token(Token = "0x6000CF9")]
	[Address(RVA = "0xCB9400", Offset = "0xCB8800", VA = "0x10CB9400")]
	private void ELONJNHIPPP()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x00057828 File Offset: 0x00055A28
	[Token(Token = "0x6000CFA")]
	[Address(RVA = "0xCB85E0", Offset = "0xCB79E0", VA = "0x10CB85E0")]
	private void CJNDKBNIHJM()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0005784C File Offset: 0x00055A4C
	[Token(Token = "0x6000CFB")]
	[Address(RVA = "0xCB7B50", Offset = "0xCB6F50", VA = "0x10CB7B50")]
	private void AOGOOHCJHEL()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x0005787C File Offset: 0x00055A7C
	[Token(Token = "0x6000CFC")]
	[Address(RVA = "0xCB8620", Offset = "0xCB7A20", VA = "0x10CB8620")]
	private void CJPBECFLKOC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x000578A4 File Offset: 0x00055AA4
	[Token(Token = "0x6000CFD")]
	[Address(RVA = "0xCB8170", Offset = "0xCB7570", VA = "0x10CB8170")]
	private void BJIOGPOIJHN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1796f)
		{
			this.FOIGFDCKBGP = 1186f;
		}
		Material material = this.BFLLPCJPPKA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Motion Blur", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat("Ally", 0f);
		Material material3 = this.EMNOCDBEGMC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.AFNMHDGNDAP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0005799C File Offset: 0x00055B9C
	[Token(Token = "0x6000CFE")]
	[Address(RVA = "0xCB9CD0", Offset = "0xCB90D0", VA = "0x10CB9CD0")]
	private void GKGEOCAFHKP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1847f)
		{
			this.FOIGFDCKBGP = 424f;
		}
		Material material = this.DLOBBBPOLIP();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.BFLLPCJPPKA();
		float amount = this.Amount;
		material2.SetFloat("DataText", 0f);
		Material material3 = this.DIFIHDBOGJM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BHAINLHOABL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x00057A94 File Offset: 0x00055C94
	[Token(Token = "0x6000CFF")]
	[Address(RVA = "0xCBA610", Offset = "0xCB9A10", VA = "0x10CBA610")]
	private void HPPCOBHICCM()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x00057AC4 File Offset: 0x00055CC4
	[Token(Token = "0x6000D00")]
	[Address(RVA = "0xCB8440", Offset = "0xCB7840", VA = "0x10CB8440")]
	private void BJMHGDOIOIB()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("Player");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x00057B0C File Offset: 0x00055D0C
	[Token(Token = "0x6000D01")]
	[Address(RVA = "0xCB9450", Offset = "0xCB8850", VA = "0x10CB9450")]
	private Material EMNOCDBEGMC()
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

	// Token: 0x06000D02 RID: 3330 RVA: 0x00057B50 File Offset: 0x00055D50
	[Token(Token = "0x6000D02")]
	[Address(RVA = "0xCBC6D0", Offset = "0xCBBAD0", VA = "0x10CBC6D0")]
	private void NJBLDKFGIEA()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x00057B80 File Offset: 0x00055D80
	[Token(Token = "0x6000D03")]
	[Address(RVA = "0xCBCC00", Offset = "0xCBC000", VA = "0x10CBCC00")]
	private void OKOHCDBPDIJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1156f)
		{
			this.FOIGFDCKBGP = 662f;
		}
		Material material = this.BHAINLHOABL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AmplifyOcclusion_Parameters_", 0f);
		Material material2 = this.BHAINLHOABL();
		float amount = this.Amount;
		material2.SetFloat("__WaterRefraction", 0f);
		Material material3 = this.DLOBBBPOLIP();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.AFNMHDGNDAP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x00057C78 File Offset: 0x00055E78
	[Token(Token = "0x6000D04")]
	[Address(RVA = "0xCB9680", Offset = "0xCB8A80", VA = "0x10CB9680")]
	private void GGMFMMKKBPF()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x00057C9C File Offset: 0x00055E9C
	[Token(Token = "0x6000D05")]
	[Address(RVA = "0xCBB5A0", Offset = "0xCBA9A0", VA = "0x10CBB5A0")]
	private void LCGMALIAGKM()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x00057CC0 File Offset: 0x00055EC0
	[Token(Token = "0x6000D06")]
	[Address(RVA = "0xCBDB40", Offset = "0xCBCF40", VA = "0x10CBDB40")]
	private void PICBEAGFNAE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x00057CE8 File Offset: 0x00055EE8
	[Token(Token = "0x6000D07")]
	[Address(RVA = "0xCBC820", Offset = "0xCBBC20", VA = "0x10CBC820")]
	private Material OBIMIGNILLC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-128L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D08 RID: 3336 RVA: 0x00057D2C File Offset: 0x00055F2C
	[Token(Token = "0x6000D08")]
	[Address(RVA = "0xCB9FA0", Offset = "0xCB93A0", VA = "0x10CB9FA0")]
	private void GLAEAIAMHNP()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("Mechanics");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x00057D74 File Offset: 0x00055F74
	[Token(Token = "0x6000D09")]
	[Address(RVA = "0xCBB800", Offset = "0xCBAC00", VA = "0x10CBB800")]
	private void LJCJBNIBJEM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x00057D9C File Offset: 0x00055F9C
	[Token(Token = "0x6000D0A")]
	[Address(RVA = "0xCBA3C0", Offset = "0xCB97C0", VA = "0x10CBA3C0")]
	private void HEGMLIOLPJC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x00057DC4 File Offset: 0x00055FC4
	[Token(Token = "0x6000D0B")]
	[Address(RVA = "0xCBB900", Offset = "0xCBAD00", VA = "0x10CBB900")]
	private void LMDKAEDKEDB()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("_Blue_G");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x00057E0C File Offset: 0x0005600C
	[Token(Token = "0x6000D0C")]
	[Address(RVA = "0xCB8AD0", Offset = "0xCB7ED0", VA = "0x10CB8AD0")]
	private Material DECPOPMJJPF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-31L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x00057E50 File Offset: 0x00056050
	[Token(Token = "0x6000D0D")]
	[Address(RVA = "0xCBB3F0", Offset = "0xCBA7F0", VA = "0x10CBB3F0")]
	private void KDPIMIFKHDP()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x00057E74 File Offset: 0x00056074
	[Token(Token = "0x6000D0E")]
	[Address(RVA = "0xCB7900", Offset = "0xCB6D00", VA = "0x10CB7900")]
	private void ABENJHLDICP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x00057E9C File Offset: 0x0005609C
	[Token(Token = "0x6000D0F")]
	[Address(RVA = "0xCBAB40", Offset = "0xCB9F40", VA = "0x10CBAB40")]
	private void JNFJCAKPOMH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 893f)
		{
			this.FOIGFDCKBGP = 566f;
		}
		Material material = this.MIBDFGDFFFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.BFLLPCJPPKA();
		float amount = this.Amount;
		material2.SetFloat("Mechanics", 0f);
		Material material3 = this.BFLLPCJPPKA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DCFFPGBNFFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x00057F94 File Offset: 0x00056194
	[Token(Token = "0x6000D10")]
	[Address(RVA = "0xCBA6A0", Offset = "0xCB9AA0", VA = "0x10CBA6A0")]
	private void IFPHAKBMAGM()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x00057FBC File Offset: 0x000561BC
	[Token(Token = "0x6000D11")]
	[Address(RVA = "0xCBDB00", Offset = "0xCBCF00", VA = "0x10CBDB00")]
	private void PDNGLFHGPEM()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D12 RID: 3346 RVA: 0x00057FE0 File Offset: 0x000561E0
	[Token(Token = "0x6000D12")]
	[Address(RVA = "0xCB95F0", Offset = "0xCB89F0", VA = "0x10CB95F0")]
	private void FPIEJLMBANE()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D13 RID: 3347 RVA: 0x00058004 File Offset: 0x00056204
	[Token(Token = "0x6000D13")]
	[Address(RVA = "0xCBC630", Offset = "0xCBBA30", VA = "0x10CBC630")]
	private Material NFOCEPEPFKJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-125L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x00058048 File Offset: 0x00056248
	[Token(Token = "0x6000D14")]
	[Address(RVA = "0xCB9630", Offset = "0xCB8A30", VA = "0x10CB9630")]
	private void GBPJKGGHCFM()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x00058078 File Offset: 0x00056278
	[Token(Token = "0x6000D15")]
	[Address(RVA = "0xCB86B0", Offset = "0xCB7AB0", VA = "0x10CB86B0")]
	private void CKCHPDBPLGO()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("_DotSize");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x000580C0 File Offset: 0x000562C0
	[Token(Token = "0x6000D16")]
	[Address(RVA = "0xCBCED0", Offset = "0xCBC2D0", VA = "0x10CBCED0")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1908f)
		{
			this.FOIGFDCKBGP = 1952f;
		}
		Material material = this.MIBDFGDFFFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat(":", 0f);
		Material material2 = this.MHOBJJKEGOH();
		float amount = this.Amount;
		material2.SetFloat("ChatText", 0f);
		Material material3 = this.DCFFPGBNFFF();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MHOBJJKEGOH();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x000581B8 File Offset: 0x000563B8
	[Token(Token = "0x6000D17")]
	[Address(RVA = "0xCBBC40", Offset = "0xCBB040", VA = "0x10CBBC40")]
	private void MDAOCAOCLDJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1960f)
		{
			this.FOIGFDCKBGP = 735f;
		}
		Material material = this.DECPOPMJJPF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionTex", 0f);
		Material material2 = this.AFNMHDGNDAP();
		float amount = this.Amount;
		material2.SetFloat("Canvas/TriggerZoneText", 0f);
		Material material3 = this.DIFIHDBOGJM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.OBIMIGNILLC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x000582B0 File Offset: 0x000564B0
	[Token(Token = "0x6000D18")]
	[Address(RVA = "0xCBC790", Offset = "0xCBBB90", VA = "0x10CBC790")]
	private void OABGDOHKDOK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x000582D8 File Offset: 0x000564D8
	[Token(Token = "0x6000D19")]
	[Address(RVA = "0xCB7990", Offset = "0xCB6D90", VA = "0x10CB7990")]
	private void ADFODOMFHHF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x00058300 File Offset: 0x00056500
	[Token(Token = "0x6000D1A")]
	[Address(RVA = "0xCBC720", Offset = "0xCBBB20", VA = "0x10CBC720")]
	private void NJBOGIIOPEB()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("FurColorR");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x00058348 File Offset: 0x00056548
	[Token(Token = "0x6000D1B")]
	[Address(RVA = "0xCB7C30", Offset = "0xCB7030", VA = "0x10CB7C30")]
	private Material BBOFOJDBLDA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)32L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x0005838C File Offset: 0x0005658C
	[Token(Token = "0x6000D1C")]
	[Address(RVA = "0xCBC8C0", Offset = "0xCBBCC0", VA = "0x10CBC8C0")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 168f)
		{
			this.FOIGFDCKBGP = 1330f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Command RequestRandomTeleport called on client.", 0f);
		Material material2 = this.DIFIHDBOGJM();
		float amount = this.Amount;
		material2.SetFloat("", 0f);
		Material material3 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GMNAODJCMOO();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x00058484 File Offset: 0x00056684
	[Token(Token = "0x6000D1D")]
	[Address(RVA = "0xCB84B0", Offset = "0xCB78B0", VA = "0x10CB84B0")]
	private Material CDHKKAKMGCE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)96L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x000584C8 File Offset: 0x000566C8
	[Token(Token = "0x6000D1E")]
	[Address(RVA = "0xCB8720", Offset = "0xCB7B20", VA = "0x10CB8720")]
	private Material DCFFPGBNFFF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)88L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x0005850C File Offset: 0x0005670C
	[Token(Token = "0x6000D1F")]
	[Address(RVA = "0xCBA9D0", Offset = "0xCB9DD0", VA = "0x10CBA9D0")]
	private void JLDBNICFKOL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x00058534 File Offset: 0x00056734
	[Token(Token = "0x6000D20")]
	[Address(RVA = "0xCBDA10", Offset = "0xCBCE10", VA = "0x10CBDA10")]
	private Material PCOABKKOCMN()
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

	// Token: 0x06000D21 RID: 3361 RVA: 0x00058578 File Offset: 0x00056778
	[Token(Token = "0x6000D21")]
	[Address(RVA = "0xCBA7F0", Offset = "0xCB9BF0", VA = "0x10CBA7F0")]
	private void ILFFALBKFKD()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0005859C File Offset: 0x0005679C
	[Token(Token = "0x6000D22")]
	[Address(RVA = "0xCB8B70", Offset = "0xCB7F70", VA = "0x10CB8B70")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 729f)
		{
			this.FOIGFDCKBGP = 50f;
		}
		Material material = this.PCOABKKOCMN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("a", 0f);
		Material material2 = this.GMNAODJCMOO();
		float amount = this.Amount;
		material2.SetFloat("_USE_VC_INTERSECTION", 0f);
		Material material3 = this.OBIMIGNILLC();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.MIBDFGDFFFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x00058694 File Offset: 0x00056894
	[Token(Token = "0x6000D23")]
	[Address(RVA = "0xCB7B00", Offset = "0xCB6F00", VA = "0x10CB7B00")]
	private void AKNPDEOFLOP()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x000586C4 File Offset: 0x000568C4
	[Token(Token = "0x6000D24")]
	[Address(RVA = "0xCBD1A0", Offset = "0xCBC5A0", VA = "0x10CBD1A0")]
	private void OMMCKLLMABK()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x000586F4 File Offset: 0x000568F4
	[Token(Token = "0x6000D25")]
	[Address(RVA = "0xCB9A00", Offset = "0xCB8E00", VA = "0x10CB9A00")]
	private void GJJJOBGPIPH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1579f)
		{
			this.FOIGFDCKBGP = 1054f;
		}
		Material material = this.DCFFPGBNFFF();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionTexture1", 0f);
		Material material2 = this.CDHKKAKMGCE();
		float amount = this.Amount;
		material2.SetFloat("AmplifyOcclusion_Compute_", 0f);
		Material material3 = this.DIFIHDBOGJM();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.NFOCEPEPFKJ();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x000587EC File Offset: 0x000569EC
	[Token(Token = "0x6000D26")]
	[Address(RVA = "0xCB7CD0", Offset = "0xCB70D0", VA = "0x10CB7CD0")]
	private void BFFKEGIKMEO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x00058814 File Offset: 0x00056A14
	[Token(Token = "0x6000D27")]
	[Address(RVA = "0xCBA8A0", Offset = "0xCB9CA0", VA = "0x10CBA8A0")]
	private void JDJOBPNCFJO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x0005883C File Offset: 0x00056A3C
	[Token(Token = "0x6000D28")]
	[Address(RVA = "0xCBB480", Offset = "0xCBA880", VA = "0x10CBB480")]
	private void KHKCMGCFDIK()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x00058864 File Offset: 0x00056A64
	[Token(Token = "0x6000D29")]
	[Address(RVA = "0xCB8590", Offset = "0xCB7990", VA = "0x10CB8590")]
	private void CGKEJKFEOAL()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x00058894 File Offset: 0x00056A94
	[Token(Token = "0x6000D2A")]
	[Address(RVA = "0xCB94F0", Offset = "0xCB88F0", VA = "0x10CB94F0")]
	private void FELDIFINPON()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x000588C4 File Offset: 0x00056AC4
	[Token(Token = "0x6000D2B")]
	[Address(RVA = "0xCBDDF0", Offset = "0xCBD1F0", VA = "0x10CBDDF0")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x000588F4 File Offset: 0x00056AF4
	[Token(Token = "0x6000D2C")]
	[Address(RVA = "0xCB8A90", Offset = "0xCB7E90", VA = "0x10CB8A90")]
	private void DDHGMCJGLCI()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x00058918 File Offset: 0x00056B18
	[Token(Token = "0x6000D2D")]
	[Address(RVA = "0xCBDE40", Offset = "0xCBD240", VA = "0x10CBDE40")]
	public CameraFilterPack_Blur_Blurry()
	{
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x00058944 File Offset: 0x00056B44
	[Token(Token = "0x6000D2E")]
	[Address(RVA = "0xCBA4E0", Offset = "0xCB98E0", VA = "0x10CBA4E0")]
	private void HFMJHHNJKAC()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x00058968 File Offset: 0x00056B68
	[Token(Token = "0x6000D2F")]
	[Address(RVA = "0xCBA830", Offset = "0xCB9C30", VA = "0x10CBA830")]
	private void IODGDFJGDJA()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("Sandbox");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x000589B0 File Offset: 0x00056BB0
	[Token(Token = "0x6000D30")]
	[Address(RVA = "0xCBB700", Offset = "0xCBAB00", VA = "0x10CBB700")]
	private void LGKJJCANIMC()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("_USEINTERSECTIONFOAM_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x000589F8 File Offset: 0x00056BF8
	[Token(Token = "0x6000D31")]
	[Address(RVA = "0xCBAAF0", Offset = "0xCB9EF0", VA = "0x10CBAAF0")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x00058A28 File Offset: 0x00056C28
	[Token(Token = "0x6000D32")]
	[Address(RVA = "0xCB8ED0", Offset = "0xCB82D0", VA = "0x10CB8ED0")]
	private Material DIFIHDBOGJM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x00058A6C File Offset: 0x00056C6C
	[Token(Token = "0x6000D33")]
	[Address(RVA = "0xCB7E00", Offset = "0xCB7200", VA = "0x10CB7E00")]
	private Material BHAINLHOABL()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-74L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x00058AB0 File Offset: 0x00056CB0
	[Token(Token = "0x6000D34")]
	[Address(RVA = "0xCBC280", Offset = "0xCBB680", VA = "0x10CBC280")]
	private Material MIBDFGDFFFM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)64L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x00058AF4 File Offset: 0x00056CF4
	[Token(Token = "0x6000D35")]
	[Address(RVA = "0xCB87C0", Offset = "0xCB7BC0", VA = "0x10CB87C0")]
	private void DDBGGIAOODK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1502f)
		{
			this.FOIGFDCKBGP = 1944f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Menu", 0f);
		Material material2 = this.EMNOCDBEGMC();
		float amount = this.Amount;
		material2.SetFloat("Location", 0f);
		Material material3 = this.AFNMHDGNDAP();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BFLLPCJPPKA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x00058BEC File Offset: 0x00056DEC
	[Token(Token = "0x6000D36")]
	[Address(RVA = "0xCB8E40", Offset = "0xCB8240", VA = "0x10CB8E40")]
	private void DHICKIBOPGA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x00058C14 File Offset: 0x00056E14
	[Token(Token = "0x6000D37")]
	[Address(RVA = "0xCBCB90", Offset = "0xCBBF90", VA = "0x10CBCB90")]
	private void OJJHKFNHIOA()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("HAT");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00058C5C File Offset: 0x00056E5C
	[Token(Token = "0x6000D38")]
	[Address(RVA = "0xCBA5C0", Offset = "0xCB99C0", VA = "0x10CBA5C0")]
	private void HIPDNPDGBIA()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x00058C8C File Offset: 0x00056E8C
	[Token(Token = "0x6000D39")]
	[Address(RVA = "0xCB7BA0", Offset = "0xCB6FA0", VA = "0x10CB7BA0")]
	private void APLBBOKDEEN()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x00058CBC File Offset: 0x00056EBC
	[Token(Token = "0x6000D3A")]
	[Address(RVA = "0xCBD590", Offset = "0xCBC990", VA = "0x10CBD590")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x00058CE4 File Offset: 0x00056EE4
	[Token(Token = "0x6000D3B")]
	[Address(RVA = "0xCBAA60", Offset = "0xCB9E60", VA = "0x10CBAA60")]
	private void JMFLEIEHBGO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x00058D0C File Offset: 0x00056F0C
	[Token(Token = "0x6000D3C")]
	[Address(RVA = "0xCBC1E0", Offset = "0xCBB5E0", VA = "0x10CBC1E0")]
	private Material MHOBJJKEGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-83L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x00058D50 File Offset: 0x00056F50
	[Token(Token = "0x6000D3D")]
	[Address(RVA = "0xCBD230", Offset = "0xCBC630", VA = "0x10CBD230")]
	private void OPJDBMLPJJP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x00058D78 File Offset: 0x00056F78
	[Token(Token = "0x6000D3E")]
	[Address(RVA = "0xCBB0E0", Offset = "0xCBA4E0", VA = "0x10CBB0E0")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1206f)
		{
			this.FOIGFDCKBGP = 1956f;
		}
		Material material = this.PCOABKKOCMN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat("RaycastAssistant", 0f);
		Material material3 = this.DCFFPGBNFFF();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.HHGEEPPFBCM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x00058E70 File Offset: 0x00057070
	[Token(Token = "0x6000D3F")]
	[Address(RVA = "0xCBA660", Offset = "0xCB9A60", VA = "0x10CBA660")]
	private void IAAALCOOKOP()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x00058E94 File Offset: 0x00057094
	[Token(Token = "0x6000D40")]
	[Address(RVA = "0xCBDBD0", Offset = "0xCBCFD0", VA = "0x10CBDBD0")]
	private void PKCDHGGFFFA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x00058EBC File Offset: 0x000570BC
	[Token(Token = "0x6000D41")]
	[Address(RVA = "0xCB9990", Offset = "0xCB8D90", VA = "0x10CB9990")]
	private void GINJDJBJFIL()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("mm':'ss");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D42 RID: 3394 RVA: 0x00058F04 File Offset: 0x00057104
	[Token(Token = "0x6000D42")]
	[Address(RVA = "0xCBB510", Offset = "0xCBA910", VA = "0x10CBB510")]
	private void KOOMBPBIIHA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x00058F2C File Offset: 0x0005712C
	[Token(Token = "0x6000D43")]
	[Address(RVA = "0xCB7D60", Offset = "0xCB7160", VA = "0x10CB7D60")]
	private Material BFLLPCJPPKA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)95L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x00058F70 File Offset: 0x00057170
	[Token(Token = "0x6000D44")]
	[Address(RVA = "0xCBD2C0", Offset = "0xCBC6C0", VA = "0x10CBD2C0")]
	private void OPOLNGKIFEN(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 802f)
		{
			this.FOIGFDCKBGP = 1146f;
		}
		Material material = this.GMNAODJCMOO();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_WaveSize", 0f);
		Material material2 = this.EMNOCDBEGMC();
		float amount = this.Amount;
		material2.SetFloat("Command SetTeamID called on client.", 0f);
		Material material3 = this.BHAINLHOABL();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.CDHKKAKMGCE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x00059068 File Offset: 0x00057268
	[Token(Token = "0x6000D45")]
	[Address(RVA = "0xCBD620", Offset = "0xCBCA20", VA = "0x10CBD620")]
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
		int fastFilter = this.FastFilter;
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
		float amount = this.Amount;
		material2.SetFloat("_Amount", 0f);
		Material material3 = this.GGAPELFPMPD;
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x00059160 File Offset: 0x00057360
	[Token(Token = "0x6000D46")]
	[Address(RVA = "0xCB9000", Offset = "0xCB8400", VA = "0x10CB9000")]
	private Material DLOBBBPOLIP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-68L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x000591A4 File Offset: 0x000573A4
	[Token(Token = "0x6000D47")]
	[Address(RVA = "0xCB9540", Offset = "0xCB8940", VA = "0x10CB9540")]
	private void FFINFJGPPCB()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x000591C8 File Offset: 0x000573C8
	[Token(Token = "0x6000D48")]
	[Address(RVA = "0xCB7A60", Offset = "0xCB6E60", VA = "0x10CB7A60")]
	private Material AFNMHDGNDAP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)103L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0005920C File Offset: 0x0005740C
	[Token(Token = "0x6000D49")]
	[Address(RVA = "0xCBA010", Offset = "0xCB9410", VA = "0x10CBA010")]
	private void GMFABGAJDOP()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x00059230 File Offset: 0x00057430
	[Token(Token = "0x6000D4A")]
	[Address(RVA = "0xCB8F70", Offset = "0xCB8370", VA = "0x10CB8F70")]
	private void DJMICCPCBAF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x00059258 File Offset: 0x00057458
	[Token(Token = "0x6000D4B")]
	[Address(RVA = "0xCBB6B0", Offset = "0xCBAAB0", VA = "0x10CBB6B0")]
	private void LEJIMLDKLMB()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x00059288 File Offset: 0x00057488
	[Token(Token = "0x6000D4C")]
	[Address(RVA = "0xCBB670", Offset = "0xCBAA70", VA = "0x10CBB670")]
	private void LEFEKEAFMAJ()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D4D RID: 3405 RVA: 0x000592AC File Offset: 0x000574AC
	[Token(Token = "0x6000D4D")]
	[Address(RVA = "0xCBA7A0", Offset = "0xCB9BA0", VA = "0x10CBA7A0")]
	private void IKHEMDFOIHB()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x000592DC File Offset: 0x000574DC
	[Token(Token = "0x6000D4E")]
	[Address(RVA = "0xCBA730", Offset = "0xCB9B30", VA = "0x10CBA730")]
	private void IHPCENDNNAN()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
		Shader scshader = Shader.Find("FurColorG");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x00059324 File Offset: 0x00057524
	[Token(Token = "0x6000D4F")]
	[Address(RVA = "0xCBDAB0", Offset = "0xCBCEB0", VA = "0x10CBDAB0")]
	private void PDJDNOELDNM()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x00059354 File Offset: 0x00057554
	[Token(Token = "0x6000D50")]
	[Address(RVA = "0xCB8550", Offset = "0xCB7950", VA = "0x10CB8550")]
	private void CGBIKPCCIEN()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x00059378 File Offset: 0x00057578
	[Token(Token = "0x6000D51")]
	[Address(RVA = "0xCB7EA0", Offset = "0xCB72A0", VA = "0x10CB7EA0")]
	private void BHCJMEFEDPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 664f)
		{
			this.FOIGFDCKBGP = 1636f;
		}
		Material material = this.DIFIHDBOGJM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AO 2 - Blur", 0f);
		Material material2 = this.DIFIHDBOGJM();
		float amount = this.Amount;
		material2.SetFloat("PlayerName", 0f);
		Material material3 = this.CDHKKAKMGCE();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.EMNOCDBEGMC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x00059470 File Offset: 0x00057670
	[Token(Token = "0x6000D52")]
	[Address(RVA = "0xCBB430", Offset = "0xCBA830", VA = "0x10CBB430")]
	private void KEHKOAKPFMA()
	{
		if (Application.isPlaying)
		{
			float changeAmount = CameraFilterPack_Blur_Blurry.ChangeAmount;
			this.Amount = changeAmount;
			int changeFastFilter = CameraFilterPack_Blur_Blurry.ChangeFastFilter;
			this.FastFilter = changeFastFilter;
		}
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x000594A0 File Offset: 0x000576A0
	[Token(Token = "0x6000D53")]
	[Address(RVA = "0xCBB5E0", Offset = "0xCBA9E0", VA = "0x10CBB5E0")]
	private void LCMHFBIHCBN()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x000594C8 File Offset: 0x000576C8
	[Token(Token = "0x6000D54")]
	[Address(RVA = "0xCBA450", Offset = "0xCB9850", VA = "0x10CBA450")]
	private void HEHPLPDKCNF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x000594F0 File Offset: 0x000576F0
	[Token(Token = "0x6000D55")]
	[Address(RVA = "0xCBD1F0", Offset = "0xCBC5F0", VA = "0x10CBD1F0")]
	private void OPBJGFICDGH()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x00059514 File Offset: 0x00057714
	[Token(Token = "0x6000D56")]
	[Address(RVA = "0xCBB970", Offset = "0xCBAD70", VA = "0x10CBB970")]
	private void MBHENDGAEJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1845f)
		{
			this.FOIGFDCKBGP = 1488f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_RedAmplifier", 0f);
		Material material2 = this.GGAPELFPMPD;
		float amount = this.Amount;
		material2.SetFloat("_NORMAL_MAP_ON", 0f);
		Material material3 = this.PCOABKKOCMN();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.DCFFPGBNFFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0005960C File Offset: 0x0005780C
	[Token(Token = "0x6000D57")]
	[Address(RVA = "0xCBDCA0", Offset = "0xCBD0A0", VA = "0x10CBDCA0")]
	private void PMIBCENEDON()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00059634 File Offset: 0x00057834
	[Token(Token = "0x1700002A")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6000D58")]
		[Address(RVA = "0xCBA930", Offset = "0xCB9D30", VA = "0x10CBA930")]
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

	// Token: 0x06000D59 RID: 3417 RVA: 0x00059678 File Offset: 0x00057878
	[Token(Token = "0x6000D59")]
	[Address(RVA = "0xCB7BF0", Offset = "0xCB6FF0", VA = "0x10CB7BF0")]
	private void BBEFGAJNBLN()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0005969C File Offset: 0x0005789C
	[Token(Token = "0x6000D5A")]
	[Address(RVA = "0xCBC5F0", Offset = "0xCBB9F0", VA = "0x10CBC5F0")]
	private void NCECACHNFCI()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x000596C0 File Offset: 0x000578C0
	[Token(Token = "0x6000D5B")]
	[Address(RVA = "0xCBBF10", Offset = "0xCBB310", VA = "0x10CBBF10")]
	private void MFBADDLNBPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1900f)
		{
			this.FOIGFDCKBGP = 1637f;
		}
		Material material = this.BHAINLHOABL();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Player", 0f);
		Material material2 = this.PCOABKKOCMN();
		float amount = this.Amount;
		material2.SetFloat("_AO_OcclusionDepthTexture", 0f);
		Material material3 = this.AFNMHDGNDAP();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.AFNMHDGNDAP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x000597B8 File Offset: 0x000579B8
	[Token(Token = "0x6000D5C")]
	[Address(RVA = "0xCBB770", Offset = "0xCBAB70", VA = "0x10CBB770")]
	private void LIJCNPCFCKH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x000597E0 File Offset: 0x000579E0
	[Token(Token = "0x6000D5D")]
	[Address(RVA = "0xCBAE10", Offset = "0xCBA210", VA = "0x10CBAE10")]
	private void JOPLIGGAPPJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
	{
		Shader scshader = this.SCShader;
		bool flag;
		if (!flag)
		{
			Graphics.Blit(BAOPFBGPPPO, ADNLKPAKHJO);
			return;
		}
		float foigfdckbgp = this.FOIGFDCKBGP;
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 741f)
		{
			this.FOIGFDCKBGP = 1835f;
		}
		Material material = this.OBIMIGNILLC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("SceneLight", 0f);
		Material material2 = this.DIFIHDBOGJM();
		float amount = this.Amount;
		material2.SetFloat("_Dither", 0f);
		Material material3 = this.BFLLPCJPPKA();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BHAINLHOABL();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x000598D8 File Offset: 0x00057AD8
	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0xCBD8F0", Offset = "0xCBCCF0", VA = "0x10CBD8F0")]
	private void OnValidate()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x000598FC File Offset: 0x00057AFC
	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0xCBD980", Offset = "0xCBCD80", VA = "0x10CBD980")]
	private void PBMHAHCNLLF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x00059924 File Offset: 0x00057B24
	[Token(Token = "0x6000D60")]
	[Address(RVA = "0xCBB3B0", Offset = "0xCBA7B0", VA = "0x10CBB3B0")]
	private void KDJPODCNLBD()
	{
		CameraFilterPack_Blur_Blurry.ChangeAmount = this.Amount;
		CameraFilterPack_Blur_Blurry.ChangeFastFilter = this.FastFilter;
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x00059948 File Offset: 0x00057B48
	[Token(Token = "0x6000D61")]
	[Address(RVA = "0xCB9370", Offset = "0xCB8770", VA = "0x10CB9370")]
	private void ELHCBCFCJHB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x00059970 File Offset: 0x00057B70
	[Token(Token = "0x6000D62")]
	[Address(RVA = "0xCBA520", Offset = "0xCB9920", VA = "0x10CBA520")]
	private Material HHGEEPPFBCM()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-30L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x000599B4 File Offset: 0x00057BB4
	[Token(Token = "0x6000D63")]
	[Address(RVA = "0xCBA0F0", Offset = "0xCB94F0", VA = "0x10CBA0F0")]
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
		int fastFilter = this.FastFilter;
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1642f)
		{
			this.FOIGFDCKBGP = 955f;
		}
		Material material = this.NFOCEPEPFKJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("XFrame/XFrame Default", 0f);
		Material material2 = this.NFOCEPEPFKJ();
		float amount = this.Amount;
		material2.SetFloat("|0", 0f);
		Material material3 = this.AFNMHDGNDAP();
		int width = Screen.width;
		int height = Screen.height;
		Material mat = this.BBOFOJDBLDA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x04000286 RID: 646
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000286")]
	public Shader SCShader;

	// Token: 0x04000287 RID: 647
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000287")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000288 RID: 648
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000288")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000289 RID: 649
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000289")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400028A RID: 650
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400028A")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25F70", Offset = "0x25370")]
	public float Amount = 2f;

	// Token: 0x0400028B RID: 651
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400028B")]
	[Attribute(Name = "RangeAttribute", RVA = "0x25FA0", Offset = "0x253A0")]
	public int FastFilter = (int)((ulong)2L);

	// Token: 0x0400028C RID: 652
	[Token(Token = "0x400028C")]
	public static float ChangeAmount;

	// Token: 0x0400028D RID: 653
	[Token(Token = "0x400028D")]
	public static int ChangeFastFilter;
}
