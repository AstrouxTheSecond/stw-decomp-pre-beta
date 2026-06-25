using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x0200006B RID: 107
[Token(Token = "0x200006B")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x27530", Offset = "0x26930")]
public class CameraFilterPack_Film_Grain : MonoBehaviour
{
	// Token: 0x06001378 RID: 4984 RVA: 0x00077AB4 File Offset: 0x00075CB4
	[Token(Token = "0x6001378")]
	[Address(RVA = "0xE058C0", Offset = "0xE04CC0", VA = "0x10E058C0")]
	private void OnValidate()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x00077ACC File Offset: 0x00075CCC
	[Token(Token = "0x6001379")]
	[Address(RVA = "0xE05590", Offset = "0xE04990", VA = "0x10E05590")]
	private void NDMONICNBCH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x00077AF4 File Offset: 0x00075CF4
	[Token(Token = "0x600137A")]
	[Address(RVA = "0xE04BE0", Offset = "0xE03FE0", VA = "0x10E04BE0")]
	private void AAGBMECLONA()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
		Shader scshader = Shader.Find("New scene! Do all requests here for syncing...");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x00077B30 File Offset: 0x00075D30
	[Token(Token = "0x600137B")]
	[Address(RVA = "0xE054E0", Offset = "0xE048E0", VA = "0x10E054E0")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Film_Grain.ChangeValue;
			this.Value = changeValue;
		}
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x00077B54 File Offset: 0x00075D54
	[Token(Token = "0x600137C")]
	[Address(RVA = "0xE056B0", Offset = "0xE04AB0", VA = "0x10E056B0")]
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
		float value = this.Value;
		material2.SetFloat("_Value", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00077C04 File Offset: 0x00075E04
	[Token(Token = "0x600137D")]
	[Address(RVA = "0xE05620", Offset = "0xE04A20", VA = "0x10E05620")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00077C2C File Offset: 0x00075E2C
	[Token(Token = "0x600137E")]
	[Address(RVA = "0xE04EE0", Offset = "0xE042E0", VA = "0x10E04EE0")]
	private void CLDIGEHDMIF(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1937f)
		{
			this.FOIGFDCKBGP = 1513f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("No camera target transform has been assigned.", 0f);
		Material material2 = this.DLOBBBPOLIP();
		float value = this.Value;
		material2.SetFloat("SaturationValue/Knob", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x00077CDC File Offset: 0x00075EDC
	[Token(Token = "0x600137F")]
	[Address(RVA = "0xE05190", Offset = "0xE04590", VA = "0x10E05190")]
	private Material DLOBBBPOLIP()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-95L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x00077D20 File Offset: 0x00075F20
	[Token(Token = "0x6001380")]
	[Address(RVA = "0xE05530", Offset = "0xE04930", VA = "0x10E05530")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
		Shader scshader = Shader.Find("SAFETY HELMET");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x00077D5C File Offset: 0x00075F5C
	[Token(Token = "0x6001381")]
	[Address(RVA = "0xE04CD0", Offset = "0xE040D0", VA = "0x10E04CD0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 221f)
		{
			this.FOIGFDCKBGP = 817f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("ALERT", 0f);
		Material material2 = this.GGAPELFPMPD;
		float value = this.Value;
		material2.SetFloat("\r\n|\r|\n", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x00077E0C File Offset: 0x0007600C
	[Token(Token = "0x6001382")]
	[Address(RVA = "0xE05130", Offset = "0xE04530", VA = "0x10E05130")]
	private void DDEBJBKMBNB()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
		Shader scshader = Shader.Find("8");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x00077E48 File Offset: 0x00076048
	[Token(Token = "0x6001383")]
	[Address(RVA = "0xE05900", Offset = "0xE04D00", VA = "0x10E05900")]
	private void Start()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
		Shader scshader = Shader.Find("CameraFilterPack/Film_Grain");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x00077E84 File Offset: 0x00076084
	[Token(Token = "0x6001384")]
	[Address(RVA = "0xE04C40", Offset = "0xE04040", VA = "0x10E04C40")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x00077EAC File Offset: 0x000760AC
	[Token(Token = "0x6001385")]
	[Address(RVA = "0xE05230", Offset = "0xE04630", VA = "0x10E05230")]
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
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 470f)
		{
			this.FOIGFDCKBGP = 40f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Is server, gotta disconnect everyone.", 0f);
		Material material2 = this.DLOBBBPOLIP();
		float value = this.Value;
		material2.SetFloat("_LIGHTING_ON", 0f);
		Material material3 = this.GGAPELFPMPD;
		Material mat = this.DLOBBBPOLIP();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x00077F5C File Offset: 0x0007615C
	[Token(Token = "0x6001386")]
	[Address(RVA = "0xE050F0", Offset = "0xE044F0", VA = "0x10E050F0")]
	private void COMFEIHJONN()
	{
		CameraFilterPack_Film_Grain.ChangeValue = this.Value;
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x00077F74 File Offset: 0x00076174
	[Token(Token = "0x6001387")]
	[Address(RVA = "0xE059B0", Offset = "0xE04DB0", VA = "0x10E059B0")]
	public CameraFilterPack_Film_Grain()
	{
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x00077F98 File Offset: 0x00076198
	[Token(Token = "0x6001388")]
	[Address(RVA = "0xE05960", Offset = "0xE04D60", VA = "0x10E05960")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_Film_Grain.ChangeValue;
			this.Value = changeValue;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06001389 RID: 5001 RVA: 0x00077FBC File Offset: 0x000761BC
	[Token(Token = "0x1700003D")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x6001389")]
		[Address(RVA = "0xE05440", Offset = "0xE04840", VA = "0x10E05440")]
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

	// Token: 0x0400033B RID: 827
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400033B")]
	public Shader SCShader;

	// Token: 0x0400033C RID: 828
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400033C")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x0400033D RID: 829
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400033D")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x0400033E RID: 830
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400033E")]
	private Material LGOAMFKNNBF;

	// Token: 0x0400033F RID: 831
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400033F")]
	[Attribute(Name = "RangeAttribute", RVA = "0x27570", Offset = "0x26970")]
	public float Value = 32f;

	// Token: 0x04000340 RID: 832
	[Token(Token = "0x4000340")]
	public static float ChangeValue;
}
