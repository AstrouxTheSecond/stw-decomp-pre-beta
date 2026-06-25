using System;
using Cpp2IlInjected;
using UnityEngine;

namespace XFrameEffect
{
	// Token: 0x0200010E RID: 270
	[Token(Token = "0x200010E")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[Attribute(Name = "AddComponentMenu", RVA = "0x46250", Offset = "0x45650")]
	public class PostFrameCompositor : MonoBehaviour
	{
		// Token: 0x06002EA8 RID: 11944 RVA: 0x0010F00C File Offset: 0x0010D20C
		[Token(Token = "0x6002EA8")]
		[Address(RVA = "0xC310D0", Offset = "0xC304D0", VA = "0x10C310D0")]
		private void JPILGBFLAHE()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x0010F058 File Offset: 0x0010D258
		[Token(Token = "0x6002EA9")]
		[Address(RVA = "0xC30020", Offset = "0xC2F420", VA = "0x10C30020")]
		private void GBCGDFPPEEL()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("MILITARY");
			}
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x0010F07C File Offset: 0x0010D27C
		[Token(Token = "0x6002EAA")]
		[Address(RVA = "0xC32A60", Offset = "0xC31E60", VA = "0x10C32A60")]
		private void PGHNMFHOFEP()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("RPC SetMovement called on server.");
			}
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x0010F0A0 File Offset: 0x0010D2A0
		[Token(Token = "0x6002EAB")]
		[Address(RVA = "0xC304C0", Offset = "0xC2F8C0", VA = "0x10C304C0")]
		private void HGNBCGJGFIE()
		{
			Material material = new Material(Shader.Find("PlayerName"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-49L);
			Material material2 = new Material(Shader.Find("FurColorR"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)95L);
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x0010F0F8 File Offset: 0x0010D2F8
		[Token(Token = "0x6002EAC")]
		[Address(RVA = "0xC2EDC0", Offset = "0xC2E1C0", VA = "0x10C2EDC0")]
		private void DJACHDFJAHI()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x0010F144 File Offset: 0x0010D344
		[Token(Token = "0x6002EAD")]
		[Address(RVA = "0xC2E310", Offset = "0xC2D710", VA = "0x10C2E310")]
		private void AEDPGOFJKOD()
		{
			Material material = new Material(Shader.Find("_ScreenResolution"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-115L);
			Material material2 = new Material(Shader.Find("_UseIntersectionFoam"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)88L);
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x0010F19C File Offset: 0x0010D39C
		[Token(Token = "0x6002EAE")]
		[Address(RVA = "0xC2E3C0", Offset = "0xC2D7C0", VA = "0x10C2E3C0")]
		private void AGLBIIJAMMD()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x0010F200 File Offset: 0x0010D400
		[Token(Token = "0x6002EAF")]
		[Address(RVA = "0xC31E60", Offset = "0xC31260", VA = "0x10C31E60")]
		private void NEABOAEKPPL()
		{
			Material material = new Material(Shader.Find("Custards"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)10L);
			Material material2 = new Material(Shader.Find("_AO_Target_TexelSize"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-32L);
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x0010F258 File Offset: 0x0010D458
		[Token(Token = "0x6002EB0")]
		[Address(RVA = "0xC31530", Offset = "0xC30930", VA = "0x10C31530")]
		private void LEIAILPOLGN()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_Red_G");
			}
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x0010F27C File Offset: 0x0010D47C
		[Token(Token = "0x6002EB1")]
		[Address(RVA = "0xC30230", Offset = "0xC2F630", VA = "0x10C30230")]
		private void GJJHOLPNDIC()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x0010F2C8 File Offset: 0x0010D4C8
		[Token(Token = "0x6002EB2")]
		[Address(RVA = "0xC327E0", Offset = "0xC31BE0", VA = "0x10C327E0")]
		private void OnPostRender()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x0010F32C File Offset: 0x0010D52C
		[Token(Token = "0x6002EB3")]
		[Address(RVA = "0xC2E280", Offset = "0xC2D680", VA = "0x10C2E280")]
		private void ADLCPNGOOKI()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("Prefab Name: ");
			}
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x0010F350 File Offset: 0x0010D550
		[Token(Token = "0x6002EB4")]
		[Address(RVA = "0xC311C0", Offset = "0xC305C0", VA = "0x10C311C0")]
		private void KCBKDIILGLJ()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("BLOOM_LENS_DIRT");
			}
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x0010F374 File Offset: 0x0010D574
		[Token(Token = "0x6002EB5")]
		[Address(RVA = "0xC31F10", Offset = "0xC31310", VA = "0x10C31F10")]
		private void NHDLAHPNLIN()
		{
			Material material = new Material(Shader.Find("Command RequestScream called on client."));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-97L);
			Material material2 = new Material(Shader.Find("System.Void Actor::RequestMovement(UnityEngine.Vector3,System.Int32)"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-37L);
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x0010F3CC File Offset: 0x0010D5CC
		[Token(Token = "0x6002EB6")]
		[Address(RVA = "0xC2F3A0", Offset = "0xC2E7A0", VA = "0x10C2F3A0")]
		private void EDMEEAJDGLK()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x0010F418 File Offset: 0x0010D618
		[Token(Token = "0x6002EB7")]
		[Address(RVA = "0xC303D0", Offset = "0xC2F7D0", VA = "0x10C303D0")]
		private void HEGMLIOLPJC()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x0010F464 File Offset: 0x0010D664
		[Token(Token = "0x6002EB8")]
		[Address(RVA = "0xC32380", Offset = "0xC31780", VA = "0x10C32380")]
		private void OEBHPLBBLOO()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log(" Players in area");
			}
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x0010F488 File Offset: 0x0010D688
		[Token(Token = "0x6002EB9")]
		[Address(RVA = "0xC2E5F0", Offset = "0xC2D9F0", VA = "0x10C2E5F0")]
		private void APEDNGJGGEA()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x0010F4EC File Offset: 0x0010D6EC
		[Token(Token = "0x6002EBA")]
		[Address(RVA = "0xC31DD0", Offset = "0xC311D0", VA = "0x10C31DD0")]
		private void NCOFDHOMKBN()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("b");
			}
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x0010F510 File Offset: 0x0010D710
		[Token(Token = "0x6002EBB")]
		[Address(RVA = "0xC30C30", Offset = "0xC30030", VA = "0x10C30C30")]
		private void IEPGBPPLGBA()
		{
			Material material = new Material(Shader.Find("XFrame/XFrame Sharp"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-116L);
			Material material2 = new Material(Shader.Find("Is server, gotta disconnect everyone."));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-96L);
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x0010F568 File Offset: 0x0010D768
		[Token(Token = "0x6002EBC")]
		[Address(RVA = "0xC315C0", Offset = "0xC309C0", VA = "0x10C315C0")]
		private void LJCJBNIBJEM()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x0010F5B4 File Offset: 0x0010D7B4
		[Token(Token = "0x6002EBD")]
		[Address(RVA = "0xC2F310", Offset = "0xC2E710", VA = "0x10C2F310")]
		private void EBKHBALIGCA()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("Large");
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x0010F5D8 File Offset: 0x0010D7D8
		[Token(Token = "0x6002EBE")]
		[Address(RVA = "0xC2E9B0", Offset = "0xC2DDB0", VA = "0x10C2E9B0")]
		private void BNADOBELFCG()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x0010F624 File Offset: 0x0010D824
		[Token(Token = "0x6002EBF")]
		[Address(RVA = "0xC2EB30", Offset = "0xC2DF30", VA = "0x10C2EB30")]
		private void CKGEJLJMCCH()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x0010F670 File Offset: 0x0010D870
		[Token(Token = "0x6002EC0")]
		[Address(RVA = "0xC32190", Offset = "0xC31590", VA = "0x10C32190")]
		private void OAKMLLGHJLP()
		{
			Material material = new Material(Shader.Find("StrafeSpeed"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)23L);
			Material material2 = new Material(Shader.Find("Enemy"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)71L);
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x0010F6C8 File Offset: 0x0010D8C8
		[Token(Token = "0x6002EC1")]
		[Address(RVA = "0xC2E920", Offset = "0xC2DD20", VA = "0x10C2E920")]
		private void BMCPMLOCEKI()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_FXColor");
			}
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x0010F6EC File Offset: 0x0010D8EC
		[Token(Token = "0x6002EC2")]
		[Address(RVA = "0xC32CE0", Offset = "0xC320E0", VA = "0x10C32CE0")]
		private void Start()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("XFrameManager not initialized - add X-Frame to the main camera or remove XFrameCamera gameobject.");
			}
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x0010F710 File Offset: 0x0010D910
		[Token(Token = "0x6002EC3")]
		[Address(RVA = "0xC32730", Offset = "0xC31B30", VA = "0x10C32730")]
		private void OnEnable()
		{
			Material material = new Material(Shader.Find("XFrame/XFrame Default"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)52L);
			Material material2 = new Material(Shader.Find("XFrame/XFrame Sharp"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)52L);
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x0010F768 File Offset: 0x0010D968
		[Token(Token = "0x6002EC4")]
		[Address(RVA = "0xC2F730", Offset = "0xC2EB30", VA = "0x10C2F730")]
		private void EJMLLNLNMBE()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x0010F7B4 File Offset: 0x0010D9B4
		[Token(Token = "0x6002EC5")]
		[Address(RVA = "0xC30320", Offset = "0xC2F720", VA = "0x10C30320")]
		private void GMKNCIGKFNN()
		{
			Material material = new Material(Shader.Find("_Wavesspeed"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-10L);
			Material material2 = new Material(Shader.Find("_Red_B"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-37L);
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0010F80C File Offset: 0x0010DA0C
		[Token(Token = "0x6002EC6")]
		[Address(RVA = "0xC2F5D0", Offset = "0xC2E9D0", VA = "0x10C2F5D0")]
		private void EGFKMBKIFCJ()
		{
			Material material = new Material(Shader.Find("_WaveFoam"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)31L);
			Material material2 = new Material(Shader.Find("No waypoints have been assigned to 'MovingPlatform'!"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-44L);
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x0010F864 File Offset: 0x0010DA64
		[Token(Token = "0x6002EC7")]
		[Address(RVA = "0xC30A40", Offset = "0xC2FE40", VA = "0x10C30A40")]
		private void IBNFMDMLJEH()
		{
			Material material = new Material(Shader.Find("_CompareTex"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)51L);
			Material material2 = new Material(Shader.Find("_VignettingAspectRatio"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)33L);
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x0010F8BC File Offset: 0x0010DABC
		[Token(Token = "0x6002EC8")]
		[Address(RVA = "0xC2FAA0", Offset = "0xC2EEA0", VA = "0x10C2FAA0")]
		private void FDGMJMMDIIO()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x0010F920 File Offset: 0x0010DB20
		[Token(Token = "0x6002EC9")]
		[Address(RVA = "0xC30570", Offset = "0xC2F970", VA = "0x10C30570")]
		private void HHIKBEJEBFC()
		{
			Material material = new Material(Shader.Find("New scene! Do all requests here for syncing..."));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-87L);
			Material material2 = new Material(Shader.Find("x"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)72L);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x0010F978 File Offset: 0x0010DB78
		[Token(Token = "0x6002ECA")]
		[Address(RVA = "0xC30FE0", Offset = "0xC303E0", VA = "0x10C30FE0")]
		private void JNDLHEDHFLN()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x0010F9C4 File Offset: 0x0010DBC4
		[Token(Token = "0x6002ECB")]
		[Address(RVA = "0xC30CE0", Offset = "0xC300E0", VA = "0x10C30CE0")]
		private void IOPKCHAODFD()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_Value2");
			}
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x0010F9E8 File Offset: 0x0010DBE8
		[Token(Token = "0x6002ECC")]
		[Address(RVA = "0xC32070", Offset = "0xC31470", VA = "0x10C32070")]
		private void NOELEADLHPM()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_AO_TemporalAccum_");
			}
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x0010FA0C File Offset: 0x0010DC0C
		[Token(Token = "0x6002ECD")]
		[Address(RVA = "0xC30620", Offset = "0xC2FA20", VA = "0x10C30620")]
		private void HJEECMCLKAM()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x0010FA70 File Offset: 0x0010DC70
		[Token(Token = "0x6002ECE")]
		[Address(RVA = "0xC32410", Offset = "0xC31810", VA = "0x10C32410")]
		private void OFIAINIOACF()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x0010FABC File Offset: 0x0010DCBC
		[Token(Token = "0x6002ECF")]
		[Address(RVA = "0xC30E00", Offset = "0xC30200", VA = "0x10C30E00")]
		private void JBBBKDNKIOA()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x0010FB08 File Offset: 0x0010DD08
		[Token(Token = "0x6002ED0")]
		[Address(RVA = "0xC32C30", Offset = "0xC32030", VA = "0x10C32C30")]
		private void PNIBALHANDM()
		{
			Material material = new Material(Shader.Find("Player"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)34L);
			Material material2 = new Material(Shader.Find("_Bloom"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-101L);
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x0010FB60 File Offset: 0x0010DD60
		[Token(Token = "0x6002ED1")]
		[Address(RVA = "0xC2EEB0", Offset = "0xC2E2B0", VA = "0x10C2EEB0")]
		private void DOGEBGBAKEP()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x0010FBAC File Offset: 0x0010DDAC
		[Token(Token = "0x6002ED2")]
		[Address(RVA = "0xC2E870", Offset = "0xC2DC70", VA = "0x10C2E870")]
		private void BHIGEDFEIKG()
		{
			Material material = new Material(Shader.Find("_BloomWeights2"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-35L);
			Material material2 = new Material(Shader.Find(""));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)16L);
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x0010FC04 File Offset: 0x0010DE04
		[Token(Token = "0x6002ED3")]
		[Address(RVA = "0xC2E500", Offset = "0xC2D900", VA = "0x10C2E500")]
		private void APAHOIALPOB()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x0010FC50 File Offset: 0x0010DE50
		[Token(Token = "0x6002ED4")]
		[Address(RVA = "0xC2F680", Offset = "0xC2EA80", VA = "0x10C2F680")]
		private void EIGDACFHDNJ()
		{
			Material material = new Material(Shader.Find("_TimeX"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-103L);
			Material material2 = new Material(Shader.Find("_CompareTex"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-86L);
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x0010FCA8 File Offset: 0x0010DEA8
		[Token(Token = "0x6002ED5")]
		[Address(RVA = "0xC32640", Offset = "0xC31A40", VA = "0x10C32640")]
		private void OnDisable()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x0010FCF4 File Offset: 0x0010DEF4
		[Token(Token = "0x6002ED6")]
		[Address(RVA = "0xC31740", Offset = "0xC30B40", VA = "0x10C31740")]
		private void LOFBKHJHPNM()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED7 RID: 11991 RVA: 0x0010FD40 File Offset: 0x0010DF40
		[Token(Token = "0x6002ED7")]
		[Address(RVA = "0xC2E1F0", Offset = "0xC2D5F0", VA = "0x10C2E1F0")]
		private void AAGBMECLONA()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("[AmplifyOcclusion] System does not support CopyTexture. CacheAware will be disabled.");
			}
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x0010FD64 File Offset: 0x0010DF64
		[Token(Token = "0x6002ED8")]
		[Address(RVA = "0xC31440", Offset = "0xC30840", VA = "0x10C31440")]
		private void LEENPAJEGPH()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x0010FDB0 File Offset: 0x0010DFB0
		[Token(Token = "0x6002ED9")]
		[Address(RVA = "0xC2FEE0", Offset = "0xC2F2E0", VA = "0x10C2FEE0")]
		private void FODFKOCNBLK()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x0010FE14 File Offset: 0x0010E014
		[Token(Token = "0x6002EDA")]
		[Address(RVA = "0xC2F820", Offset = "0xC2EC20", VA = "0x10C2F820")]
		private void EKONCLONDKE()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x0010FE78 File Offset: 0x0010E078
		[Token(Token = "0x6002EDB")]
		[Address(RVA = "0xC319B0", Offset = "0xC30DB0", VA = "0x10C319B0")]
		private void MICDHENNAMK()
		{
			Material material = new Material(Shader.Find("FurColorB"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-122L);
			Material material2 = new Material(Shader.Find("Prefab Name: "));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-68L);
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x0010FED0 File Offset: 0x0010E0D0
		[Token(Token = "0x6002EDC")]
		[Address(RVA = "0xC2E7C0", Offset = "0xC2DBC0", VA = "0x10C2E7C0")]
		private void BFAKFEHBNNE()
		{
			Material material = new Material(Shader.Find("Quality level changed to "));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)51L);
			Material material2 = new Material(Shader.Find("_ScreenResolution"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-122L);
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x0010FF28 File Offset: 0x0010E128
		[Token(Token = "0x6002EDD")]
		[Address(RVA = "0xC2FBE0", Offset = "0xC2EFE0", VA = "0x10C2FBE0")]
		private void FDINIDGBLOA()
		{
			Material material = new Material(Shader.Find("VictoryText"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-88L);
			Material material2 = new Material(Shader.Find("1"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-4L);
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x0010FF80 File Offset: 0x0010E180
		[Token(Token = "0x6002EDE")]
		[Address(RVA = "0xC30B80", Offset = "0xC2FF80", VA = "0x10C30B80")]
		private void IEGIFENALGE()
		{
			Material material = new Material(Shader.Find("_NormalTiling"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-69L);
			Material material2 = new Material(Shader.Find("CloseRoomButton"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)43L);
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x0010FFD8 File Offset: 0x0010E1D8
		[Token(Token = "0x6002EDF")]
		[Address(RVA = "0xC32100", Offset = "0xC31500", VA = "0x10C32100")]
		private void NPPKJHBNGHK()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("SWS_OpacityMask");
			}
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x0010FFFC File Offset: 0x0010E1FC
		[Token(Token = "0x6002EE0")]
		[Address(RVA = "0xC2ECD0", Offset = "0xC2E0D0", VA = "0x10C2ECD0")]
		private void DDFHIDLLHLG()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x00110048 File Offset: 0x0010E248
		[Token(Token = "0x6002EE1")]
		[Address(RVA = "0xC2F220", Offset = "0xC2E620", VA = "0x10C2F220")]
		private void EBFJIDEAONJ()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x00110094 File Offset: 0x0010E294
		[Token(Token = "0x6002EE2")]
		[Address(RVA = "0xC2FE30", Offset = "0xC2F230", VA = "0x10C2FE30")]
		private void FMCFKNPHFFM()
		{
			Material material = new Material(Shader.Find("COLOR_GRADING"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-80L);
			Material material2 = new Material(Shader.Find("_WaveSize"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)36L);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x001100EC File Offset: 0x0010E2EC
		[Token(Token = "0x6002EE3")]
		[Address(RVA = "0xC2FD80", Offset = "0xC2F180", VA = "0x10C2FD80")]
		private void FHGDJGBDLIL()
		{
			Material material = new Material(Shader.Find("|"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-124L);
			Material material2 = new Material(Shader.Find("_TimeX"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-123L);
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x00110144 File Offset: 0x0010E344
		[Token(Token = "0x6002EE4")]
		[Address(RVA = "0xC2E730", Offset = "0xC2DB30", VA = "0x10C2E730")]
		private void APLHJHIMOAH()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("Menu");
			}
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x00110168 File Offset: 0x0010E368
		[Token(Token = "0x6002EE5")]
		[Address(RVA = "0xC301A0", Offset = "0xC2F5A0", VA = "0x10C301A0")]
		private void GHMFGJIKOAH()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_MacroBlendDistance");
			}
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x0011018C File Offset: 0x0010E38C
		[Token(Token = "0x6002EE6")]
		[Address(RVA = "0xC30760", Offset = "0xC2FB60", VA = "0x10C30760")]
		private void HKHIBHNDGCF()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x001101D8 File Offset: 0x0010E3D8
		[Token(Token = "0x6002EE7")]
		[Address(RVA = "0xC31FC0", Offset = "0xC313C0", VA = "0x10C31FC0")]
		private void NILCDGAHOJG()
		{
			Material material = new Material(Shader.Find("Hue"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)118L);
			Material material2 = new Material(Shader.Find("_Red_R"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-97L);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x00110230 File Offset: 0x0010E430
		[Token(Token = "0x6002EE8")]
		[Address(RVA = "0xC30AF0", Offset = "0xC2FEF0", VA = "0x10C30AF0")]
		private void IEBCHMGKNFN()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_Contrast");
			}
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x00110254 File Offset: 0x0010E454
		[Token(Token = "0x6002EE9")]
		[Address(RVA = "0xC2F0E0", Offset = "0xC2E4E0", VA = "0x10C2F0E0")]
		private void DOMICNKEIBH()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x001102B8 File Offset: 0x0010E4B8
		[Token(Token = "0x6002EEA")]
		[Address(RVA = "0xC31A60", Offset = "0xC30E60", VA = "0x10C31A60")]
		private void MJJNMDJHLFK()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x0011031C File Offset: 0x0010E51C
		[Token(Token = "0x6002EEB")]
		[Address(RVA = "0xC31250", Offset = "0xC30650", VA = "0x10C31250")]
		private void KFCAANJCHLI()
		{
			Material material = new Material(Shader.Find("_ENABLE_SHADOWS"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)118L);
			Material material2 = new Material(Shader.Find("RPC SyncScream called on server."));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-21L);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x00110374 File Offset: 0x0010E574
		[Token(Token = "0x6002EEC")]
		[Address(RVA = "0xC2F9F0", Offset = "0xC2EDF0", VA = "0x10C2F9F0")]
		private void FCMNGMOMLND()
		{
			Material material = new Material(Shader.Find("PlayerName"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)5L);
			Material material2 = new Material(Shader.Find("Hue/Knob"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)116L);
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x001103C8 File Offset: 0x0010E5C8
		[Token(Token = "0x6002EED")]
		[Address(RVA = "0xC31300", Offset = "0xC30700", VA = "0x10C31300")]
		private void KHJHOMJALAJ()
		{
			Material material = new Material(Shader.Find("GameModeText"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)117L);
			Material material2 = new Material(Shader.Find("_BlurScale"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)84L);
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x00110420 File Offset: 0x0010E620
		[Token(Token = "0x6002EEE")]
		[Address(RVA = "0xC30EF0", Offset = "0xC302F0", VA = "0x10C30EF0")]
		private void JMFLEIEHBGO()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x0011046C File Offset: 0x0010E66C
		[Token(Token = "0x6002EEF")]
		[Address(RVA = "0xC31830", Offset = "0xC30C30", VA = "0x10C31830")]
		private void MBDBLMJMMDM()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x001104B8 File Offset: 0x0010E6B8
		[Token(Token = "0x6002EF0")]
		[Address(RVA = "0xC32500", Offset = "0xC31900", VA = "0x10C32500")]
		private void OMFHBACACBB()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x0011051C File Offset: 0x0010E71C
		[Token(Token = "0x6002EF1")]
		[Address(RVA = "0xC313B0", Offset = "0xC307B0", VA = "0x10C313B0")]
		private void LDGGALIDJLM()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("RPC SyncForcedPosition called on server.");
			}
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x00110540 File Offset: 0x0010E740
		[Token(Token = "0x6002EF2")]
		[Address(RVA = "0xC2F960", Offset = "0xC2ED60", VA = "0x10C2F960")]
		private void EPKEOFJMIAK()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("Command RequestTeleport called on client.");
			}
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x00110564 File Offset: 0x0010E764
		[Token(Token = "0x6002EF3")]
		[Address(RVA = "0xC300B0", Offset = "0xC2F4B0", VA = "0x10C300B0")]
		private void GGBOEMLOABA()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x001105B0 File Offset: 0x0010E7B0
		[Token(Token = "0x6002EF4")]
		[Address(RVA = "0xC30D70", Offset = "0xC30170", VA = "0x10C30D70")]
		private void JBAKDCIKMBK()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_GlobalStrength");
			}
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x001105D4 File Offset: 0x0010E7D4
		[Token(Token = "0x6002EF5")]
		[Address(RVA = "0xC30900", Offset = "0xC2FD00", VA = "0x10C30900")]
		private void HOBHGMJOCLP()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x00110638 File Offset: 0x0010E838
		[Token(Token = "0x6002EF6")]
		[Address(RVA = "0xC31D20", Offset = "0xC31120", VA = "0x10C31D20")]
		private void NCHJDAFLDLE()
		{
			Material material = new Material(Shader.Find("_UseIntersectionFoam"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)-24L);
			Material material2 = new Material(Shader.Find("|"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)20L);
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x00110690 File Offset: 0x0010E890
		[Token(Token = "0x6002EF7")]
		[Address(RVA = "0xC31BA0", Offset = "0xC30FA0", VA = "0x10C31BA0")]
		private void MNLCJNJHBJE()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("_ReflectionFresnel");
			}
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x001106B4 File Offset: 0x0010E8B4
		[Token(Token = "0x6002EF8")]
		[Address(RVA = "0xC316B0", Offset = "0xC30AB0", VA = "0x10C316B0")]
		private void LNAKPEOHKDA()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("Command RequestForcedPosition called on client.");
			}
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x001106D8 File Offset: 0x0010E8D8
		[Token(Token = "0x6002EF9")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public PostFrameCompositor()
		{
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x001106E8 File Offset: 0x0010E8E8
		[Token(Token = "0x6002EFA")]
		[Address(RVA = "0xC30850", Offset = "0xC2FC50", VA = "0x10C30850")]
		private void HKKDEJLIADL()
		{
			Material material = new Material(Shader.Find(" UNLOCKED"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)48L);
			Material material2 = new Material(Shader.Find("PlayerName"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)6L);
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x0011073C File Offset: 0x0010E93C
		[Token(Token = "0x6002EFB")]
		[Address(RVA = "0xC2F490", Offset = "0xC2E890", VA = "0x10C2F490")]
		private void EFPDNMJANGN()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x001107A0 File Offset: 0x0010E9A0
		[Token(Token = "0x6002EFC")]
		[Address(RVA = "0xC32AF0", Offset = "0xC31EF0", VA = "0x10C32AF0")]
		private void PMKFBOKHOGE()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x00110804 File Offset: 0x0010EA04
		[Token(Token = "0x6002EFD")]
		[Address(RVA = "0xC32920", Offset = "0xC31D20", VA = "0x10C32920")]
		private void PBFJOAGIPNM()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x00110868 File Offset: 0x0010EA68
		[Token(Token = "0x6002EFE")]
		[Address(RVA = "0xC31920", Offset = "0xC30D20", VA = "0x10C31920")]
		private void MDMBKPKFLBG()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("BEAUTIFY_LUT");
			}
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x0011088C File Offset: 0x0010EA8C
		[Token(Token = "0x6002EFF")]
		[Address(RVA = "0xC2EAA0", Offset = "0xC2DEA0", VA = "0x10C2EAA0")]
		private void BNGAOCKMLAP()
		{
			XFrameManager xframeManager = this.xFrameManager;
			bool flag;
			if (flag)
			{
				Debug.Log("CharLight");
			}
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x001108B0 File Offset: 0x0010EAB0
		[Token(Token = "0x6002F00")]
		[Address(RVA = "0xC2FC90", Offset = "0xC2F090", VA = "0x10C2FC90")]
		private void FGJMAKDIEAG()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x001108FC File Offset: 0x0010EAFC
		[Token(Token = "0x6002F01")]
		[Address(RVA = "0xC2EFA0", Offset = "0xC2E3A0", VA = "0x10C2EFA0")]
		private void DOILAFAKGEJ()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x00110960 File Offset: 0x0010EB60
		[Token(Token = "0x6002F02")]
		[Address(RVA = "0xC32240", Offset = "0xC31640", VA = "0x10C32240")]
		private void OBLMBPEIKNF()
		{
			if (this.xFrameManager._sharpen)
			{
			}
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (!flag)
			{
				XFrameManager xframeManager = this.xFrameManager;
				bool flag2;
				if (!flag2)
				{
					RenderTexture rt = this.xFrameManager.PGNEDEJDEKN;
					bool flag3;
					if (!flag3)
					{
						XFrameManager xframeManager2 = this.xFrameManager;
						if (xframeManager2._method != IDFFHKJBJCC.Disabled)
						{
							RenderTexture rt2 = xframeManager2.PGNEDEJDEKN;
						}
					}
				}
			}
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x001109C4 File Offset: 0x0010EBC4
		[Token(Token = "0x6002F03")]
		[Address(RVA = "0xC31C30", Offset = "0xC31030", VA = "0x10C31C30")]
		private void MPJHJOFDAII()
		{
			Material ajnkmjpadjb = this.AJNKMJPADJB;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(this.AJNKMJPADJB);
				this.AJNKMJPADJB = (ulong)0L;
			}
			Material dihkifhiboo = this.DIHKIFHIBOO;
			bool flag2;
			if (flag2)
			{
				UnityEngine.Object.DestroyImmediate(this.DIHKIFHIBOO);
				this.DIHKIFHIBOO = (ulong)0L;
			}
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x00110A10 File Offset: 0x0010EC10
		[Token(Token = "0x6002F04")]
		[Address(RVA = "0xC2EC20", Offset = "0xC2E020", VA = "0x10C2EC20")]
		private void CLEMNABJLIF()
		{
			Material material = new Material(Shader.Find("_TimeX"));
			this.AJNKMJPADJB = material;
			material.hideFlags = (HideFlags)((ulong)122L);
			Material material2 = new Material(Shader.Find("_USEINTERSECTIONFOAM_ON"));
			this.DIHKIFHIBOO = material2;
			material2.hideFlags = (HideFlags)((ulong)-116L);
		}

		// Token: 0x0400078C RID: 1932
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400078C")]
		[HideInInspector]
		public XFrameManager xFrameManager;

		// Token: 0x0400078D RID: 1933
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400078D")]
		private Material AJNKMJPADJB;

		// Token: 0x0400078E RID: 1934
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400078E")]
		private Material DIHKIFHIBOO;
	}
}
