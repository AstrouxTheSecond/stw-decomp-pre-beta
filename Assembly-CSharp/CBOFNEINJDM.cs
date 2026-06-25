using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x02000104 RID: 260
[Token(Token = "0x2000104")]
public static class CBOFNEINJDM
{
	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x000EF858 File Offset: 0x000EDA58
	[Token(Token = "0x17000099")]
	public static bool NBOEEGMFBLE
	{
		[Token(Token = "0x6002BF2")]
		[Address(RVA = "0xCEF8F0", Offset = "0xCEECF0", VA = "0x10CEF8F0")]
		get
		{
			return QualitySettings.activeColorSpace == ColorSpace.Linear;
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000EF870 File Offset: 0x000EDA70
	[Token(Token = "0x1700009A")]
	public static bool KBHPMGDMFDF
	{
		[Token(Token = "0x6002BF3")]
		[Address(RVA = "0xCEF4F0", Offset = "0xCEE8F0", VA = "0x10CEF4F0")]
		get
		{
			if (SystemInfo.graphicsShaderLevel < 50)
			{
			}
			return SystemInfo.supportsComputeShaders;
		}
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x000EF890 File Offset: 0x000EDA90
	[Token(Token = "0x1700009B")]
	public static Texture2D OBMJDGEEFOH
	{
		[Token(Token = "0x6002BF4")]
		[Address(RVA = "0xCEEFC0", Offset = "0xCEE3C0", VA = "0x10CEEFC0")]
		get
		{
			Texture2D omknlianmad = CBOFNEINJDM.OMKNLIANMAD;
			bool flag;
			if (!flag)
			{
				Texture2D omknlianmad2 = new Texture2D(1, 1, (TextureFormat)((ulong)5L), false);
				int omknlianmad3 = 0;
				CBOFNEINJDM.OMKNLIANMAD = omknlianmad2;
				Texture2D omknlianmad4 = CBOFNEINJDM.OMKNLIANMAD;
				CBOFNEINJDM.OMKNLIANMAD = omknlianmad3;
				CBOFNEINJDM.OMKNLIANMAD.Apply();
			}
			return CBOFNEINJDM.OMKNLIANMAD;
		}
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x000EF8E0 File Offset: 0x000EDAE0
	[Token(Token = "0x1700009C")]
	public static Mesh ELIDLLDHOFB
	{
		[Token(Token = "0x6002BF5")]
		[Address(RVA = "0xCEF0E0", Offset = "0xCEE4E0", VA = "0x10CEF0E0")]
		get
		{
			Mesh mndcpgidhdp = CBOFNEINJDM.MNDCPGIDHDP;
			bool flag;
			if (!flag)
			{
				Vector3[] array = new Vector3[4];
				array[2] = array;
				array[5] = array;
				array[8] = array;
				if (array.Length <= 3)
				{
					throw new IndexOutOfRangeException();
				}
				array[11] = array;
				Vector2[] array2 = new Vector2[4];
				int num = 0;
				array2[0] = num;
				int num2 = 0;
				ulong num4;
				ulong num3 = num4;
				array2[2] = num2;
				array2[3] = num3;
				int num5 = 0;
				array2[4] = num5;
				array2[5] = num3;
				int num6 = 0;
				ulong num8;
				ulong num7 = num8;
				if (array2.Length <= 3)
				{
					throw new IndexOutOfRangeException();
				}
				array2[6] = num6;
				array2[7] = num7;
				int[] array3 = new int[6];
				RuntimeHelpers.InitializeArray(array3, fieldof(<PrivateImplementationDetails>.C90F38A020811481753795774EB5AF353F414C59).FieldHandle);
				CBOFNEINJDM.MNDCPGIDHDP = new Mesh
				{
					vertices = array,
					uv = array2,
					triangles = array3
				};
				CBOFNEINJDM.MNDCPGIDHDP.RecalculateNormals();
				CBOFNEINJDM.MNDCPGIDHDP.RecalculateBounds();
			}
			return CBOFNEINJDM.MNDCPGIDHDP;
		}
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x000EFA28 File Offset: 0x000EDC28
	[Token(Token = "0x6002BF6")]
	[Address(RVA = "0xCEF760", Offset = "0xCEEB60", VA = "0x10CEF760")]
	public static void KKCMFLGHNLL(Material GGAPELFPMPD, int PPPFAGFCHAN)
	{
		do
		{
			GL.PushMatrix();
			GL.LoadOrtho();
		}
		while (GGAPELFPMPD == 0);
		bool flag = GGAPELFPMPD.SetPass(PPPFAGFCHAN);
		GL.Begin(5);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(0f, 0f, 0f);
		GL.TexCoord2(0f, 0f);
		GL.TexCoord2(0f, 0f);
		GL.TexCoord2(0f, 0f);
		GL.End();
		GL.PopMatrix();
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x000EFAAC File Offset: 0x000EDCAC
	[Token(Token = "0x6002BF7")]
	[Address(RVA = "0xCEF510", Offset = "0xCEE910", VA = "0x10CEF510")]
	public static void IKGCJNDGIMG(Texture DIJGMPMCAGF, RenderTexture IAEBEHKHHPL, Material GGAPELFPMPD, int PPPFAGFCHAN, bool PCIEIONBOAF = true, bool FAMLNPDANBO = false)
	{
		RenderTexture active = RenderTexture.GetActive();
		RenderTexture.SetActive(IAEBEHKHHPL);
		Rect zero = Rect.zero;
		GL.PushMatrix();
		GL.LoadOrtho();
		GGAPELFPMPD.SetTexture("_MainTex", DIJGMPMCAGF);
		bool flag = GGAPELFPMPD.SetPass(PPPFAGFCHAN);
		GL.Begin(5);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(0f, 0f, 0f);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(0f, 0f, 0f);
		GL.TexCoord2(0f, PCIEIONBOAF);
		GL.TexCoord2(0f, 0f);
		GL.End();
		GL.PopMatrix();
		RenderTexture.SetActive(active);
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x000EFB68 File Offset: 0x000EDD68
	[Token(Token = "0x6002BF8")]
	[Address(RVA = "0xCEF6E0", Offset = "0xCEEAE0", VA = "0x10CEF6E0")]
	public static void KKCKKOBDBJK(UnityEngine.Object EJHILPCIFDP)
	{
		bool flag;
		if (flag)
		{
			UnityEngine.Object.Destroy(EJHILPCIFDP);
			return;
		}
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x000EFB80 File Offset: 0x000EDD80
	[Token(Token = "0x6002BF9")]
	[Address(RVA = "0xCEF8B0", Offset = "0xCEECB0", VA = "0x10CEF8B0")]
	public static void NGJJAHBJBEO()
	{
	}

	// Token: 0x04000614 RID: 1556
	[Token(Token = "0x4000614")]
	private static Texture2D OMKNLIANMAD;

	// Token: 0x04000615 RID: 1557
	[Token(Token = "0x4000615")]
	private static Mesh MNDCPGIDHDP;
}
