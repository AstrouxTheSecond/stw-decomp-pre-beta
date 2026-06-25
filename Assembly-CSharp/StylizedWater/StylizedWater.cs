using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace StylizedWater
{
	// Token: 0x02000153 RID: 339
	[Token(Token = "0x2000153")]
	[ExecuteInEditMode]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4C630", Offset = "0x4BA30")]
	[RequireComponent(typeof(MeshRenderer))]
	public class StylizedWater : MonoBehaviour
	{
		// Token: 0x06003937 RID: 14647 RVA: 0x0013B468 File Offset: 0x00139668
		[Token(Token = "0x6003937")]
		[Address(RVA = "0xED0820", Offset = "0xECFC20", VA = "0x10ED0820")]
		public void MMPGDGPKFHF()
		{
			if (!this.enableMaskRendering)
			{
				this.IECMPDFPDBI();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.KHGJKOIEJHC();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.KGBOEDJMIBL();
				this.MALFJIHOIGA();
				return;
			}
			this.ABMBAIGFGGN();
			this.MALFJIHOIGA();
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003938")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void IAFNBANJMNJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x0013B4E8 File Offset: 0x001396E8
		[Token(Token = "0x6003939")]
		[Address(RVA = "0xED6F80", Offset = "0xED6380", VA = "0x10ED6F80")]
		public void SetProperties()
		{
			if (!this.enableMaskRendering)
			{
				this.CFAEEDGJCCC();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.KHGJKOIEJHC();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.KGBOEDJMIBL();
				this.AINDKGJBINL();
				return;
			}
			this.NDJKAELFNCH();
			this.AINDKGJBINL();
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x0013B568 File Offset: 0x00139768
		[Token(Token = "0x600393A")]
		[Address(RVA = "0xED4CB0", Offset = "0xED40B0", VA = "0x10ED4CB0")]
		public void OPMGDNNCMIF()
		{
			if (!this.enableMaskRendering)
			{
				this.JNBHJGLIDMG();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.DMLHMINMALM();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
				bool flag2;
				if (flag2)
				{
					StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = jjcklgaphdb;
					this.EBFMMMMBOKE();
					return;
				}
			}
			else
			{
				this.MMNMHDCBBLF();
			}
			this.EBFMMMMBOKE();
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x0013B608 File Offset: 0x00139808
		[Token(Token = "0x600393B")]
		[Address(RVA = "0xEC8420", Offset = "0xEC7820", VA = "0x10EC8420")]
		public void GBGCKGNDJFN()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.SetProperties();
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600393C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void MCIMABEBOHO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x0013B638 File Offset: 0x00139838
		[Token(Token = "0x600393D")]
		[Address(RVA = "0xEBF780", Offset = "0xEBEB80", VA = "0x10EBF780")]
		private void BAJGEDKFOEP()
		{
			if (this.material)
			{
				if (this.shadermap)
				{
					Material material = this.material;
				}
				Material material2;
				if (this.normals)
				{
					material2 = this.material;
				}
				if (material2 != 0)
				{
					if (material2 != 0)
					{
						if (material2 != 0)
						{
							goto IL_9B;
						}
						this.material.EnableKeyword("_ScreenResolution");
						Material material3 = this.material;
					}
					this.material.DisableKeyword("_Value3");
					Material material4 = this.material;
				}
				this.material.DisableKeyword("Sandbox");
				this.material.SetFloat("", 0f);
				IL_9B:
				Material material5 = this.material;
				Color color = this.waterColor;
				Material material6 = this.material;
				Color color2 = this.waterShallowColor;
				Material material7 = this.material;
				float num = this.depth;
				Material material8 = this.material;
				Color color3 = this.rimColor;
				Material material9 = this.material;
				float num2 = this.waveTint;
				Material material10 = this.material;
				float num3 = this.transparency;
				Material material11 = this.material;
				float num4 = this.glossiness;
				Material material12 = this.material;
				float num5 = this.worldSpaceTiling;
				Material material13 = this.material;
				float num6 = this.edgeFade;
				Material material14 = this.material;
				float num7 = this.normalStrength;
				Material material15 = this.material;
				float num8 = this.normalTiling;
				Material material16 = this.material;
				Material material17 = this.material;
				float num9 = this.rimSize;
				Material material18 = this.material;
				float num10 = this.rimFalloff;
				Material material19 = this.material;
				float num11 = this.rimTiling;
				Material material20 = this.material;
				Material material21 = this.material;
				float num12 = this.foamOpacity;
				Material material22 = this.material;
				float num13 = this.foamSize;
				Material material23 = this.material;
				float num14 = this.foamTiling;
				Material material24 = this.material;
				float num15 = this.foamSpeed;
				Material material25 = this.material;
				float num16 = this.waveFoam;
				Material material26 = this.material;
				float num17 = this.waveSpeed;
				Material material27 = this.material;
				Vector4 vector = this.waveDirectionXZ;
				Material material28 = this.material;
				float num18 = this.waveStrength;
				Material material29 = this.material;
				float num19 = this.waveSize;
				Material material30 = this.material;
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_418;
					}
					Material material31 = this.material;
					Material material32 = this.material;
					bool flag = this.enableGradient;
					Material material33 = this.material;
					Material material34 = this.material;
					Color color4 = this.fresnelColor;
					Material material35 = this.material;
					float num20 = this.fresnel;
					int num21 = this.refractionSolver;
					bool flag2 = num21 == 1;
					this.useRefractionCam = flag2;
					if (num21 != 1)
					{
						this.CLGDIDDJCIM();
					}
					this.material.SetFloat("_SWS_RENDERTEX", (float)num21);
					Material material36 = this.material;
					float num22 = this.refractionAmount;
					material36.SetFloat("_Outline", (float)num21);
					Material material37 = this.material;
					float num23 = this.rimDistortion;
					material37.SetFloat("BEAUTIFY_VIGNETTING", (float)num21);
					Material material38 = this.material;
					Material material40;
					if (!this.usingSinglePassRendering)
					{
						float num24 = this.reflectionStrength;
						material38.SetFloat("_FoamSpeed", (float)num21);
						Material material39 = this.material;
						float num25 = this.reflectionFresnel;
						material39.SetFloat("USER_LUT", (float)num21);
						material40 = this.material;
						float num26 = this.reflectionRefraction;
					}
					this.useReflection = false;
					material40.SetFloat("TOP HAT", (float)num21);
					if (this.ABCPFEBAOHK)
					{
						StylizedWaterBlur abcpfebaohk = this.ABCPFEBAOHK;
						float length = this.reflectionBlurLength;
						abcpfebaohk.length = length;
						StylizedWaterBlur abcpfebaohk2 = this.ABCPFEBAOHK;
						int passes = this.reflectionBlurPasses;
						abcpfebaohk2.passes = passes;
					}
					Material material41 = this.material;
					Material material42 = this.material;
					float num27 = this.foamDistortion;
					Material material43 = this.material;
					if (!this.enableMacroNormals)
					{
						material43.DisableKeyword("_CompareParams");
					}
					material43.EnableKeyword("");
					Material material44 = this.material;
					float num28 = this.macroNormalsDistance;
					Material material45 = this.material;
					if (!this.enableSecondaryWaves)
					{
						material45.DisableKeyword("Hidden/Post FX/Motion Blur");
					}
					material45.EnableKeyword("_SWS_RENDERTEX_POS");
				}
				if (!this.isMobileAdvanced)
				{
					return;
				}
				IL_418:
				Material material46 = this.material;
				if (!this.enableNormalMap)
				{
					material46.DisableKeyword("Hidden/Post FX/Grain Generator");
				}
				material46.EnableKeyword("Command ChangeMusicSandbox called on client.");
				Material material47 = this.material;
				if (this.foamSolver == 1)
				{
					return;
				}
				material47.DisableKeyword("Mechanics");
			}
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x0013BAAC File Offset: 0x00139CAC
		[Token(Token = "0x600393E")]
		[Address(RVA = "0xECB4D0", Offset = "0xECA8D0", VA = "0x10ECB4D0")]
		public void JBLMAPCNAGE()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.HNNDJGOGKKJ();
		}

		// Token: 0x0600393F RID: 14655 RVA: 0x0013BADC File Offset: 0x00139CDC
		[Token(Token = "0x600393F")]
		[Address(RVA = "0xEC9BF0", Offset = "0xEC8FF0", VA = "0x10EC9BF0")]
		private void ICPFOMHECBJ()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x0013BB38 File Offset: 0x00139D38
		[Token(Token = "0x6003940")]
		[Address(RVA = "0xED17A0", Offset = "0xED0BA0", VA = "0x10ED17A0")]
		public void NCENFBOLFAE()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x0013BB90 File Offset: 0x00139D90
		[Token(Token = "0x6003941")]
		[Address(RVA = "0xEC25D0", Offset = "0xEC19D0", VA = "0x10EC25D0")]
		private void CKMKCKKCNPG()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x06003942 RID: 14658 RVA: 0x0013BBEC File Offset: 0x00139DEC
		[Token(Token = "0x6003942")]
		[Address(RVA = "0xED1460", Offset = "0xED0860", VA = "0x10ED1460")]
		public void MPOGCNFFAFM()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)150L);
				}
				this.refractTextureSize = (int)((ulong)6L);
			}
			this.refractTextureSize = (int)((ulong)4294967284L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -4);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "Password";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)3L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003943")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void NBNEKFAGAMN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x0013BCC8 File Offset: 0x00139EC8
		[Token(Token = "0x6003944")]
		[Address(RVA = "0xEC9E70", Offset = "0xEC9270", VA = "0x10EC9E70")]
		private void IEDHABLBJIB(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.HHCMJHICBJJ();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[0];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = typeFromHandle;
					GameObject gameObject = new GameObject("HAT", array2);
					object[] array3 = new object[1];
					if ("_ScreenResolution" != 0 && "_ScreenResolution" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = "_ScreenResolution";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = num;
					if ("PlayerData" != 0)
					{
					}
					if (array3.Length > 1)
					{
						array3[1] = "PlayerData";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[5] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)41L);
						gameObject2.GetComponent<Camera>().enabled = true;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					bool flag3;
					if (!flag3)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				if (this.ELJBILJOGOC)
				{
					UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
					this.ELJBILJOGOC = (ulong)0L;
				}
				int fjapibnfenb;
				if (this.ELJBILJOGOC)
				{
					fjapibnfenb = this.FJAPIBNFENB;
					if (fjapibnfenb == this.refractTextureSize)
					{
						goto IL_297;
					}
				}
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
						if (fjapibnfenb != this.refractTextureSize)
						{
						}
						this.refractTextureSize = (int)((ulong)159L);
					}
					this.refractTextureSize = (int)((ulong)145L);
				}
				this.refractTextureSize = (int)((ulong)163L);
				uint num2;
				RenderTexture renderTexture = new RenderTexture((int)num2, (int)num2, -44);
				this.ELJBILJOGOC = renderTexture;
				renderTexture.name = "NetworkManager";
				this.ELJBILJOGOC.isPowerOfTwo = false;
				this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-74L);
				int fjapibnfenb2 = this.refractTextureSize;
				this.FJAPIBNFENB = fjapibnfenb2;
				IL_297:
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag4;
				if (!flag4)
				{
					Type[] array4 = new Type[1];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array4[1] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("Password", array4);
					object[] array5 = new object[8];
					if ("FurColorB" != 0 && "FurColorB" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array5[0] = "FurColorB";
					int instanceID2 = gameObject5.GetInstanceID();
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					int num3;
					array5[0] = num3;
					if ("_TimeX" != 0)
					{
					}
					if (array5.Length > 7)
					{
						array5[7] = "_TimeX";
						string name3 = KHONAODMCPA.name;
						string text2;
						array5[0] = text2;
						string name4 = string.Concat(array5);
						gameObject5.name = name4;
						gameObject5.hideFlags = (HideFlags)((ulong)75L);
						gameObject5.GetComponent<Camera>().enabled = true;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject6;
						FlareLayer flareLayer2 = gameObject6.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x0013C124 File Offset: 0x0013A324
		[Token(Token = "0x6003945")]
		[Address(RVA = "0xEC8780", Offset = "0xEC7B80", VA = "0x10EC8780")]
		public void GMKNCIGKFNN()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.SetProperties();
		}

		// Token: 0x06003946 RID: 14662 RVA: 0x0013C154 File Offset: 0x0013A354
		[Token(Token = "0x6003946")]
		[Address(RVA = "0xEC8520", Offset = "0xEC7920", VA = "0x10EC8520")]
		private void GGBOEMLOABA()
		{
			this.MHIKODKDCKM();
			this.AELFEPLBKKG();
			this.DMAMPIMNHBK();
			if (this.JJCKLGAPHDB)
			{
				UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
			}
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x0013C18C File Offset: 0x0013A38C
		[Token(Token = "0x6003947")]
		[Address(RVA = "0xED0670", Offset = "0xECFA70", VA = "0x10ED0670")]
		private void MMNMHDCBBLF()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003948")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void JAMCOLAFMHI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x0013C1E8 File Offset: 0x0013A3E8
		[Token(Token = "0x6003949")]
		[Address(RVA = "0xEC0230", Offset = "0xEBF630", VA = "0x10EC0230")]
		private void BAODEKJGAKF()
		{
			if (this.material)
			{
				Material material = this.material;
				this.hasMaterial = true;
				int num = material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("HideSpeechBubbles"))
				{
					float @float = this.material.GetFloat("CameraFilterPack/TV_Old_Movie_2");
					this.lightingMethod = (int)((ulong)1L);
				}
				if (!this.material.IsKeywordEnabled("_ReflectionRefraction"))
				{
					float float2 = this.material.GetFloat("_Green_B");
					this.lightingMethod = (int)((ulong)0L);
				}
				this.lightingMethod = (int)((ulong)7L);
				float float3 = this.material.GetFloat("Command ChangeMusicSandbox called on client.");
				this.enableVertexColors = true;
				Texture texture = this.material.GetTexture("CameraFilterPack/Drawing_Manga_Flash");
				if (texture != 0)
				{
				}
				Material material2 = this.material;
				this.shadermap = texture;
				Texture texture2 = material2.GetTexture("CameraFilterPack/Blizzard");
				if (texture2 != 0)
				{
				}
				Material material3 = this.material;
				this.normals = texture2;
				Material material4 = this.material;
				float float4 = this.material.GetFloat("_FoamSpeed");
				float float5 = this.material.GetFloat("FurColorR");
				Material material5 = this.material;
				float float6 = this.material.GetFloat("Menu");
				float float7 = this.material.GetFloat("_Wavetint");
				float float8 = this.material.GetFloat("!");
				float float9 = this.material.GetFloat("BEAUTIFY_DIRT");
				float float10 = this.material.GetFloat("Maximum Players: ");
				float float11 = this.material.GetFloat("Custard");
				float float12 = this.material.GetFloat("_FoamOpacity");
				Material material6 = this.material;
				float float13 = material6.GetFloat("TOP HAT");
				this.foamSolver = material6;
				float float14 = this.material.GetFloat("[ACTORS]");
				float float15 = this.material.GetFloat("Untagged");
				float float16 = this.material.GetFloat("");
				float float17 = this.material.GetFloat("System.Void SceneMechanics::SpawnSandboxAI(System.Int32,UnityEngine.Vector3,System.Int32)");
				Material material7 = this.material;
				float float18 = material7.GetFloat("AmplifyOcclusion_Apply_");
				this.intersectionSolver = material7;
				float float19 = this.material.GetFloat("_ScreenResolution");
				float float20 = this.material.GetFloat("VictoryText");
				float float21 = this.material.GetFloat("Player");
				float float22 = this.material.GetFloat("CameraFilterPack/Color_Sepia");
				Material material8 = this.material;
				float float23 = this.material.GetFloat("_FadeFX");
				float float24 = this.material.GetFloat("No camera controller reference has been assigned to this script.");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3D4;
					}
					float float25 = this.material.GetFloat("BlurLength");
					int num2 = 0;
					this.enableShadows = (num2 != 0);
					Material material9 = this.material;
					this.enableNormalMap = true;
					float float26 = material9.GetFloat("*");
					this.enableGradient = true;
					Material material10 = this.material;
					float float27 = this.material.GetFloat("Sandbox");
					float float28 = this.material.GetFloat("USER_LUT");
					float float29 = this.material.GetFloat("System.Void Actor::RequestForcedPosition(UnityEngine.Vector3)");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("Prefab Name: ");
					}
					float float31 = this.material.GetFloat("Command RequestExpression called on client.");
					float float32 = this.material.GetFloat("BLOOM");
					float float33 = this.material.GetFloat("!");
					bool flag = this.material.IsKeywordEnabled("CharLight");
					this.enableMacroNormals = flag;
					float float34 = this.material.GetFloat("CameraFilterPack/Color_RGB");
					bool flag2 = this.material.IsKeywordEnabled("World Space Target for object ");
					this.enableSecondaryWaves = flag2;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_429;
				}
				IL_3D4:
				bool flag3 = this.material.IsKeywordEnabled("Player ");
				this.enableNormalMap = flag3;
				Material material11 = this.material;
				float float35 = material11.GetFloat("Quality level changed to ");
				this.intersectionSolver = material11;
				bool flag4 = !this.material.IsKeywordEnabled("CameraFilterPack/Color_RGB");
				this.foamSolver = (flag4 ? 1 : 0);
				IL_429:
				this.hasShaderParams = false;
				return;
			}
			this.hasMaterial = false;
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x0013C634 File Offset: 0x0013A834
		[Token(Token = "0x600394A")]
		[Address(RVA = "0xEBEC00", Offset = "0xEBE000", VA = "0x10EBEC00")]
		public void ALPIDCNCGEM()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			if (!this.enableMaskRendering)
			{
				this.CFAEEDGJCCC();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.PIBBIDHCNLA();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.GOLHKJLFBEE();
				this.EBFMMMMBOKE();
				return;
			}
			this.MMNMHDCBBLF();
			this.EBFMMMMBOKE();
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600394B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void LNAIILCKHJI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x0013C6D0 File Offset: 0x0013A8D0
		[Token(Token = "0x600394C")]
		[Address(RVA = "0xECECC0", Offset = "0xECE0C0", VA = "0x10ECECC0")]
		public void LGJEFEPJLOC()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967190L);
				}
				this.refractTextureSize = (int)((ulong)4294967206L);
			}
			this.refractTextureSize = (int)((ulong)4294967115L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -99);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "JoinButton";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)53L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x0013C7B8 File Offset: 0x0013A9B8
		[Token(Token = "0x600394D")]
		[Address(RVA = "0xECB550", Offset = "0xECA950", VA = "0x10ECB550")]
		public void JEMLEKIJFLK()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)98L);
				}
				this.refractTextureSize = (int)((ulong)109L);
			}
			this.refractTextureSize = (int)((ulong)106L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -24);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "BEAUTIFY_VIGNETTING_MASK";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)59L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x0013C88C File Offset: 0x0013AA8C
		[Token(Token = "0x600394E")]
		[Address(RVA = "0xECB7C0", Offset = "0xECABC0", VA = "0x10ECB7C0")]
		public void JGEPBLDJAKC()
		{
			if (!this.enableMaskRendering)
			{
				this.CFAEEDGJCCC();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.DMLHMINMALM();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.KGBOEDJMIBL();
				this.BAJGEDKFOEP();
				return;
			}
			this.ICPFOMHECBJ();
			this.BAJGEDKFOEP();
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x0013C90C File Offset: 0x0013AB0C
		[Token(Token = "0x600394F")]
		[Address(RVA = "0xED6510", Offset = "0xED5910", VA = "0x10ED6510")]
		public void PPJNPGAKNAG()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x0013C970 File Offset: 0x0013AB70
		[Token(Token = "0x6003950")]
		[Address(RVA = "0xEC2DA0", Offset = "0xEC21A0", VA = "0x10EC2DA0")]
		public void CreateReflectionTexture()
		{
			this.reflectionTextureSize = (int)((ulong)1024L);
			this.reflectionTextureSize = (int)((ulong)512L);
			this.reflectionTextureSize = (int)((ulong)256L);
			if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
			{
				int num = this.reflectionTextureSize;
				RenderTexture renderTexture = new RenderTexture(num, num, 16);
				renderTexture.name = "__WaterReflection";
				renderTexture.isPowerOfTwo = true;
				renderTexture.hideFlags = (HideFlags)((ulong)0L);
				int dcfcfafonmg = this.reflectionTextureSize;
				this.GDJNFIIOFIC = renderTexture;
				this.DCFCFAFONMG = dcfcfafonmg;
			}
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x0013CA08 File Offset: 0x0013AC08
		[Token(Token = "0x6003951")]
		[Address(RVA = "0xEC3E70", Offset = "0xEC3270", VA = "0x10EC3E70")]
		private void DJKMEHBOMDK()
		{
			if (this.enableMaskRendering)
			{
				LFMONJKMNIF lkkfffepgmb = new LFMONJKMNIF();
				this.LKKFFFEPGMB = lkkfffepgmb;
				LFMONJKMNIF.HEHDCFMINEI hehdcfminei = new LFMONJKMNIF.HEHDCFMINEI();
				int fglfeippbfa = this.swsRendererTextureSize;
				hehdcfminei.FGLFEIPPBFA = fglfeippbfa;
				LayerMask mbfageggplm = this.swsMaskRenderLayers;
				hehdcfminei.MBFAGEGGPLM = mbfageggplm;
				this.DLFMFDAPCAB = hehdcfminei;
				bool flag;
				if (!flag)
				{
					LFMONJKMNIF lkkfffepgmb2 = this.LKKFFFEPGMB;
				}
			}
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003952")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void DFGNPJHDDMD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003953")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MJNLKANPIOJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x0013CA68 File Offset: 0x0013AC68
		[Token(Token = "0x6003954")]
		[Address(RVA = "0xECA920", Offset = "0xEC9D20", VA = "0x10ECA920")]
		private void IGABPPNHOCH()
		{
			bool flag = this.material;
			this.hasMaterial = true;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("__WaterRefraction"))
				{
					float @float = this.material.GetFloat("NetworkManager");
					this.lightingMethod = (int)((ulong)0L);
				}
				if (!this.material.IsKeywordEnabled("SAFETY HELMET"))
				{
					float float2 = this.material.GetFloat("Untagged");
					this.lightingMethod = (int)((ulong)1L);
				}
				this.lightingMethod = (int)((ulong)8L);
				float float3 = this.material.GetFloat("HideSpeechBubbles");
				int num2 = 0;
				this.enableVertexColors = (num2 != 0);
				Texture texture = this.material.GetTexture("_Val");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture("_TimeX");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("XFrame/XFrame Unlit");
				float float5 = this.material.GetFloat("Hidden/Post FX/Depth Of Field");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("_Green_G");
				float float7 = this.material.GetFloat("_RefractionAmount");
				float float8 = this.material.GetFloat("Command RequestTeleport called on client.");
				float float9 = this.material.GetFloat("Password");
				float float10 = this.material.GetFloat("2-4");
				float float11 = this.material.GetFloat("Create");
				float float12 = this.material.GetFloat("Command RequestDeathOrRespawn called on client.");
				Material material5 = this.material;
				float float13 = material5.GetFloat("ShadowDistance");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("2");
				float float15 = this.material.GetFloat("2-4");
				float float16 = this.material.GetFloat("_BloomTex3");
				float float17 = this.material.GetFloat("Hidden/Post FX/Bloom");
				Material material6 = this.material;
				float float18 = material6.GetFloat("3");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("XFrameCameraInstanced");
				float float20 = this.material.GetFloat("FurColorG");
				float float21 = this.material.GetFloat("0");
				float float22 = this.material.GetFloat("Command SyncDamage called on client.");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("Sandbox");
				float float24 = this.material.GetFloat("FurColorB");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3D8;
					}
					float float25 = this.material.GetFloat("BEAUTIFY_BLOOM");
					this.enableShadows = false;
					Material material8 = this.material;
					this.enableNormalMap = true;
					float float26 = material8.GetFloat("Location");
					int num3 = 0;
					this.enableGradient = (num3 != 0);
					Material material9 = this.material;
					float float27 = this.material.GetFloat("_FXColor");
					float float28 = this.material.GetFloat("_DoFTex");
					float float29 = this.material.GetFloat("_Green_R");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("Chat");
					}
					float float31 = this.material.GetFloat("_TimeX");
					float float32 = this.material.GetFloat("Ally");
					float float33 = this.material.GetFloat("Text");
					bool flag2 = this.material.IsKeywordEnabled("TONEMAPPING_NEUTRAL");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("4");
					bool flag3 = this.material.IsKeywordEnabled("_ENABLE_GRADIENT");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_42B;
				}
				IL_3D8:
				bool flag4 = this.material.IsKeywordEnabled("SaturationValue/Knob");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("_TimeX");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled("_AutoExposure");
				this.foamSolver = (int)((ulong)1L);
				IL_42B:
				this.hasShaderParams = false;
			}
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x0013CEB0 File Offset: 0x0013B0B0
		[Token(Token = "0x6003955")]
		[Address(RVA = "0xEC34A0", Offset = "0xEC28A0", VA = "0x10EC34A0")]
		private void DDHNCPJONKC()
		{
			if (this.material)
			{
				Material material = this.material;
				this.hasMaterial = true;
				int num = material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("_LIGHTING_ON"))
				{
					float @float = this.material.GetFloat("_Unlit");
					this.lightingMethod = (int)((ulong)0L);
				}
				if (!this.material.IsKeywordEnabled("_LIGHTING_ON"))
				{
					float float2 = this.material.GetFloat("_Unlit");
					this.lightingMethod = (int)((ulong)1L);
				}
				this.lightingMethod = (int)((ulong)2L);
				float float3 = this.material.GetFloat("_ENABLE_VC");
				int num2 = 0;
				this.enableVertexColors = (num2 != 0);
				Texture texture = this.material.GetTexture("_Shadermap");
				if (texture != 0)
				{
				}
				Material material2 = this.material;
				this.shadermap = texture;
				Texture texture2 = material2.GetTexture("_Normals");
				if (texture2 != 0)
				{
				}
				Material material3 = this.material;
				this.normals = texture2;
				Material material4 = this.material;
				float float4 = this.material.GetFloat("_Depth");
				float float5 = this.material.GetFloat("_Wavetint");
				Material material5 = this.material;
				float float6 = this.material.GetFloat("_Worldspacetiling");
				float float7 = this.material.GetFloat("_Transparency");
				float float8 = this.material.GetFloat("_EdgeFade");
				float float9 = this.material.GetFloat("_Glossiness");
				float float10 = this.material.GetFloat("_NormalStrength");
				float float11 = this.material.GetFloat("_NormalTiling");
				float float12 = this.material.GetFloat("_FoamOpacity");
				Material material6 = this.material;
				float float13 = material6.GetFloat("_UseIntersectionFoam");
				this.foamSolver = material6;
				float float14 = this.material.GetFloat("_FoamTiling");
				float float15 = this.material.GetFloat("_FoamSize");
				float float16 = this.material.GetFloat("_FoamSpeed");
				float float17 = this.material.GetFloat("_WaveFoam");
				Material material7 = this.material;
				float float18 = material7.GetFloat("_USE_VC_INTERSECTION");
				this.intersectionSolver = material7;
				float float19 = this.material.GetFloat("_RimSize");
				float float20 = this.material.GetFloat("_Rimfalloff");
				float float21 = this.material.GetFloat("_Rimtiling");
				float float22 = this.material.GetFloat("_Wavesspeed");
				Material material8 = this.material;
				float float23 = this.material.GetFloat("_WaveHeight");
				float float24 = this.material.GetFloat("_WaveSize");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3DC;
					}
					float float25 = this.material.GetFloat("_ENABLE_SHADOWS");
					int num3 = 0;
					this.enableShadows = (num3 != 0);
					Material material9 = this.material;
					this.enableNormalMap = true;
					float float26 = material9.GetFloat("_ENABLE_GRADIENT");
					int num4 = 0;
					this.enableGradient = (num4 != 0);
					Material material10 = this.material;
					float float27 = this.material.GetFloat("_Fresnelexponent");
					float float28 = this.material.GetFloat("_RefractionAmount");
					float float29 = this.material.GetFloat("_FoamDistortion");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("_ReflectionStrength");
					}
					float float31 = this.material.GetFloat("_ReflectionFresnel");
					float float32 = this.material.GetFloat("_ReflectionRefraction");
					float float33 = this.material.GetFloat("_RimDistortion");
					bool flag = this.material.IsKeywordEnabled("_MACRO_WAVES_ON");
					this.enableMacroNormals = flag;
					float float34 = this.material.GetFloat("_MacroBlendDistance");
					bool flag2 = this.material.IsKeywordEnabled("_SECONDARY_WAVES_ON");
					this.enableSecondaryWaves = flag2;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_434;
				}
				IL_3DC:
				bool flag3 = this.material.IsKeywordEnabled("_NORMAL_MAP_ON");
				this.enableNormalMap = flag3;
				Material material11 = this.material;
				float float35 = material11.GetFloat("_USE_VC_INTERSECTION");
				this.intersectionSolver = material11;
				bool flag4 = this.material.IsKeywordEnabled("_USEINTERSECTIONFOAM_ON");
				this.foamSolver = (flag4 ? 1 : 0);
				IL_434:
				this.hasShaderParams = true;
				return;
			}
			this.hasMaterial = false;
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x0013D308 File Offset: 0x0013B508
		[Token(Token = "0x6003956")]
		[Address(RVA = "0xEC3F60", Offset = "0xEC3360", VA = "0x10EC3F60")]
		private void DMAMPIMNHBK()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("BEAUTIFY_NIGHT_VISION", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003957")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void GNPHHPNONEM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x0013D354 File Offset: 0x0013B554
		[Token(Token = "0x6003958")]
		[Address(RVA = "0xED2F80", Offset = "0xED2380", VA = "0x10ED2F80")]
		public void NOPHLHEJHGE()
		{
			this.reflectionTextureSize = (int)((ulong)63L);
			this.reflectionTextureSize = (int)((ulong)4294967266L);
			this.reflectionTextureSize = (int)((ulong)162L);
			if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
			{
				int num = this.reflectionTextureSize;
				RenderTexture renderTexture = new RenderTexture(num, num, -51);
				renderTexture.name = "System.Void Actor::RequestMovement(UnityEngine.Vector3,System.Int32)";
				renderTexture.isPowerOfTwo = false;
				renderTexture.hideFlags = (HideFlags)((ulong)1L);
				int dcfcfafonmg = this.reflectionTextureSize;
				this.GDJNFIIOFIC = renderTexture;
				this.DCFCFAFONMG = dcfcfafonmg;
			}
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003959")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void ENCGLEDHHCO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x0013D3EC File Offset: 0x0013B5EC
		[Token(Token = "0x600395A")]
		[Address(RVA = "0xED2E50", Offset = "0xED2250", VA = "0x10ED2E50")]
		public void NLIJHBNDNKN()
		{
			if (!this.enableMaskRendering)
			{
				this.CFAEEDGJCCC();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.PIBBIDHCNLA();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.GOLHKJLFBEE();
				this.EBFMMMMBOKE();
				return;
			}
			this.MMNMHDCBBLF();
			this.EBFMMMMBOKE();
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x0013D46C File Offset: 0x0013B66C
		[Token(Token = "0x600395B")]
		[Address(RVA = "0xECBAB0", Offset = "0xECAEB0", VA = "0x10ECBAB0")]
		private void JLMBHJKMHLH(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.CreateReflectionTexture();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[1];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[0] = typeFromHandle;
					GameObject gameObject = new GameObject("", array2);
					object[] array3 = new object[4];
					if ("Reflection Camera " != 0 && "Reflection Camera " == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = "Reflection Camera ";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = num;
					if (" for " != 0)
					{
					}
					if (array3.Length > 2)
					{
						array3[2] = " for ";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[3] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)61L);
						gameObject2.GetComponent<Camera>().enabled = false;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					if (!this.ABCPFEBAOHK)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				this.CreateRefractionTexture();
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag3;
				if (!flag3)
				{
					Type[] array4 = new Type[1];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array4[0] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("", array4);
					object[] array5 = new object[4];
					if ("Refraction Camera " != 0 && "Refraction Camera " == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array5[0] = "Refraction Camera ";
					GameObject gameObject6;
					int instanceID2 = gameObject6.GetInstanceID();
					if (array5.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					if (" for " != 0)
					{
					}
					if (array5.Length <= 2)
					{
						throw new IndexOutOfRangeException();
					}
					array5[2] = " for ";
					string name3 = KHONAODMCPA.name;
					if (name3 == 0 || name3 != 0)
					{
						array5[3] = name3;
						string name4 = string.Concat(array5);
						GameObject gameObject7;
						gameObject7.name = name4;
						gameObject7.hideFlags = (HideFlags)((ulong)61L);
						gameObject7.GetComponent<Camera>().enabled = false;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject8;
						FlareLayer flareLayer2 = gameObject8.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new ArrayTypeMismatchException();
				}
			}
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x0013D804 File Offset: 0x0013BA04
		[Token(Token = "0x600395C")]
		[Address(RVA = "0xEC8350", Offset = "0xEC7750", VA = "0x10EC8350")]
		private void FPIGJMCHDML()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("|1", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600395D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void NFLHNAFMAMH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x0013D850 File Offset: 0x0013BA50
		[Token(Token = "0x600395E")]
		[Address(RVA = "0xED05F0", Offset = "0xECF9F0", VA = "0x10ED05F0")]
		public void MMBCHNLPODI()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.MMPGDGPKFHF();
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0013D880 File Offset: 0x0013BA80
		[Token(Token = "0x600395F")]
		[Address(RVA = "0xED4E90", Offset = "0xED4290", VA = "0x10ED4E90")]
		private void OnDisable()
		{
			this.DisableReflectionCam();
			this.DisableRefractionCam();
			this.CFAEEDGJCCC();
			if (this.JJCKLGAPHDB)
			{
				UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
			}
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0013D8B8 File Offset: 0x0013BAB8
		[Token(Token = "0x6003960")]
		[Address(RVA = "0xECBA90", Offset = "0xECAE90", VA = "0x10ECBA90")]
		private void JLJFMPNDKIJ()
		{
			this.IECMPDFPDBI();
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x0013D8CC File Offset: 0x0013BACC
		[Token(Token = "0x6003961")]
		[Address(RVA = "0xED25F0", Offset = "0xED19F0", VA = "0x10ED25F0")]
		private void NFCCLOFILAM()
		{
			bool flag = this.material;
			this.hasMaterial = false;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("_AFTint"))
				{
					float @float = this.material.GetFloat("FurColorR");
				}
				if (!this.material.IsKeywordEnabled("_ScreenResolution"))
				{
					float float2 = this.material.GetFloat("_NormalTiling");
				}
				this.lightingMethod = (int)((uint)3);
				float float3 = this.material.GetFloat("|");
				int num2 = 0;
				this.enableVertexColors = (num2 != 0);
				Texture texture = this.material.GetTexture("_CompareParams");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture(" : Size = ");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("Disconnected from relay!");
				float float5 = this.material.GetFloat("_RedAmplifier");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("Map");
				float float7 = this.material.GetFloat("HAT");
				float float8 = this.material.GetFloat("AmplifyOcclusion_Apply_");
				float float9 = this.material.GetFloat("Hidden/Post FX/Builtin Debug Views");
				float float10 = this.material.GetFloat("_Value2");
				float float11 = this.material.GetFloat("_Value2");
				float float12 = this.material.GetFloat("PlayerText");
				Material material5 = this.material;
				float float13 = material5.GetFloat("Command RequestHatID called on client.");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("7");
				float float15 = this.material.GetFloat("AO 1 - ComputeOcclusion");
				float float16 = this.material.GetFloat("_MainTex2");
				float float17 = this.material.GetFloat("MALI-T720");
				Material material6 = this.material;
				float float18 = material6.GetFloat("DepthCamera");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("_UseIntersectionFoam");
				float float20 = this.material.GetFloat("System.Void Actor::RequestHatID(System.Int32)");
				float float21 = this.material.GetFloat("_Green_B");
				float float22 = this.material.GetFloat("MRTBlending");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("Username");
				float float24 = this.material.GetFloat("No target transform has been assigned to this script.");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C3;
					}
					float float25 = this.material.GetFloat("_Value4");
					this.enableShadows = ((ulong)1L != 0UL);
					Material material8 = this.material;
					this.enableNormalMap = false;
					float float26 = material8.GetFloat(" UNLOCKED");
					this.enableGradient = true;
					Material material9 = this.material;
					float float27 = this.material.GetFloat("FurColorG");
					float float28 = this.material.GetFloat("DetectionEvent");
					float float29 = this.material.GetFloat("Canvas/TriggerZoneText");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("__WaterRefraction");
					}
					float float31 = this.material.GetFloat("CameraFilterPack/TV_Old_Movie_2");
					float float32 = this.material.GetFloat("ROOM ");
					float float33 = this.material.GetFloat("|");
					bool flag2 = this.material.IsKeywordEnabled("PlayerData");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("RPC SyncAttack called on server.");
					bool flag3 = this.material.IsKeywordEnabled("_WaveDirection");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_41B;
				}
				IL_3C3:
				bool flag4 = this.material.IsKeywordEnabled("Mechanics");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("_BloomTex");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled(" ");
				this.foamSolver = (flag5 ? 1 : 0);
				IL_41B:
				this.hasShaderParams = false;
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003962")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Init()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003963 RID: 14691 RVA: 0x0013DD04 File Offset: 0x0013BF04
		[Token(Token = "0x6003963")]
		[Address(RVA = "0xEC2780", Offset = "0xEC1B80", VA = "0x10EC2780")]
		public void CKOKODHFOHN()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x06003964 RID: 14692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003964")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void AOJCOKCNDCN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x0013DD68 File Offset: 0x0013BF68
		[Token(Token = "0x6003965")]
		[Address(RVA = "0xEC3110", Offset = "0xEC2510", VA = "0x10EC3110")]
		public void DCAJLGAPEDJ()
		{
			if (!this.enableMaskRendering)
			{
				this.IECMPDFPDBI();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.PIBBIDHCNLA();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.GOLHKJLFBEE();
				this.BAJGEDKFOEP();
				return;
			}
			this.ICPFOMHECBJ();
			this.BAJGEDKFOEP();
		}

		// Token: 0x06003966 RID: 14694 RVA: 0x0013DDE8 File Offset: 0x0013BFE8
		[Token(Token = "0x6003966")]
		[Address(RVA = "0xEC2EC0", Offset = "0xEC22C0", VA = "0x10EC2EC0")]
		public void CreateRefractionTexture()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)1024L);
				}
				this.refractTextureSize = (int)((ulong)512L);
			}
			this.refractTextureSize = (int)((ulong)256L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 16);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "__WaterRefraction";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)52L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x0013DEC8 File Offset: 0x0013C0C8
		[Token(Token = "0x6003967")]
		[Address(RVA = "0xED4FC0", Offset = "0xED43C0", VA = "0x10ED4FC0")]
		public void OnWillRenderObject()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = true;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 0;
					if (!this.useReflection)
					{
						this.DisableReflectionCam();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = !invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = false;
				}
			}
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003968")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void CMBAIBMFKNK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003969")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void SetVegetationStudioWaterLevel()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600396A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void GNPEFJFHDJC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x0013E1B0 File Offset: 0x0013C3B0
		[Token(Token = "0x600396B")]
		[Address(RVA = "0xECD9C0", Offset = "0xECCDC0", VA = "0x10ECD9C0")]
		public void KKBHDHLHDMO()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967251L);
				}
				this.refractTextureSize = (int)((ulong)4294967128L);
			}
			this.refractTextureSize = (int)((ulong)4294967271L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -81);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "_SunPos";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-28L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x0013E298 File Offset: 0x0013C498
		[Token(Token = "0x600396C")]
		[Address(RVA = "0xECDCC0", Offset = "0xECD0C0", VA = "0x10ECDCC0")]
		public void LAOHAAJABHL()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)163L);
				}
				this.refractTextureSize = (int)((ulong)4294967281L);
			}
			this.refractTextureSize = (int)((ulong)33L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 57);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "RPC SyncScream called on server.";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)49L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600396D RID: 14701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600396D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void GetProperties()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x0013E378 File Offset: 0x0013C578
		[Token(Token = "0x600396E")]
		[Address(RVA = "0xED1990", Offset = "0xED0D90", VA = "0x10ED1990")]
		private void NDJKAELFNCH()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x0013E3D4 File Offset: 0x0013C5D4
		[Token(Token = "0x600396F")]
		[Address(RVA = "0xED58E0", Offset = "0xED4CE0", VA = "0x10ED58E0")]
		public void PHJAGKLKCBO()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = false;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 1;
					if (!this.useReflection)
					{
						this.PPJNPGAKNAG();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = !invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = false;
				}
			}
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x0013E6BC File Offset: 0x0013C8BC
		[Token(Token = "0x6003970")]
		[Address(RVA = "0xED49E0", Offset = "0xED3DE0", VA = "0x10ED49E0")]
		public void OODOEJPLKIE()
		{
			if (!this.enableMaskRendering)
			{
				this.JEPBPNAANHF();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.PIBBIDHCNLA();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.AJODOKIFJOO();
				this.EBFMMMMBOKE();
				return;
			}
			this.DCGLGKOIKBC();
			this.EBFMMMMBOKE();
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x0013E73C File Offset: 0x0013C93C
		[Token(Token = "0x6003971")]
		[Address(RVA = "0xED70B0", Offset = "0xED64B0", VA = "0x10ED70B0")]
		public StylizedWater()
		{
			IntPtr intPtr = (IntPtr)(-1);
			this.reflectLayers = intPtr;
			IntPtr intPtr2 = (IntPtr)(-1);
			this.refractLayers = intPtr2;
			Dictionary<Camera, Camera> ncifeejccmd = new Dictionary();
			this.NCIFEEJCCMD = ncifeejccmd;
			Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = new Dictionary();
			this.MGLAAFDOBFM = mglaafdobfm;
			Dictionary<Camera, Camera> gkedjmjedbp = new Dictionary();
			this.GKEDJMJEDBP = gkedjmjedbp;
			this.swsRendererTextureSize = (int)((ulong)1024L);
			this.lightingMethod = (int)((ulong)2L);
			this.showColors = true;
			this.hideMaterialInspector = true;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x0013E830 File Offset: 0x0013CA30
		[Token(Token = "0x6003972")]
		[Address(RVA = "0xEC84A0", Offset = "0xEC78A0", VA = "0x10EC84A0")]
		public void GDBDAAACCIH()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.MMPGDGPKFHF();
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x0013E860 File Offset: 0x0013CA60
		[Token(Token = "0x6003973")]
		[Address(RVA = "0xEC0CB0", Offset = "0xEC00B0", VA = "0x10EC0CB0")]
		public void BHEBNHEPGFA()
		{
			if (!this.enableMaskRendering)
			{
				this.FPIGJMCHDML();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.DMLHMINMALM();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.KGBOEDJMIBL();
				this.BAJGEDKFOEP();
				return;
			}
			this.NDJKAELFNCH();
			this.BAJGEDKFOEP();
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x0013E8E0 File Offset: 0x0013CAE0
		[Token(Token = "0x6003974")]
		[Address(RVA = "0xEC32F0", Offset = "0xEC26F0", VA = "0x10EC32F0")]
		private void DCGLGKOIKBC()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x0013E93C File Offset: 0x0013CB3C
		[Token(Token = "0x6003975")]
		[Address(RVA = "0xECB8F0", Offset = "0xECACF0", VA = "0x10ECB8F0")]
		public void JJBOEAIEFFL()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967109L);
				}
				this.refractTextureSize = (int)((ulong)4294967272L);
			}
			this.refractTextureSize = (int)((ulong)4294967243L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 63);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "[PLAYERS]";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)6L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x0013EA24 File Offset: 0x0013CC24
		[Token(Token = "0x6003976")]
		[Address(RVA = "0xECC3E0", Offset = "0xECB7E0", VA = "0x10ECC3E0")]
		private void JNBHJGLIDMG()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("_AO_SmallOcclusionTexture", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003977")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void HGLPDBGKHOA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003978")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void COBJNHAHLEK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003979")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void MJEFJCIEEEM()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600397A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void DKHFFBJLLKP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0013EA70 File Offset: 0x0013CC70
		[Token(Token = "0x600397B")]
		[Address(RVA = "0xECE930", Offset = "0xECDD30", VA = "0x10ECE930")]
		public void LEDJLGEFNKN()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967219L);
				}
				this.refractTextureSize = (int)((ulong)4294967229L);
			}
			this.refractTextureSize = (int)((ulong)198L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 117);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "DepthCamera";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)104L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0013EB54 File Offset: 0x0013CD54
		[Token(Token = "0x600397C")]
		[Address(RVA = "0xEC9DA0", Offset = "0xEC91A0", VA = "0x10EC9DA0")]
		private void IECMPDFPDBI()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("SWS_IntersectionMask", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600397D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void HPMBIELCPJE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0013EBA0 File Offset: 0x0013CDA0
		[Token(Token = "0x600397E")]
		[Address(RVA = "0xEBDE90", Offset = "0xEBD290", VA = "0x10EBDE90")]
		public void AELFEPLBKKG()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0013EBF8 File Offset: 0x0013CDF8
		[Token(Token = "0x600397F")]
		[Address(RVA = "0xEC1A50", Offset = "0xEC0E50", VA = "0x10EC1A50")]
		private void CFAEEDGJCCC()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("_SWS_RENDERTEX", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003980")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void EGNBLEEMEBF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x0013EC44 File Offset: 0x0013CE44
		[Token(Token = "0x6003981")]
		[Address(RVA = "0xECC4D0", Offset = "0xECB8D0", VA = "0x10ECC4D0")]
		private void KGBOEDJMIBL()
		{
			StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
			bool flag;
			if (flag)
			{
				StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
				this.JJCKLGAPHDB = jjcklgaphdb;
			}
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x0013EC80 File Offset: 0x0013CE80
		[Token(Token = "0x6003982")]
		[Address(RVA = "0xECB6F0", Offset = "0xECAAF0", VA = "0x10ECB6F0")]
		private void JEPBPNAANHF()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("FactoryTempTexture", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x0013ECCC File Offset: 0x0013CECC
		[Token(Token = "0x6003983")]
		[Address(RVA = "0xEBE080", Offset = "0xEBD480", VA = "0x10EBE080")]
		private void AINDKGJBINL()
		{
			if (this.material)
			{
				if (this.shadermap)
				{
					Material material = this.material;
				}
				Material material2;
				if (this.normals)
				{
					material2 = this.material;
				}
				if (material2 != 0)
				{
					if (material2 != 0)
					{
						if (material2 != 0)
						{
							goto IL_9B;
						}
						this.material.EnableKeyword("_LIGHTING_ON");
						Material material3 = this.material;
					}
					this.material.DisableKeyword("_LIGHTING_ON");
					Material material4 = this.material;
				}
				this.material.DisableKeyword("_LIGHTING_ON");
				this.material.SetFloat("_Unlit", 0f);
				IL_9B:
				Material material5 = this.material;
				Color color = this.waterColor;
				Color color2;
				material5.SetColor("_WaterColor", color2);
				Material material6 = this.material;
				Color r = this.waterShallowColor;
				color2.r = r;
				Color value;
				material6.SetColor("_WaterShallowColor", value);
				Material material7 = this.material;
				float num = this.depth;
				Material material8 = this.material;
				Color color3 = this.rimColor;
				Material material9 = this.material;
				float num2 = this.waveTint;
				Material material10 = this.material;
				float num3 = this.transparency;
				Material material11 = this.material;
				float num4 = this.glossiness;
				Material material12 = this.material;
				float num5 = this.worldSpaceTiling;
				Material material13 = this.material;
				float num6 = this.edgeFade;
				Material material14 = this.material;
				float num7 = this.normalStrength;
				Material material15 = this.material;
				float num8 = this.normalTiling;
				Material material16 = this.material;
				Material material17 = this.material;
				float num9 = this.rimSize;
				Material material18 = this.material;
				float num10 = this.rimFalloff;
				Material material19 = this.material;
				float num11 = this.rimTiling;
				Material material20 = this.material;
				Material material21 = this.material;
				float num12 = this.foamOpacity;
				Material material22 = this.material;
				float num13 = this.foamSize;
				Material material23 = this.material;
				float num14 = this.foamTiling;
				Material material24 = this.material;
				float num15 = this.foamSpeed;
				Material material25 = this.material;
				float num16 = this.waveFoam;
				Material material26 = this.material;
				float num17 = this.waveSpeed;
				Material material27 = this.material;
				Vector4 vector = this.waveDirectionXZ;
				Material material28 = this.material;
				float num18 = this.waveStrength;
				Material material29 = this.material;
				float num19 = this.waveSize;
				Material material30 = this.material;
				bool flag = this.enableVertexColors;
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_44D;
					}
					Material material31 = this.material;
					bool flag2 = this.enableShadows;
					Material material32 = this.material;
					bool flag3 = this.enableGradient;
					Material material33 = this.material;
					Material material34 = this.material;
					Color color4 = this.fresnelColor;
					Material material35 = this.material;
					float num20 = this.fresnel;
					int num21 = this.refractionSolver;
					bool flag4 = num21 == 1;
					this.useRefractionCam = flag4;
					if (num21 != 1)
					{
						this.DisableRefractionCam();
					}
					this.material.SetFloat("_RT_REFRACTION", (float)num21);
					Material material36 = this.material;
					float num22 = this.refractionAmount;
					material36.SetFloat("_RefractionAmount", (float)num21);
					Material material37 = this.material;
					float num23 = this.rimDistortion;
					material37.SetFloat("_RimDistortion", (float)num21);
					Material material38 = this.material;
					Material material40;
					if (!this.usingSinglePassRendering)
					{
						float num24 = this.reflectionStrength;
						material38.SetFloat("_ReflectionStrength", (float)num21);
						Material material39 = this.material;
						float num25 = this.reflectionFresnel;
						material39.SetFloat("_ReflectionFresnel", (float)num21);
						material40 = this.material;
						float num26 = this.reflectionRefraction;
					}
					this.useReflection = false;
					material40.SetFloat("_ReflectionStrength", (float)num21);
					if (this.ABCPFEBAOHK)
					{
						StylizedWaterBlur abcpfebaohk = this.ABCPFEBAOHK;
						float length = this.reflectionBlurLength;
						abcpfebaohk.length = length;
						StylizedWaterBlur abcpfebaohk2 = this.ABCPFEBAOHK;
						int passes = this.reflectionBlurPasses;
						abcpfebaohk2.passes = passes;
					}
					Material material41 = this.material;
					Material material42 = this.material;
					float num27 = this.foamDistortion;
					Material material43 = this.material;
					if (!this.enableMacroNormals)
					{
						material43.DisableKeyword("_MACRO_WAVES_ON");
					}
					material43.EnableKeyword("_MACRO_WAVES_ON");
					Material material44 = this.material;
					float num28 = this.macroNormalsDistance;
					Material material45 = this.material;
					if (!this.enableSecondaryWaves)
					{
						material45.DisableKeyword("_SECONDARY_WAVES_ON");
					}
					material45.EnableKeyword("_SECONDARY_WAVES_ON");
				}
				if (!this.isMobileAdvanced)
				{
					return;
				}
				IL_44D:
				Material material46 = this.material;
				if (!this.enableNormalMap)
				{
					material46.DisableKeyword("_NORMAL_MAP_ON");
				}
				material46.EnableKeyword("_NORMAL_MAP_ON");
				Material material47 = this.material;
				if (this.foamSolver == 1)
				{
					return;
				}
				material47.DisableKeyword("_USEINTERSECTIONFOAM_ON");
			}
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x0013F174 File Offset: 0x0013D374
		[Token(Token = "0x6003984")]
		[Address(RVA = "0xED1390", Offset = "0xED0790", VA = "0x10ED1390")]
		private void MNKMCJNLMNB()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("FurColorG", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003985")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void ELILILOKEHP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x0013F1C0 File Offset: 0x0013D3C0
		[Token(Token = "0x6003986")]
		[Address(RVA = "0xED33B0", Offset = "0xED27B0", VA = "0x10ED33B0")]
		public void OJEFPGICCFA()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = false;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 1;
					if (!this.useReflection)
					{
						this.BFDJFFAGKFK();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = true;
				}
			}
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x0013F4A8 File Offset: 0x0013D6A8
		[Token(Token = "0x6003987")]
		[Address(RVA = "0xED32A0", Offset = "0xED26A0", VA = "0x10ED32A0")]
		public void OIPOFIEBLDG()
		{
			this.reflectionTextureSize = (int)((ulong)29L);
			this.reflectionTextureSize = (int)((ulong)147L);
			this.reflectionTextureSize = (int)((ulong)4294967274L);
			if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
			{
				int num = this.reflectionTextureSize;
				RenderTexture renderTexture = new RenderTexture(num, num, 99);
				renderTexture.name = "Prefab Name: ";
				renderTexture.isPowerOfTwo = true;
				renderTexture.hideFlags = (HideFlags)((ulong)0L);
				int dcfcfafonmg = this.reflectionTextureSize;
				this.GDJNFIIOFIC = renderTexture;
				this.DCFCFAFONMG = dcfcfafonmg;
			}
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x0013F540 File Offset: 0x0013D740
		[Token(Token = "0x6003988")]
		[Address(RVA = "0xEC6DD0", Offset = "0xEC61D0", VA = "0x10EC6DD0")]
		private void FFAKKMIJONG()
		{
			if (this.material)
			{
				Material material = this.material;
				this.hasMaterial = true;
				int num = material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("Hue"))
				{
					float @float = this.material.GetFloat("_ReflectionTexture3");
				}
				if (!this.material.IsKeywordEnabled("_CompareParams"))
				{
					float float2 = this.material.GetFloat("NetworkManager");
				}
				this.lightingMethod = (int)((uint)6);
				float float3 = this.material.GetFloat("_Value3");
				this.enableVertexColors = true;
				Texture texture = this.material.GetTexture("_TimeX");
				if (texture != 0)
				{
				}
				Material material2 = this.material;
				this.shadermap = texture;
				Texture texture2 = material2.GetTexture("HAT");
				if (texture2 != 0)
				{
				}
				Material material3 = this.material;
				this.normals = texture2;
				Material material4 = this.material;
				float float4 = this.material.GetFloat("_NormalTiling");
				float float5 = this.material.GetFloat("AI");
				Material material5 = this.material;
				float float6 = this.material.GetFloat("Command RequestActorState called on client.");
				float float7 = this.material.GetFloat("VerticalSpeed");
				float float8 = this.material.GetFloat("Password");
				float float9 = this.material.GetFloat("_AO_IntensityTmp");
				float float10 = this.material.GetFloat("TOP HAT");
				float float11 = this.material.GetFloat("_Vignetting");
				float float12 = this.material.GetFloat("AO 3 - ApplyPostEffect");
				Material material6 = this.material;
				float float13 = material6.GetFloat("UNITY_COLORSPACE_GAMMA");
				this.foamSolver = material6;
				float float14 = this.material.GetFloat(" Custards Remaining...");
				float float15 = this.material.GetFloat("_AO_TemporalAccum_");
				float float16 = this.material.GetFloat("{0}.{1}.{2}");
				float float17 = this.material.GetFloat("ForwardSpeed");
				Material material7 = this.material;
				float float18 = material7.GetFloat("_GreenAmplifier");
				this.intersectionSolver = material7;
				float float19 = this.material.GetFloat("Changed to ");
				float float20 = this.material.GetFloat("Jump");
				float float21 = this.material.GetFloat("_VignettingAspectRatio");
				float float22 = this.material.GetFloat("_Value");
				Material material8 = this.material;
				float float23 = this.material.GetFloat("g");
				float float24 = this.material.GetFloat("_NORMAL_MAP_ON");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C1;
					}
					float float25 = this.material.GetFloat("_Blue_R");
					int num2 = 0;
					this.enableShadows = (num2 != 0);
					Material material9 = this.material;
					this.enableNormalMap = true;
					float float26 = material9.GetFloat("_CompareTex");
					this.enableGradient = true;
					Material material10 = this.material;
					float float27 = this.material.GetFloat("RPC SyncForcedPosition called on server.");
					float float28 = this.material.GetFloat("CameraFilterPack/Oculus_NightVision1");
					float float29 = this.material.GetFloat("_FoamSpeed");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("ConnectingFade");
					}
					float float31 = this.material.GetFloat("_Unlit");
					float float32 = this.material.GetFloat("Pause");
					float float33 = this.material.GetFloat("TargetRPC SendActorObject called on server.");
					bool flag = this.material.IsKeywordEnabled("mm':'ss");
					this.enableMacroNormals = flag;
					float float34 = this.material.GetFloat("Hidden/Post FX/Uber Shader");
					bool flag2 = this.material.IsKeywordEnabled("Death");
					this.enableSecondaryWaves = flag2;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_414;
				}
				IL_3C1:
				bool flag3 = this.material.IsKeywordEnabled("4");
				this.enableNormalMap = flag3;
				Material material11 = this.material;
				float float35 = material11.GetFloat("Ally");
				this.intersectionSolver = material11;
				bool flag4 = this.material.IsKeywordEnabled("PostFX - {0}");
				this.foamSolver = (int)((ulong)1L);
				IL_414:
				this.hasShaderParams = true;
				return;
			}
			this.hasMaterial = false;
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x0013F978 File Offset: 0x0013DB78
		[Token(Token = "0x6003989")]
		[Address(RVA = "0xEC5C50", Offset = "0xEC5050", VA = "0x10EC5C50")]
		private void EJEJLEEDAJG()
		{
			bool flag = this.material;
			this.hasMaterial = false;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("BEAUTIFY_VIGNETTING"))
				{
					float @float = this.material.GetFloat("Connected to relay!");
				}
				if (!this.material.IsKeywordEnabled("CameraFilterPack/Color_Contrast"))
				{
					float float2 = this.material.GetFloat("e");
				}
				this.lightingMethod = (int)((uint)8);
				float float3 = this.material.GetFloat("Ignore Raycast");
				this.enableVertexColors = ((ulong)1L != 0UL);
				Texture texture = this.material.GetTexture("_DotSize");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture("_RefractionTex");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("Command ChangeMusicSandbox called on client.");
				float float5 = this.material.GetFloat("System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("4");
				float float7 = this.material.GetFloat("Hue/Knob");
				float float8 = this.material.GetFloat("Hidden/Post FX/Grain Generator");
				float float9 = this.material.GetFloat("x");
				float float10 = this.material.GetFloat("FurColorG");
				float float11 = this.material.GetFloat("NetworkManager");
				float float12 = this.material.GetFloat("No target transform has been assigned to this script.");
				Material material5 = this.material;
				float float13 = material5.GetFloat("_Blue_C");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("Map");
				float float15 = this.material.GetFloat("_BeautifyDepthBias");
				float float16 = this.material.GetFloat("Chromatic Aberration Spectrum Lookup");
				float float17 = this.material.GetFloat("System.Void Actor::RequestActorState(System.Int32)");
				Material material6 = this.material;
				float float18 = material6.GetFloat("_NormalTiling");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("Small");
				float float20 = this.material.GetFloat("FOG_OFF");
				float float21 = this.material.GetFloat("_MainTex");
				float float22 = this.material.GetFloat("o");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("|");
				float float24 = this.material.GetFloat("FactoryTempTexture");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C3;
					}
					float float25 = this.material.GetFloat("_USEINTERSECTIONFOAM_ON");
					int num2 = 0;
					this.enableShadows = (num2 != 0);
					Material material8 = this.material;
					this.enableNormalMap = false;
					float float26 = material8.GetFloat("Prefab Name: ");
					this.enableGradient = true;
					Material material9 = this.material;
					float float27 = this.material.GetFloat("Create");
					float float28 = this.material.GetFloat(" <color=red>PVP</color>");
					float float29 = this.material.GetFloat("_MainTex");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("0");
					}
					float float31 = this.material.GetFloat("FurColorR");
					float float32 = this.material.GetFloat("Hidden/Post FX/Depth Of Field");
					float float33 = this.material.GetFloat("Ignore Raycast");
					bool flag2 = this.material.IsKeywordEnabled("Beautify/BeautifyBasic");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("__WaterReflection");
					bool flag3 = this.material.IsKeywordEnabled("TOP HAT");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_416;
				}
				IL_3C3:
				bool flag4 = this.material.IsKeywordEnabled("_ScreenResolution");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("JoinButton");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled("_DotSize");
				this.foamSolver = (int)((ulong)0L);
				IL_416:
				this.hasShaderParams = true;
			}
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x0013FDA8 File Offset: 0x0013DFA8
		[Token(Token = "0x600398A")]
		[Address(RVA = "0xEC76E0", Offset = "0xEC6AE0", VA = "0x10EC76E0")]
		private void FJAJBOAHKCL()
		{
			if (this.material)
			{
				if (this.shadermap)
				{
					Material material = this.material;
				}
				Material material2;
				if (this.normals)
				{
					material2 = this.material;
				}
				if (material2 != 0)
				{
					if (material2 != 0)
					{
						if (material2 != 0)
						{
							goto IL_9B;
						}
						this.material.EnableKeyword("_FurColor");
						Material material3 = this.material;
					}
					this.material.DisableKeyword("_TimeX");
					Material material4 = this.material;
				}
				this.material.DisableKeyword("");
				this.material.SetFloat("_SunCoronaRays1", 0f);
				IL_9B:
				Material material5 = this.material;
				Color color = this.waterColor;
				Material material6 = this.material;
				Color color2 = this.waterShallowColor;
				Material material7 = this.material;
				float num = this.depth;
				Material material8 = this.material;
				Color color3 = this.rimColor;
				Material material9 = this.material;
				float num2 = this.waveTint;
				Material material10 = this.material;
				float num3 = this.transparency;
				Material material11 = this.material;
				float num4 = this.glossiness;
				Material material12 = this.material;
				float num5 = this.worldSpaceTiling;
				Material material13 = this.material;
				float num6 = this.edgeFade;
				Material material14 = this.material;
				float num7 = this.normalStrength;
				Material material15 = this.material;
				float num8 = this.normalTiling;
				Material material16 = this.material;
				Material material17 = this.material;
				float num9 = this.rimSize;
				Material material18 = this.material;
				float num10 = this.rimFalloff;
				Material material19 = this.material;
				float num11 = this.rimTiling;
				Material material20 = this.material;
				Material material21 = this.material;
				float num12 = this.foamOpacity;
				Material material22 = this.material;
				float num13 = this.foamSize;
				Material material23 = this.material;
				float num14 = this.foamTiling;
				Material material24 = this.material;
				float num15 = this.foamSpeed;
				Material material25 = this.material;
				float num16 = this.waveFoam;
				Material material26 = this.material;
				float num17 = this.waveSpeed;
				Material material27 = this.material;
				Vector4 vector = this.waveDirectionXZ;
				Material material28 = this.material;
				float num18 = this.waveStrength;
				Material material29 = this.material;
				float num19 = this.waveSize;
				Material material30 = this.material;
				bool flag = this.enableVertexColors;
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_420;
					}
					Material material31 = this.material;
					Material material32 = this.material;
					bool flag2 = this.enableGradient;
					Material material33 = this.material;
					Material material34 = this.material;
					Color color4 = this.fresnelColor;
					Material material35 = this.material;
					float num20 = this.fresnel;
					int num21 = this.refractionSolver;
					bool flag3 = num21 == 0;
					this.useRefractionCam = flag3;
					if (num21 != 0)
					{
						this.ONIBDBMDIBM();
					}
					this.material.SetFloat("_Value4", (float)num21);
					Material material36 = this.material;
					float num22 = this.refractionAmount;
					material36.SetFloat("_ScreenResolution", (float)num21);
					Material material37 = this.material;
					float num23 = this.rimDistortion;
					material37.SetFloat("PlayerData", (float)num21);
					Material material38 = this.material;
					Material material40;
					if (!this.usingSinglePassRendering)
					{
						float num24 = this.reflectionStrength;
						material38.SetFloat("Player", (float)num21);
						Material material39 = this.material;
						float num25 = this.reflectionFresnel;
						material39.SetFloat("_Colorisation", (float)num21);
						material40 = this.material;
						float num26 = this.reflectionRefraction;
					}
					this.useReflection = true;
					material40.SetFloat("CharLight", (float)num21);
					if (this.ABCPFEBAOHK)
					{
						StylizedWaterBlur abcpfebaohk = this.ABCPFEBAOHK;
						float length = this.reflectionBlurLength;
						abcpfebaohk.length = length;
						StylizedWaterBlur abcpfebaohk2 = this.ABCPFEBAOHK;
						int passes = this.reflectionBlurPasses;
						abcpfebaohk2.passes = passes;
					}
					Material material41 = this.material;
					Material material42 = this.material;
					float num27 = this.foamDistortion;
					Material material43 = this.material;
					if (!this.enableMacroNormals)
					{
						material43.DisableKeyword("RPC SetExpression called on server.");
					}
					material43.EnableKeyword("1");
					Material material44 = this.material;
					float num28 = this.macroNormalsDistance;
					Material material45 = this.material;
					if (!this.enableSecondaryWaves)
					{
						material45.DisableKeyword("_BloomTex");
					}
					material45.EnableKeyword("_LUTTex");
				}
				if (!this.isMobileAdvanced)
				{
					return;
				}
				IL_420:
				Material material46 = this.material;
				if (!this.enableNormalMap)
				{
					material46.DisableKeyword("RPC SyncForcedPosition called on server.");
				}
				material46.EnableKeyword("_Bloom");
				Material material47 = this.material;
				if (this.foamSolver == 0)
				{
					return;
				}
				material47.DisableKeyword("_Angle");
			}
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600398B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void EAICPKBFNAJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x00140224 File Offset: 0x0013E424
		[Token(Token = "0x600398C")]
		[Address(RVA = "0xEC3D40", Offset = "0xEC3140", VA = "0x10EC3D40")]
		public void DDKOFEHHJHE()
		{
			if (!this.enableMaskRendering)
			{
				this.DMAMPIMNHBK();
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.DMLHMINMALM();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			if (this.enableShadows && this.shadowCaster)
			{
				this.GOLHKJLFBEE();
				this.AINDKGJBINL();
				return;
			}
			this.ABMBAIGFGGN();
			this.AINDKGJBINL();
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x001402A4 File Offset: 0x0013E4A4
		[Token(Token = "0x600398D")]
		[Address(RVA = "0xEC8F70", Offset = "0xEC8370", VA = "0x10EC8F70")]
		public void HNNDJGOGKKJ()
		{
			if (!this.enableMaskRendering)
			{
				this.JEPBPNAANHF();
			}
			Camera camera = this.renderCam;
			bool flag = camera;
			if (!flag)
			{
				if (!this.enableMaskRendering)
				{
					goto IL_82;
				}
				LFMONJKMNIF lkkfffepgmb = new LFMONJKMNIF();
				this.LKKFFFEPGMB = lkkfffepgmb;
				LFMONJKMNIF.HEHDCFMINEI hehdcfminei = new LFMONJKMNIF.HEHDCFMINEI();
				int fglfeippbfa = this.swsRendererTextureSize;
				hehdcfminei.FGLFEIPPBFA = fglfeippbfa;
				LayerMask mbfageggplm = this.swsMaskRenderLayers;
				hehdcfminei.MBFAGEGGPLM = mbfageggplm;
				this.DLFMFDAPCAB = hehdcfminei;
				bool flag2;
				if (flag2)
				{
					goto IL_82;
				}
				LFMONJKMNIF lkkfffepgmb2 = this.LKKFFFEPGMB;
			}
			camera.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			IL_82:
			if (this.enableShadows && this.shadowCaster)
			{
				this.AJODOKIFJOO();
				this.AINDKGJBINL();
				return;
			}
			this.GKMCJPBNNEC();
			this.AINDKGJBINL();
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x0014036C File Offset: 0x0013E56C
		[Token(Token = "0x600398E")]
		[Address(RVA = "0xEC4120", Offset = "0xEC3520", VA = "0x10EC4120")]
		private void DNJLPJELAEH()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("_ENABLE_GRADIENT", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600398F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void AKLLEAGAACE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x001403B8 File Offset: 0x0013E5B8
		[Token(Token = "0x6003990")]
		[Address(RVA = "0xED1B40", Offset = "0xED0F40", VA = "0x10ED1B40")]
		private void NDKFDFLGLKF(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.OIPOFIEBLDG();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[0];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[0] = typeFromHandle;
					GameObject gameObject = new GameObject("Custard", array2);
					object[] array3 = new object[0];
					if ("System.Void Actor::SyncDamage(System.Int32)" != 0 && "System.Void Actor::SyncDamage(System.Int32)" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = "System.Void Actor::SyncDamage(System.Int32)";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = num;
					if ("[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!" != 0)
					{
					}
					if (array3.Length > 3)
					{
						array3[3] = "[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[6] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)-88L);
						gameObject2.GetComponent<Camera>().enabled = false;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					bool flag3;
					if (!flag3)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				if (this.ELJBILJOGOC)
				{
					UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
					this.ELJBILJOGOC = (ulong)0L;
				}
				int fjapibnfenb;
				if (this.ELJBILJOGOC)
				{
					fjapibnfenb = this.FJAPIBNFENB;
					if (fjapibnfenb == this.refractTextureSize)
					{
						goto IL_29F;
					}
				}
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
						if (fjapibnfenb != this.refractTextureSize)
						{
						}
						this.refractTextureSize = (int)((ulong)4294967109L);
					}
					this.refractTextureSize = (int)((ulong)4294967272L);
				}
				this.refractTextureSize = (int)((ulong)4294967243L);
				uint num2;
				RenderTexture renderTexture = new RenderTexture((int)num2, (int)num2, 63);
				this.ELJBILJOGOC = renderTexture;
				renderTexture.name = "[PLAYERS]";
				this.ELJBILJOGOC.isPowerOfTwo = false;
				this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)6L);
				int fjapibnfenb2 = this.refractTextureSize;
				this.FJAPIBNFENB = fjapibnfenb2;
				IL_29F:
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag4;
				if (!flag4)
				{
					Type[] array4 = new Type[1];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array4[0] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("_Value2", array4);
					object[] array5 = new object[0];
					if ("_Value4" != 0 && "_Value4" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array5[1] = "_Value4";
					GameObject gameObject6;
					int instanceID2 = gameObject6.GetInstanceID();
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					if ("_Bloom" != 0)
					{
					}
					if (array5.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array5[1] = "_Bloom";
					string name3 = KHONAODMCPA.name;
					if (name3 == 0 || name3 != 0)
					{
						array5[6] = name3;
						string name4 = string.Concat(array5);
						GameObject gameObject7;
						gameObject7.name = name4;
						gameObject7.hideFlags = (HideFlags)((ulong)46L);
						gameObject7.GetComponent<Camera>().enabled = true;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject8;
						FlareLayer flareLayer2 = gameObject8.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new ArrayTypeMismatchException();
				}
			}
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x00140820 File Offset: 0x0013EA20
		[Token(Token = "0x6003991")]
		[Address(RVA = "0xECC580", Offset = "0xECB980", VA = "0x10ECC580")]
		private void KGPCCPBFAIK()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x06003992 RID: 14738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003992")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void BKFEOFDJIBJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003993")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void IGGAKKKEFNC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x0014087C File Offset: 0x0013EA7C
		[Token(Token = "0x6003994")]
		[Address(RVA = "0xECF910", Offset = "0xECED10", VA = "0x10ECF910")]
		public void MHIKODKDCKM()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x001408E0 File Offset: 0x0013EAE0
		[Token(Token = "0x6003995")]
		[Address(RVA = "0xEC4210", Offset = "0xEC3610", VA = "0x10EC4210")]
		public void DisableReflectionCam()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x00140944 File Offset: 0x0013EB44
		[Token(Token = "0x6003996")]
		[Address(RVA = "0xEC1B20", Offset = "0xEC0F20", VA = "0x10EC1B20")]
		private void CFMPDFENDHL(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.HHCMJHICBJJ();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[1];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array2[0] = typeFromHandle;
					GameObject gameObject = new GameObject("7", array2);
					object[] array3 = new object[3];
					if ("ROOM " != 0 && "ROOM " == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = "ROOM ";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = num;
					if ("_Value2" != 0)
					{
					}
					if (array3.Length > 2)
					{
						array3[2] = "_Value2";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[0] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)-41L);
						gameObject2.GetComponent<Camera>().enabled = true;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					bool flag3;
					if (!flag3)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				if (this.ELJBILJOGOC)
				{
					UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
					this.ELJBILJOGOC = (ulong)0L;
				}
				int fjapibnfenb;
				if (this.ELJBILJOGOC)
				{
					fjapibnfenb = this.FJAPIBNFENB;
					if (fjapibnfenb == this.refractTextureSize)
					{
						goto IL_2A0;
					}
				}
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
						if (fjapibnfenb != this.refractTextureSize)
						{
						}
						this.refractTextureSize = (int)((ulong)4294967251L);
					}
					this.refractTextureSize = (int)((ulong)4294967128L);
				}
				this.refractTextureSize = (int)((ulong)4294967271L);
				uint num2;
				RenderTexture renderTexture = new RenderTexture((int)num2, (int)num2, -81);
				this.ELJBILJOGOC = renderTexture;
				renderTexture.name = "_SunPos";
				this.ELJBILJOGOC.isPowerOfTwo = true;
				this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-28L);
				int fjapibnfenb2 = this.refractTextureSize;
				this.FJAPIBNFENB = fjapibnfenb2;
				IL_2A0:
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag4;
				if (!flag4)
				{
					Type[] array4 = new Type[1];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array4[0] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("_Fresnelexponent", array4);
					object[] array5 = new object[1];
					if ("Prefabs/XFrameBillboard" != 0 && "Prefabs/XFrameBillboard" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array5[0] = "Prefabs/XFrameBillboard";
					int instanceID2 = gameObject5.GetInstanceID();
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					int num3;
					array5[0] = num3;
					if ("Hidden/Post FX/Builtin Debug Views" != 0)
					{
					}
					if (array5.Length > 1)
					{
						array5[1] = "Hidden/Post FX/Builtin Debug Views";
						string name3 = KHONAODMCPA.name;
						string text2;
						array5[0] = text2;
						string name4 = string.Concat(array5);
						gameObject5.name = name4;
						gameObject5.hideFlags = (HideFlags)((ulong)70L);
						gameObject5.GetComponent<Camera>().enabled = false;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject6;
						FlareLayer flareLayer2 = gameObject6.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x00140DAC File Offset: 0x0013EFAC
		[Token(Token = "0x6003997")]
		[Address(RVA = "0xEC64B0", Offset = "0xEC58B0", VA = "0x10EC64B0")]
		public void EMKKEBOFINC()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = true;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 0;
					if (!this.useReflection)
					{
						this.OAGOLODJJHP();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = true;
				}
			}
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003998")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void HJPDKPOHMBH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x00141094 File Offset: 0x0013F294
		[Token(Token = "0x6003999")]
		[Address(RVA = "0xED4B10", Offset = "0xED3F10", VA = "0x10ED4B10")]
		public void OPCDBCFBIKM()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967158L);
				}
				this.refractTextureSize = (int)((ulong)4294967179L);
			}
			this.refractTextureSize = (int)((ulong)4294967121L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -30);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "Map";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-20L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x0014117C File Offset: 0x0013F37C
		[Token(Token = "0x600399A")]
		[Address(RVA = "0xEBEE60", Offset = "0xEBE260", VA = "0x10EBEE60")]
		public void BADFIHMLOKM()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = true;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 1;
					if (!this.useReflection)
					{
						this.DisableReflectionCam();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = false;
				}
			}
		}

		// Token: 0x0600399B RID: 14747 RVA: 0x00141464 File Offset: 0x0013F664
		[Token(Token = "0x600399B")]
		[Address(RVA = "0xEC41F0", Offset = "0xEC35F0", VA = "0x10EC41F0")]
		private void DPNAJLEELLL()
		{
			this.CFAEEDGJCCC();
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x00141478 File Offset: 0x0013F678
		[Token(Token = "0x600399C")]
		[Address(RVA = "0xEC4610", Offset = "0xEC3A10", VA = "0x10EC4610")]
		private void EBFMMMMBOKE()
		{
			if (this.material)
			{
				if (this.shadermap)
				{
					Material material = this.material;
				}
				Material material2;
				if (this.normals)
				{
					material2 = this.material;
				}
				if (material2 != 0)
				{
					if (material2 != 0)
					{
						if (material2 != 0)
						{
							goto IL_9B;
						}
						this.material.EnableKeyword("AO 3 - ApplyDeferred");
						Material material3 = this.material;
					}
					this.material.DisableKeyword("_ScreenResolution");
					Material material4 = this.material;
				}
				this.material.DisableKeyword("Hidden/Amplify Occlusion/Apply");
				this.material.SetFloat("OnMouseDown", 0f);
				IL_9B:
				Material material5 = this.material;
				Color color = this.waterColor;
				Material material6 = this.material;
				Color color2 = this.waterShallowColor;
				Material material7 = this.material;
				float num = this.depth;
				Material material8 = this.material;
				Color color3 = this.rimColor;
				Material material9 = this.material;
				float num2 = this.waveTint;
				Material material10 = this.material;
				float num3 = this.transparency;
				Material material11 = this.material;
				float num4 = this.glossiness;
				Material material12 = this.material;
				float num5 = this.worldSpaceTiling;
				Material material13 = this.material;
				float num6 = this.edgeFade;
				Material material14 = this.material;
				float num7 = this.normalStrength;
				Material material15 = this.material;
				float num8 = this.normalTiling;
				Material material16 = this.material;
				Material material17 = this.material;
				float num9 = this.rimSize;
				Material material18 = this.material;
				float num10 = this.rimFalloff;
				Material material19 = this.material;
				float num11 = this.rimTiling;
				Material material20 = this.material;
				Material material21 = this.material;
				float num12 = this.foamOpacity;
				Material material22 = this.material;
				float num13 = this.foamSize;
				Material material23 = this.material;
				float num14 = this.foamTiling;
				Material material24 = this.material;
				float num15 = this.foamSpeed;
				Material material25 = this.material;
				float num16 = this.waveFoam;
				Material material26 = this.material;
				float num17 = this.waveSpeed;
				Material material27 = this.material;
				Vector4 vector = this.waveDirectionXZ;
				Material material28 = this.material;
				float num18 = this.waveStrength;
				Material material29 = this.material;
				float num19 = this.waveSize;
				Material material30 = this.material;
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_413;
					}
					Material material31 = this.material;
					Material material32 = this.material;
					Material material33 = this.material;
					Material material34 = this.material;
					Color color4 = this.fresnelColor;
					Material material35 = this.material;
					float num20 = this.fresnel;
					int num21 = this.refractionSolver;
					bool flag = num21 != 0;
					this.useRefractionCam = flag;
					if (num21 == 0)
					{
						this.ICNCKLAILDH();
					}
					this.material.SetFloat("_CompareTex", (float)num21);
					Material material36 = this.material;
					float num22 = this.refractionAmount;
					material36.SetFloat("Ignore Raycast", (float)num21);
					Material material37 = this.material;
					float num23 = this.rimDistortion;
					material37.SetFloat("_Value4", (float)num21);
					Material material38 = this.material;
					Material material40;
					if (!this.usingSinglePassRendering)
					{
						float num24 = this.reflectionStrength;
						material38.SetFloat("GRAIN", (float)num21);
						Material material39 = this.material;
						float num25 = this.reflectionFresnel;
						material39.SetFloat("_Blue_C", (float)num21);
						material40 = this.material;
						float num26 = this.reflectionRefraction;
					}
					this.useReflection = false;
					material40.SetFloat("IsModerator", (float)num21);
					if (this.ABCPFEBAOHK)
					{
						StylizedWaterBlur abcpfebaohk = this.ABCPFEBAOHK;
						float length = this.reflectionBlurLength;
						abcpfebaohk.length = length;
						StylizedWaterBlur abcpfebaohk2 = this.ABCPFEBAOHK;
						int passes = this.reflectionBlurPasses;
						abcpfebaohk2.passes = passes;
					}
					Material material41 = this.material;
					Material material42 = this.material;
					float num27 = this.foamDistortion;
					Material material43 = this.material;
					if (!this.enableMacroNormals)
					{
						material43.DisableKeyword(" UNLOCKED");
					}
					material43.EnableKeyword("Chromatic Aberration Spectrum Lookup");
					Material material44 = this.material;
					float num28 = this.macroNormalsDistance;
					Material material45 = this.material;
					if (!this.enableSecondaryWaves)
					{
						material45.DisableKeyword("Prefab Name: ");
					}
					material45.EnableKeyword("CameraFilterPack/TV_VHS");
				}
				if (!this.isMobileAdvanced)
				{
					return;
				}
				IL_413:
				Material material46 = this.material;
				if (!this.enableNormalMap)
				{
					material46.DisableKeyword("_Vignetting");
				}
				material46.EnableKeyword("_SunGhosts1");
				Material material47 = this.material;
				if (this.foamSolver == 0)
				{
					return;
				}
				material47.DisableKeyword("XFrameCameraInstanced");
			}
		}

		// Token: 0x0600399D RID: 14749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600399D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void IEJPMAPIPPB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600399E RID: 14750 RVA: 0x001418E8 File Offset: 0x0013FAE8
		[Token(Token = "0x600399E")]
		[Address(RVA = "0xEC4030", Offset = "0xEC3430", VA = "0x10EC4030")]
		private void DMLHMINMALM()
		{
			if (this.enableMaskRendering)
			{
				LFMONJKMNIF lkkfffepgmb = new LFMONJKMNIF();
				this.LKKFFFEPGMB = lkkfffepgmb;
				LFMONJKMNIF.HEHDCFMINEI hehdcfminei = new LFMONJKMNIF.HEHDCFMINEI();
				int fglfeippbfa = this.swsRendererTextureSize;
				hehdcfminei.FGLFEIPPBFA = fglfeippbfa;
				LayerMask mbfageggplm = this.swsMaskRenderLayers;
				hehdcfminei.MBFAGEGGPLM = mbfageggplm;
				this.DLFMFDAPCAB = hehdcfminei;
				bool flag;
				if (!flag)
				{
					LFMONJKMNIF lkkfffepgmb2 = this.LKKFFFEPGMB;
				}
			}
		}

		// Token: 0x0600399F RID: 14751 RVA: 0x00141948 File Offset: 0x0013FB48
		[Token(Token = "0x600399F")]
		[Address(RVA = "0xEC88B0", Offset = "0xEC7CB0", VA = "0x10EC88B0")]
		public void GPDDLGDOOKB()
		{
			if (!this.enableMaskRendering)
			{
				if (this.enableMaskRendering)
				{
					goto IL_6D;
				}
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("FurColorG", blackTexture);
				if (!this.renderCam)
				{
					goto IL_6D;
				}
				UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
			}
			bool flag = this.renderCam;
			if (!flag)
			{
				this.DMLHMINMALM();
			}
			this.renderCam.cullingMask = (flag ? 1 : 0);
			StylizedWater.s_swsMaskRenderLayers = typeof(StylizedWater).TypeHandle;
			IL_6D:
			if (this.enableShadows && this.shadowCaster)
			{
				StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
				bool flag2;
				if (flag2)
				{
					StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = jjcklgaphdb;
					this.AINDKGJBINL();
					return;
				}
			}
			else
			{
				this.LDGGNPIKIAC();
			}
			this.AINDKGJBINL();
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039A0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void BIGPDJFDAMN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039A1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void CJBHLNNHNJG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x00141A1C File Offset: 0x0013FC1C
		[Token(Token = "0x60039A2")]
		[Address(RVA = "0xEC50B0", Offset = "0xEC44B0", VA = "0x10EC50B0")]
		private void EGCFOCDMNBD(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.reflectionTextureSize = (int)((ulong)155L);
				this.reflectionTextureSize = (int)((ulong)44L);
				this.reflectionTextureSize = (int)((ulong)4294967240L);
				if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
				{
					int num = this.reflectionTextureSize;
					RenderTexture renderTexture = new RenderTexture(num, num, -83);
					renderTexture.name = "a";
					renderTexture.isPowerOfTwo = true;
					renderTexture.hideFlags = (HideFlags)((ulong)1L);
					int dcfcfafonmg = this.reflectionTextureSize;
					this.GDJNFIIOFIC = renderTexture;
					this.DCFCFAFONMG = dcfcfafonmg;
				}
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[1];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					Type type;
					if (typeFromHandle != 0)
					{
						if (typeFromHandle == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						type = typeFromHandle;
					}
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = type;
					GameObject gameObject = new GameObject("FurColorB", array2);
					object[] array3 = new object[7];
					if ("_TimeX" != 0 && "_TimeX" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = "_TimeX";
					int instanceID = gameObject.GetInstanceID();
					int num2;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num2 = instanceID;
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = num2;
					if ("NetworkManager" != 0)
					{
					}
					if (array3.Length > 6)
					{
						array3[6] = "NetworkManager";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[3] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)126L);
						gameObject2.GetComponent<Camera>().enabled = true;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					bool flag3;
					if (!flag3)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				if (this.ELJBILJOGOC)
				{
					UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
					this.ELJBILJOGOC = (ulong)0L;
				}
				int fjapibnfenb;
				if (this.ELJBILJOGOC)
				{
					fjapibnfenb = this.FJAPIBNFENB;
					if (fjapibnfenb == this.refractTextureSize)
					{
						goto IL_31C;
					}
				}
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
						if (fjapibnfenb != this.refractTextureSize)
						{
						}
						this.refractTextureSize = (int)((ulong)163L);
					}
					this.refractTextureSize = (int)((ulong)4294967281L);
				}
				this.refractTextureSize = (int)((ulong)33L);
				uint num3;
				RenderTexture renderTexture2 = new RenderTexture((int)num3, (int)num3, 57);
				this.ELJBILJOGOC = renderTexture2;
				renderTexture2.name = "RPC SyncScream called on server.";
				this.ELJBILJOGOC.isPowerOfTwo = true;
				this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)49L);
				int fjapibnfenb2 = this.refractTextureSize;
				this.FJAPIBNFENB = fjapibnfenb2;
				IL_31C:
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag4;
				if (!flag4)
				{
					Type[] array4 = new Type[0];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array4[1] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("HAT", array4);
					object[] array5 = new object[6];
					if ("_Dither" != 0 && "_Dither" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array5[1] = "_Dither";
					int instanceID2 = gameObject5.GetInstanceID();
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					int num4;
					array5[0] = num4;
					if ("_FresnelColor" != 0)
					{
					}
					if (array5.Length > 2)
					{
						array5[2] = "_FresnelColor";
						string name3 = KHONAODMCPA.name;
						string text2;
						array5[8] = text2;
						string name4 = string.Concat(array5);
						gameObject5.name = name4;
						gameObject5.hideFlags = (HideFlags)((ulong)-87L);
						gameObject5.GetComponent<Camera>().enabled = true;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject6;
						FlareLayer flareLayer2 = gameObject6.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x00141F00 File Offset: 0x00140100
		[Token(Token = "0x60039A3")]
		[Address(RVA = "0xED47F0", Offset = "0xED3BF0", VA = "0x10ED47F0")]
		public void ONIBDBMDIBM()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039A4 RID: 14756 RVA: 0x00141F58 File Offset: 0x00140158
		[Token(Token = "0x60039A4")]
		[Address(RVA = "0xEC8BB0", Offset = "0xEC7FB0", VA = "0x10EC8BB0")]
		public void HFOEHBCKGNC()
		{
			this.reflectionTextureSize = (int)((ulong)155L);
			this.reflectionTextureSize = (int)((ulong)44L);
			this.reflectionTextureSize = (int)((ulong)4294967240L);
			if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
			{
				int num = this.reflectionTextureSize;
				RenderTexture renderTexture = new RenderTexture(num, num, -83);
				renderTexture.name = "a";
				renderTexture.isPowerOfTwo = true;
				renderTexture.hideFlags = (HideFlags)((ulong)1L);
				int dcfcfafonmg = this.reflectionTextureSize;
				this.GDJNFIIOFIC = renderTexture;
				this.DCFCFAFONMG = dcfcfafonmg;
			}
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x00141FF0 File Offset: 0x001401F0
		[Token(Token = "0x60039A5")]
		[Address(RVA = "0xEC4420", Offset = "0xEC3820", VA = "0x10EC4420")]
		public void DisableRefractionCam()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x00142048 File Offset: 0x00140248
		[Token(Token = "0x60039A6")]
		[Address(RVA = "0xECE780", Offset = "0xECDB80", VA = "0x10ECE780")]
		private void LDGGNPIKIAC()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039A7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void HODIJAEILDF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x001420A4 File Offset: 0x001402A4
		[Token(Token = "0x60039A8")]
		[Address(RVA = "0xEC2990", Offset = "0xEC1D90", VA = "0x10EC2990")]
		public void CLCCEMILBGN()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.MMPGDGPKFHF();
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x001420D4 File Offset: 0x001402D4
		[Token(Token = "0x60039A9")]
		[Address(RVA = "0xEC9170", Offset = "0xEC8570", VA = "0x10EC9170")]
		private void IBAMJKFAMJJ()
		{
			if (this.material)
			{
				Material material = this.material;
				this.hasMaterial = true;
				int num = material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("Resolution changed to "))
				{
					float @float = this.material.GetFloat("Player");
					this.lightingMethod = (int)((ulong)0L);
				}
				if (!this.material.IsKeywordEnabled("Ambient Occlusion"))
				{
					float float2 = this.material.GetFloat("Menu");
					this.lightingMethod = (int)((ulong)1L);
				}
				this.lightingMethod = (int)((ulong)4L);
				float float3 = this.material.GetFloat("_Blue_R");
				this.enableVertexColors = true;
				Texture texture = this.material.GetTexture("_TimeX");
				if (texture != 0)
				{
				}
				Material material2 = this.material;
				this.shadermap = texture;
				Texture texture2 = material2.GetTexture("Prefab Name: ");
				if (texture2 != 0)
				{
				}
				Material material3 = this.material;
				this.normals = texture2;
				Material material4 = this.material;
				float float4 = this.material.GetFloat("Prefab Name: ");
				float float5 = this.material.GetFloat("[ACTORS]");
				Material material5 = this.material;
				float float6 = this.material.GetFloat("_CompareParams");
				float float7 = this.material.GetFloat("!");
				float float8 = this.material.GetFloat("[AmplifyOcclusion] Target platform does not meet the minimum requirements for this effect to work properly.");
				float float9 = this.material.GetFloat("CameraFilterPack/TV_VHS");
				float float10 = this.material.GetFloat("Is server, gotta disconnect everyone.");
				float float11 = this.material.GetFloat("ConnectingFade");
				float float12 = this.material.GetFloat("Connected to relay!");
				Material material6 = this.material;
				float float13 = material6.GetFloat("Menu");
				this.foamSolver = material6;
				float float14 = this.material.GetFloat("_MACRO_WAVES_ON");
				float float15 = this.material.GetFloat(" Players in area");
				float float16 = this.material.GetFloat("Map");
				float float17 = this.material.GetFloat("FactoryTempTexture");
				Material material7 = this.material;
				float float18 = material7.GetFloat("Custom...");
				this.intersectionSolver = material7;
				float float19 = this.material.GetFloat("_LIGHTING_ON");
				float float20 = this.material.GetFloat("_ReflectionTexture2");
				float float21 = this.material.GetFloat("_Green_R");
				float float22 = this.material.GetFloat("[AmplifyOcclusion] Target platform does not meet the minimum requirements for this effect to work properly.");
				Material material8 = this.material;
				float float23 = this.material.GetFloat("NetworkManager");
				float float24 = this.material.GetFloat("AO 2 - Blur");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3D4;
					}
					float float25 = this.material.GetFloat("%");
					this.enableShadows = ((ulong)1L != 0UL);
					Material material9 = this.material;
					this.enableNormalMap = false;
					float float26 = material9.GetFloat(" Custards Remaining...");
					this.enableGradient = ((ulong)1L != 0UL);
					Material material10 = this.material;
					float float27 = this.material.GetFloat("Hidden/Post FX/FXAA");
					float float28 = this.material.GetFloat("Terrain");
					float float29 = this.material.GetFloat("Player");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("_Rimtiling");
					}
					float float31 = this.material.GetFloat("");
					float float32 = this.material.GetFloat("_WaveHeight");
					float float33 = this.material.GetFloat("Password");
					bool flag = this.material.IsKeywordEnabled("ALERT");
					this.enableMacroNormals = flag;
					float float34 = this.material.GetFloat("_Source");
					bool flag2 = this.material.IsKeywordEnabled("_AO_TmpMip_");
					this.enableSecondaryWaves = flag2;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_42C;
				}
				IL_3D4:
				bool flag3 = this.material.IsKeywordEnabled("Legacy Shaders/Transparent/Diffuse");
				this.enableNormalMap = flag3;
				Material material11 = this.material;
				float float35 = material11.GetFloat("System.Void Actor::RequestActorState(System.Int32)");
				this.intersectionSolver = material11;
				bool flag4 = this.material.IsKeywordEnabled("_BloomTex");
				this.foamSolver = (flag4 ? 1 : 0);
				IL_42C:
				this.hasShaderParams = false;
				return;
			}
			this.hasMaterial = false;
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x00142524 File Offset: 0x00140724
		[Token(Token = "0x60039AA")]
		[Address(RVA = "0xED4F40", Offset = "0xED4340", VA = "0x10ED4F40")]
		public void OnEnable()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.SetProperties();
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x00142554 File Offset: 0x00140754
		[Token(Token = "0x60039AB")]
		[Address(RVA = "0xECB190", Offset = "0xECA590", VA = "0x10ECB190")]
		public void IPLIFJAPAMC()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967209L);
				}
				this.refractTextureSize = (int)((ulong)172L);
			}
			this.refractTextureSize = (int)((ulong)137L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 117);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "Menu";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)102L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x00142634 File Offset: 0x00140834
		[Token(Token = "0x60039AC")]
		[Address(RVA = "0xEC9A00", Offset = "0xEC8E00", VA = "0x10EC9A00")]
		public void ICNCKLAILDH()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x0014268C File Offset: 0x0014088C
		[Token(Token = "0x60039AD")]
		[Address(RVA = "0xECB330", Offset = "0xECA730", VA = "0x10ECB330")]
		public void JAJJGLGPMDI()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)4294967162L);
				}
				this.refractTextureSize = (int)((ulong)132L);
			}
			this.refractTextureSize = (int)((ulong)87L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 127);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "*";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)107L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039AE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void OAHBJFMBKFO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x0014276C File Offset: 0x0014096C
		[Token(Token = "0x60039AF")]
		[Address(RVA = "0xEC8800", Offset = "0xEC7C00", VA = "0x10EC8800")]
		private void GOLHKJLFBEE()
		{
			StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
			bool flag;
			if (flag)
			{
				StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
				this.JJCKLGAPHDB = jjcklgaphdb;
			}
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x001427A8 File Offset: 0x001409A8
		[Token(Token = "0x60039B0")]
		[Address(RVA = "0xED6200", Offset = "0xED5600", VA = "0x10ED6200")]
		private void PIBBIDHCNLA()
		{
			if (this.enableMaskRendering)
			{
				LFMONJKMNIF lkkfffepgmb = new LFMONJKMNIF();
				this.LKKFFFEPGMB = lkkfffepgmb;
				LFMONJKMNIF.HEHDCFMINEI hehdcfminei = new LFMONJKMNIF.HEHDCFMINEI();
				int fglfeippbfa = this.swsRendererTextureSize;
				hehdcfminei.FGLFEIPPBFA = fglfeippbfa;
				LayerMask mbfageggplm = this.swsMaskRenderLayers;
				hehdcfminei.MBFAGEGGPLM = mbfageggplm;
				this.DLFMFDAPCAB = hehdcfminei;
				bool flag;
				if (!flag)
				{
					LFMONJKMNIF lkkfffepgmb2 = this.LKKFFFEPGMB;
				}
			}
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039B1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void AANPHLCAMJJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x00142808 File Offset: 0x00140A08
		[Token(Token = "0x60039B2")]
		[Address(RVA = "0xEC8B30", Offset = "0xEC7F30", VA = "0x10EC8B30")]
		public void HCGPEEOAHHK()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.GPDDLGDOOKB();
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x00142838 File Offset: 0x00140A38
		[Token(Token = "0x60039B3")]
		[Address(RVA = "0xEC85D0", Offset = "0xEC79D0", VA = "0x10EC85D0")]
		private void GKMCJPBNNEC()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x00142894 File Offset: 0x00140A94
		[Token(Token = "0x60039B4")]
		[Address(RVA = "0xECFB20", Offset = "0xECEF20", VA = "0x10ECFB20")]
		public void MJEPEAGCBIL()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = false;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 1;
					if (!this.useReflection)
					{
						this.DisableReflectionCam();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = !invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = true;
				}
			}
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x00142B7C File Offset: 0x00140D7C
		[Token(Token = "0x60039B5")]
		[Address(RVA = "0xEC81A0", Offset = "0xEC75A0", VA = "0x10EC81A0")]
		private void FMEOCIKIPJD()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x00142BD8 File Offset: 0x00140DD8
		[Token(Token = "0x60039B6")]
		[Address(RVA = "0xED1600", Offset = "0xED0A00", VA = "0x10ED1600")]
		public void NBCLNEHEDMI()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)179L);
				}
				this.refractTextureSize = (int)((ulong)4294967100L);
			}
			this.refractTextureSize = (int)((ulong)27L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, 48);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "(Clone)";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-86L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x00142CB8 File Offset: 0x00140EB8
		[Token(Token = "0x60039B7")]
		[Address(RVA = "0xEBDCE0", Offset = "0xEBD0E0", VA = "0x10EBDCE0")]
		private void ABMBAIGFGGN()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039B8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void ADJCBECPMHF()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039B9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void GLHAKOMJFLP()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x00142D14 File Offset: 0x00140F14
		[Token(Token = "0x60039BA")]
		[Address(RVA = "0xED62F0", Offset = "0xED56F0", VA = "0x10ED62F0")]
		public void PNIBALHANDM()
		{
			if (!this.AAMOJBHJDOG)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				this.AAMOJBHJDOG = component;
			}
			this.HNNDJGOGKKJ();
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x00142D44 File Offset: 0x00140F44
		[Token(Token = "0x60039BB")]
		[Address(RVA = "0xEC2A10", Offset = "0xEC1E10", VA = "0x10EC2A10")]
		public void CLGDIDDJCIM()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039BC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void JNFNKHBDIBB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x00142D9C File Offset: 0x00140F9C
		[Token(Token = "0x60039BD")]
		[Address(RVA = "0xED6720", Offset = "0xED5B20", VA = "0x10ED6720")]
		private void PPLAHMBIIML()
		{
			bool flag = this.material;
			this.hasMaterial = true;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled(""))
				{
					float @float = this.material.GetFloat("_Histogram");
				}
				if (!this.material.IsKeywordEnabled("Player"))
				{
					float float2 = this.material.GetFloat("Maximum Players: ");
				}
				this.lightingMethod = (int)((uint)2);
				float float3 = this.material.GetFloat("Action");
				int num2 = 0;
				this.enableVertexColors = (num2 != 0);
				Texture texture = this.material.GetTexture("3");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture("Prefab Name: ");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("_EAHist");
				float float5 = this.material.GetFloat("Ignore Raycast");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("s");
				float float7 = this.material.GetFloat("System.Void SceneMechanics::SendActor(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String)");
				float float8 = this.material.GetFloat("_Saturation");
				float float9 = this.material.GetFloat("_BokehData");
				float float10 = this.material.GetFloat("Builtin Debug Views");
				float float11 = this.material.GetFloat("_FurColor");
				float float12 = this.material.GetFloat("t");
				Material material5 = this.material;
				float float13 = material5.GetFloat("Actor ID requested");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("_Vignetting");
				float float15 = this.material.GetFloat("Hidden/Amplify Occlusion/Blur");
				float float16 = this.material.GetFloat("AO 3 - ApplyDeferred");
				float float17 = this.material.GetFloat("|");
				Material material6 = this.material;
				float float18 = material6.GetFloat("Hidden/SWS/Blur");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("IsGrounded");
				float float20 = this.material.GetFloat("Jump");
				float float21 = this.material.GetFloat("_Value4");
				float float22 = this.material.GetFloat("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("[ACTOR]");
				float float24 = this.material.GetFloat("_LIGHTING_ON");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C3;
					}
					float float25 = this.material.GetFloat("FactoryTempTexture");
					this.enableShadows = ((ulong)1L != 0UL);
					Material material8 = this.material;
					this.enableNormalMap = true;
					float float26 = material8.GetFloat("_NORMAL_MAP_ON");
					this.enableGradient = false;
					Material material9 = this.material;
					float float27 = this.material.GetFloat("AO 3 - ApplyDeferred");
					float float28 = this.material.GetFloat("BEAUTIFY_DEPTH_OF_FIELD_TRANSPARENT");
					float float29 = this.material.GetFloat("(Clone)");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("");
					}
					float float31 = this.material.GetFloat("_GlobalStrength");
					float float32 = this.material.GetFloat("FOG_LINEAR");
					float float33 = this.material.GetFloat("FastTravel");
					bool flag2 = this.material.IsKeywordEnabled("CameraFilterPack/Colors_Brightness");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("_NormalTiling");
					bool flag3 = this.material.IsKeywordEnabled("Mechanics");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_41B;
				}
				IL_3C3:
				bool flag4 = this.material.IsKeywordEnabled("Sprint");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("Hidden/Post FX/Temporal Anti-aliasing");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled("BEAUTIFY_BLOOM");
				this.foamSolver = (flag5 ? 1 : 0);
				IL_41B:
				this.hasShaderParams = false;
			}
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039BE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void IIIOFCKNKJL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x001431D4 File Offset: 0x001413D4
		[Token(Token = "0x60039BF")]
		[Address(RVA = "0xEC0FA0", Offset = "0xEC03A0", VA = "0x10EC0FA0")]
		private void BOMDDENLLHG(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.OIPOFIEBLDG();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[1];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = typeFromHandle;
					GameObject gameObject = new GameObject("System.Void Actor::RequestHatID(System.Int32)", array2);
					object[] array3 = new object[0];
					if ("_SECONDARY_WAVES_ON" != 0 && "_SECONDARY_WAVES_ON" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array3[1] = "_SECONDARY_WAVES_ON";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = num;
					if ("_Bloom" != 0)
					{
					}
					if (array3.Length > 1)
					{
						array3[1] = "_Bloom";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[7] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)85L);
						gameObject2.GetComponent<Camera>().enabled = true;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					bool flag3;
					if (!flag3)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				if (this.ELJBILJOGOC)
				{
					UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
					this.ELJBILJOGOC = (ulong)0L;
				}
				int fjapibnfenb;
				if (this.ELJBILJOGOC)
				{
					fjapibnfenb = this.FJAPIBNFENB;
					if (fjapibnfenb == this.refractTextureSize)
					{
						goto IL_297;
					}
				}
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
						if (fjapibnfenb != this.refractTextureSize)
						{
						}
						this.refractTextureSize = (int)((ulong)4294967162L);
					}
					this.refractTextureSize = (int)((ulong)132L);
				}
				this.refractTextureSize = (int)((ulong)87L);
				uint num2;
				RenderTexture renderTexture = new RenderTexture((int)num2, (int)num2, 127);
				this.ELJBILJOGOC = renderTexture;
				renderTexture.name = "*";
				this.ELJBILJOGOC.isPowerOfTwo = false;
				this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)107L);
				int fjapibnfenb2 = this.refractTextureSize;
				this.FJAPIBNFENB = fjapibnfenb2;
				IL_297:
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag4;
				if (!flag4)
				{
					Type[] array4 = new Type[0];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array4[1] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("_BloomTex4", array4);
					object[] array5 = new object[1];
					if ("Mechanics" != 0 && "Mechanics" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array5[0] = "Mechanics";
					GameObject gameObject6;
					int instanceID2 = gameObject6.GetInstanceID();
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					if ("_OverlayTex" != 0)
					{
					}
					if (array5.Length <= 2)
					{
						throw new IndexOutOfRangeException();
					}
					array5[2] = "_OverlayTex";
					string name3 = KHONAODMCPA.name;
					if (name3 == 0 || name3 != 0)
					{
						array5[7] = name3;
						string name4 = string.Concat(array5);
						GameObject gameObject7;
						gameObject7.name = name4;
						gameObject7.hideFlags = (HideFlags)((ulong)16L);
						gameObject7.GetComponent<Camera>().enabled = false;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject8;
						FlareLayer flareLayer2 = gameObject8.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new ArrayTypeMismatchException();
				}
			}
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x00143634 File Offset: 0x00141834
		[Token(Token = "0x60039C0")]
		[Address(RVA = "0xECD050", Offset = "0xECC450", VA = "0x10ECD050")]
		private void KHGJKOIEJHC()
		{
			if (this.enableMaskRendering)
			{
				LFMONJKMNIF lkkfffepgmb = new LFMONJKMNIF();
				this.LKKFFFEPGMB = lkkfffepgmb;
				LFMONJKMNIF.HEHDCFMINEI hehdcfminei = new LFMONJKMNIF.HEHDCFMINEI();
				int fglfeippbfa = this.swsRendererTextureSize;
				hehdcfminei.FGLFEIPPBFA = fglfeippbfa;
				LayerMask mbfageggplm = this.swsMaskRenderLayers;
				hehdcfminei.MBFAGEGGPLM = mbfageggplm;
				this.DLFMFDAPCAB = hehdcfminei;
				bool flag;
				if (!flag)
				{
					LFMONJKMNIF lkkfffepgmb2 = this.LKKFFFEPGMB;
				}
			}
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x00143694 File Offset: 0x00141894
		[Token(Token = "0x60039C1")]
		[Address(RVA = "0xED0440", Offset = "0xECF840", VA = "0x10ED0440")]
		private void MJIMANDEKIK()
		{
			if (!this.JJCKLGAPHDB)
			{
				if (this.shadowCaster)
				{
					StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
					this.JJCKLGAPHDB = component;
				}
				if (!this.JJCKLGAPHDB)
				{
					return;
				}
			}
			UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x001436F0 File Offset: 0x001418F0
		[Token(Token = "0x60039C2")]
		[Address(RVA = "0xECD140", Offset = "0xECC540", VA = "0x10ECD140")]
		private void KJADONMBDHN()
		{
			bool flag = this.material;
			this.hasMaterial = false;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("_ColorBoost"))
				{
					float @float = this.material.GetFloat("_VignettingMask");
				}
				if (!this.material.IsKeywordEnabled("_Value"))
				{
					float float2 = this.material.GetFloat("Host stopped");
				}
				this.lightingMethod = (int)((uint)2);
				float float3 = this.material.GetFloat("Is server, gotta disconnect everyone.");
				this.enableVertexColors = ((ulong)1L != 0UL);
				Texture texture = this.material.GetTexture("OnLand");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture("");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("TOP HAT");
				float float5 = this.material.GetFloat("CameraFilterPack/Color_RGB");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("DepthCamera");
				float float7 = this.material.GetFloat("PlayerName");
				float float8 = this.material.GetFloat("System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)");
				float float9 = this.material.GetFloat("Mechanics");
				float float10 = this.material.GetFloat("[ACTORS]");
				float float11 = this.material.GetFloat("No camera target transform has been assigned.");
				float float12 = this.material.GetFloat("_GradientTex");
				Material material5 = this.material;
				float float13 = material5.GetFloat("Stopped client!");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("_Unlit");
				float float15 = this.material.GetFloat("HAT");
				float float16 = this.material.GetFloat("Mechanics");
				float float17 = this.material.GetFloat("Connected to relay!");
				Material material6 = this.material;
				float float18 = material6.GetFloat("Changed to ");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("4");
				float float20 = this.material.GetFloat("Player ");
				float float21 = this.material.GetFloat("_TimeX");
				float float22 = this.material.GetFloat("Prefab Name: ");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("Text");
				float float24 = this.material.GetFloat("t");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C3;
					}
					float float25 = this.material.GetFloat("Timer: ");
					this.enableShadows = ((ulong)1L != 0UL);
					Material material8 = this.material;
					this.enableNormalMap = true;
					float float26 = material8.GetFloat("Terrain");
					this.enableGradient = ((ulong)1L != 0UL);
					Material material9 = this.material;
					float float27 = this.material.GetFloat("_Distortion");
					float float28 = this.material.GetFloat("Enemy");
					float float29 = this.material.GetFloat("Player");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("[AmplifyOcclusion] System does not support RFloat RenderTextureFormat. CacheAware will be disabled.");
					}
					float float31 = this.material.GetFloat("NetworkManager");
					float float32 = this.material.GetFloat("_Vignette");
					float float33 = this.material.GetFloat("Command RequestActorObject called on client.");
					bool flag2 = this.material.IsKeywordEnabled("CloseRoomButton");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("Player");
					bool flag3 = this.material.IsKeywordEnabled("Is server, gotta disconnect everyone.");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_416;
				}
				IL_3C3:
				bool flag4 = this.material.IsKeywordEnabled("Text");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("_Unlit");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled("_TimeX");
				this.foamSolver = (int)((ulong)0L);
				IL_416:
				this.hasShaderParams = false;
			}
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x00143B20 File Offset: 0x00141D20
		[Token(Token = "0x60039C3")]
		[Address(RVA = "0xEC8CC0", Offset = "0xEC80C0", VA = "0x10EC8CC0")]
		public void HHCMJHICBJJ()
		{
			this.reflectionTextureSize = (int)((ulong)4294967233L);
			this.reflectionTextureSize = (int)((ulong)125L);
			this.reflectionTextureSize = (int)((ulong)4294967247L);
			if (!this.GDJNFIIOFIC || this.DCFCFAFONMG != this.reflectionTextureSize)
			{
				int num = this.reflectionTextureSize;
				RenderTexture renderTexture = new RenderTexture(num, num, -127);
				renderTexture.name = "Player";
				renderTexture.isPowerOfTwo = false;
				renderTexture.hideFlags = (HideFlags)((ulong)0L);
				int dcfcfafonmg = this.reflectionTextureSize;
				this.GDJNFIIOFIC = renderTexture;
				this.DCFCFAFONMG = dcfcfafonmg;
			}
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039C4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void MAEOILDMIPO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x00143BBC File Offset: 0x00141DBC
		[Token(Token = "0x60039C5")]
		[Address(RVA = "0xECEE70", Offset = "0xECE270", VA = "0x10ECEE70")]
		private void MALFJIHOIGA()
		{
			if (this.material)
			{
				if (this.shadermap)
				{
					Material material = this.material;
				}
				Material material2;
				if (this.normals)
				{
					material2 = this.material;
				}
				if (material2 != 0)
				{
					if (material2 != 0)
					{
						if (material2 != 0)
						{
							goto IL_9B;
						}
						this.material.EnableKeyword("SAFETY HELMET");
						Material material3 = this.material;
					}
					this.material.DisableKeyword("HideSpeechBubbles");
					Material material4 = this.material;
				}
				this.material.DisableKeyword("BEAUTIFY_DIRT");
				this.material.SetFloat("_Vignetting", 0f);
				IL_9B:
				Material material5 = this.material;
				Color color = this.waterColor;
				Material material6 = this.material;
				Color color2 = this.waterShallowColor;
				Material material7 = this.material;
				float num = this.depth;
				Material material8 = this.material;
				Color color3 = this.rimColor;
				Material material9 = this.material;
				float num2 = this.waveTint;
				Material material10 = this.material;
				float num3 = this.transparency;
				Material material11 = this.material;
				float num4 = this.glossiness;
				Material material12 = this.material;
				float num5 = this.worldSpaceTiling;
				Material material13 = this.material;
				float num6 = this.edgeFade;
				Material material14 = this.material;
				float num7 = this.normalStrength;
				Material material15 = this.material;
				float num8 = this.normalTiling;
				Material material16 = this.material;
				Material material17 = this.material;
				float num9 = this.rimSize;
				Material material18 = this.material;
				float num10 = this.rimFalloff;
				Material material19 = this.material;
				float num11 = this.rimTiling;
				Material material20 = this.material;
				Material material21 = this.material;
				float num12 = this.foamOpacity;
				Material material22 = this.material;
				float num13 = this.foamSize;
				Material material23 = this.material;
				float num14 = this.foamTiling;
				Material material24 = this.material;
				float num15 = this.foamSpeed;
				Material material25 = this.material;
				float num16 = this.waveFoam;
				Material material26 = this.material;
				float num17 = this.waveSpeed;
				Material material27 = this.material;
				Vector4 vector = this.waveDirectionXZ;
				Material material28 = this.material;
				float num18 = this.waveStrength;
				Material material29 = this.material;
				float num19 = this.waveSize;
				Material material30 = this.material;
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3AD;
					}
					Material material31 = this.material;
					Material material32 = this.material;
					bool flag = this.enableGradient;
					Material material33 = this.material;
					Material material34 = this.material;
					Color color4 = this.fresnelColor;
					Material material35 = this.material;
					float num20 = this.fresnel;
					this.useRefractionCam = true;
					Material material36 = this.material;
					Material material37 = this.material;
					float num21 = this.refractionAmount;
					Material material38 = this.material;
					float num22 = this.rimDistortion;
					Material material39 = this.material;
					if (!this.usingSinglePassRendering)
					{
						float num23 = this.reflectionStrength;
						Material material40 = this.material;
						float num24 = this.reflectionFresnel;
						Material material41 = this.material;
						float num25 = this.reflectionRefraction;
					}
					this.useReflection = false;
					if (this.ABCPFEBAOHK)
					{
						StylizedWaterBlur abcpfebaohk = this.ABCPFEBAOHK;
						float length = this.reflectionBlurLength;
						abcpfebaohk.length = length;
						StylizedWaterBlur abcpfebaohk2 = this.ABCPFEBAOHK;
						int passes = this.reflectionBlurPasses;
						abcpfebaohk2.passes = passes;
					}
					Material material42 = this.material;
					Material material43 = this.material;
					float num26 = this.foamDistortion;
					Material material44 = this.material;
					if (!this.enableMacroNormals)
					{
						material44.DisableKeyword("Starting client");
					}
					material44.EnableKeyword("FurColorB");
					Material material45 = this.material;
					float num27 = this.macroNormalsDistance;
					Material material46 = this.material;
					if (!this.enableSecondaryWaves)
					{
						material46.DisableKeyword("Prefab Name: ");
					}
					material46.EnableKeyword("Pause");
				}
				if (!this.isMobileAdvanced)
				{
					return;
				}
				IL_3AD:
				Material material47 = this.material;
				if (!this.enableNormalMap)
				{
					material47.DisableKeyword("_ScreenResolution");
				}
				material47.EnableKeyword("No camera target transform has been assigned.");
				Material material48 = this.material;
				if (this.foamSolver == 1)
				{
					return;
				}
				material48.DisableKeyword("No camera input script has been attached to this gameobject");
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x00143FC4 File Offset: 0x001421C4
		[Token(Token = "0x60039C6")]
		[Address(RVA = "0xEC8DD0", Offset = "0xEC81D0", VA = "0x10EC8DD0")]
		public void HJIBBHGABKJ()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)83L);
				}
				this.refractTextureSize = (int)((ulong)97L);
			}
			this.refractTextureSize = (int)((ulong)70L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -42);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "IsModerator";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-69L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039C7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void GPAHEMIPGCA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x00144098 File Offset: 0x00142298
		[Token(Token = "0x60039C8")]
		[Address(RVA = "0xED4E70", Offset = "0xED4270", VA = "0x10ED4E70")]
		private void OnDestroy()
		{
			this.CFAEEDGJCCC();
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x001440AC File Offset: 0x001422AC
		[Token(Token = "0x60039C9")]
		[Address(RVA = "0xEBED90", Offset = "0xEBE190", VA = "0x10EBED90")]
		private void AMOEKPCNFJD()
		{
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x001440F8 File Offset: 0x001422F8
		[Token(Token = "0x60039CA")]
		[Address(RVA = "0xEC7630", Offset = "0xEC6A30", VA = "0x10EC7630")]
		private void FGMPGIGNNCF()
		{
			StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
			bool flag;
			if (flag)
			{
				StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
				this.JJCKLGAPHDB = jjcklgaphdb;
			}
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039CB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void NKPJFLMCGGD()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039CC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void KGHNFBDFPBE()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x00144134 File Offset: 0x00142334
		[Token(Token = "0x60039CD")]
		[Address(RVA = "0xED0B60", Offset = "0xECFF60", VA = "0x10ED0B60")]
		private void MNHAGADAJOH()
		{
			bool flag = this.material;
			this.hasMaterial = false;
			if (flag)
			{
				int num = this.material.renderQueue;
				this.renderQueue = num;
				if (!this.material.IsKeywordEnabled("Custards"))
				{
					float @float = this.material.GetFloat("_FadeFX");
				}
				if (!this.material.IsKeywordEnabled("PlayerData"))
				{
					float float2 = this.material.GetFloat("MapNameText");
				}
				this.lightingMethod = (int)((ulong)0L);
				float float3 = this.material.GetFloat("o");
				int num2 = 0;
				this.enableVertexColors = (num2 != 0);
				Texture texture = this.material.GetTexture("Menu");
				if (texture != 0)
				{
				}
				Material material = this.material;
				this.shadermap = texture;
				Texture texture2 = material.GetTexture("System.Void Actor::RequestEquipmentID(System.Int32)");
				if (texture2 != 0)
				{
				}
				Material material2 = this.material;
				this.normals = texture2;
				Material material3 = this.material;
				float float4 = this.material.GetFloat("_FoamDistortion");
				float float5 = this.material.GetFloat("CameraFilterPack/Drawing_EnhancedComics");
				Material material4 = this.material;
				float float6 = this.material.GetFloat("Mechanics found!");
				float float7 = this.material.GetFloat("AO 3 - ApplyDebug");
				float float8 = this.material.GetFloat("_ENABLE_GRADIENT");
				float float9 = this.material.GetFloat("*");
				float float10 = this.material.GetFloat("_BloomTex");
				float float11 = this.material.GetFloat("_Red_R");
				float float12 = this.material.GetFloat("TOP HAT");
				Material material5 = this.material;
				float float13 = material5.GetFloat("_RedAmplifier");
				this.foamSolver = material5;
				float float14 = this.material.GetFloat("HAT");
				float float15 = this.material.GetFloat("Versus");
				float float16 = this.material.GetFloat("_EALumSrc");
				float float17 = this.material.GetFloat("1");
				Material material6 = this.material;
				float float18 = material6.GetFloat("_TimeX");
				this.intersectionSolver = material6;
				float float19 = this.material.GetFloat("_TimeX");
				float float20 = this.material.GetFloat("Prefab Name: ");
				float float21 = this.material.GetFloat("_Value");
				float float22 = this.material.GetFloat("BlurLength");
				Material material7 = this.material;
				float float23 = this.material.GetFloat("_Red_R");
				float float24 = this.material.GetFloat("PostFX - {0}");
				if (!this.isMobileBasic)
				{
					if (this.isMobileAdvanced)
					{
						goto IL_3C2;
					}
					float float25 = this.material.GetFloat("_TimeX");
					this.enableShadows = false;
					Material material8 = this.material;
					this.enableNormalMap = true;
					float float26 = material8.GetFloat(" : Size = ");
					this.enableGradient = true;
					Material material9 = this.material;
					float float27 = this.material.GetFloat("XFrameCameraInstanced");
					float float28 = this.material.GetFloat("AO 2 - Blur");
					float float29 = this.material.GetFloat("Prefab Name: ");
					if (this.useReflection)
					{
						float float30 = this.material.GetFloat("Prefab Name: ");
					}
					float float31 = this.material.GetFloat("_RimSize");
					float float32 = this.material.GetFloat("MapNameText");
					float float33 = this.material.GetFloat("Mechanics");
					bool flag2 = this.material.IsKeywordEnabled("SceneLight");
					this.enableMacroNormals = flag2;
					float float34 = this.material.GetFloat("_Red_R");
					bool flag3 = this.material.IsKeywordEnabled("Action");
					this.enableSecondaryWaves = flag3;
				}
				if (!this.isMobileAdvanced)
				{
					goto IL_415;
				}
				IL_3C2:
				bool flag4 = this.material.IsKeywordEnabled("RPC SyncTeleport called on server.");
				this.enableNormalMap = flag4;
				Material material10 = this.material;
				float float35 = material10.GetFloat("All Custards Have Been Found");
				this.intersectionSolver = material10;
				bool flag5 = this.material.IsKeywordEnabled("/");
				this.foamSolver = (int)((ulong)1L);
				IL_415:
				this.hasShaderParams = false;
			}
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x00144564 File Offset: 0x00142764
		[Token(Token = "0x60039CE")]
		[Address(RVA = "0xED3090", Offset = "0xED2490", VA = "0x10ED3090")]
		public void OAGOLODJJHP()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x001445C8 File Offset: 0x001427C8
		[Token(Token = "0x60039CF")]
		[Address(RVA = "0xED0950", Offset = "0xECFD50", VA = "0x10ED0950")]
		public void MNCOBPAKOCM()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x0014462C File Offset: 0x0014282C
		[Token(Token = "0x60039D0")]
		[Address(RVA = "0xECC4B0", Offset = "0xECB8B0", VA = "0x10ECC4B0")]
		private void KCAFGDGCGLO()
		{
			this.FPIGJMCHDML();
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x00144640 File Offset: 0x00142840
		[Token(Token = "0x60039D1")]
		[Address(RVA = "0xED6370", Offset = "0xED5770", VA = "0x10ED6370")]
		public void POLKAILOOCF()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)159L);
				}
				this.refractTextureSize = (int)((ulong)145L);
			}
			this.refractTextureSize = (int)((ulong)163L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -44);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "NetworkManager";
			this.ELJBILJOGOC.isPowerOfTwo = false;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-74L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x00144720 File Offset: 0x00142920
		[Token(Token = "0x60039D2")]
		[Address(RVA = "0xED3CD0", Offset = "0xED30D0", VA = "0x10ED3CD0")]
		public void OJLJLJKDDBB()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x00144778 File Offset: 0x00142978
		[Token(Token = "0x60039D3")]
		[Address(RVA = "0xECDB60", Offset = "0xECCF60", VA = "0x10ECDB60")]
		private void KOOMBPBIIHA()
		{
			this.CKOKODHFOHN();
			this.NCENFBOLFAE();
			if (!this.enableMaskRendering)
			{
				Texture2D blackTexture = Texture2D.blackTexture;
				Shader.SetGlobalTexture("_ENABLE_GRADIENT", blackTexture);
				if (this.renderCam)
				{
					UnityEngine.Object.DestroyImmediate(this.renderCam.gameObject);
				}
			}
			if (this.JJCKLGAPHDB)
			{
				UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
			}
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x001447E8 File Offset: 0x001429E8
		[Token(Token = "0x60039D4")]
		[Address(RVA = "0xECC730", Offset = "0xECBB30", VA = "0x10ECC730")]
		public void KGPLAEIOABD()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = true;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 0;
					if (!this.useReflection)
					{
						this.PPJNPGAKNAG();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = true;
				}
			}
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x00144AD0 File Offset: 0x00142CD0
		[Token(Token = "0x60039D5")]
		[Address(RVA = "0xED3EC0", Offset = "0xED32C0", VA = "0x10ED3EC0")]
		private void OLKKJGOAEOP(Camera MBKMNABAMCP, out Camera OMILMOEEGND, out Camera KHONAODMCPA)
		{
			this.ABCPFEBAOHK = (ulong)0L;
			if (this.useReflection)
			{
				this.CreateReflectionTexture();
				Dictionary<Camera, Camera> ncifeejccmd = this.NCIFEEJCCMD;
				bool flag;
				bool flag2;
				if (!flag)
				{
					Type[] array = new Type[0];
					Type typeFromHandle = typeof(Camera);
					Type[] array2 = array;
					if (typeFromHandle != 0 && typeFromHandle == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					array2[1] = typeFromHandle;
					GameObject gameObject = new GameObject("[WEBGL-OPTIMIZATION]", array2);
					object[] array3 = new object[8];
					if ("Prefab Name: " != 0 && "Prefab Name: " == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = "Prefab Name: ";
					int instanceID = gameObject.GetInstanceID();
					int num;
					if (instanceID != 0)
					{
						if (instanceID == 0)
						{
							throw new ArrayTypeMismatchException();
						}
						num = instanceID;
					}
					if (array3.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array3[0] = num;
					if ("_RimDistortion" != 0)
					{
					}
					if (array3.Length > 5)
					{
						array3[5] = "_RimDistortion";
						string name = KHONAODMCPA.name;
						string text;
						if (name != 0)
						{
							if (name == 0)
							{
								throw new ArrayTypeMismatchException();
							}
							text = name;
						}
						array3[3] = text;
						string name2 = string.Concat(array3);
						GameObject gameObject2 = gameObject;
						gameObject2.name = name2;
						gameObject2.hideFlags = (HideFlags)((ulong)-15L);
						gameObject2.GetComponent<Camera>().enabled = false;
						Vector3 position = base.transform.position;
						Quaternion rotation = base.transform.rotation;
						GameObject gameObject3;
						FlareLayer flareLayer = gameObject3.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> ncifeejccmd2 = this.NCIFEEJCCMD;
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				else if (flag2 && this.enableReflectionBlur)
				{
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm = this.MGLAAFDOBFM;
					if (!this.ABCPFEBAOHK)
					{
						GameObject gameObject4;
						StylizedWaterBlur abcpfebaohk = gameObject4.AddComponent<StylizedWaterBlur>();
						this.ABCPFEBAOHK = abcpfebaohk;
					}
					Dictionary<Camera, StylizedWaterBlur> mglaafdobfm2 = this.MGLAAFDOBFM;
					throw new NullReferenceException();
				}
			}
			if (this.useRefractionCam)
			{
				this.CreateRefractionTexture();
				Dictionary<Camera, Camera> gkedjmjedbp = this.GKEDJMJEDBP;
				bool flag3;
				if (!flag3)
				{
					Type[] array4 = new Type[1];
					Type typeFromHandle2 = typeof(Camera);
					if (typeFromHandle2 != 0 && typeFromHandle2 == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array4[0] = typeFromHandle2;
					GameObject gameObject5 = new GameObject("Quality level changed to ", array4);
					object[] array5 = new object[4];
					if ("[ACTOR]" != 0 && "[ACTOR]" == 0)
					{
						throw new ArrayTypeMismatchException();
					}
					if (array5.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					array5[0] = "[ACTOR]";
					GameObject gameObject6;
					int instanceID2 = gameObject6.GetInstanceID();
					if (array5.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					if ("Password" != 0)
					{
					}
					if (array5.Length <= 7)
					{
						throw new IndexOutOfRangeException();
					}
					array5[7] = "Password";
					string name3 = KHONAODMCPA.name;
					if (name3 == 0 || name3 != 0)
					{
						array5[8] = name3;
						string name4 = string.Concat(array5);
						GameObject gameObject7;
						gameObject7.name = name4;
						gameObject7.hideFlags = (HideFlags)((ulong)73L);
						gameObject7.GetComponent<Camera>().enabled = false;
						Vector3 position2 = base.transform.position;
						Quaternion rotation2 = base.transform.rotation;
						GameObject gameObject8;
						FlareLayer flareLayer2 = gameObject8.AddComponent<FlareLayer>();
						Dictionary<Camera, Camera> gkedjmjedbp2 = this.GKEDJMJEDBP;
						throw new NullReferenceException();
					}
					throw new ArrayTypeMismatchException();
				}
			}
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x00144E68 File Offset: 0x00143068
		[Token(Token = "0x60039D6")]
		[Address(RVA = "0xEC0DE0", Offset = "0xEC01E0", VA = "0x10EC0DE0")]
		public void BOGIFANAJGG()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)159L);
				}
				this.refractTextureSize = (int)((ulong)77L);
			}
			this.refractTextureSize = (int)((ulong)119L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -95);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "ALERT";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)-11L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x00144F40 File Offset: 0x00143140
		[Token(Token = "0x60039D7")]
		[Address(RVA = "0xEC3060", Offset = "0xEC2460", VA = "0x10EC3060")]
		private void DBLMOCNCIOA()
		{
			StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
			bool flag;
			if (flag)
			{
				StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
				this.JJCKLGAPHDB = jjcklgaphdb;
			}
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x00144F7C File Offset: 0x0014317C
		[Token(Token = "0x60039D8")]
		[Address(RVA = "0xEC3240", Offset = "0xEC2640", VA = "0x10EC3240")]
		private void DCGALEPIPLC()
		{
			this.MHIKODKDCKM();
			this.LFGOODOILFP();
			this.JNBHJGLIDMG();
			if (this.JJCKLGAPHDB)
			{
				UnityEngine.Object.DestroyImmediate(this.JJCKLGAPHDB);
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x00144FB4 File Offset: 0x001431B4
		[Token(Token = "0x60039D9")]
		[Address(RVA = "0xECEAD0", Offset = "0xECDED0", VA = "0x10ECEAD0")]
		public void LFGOODOILFP()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			if (this.GKEDJMJEDBP.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x0014500C File Offset: 0x0014320C
		[Token(Token = "0x60039DA")]
		[Address(RVA = "0xEC0AA0", Offset = "0xEBFEA0", VA = "0x10EC0AA0")]
		public void BFDJFFAGKFK()
		{
			if (this.GDJNFIIOFIC)
			{
				UnityEngine.Object.DestroyImmediate(this.GDJNFIIOFIC);
				this.GDJNFIIOFIC = (ulong)0L;
			}
			if (this.NCIFEEJCCMD.GetEnumerator().MoveNext())
			{
				GameObject obj;
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x00145070 File Offset: 0x00143270
		[Token(Token = "0x60039DB")]
		[Address(RVA = "0xEC2C00", Offset = "0xEC2000", VA = "0x10EC2C00")]
		public void CMBHLAHGIIN()
		{
			if (this.ELJBILJOGOC)
			{
				UnityEngine.Object.DestroyImmediate(this.ELJBILJOGOC);
				this.ELJBILJOGOC = (ulong)0L;
			}
			int fjapibnfenb;
			if (this.ELJBILJOGOC)
			{
				fjapibnfenb = this.FJAPIBNFENB;
				if (fjapibnfenb == this.refractTextureSize)
				{
					return;
				}
			}
			if (fjapibnfenb != this.refractTextureSize)
			{
				if (fjapibnfenb != this.refractTextureSize)
				{
					if (fjapibnfenb != this.refractTextureSize)
					{
					}
					this.refractTextureSize = (int)((ulong)45L);
				}
				this.refractTextureSize = (int)((ulong)4294967185L);
			}
			this.refractTextureSize = (int)((ulong)4294967251L);
			uint num;
			RenderTexture renderTexture = new RenderTexture((int)num, (int)num, -65);
			this.ELJBILJOGOC = renderTexture;
			renderTexture.name = "Hidden/Post FX/Eye Adaptation";
			this.ELJBILJOGOC.isPowerOfTwo = true;
			this.ELJBILJOGOC.hideFlags = (HideFlags)((ulong)65L);
			int fjapibnfenb2 = this.refractTextureSize;
			this.FJAPIBNFENB = fjapibnfenb2;
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60039DC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void BELFAPEHNPB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x00145150 File Offset: 0x00143350
		[Token(Token = "0x60039DD")]
		[Address(RVA = "0xECDE60", Offset = "0xECD260", VA = "0x10ECDE60")]
		public void LBOBIKFFEEP()
		{
			int num = 0;
			if (base.enabled && this.material)
			{
				Camera current = Camera.current;
				if (current && !this.LNKNCCHLODH)
				{
					this.LNKNCCHLODH = false;
					float z = base.transform.position.z;
					float z2 = base.transform.up.z;
					int pixelLightCount = QualitySettings.pixelLightCount;
					QualitySettings.pixelLightCount = 1;
					if (!this.useReflection)
					{
						this.CKOKODHFOHN();
					}
					Matrix4x4 zero = Matrix4x4.zero;
					float m = zero.m01;
					float m2 = zero.m02;
					float m3 = zero.m03;
					int num2 = num;
					zero.m00 = (float)num2;
					Vector3 position = current.transform.position;
					float z3 = position.z;
					float z4 = position.z;
					Vector3 vector;
					float z5 = vector.z;
					z3.m_value = (float)num2;
					Matrix4x4 matrix4x;
					float m4 = matrix4x.m01;
					matrix4x.m01 = m4;
					float m5 = matrix4x.m02;
					matrix4x.m02 = m5;
					float m6 = matrix4x.m03;
					matrix4x.m03 = m6;
					Matrix4x4 matrix4x2;
					float m7 = matrix4x2.m01;
					float m8 = matrix4x2.m02;
					float m9 = matrix4x2.m03;
					float num3 = this.clipPlaneOffset;
					float m10 = z2;
					matrix4x2.m20 = m10;
					float m11 = z;
					matrix4x2.m20 = m11;
					Matrix4x4 matrix4x3;
					float m12 = matrix4x3.m01;
					float m13 = matrix4x3.m02;
					float m14 = matrix4x3.m03;
					bool invertCulling = GL.invertCulling;
					GL.invertCulling = invertCulling;
					Transform transform;
					Vector3 position2;
					transform.position = position2;
					float z6 = current.transform.eulerAngles.z;
					if (this.enableReflectionBlur && this.ABCPFEBAOHK)
					{
						this.ABCPFEBAOHK.Render();
					}
					Transform transform2;
					Vector3 vector2;
					transform2.position = vector2;
					GL.invertCulling = invertCulling;
					if (!this.enableReflectionBlur)
					{
					}
					float pixelLightCount2;
					if (this.useRefractionCam)
					{
						Vector3 vector3 = vector2;
						Matrix4x4 matrix4x4;
						float m15 = matrix4x4.m01;
						float m16 = matrix4x4.m02;
						float m17 = matrix4x4.m03;
						pixelLightCount2 = this.clipPlaneOffset;
						float z7 = z2;
						vector3.z = z7;
						float z8 = z;
						vector3.z = z8;
						Matrix4x4 matrix4x5;
						float m18 = matrix4x5.m01;
						float m19 = matrix4x5.m02;
						float m20 = matrix4x5.m03;
						Matrix4x4 matrix4x6 = matrix4x5;
						Vector3 position3 = current.transform.position;
						float z9 = position3.z;
						matrix4x6.m20 = z9;
						Quaternion rotation = current.transform.rotation;
						Material material = this.material;
					}
					QualitySettings.pixelLightCount = (int)pixelLightCount2;
					this.LNKNCCHLODH = false;
				}
			}
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x00145438 File Offset: 0x00143638
		[Token(Token = "0x60039DE")]
		[Address(RVA = "0xEBEB50", Offset = "0xEBDF50", VA = "0x10EBEB50")]
		private void AJODOKIFJOO()
		{
			StylizedWaterShadowCaster component = this.shadowCaster.GetComponent<StylizedWaterShadowCaster>();
			bool flag;
			if (flag)
			{
				StylizedWaterShadowCaster jjcklgaphdb = this.shadowCaster.gameObject.AddComponent<StylizedWaterShadowCaster>();
				this.JJCKLGAPHDB = jjcklgaphdb;
			}
		}

		// Token: 0x0400098C RID: 2444
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400098C")]
		public string[] shaderNames;

		// Token: 0x0400098D RID: 2445
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400098D")]
		public int shaderIndex;

		// Token: 0x0400098E RID: 2446
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400098E")]
		public Shader shader;

		// Token: 0x0400098F RID: 2447
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400098F")]
		private Shader NKAGJLCHJHF;

		// Token: 0x04000990 RID: 2448
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000990")]
		private Shader ACPLJGINLAE;

		// Token: 0x04000991 RID: 2449
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000991")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4C7E0", Offset = "0x4BBE0")]
		public int renderQueue;

		// Token: 0x04000992 RID: 2450
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000992")]
		public bool enableVertexColors;

		// Token: 0x04000993 RID: 2451
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000993")]
		public bool isUnlit;

		// Token: 0x04000994 RID: 2452
		[FieldOffset(Offset = "0x26")]
		[Token(Token = "0x4000994")]
		public bool enableGradient;

		// Token: 0x04000995 RID: 2453
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000995")]
		public Gradient colorGradient;

		// Token: 0x04000996 RID: 2454
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000996")]
		public Color waterShallowColor;

		// Token: 0x04000997 RID: 2455
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000997")]
		[Attribute(Name = "RangeAttribute", RVA = "0x288C0", Offset = "0x27CC0")]
		public float depth;

		// Token: 0x04000998 RID: 2456
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000998")]
		public Color waterColor;

		// Token: 0x04000999 RID: 2457
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000999")]
		public Color fresnelColor;

		// Token: 0x0400099A RID: 2458
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400099A")]
		public float fresnel;

		// Token: 0x0400099B RID: 2459
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400099B")]
		public Color rimColor;

		// Token: 0x0400099C RID: 2460
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400099C")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4C880", Offset = "0x4BC80")]
		public float waveTint;

		// Token: 0x0400099D RID: 2461
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400099D")]
		public bool pixelate;

		// Token: 0x0400099E RID: 2462
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400099E")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float transparency;

		// Token: 0x0400099F RID: 2463
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400099F")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4C9A0", Offset = "0x4BDA0")]
		public float glossiness;

		// Token: 0x040009A0 RID: 2464
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40009A0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x28EB0", Offset = "0x282B0")]
		public float edgeFade;

		// Token: 0x040009A1 RID: 2465
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40009A1")]
		public string[] tilingMethodNames;

		// Token: 0x040009A2 RID: 2466
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40009A2")]
		public float worldSpaceTiling;

		// Token: 0x040009A3 RID: 2467
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40009A3")]
		[Attribute(Name = "RangeAttribute", RVA = "0x42210", Offset = "0x41610")]
		public float refractionAmount;

		// Token: 0x040009A4 RID: 2468
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40009A4")]
		public bool enableNormalMap = true;

		// Token: 0x040009A5 RID: 2469
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40009A5")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float normalStrength;

		// Token: 0x040009A6 RID: 2470
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40009A6")]
		public bool enableMacroNormals;

		// Token: 0x040009A7 RID: 2471
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40009A7")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4CC80", Offset = "0x4C080")]
		public float macroNormalsDistance = 1000f;

		// Token: 0x040009A8 RID: 2472
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40009A8")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float normalTiling;

		// Token: 0x040009A9 RID: 2473
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40009A9")]
		public int intersectionSolver;

		// Token: 0x040009AA RID: 2474
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40009AA")]
		public string[] intersectionSolverNames;

		// Token: 0x040009AB RID: 2475
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40009AB")]
		[Attribute(Name = "RangeAttribute", RVA = "0x26DB0", Offset = "0x261B0")]
		public float rimSize;

		// Token: 0x040009AC RID: 2476
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40009AC")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4CD70", Offset = "0x4C170")]
		public float rimFalloff;

		// Token: 0x040009AD RID: 2477
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40009AD")]
		public float rimTiling;

		// Token: 0x040009AE RID: 2478
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x40009AE")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float rimDistortion;

		// Token: 0x040009AF RID: 2479
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40009AF")]
		public bool enableVCIntersection;

		// Token: 0x040009B0 RID: 2480
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40009B0")]
		public int foamSolver;

		// Token: 0x040009B1 RID: 2481
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40009B1")]
		public string[] foamSolverNames;

		// Token: 0x040009B2 RID: 2482
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x40009B2")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
		public float foamOpacity;

		// Token: 0x040009B3 RID: 2483
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x40009B3")]
		public float foamTiling;

		// Token: 0x040009B4 RID: 2484
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x40009B4")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float foamSize;

		// Token: 0x040009B5 RID: 2485
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x40009B5")]
		[Attribute(Name = "RangeAttribute", RVA = "0x28EB0", Offset = "0x282B0")]
		public float foamDistortion;

		// Token: 0x040009B6 RID: 2486
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x40009B6")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float foamSpeed;

		// Token: 0x040009B7 RID: 2487
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x40009B7")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float waveFoam;

		// Token: 0x040009B8 RID: 2488
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x40009B8")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float reflectionStrength = 1f;

		// Token: 0x040009B9 RID: 2489
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40009B9")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4D240", Offset = "0x4C640")]
		public float reflectionFresnel = 10f;

		// Token: 0x040009BA RID: 2490
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40009BA")]
		public bool showReflection;

		// Token: 0x040009BB RID: 2491
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40009BB")]
		[Attribute(Name = "RangeAttribute", RVA = "0x42210", Offset = "0x41610")]
		public float reflectionRefraction;

		// Token: 0x040009BC RID: 2492
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40009BC")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4D360", Offset = "0x4C760")]
		public float waveSpeed;

		// Token: 0x040009BD RID: 2493
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40009BD")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float waveStrength;

		// Token: 0x040009BE RID: 2494
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x40009BE")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
		public Vector4 waveDirectionXZ;

		// Token: 0x040009BF RID: 2495
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x40009BF")]
		public bool enableSecondaryWaves;

		// Token: 0x040009C0 RID: 2496
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x40009C0")]
		public Texture2D customIntersection;

		// Token: 0x040009C1 RID: 2497
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x40009C1")]
		public Texture2D customNormal;

		// Token: 0x040009C2 RID: 2498
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x40009C2")]
		public Texture2D customHeightmap;

		// Token: 0x040009C3 RID: 2499
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x40009C3")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4D530", Offset = "0x4C930")]
		public float tessellation;

		// Token: 0x040009C4 RID: 2500
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40009C4")]
		public string[] intersectionStyleNames;

		// Token: 0x040009C5 RID: 2501
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x40009C5")]
		public int intersectionStyle = (int)((ulong)1L);

		// Token: 0x040009C6 RID: 2502
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x40009C6")]
		public string[] waveStyleNames;

		// Token: 0x040009C7 RID: 2503
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x40009C7")]
		public int waveStyle;

		// Token: 0x040009C8 RID: 2504
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x40009C8")]
		public string[] waveHeightmapNames;

		// Token: 0x040009C9 RID: 2505
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x40009C9")]
		public int waveHeightmapStyle;

		// Token: 0x040009CA RID: 2506
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x40009CA")]
		public float waveSize;

		// Token: 0x040009CB RID: 2507
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x40009CB")]
		public bool useCustomIntersection;

		// Token: 0x040009CC RID: 2508
		[FieldOffset(Offset = "0x13D")]
		[Token(Token = "0x40009CC")]
		public bool useCustomNormals;

		// Token: 0x040009CD RID: 2509
		[FieldOffset(Offset = "0x13E")]
		[Token(Token = "0x40009CD")]
		public bool useCustomHeightmap;

		// Token: 0x040009CE RID: 2510
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x40009CE")]
		public Texture2D normals;

		// Token: 0x040009CF RID: 2511
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x40009CF")]
		public Texture2D shadermap;

		// Token: 0x040009D0 RID: 2512
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x40009D0")]
		public Texture2D colorGradientTex;

		// Token: 0x040009D1 RID: 2513
		[FieldOffset(Offset = "0x14C")]
		[Token(Token = "0x40009D1")]
		public bool useCompression;

		// Token: 0x040009D2 RID: 2514
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x40009D2")]
		private Camera OMILMOEEGND;

		// Token: 0x040009D3 RID: 2515
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x40009D3")]
		private Camera KHONAODMCPA;

		// Token: 0x040009D4 RID: 2516
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x40009D4")]
		public bool useReflection;

		// Token: 0x040009D5 RID: 2517
		[FieldOffset(Offset = "0x159")]
		[Token(Token = "0x40009D5")]
		public bool useRefractionCam;

		// Token: 0x040009D6 RID: 2518
		[FieldOffset(Offset = "0x15A")]
		[Token(Token = "0x40009D6")]
		public bool enableReflectionBlur;

		// Token: 0x040009D7 RID: 2519
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x40009D7")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4D590", Offset = "0x4C990")]
		public float reflectionBlurLength = 4f;

		// Token: 0x040009D8 RID: 2520
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x40009D8")]
		[Attribute(Name = "RangeAttribute", RVA = "0x42E60", Offset = "0x42260")]
		public int reflectionBlurPasses = (int)((ulong)4L);

		// Token: 0x040009D9 RID: 2521
		[FieldOffset(Offset = "0x164")]
		[Token(Token = "0x40009D9")]
		private StylizedWaterBlur ABCPFEBAOHK;

		// Token: 0x040009DA RID: 2522
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x40009DA")]
		public string[] refractionSolverNames;

		// Token: 0x040009DB RID: 2523
		[FieldOffset(Offset = "0x16C")]
		[Token(Token = "0x40009DB")]
		public int refractionSolver;

		// Token: 0x040009DC RID: 2524
		[FieldOffset(Offset = "0x170")]
		[Token(Token = "0x40009DC")]
		public string[] resolutionNames;

		// Token: 0x040009DD RID: 2525
		[FieldOffset(Offset = "0x174")]
		[Token(Token = "0x40009DD")]
		public int reflectionRes = (int)((ulong)1L);

		// Token: 0x040009DE RID: 2526
		[FieldOffset(Offset = "0x178")]
		[Token(Token = "0x40009DE")]
		public int refractRes = (int)((ulong)2L);

		// Token: 0x040009DF RID: 2527
		[FieldOffset(Offset = "0x17C")]
		[Token(Token = "0x40009DF")]
		public int reflectionTextureSize = (int)((ulong)512L);

		// Token: 0x040009E0 RID: 2528
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x40009E0")]
		public int refractTextureSize = (int)((ulong)1024L);

		// Token: 0x040009E1 RID: 2529
		[FieldOffset(Offset = "0x184")]
		[Token(Token = "0x40009E1")]
		[Attribute(Name = "RangeAttribute", RVA = "0x26D00", Offset = "0x26100")]
		public float clipPlaneOffset = 1f;

		// Token: 0x040009E2 RID: 2530
		[FieldOffset(Offset = "0x188")]
		[Token(Token = "0x40009E2")]
		public LayerMask reflectLayers;

		// Token: 0x040009E3 RID: 2531
		[FieldOffset(Offset = "0x18C")]
		[Token(Token = "0x40009E3")]
		public LayerMask refractLayers;

		// Token: 0x040009E4 RID: 2532
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x40009E4")]
		private Dictionary<Camera, Camera> NCIFEEJCCMD;

		// Token: 0x040009E5 RID: 2533
		[FieldOffset(Offset = "0x194")]
		[Token(Token = "0x40009E5")]
		private Dictionary<Camera, StylizedWaterBlur> MGLAAFDOBFM;

		// Token: 0x040009E6 RID: 2534
		[FieldOffset(Offset = "0x198")]
		[Token(Token = "0x40009E6")]
		private Dictionary<Camera, Camera> GKEDJMJEDBP;

		// Token: 0x040009E7 RID: 2535
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x40009E7")]
		private RenderTexture GDJNFIIOFIC;

		// Token: 0x040009E8 RID: 2536
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x40009E8")]
		private RenderTexture ELJBILJOGOC;

		// Token: 0x040009E9 RID: 2537
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x40009E9")]
		private int DCFCFAFONMG;

		// Token: 0x040009EA RID: 2538
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x40009EA")]
		private int FJAPIBNFENB;

		// Token: 0x040009EB RID: 2539
		[FieldOffset(Offset = "0x1AC")]
		[Token(Token = "0x40009EB")]
		private bool LNKNCCHLODH;

		// Token: 0x040009EC RID: 2540
		[FieldOffset(Offset = "0x1AD")]
		[Token(Token = "0x40009EC")]
		public bool enableMaskRendering;

		// Token: 0x040009ED RID: 2541
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x40009ED")]
		private LFMONJKMNIF LKKFFFEPGMB;

		// Token: 0x040009EE RID: 2542
		[FieldOffset(Offset = "0x1B4")]
		[Token(Token = "0x40009EE")]
		private LFMONJKMNIF.HEHDCFMINEI DLFMFDAPCAB;

		// Token: 0x040009EF RID: 2543
		[FieldOffset(Offset = "0x1B8")]
		[Token(Token = "0x40009EF")]
		public int swsRendererTextureSize;

		// Token: 0x040009F0 RID: 2544
		[FieldOffset(Offset = "0x1BC")]
		[Token(Token = "0x40009F0")]
		public LayerMask swsMaskRenderLayers;

		// Token: 0x040009F1 RID: 2545
		[Token(Token = "0x40009F1")]
		public static LayerMask s_swsMaskRenderLayers;

		// Token: 0x040009F2 RID: 2546
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x40009F2")]
		public Camera renderCam;

		// Token: 0x040009F3 RID: 2547
		[FieldOffset(Offset = "0x1C4")]
		[Token(Token = "0x40009F3")]
		public Vector4 targetMeshInfo;

		// Token: 0x040009F4 RID: 2548
		[FieldOffset(Offset = "0x1D4")]
		[Token(Token = "0x40009F4")]
		public int lightingMethod;

		// Token: 0x040009F5 RID: 2549
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x40009F5")]
		public string[] lightingMethodNames;

		// Token: 0x040009F6 RID: 2550
		[FieldOffset(Offset = "0x1DC")]
		[Token(Token = "0x40009F6")]
		public bool enableShadows;

		// Token: 0x040009F7 RID: 2551
		[FieldOffset(Offset = "0x1E0")]
		[Token(Token = "0x40009F7")]
		private StylizedWaterShadowCaster JJCKLGAPHDB;

		// Token: 0x040009F8 RID: 2552
		[FieldOffset(Offset = "0x1E4")]
		[Token(Token = "0x40009F8")]
		public Light shadowCaster;

		// Token: 0x040009F9 RID: 2553
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x40009F9")]
		[NonSerialized]
		private MeshRenderer AAMOJBHJDOG;

		// Token: 0x040009FA RID: 2554
		[FieldOffset(Offset = "0x1EC")]
		[Token(Token = "0x40009FA")]
		public Material material;

		// Token: 0x040009FB RID: 2555
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x40009FB")]
		public bool isMobileAdvanced;

		// Token: 0x040009FC RID: 2556
		[FieldOffset(Offset = "0x1F1")]
		[Token(Token = "0x40009FC")]
		public bool isMobilePlatform;

		// Token: 0x040009FD RID: 2557
		[FieldOffset(Offset = "0x1F2")]
		[Token(Token = "0x40009FD")]
		public bool isMobileBasic;

		// Token: 0x040009FE RID: 2558
		[FieldOffset(Offset = "0x1F4")]
		[Token(Token = "0x40009FE")]
		public string shaderName;

		// Token: 0x040009FF RID: 2559
		[FieldOffset(Offset = "0x1F8")]
		[Token(Token = "0x40009FF")]
		public bool isWaterLayer;

		// Token: 0x04000A00 RID: 2560
		[FieldOffset(Offset = "0x1F9")]
		[Token(Token = "0x4000A00")]
		public bool hasShaderParams;

		// Token: 0x04000A01 RID: 2561
		[FieldOffset(Offset = "0x1FA")]
		[Token(Token = "0x4000A01")]
		public bool hasMaterial;

		// Token: 0x04000A02 RID: 2562
		[FieldOffset(Offset = "0x1FB")]
		[Token(Token = "0x4000A02")]
		public bool usingSinglePassRendering;

		// Token: 0x04000A03 RID: 2563
		[FieldOffset(Offset = "0x1FC")]
		[Token(Token = "0x4000A03")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4D950", Offset = "0x4CD50")]
		public bool showLighting;

		// Token: 0x04000A04 RID: 2564
		[FieldOffset(Offset = "0x1FD")]
		[Token(Token = "0x4000A04")]
		public bool showColors;

		// Token: 0x04000A05 RID: 2565
		[FieldOffset(Offset = "0x1FE")]
		[Token(Token = "0x4000A05")]
		public bool showSurface;

		// Token: 0x04000A06 RID: 2566
		[FieldOffset(Offset = "0x1FF")]
		[Token(Token = "0x4000A06")]
		public bool showNormals;

		// Token: 0x04000A07 RID: 2567
		[FieldOffset(Offset = "0x200")]
		[Token(Token = "0x4000A07")]
		public bool showIntersection;

		// Token: 0x04000A08 RID: 2568
		[FieldOffset(Offset = "0x201")]
		[Token(Token = "0x4000A08")]
		public bool showHighlights;

		// Token: 0x04000A09 RID: 2569
		[FieldOffset(Offset = "0x202")]
		[Token(Token = "0x4000A09")]
		public bool showDepth;

		// Token: 0x04000A0A RID: 2570
		[FieldOffset(Offset = "0x203")]
		[Token(Token = "0x4000A0A")]
		public bool showWaves;

		// Token: 0x04000A0B RID: 2571
		[FieldOffset(Offset = "0x204")]
		[Token(Token = "0x4000A0B")]
		public bool showAdvanced;

		// Token: 0x04000A0C RID: 2572
		[FieldOffset(Offset = "0x205")]
		[Token(Token = "0x4000A0C")]
		public bool hideMaterialInspector;

		// Token: 0x04000A0D RID: 2573
		[FieldOffset(Offset = "0x206")]
		[Token(Token = "0x4000A0D")]
		public bool hideMeshRenderer;

		// Token: 0x04000A0E RID: 2574
		[FieldOffset(Offset = "0x207")]
		[Token(Token = "0x4000A0E")]
		public bool realtimeEditing;
	}
}
