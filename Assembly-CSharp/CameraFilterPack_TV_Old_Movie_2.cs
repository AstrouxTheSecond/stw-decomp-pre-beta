using System;
using Cpp2IlInjected;
using Mono;
using UnityEngine;

// Token: 0x02000070 RID: 112
[Token(Token = "0x2000070")]
[ExecuteInEditMode]
[Attribute(Name = "AddComponentMenu", RVA = "0x28AF0", Offset = "0x27EF0")]
public class CameraFilterPack_TV_Old_Movie_2 : MonoBehaviour
{
	// Token: 0x06001574 RID: 5492 RVA: 0x00083D1C File Offset: 0x00081F1C
	[Token(Token = "0x6001574")]
	[Address(RVA = "0xF7D370", Offset = "0xF7C770", VA = "0x10F7D370")]
	private void LFEOHLGJCFK()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x00083D68 File Offset: 0x00081F68
	[Token(Token = "0x6001575")]
	[Address(RVA = "0xF7C810", Offset = "0xF7BC10", VA = "0x10F7C810")]
	private Material JEHBEOJFPLN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)62L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x00083DAC File Offset: 0x00081FAC
	[Token(Token = "0x6001576")]
	[Address(RVA = "0xF7A530", Offset = "0xF79930", VA = "0x10F7A530")]
	private void FJCCLCHFEED()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x00083DE8 File Offset: 0x00081FE8
	[Token(Token = "0x6001577")]
	[Address(RVA = "0xF7EF20", Offset = "0xF7E320", VA = "0x10F7EF20")]
	private void NOELEADLHPM()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("_SECONDARY_WAVES_ON");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x00083E44 File Offset: 0x00082044
	[Token(Token = "0x6001578")]
	[Address(RVA = "0xF79060", Offset = "0xF78460", VA = "0x10F79060")]
	private void BNLENHJAHBD()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00083E80 File Offset: 0x00082080
	[Token(Token = "0x6001579")]
	[Address(RVA = "0xF7F240", Offset = "0xF7E640", VA = "0x10F7F240")]
	private void OFBLBCCLKCM()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x00083EBC File Offset: 0x000820BC
	[Token(Token = "0x600157A")]
	[Address(RVA = "0xF7C8B0", Offset = "0xF7BCB0", VA = "0x10F7C8B0")]
	private void JGEJMIEGJFG()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x00083EE4 File Offset: 0x000820E4
	[Token(Token = "0x600157B")]
	[Address(RVA = "0xF80030", Offset = "0xF7F430", VA = "0x10F80030")]
	private void PGAGKAPMOJP()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00083F30 File Offset: 0x00082130
	[Token(Token = "0x600157C")]
	[Address(RVA = "0xF79F10", Offset = "0xF79310", VA = "0x10F79F10")]
	private void FELDIFINPON()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x00083F7C File Offset: 0x0008217C
	[Token(Token = "0x600157D")]
	[Address(RVA = "0xF806F0", Offset = "0xF7FAF0", VA = "0x10F806F0")]
	public CameraFilterPack_TV_Old_Movie_2()
	{
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x00083FB8 File Offset: 0x000821B8
	[Token(Token = "0x600157E")]
	[Address(RVA = "0xF7CB10", Offset = "0xF7BF10", VA = "0x10F7CB10")]
	private void JNCMMINFHPD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x00084004 File Offset: 0x00082204
	[Token(Token = "0x600157F")]
	[Address(RVA = "0xF7F2A0", Offset = "0xF7E6A0", VA = "0x10F7F2A0")]
	private void OFMDKHEGBJG()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00084050 File Offset: 0x00082250
	[Token(Token = "0x6001580")]
	[Address(RVA = "0xF7B2B0", Offset = "0xF7A6B0", VA = "0x10F7B2B0")]
	private void HKIMNJMJPFD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x00084078 File Offset: 0x00082278
	[Token(Token = "0x6001581")]
	[Address(RVA = "0xF798A0", Offset = "0xF78CA0", VA = "0x10F798A0")]
	private void EDGPGGLMHAP()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x000840C4 File Offset: 0x000822C4
	[Token(Token = "0x6001582")]
	[Address(RVA = "0xF7A7F0", Offset = "0xF79BF0", VA = "0x10F7A7F0")]
	private Material GDLJALBBKHB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-20L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00084108 File Offset: 0x00082308
	[Token(Token = "0x6001583")]
	[Address(RVA = "0xF7B1C0", Offset = "0xF7A5C0", VA = "0x10F7B1C0")]
	private void HEIDCJBGHGL()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("a");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x00084164 File Offset: 0x00082364
	[Token(Token = "0x6001584")]
	[Address(RVA = "0xF804B0", Offset = "0xF7F8B0", VA = "0x10F804B0")]
	private Material POCIKNMGKGD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-92L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x000841A8 File Offset: 0x000823A8
	[Token(Token = "0x6001585")]
	[Address(RVA = "0xF7A590", Offset = "0xF79990", VA = "0x10F7A590")]
	private void FLAEGCDDDPN()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x000841E4 File Offset: 0x000823E4
	[Token(Token = "0x6001586")]
	[Address(RVA = "0xF7B860", Offset = "0xF7AC60", VA = "0x10F7B860")]
	private void IFFGPKEJMKO()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x0008420C File Offset: 0x0008240C
	[Token(Token = "0x6001587")]
	[Address(RVA = "0xF7DC10", Offset = "0xF7D010", VA = "0x10F7DC10")]
	private void MEOFHKFOAEA()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x00084258 File Offset: 0x00082458
	[Token(Token = "0x6001588")]
	[Address(RVA = "0xF7F600", Offset = "0xF7EA00", VA = "0x10F7F600")]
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
		if (num > 1812f)
		{
			this.FOIGFDCKBGP = 257f;
		}
		Material material = this.FOOCMMFGCFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("MILITARY", 0f);
		Material material2 = this.GDLJALBBKHB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("System.Void Actor::SetMovement(UnityEngine.Vector3,System.Int32)", 0f);
		Material material3 = this.MDAPMLMGOCJ();
		float contrast = this.Contrast;
		material3.SetFloat("2", 0f);
		Material material4 = this.GCBOMDPNCHC();
		float burn = this.Burn;
		material4.SetFloat("_WaterShallowColor", 0f);
		Material material5 = this.HECEOAFCMFD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Enemy", 0f);
		Material material6 = this.OAMFFKGFFIE();
		Material mat = this.LBGFIHKPEKK();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0008436C File Offset: 0x0008256C
	[Token(Token = "0x6001589")]
	[Address(RVA = "0xF800A0", Offset = "0xF7F4A0", VA = "0x10F800A0")]
	private void PHBOOLCMPBH()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x000843A8 File Offset: 0x000825A8
	[Token(Token = "0x600158A")]
	[Address(RVA = "0xF7EE80", Offset = "0xF7E280", VA = "0x10F7EE80")]
	private Material NODJJKKGIKG()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-78L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x000843EC File Offset: 0x000825EC
	[Token(Token = "0x600158B")]
	[Address(RVA = "0xF799B0", Offset = "0xF78DB0", VA = "0x10F799B0")]
	private void EFMJLBFIHEH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x00084414 File Offset: 0x00082614
	[Token(Token = "0x600158C")]
	[Address(RVA = "0xF7C480", Offset = "0xF7B880", VA = "0x10F7C480")]
	private void IOJIELEGOPP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 867f)
		{
			this.FOIGFDCKBGP = 913f;
		}
		Material material = this.FOOCMMFGCFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BokehData", 0f);
		Material material2 = this.JIGMAEPKJIN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_Blue_B", 0f);
		Material material3 = this.BKMIBDENPPN();
		float contrast = this.Contrast;
		material3.SetFloat("BEAUTIFY_THERMAL_VISION", 0f);
		Material material4 = this.PCOABKKOCMN();
		float burn = this.Burn;
		material4.SetFloat("_SECONDARY_WAVES_ON", 0f);
		Material material5 = this.OAMFFKGFFIE();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Red_B", 0f);
		Material material6 = this.DCFFPGBNFFF();
		Material mat = this.LBGFIHKPEKK();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00084528 File Offset: 0x00082728
	[Token(Token = "0x600158D")]
	[Address(RVA = "0xF7EBF0", Offset = "0xF7DFF0", VA = "0x10F7EBF0")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 358f)
		{
			this.FOIGFDCKBGP = 16f;
		}
		Material material = this.OEMDDGOBCNA();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Blue_R", 0f);
		Material material2 = this.GDLJALBBKHB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_BloomSourceDepth", 0f);
		Material material3 = this.PPGMLNNCJBD();
		float contrast = this.Contrast;
		material3.SetFloat("_ReflectionTexture1", 0f);
		Material material4 = this.AJIHAHCPJCD();
		float burn = this.Burn;
		material4.SetFloat("Timer: ", 0f);
		Material material5 = this.NODJJKKGIKG();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Custard", 0f);
		Material material6 = this.MHMOCIHPJLB();
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0008463C File Offset: 0x0008283C
	[Token(Token = "0x600158E")]
	[Address(RVA = "0xF7D3E0", Offset = "0xF7C7E0", VA = "0x10F7D3E0")]
	private void LINOGFGMLBF()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x00084688 File Offset: 0x00082888
	[Token(Token = "0x600158F")]
	[Address(RVA = "0xF80420", Offset = "0xF7F820", VA = "0x10F80420")]
	private void PMIBCENEDON()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x000846B0 File Offset: 0x000828B0
	[Token(Token = "0x6001590")]
	[Address(RVA = "0xF7FCA0", Offset = "0xF7F0A0", VA = "0x10F7FCA0")]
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
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_Value", 0f);
		Material material3 = this.GGAPELFPMPD;
		float contrast = this.Contrast;
		material3.SetFloat("_Value2", 0f);
		Material material4 = this.GGAPELFPMPD;
		float burn = this.Burn;
		material4.SetFloat("_Value3", 0f);
		Material material5 = this.GGAPELFPMPD;
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Value4", 0f);
		Material material6 = this.GGAPELFPMPD;
		Material mat = this.GGAPELFPMPD;
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x000847C4 File Offset: 0x000829C4
	[Token(Token = "0x6001591")]
	[Address(RVA = "0xF7D450", Offset = "0xF7C850", VA = "0x10F7D450")]
	private void LNAKPEOHKDA()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("FurColorG");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x00084820 File Offset: 0x00082A20
	[Token(Token = "0x6001592")]
	[Address(RVA = "0xF78C70", Offset = "0xF78070", VA = "0x10F78C70")]
	private void BGIIBKPBADG()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x0008485C File Offset: 0x00082A5C
	[Token(Token = "0x6001593")]
	[Address(RVA = "0xF7BB80", Offset = "0xF7AF80", VA = "0x10F7BB80")]
	private void ILPGCIGJFCD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x000848A8 File Offset: 0x00082AA8
	[Token(Token = "0x6001594")]
	[Address(RVA = "0xF7CF90", Offset = "0xF7C390", VA = "0x10F7CF90")]
	private void KHCFIHLCDNF()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("CameraFilterPack/Color_BrightContrastSaturation");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x00084904 File Offset: 0x00082B04
	[Token(Token = "0x6001595")]
	[Address(RVA = "0xF7B250", Offset = "0xF7A650", VA = "0x10F7B250")]
	private void HFMJHHNJKAC()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x00084940 File Offset: 0x00082B40
	[Token(Token = "0x6001596")]
	[Address(RVA = "0xF79520", Offset = "0xF78920", VA = "0x10F79520")]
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
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 935f)
		{
			this.FOIGFDCKBGP = 1866f;
		}
		Material material = this.AJIHAHCPJCD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("[Connecting]", 0f);
		Material material2 = this.GDLJALBBKHB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("System.Void PlayerData::RequestActorObject(System.String,System.Boolean)", 0f);
		Material material3 = this.MHMOCIHPJLB();
		float contrast = this.Contrast;
		material3.SetFloat("Mechanics found on relay!", 0f);
		Material material4 = this.GLLCIFEFMDE();
		float burn = this.Burn;
		material4.SetFloat("TAA History", 0f);
		Material material5 = this.PCOABKKOCMN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Prefab Name: ", 0f);
		Material material6 = this.GLLCIFEFMDE();
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x00084A54 File Offset: 0x00082C54
	[Token(Token = "0x6001597")]
	[Address(RVA = "0xF7A650", Offset = "0xF79A50", VA = "0x10F7A650")]
	private void FNJKGBGNNJG()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x00084A90 File Offset: 0x00082C90
	[Token(Token = "0x6001598")]
	[Address(RVA = "0xF7A6B0", Offset = "0xF79AB0", VA = "0x10F7A6B0")]
	private Material FOOCMMFGCFM()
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

	// Token: 0x06001599 RID: 5529 RVA: 0x00084AD4 File Offset: 0x00082CD4
	[Token(Token = "0x6001599")]
	[Address(RVA = "0xF7C710", Offset = "0xF7BB10", VA = "0x10F7C710")]
	private void JCODKLOEFJM()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x00084B30 File Offset: 0x00082D30
	[Token(Token = "0x600159A")]
	[Address(RVA = "0xF7CF00", Offset = "0xF7C300", VA = "0x10F7CF00")]
	private void KCBKDIILGLJ()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("_Blue_B");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x00084B8C File Offset: 0x00082D8C
	[Token(Token = "0x600159B")]
	[Address(RVA = "0xF7A890", Offset = "0xF79C90", VA = "0x10F7A890")]
	private void GGBFLHBLFFL()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x00084BC8 File Offset: 0x00082DC8
	[Token(Token = "0x600159C")]
	[Address(RVA = "0xF7BBF0", Offset = "0xF7AFF0", VA = "0x10F7BBF0")]
	private void IMFAECBLIBK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1423f)
		{
			this.FOIGFDCKBGP = 385f;
		}
		Material material = this.EFCLGAGNGOH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Textures/dirt2", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("FurColorB", 0f);
		Material material3 = this.MHMOCIHPJLB();
		float contrast = this.Contrast;
		material3.SetFloat("SWS_OpacityMask", 0f);
		Material material4 = this.MDAPMLMGOCJ();
		float burn = this.Burn;
		material4.SetFloat("YuME_tileGizmo", 0f);
		Material material5 = this.OBPDBMOIIIN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("FactoryTempTexture", 0f);
		Material material6 = this.DCFFPGBNFFF();
		Material mat = this.MHMOCIHPJLB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x00084CDC File Offset: 0x00082EDC
	[Token(Token = "0x600159D")]
	[Address(RVA = "0xF7E7F0", Offset = "0xF7DBF0", VA = "0x10F7E7F0")]
	private void NACJKFOGNLB(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1006f)
		{
			this.FOIGFDCKBGP = 1932f;
		}
		Material material = this.GGAPELFPMPD;
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("System.Void ChatSystem::RequestMessage(System.Int32,System.String,System.Int32,System.Boolean)", 0f);
		Material material2 = this.CNCKJFOPLMC();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("Player", 0f);
		Material material3 = this.HBJLGIPCPFF();
		float contrast = this.Contrast;
		material3.SetFloat("Hidden/Post FX/Grain Generator", 0f);
		Material material4 = this.MHMOCIHPJLB();
		float burn = this.Burn;
		material4.SetFloat("ROOM ", 0f);
		Material material5 = this.JEHBEOJFPLN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Wavetint", 0f);
		Material material6 = this.DCFFPGBNFFF();
		Material mat = this.HECEOAFCMFD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x00084DF0 File Offset: 0x00082FF0
	[Token(Token = "0x600159E")]
	[Address(RVA = "0xF7D1B0", Offset = "0xF7C5B0", VA = "0x10F7D1B0")]
	private Material LBGFIHKPEKK()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-41L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x00084E34 File Offset: 0x00083034
	[Token(Token = "0x600159F")]
	[Address(RVA = "0xF78CD0", Offset = "0xF780D0", VA = "0x10F78CD0")]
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
		if (num > 1750f)
		{
			this.FOIGFDCKBGP = 750f;
		}
		Material material = this.MDAPMLMGOCJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_EdgeFade", 0f);
		Material material2 = this.OBPDBMOIIIN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("BEAUTIFY_DALTONIZE", 0f);
		Material material3 = this.NODJJKKGIKG();
		float contrast = this.Contrast;
		material3.SetFloat("Actor ID requested", 0f);
		Material material4 = this.JEHBEOJFPLN();
		float burn = this.Burn;
		material4.SetFloat("_TimeX", 0f);
		Material material5 = this.NODJJKKGIKG();
		float sceneCut = this.SceneCut;
		material5.SetFloat("", 0f);
		Material material6 = this.GDLJALBBKHB();
		Material mat = this.BKMIBDENPPN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x00084F48 File Offset: 0x00083148
	[Token(Token = "0x60015A0")]
	[Address(RVA = "0xF7D870", Offset = "0xF7CC70", VA = "0x10F7D870")]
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
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 985f)
		{
			this.FOIGFDCKBGP = 1864f;
		}
		Material material = this.HECEOAFCMFD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_Green_G", 0f);
		Material material2 = this.GLLCIFEFMDE();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("/", 0f);
		Material material3 = this.POCIKNMGKGD();
		float contrast = this.Contrast;
		material3.SetFloat("System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)", 0f);
		Material material4 = this.AJIHAHCPJCD();
		float burn = this.Burn;
		material4.SetFloat("Menu", 0f);
		Material material5 = this.GDLJALBBKHB();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Mechanics", 0f);
		Material material6 = this.EFCLGAGNGOH();
		Material mat = this.NODJJKKGIKG();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x0008505C File Offset: 0x0008325C
	[Token(Token = "0x60015A1")]
	[Address(RVA = "0xF80390", Offset = "0xF7F790", VA = "0x10F80390")]
	private void PLHMKNDMFNG()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("_BloomTex2");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x000850B8 File Offset: 0x000832B8
	[Token(Token = "0x60015A2")]
	[Address(RVA = "0xF78550", Offset = "0xF77950", VA = "0x10F78550")]
	private void ABCFNHGFAKD(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 297f)
		{
			this.FOIGFDCKBGP = 812f;
		}
		Material material = this.MHMOCIHPJLB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("TRUE", 0f);
		Material material2 = this.DCFFPGBNFFF();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", 0f);
		Material material3 = this.GDLJALBBKHB();
		float contrast = this.Contrast;
		material3.SetFloat("_AO_OcclusionDepthTexture", 0f);
		Material material4 = this.JEHBEOJFPLN();
		float burn = this.Burn;
		material4.SetFloat("HAT", 0f);
		Material material5 = this.JIGMAEPKJIN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Mechanics", 0f);
		Material material6 = this.MHMOCIHPJLB();
		Material mat = this.FOOCMMFGCFM();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x000851CC File Offset: 0x000833CC
	[Token(Token = "0x60015A3")]
	[Address(RVA = "0xF793F0", Offset = "0xF787F0", VA = "0x10F793F0")]
	private void DAIMNDAMMME()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("FurColorR");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x00085228 File Offset: 0x00083428
	[Token(Token = "0x60015A4")]
	[Address(RVA = "0xF7F980", Offset = "0xF7ED80", VA = "0x10F7F980")]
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
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 752f)
		{
			this.FOIGFDCKBGP = 1384f;
		}
		Material material = this.GCBOMDPNCHC();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BlurBuffer1", 0f);
		Material material2 = this.JIGMAEPKJIN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("Player", 0f);
		Material material3 = this.BKMIBDENPPN();
		float contrast = this.Contrast;
		material3.SetFloat("Untagged", 0f);
		Material material4 = this.CNCKJFOPLMC();
		float burn = this.Burn;
		material4.SetFloat("RPC SyncCollectTimeIsUp called on server.", 0f);
		Material material5 = this.GLLCIFEFMDE();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Player", 0f);
		Material material6 = this.NODJJKKGIKG();
		Material mat = this.DCFFPGBNFFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x0008533C File Offset: 0x0008353C
	[Token(Token = "0x60015A5")]
	[Address(RVA = "0xF7DFB0", Offset = "0xF7D3B0", VA = "0x10F7DFB0")]
	private void MILBOBEMDEM(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 967f)
		{
			this.FOIGFDCKBGP = 1911f;
		}
		Material material = this.MDAPMLMGOCJ();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Hidden/Post FX/Builtin Debug Views", 0f);
		Material material2 = this.POCIKNMGKGD();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_Green_C", 0f);
		Material material3 = this.HECEOAFCMFD();
		float contrast = this.Contrast;
		material3.SetFloat("Color Grading Log LUT", 0f);
		Material material4 = this.NODJJKKGIKG();
		float burn = this.Burn;
		material4.SetFloat("_AO_DepthMipmap", 0f);
		Material material5 = this.OAMFFKGFFIE();
		float sceneCut = this.SceneCut;
		material5.SetFloat("Password", 0f);
		Material material6 = this.DCFFPGBNFFF();
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00085450 File Offset: 0x00083650
	[Token(Token = "0x60015A6")]
	[Address(RVA = "0xF7AE90", Offset = "0xF7A290", VA = "0x10F7AE90")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 485f)
		{
			this.FOIGFDCKBGP = 619f;
		}
		Material material = this.MHMOCIHPJLB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("AI", 0f);
		Material material2 = this.GDLJALBBKHB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("CameraFilterPack/FX_Glitch1", 0f);
		Material material3 = this.AJIHAHCPJCD();
		float contrast = this.Contrast;
		material3.SetFloat("_Wavetint", 0f);
		Material material4 = this.MHMOCIHPJLB();
		float burn = this.Burn;
		material4.SetFloat("_Histogram", 0f);
		Material material5 = this.FOOCMMFGCFM();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_BloomTex3", 0f);
		Material material6 = this.NODJJKKGIKG();
		Material mat = this.JIGMAEPKJIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x00085564 File Offset: 0x00083764
	[Token(Token = "0x60015A7")]
	[Address(RVA = "0xF79150", Offset = "0xF78550", VA = "0x10F79150")]
	private void CFDPBAEBDNO()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x000855B0 File Offset: 0x000837B0
	[Token(Token = "0x60015A8")]
	[Address(RVA = "0xF7B5D0", Offset = "0xF7A9D0", VA = "0x10F7B5D0")]
	private void ICNKGFOOHAP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1152f)
		{
			this.FOIGFDCKBGP = 725f;
		}
		Material material = this.PCOABKKOCMN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerData", 0f);
		Material material2 = this.CNCKJFOPLMC();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("Hidden/Amplify Occlusion/Occlusion", 0f);
		Material material3 = this.BKMIBDENPPN();
		float contrast = this.Contrast;
		material3.SetFloat("_SmoothStart", 0f);
		Material material4 = this.LBGFIHKPEKK();
		float burn = this.Burn;
		material4.SetFloat("AO 3 - ApplyDeferred", 0f);
		Material material5 = this.OEMDDGOBCNA();
		float sceneCut = this.SceneCut;
		material5.SetFloat("", 0f);
		Material material6 = this.HBJLGIPCPFF();
		Material mat = this.BKMIBDENPPN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060015A9 RID: 5545 RVA: 0x000856C4 File Offset: 0x000838C4
	[Token(Token = "0x17000042")]
	private Material GGAPELFPMPD
	{
		[Token(Token = "0x60015A9")]
		[Address(RVA = "0xF7C940", Offset = "0xF7BD40", VA = "0x10F7C940")]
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

	// Token: 0x060015AA RID: 5546 RVA: 0x00085708 File Offset: 0x00083908
	[Token(Token = "0x60015AA")]
	[Address(RVA = "0xF797B0", Offset = "0xF78BB0", VA = "0x10F797B0")]
	private void DMNDNIEKOMJ()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00085744 File Offset: 0x00083944
	[Token(Token = "0x60015AB")]
	[Address(RVA = "0xF7DBA0", Offset = "0xF7CFA0", VA = "0x10F7DBA0")]
	private void MDPMKMKJOFD()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x00085790 File Offset: 0x00083990
	[Token(Token = "0x60015AC")]
	[Address(RVA = "0xF79230", Offset = "0xF78630", VA = "0x10F79230")]
	private void CHOPLLDDKKL()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x000857B8 File Offset: 0x000839B8
	[Token(Token = "0x60015AD")]
	[Address(RVA = "0xF7F100", Offset = "0xF7E500", VA = "0x10F7F100")]
	private Material OBPDBMOIIIN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-124L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x000857FC File Offset: 0x000839FC
	[Token(Token = "0x60015AE")]
	[Address(RVA = "0xF7EFD0", Offset = "0xF7E3D0", VA = "0x10F7EFD0")]
	private void NOPMHCPEIEI()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x00085858 File Offset: 0x00083A58
	[Token(Token = "0x60015AF")]
	[Address(RVA = "0xF7CEA0", Offset = "0xF7C2A0", VA = "0x10F7CEA0")]
	private void KBIHOGFNFAN()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x00085894 File Offset: 0x00083A94
	[Token(Token = "0x60015B0")]
	[Address(RVA = "0xF78880", Offset = "0xF77C80", VA = "0x10F78880")]
	private void AJMECFAPEPP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x000858BC File Offset: 0x00083ABC
	[Token(Token = "0x60015B1")]
	[Address(RVA = "0xF7CB80", Offset = "0xF7BF80", VA = "0x10F7CB80")]
	private void JOHIHDKNMNE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x000858E4 File Offset: 0x00083AE4
	[Token(Token = "0x60015B2")]
	[Address(RVA = "0xF7DC80", Offset = "0xF7D080", VA = "0x10F7DC80")]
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
		float deltaTime = Time.deltaTime;
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1402f)
		{
			this.FOIGFDCKBGP = 670f;
		}
		Material material = this.FOOCMMFGCFM();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_ReflectionFresnel", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("Player", 0f);
		Material material3 = this.DCFFPGBNFFF();
		float contrast = this.Contrast;
		material3.SetFloat("_Unlit", 0f);
		Material material4 = this.GDLJALBBKHB();
		float burn = this.Burn;
		material4.SetFloat("_MACRO_WAVES_ON", 0f);
		Material material5 = this.AJIHAHCPJCD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("o", 0f);
		Material material6 = this.GLLCIFEFMDE();
		Material mat = this.JIGMAEPKJIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x000859F8 File Offset: 0x00083BF8
	[Token(Token = "0x60015B3")]
	[Address(RVA = "0xF79D60", Offset = "0xF79160", VA = "0x10F79D60")]
	private void EJMLLNLNMBE()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x00085A20 File Offset: 0x00083C20
	[Token(Token = "0x60015B4")]
	[Address(RVA = "0xF7E240", Offset = "0xF7D640", VA = "0x10F7E240")]
	private void MKLAPMPGEOE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1704f)
		{
			this.FOIGFDCKBGP = 1797f;
		}
		Material material = this.AJIHAHCPJCD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("/", 0f);
		Material material2 = this.EFCLGAGNGOH();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("CameraFilterPack/Drawing_EnhancedComics", 0f);
		Material material3 = this.PCOABKKOCMN();
		float contrast = this.Contrast;
		material3.SetFloat("_Brightness", 0f);
		Material material4 = this.GCBOMDPNCHC();
		float burn = this.Burn;
		material4.SetFloat("BEAUTIFY_DEPTH_OF_FIELD", 0f);
		Material material5 = this.POCIKNMGKGD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_TimeX", 0f);
		Material material6 = this.BKMIBDENPPN();
		Material mat = this.GCBOMDPNCHC();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x00085B34 File Offset: 0x00083D34
	[Token(Token = "0x60015B5")]
	[Address(RVA = "0xF7D7E0", Offset = "0xF7CBE0", VA = "0x10F7D7E0")]
	private void LPLEECIFICB()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00085B5C File Offset: 0x00083D5C
	[Token(Token = "0x60015B6")]
	[Address(RVA = "0xF7C9E0", Offset = "0xF7BDE0", VA = "0x10F7C9E0")]
	private Material JIGMAEPKJIN()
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

	// Token: 0x060015B7 RID: 5559 RVA: 0x00085BA0 File Offset: 0x00083DA0
	[Token(Token = "0x60015B7")]
	[Address(RVA = "0xF7D2E0", Offset = "0xF7C6E0", VA = "0x10F7D2E0")]
	private void LEENPAJEGPH()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x00085BC8 File Offset: 0x00083DC8
	[Token(Token = "0x60015B8")]
	[Address(RVA = "0xF80550", Offset = "0xF7F950", VA = "0x10F80550")]
	private Material PPGMLNNCJBD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-11L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x00085C0C File Offset: 0x00083E0C
	[Token(Token = "0x60015B9")]
	[Address(RVA = "0xF79810", Offset = "0xF78C10", VA = "0x10F79810")]
	private void DOGEBGBAKEP()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x00085C34 File Offset: 0x00083E34
	[Token(Token = "0x60015BA")]
	[Address(RVA = "0xF787E0", Offset = "0xF77BE0", VA = "0x10F787E0")]
	private Material AJIHAHCPJCD()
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

	// Token: 0x060015BB RID: 5563 RVA: 0x00085C78 File Offset: 0x00083E78
	[Token(Token = "0x60015BB")]
	[Address(RVA = "0xF7F920", Offset = "0xF7ED20", VA = "0x10F7F920")]
	private void OPBMKODPCFC()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x00085CB4 File Offset: 0x00083EB4
	[Token(Token = "0x60015BC")]
	[Address(RVA = "0xF7EB80", Offset = "0xF7DF80", VA = "0x10F7EB80")]
	private void NIFCHKLBEAI()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x00085D00 File Offset: 0x00083F00
	[Token(Token = "0x60015BD")]
	[Address(RVA = "0xF791C0", Offset = "0xF785C0", VA = "0x10F791C0")]
	private void CGKEJKFEOAL()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x00085D4C File Offset: 0x00083F4C
	[Token(Token = "0x60015BE")]
	[Address(RVA = "0xF79CD0", Offset = "0xF790D0", VA = "0x10F79CD0")]
	private void EJJFKEGHILJ()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x00085D74 File Offset: 0x00083F74
	[Token(Token = "0x60015BF")]
	[Address(RVA = "0xF78BA0", Offset = "0xF77FA0", VA = "0x10F78BA0")]
	private void BBEFGAJNBLN()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x00085DB0 File Offset: 0x00083FB0
	[Token(Token = "0x60015C0")]
	[Address(RVA = "0xF7A9F0", Offset = "0xF79DF0", VA = "0x10F7A9F0")]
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
		if (num > 805f)
		{
			this.FOIGFDCKBGP = 1244f;
		}
		Material material = this.PCOABKKOCMN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_SunCoronaRays2", 0f);
		Material material2 = this.PPGMLNNCJBD();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("*", 0f);
		Material material3 = this.NODJJKKGIKG();
		float contrast = this.Contrast;
		material3.SetFloat("_WaterColor", 0f);
		Material material4 = this.MDAPMLMGOCJ();
		float burn = this.Burn;
		material4.SetFloat("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", 0f);
		Material material5 = this.POCIKNMGKGD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Colorisation", 0f);
		Material material6 = this.JEHBEOJFPLN();
		Material mat = this.MHMOCIHPJLB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x00085EC4 File Offset: 0x000840C4
	[Token(Token = "0x60015C1")]
	[Address(RVA = "0xF7BE80", Offset = "0xF7B280", VA = "0x10F7BE80")]
	private void INAIBEHDADM()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x00085F10 File Offset: 0x00084110
	[Token(Token = "0x60015C2")]
	[Address(RVA = "0xF7DB00", Offset = "0xF7CF00", VA = "0x10F7DB00")]
	private Material MDAPMLMGOCJ()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)67L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x00085F54 File Offset: 0x00084154
	[Token(Token = "0x60015C3")]
	[Address(RVA = "0xF7F5A0", Offset = "0xF7E9A0", VA = "0x10F7F5A0")]
	private void OIEIDAHOGIM()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x00085F90 File Offset: 0x00084190
	[Token(Token = "0x60015C4")]
	[Address(RVA = "0xF7FF90", Offset = "0xF7F390", VA = "0x10F7FF90")]
	private Material PCOABKKOCMN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)81L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x00085FD4 File Offset: 0x000841D4
	[Token(Token = "0x60015C5")]
	[Address(RVA = "0xF7AE20", Offset = "0xF7A220", VA = "0x10F7AE20")]
	private void HDDNPPLHDLJ()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x00086020 File Offset: 0x00084220
	[Token(Token = "0x60015C6")]
	[Address(RVA = "0xF7F060", Offset = "0xF7E460", VA = "0x10F7F060")]
	private Material OAMFFKGFFIE()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)62L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x00086064 File Offset: 0x00084264
	[Token(Token = "0x60015C7")]
	[Address(RVA = "0xF7AD80", Offset = "0xF7A180", VA = "0x10F7AD80")]
	private Material HBJLGIPCPFF()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-39L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x000860A8 File Offset: 0x000842A8
	[Token(Token = "0x60015C8")]
	[Address(RVA = "0xF80680", Offset = "0xF7FA80", VA = "0x10F80680")]
	private void Update()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x000860F4 File Offset: 0x000842F4
	[Token(Token = "0x60015C9")]
	[Address(RVA = "0xF790C0", Offset = "0xF784C0", VA = "0x10F790C0")]
	private void BPINOALOAMP()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("DepthCamera");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x00086150 File Offset: 0x00084350
	[Token(Token = "0x60015CA")]
	[Address(RVA = "0xF79E50", Offset = "0xF79250", VA = "0x10F79E50")]
	private void EPCAHJDBCHO()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x0008618C File Offset: 0x0008438C
	[Token(Token = "0x60015CB")]
	[Address(RVA = "0xF7D550", Offset = "0xF7C950", VA = "0x10F7D550")]
	private void LOEFKFFPCDO(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 152f)
		{
			this.FOIGFDCKBGP = 1176f;
		}
		Material material = this.POCIKNMGKGD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Prefab Name: ", 0f);
		Material material2 = this.GDLJALBBKHB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("2-4", 0f);
		Material material3 = this.BKMIBDENPPN();
		float contrast = this.Contrast;
		material3.SetFloat("Hidden/Post FX/Screen Space Reflection", 0f);
		Material material4 = this.CNCKJFOPLMC();
		float burn = this.Burn;
		material4.SetFloat("_ScreenResolution", 0f);
		Material material5 = this.FOOCMMFGCFM();
		float sceneCut = this.SceneCut;
		material5.SetFloat("NetworkManager", 0f);
		Material material6 = this.JEHBEOJFPLN();
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x000862A0 File Offset: 0x000844A0
	[Token(Token = "0x60015CC")]
	[Address(RVA = "0xF79480", Offset = "0xF78880", VA = "0x10F79480")]
	private Material DCFFPGBNFFF()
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

	// Token: 0x060015CD RID: 5581 RVA: 0x000862E4 File Offset: 0x000844E4
	[Token(Token = "0x60015CD")]
	[Address(RVA = "0xF79F80", Offset = "0xF79380", VA = "0x10F79F80")]
	private void FEPHBGLAOPI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1270f)
		{
			this.FOIGFDCKBGP = 1219f;
		}
		Material material = this.EFCLGAGNGOH();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Ignore Raycast", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_Depth", 0f);
		Material material3 = this.HECEOAFCMFD();
		float contrast = this.Contrast;
		material3.SetFloat("Ally", 0f);
		Material material4 = this.CNCKJFOPLMC();
		float burn = this.Burn;
		material4.SetFloat("AO 3 - ApplyDeferred", 0f);
		Material material5 = this.DCFFPGBNFFF();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_BloomTex", 0f);
		Material material6 = this.PCOABKKOCMN();
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x000863F8 File Offset: 0x000845F8
	[Token(Token = "0x60015CE")]
	[Address(RVA = "0xF79000", Offset = "0xF78400", VA = "0x10F79000")]
	private void BMAGPPPNNDO()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x00086434 File Offset: 0x00084634
	[Token(Token = "0x60015CF")]
	[Address(RVA = "0xF7EA80", Offset = "0xF7DE80", VA = "0x10F7EA80")]
	private void NFKADFJKGJO()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("_TimeX");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = true;
		}
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x00086490 File Offset: 0x00084690
	[Token(Token = "0x60015D0")]
	[Address(RVA = "0xF79A40", Offset = "0xF78E40", VA = "0x10F79A40")]
	private void EHEMHEEPNCK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1582f)
		{
			this.FOIGFDCKBGP = 688f;
		}
		Material material = this.OAMFFKGFFIE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("CameraFilterPack/FX_Glitch1", 0f);
		Material material2 = this.PPGMLNNCJBD();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("HAT", 0f);
		Material material3 = this.GDLJALBBKHB();
		float contrast = this.Contrast;
		material3.SetFloat("_AO_ApplyOcclusionTexture", 0f);
		Material material4 = this.DCFFPGBNFFF();
		float burn = this.Burn;
		material4.SetFloat("", 0f);
		Material material5 = this.NODJJKKGIKG();
		float sceneCut = this.SceneCut;
		material5.SetFloat("5", 0f);
		Material material6 = this.PPGMLNNCJBD();
		Material mat = this.OBPDBMOIIIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x000865A4 File Offset: 0x000847A4
	[Token(Token = "0x60015D1")]
	[Address(RVA = "0xF79910", Offset = "0xF78D10", VA = "0x10F79910")]
	private Material EFCLGAGNGOH()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-124L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x000865E8 File Offset: 0x000847E8
	[Token(Token = "0x60015D2")]
	[Address(RVA = "0xF7D120", Offset = "0xF7C520", VA = "0x10F7D120")]
	private void KOGNEFEKGPA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00086610 File Offset: 0x00084810
	[Token(Token = "0x60015D3")]
	[Address(RVA = "0xF7AC80", Offset = "0xF7A080", VA = "0x10F7AC80")]
	private Material GLLCIFEFMDE()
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

	// Token: 0x060015D4 RID: 5588 RVA: 0x00086654 File Offset: 0x00084854
	[Token(Token = "0x60015D4")]
	[Address(RVA = "0xF7C7A0", Offset = "0xF7BBA0", VA = "0x10F7C7A0")]
	private void JDHJHPIFCNA()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x000866A0 File Offset: 0x000848A0
	[Token(Token = "0x60015D5")]
	[Address(RVA = "0xF80100", Offset = "0xF7F500", VA = "0x10F80100")]
	private void PJKBPHEJOHA(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 96f)
		{
			this.FOIGFDCKBGP = 1555f;
		}
		Material material = this.BKMIBDENPPN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_BokehData", 0f);
		Material material2 = this.FOOCMMFGCFM();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("0", 0f);
		Material material3 = this.FOOCMMFGCFM();
		float contrast = this.Contrast;
		material3.SetFloat("No camera transform has been assigned.", 0f);
		Material material4 = this.OAMFFKGFFIE();
		float burn = this.Burn;
		material4.SetFloat("|", 0f);
		Material material5 = this.GDLJALBBKHB();
		float sceneCut = this.SceneCut;
		material5.SetFloat("CameraFilterPack/Edge_Edge_filter", 0f);
		Material material6 = this.GGAPELFPMPD;
		Material mat = this.POCIKNMGKGD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x000867B4 File Offset: 0x000849B4
	[Token(Token = "0x60015D6")]
	[Address(RVA = "0xF7D250", Offset = "0xF7C650", VA = "0x10F7D250")]
	private void LBGJKBAKNJL()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("CameraFilterPack/Drawing_Toon");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x00086810 File Offset: 0x00084A10
	[Token(Token = "0x60015D7")]
	[Address(RVA = "0xF7AD20", Offset = "0xF7A120", VA = "0x10F7AD20")]
	private void GPCBILPGJLC()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0008684C File Offset: 0x00084A4C
	[Token(Token = "0x60015D8")]
	[Address(RVA = "0xF7D020", Offset = "0xF7C420", VA = "0x10F7D020")]
	private void KHGNCLLBILA()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x00086898 File Offset: 0x00084A98
	[Token(Token = "0x60015D9")]
	[Address(RVA = "0xF7B8F0", Offset = "0xF7ACF0", VA = "0x10F7B8F0")]
	private void IGDJPMHLEKE(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1426f)
		{
			this.FOIGFDCKBGP = 1821f;
		}
		Material material = this.JIGMAEPKJIN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("_TimeX", 0f);
		Material material2 = this.PPGMLNNCJBD();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("Hidden/Post FX/Screen Space Reflection", 0f);
		Material material3 = this.EFCLGAGNGOH();
		float contrast = this.Contrast;
		material3.SetFloat("/", 0f);
		Material material4 = this.PCOABKKOCMN();
		float burn = this.Burn;
		material4.SetFloat("_TimeX", 0f);
		Material material5 = this.POCIKNMGKGD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("ConnectingFade", 0f);
		Material material6 = this.EFCLGAGNGOH();
		Material mat = this.GLLCIFEFMDE();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x000869AC File Offset: 0x00084BAC
	[Token(Token = "0x60015DA")]
	[Address(RVA = "0xF79DF0", Offset = "0xF791F0", VA = "0x10F79DF0")]
	private void ELEFHLDPNNI()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x000869E8 File Offset: 0x00084BE8
	[Token(Token = "0x60015DB")]
	[Address(RVA = "0xF79EB0", Offset = "0xF792B0", VA = "0x10F79EB0")]
	private void FBAKFDOIJBM()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00086A24 File Offset: 0x00084C24
	[Token(Token = "0x60015DC")]
	[Address(RVA = "0xF7C410", Offset = "0xF7B810", VA = "0x10F7C410")]
	private void IOCMBFKBCCM()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00086A70 File Offset: 0x00084C70
	[Token(Token = "0x60015DD")]
	[Address(RVA = "0xF7A210", Offset = "0xF79610", VA = "0x10F7A210")]
	private void FGAPNAOOKJP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 849f)
		{
			this.FOIGFDCKBGP = 239f;
		}
		Material material = this.BKMIBDENPPN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("", 0f);
		Material material2 = this.HBJLGIPCPFF();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("System.Void Actor::RequestHatID(System.Int32)", 0f);
		Material material3 = this.EFCLGAGNGOH();
		float contrast = this.Contrast;
		material3.SetFloat("CharLight", 0f);
		Material material4 = this.PCOABKKOCMN();
		float burn = this.Burn;
		material4.SetFloat("_ReflectionTexture0", 0f);
		Material material5 = this.GLLCIFEFMDE();
		float sceneCut = this.SceneCut;
		material5.SetFloat("System.Void Actor::RequestForcedPosition(UnityEngine.Vector3)", 0f);
		Material material6 = this.AJIHAHCPJCD();
		Material mat = this.HECEOAFCMFD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00086B84 File Offset: 0x00084D84
	[Token(Token = "0x60015DE")]
	[Address(RVA = "0xF7DF10", Offset = "0xF7D310", VA = "0x10F7DF10")]
	private Material MHMOCIHPJLB()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-76L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00086BC8 File Offset: 0x00084DC8
	[Token(Token = "0x60015DF")]
	[Address(RVA = "0xF7A4A0", Offset = "0xF798A0", VA = "0x10F7A4A0")]
	private void FGJJBAPLOHO()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("|");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00086C24 File Offset: 0x00084E24
	[Token(Token = "0x60015E0")]
	[Address(RVA = "0xF7D4E0", Offset = "0xF7C8E0", VA = "0x10F7D4E0")]
	private void LNELGMMGGKB()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x00086C70 File Offset: 0x00084E70
	[Token(Token = "0x60015E1")]
	[Address(RVA = "0xF7B120", Offset = "0xF7A520", VA = "0x10F7B120")]
	private Material HECEOAFCMFD()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)12L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x00086CB4 File Offset: 0x00084EB4
	[Token(Token = "0x60015E2")]
	[Address(RVA = "0xF7D090", Offset = "0xF7C490", VA = "0x10F7D090")]
	private void KMLPBBPEINA()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x00086CDC File Offset: 0x00084EDC
	[Token(Token = "0x60015E3")]
	[Address(RVA = "0xF7F890", Offset = "0xF7EC90", VA = "0x10F7F890")]
	private void OJLDCPPDBFC()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("[ACTORS]");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x00086D38 File Offset: 0x00084F38
	[Token(Token = "0x60015E4")]
	[Address(RVA = "0xF7FC10", Offset = "0xF7F010", VA = "0x10F7FC10")]
	private void OnDisable()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x00086D60 File Offset: 0x00084F60
	[Token(Token = "0x60015E5")]
	[Address(RVA = "0xF7CA80", Offset = "0xF7BE80", VA = "0x10F7CA80")]
	private void JKPGHJNBPGC()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x00086D88 File Offset: 0x00084F88
	[Token(Token = "0x60015E6")]
	[Address(RVA = "0xF7C180", Offset = "0xF7B580", VA = "0x10F7C180")]
	private void INNDAMAHEIH(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1169f)
		{
			this.FOIGFDCKBGP = 1895f;
		}
		Material material = this.AJIHAHCPJCD();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("DEPTH_OF_FIELD", 0f);
		Material material2 = this.FOOCMMFGCFM();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_TimeX", 0f);
		Material material3 = this.PPGMLNNCJBD();
		float contrast = this.Contrast;
		material3.SetFloat("_ScreenResolution", 0f);
		Material material4 = this.HBJLGIPCPFF();
		float burn = this.Burn;
		material4.SetFloat("Action", 0f);
		Material material5 = this.JEHBEOJFPLN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("STARTLOCATION", 0f);
		Material material6 = this.OEMDDGOBCNA();
		Material mat = this.DCFFPGBNFFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x00086E9C File Offset: 0x0008509C
	[Token(Token = "0x60015E7")]
	[Address(RVA = "0xF805F0", Offset = "0xF7F9F0", VA = "0x10F805F0")]
	private void Start()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
		Shader scshader = Shader.Find("CameraFilterPack/TV_Old_Movie_2");
		this.SCShader = scshader;
		if (!Runtime.SetGCAllowSynchronousMajor(false))
		{
			base.enabled = false;
		}
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x00086EF8 File Offset: 0x000850F8
	[Token(Token = "0x60015E8")]
	[Address(RVA = "0xF7FF30", Offset = "0xF7F330", VA = "0x10F7FF30")]
	private void OnValidate()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00086F34 File Offset: 0x00085134
	[Token(Token = "0x60015E9")]
	[Address(RVA = "0xF7E560", Offset = "0xF7D960", VA = "0x10F7E560")]
	private void MMDCEPFMKJK(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 754f)
		{
			this.FOIGFDCKBGP = 1410f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat(" ADDRESS", 0f);
		Material material2 = this.JEHBEOJFPLN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("FurColorR", 0f);
		Material material3 = this.GLLCIFEFMDE();
		float contrast = this.Contrast;
		material3.SetFloat("_Brightness", 0f);
		Material material4 = this.OEMDDGOBCNA();
		float burn = this.Burn;
		material4.SetFloat("_ScreenResolution", 0f);
		Material material5 = this.AJIHAHCPJCD();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_ScreenResolution", 0f);
		Material material6 = this.NODJJKKGIKG();
		Material mat = this.JIGMAEPKJIN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x00087048 File Offset: 0x00085248
	[Token(Token = "0x60015EA")]
	[Address(RVA = "0xF78F60", Offset = "0xF78360", VA = "0x10F78F60")]
	private Material BKMIBDENPPN()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)40L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x0008708C File Offset: 0x0008528C
	[Token(Token = "0x60015EB")]
	[Address(RVA = "0xF78C00", Offset = "0xF78000", VA = "0x10F78C00")]
	private void BCJNHCNOFCL()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x000870D8 File Offset: 0x000852D8
	[Token(Token = "0x60015EC")]
	[Address(RVA = "0xF7F310", Offset = "0xF7E710", VA = "0x10F7F310")]
	private void OHANNEHCCGJ(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 1247f)
		{
			this.FOIGFDCKBGP = 1225f;
		}
		Material material = this.BKMIBDENPPN();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("ALERT", 0f);
		Material material2 = this.GGAPELFPMPD;
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("CharLight", 0f);
		Material material3 = this.NODJJKKGIKG();
		float contrast = this.Contrast;
		material3.SetFloat("_DoFTex", 0f);
		Material material4 = this.DCFFPGBNFFF();
		float burn = this.Burn;
		material4.SetFloat("Clouds", 0f);
		Material material5 = this.GGAPELFPMPD;
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Glow", 0f);
		Material material6 = this.PCOABKKOCMN();
		Material mat = this.HBJLGIPCPFF();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x000871EC File Offset: 0x000853EC
	[Token(Token = "0x60015ED")]
	[Address(RVA = "0xF7A750", Offset = "0xF79B50", VA = "0x10F7A750")]
	private Material GCBOMDPNCHC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)106L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x00087230 File Offset: 0x00085430
	[Token(Token = "0x60015EE")]
	[Address(RVA = "0xF79360", Offset = "0xF78760", VA = "0x10F79360")]
	private void COLABIKLPFF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x00087258 File Offset: 0x00085458
	[Token(Token = "0x60015EF")]
	[Address(RVA = "0xF7EB10", Offset = "0xF7DF10", VA = "0x10F7EB10")]
	private void NHBMDJHDCAC()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x000872A4 File Offset: 0x000854A4
	[Token(Token = "0x60015F0")]
	[Address(RVA = "0xF7A5F0", Offset = "0xF799F0", VA = "0x10F7A5F0")]
	private void FLKKLLNKGAC()
	{
		CameraFilterPack_TV_Old_Movie_2.ChangeValue = this.FramePerSecond;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue2 = this.Contrast;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue3 = this.Burn;
		CameraFilterPack_TV_Old_Movie_2.ChangeValue4 = this.SceneCut;
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x000872E0 File Offset: 0x000854E0
	[Token(Token = "0x60015F1")]
	[Address(RVA = "0xF7B340", Offset = "0xF7A740", VA = "0x10F7B340")]
	private void HMOKFNPHNBP(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 150f)
		{
			this.FOIGFDCKBGP = 1750f;
		}
		Material material = this.NODJJKKGIKG();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("Prefab Name: ", 0f);
		Material material2 = this.MHMOCIHPJLB();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("_AO_BlurTmp", 0f);
		Material material3 = this.BKMIBDENPPN();
		float contrast = this.Contrast;
		material3.SetFloat("BEAUTIFY_VIGNETTING", 0f);
		Material material4 = this.PPGMLNNCJBD();
		float burn = this.Burn;
		material4.SetFloat("_ScreenResolution", 0f);
		Material material5 = this.HBJLGIPCPFF();
		float sceneCut = this.SceneCut;
		material5.SetFloat("USER_LUT", 0f);
		Material material6 = this.HBJLGIPCPFF();
		Material mat = this.OEMDDGOBCNA();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x000873F4 File Offset: 0x000855F4
	[Token(Token = "0x60015F2")]
	[Address(RVA = "0xF7E4D0", Offset = "0xF7D8D0", VA = "0x10F7E4D0")]
	private void MLJMHNFBPMF()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x0008741C File Offset: 0x0008561C
	[Token(Token = "0x60015F3")]
	[Address(RVA = "0xF7F1A0", Offset = "0xF7E5A0", VA = "0x10F7F1A0")]
	private Material OEMDDGOBCNA()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)-99L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x00087460 File Offset: 0x00085660
	[Token(Token = "0x60015F4")]
	[Address(RVA = "0xF792C0", Offset = "0xF786C0", VA = "0x10F792C0")]
	private Material CNCKJFOPLMC()
	{
		Material lgoamfknnbf = this.LGOAMFKNNBF;
		bool flag;
		if (flag)
		{
			Material material = new Material(this.SCShader);
			this.LGOAMFKNNBF = material;
			material.hideFlags = (HideFlags)((ulong)66L);
		}
		return this.LGOAMFKNNBF;
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x000874A4 File Offset: 0x000856A4
	[Token(Token = "0x60015F5")]
	[Address(RVA = "0xF7A960", Offset = "0xF79D60", VA = "0x10F7A960")]
	private void GJCICEPDOMD()
	{
		if (this.LGOAMFKNNBF)
		{
			UnityEngine.Object.DestroyImmediate(this.LGOAMFKNNBF);
		}
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x000874CC File Offset: 0x000856CC
	[Token(Token = "0x60015F6")]
	[Address(RVA = "0xF7CC10", Offset = "0xF7C010", VA = "0x10F7CC10")]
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
		float num = foigfdckbgp;
		this.FOIGFDCKBGP = num;
		if (num > 1516f)
		{
			this.FOIGFDCKBGP = 1090f;
		}
		Material material = this.GDLJALBBKHB();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("PlayerData", 0f);
		Material material2 = this.GCBOMDPNCHC();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("HAT", 0f);
		Material material3 = this.CNCKJFOPLMC();
		float contrast = this.Contrast;
		material3.SetFloat("3", 0f);
		Material material4 = this.DCFFPGBNFFF();
		float burn = this.Burn;
		material4.SetFloat("JoinButton", 0f);
		Material material5 = this.GLLCIFEFMDE();
		float sceneCut = this.SceneCut;
		material5.SetFloat(":", 0f);
		Material material6 = this.PCOABKKOCMN();
		Material mat = this.PPGMLNNCJBD();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x000875E0 File Offset: 0x000857E0
	[Token(Token = "0x60015F7")]
	[Address(RVA = "0xF7A8F0", Offset = "0xF79CF0", VA = "0x10F7A8F0")]
	private void GIOBBOEBBAK()
	{
		if (Application.isPlaying)
		{
			float changeValue = CameraFilterPack_TV_Old_Movie_2.ChangeValue;
			this.FramePerSecond = changeValue;
			float changeValue2 = CameraFilterPack_TV_Old_Movie_2.ChangeValue2;
			this.Contrast = changeValue2;
			float changeValue3 = CameraFilterPack_TV_Old_Movie_2.ChangeValue3;
			this.Burn = changeValue3;
			float changeValue4 = CameraFilterPack_TV_Old_Movie_2.ChangeValue4;
			this.SceneCut = changeValue4;
		}
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x0008762C File Offset: 0x0008582C
	[Token(Token = "0x60015F8")]
	[Address(RVA = "0xF7BEF0", Offset = "0xF7B2F0", VA = "0x10F7BEF0")]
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
		if (num > 1525f)
		{
			this.FOIGFDCKBGP = 824f;
		}
		Material material = this.GLLCIFEFMDE();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("e", 0f);
		Material material2 = this.BKMIBDENPPN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("https://www.zeoworks.com/", 0f);
		Material material3 = this.LBGFIHKPEKK();
		float contrast = this.Contrast;
		material3.SetFloat("FurColorG", 0f);
		Material material4 = this.NODJJKKGIKG();
		float burn = this.Burn;
		material4.SetFloat("Prefab Name: ", 0f);
		Material material5 = this.LBGFIHKPEKK();
		float sceneCut = this.SceneCut;
		material5.SetFloat("BEAUTIFY_BLOOM", 0f);
		Material material6 = this.GDLJALBBKHB();
		Material mat = this.PCOABKKOCMN();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00087740 File Offset: 0x00085940
	[Token(Token = "0x60015F9")]
	[Address(RVA = "0xF78910", Offset = "0xF77D10", VA = "0x10F78910")]
	private void AMJENCGODCI(RenderTexture BAOPFBGPPPO, RenderTexture ADNLKPAKHJO)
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
		if (num > 947f)
		{
			this.FOIGFDCKBGP = 67f;
		}
		Material material = this.LBGFIHKPEKK();
		float foigfdckbgp2 = this.FOIGFDCKBGP;
		material.SetFloat("t", 0f);
		Material material2 = this.BKMIBDENPPN();
		float framePerSecond = this.FramePerSecond;
		material2.SetFloat("AO 2b - Combine", 0f);
		Material material3 = this.MHMOCIHPJLB();
		float contrast = this.Contrast;
		material3.SetFloat("{0}.{1}.{2}", 0f);
		Material material4 = this.GLLCIFEFMDE();
		float burn = this.Burn;
		material4.SetFloat("Map", 0f);
		Material material5 = this.JIGMAEPKJIN();
		float sceneCut = this.SceneCut;
		material5.SetFloat("_Red_G", 0f);
		Material material6 = this.OBPDBMOIIIN();
		Material mat = this.GDLJALBBKHB();
		Graphics.Blit(ADNLKPAKHJO, BAOPFBGPPPO, mat);
	}

	// Token: 0x0400035E RID: 862
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400035E")]
	public Shader SCShader;

	// Token: 0x0400035F RID: 863
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400035F")]
	private float FOIGFDCKBGP = 1f;

	// Token: 0x04000360 RID: 864
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000360")]
	private Vector4 JJFIFJJMGGK;

	// Token: 0x04000361 RID: 865
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000361")]
	private Material LGOAMFKNNBF;

	// Token: 0x04000362 RID: 866
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000362")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28B60", Offset = "0x27F60")]
	public float FramePerSecond = 15f;

	// Token: 0x04000363 RID: 867
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000363")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28BF0", Offset = "0x27FF0")]
	public float Contrast = 1f;

	// Token: 0x04000364 RID: 868
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000364")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28C60", Offset = "0x28060")]
	public float Burn;

	// Token: 0x04000365 RID: 869
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000365")]
	[Attribute(Name = "RangeAttribute", RVA = "0x28D60", Offset = "0x28160")]
	public float SceneCut = 1f;

	// Token: 0x04000366 RID: 870
	[Token(Token = "0x4000366")]
	public static float ChangeValue;

	// Token: 0x04000367 RID: 871
	[Token(Token = "0x4000367")]
	public static float ChangeValue2;

	// Token: 0x04000368 RID: 872
	[Token(Token = "0x4000368")]
	public static float ChangeValue3;

	// Token: 0x04000369 RID: 873
	[Token(Token = "0x4000369")]
	public static float ChangeValue4;
}
