using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Sfm.Editor
{
    public static class SfmModAssetBundles
    {
        private const string LogPrefix = "[SfmModBundles]";
        private const string RootAssetDir = "Assets/Mods/ChefsWardrobe";
        private const string MeshesDir = RootAssetDir + "/Meshes";
        private const string TexturesDir = RootAssetDir + "/Textures";
        private const string MaterialsDir = RootAssetDir + "/Materials";
        private const string AudioDir = RootAssetDir + "/Audio";
        private const string PrefabsDir = RootAssetDir + "/Prefabs";
        private const string IconsDir = RootAssetDir + "/Icons";
        private const string DefaultBundleOut = "Builds/ModBundles/chefs_wardrobe.bundle";
        private const string BundleName = "chefs_wardrobe.bundle";
        private const string PigChefPrefabPath = "Assets/Prefabs/Characters/PigChef.prefab";
        private const int CharactersLayer = 9;

        private struct PigChefCalibration
        {
            public Quaternion HatLocalRotation;
            public Vector3 HatLocalPosition;
            public Quaternion WeaponLocalRotation;
            public Vector3 WeaponLocalPosition;
            public Vector3 CaneBoundsCenter;
            public Vector3 CaneBoundsSize;
            public Vector3 HeadTopEndInPigChef;
            public Vector3 RightHandInCane;
        }

        [MenuItem("SFM/Build Mod AssetBundles/Chef's Wardrobe")]
        public static void BuildChefsWardrobe()
        {
            try
            {
                string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
                string bundleOutArg = GetCommandLineArg("-sfmBundleOut");
                string bundleOutPath = string.IsNullOrWhiteSpace(bundleOutArg)
                    ? Path.Combine(projectRoot, DefaultBundleOut)
                    : (Path.IsPathRooted(bundleOutArg)
                        ? Path.GetFullPath(bundleOutArg)
                        : Path.GetFullPath(Path.Combine(projectRoot, bundleOutArg)));

                Debug.Log($"{LogPrefix} Starting Chef's Wardrobe AssetBundle build. Output: {bundleOutPath}");

                EnsureDirectories();

                // Step 1: Measure PigChef.prefab HeadTopEnd & WalkingCane transforms
                PigChefCalibration calibration = CalibrateFromPigChefPrefab();

                // Step 2: Generate procedural textures (256x256 PNGs)
                Texture2D texToque = GenerateToqueTexture();
                Texture2D texGold = GenerateGoldTexture();
                Texture2D texGoldEmission = GenerateGoldEmissionTexture();
                Texture2D texChili = GenerateChiliTexture();
                Texture2D texChiliStem = GenerateChiliStemTexture();
                Texture2D texDarkWood = GenerateDarkWoodTexture();
                Texture2D texCleaverBlade = GenerateCleaverBladeTexture();
                Texture2D texCastIron = GenerateCastIronTexture();
                Texture2D texFlameMask = GenerateFlameMaskTexture();
                Texture2D texSparkGlow = GenerateSparkGlowTexture();
                Texture2D texGoldenRing = GenerateGoldenRingTexture();

                // Step 3: Build URP 10.6.0 materials using UOP1/* & URP/Particles/Unlit shaders
                Material matToqueLinen = CreateToonMaterial("Mat_ToqueLinen", texToque, Color.white, 0.22f, new Color(1f, 0.96f, 0.85f, 0.14f), 0f, null);
                Material matGoldGlow = CreateToonGlowMaterial("Mat_GoldGlow", texGold, Color.white, 0.68f, new Color(1f, 0.92f, 0.55f, 0.48f), 0.42f, texGoldEmission, 0.80f);
                Material matVelvetLiner = CreateToonMaterial("Mat_VelvetLiner", texChili, new Color(0.45f, 0.08f, 0.10f, 1f), 0.12f, new Color(0.5f, 0.2f, 0.2f, 0.08f), 0f, null);
                Material matChiliRed = CreateToonMaterial("Mat_ChiliRed", texChili, Color.white, 0.72f, new Color(1f, 0.82f, 0.65f, 0.52f), 0.08f, texChili);
                Material matChiliStem = CreateToonMaterial("Mat_ChiliStem", texChiliStem, Color.white, 0.30f, new Color(0.7f, 0.95f, 0.55f, 0.20f), 0f, null);
                Material matDarkWood = CreateToonMaterial("Mat_DarkWood", texDarkWood, Color.white, 0.28f, new Color(0.55f, 0.40f, 0.26f, 0.20f), 0f, null);
                Material matGoldenSteel = CreateToonGlowMaterial("Mat_GoldenSteel", texCleaverBlade, Color.white, 0.78f, new Color(1f, 0.96f, 0.72f, 0.62f), 0.50f, texGoldEmission, 0.85f);
                Material matCastIron = CreateToonMaterial("Mat_CastIron", texCastIron, Color.white, 0.48f, new Color(0.72f, 0.78f, 0.90f, 0.36f), 0f, null);
                Material matToonFire = CreateUop1FireMaterial("Mat_ToonFire", texFlameMask);
                Material matSparkParticle = CreateUrpParticleMaterial("Mat_SparkParticle", texSparkGlow, Color.white, cullBack: true);
                Material matPickupRing = CreateUrpParticleMaterial("Mat_PickupRing", texGoldenRing, new Color(1f, 0.85f, 0.30f, 0.92f), cullBack: false);

                // Step 4: Procedurally generate stylized low-poly meshes (.asset)
                Mesh meshToqueBand = SaveMesh("Mesh_ToqueBand", BuildToqueBandMesh());
                Mesh meshToqueTrim = SaveMesh("Mesh_ToqueTrim", BuildToqueTrimMesh());
                Mesh meshToqueCrown = SaveMesh("Mesh_ToqueCrown", BuildToqueCrownMesh());
                Mesh meshStarEmblem = SaveMesh("Mesh_MichelinStar", BuildStarMesh(0.062f, 0.028f, 0.018f, 0.006f));

                Mesh meshCrownCirclet = SaveMesh("Mesh_PepperCrownCirclet", BuildRoyalCircletMesh());
                Mesh meshCrownLiner = SaveMesh("Mesh_PepperCrownLiner", BuildCrownLinerMesh());
                Mesh meshChiliCenter = SaveMesh("Mesh_ChiliCenter", BuildChiliHornMesh(0.27f, 0.042f, 0.11f, 0.0f));
                Mesh meshChiliLeft = SaveMesh("Mesh_ChiliLeft", BuildChiliHornMesh(0.22f, 0.036f, 0.12f, -0.06f));
                Mesh meshChiliRight = SaveMesh("Mesh_ChiliRight", BuildChiliHornMesh(0.22f, 0.036f, 0.12f, 0.06f));
                Mesh meshChiliCalyx = SaveMesh("Mesh_ChiliCalyx", BuildChiliCalyxMesh());

                Mesh meshCleaverHandle = SaveMesh("Mesh_CleaverHandle", BuildCleaverHandleMesh());
                Mesh meshCleaverFittings = SaveMesh("Mesh_CleaverFittings", BuildCleaverGoldFittingsMesh());
                Mesh meshCleaverBlade = SaveMesh("Mesh_CleaverBlade", BuildCleaverBladeMesh());

                Mesh meshPanBody = SaveMesh("Mesh_CastIronPanBody", BuildCastIronPanBodyMesh());
                Mesh meshPanHandle = SaveMesh("Mesh_CastIronPanHandle", BuildCastIronPanHandleMesh());
                Mesh meshPanBolster = SaveMesh("Mesh_CastIronPanBolster", BuildCastIronPanBolsterMesh());
                Mesh meshPanStar = SaveMesh("Mesh_PanStarEmblem", BuildStarMesh(0.095f, 0.043f, 0.016f, 0.005f));

                Mesh meshPickupRing = SaveMesh("Mesh_PickupGlowRing", BuildGroundRingMesh(0.32f, 0.62f, 40));

                // Step 5: Assemble Prefabs (ZERO custom MonoBehaviours!)
                GameObject hatGoldenToque = BuildHatGoldenToquePrefab(
                    calibration, meshToqueBand, meshToqueTrim, meshToqueCrown, meshStarEmblem, matToqueLinen, matGoldGlow);
                GameObject hatFlamingPepperCrown = BuildHatFlamingPepperCrownPrefab(
                    calibration, meshCrownCirclet, meshCrownLiner, meshChiliCenter, meshChiliLeft, meshChiliRight, meshChiliCalyx,
                    matGoldGlow, matVelvetLiner, matChiliRed, matChiliStem, matToonFire);
                GameObject weaponGoldenCleaver = BuildWeaponGoldenCleaverPrefab(
                    calibration, meshCleaverHandle, meshCleaverFittings, meshCleaverBlade, matDarkWood, matGoldGlow, matGoldenSteel);
                GameObject weaponCastIronPan = BuildWeaponCastIronPanPrefab(
                    calibration, meshPanBody, meshPanHandle, meshPanBolster, meshPanStar, matCastIron, matGoldGlow);
                GameObject vfxChefClangBurst = BuildVfxChefClangBurstPrefab(matSparkParticle);
                GameObject pickupWardrobeGlow = BuildPickupWardrobeGlowPrefab(meshPickupRing, matPickupRing, matSparkParticle);

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                // Step 6: Render 256x256 transparent RGBA32 Sprite Icons from actual 3D Prefabs
                string iconGoldenToquePath = RenderPrefabIcon(hatGoldenToque, "Icon_GoldenToque", new Vector3(15f, -22f, 0f), 0.14f, simulateParticles: false);
                string iconPepperCrownPath = RenderPrefabIcon(hatFlamingPepperCrown, "Icon_FlamingPepperCrown", new Vector3(16f, -22f, 0f), 0.16f, simulateParticles: true);
                string iconGoldenCleaverPath = RenderPrefabIcon(weaponGoldenCleaver, "Icon_GoldenCleaver", new Vector3(10f, 18f, -42f), 0.12f, simulateParticles: false, overridePrefabRot: Quaternion.identity, viewFromSideZ: true);
                string iconCastIronPanPath = RenderPrefabIcon(weaponCastIronPan, "Icon_CastIronPan", new Vector3(38f, -28f, -18f), 0.13f, simulateParticles: false, overridePrefabRot: Quaternion.Euler(0f, 0f, -90f), viewFromSideZ: false);

                // Step 7: Synthesize procedural 16-bit PCM WAV AudioClips (44100 Hz mono)
                string sfxPanClangPath = GeneratePanClangWav();
                string sfxEquipChimePath = GenerateEquipChimeWav();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                // Step 8: Pack exact 12 assets into chefs_wardrobe.bundle
                string[] assetPaths = new[]
                {
                    AssetDatabase.GetAssetPath(hatGoldenToque),
                    AssetDatabase.GetAssetPath(hatFlamingPepperCrown),
                    AssetDatabase.GetAssetPath(weaponGoldenCleaver),
                    AssetDatabase.GetAssetPath(weaponCastIronPan),
                    AssetDatabase.GetAssetPath(vfxChefClangBurst),
                    AssetDatabase.GetAssetPath(pickupWardrobeGlow),
                    iconGoldenToquePath,
                    iconPepperCrownPath,
                    iconGoldenCleaverPath,
                    iconCastIronPanPath,
                    sfxPanClangPath,
                    sfxEquipChimePath
                };

                for (int i = 0; i < assetPaths.Length; i++)
                {
                    if (string.IsNullOrEmpty(assetPaths[i]) || !File.Exists(Path.Combine(projectRoot, assetPaths[i])))
                        throw new FileNotFoundException($"Required bundle asset missing: '{assetPaths[i]}'");
                }

                string stagingDir = Path.Combine(projectRoot, "Builds/ModBundles/ChefsWardrobeStaging");
                if (Directory.Exists(stagingDir))
                    Directory.Delete(stagingDir, true);
                Directory.CreateDirectory(stagingDir);

                AssetBundleBuild[] builds = new[]
                {
                    new AssetBundleBuild
                    {
                        assetBundleName = BundleName,
                        assetNames = assetPaths
                    }
                };

                AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
                    stagingDir,
                    builds,
                    BuildAssetBundleOptions.ChunkBasedCompression,
                    BuildTarget.StandaloneWindows64);

                if (manifest == null)
                    throw new InvalidOperationException("BuildPipeline.BuildAssetBundles returned null manifest.");

                string stagedBundle = Path.Combine(stagingDir, BundleName);
                string stagedManifest = stagedBundle + ".manifest";
                if (!File.Exists(stagedBundle))
                    throw new FileNotFoundException("Built AssetBundle file not found at staging path.", stagedBundle);

                string outDir = Path.GetDirectoryName(bundleOutPath);
                if (!string.IsNullOrEmpty(outDir))
                    Directory.CreateDirectory(outDir);

                File.Copy(stagedBundle, bundleOutPath, overwrite: true);

                // Also place a copy of the .manifest in Builds/ModBundles for inspection without cluttering mod assets/
                string defaultDir = Path.Combine(projectRoot, "Builds/ModBundles");
                Directory.CreateDirectory(defaultDir);
                if (File.Exists(stagedManifest))
                {
                    File.Copy(stagedManifest, Path.Combine(defaultDir, BundleName + ".manifest"), overwrite: true);
                    Debug.Log($"{LogPrefix} Manifest ({BundleName}.manifest):\n{File.ReadAllText(stagedManifest)}");
                }

                long bundleBytes = new FileInfo(bundleOutPath).Length;
                Debug.Log($"{LogPrefix} Built bundle successfully: {bundleOutPath} ({bundleBytes} bytes)");

                // Step 9: Self-verify by loading the built bundle and checking all 12 exact asset names
                VerifyBuiltBundle(bundleOutPath);

                Debug.Log($"{LogPrefix} Chef's Wardrobe AssetBundle pipeline COMPLETE (12/12 assets verified).");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogPrefix} FAILED: {ex}");
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
                throw;
            }
        }

        private static string GetCommandLineArg(string flag)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
                    return args[i + 1];
            }
            return null;
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { RootAssetDir, MeshesDir, TexturesDir, MaterialsDir, AudioDir, PrefabsDir, IconsDir };
            foreach (string dir in dirs)
            {
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
            }
        }

        // =====================================================================
        // Step 1: PigChef.prefab Calibration
        // =====================================================================

        private static PigChefCalibration CalibrateFromPigChefPrefab()
        {
            GameObject pigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PigChefPrefabPath);
            if (pigPrefab == null)
                throw new InvalidOperationException($"Could not load {PigChefPrefabPath} for calibration.");

            Scene previewScene = EditorSceneManager.NewPreviewScene();
            GameObject instance = null;
            try
            {
                instance = (GameObject)PrefabUtility.InstantiatePrefab(pigPrefab, previewScene);
                Transform headTopEnd = FindChildRecursive(instance.transform, "HeadTopEnd");
                Transform walkingCane = FindChildRecursive(instance.transform, "WalkingCane");
                Transform rightHand = FindChildRecursive(instance.transform, "RightHand");

                if (headTopEnd == null)
                    throw new InvalidOperationException("HeadTopEnd bone not found on PigChef.prefab.");
                if (walkingCane == null)
                    throw new InvalidOperationException("WalkingCane transform not found on PigChef.prefab.");

                // Measure HeadTopEnd orientation relative to PigChef character root
                Quaternion headToChar = Quaternion.Inverse(instance.transform.rotation) * headTopEnd.rotation;
                Quaternion hatCompRot = Quaternion.Inverse(headToChar);
                Vector3 headPosInChar = instance.transform.InverseTransformPoint(headTopEnd.position);
                // HeadTopEnd sits at Y=1.226m (right at crown top ~1.25m); seat hat rim snugly 2.5cm down onto skull
                Vector3 hatCompOffset = hatCompRot * new Vector3(0f, -0.025f, 0.005f);

                // Inspect WalkingCane mesh bounds and orientation relative to PigChef & RightHand
                MeshFilter caneMf = walkingCane.GetComponent<MeshFilter>();
                Bounds caneBounds = (caneMf != null && caneMf.sharedMesh != null)
                    ? caneMf.sharedMesh.bounds
                    : new Bounds(new Vector3(0.078f, 0f, 0f), new Vector3(0.348f, 1.086f, 0.128f));

                Vector3 canePlusXInChar = instance.transform.InverseTransformDirection(walkingCane.TransformDirection(Vector3.right));
                Vector3 canePlusYInChar = instance.transform.InverseTransformDirection(walkingCane.TransformDirection(Vector3.up));
                Vector3 canePlusZInChar = instance.transform.InverseTransformDirection(walkingCane.TransformDirection(Vector3.forward));
                Vector3 rightHandInCane = rightHand != null
                    ? walkingCane.InverseTransformPoint(rightHand.position)
                    : Vector3.zero;

                // WalkingCane local space:
                //   (0, 0, 0) = grip center right inside RightHand fingers
                //   +Y = forward/tip direction (cane extends Y in [-0.543, +0.543], crook at +Y)
                //   +X = downward/chopping direction (crook curves toward +X)
                //   +Z = inward/left (broadside plane normal)
                // Our weapons are modeled directly in this canonical grip frame so local rotation is identity!
                PigChefCalibration cal = new PigChefCalibration
                {
                    HatLocalRotation = hatCompRot,
                    HatLocalPosition = hatCompOffset,
                    WeaponLocalRotation = Quaternion.identity,
                    WeaponLocalPosition = Vector3.zero,
                    CaneBoundsCenter = caneBounds.center,
                    CaneBoundsSize = caneBounds.size,
                    HeadTopEndInPigChef = headPosInChar,
                    RightHandInCane = rightHandInCane
                };

                Debug.Log($"{LogPrefix} PigChef calibration measured:" +
                    $"\n  HeadTopEnd pos in PigChef={headPosInChar:F4}, rotToCharEuler={headToChar.eulerAngles:F2}, hatCompEuler={hatCompRot.eulerAngles:F2}, hatOffset={hatCompOffset:F4}" +
                    $"\n  WalkingCane bounds center={caneBounds.center:F4} size={caneBounds.size:F4}" +
                    $"\n  WalkingCane axes in PigChef: +X(edge/down)={canePlusXInChar:F3}, +Y(tip/fwd)={canePlusYInChar:F3}, +Z(side/left)={canePlusZInChar:F3}" +
                    $"\n  RightHand origin in WalkingCane local={rightHandInCane:F4}");

                return cal;
            }
            finally
            {
                if (instance != null)
                    UnityEngine.Object.DestroyImmediate(instance);
                EditorSceneManager.ClosePreviewScene(previewScene);
            }
        }

        private static Transform FindChildRecursive(Transform root, string targetName)
        {
            if (root.name == targetName)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindChildRecursive(root.GetChild(i), targetName);
                if (found != null)
                    return found;
            }
            return null;
        }

        // =====================================================================
        // Step 2: Procedural Toon Textures (256x256 PNGs)
        // =====================================================================

        private static Texture2D SaveProceduralTexture(
            string fileName,
            int size,
            Func<int, int, Color> pixelFunc,
            bool transparent,
            bool repeat)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = pixelFunc(x, y);
                    if (!transparent)
                        c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);

            string assetPath = $"{TexturesDir}/{fileName}.png";
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.alphaIsTransparency = transparent;
                importer.mipmapEnabled = !transparent;
                importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static float Hash2D(int x, int y, int seed)
        {
            int n = x * 374761393 + y * 668265263 + seed * 1442695041;
            n = (n ^ (n >> 13)) * 1274126177;
            return ((n ^ (n >> 16)) & 0x7FFFFFFF) / (float)0x7FFFFFFF;
        }

        private static float ValueNoise2D(float x, float y, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash2D(ix, iy, seed);
            float b = Hash2D(ix + 1, iy, seed);
            float c = Hash2D(ix, iy + 1, seed);
            float d = Hash2D(ix + 1, iy + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static Texture2D GenerateToqueTexture()
        {
            return SaveProceduralTexture("Tex_GoldenToque", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                // Soft warm cream-white chef linen with gentle vertical pleat shading & subtle woven grain
                float pleat = 0.5f + 0.5f * Mathf.Sin(u * Mathf.PI * 2f * 14f);
                float weave = 0.5f * Mathf.Sin(x * 0.85f) * Mathf.Sin(y * 0.85f);
                float grain = (ValueNoise2D(u * 18f, v * 18f, 11) - 0.5f) * 0.04f;
                Color shadowCream = new Color(0.81f, 0.74f, 0.62f, 1f);
                Color brightCream = new Color(0.96f, 0.92f, 0.83f, 1f);
                float shade = Mathf.Clamp01(0.32f + 0.45f * pleat + 0.23f * v + weave * 0.02f + grain);
                return Color.Lerp(shadowCream, brightCream, shade);
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateGoldTexture()
        {
            return SaveProceduralTexture("Tex_RoyalGold", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                float brush = (ValueNoise2D(u * 32f, v * 6f, 23) - 0.5f) * 0.10f;
                float band = 0.5f + 0.5f * Mathf.Sin(v * Mathf.PI * 2f);
                Color deepGold = new Color(0.84f, 0.56f, 0.10f, 1f);
                Color brightGold = new Color(1.00f, 0.84f, 0.28f, 1f);
                Color highlight = new Color(1.00f, 0.94f, 0.62f, 1f);
                Color c = Color.Lerp(deepGold, brightGold, Mathf.Clamp01(0.35f + 0.55f * v + brush));
                if (band > 0.82f)
                    c = Color.Lerp(c, highlight, (band - 0.82f) * 2.5f);
                return c;
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateGoldEmissionTexture()
        {
            return SaveProceduralTexture("Tex_GoldEmission", 256, (x, y) =>
            {
                float v = y / 255f;
                float warm = 0.65f + 0.35f * v;
                return new Color(1.00f * warm, 0.76f * warm, 0.22f * warm, 1f);
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateChiliTexture()
        {
            return SaveProceduralTexture("Tex_ChiliPepper", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                float mottling = (ValueNoise2D(u * 14f, v * 14f, 37) - 0.5f) * 0.08f;
                Color baseCrimson = new Color(0.78f, 0.07f, 0.06f, 1f);
                Color brightRed = new Color(0.98f, 0.17f, 0.08f, 1f);
                Color spicyTip = new Color(1.00f, 0.48f, 0.08f, 1f);
                Color c = Color.Lerp(baseCrimson, brightRed, Mathf.Clamp01(v * 1.15f + mottling));
                if (v > 0.72f)
                    c = Color.Lerp(c, spicyTip, Mathf.Clamp01((v - 0.72f) / 0.28f));
                return c;
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateChiliStemTexture()
        {
            return SaveProceduralTexture("Tex_ChiliStem", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                float n = ValueNoise2D(u * 16f, v * 16f, 41);
                return Color.Lerp(new Color(0.16f, 0.44f, 0.13f, 1f), new Color(0.32f, 0.66f, 0.20f, 1f), Mathf.Clamp01(0.3f + 0.5f * v + (n - 0.5f) * 0.2f));
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateDarkWoodTexture()
        {
            return SaveProceduralTexture("Tex_DarkWood", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                float streak = ValueNoise2D(u * 6f, v * 28f, 53);
                float rings = 0.5f + 0.5f * Mathf.Sin((u * 10f + streak * 1.8f) * Mathf.PI);
                Color darkWalnut = new Color(0.24f, 0.13f, 0.07f, 1f);
                Color warmWood = new Color(0.42f, 0.24f, 0.12f, 1f);
                return Color.Lerp(darkWalnut, warmWood, Mathf.Clamp01(0.25f + 0.55f * rings + (streak - 0.5f) * 0.2f));
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateCleaverBladeTexture()
        {
            return SaveProceduralTexture("Tex_GoldenCleaver", 256, (x, y) =>
            {
                float u = x / 255f; // u=0 spine -> u=1 sharp cutting edge
                float v = y / 255f; // v=0 heel -> v=1 tip
                float brush = (ValueNoise2D(u * 20f, v * 40f, 67) - 0.5f) * 0.08f;
                Color richGoldSpine = new Color(0.84f, 0.60f, 0.15f, 1f);
                Color warmSteelGold = new Color(0.96f, 0.84f, 0.46f, 1f);
                Color razorBevel = new Color(1.00f, 0.97f, 0.84f, 1f);
                Color c = Color.Lerp(richGoldSpine, warmSteelGold, Mathf.Clamp01(u * 1.15f + brush));
                if (u > 0.78f)
                {
                    float edgeT = Mathf.Clamp01((u - 0.78f) / 0.22f);
                    c = Color.Lerp(c, razorBevel, edgeT * edgeT);
                }
                // Subtle decorative chef fuller stripe near spine
                if (u > 0.14f && u < 0.22f && v > 0.10f && v < 0.82f)
                    c *= 0.88f;
                return c;
            }, transparent: false, repeat: false);
        }

        private static Texture2D GenerateCastIronTexture()
        {
            return SaveProceduralTexture("Tex_CastIron", 256, (x, y) =>
            {
                float u = x / 255f;
                float v = y / 255f;
                float stipple = ValueNoise2D(u * 48f, v * 48f, 79) * 0.6f + ValueNoise2D(u * 16f, v * 16f, 83) * 0.4f;
                Color deepIron = new Color(0.14f, 0.15f, 0.19f, 1f);
                Color seasonedIron = new Color(0.28f, 0.30f, 0.36f, 1f);
                Color c = Color.Lerp(deepIron, seasonedIron, Mathf.Clamp01(0.2f + 0.75f * stipple));
                // Subtle concentric seasoning sheen in center
                float r = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
                float sheen = Mathf.Exp(-r * r * 10f) * 0.07f;
                return new Color(c.r + sheen, c.g + sheen, c.b + sheen * 1.1f, 1f);
            }, transparent: false, repeat: true);
        }

        private static Texture2D GenerateFlameMaskTexture()
        {
            // UOP1/Fire samples _BaseMap.r and clips step(0.2, color.a * texR)
            return SaveProceduralTexture("Tex_FlameMask", 256, (x, y) =>
            {
                float u = (x / 255f) * 2f - 1f;
                float v = y / 255f; // 0 bottom -> 1 flame tip
                // Stylized teardrop flame silhouette
                float widthAtV = Mathf.Sin(Mathf.Pow(Mathf.Clamp01(v), 0.65f) * Mathf.PI) * (1.0f - 0.35f * v);
                float dx = Mathf.Abs(u) / Mathf.Max(0.05f, widthAtV);
                float dy = (v - 0.36f) / 0.56f;
                float dist = Mathf.Sqrt(dx * dx * 0.85f + dy * dy * 0.45f);
                float wobble = (ValueNoise2D((u + 1f) * 3.5f, v * 4.5f, 97) - 0.5f) * 0.25f;
                float val = Mathf.Clamp01(1.05f - (dist + wobble));
                val = Mathf.SmoothStep(0f, 1f, val);
                return new Color(val, val, val, val);
            }, transparent: true, repeat: false);
        }

        private static Texture2D GenerateSparkGlowTexture()
        {
            return SaveProceduralTexture("Tex_SparkGlow", 256, (x, y) =>
            {
                float u = (x / 255f) * 2f - 1f;
                float v = (y / 255f) * 2f - 1f;
                float r = Mathf.Sqrt(u * u + v * v);
                // Soft radial core + crisp 4-pointed star flare
                float core = Mathf.Exp(-r * r * 9.5f);
                float horizRay = Mathf.Exp(-Mathf.Abs(v) * 14f) * Mathf.Exp(-Mathf.Abs(u) * 2.2f);
                float vertRay = Mathf.Exp(-Mathf.Abs(u) * 14f) * Mathf.Exp(-Mathf.Abs(v) * 2.2f);
                float alpha = Mathf.Clamp01(core + 0.65f * (horizRay + vertRay));
                float fade = Mathf.Clamp01((1f - r) * 3f);
                alpha *= fade;
                return new Color(1f, 0.97f, 0.85f, alpha);
            }, transparent: true, repeat: false);
        }

        private static Texture2D GenerateGoldenRingTexture()
        {
            return SaveProceduralTexture("Tex_GoldenRing", 256, (x, y) =>
            {
                float u = x / 255f; // around ring
                float v = y / 255f; // across radial width (0 inner -> 1 outer)
                // Soft radial bell across the ring width with gentle sparkle pulses around circumference
                float across = Mathf.Sin(v * Mathf.PI);
                across = Mathf.Pow(Mathf.Clamp01(across), 1.4f);
                float brightCore = Mathf.Exp(-Mathf.Pow((v - 0.5f) * 5.5f, 2f));
                float shimmer = 0.78f + 0.22f * Mathf.Sin(u * Mathf.PI * 2f * 6f);
                float alpha = Mathf.Clamp01((0.55f * across + 0.45f * brightCore) * shimmer);
                Color c = Color.Lerp(new Color(1.0f, 0.68f, 0.14f, alpha), new Color(1.0f, 0.96f, 0.68f, alpha), brightCore);
                c.a = alpha;
                return c;
            }, transparent: true, repeat: true);
        }

        // =====================================================================
        // Step 3: URP 10.6.0 Materials (UOP1/Toon, UOP1/Toon_Glow, UOP1/Fire, URP/Particles/Unlit)
        // =====================================================================

        private static Material SaveMaterial(string name, Material mat)
        {
            string assetPath = $"{MaterialsDir}/{name}.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(mat, assetPath);
            return AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        }

        private static Shader RequireShader(string shaderName)
        {
            Shader s = Shader.Find(shaderName);
            if (s == null)
                throw new InvalidOperationException($"Required shader not found in project: '{shaderName}'");
            return s;
        }

        private static Material CreateToonMaterial(
            string name,
            Texture2D mainTex,
            Color tint,
            float smoothness,
            Color specColor,
            float emissionIntensity,
            Texture2D emissionTex)
        {
            Material mat = new Material(RequireShader("UOP1/Toon"));
            mat.name = name;
            mat.SetColor("_MainColor", tint);
            mat.SetTexture("_MainTexture", mainTex);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetColor("_SpecularColor", specColor);
            mat.SetVector("_Tiling", new Vector4(1f, 1f, 0f, 0f));
            mat.SetVector("_Offset", Vector4.zero);
            mat.SetFloat("Vector1_8606F96E", emissionIntensity);
            if (emissionTex != null)
                mat.SetTexture("Texture2D_300EB541", emissionTex);
            return SaveMaterial(name, mat);
        }

        private static Material CreateToonGlowMaterial(
            string name,
            Texture2D mainTex,
            Color tint,
            float smoothness,
            Color specColor,
            float emissionIntensity,
            Texture2D emissionTex,
            float fresnelInfluence)
        {
            Material mat = new Material(RequireShader("UOP1/Toon_Glow"));
            mat.name = name;
            mat.SetColor("_MainColor", tint);
            mat.SetTexture("_MainTexture", mainTex);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetColor("_SpecularColor", specColor);
            mat.SetVector("_Tiling", new Vector4(1f, 1f, 0f, 0f));
            mat.SetVector("_Offset", Vector4.zero);
            mat.SetFloat("Vector1_8606F96E", emissionIntensity);
            if (emissionTex != null)
                mat.SetTexture("Texture2D_300EB541", emissionTex);
            mat.SetFloat("Vector1_3e3b6395fabf49c3b4ec6a4211e480d5", fresnelInfluence);
            return SaveMaterial(name, mat);
        }

        private static Material CreateUop1FireMaterial(string name, Texture2D baseMap)
        {
            Material mat = new Material(RequireShader("UOP1/Fire"));
            mat.name = name;
            mat.SetTexture("_BaseMap", baseMap);
            mat.renderQueue = (int)RenderQueue.Transparent;
            return SaveMaterial(name, mat);
        }

        private static Material CreateUrpParticleMaterial(string name, Texture2D baseMap, Color baseColor, bool cullBack)
        {
            Material mat = new Material(RequireShader("Universal Render Pipeline/Particles/Unlit"));
            mat.name = name;
            mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Surface", 1f); // Transparent
            mat.SetFloat("_Blend", 2f);   // Additive
            mat.SetFloat("_BlendOp", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", cullBack ? (float)CullMode.Back : (float)CullMode.Off);
            mat.SetFloat("_AlphaClip", 0f);
            mat.SetFloat("_ColorMode", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHAMODULATE_ON");
            mat.DisableKeyword("_ALPHATEST_ON");
            return SaveMaterial(name, mat);
        }

        // =====================================================================
        // Step 4: Procedural Stylized Low-Poly Mesh Builders
        // =====================================================================

        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _verts = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<int> _tris = new List<int>();

            public int AddVertex(Vector3 p, Vector2 uv)
            {
                int idx = _verts.Count;
                _verts.Add(p);
                _uvs.Add(uv);
                return idx;
            }

            public void AddTri(int a, int b, int c)
            {
                _tris.Add(a);
                _tris.Add(b);
                _tris.Add(c);
            }

            public void AddQuad(int a, int b, int c, int d)
            {
                _tris.Add(a);
                _tris.Add(b);
                _tris.Add(c);
                _tris.Add(a);
                _tris.Add(c);
                _tris.Add(d);
            }

            public void AddFlatTri(Vector3 a, Vector3 b, Vector3 c, Vector2 uva, Vector2 uvb, Vector2 uvc)
            {
                int i0 = AddVertex(a, uva);
                int i1 = AddVertex(b, uvb);
                int i2 = AddVertex(c, uvc);
                AddTri(i0, i1, i2);
            }

            public void AddFlatQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uva, Vector2 uvb, Vector2 uvc, Vector2 uvd)
            {
                int i0 = AddVertex(a, uva);
                int i1 = AddVertex(b, uvb);
                int i2 = AddVertex(c, uvc);
                int i3 = AddVertex(d, uvd);
                AddQuad(i0, i1, i2, i3);
            }

            /// <summary>
            /// Revolves a 2D (radius, y) profile around the +Y axis with optional angular radius & height modulation.
            /// Profile ordered from bottom to top yields outward-facing normals.
            /// </summary>
            public void AddLatheY(
                Vector2[] profile,
                int radialSegments,
                Func<float, float, float> radiusMod = null,
                Func<float, float, float> heightMod = null,
                bool capBottom = false,
                bool capTop = false,
                bool invertWinding = false)
            {
                int ringCount = profile.Length;
                int cols = radialSegments + 1;
                int baseIndex = _verts.Count;

                for (int r = 0; r < ringCount; r++)
                {
                    float v = ringCount > 1 ? (float)r / (ringCount - 1) : 0f;
                    float baseRad = profile[r].x;
                    float baseY = profile[r].y;

                    for (int s = 0; s <= radialSegments; s++)
                    {
                        float u = (float)s / radialSegments;
                        float theta = u * Mathf.PI * 2f;
                        float rad = baseRad * (radiusMod != null ? radiusMod(theta, v) : 1f);
                        float y = baseY + (heightMod != null ? heightMod(theta, v) : 0f);
                        Vector3 pos = new Vector3(Mathf.Sin(theta) * rad, y, Mathf.Cos(theta) * rad);
                        AddVertex(pos, new Vector2(u, v));
                    }
                }

                for (int r = 0; r < ringCount - 1; r++)
                {
                    for (int s = 0; s < radialSegments; s++)
                    {
                        int i00 = baseIndex + r * cols + s;
                        int i10 = i00 + 1;
                        int i01 = baseIndex + (r + 1) * cols + s;
                        int i11 = i01 + 1;
                        if (!invertWinding)
                            AddQuad(i00, i10, i11, i01);
                        else
                            AddQuad(i00, i01, i11, i10);
                    }
                }

                if (capBottom && profile[0].x > 1e-4f)
                {
                    int center = AddVertex(new Vector3(0f, profile[0].y, 0f), new Vector2(0.5f, 0f));
                    int ringStart = _verts.Count;
                    for (int s = 0; s <= radialSegments; s++)
                    {
                        float u = (float)s / radialSegments;
                        float theta = u * Mathf.PI * 2f;
                        float rad = profile[0].x * (radiusMod != null ? radiusMod(theta, 0f) : 1f);
                        float y = profile[0].y + (heightMod != null ? heightMod(theta, 0f) : 0f);
                        AddVertex(new Vector3(Mathf.Sin(theta) * rad, y, Mathf.Cos(theta) * rad), new Vector2(u, 0f));
                    }
                    for (int s = 0; s < radialSegments; s++)
                    {
                        if (!invertWinding)
                            AddTri(center, ringStart + s + 1, ringStart + s);
                        else
                            AddTri(center, ringStart + s, ringStart + s + 1);
                    }
                }

                if (capTop && profile[ringCount - 1].x > 1e-4f)
                {
                    int last = ringCount - 1;
                    int center = AddVertex(new Vector3(0f, profile[last].y, 0f), new Vector2(0.5f, 1f));
                    int ringStart = _verts.Count;
                    for (int s = 0; s <= radialSegments; s++)
                    {
                        float u = (float)s / radialSegments;
                        float theta = u * Mathf.PI * 2f;
                        float rad = profile[last].x * (radiusMod != null ? radiusMod(theta, 1f) : 1f);
                        float y = profile[last].y + (heightMod != null ? heightMod(theta, 1f) : 0f);
                        AddVertex(new Vector3(Mathf.Sin(theta) * rad, y, Mathf.Cos(theta) * rad), new Vector2(u, 1f));
                    }
                    for (int s = 0; s < radialSegments; s++)
                    {
                        if (!invertWinding)
                            AddTri(center, ringStart + s, ringStart + s + 1);
                        else
                            AddTri(center, ringStart + s + 1, ringStart + s);
                    }
                }
            }

            /// <summary>
            /// Sweeps an elliptical/circular cross section smoothly along a 3D spine curve.
            /// </summary>
            public void AddTubeAlongCurve(Vector3[] spine, float[] radii, int radialSegments, bool capStart = true, bool capEnd = true, float zScale = 1f)
            {
                int n = spine.Length;
                int cols = radialSegments + 1;
                int baseIndex = _verts.Count;

                Vector3 prevUp = Vector3.up;
                for (int i = 0; i < n; i++)
                {
                    Vector3 tangent;
                    if (i == 0)
                        tangent = (spine[1] - spine[0]).normalized;
                    else if (i == n - 1)
                        tangent = (spine[n - 1] - spine[n - 2]).normalized;
                    else
                        tangent = (spine[i + 1] - spine[i - 1]).normalized;

                    if (Mathf.Abs(Vector3.Dot(tangent, prevUp)) > 0.96f)
                        prevUp = Vector3.forward;

                    Vector3 right = Vector3.Cross(prevUp, tangent).normalized;
                    Vector3 up = Vector3.Cross(tangent, right).normalized;
                    prevUp = up;

                    float v = (float)i / (n - 1);
                    float rad = radii[i];

                    for (int s = 0; s <= radialSegments; s++)
                    {
                        float u = (float)s / radialSegments;
                        float ang = u * Mathf.PI * 2f;
                        Vector3 offset = right * (Mathf.Cos(ang) * rad) + up * (Mathf.Sin(ang) * rad * zScale);
                        AddVertex(spine[i] + offset, new Vector2(u, v));
                    }
                }

                for (int i = 0; i < n - 1; i++)
                {
                    for (int s = 0; s < radialSegments; s++)
                    {
                        int i00 = baseIndex + i * cols + s;
                        int i10 = i00 + 1;
                        int i01 = baseIndex + (i + 1) * cols + s;
                        int i11 = i01 + 1;
                        AddQuad(i00, i10, i11, i01);
                    }
                }

                if (capStart && radii[0] > 1e-4f)
                {
                    int cIdx = AddVertex(spine[0], new Vector2(0.5f, 0f));
                    for (int s = 0; s < radialSegments; s++)
                        AddTri(cIdx, baseIndex + s + 1, baseIndex + s);
                }
                if (capEnd && radii[n - 1] > 1e-4f)
                {
                    int lastRing = baseIndex + (n - 1) * cols;
                    int cIdx = AddVertex(spine[n - 1], new Vector2(0.5f, 1f));
                    for (int s = 0; s < radialSegments; s++)
                        AddTri(cIdx, lastRing + s, lastRing + s + 1);
                }
            }

            public void TransformAll(Matrix4x4 matrix)
            {
                for (int i = 0; i < _verts.Count; i++)
                    _verts[i] = matrix.MultiplyPoint3x4(_verts[i]);
            }

            public Mesh ToMesh(string name)
            {
                Mesh m = new Mesh();
                m.name = name;
                m.SetVertices(_verts);
                m.SetUVs(0, _uvs);
                m.SetTriangles(_tris, 0, true);
                m.RecalculateNormals();
                m.RecalculateTangents();
                m.RecalculateBounds();
                return m;
            }
        }

        private static Mesh SaveMesh(string name, Mesh mesh)
        {
            string assetPath = $"{MeshesDir}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(mesh, assetPath);
            return AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
        }

        // --- Hat 1: Golden Toque ---

        private static Mesh BuildToqueBandMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Slightly flared crisp chef headband (fits snugly between Hamlet's ears)
            Vector2[] profile =
            {
                new Vector2(0.205f, 0.000f),
                new Vector2(0.208f, 0.035f),
                new Vector2(0.214f, 0.085f),
                new Vector2(0.218f, 0.120f),
                new Vector2(0.195f, 0.120f), // inner rim lip
                new Vector2(0.188f, 0.005f)
            };
            mb.AddLatheY(profile, 36, capBottom: false, capTop: false);
            return mb.ToMesh("Mesh_ToqueBand");
        }

        private static Mesh BuildToqueTrimMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Raised golden Michelin collar band wrapping around the toque headband
            Vector2[] profile =
            {
                new Vector2(0.207f, 0.018f),
                new Vector2(0.223f, 0.025f),
                new Vector2(0.226f, 0.055f),
                new Vector2(0.226f, 0.082f),
                new Vector2(0.215f, 0.090f)
            };
            mb.AddLatheY(profile, 36);
            // Upper thin golden piping cord where the crown meets the headband
            Vector2[] piping =
            {
                new Vector2(0.215f, 0.106f),
                new Vector2(0.226f, 0.114f),
                new Vector2(0.226f, 0.123f),
                new Vector2(0.212f, 0.130f)
            };
            mb.AddLatheY(piping, 36);
            return mb.ToMesh("Mesh_ToqueTrim");
        }

        private static Mesh BuildToqueCrownMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Billowing multi-pleated chef toque crown rising from y=0.11 to y=0.44m
            Vector2[] profile =
            {
                new Vector2(0.208f, 0.112f),
                new Vector2(0.242f, 0.155f),
                new Vector2(0.282f, 0.215f),
                new Vector2(0.304f, 0.285f),
                new Vector2(0.296f, 0.345f),
                new Vector2(0.258f, 0.392f),
                new Vector2(0.185f, 0.422f),
                new Vector2(0.095f, 0.436f),
                new Vector2(0.001f, 0.438f)
            };

            mb.AddLatheY(
                profile,
                56,
                radiusMod: (theta, v) =>
                {
                    // 14 crisp vertical accordion pleats fading cleanly at base and dome apex
                    float pleatMask = Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI);
                    float pleats = 0.068f * pleatMask * Mathf.Sin(theta * 14f);
                    // 6 soft upper puff lobes for that classic cartoonish cloud-like chef toque crown
                    float puffMask = Mathf.Clamp01((v - 0.35f) / 0.55f) * (1f - Mathf.Pow(v, 5f));
                    float puffs = 0.055f * puffMask * Mathf.Cos(theta * 6f);
                    return 1f + pleats + puffs;
                },
                heightMod: (theta, v) =>
                {
                    float topMask = Mathf.Clamp01((v - 0.55f) / 0.45f) * (1f - Mathf.Pow(v, 6f));
                    return 0.016f * topMask * Mathf.Cos(theta * 6f);
                });

            return mb.ToMesh("Mesh_ToqueCrown");
        }

        /// <summary>
        /// Builds a chunky 3D beveled 5-pointed golden Michelin star centered at origin, facing +Z.
        /// </summary>
        private static Mesh BuildStarMesh(float outerRadius, float innerRadius, float halfThickness, float bevelInset)
        {
            MeshBuilder mb = new MeshBuilder();
            const int points = 5;
            int ringVerts = points * 2;
            Vector2[] outer2D = new Vector2[ringVerts];
            Vector2[] inner2D = new Vector2[ringVerts];

            for (int i = 0; i < ringVerts; i++)
            {
                // Start at top (+Y) and go clockwise so front face (+Z) winds outward
                float angle = Mathf.PI * 0.5f - (i * Mathf.PI / points);
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                outer2D[i] = new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
                inner2D[i] = outer2D[i] * Mathf.Max(0.45f, 1f - bevelInset / Mathf.Max(outerRadius, 0.001f));
            }

            Vector3 frontCenter = new Vector3(0f, 0f, halfThickness * 1.25f);
            Vector3 backCenter = new Vector3(0f, 0f, -halfThickness * 0.6f);
            float frontBevelZ = halfThickness * 0.72f;
            float backZ = -halfThickness * 0.55f;

            for (int i = 0; i < ringVerts; i++)
            {
                int next = (i + 1) % ringVerts;
                Vector3 f0 = new Vector3(inner2D[i].x, inner2D[i].y, frontBevelZ);
                Vector3 f1 = new Vector3(inner2D[next].x, inner2D[next].y, frontBevelZ);
                Vector3 m0 = new Vector3(outer2D[i].x, outer2D[i].y, 0f);
                Vector3 m1 = new Vector3(outer2D[next].x, outer2D[next].y, 0f);
                Vector3 b0 = new Vector3(outer2D[i].x, outer2D[i].y, backZ);
                Vector3 b1 = new Vector3(outer2D[next].x, outer2D[next].y, backZ);

                Vector2 uvC = new Vector2(0.5f, 0.5f);
                Vector2 uv0 = new Vector2(0.5f + outer2D[i].x / (outerRadius * 2f), 0.5f + outer2D[i].y / (outerRadius * 2f));
                Vector2 uv1 = new Vector2(0.5f + outer2D[next].x / (outerRadius * 2f), 0.5f + outer2D[next].y / (outerRadius * 2f));

                // Front faceted crown triangles (+Z outward in Unity left-handed coords)
                mb.AddFlatTri(frontCenter, f1, f0, uvC, uv1, uv0);
                // Front bevel slopes
                mb.AddFlatQuad(f0, f1, m1, m0, uv0, uv1, uv1, uv0);
                // Side rim
                mb.AddFlatQuad(m0, m1, b1, b0, uv0, uv1, uv1, uv0);
                // Back face (-Z outward)
                mb.AddFlatTri(backCenter, b0, b1, uvC, uv0, uv1);
            }

            return mb.ToMesh("Mesh_MichelinStar");
        }

        // --- Hat 2: Flaming Pepper Crown ---

        private static Mesh BuildRoyalCircletMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Ornate flared golden circlet with 8 scalloped royal points along the top edge
            Vector2[] profile =
            {
                new Vector2(0.200f, 0.000f),
                new Vector2(0.214f, 0.014f), // lower rolled gold molding
                new Vector2(0.208f, 0.032f),
                new Vector2(0.218f, 0.080f),
                new Vector2(0.232f, 0.125f), // scalloped crown rim
                new Vector2(0.214f, 0.125f), // top thickness
                new Vector2(0.195f, 0.010f)  // inner face
            };

            mb.AddLatheY(
                profile,
                64,
                radiusMod: (theta, v) =>
                {
                    float flare = (v >= 0.45f && v <= 0.85f) ? 1f + 0.025f * Mathf.Cos(theta * 8f) : 1f;
                    return flare;
                },
                heightMod: (theta, v) =>
                {
                    // Dramatic 8 royal points peaking at the upper rim (profile index 4 & 5)
                    if (v >= 0.55f && v <= 0.90f)
                    {
                        float peak = Mathf.Pow(0.5f + 0.5f * Mathf.Cos(theta * 8f), 1.6f);
                        float mask = Mathf.Sin(Mathf.Clamp01((v - 0.50f) / 0.45f) * Mathf.PI);
                        return 0.052f * peak * mask;
                    }
                    return 0f;
                });

            return mb.ToMesh("Mesh_PepperCrownCirclet");
        }

        private static Mesh BuildCrownLinerMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Deep crimson velvet cushion inside the golden circlet
            Vector2[] profile =
            {
                new Vector2(0.194f, 0.015f),
                new Vector2(0.196f, 0.085f),
                new Vector2(0.165f, 0.118f),
                new Vector2(0.085f, 0.132f),
                new Vector2(0.001f, 0.136f)
            };
            mb.AddLatheY(profile, 28);
            return mb.ToMesh("Mesh_PepperCrownLiner");
        }

        private static Mesh BuildChiliHornMesh(float height, float maxRadius, float forwardCurve, float sideCurve)
        {
            MeshBuilder mb = new MeshBuilder();
            const int segs = 14;
            Vector3[] spine = new Vector3[segs];
            float[] radii = new float[segs];

            for (int i = 0; i < segs; i++)
            {
                float t = (float)i / (segs - 1);
                // S-curved horn silhouette: juts outward from the crown, then hooks gracefully upward & back
                float y = height * Mathf.Pow(t, 0.92f);
                float z = forwardCurve * Mathf.Sin(t * Mathf.PI * 0.88f) - 0.045f * t * t;
                float x = sideCurve * Mathf.Sin(t * Mathf.PI * 0.95f);
                spine[i] = new Vector3(x, y, z);

                // Plump chili shoulder near base, tapering smoothly to a sharp upturned tip
                float rad;
                if (t < 0.18f)
                    rad = maxRadius * Mathf.Lerp(0.52f, 1.0f, t / 0.18f);
                else
                    rad = maxRadius * Mathf.Pow(Mathf.Clamp01(1f - (t - 0.18f) / 0.82f), 0.72f);
                radii[i] = Mathf.Max(0.002f, rad);
            }

            mb.AddTubeAlongCurve(spine, radii, 14, capStart: true, capEnd: true);
            return mb.ToMesh("Mesh_ChiliHorn");
        }

        private static Mesh BuildChiliCalyxMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Cute green leafy pepper cap + stubby stem
            Vector2[] profile =
            {
                new Vector2(0.010f, -0.022f),
                new Vector2(0.014f, -0.005f),
                new Vector2(0.036f, 0.008f),
                new Vector2(0.045f, 0.026f),
                new Vector2(0.032f, 0.034f)
            };
            mb.AddLatheY(profile, 15, radiusMod: (theta, v) => v > 0.45f ? 1f + 0.14f * Mathf.Cos(theta * 5f) : 1f, capBottom: true);
            return mb.ToMesh("Mesh_ChiliCalyx");
        }

        // --- Weapon 1: Golden Master Cleaver ---
        // Canonical WalkingCane local frame:
        //   (0, 0, 0) = RightHand grip center
        //   +Y = weapon forward/tip direction
        //   +X = sharp cutting edge (downward chopping edge matching cane crook)
        //   ±Z = broad blade faces

        private static Mesh BuildCleaverHandleMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Ergonomic lathe-turned hardwood handle spanning y = -0.145 to y = +0.095
            Vector2[] profile =
            {
                new Vector2(0.022f, -0.145f),
                new Vector2(0.027f, -0.115f),
                new Vector2(0.024f, -0.065f),
                new Vector2(0.027f,  0.000f), // palm swell right at hand grip
                new Vector2(0.024f,  0.055f),
                new Vector2(0.026f,  0.095f)
            };
            // Oval cross-section slightly wider in X (blade plane) than Z
            mb.AddLatheY(profile, 20, radiusMod: (theta, v) => 0.85f + 0.22f * Mathf.Abs(Mathf.Sin(theta)), capBottom: true, capTop: true);
            return mb.ToMesh("Mesh_CleaverHandle");
        }

        private static Mesh BuildCleaverGoldFittingsMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Flared rounded gold pommel cap at y = -0.178..-0.138
            Vector2[] pommel =
            {
                new Vector2(0.002f, -0.180f),
                new Vector2(0.026f, -0.174f),
                new Vector2(0.036f, -0.158f),
                new Vector2(0.033f, -0.142f),
                new Vector2(0.024f, -0.136f)
            };
            mb.AddLatheY(pommel, 20);

            // Decorative golden bolster / hand guard collar at y = +0.088..+0.138
            Vector2[] guard =
            {
                new Vector2(0.026f, 0.086f),
                new Vector2(0.044f, 0.098f),
                new Vector2(0.048f, 0.114f),
                new Vector2(0.040f, 0.132f),
                new Vector2(0.024f, 0.140f)
            };
            mb.AddLatheY(guard, 20, radiusMod: (theta, v) => 0.72f + 0.55f * Mathf.Abs(Mathf.Sin(theta)), capTop: true);
            return mb.ToMesh("Mesh_CleaverFittings");
        }

        private static Mesh BuildCleaverBladeMesh()
        {
            MeshBuilder mb = new MeshBuilder();

            // Broad chunky cartoon master cleaver blade in X (spine -> edge) and Y (heel -> tip), thickness along Z:
            //   Y spans +0.125m to +0.620m (blade length = 0.495m)
            //   Spine at X = -0.045m, curved belly cutting edge reaching X = +0.195m (blade height = 0.240m)
            //   Clean geometric circular hanging hole centered at (x = +0.008, y = +0.545, r = 0.022)
            float yHeel = 0.125f;
            float yTip = 0.620f;
            float xSpine = -0.045f;
            float xEdgeBase = 0.185f;
            float halfThickSpine = 0.015f;
            float halfThickMid = 0.012f;
            float halfThickEdge = 0.0018f;

            // Hole parameters (upper-front corner near spine & tip)
            Vector2 holeCenter = new Vector2(0.008f, 0.545f);
            float holeR = 0.022f;
            // Bounding box of the hole-cell subgrid
            float hx0 = -0.045f, hx1 = 0.068f;
            float hy0 = 0.485f, hy1 = 0.612f;

            // Helper for curved cutting edge X(y) and slightly arched spine X(y)
            Func<float, float> edgeXAtY = (y) =>
            {
                float t = Mathf.Clamp01((y - yHeel) / (yTip - yHeel));
                float belly = 0.018f * Mathf.Sin(t * Mathf.PI);
                float tipSweep = t > 0.85f ? -0.032f * Mathf.Pow((t - 0.85f) / 0.15f, 1.5f) : 0f;
                float heelCorner = t < 0.08f ? -0.020f * Mathf.Pow((0.08f - t) / 0.08f, 1.4f) : 0f;
                return xEdgeBase + belly + tipSweep + heelCorner;
            };

            Func<float, float> halfThickAtX = (x) =>
            {
                float u = Mathf.Clamp01((x - xSpine) / (xEdgeBase - xSpine));
                if (u < 0.72f)
                    return Mathf.Lerp(halfThickSpine, halfThickMid, u / 0.72f);
                return Mathf.Lerp(halfThickMid, halfThickEdge, (u - 0.72f) / 0.28f);
            };

            Func<float, float, Vector2> bladeUV = (x, y) => new Vector2(
                Mathf.Clamp01((x - xSpine) / (xEdgeBase + 0.02f - xSpine)),
                Mathf.Clamp01((y - yHeel) / (yTip - yHeel)));

            // Helper to add a double-sided slab quad (front +Z, back -Z)
            // Expects (p0, p1, p2, p3) ordered CCW in XY (p1-p0 = +X, p3-p0 = +Y)
            Action<Vector2, Vector2, Vector2, Vector2> addBladeQuad = (p0, p1, p2, p3) =>
            {
                float z0 = halfThickAtX(p0.x), z1 = halfThickAtX(p1.x), z2 = halfThickAtX(p2.x), z3 = halfThickAtX(p3.x);
                Vector2 u0 = bladeUV(p0.x, p0.y), u1 = bladeUV(p1.x, p1.y), u2 = bladeUV(p2.x, p2.y), u3 = bladeUV(p3.x, p3.y);
                // Front (+Z) face: Cross(p1-p0, p2-p0) = +Z outward in Unity left-handed coords
                mb.AddFlatQuad(
                    new Vector3(p0.x, p0.y, z0),
                    new Vector3(p1.x, p1.y, z1),
                    new Vector3(p2.x, p2.y, z2),
                    new Vector3(p3.x, p3.y, z3),
                    u0, u1, u2, u3);
                // Back (-Z) face
                mb.AddFlatQuad(
                    new Vector3(p0.x, p0.y, -z0),
                    new Vector3(p3.x, p3.y, -z3),
                    new Vector3(p2.x, p2.y, -z2),
                    new Vector3(p1.x, p1.y, -z1),
                    u0, u3, u2, u1);
            };

            // Helper to add outer rim wall between pA -> pB (assuming pA->pB runs CCW around exterior)
            Action<Vector2, Vector2> addRimEdge = (pA, pB) =>
            {
                float zA = halfThickAtX(pA.x), zB = halfThickAtX(pB.x);
                Vector2 uA = bladeUV(pA.x, pA.y), uB = bladeUV(pB.x, pB.y);
                mb.AddFlatQuad(
                    new Vector3(pA.x, pA.y, zA),
                    new Vector3(pA.x, pA.y, -zA),
                    new Vector3(pB.x, pB.y, -zB),
                    new Vector3(pB.x, pB.y, zB),
                    uA, uA, uB, uB);
            };

            // Region 1: Main lower blade from yHeel to hy0 — aligned with hx1 seam so zero T-junctions!
            // Sub-strip 1A: [xSpine .. hx1] split into 4 equal columns matching bottom of hole cell
            // Sub-strip 1B: [hx1 .. edgeX] split into 3 columns matching Region 2
            const int nyLower = 8;
            const int holeSideDivs = 4;
            float[] rxFracs = { 0f, 0.45f, 0.78f, 1.0f };
            for (int iy = 0; iy < nyLower; iy++)
            {
                float y0 = Mathf.Lerp(yHeel, hy0, (float)iy / nyLower);
                float y1 = Mathf.Lerp(yHeel, hy0, (float)(iy + 1) / nyLower);
                float e0 = edgeXAtY(y0);
                float e1 = edgeXAtY(y1);

                for (int ix = 0; ix < holeSideDivs; ix++)
                {
                    float xa = Mathf.Lerp(xSpine, hx1, (float)ix / holeSideDivs);
                    float xb = Mathf.Lerp(xSpine, hx1, (float)(ix + 1) / holeSideDivs);
                    addBladeQuad(new Vector2(xa, y0), new Vector2(xb, y0), new Vector2(xb, y1), new Vector2(xa, y1));
                }
                for (int ix = 0; ix < rxFracs.Length - 1; ix++)
                {
                    Vector2 p00 = new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix]), y0);
                    Vector2 p10 = new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix + 1]), y0);
                    Vector2 p11 = new Vector2(Mathf.Lerp(hx1, e1, rxFracs[ix + 1]), y1);
                    Vector2 p01 = new Vector2(Mathf.Lerp(hx1, e1, rxFracs[ix]), y1);
                    addBladeQuad(p00, p10, p11, p01);
                }

                // Spine rim (-X) & cutting edge rim (+X)
                addRimEdge(new Vector2(xSpine, y1), new Vector2(xSpine, y0));
                addRimEdge(new Vector2(e0, y0), new Vector2(e1, y1));
            }
            // Heel bottom rim (y = yHeel)
            {
                float e0 = edgeXAtY(yHeel);
                for (int ix = 0; ix < holeSideDivs; ix++)
                    addRimEdge(new Vector2(Mathf.Lerp(xSpine, hx1, (float)ix / holeSideDivs), yHeel), new Vector2(Mathf.Lerp(xSpine, hx1, (float)(ix + 1) / holeSideDivs), yHeel));
                for (int ix = 0; ix < rxFracs.Length - 1; ix++)
                    addRimEdge(new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix]), yHeel), new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix + 1]), yHeel));
            }

            // Region 2: Upper-right blade beside the hole cell (x from hx1 to edgeX, y from hy0 to hy1)
            // Uses exact holeSideDivs = 4 rows to weld seamlessly to hole cell right edge!
            for (int iy = 0; iy < holeSideDivs; iy++)
            {
                float y0 = Mathf.Lerp(hy0, hy1, (float)iy / holeSideDivs);
                float y1 = Mathf.Lerp(hy0, hy1, (float)(iy + 1) / holeSideDivs);
                float e0 = edgeXAtY(y0);
                float e1 = edgeXAtY(y1);

                for (int ix = 0; ix < rxFracs.Length - 1; ix++)
                {
                    Vector2 p00 = new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix]), y0);
                    Vector2 p10 = new Vector2(Mathf.Lerp(hx1, e0, rxFracs[ix + 1]), y0);
                    Vector2 p11 = new Vector2(Mathf.Lerp(hx1, e1, rxFracs[ix + 1]), y1);
                    Vector2 p01 = new Vector2(Mathf.Lerp(hx1, e1, rxFracs[ix]), y1);
                    addBladeQuad(p00, p10, p11, p01);
                }
                addRimEdge(new Vector2(e0, y0), new Vector2(e1, y1));
            }
            // Top tip rim over upper-right region
            {
                float eTop = edgeXAtY(hy1);
                for (int ix = 0; ix < rxFracs.Length - 1; ix++)
                {
                    addRimEdge(
                        new Vector2(Mathf.Lerp(hx1, eTop, rxFracs[ix + 1]), hy1),
                        new Vector2(Mathf.Lerp(hx1, eTop, rxFracs[ix]), hy1));
                }
            }

            // Region 3: Watertight hole cell [hx0..hx1] x [hy0..hy1] with exact 4-segment-per-side perimeter!
            // 16 outer perimeter points ordered CCW starting at bottom-left (hx0, hy0)
            const int holeSegs = holeSideDivs * 4;
            Vector2[] outerRing = new Vector2[holeSegs];
            Vector2[] innerRing = new Vector2[holeSegs];
            int idx = 0;
            // Bottom edge: hx0 -> hx1 at y = hy0
            for (int i = 0; i < holeSideDivs; i++)
                outerRing[idx++] = new Vector2(Mathf.Lerp(hx0, hx1, (float)i / holeSideDivs), hy0);
            // Right edge: hy0 -> hy1 at x = hx1
            for (int i = 0; i < holeSideDivs; i++)
                outerRing[idx++] = new Vector2(hx1, Mathf.Lerp(hy0, hy1, (float)i / holeSideDivs));
            // Top edge: hx1 -> hx0 at y = hy1
            for (int i = 0; i < holeSideDivs; i++)
                outerRing[idx++] = new Vector2(Mathf.Lerp(hx1, hx0, (float)i / holeSideDivs), hy1);
            // Left (spine) edge: hy1 -> hy0 at x = hx0
            for (int i = 0; i < holeSideDivs; i++)
                outerRing[idx++] = new Vector2(hx0, Mathf.Lerp(hy1, hy0, (float)i / holeSideDivs));

            for (int i = 0; i < holeSegs; i++)
            {
                // Project each outer perimeter point radially toward holeCenter to sit cleanly on the circle
                Vector2 dir = (outerRing[i] - holeCenter).normalized;
                innerRing[i] = holeCenter + dir * holeR;
            }

            for (int i = 0; i < holeSegs; i++)
            {
                int next = (i + 1) % holeSegs;
                // Ring quad: inner[i] -> outer[i] -> outer[next] -> inner[next] (CCW in XY -> +Z front face!)
                addBladeQuad(innerRing[i], outerRing[i], outerRing[next], innerRing[next]);
                // Inner cylindrical wall of the hanging hole
                addRimEdge(innerRing[next], innerRing[i]);
            }

            // Outer spine rim & top tip rim of hole cell (subdivided to match outerRing)
            for (int i = 0; i < holeSideDivs; i++)
            {
                addRimEdge(new Vector2(hx0, Mathf.Lerp(hy1, hy0, (float)i / holeSideDivs)), new Vector2(hx0, Mathf.Lerp(hy1, hy0, (float)(i + 1) / holeSideDivs)));
                addRimEdge(new Vector2(Mathf.Lerp(hx1, hx0, (float)i / holeSideDivs), hy1), new Vector2(Mathf.Lerp(hx1, hx0, (float)(i + 1) / holeSideDivs), hy1));
            }

            return mb.ToMesh("Mesh_CleaverBlade");
        }

        // --- Weapon 2: Cast-Iron Skillet ---
        // Canonical WalkingCane local frame:
        //   (0, 0, 0) = grip center
        //   +Y = handle extending out to skillet pan body (centered at Y = +0.39m)
        //   -X = UP (open recessed cooking face looking toward sky/camera!)
        //   +X = DOWN (heavy bottom with raised golden Michelin star emblem!)

        private static Mesh BuildCastIronPanBodyMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Lathe around +Y first, then rotate so local +Y maps to -X (cooking face UP!)
            // Profile goes from center bottom -> outer bottom -> sloped outer wall -> rounded top lip -> recessed inner wall -> center interior floor
            Vector2[] profile =
            {
                new Vector2(0.001f, -0.044f), // heavy outer bottom center
                new Vector2(0.168f, -0.044f),
                new Vector2(0.184f, -0.036f), // beveled bottom corner
                new Vector2(0.205f,  0.015f), // flared outer wall
                new Vector2(0.218f,  0.048f), // outer lip
                new Vector2(0.212f,  0.056f), // rounded rim top
                new Vector2(0.196f,  0.052f), // inner lip
                new Vector2(0.178f, -0.018f), // recessed interior wall
                new Vector2(0.164f, -0.026f), // interior floor corner
                new Vector2(0.001f, -0.026f)  // recessed interior center
            };

            mb.AddLatheY(
                profile,
                40,
                radiusMod: (theta, v) =>
                {
                    // Subtle twin cast-iron pouring spouts at ±90° (theta = pi/2 and 3*pi/2) near the top lip!
                    if (v > 0.35f && v < 0.78f)
                    {
                        float spout = Mathf.Pow(Mathf.Abs(Mathf.Sin(theta)), 10f);
                        float lipMask = Mathf.Sin(Mathf.Clamp01((v - 0.35f) / 0.43f) * Mathf.PI);
                        return 1f + 0.085f * spout * lipMask;
                    }
                    return 1f;
                });

            // Rotate +Y -> -X (so pan opens toward -X = UP in WalkingCane frame) and place at Y = +0.39m
            Matrix4x4 xf = Matrix4x4.TRS(
                new Vector3(0.012f, 0.390f, 0f),
                Quaternion.Euler(0f, 0f, 90f),
                Vector3.one);
            mb.TransformAll(xf);
            return mb.ToMesh("Mesh_CastIronPanBody");
        }

        private static Mesh BuildCastIronPanHandleMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Angled sturdy cast-iron skillet handle from y = -0.11m through grip (0,0,0) to pan rim y = +0.195m
            Vector3[] spine =
            {
                new Vector3(-0.004f, -0.115f, 0f),
                new Vector3(-0.002f, -0.060f, 0f),
                new Vector3( 0.000f,  0.000f, 0f),
                new Vector3( 0.004f,  0.070f, 0f),
                new Vector3( 0.014f,  0.140f, 0f),
                new Vector3( 0.026f,  0.195f, 0f)
            };
            float[] radii = { 0.022f, 0.025f, 0.024f, 0.023f, 0.026f, 0.032f };
            // Flatten slightly along X so it feels like a classic forged skillet handle
            mb.AddTubeAlongCurve(spine, radii, 16, capStart: true, capEnd: true, zScale: 1.25f);

            // Teardrop hanging ring at the butt end (y = -0.145m)
            const int ringSegs = 18;
            Vector3[] loopSpine = new Vector3[ringSegs + 1];
            float[] loopRadii = new float[ringSegs + 1];
            for (int i = 0; i <= ringSegs; i++)
            {
                float a = (float)i / ringSegs * Mathf.PI * 2f;
                loopSpine[i] = new Vector3(-0.004f, -0.145f + Mathf.Cos(a) * 0.030f, Mathf.Sin(a) * 0.026f);
                loopRadii[i] = 0.0085f;
            }
            mb.AddTubeAlongCurve(loopSpine, loopRadii, 10, capStart: false, capEnd: false);
            return mb.ToMesh("Mesh_CastIronPanHandle");
        }

        private static Mesh BuildCastIronPanBolsterMesh()
        {
            MeshBuilder mb = new MeshBuilder();
            // Golden decorative chef collar band near handle-to-skillet join
            Vector2[] collar =
            {
                new Vector2(0.026f, 0.135f),
                new Vector2(0.035f, 0.145f),
                new Vector2(0.036f, 0.162f),
                new Vector2(0.028f, 0.172f)
            };
            mb.AddLatheY(collar, 18, radiusMod: (theta, v) => 0.90f + 0.20f * Mathf.Abs(Mathf.Cos(theta)));
            mb.TransformAll(Matrix4x4.Translate(new Vector3(0.016f, 0f, 0f)));
            return mb.ToMesh("Mesh_CastIronPanBolster");
        }

        // --- Pickup Glow Ground Ring ---

        private static Mesh BuildGroundRingMesh(float innerRadius, float outerRadius, int segments)
        {
            MeshBuilder mb = new MeshBuilder();
            int cols = segments + 1;
            for (int s = 0; s <= segments; s++)
            {
                float u = (float)s / segments;
                float ang = u * Mathf.PI * 2f;
                float cx = Mathf.Cos(ang);
                float cz = Mathf.Sin(ang);
                mb.AddVertex(new Vector3(cx * innerRadius, 0f, cz * innerRadius), new Vector2(u, 0f));
                mb.AddVertex(new Vector3(cx * outerRadius, 0f, cz * outerRadius), new Vector2(u, 1f));
            }
            for (int s = 0; s < segments; s++)
            {
                int i0 = s * 2;
                int i1 = i0 + 1;
                int i2 = i0 + 2;
                int i3 = i0 + 3;
                mb.AddQuad(i0, i2, i3, i1);
            }
            return mb.ToMesh("Mesh_PickupGlowRing");
        }

        // =====================================================================
        // Step 5: Prefab Assembly (ZERO custom MonoBehaviours!)
        // =====================================================================

        private static GameObject SavePrefab(string name, GameObject root)
        {
            string assetPath = $"{PrefabsDir}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, assetPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
                SetLayerRecursively(t.GetChild(i).gameObject, layer);
        }

        private static GameObject AddMeshPart(Transform parent, string name, Mesh mesh, Material mat, Vector3 localPos, Quaternion localRot, Vector3 localScale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            go.transform.localScale = localScale;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
            return go;
        }

        private static GameObject BuildHatGoldenToquePrefab(
            PigChefCalibration cal,
            Mesh meshBand,
            Mesh meshTrim,
            Mesh meshCrown,
            Mesh meshStar,
            Material matLinen,
            Material matGold)
        {
            GameObject root = new GameObject("Hat_GoldenToque");
            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = cal.HatLocalPosition;
            visual.transform.localRotation = cal.HatLocalRotation;
            visual.transform.localScale = Vector3.one;

            AddMeshPart(visual.transform, "ToqueBand", meshBand, matLinen, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "ToqueGoldTrim", meshTrim, matGold, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "ToqueCrown", meshCrown, matLinen, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "ToqueStarEmblem", meshStar, matGold, new Vector3(0f, 0.056f, 0.228f), Quaternion.identity, Vector3.one);

            SetLayerRecursively(root, CharactersLayer);
            return SavePrefab("Hat_GoldenToque", root);
        }

        private static GameObject BuildHatFlamingPepperCrownPrefab(
            PigChefCalibration cal,
            Mesh meshCirclet,
            Mesh meshLiner,
            Mesh meshChiliCenter,
            Mesh meshChiliLeft,
            Mesh meshChiliRight,
            Mesh meshCalyx,
            Material matGold,
            Material matLiner,
            Material matChiliRed,
            Material matChiliStem,
            Material matFire)
        {
            GameObject root = new GameObject("Hat_FlamingPepperCrown");
            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = cal.HatLocalPosition;
            visual.transform.localRotation = cal.HatLocalRotation;
            visual.transform.localScale = Vector3.one;

            AddMeshPart(visual.transform, "CrownCirclet", meshCirclet, matGold, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "CrownVelvetLiner", meshLiner, matLiner, Vector3.zero, Quaternion.identity, Vector3.one);

            // 3 curved bright-red chili pepper horns + green calyx bases
            AddMeshPart(visual.transform, "ChiliHornCenter", meshChiliCenter, matChiliRed, new Vector3(0f, 0.112f, 0.198f), Quaternion.Euler(-10f, 0f, 0f), Vector3.one);
            AddMeshPart(visual.transform, "ChiliCalyxCenter", meshCalyx, matChiliStem, new Vector3(0f, 0.106f, 0.198f), Quaternion.Euler(-10f, 0f, 0f), Vector3.one);

            AddMeshPart(visual.transform, "ChiliHornLeft", meshChiliLeft, matChiliRed, new Vector3(-0.168f, 0.108f, 0.108f), Quaternion.Euler(-6f, -52f, 16f), Vector3.one);
            AddMeshPart(visual.transform, "ChiliCalyxLeft", meshCalyx, matChiliStem, new Vector3(-0.168f, 0.102f, 0.108f), Quaternion.Euler(-6f, -52f, 16f), Vector3.one * 0.9f);

            AddMeshPart(visual.transform, "ChiliHornRight", meshChiliRight, matChiliRed, new Vector3(0.168f, 0.108f, 0.108f), Quaternion.Euler(-6f, 52f, -16f), Vector3.one);
            AddMeshPart(visual.transform, "ChiliCalyxRight", meshCalyx, matChiliStem, new Vector3(0.168f, 0.102f, 0.108f), Quaternion.Euler(-6f, 52f, -16f), Vector3.one * 0.9f);

            // Miniature looping flame ParticleSystem rising from center of crown
            GameObject flameGo = new GameObject("CrownFlameVfx");
            flameGo.transform.SetParent(visual.transform, false);
            flameGo.transform.localPosition = new Vector3(0f, 0.145f, 0.015f);
            flameGo.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // +Z emission points straight UP (+Y)

            ParticleSystem ps = flameGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1.0f;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.42f, 0.68f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.32f, 0.56f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.25f);
            main.startRotation = new ParticleSystem.MinMaxCurve(-0.22f, 0.22f);
            main.maxParticles = 32;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 18f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f;
            shape.radius = 0.075f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient flameGrad = new Gradient();
            flameGrad.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1.00f, 0.96f, 0.58f), 0.0f),
                    new GradientColorKey(new Color(1.00f, 0.54f, 0.08f), 0.48f),
                    new GradientColorKey(new Color(0.92f, 0.18f, 0.03f), 1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(0.95f, 0.0f),
                    new GradientAlphaKey(0.88f, 0.55f),
                    new GradientAlphaKey(0.0f, 1.0f)
                });
            col.color = new ParticleSystem.MinMaxGradient(flameGrad);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve(
                new Keyframe(0f, 0.65f),
                new Keyframe(0.28f, 1.05f),
                new Keyframe(1f, 0.18f));
            sol.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            ParticleSystemRenderer psr = flameGo.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Billboard;
            psr.sharedMaterial = matFire;
            psr.shadowCastingMode = ShadowCastingMode.Off;
            psr.receiveShadows = false;

            SetLayerRecursively(root, CharactersLayer);
            return SavePrefab("Hat_FlamingPepperCrown", root);
        }

        private static GameObject BuildWeaponGoldenCleaverPrefab(
            PigChefCalibration cal,
            Mesh meshHandle,
            Mesh meshFittings,
            Mesh meshBlade,
            Material matWood,
            Material matGold,
            Material matSteel)
        {
            GameObject root = new GameObject("Weapon_GoldenCleaver");
            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = cal.WeaponLocalPosition;
            visual.transform.localRotation = cal.WeaponLocalRotation;
            visual.transform.localScale = Vector3.one;

            AddMeshPart(visual.transform, "CleaverHandle", meshHandle, matWood, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "CleaverGoldFittings", meshFittings, matGold, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "CleaverBlade", meshBlade, matSteel, Vector3.zero, Quaternion.identity, Vector3.one);

            SetLayerRecursively(root, CharactersLayer);
            return SavePrefab("Weapon_GoldenCleaver", root);
        }

        private static GameObject BuildWeaponCastIronPanPrefab(
            PigChefCalibration cal,
            Mesh meshBody,
            Mesh meshHandle,
            Mesh meshBolster,
            Mesh meshStar,
            Material matIron,
            Material matGold)
        {
            GameObject root = new GameObject("Weapon_CastIronPan");
            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = cal.WeaponLocalPosition;
            visual.transform.localRotation = cal.WeaponLocalRotation;
            visual.transform.localScale = Vector3.one;

            AddMeshPart(visual.transform, "PanBody", meshBody, matIron, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "PanHandle", meshHandle, matIron, Vector3.zero, Quaternion.identity, Vector3.one);
            AddMeshPart(visual.transform, "PanGoldBolster", meshBolster, matGold, Vector3.zero, Quaternion.identity, Vector3.one);
            // Raised golden Michelin star embossed on the underside (+X face, x = 0.012 + 0.044 = 0.056) of the skillet
            AddMeshPart(
                visual.transform,
                "PanMichelinStar",
                meshStar,
                matGold,
                new Vector3(0.056f, 0.390f, 0f),
                Quaternion.Euler(0f, 90f, 0f),
                Vector3.one);

            SetLayerRecursively(root, CharactersLayer);
            return SavePrefab("Weapon_CastIronPan", root);
        }

        private static GameObject BuildVfxChefClangBurstPrefab(Material matSpark)
        {
            GameObject root = new GameObject("Vfx_ChefClangBurst");
            ParticleSystem ps = root.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.duration = 0.45f;
            main.loop = false;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.26f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.6f, 5.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.34f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.55f;
            main.maxParticles = 32;
            main.stopAction = ParticleSystemStopAction.None;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18, 24) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.12f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1.00f, 0.98f, 0.78f), 0.0f),
                    new GradientColorKey(new Color(1.00f, 0.68f, 0.14f), 0.45f),
                    new GradientColorKey(new Color(1.00f, 0.36f, 0.05f), 1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(0.95f, 0.55f),
                    new GradientAlphaKey(0.0f, 1.0f)
                });
            col.color = new ParticleSystem.MinMaxGradient(g);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 1.0f),
                new Keyframe(0.35f, 0.78f),
                new Keyframe(1f, 0.0f)));

            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-4.5f, 4.5f);

            ParticleSystemRenderer psr = root.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Billboard;
            psr.sharedMaterial = matSpark;
            psr.shadowCastingMode = ShadowCastingMode.Off;
            psr.receiveShadows = false;

            return SavePrefab("Vfx_ChefClangBurst", root);
        }

        private static GameObject BuildPickupWardrobeGlowPrefab(Mesh meshRing, Material matRing, Material matSpark)
        {
            GameObject root = new GameObject("Pickup_WardrobeGlow");

            // Warm golden ground ring hovering 3cm above Beach terrain
            GameObject ringGo = AddMeshPart(root.transform, "GroundGlowRing", meshRing, matRing, new Vector3(0f, 0.03f, 0f), Quaternion.identity, Vector3.one);
            MeshRenderer ringMr = ringGo.GetComponent<MeshRenderer>();
            ringMr.shadowCastingMode = ShadowCastingMode.Off;
            ringMr.receiveShadows = false;

            // Gentle looping rising sparkle particles
            GameObject sparkGo = new GameObject("RisingSparkles");
            sparkGo.transform.SetParent(root.transform, false);
            sparkGo.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            sparkGo.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem ps = sparkGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2.0f;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.05f, 1.55f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.11f, 0.22f);
            main.maxParticles = 40;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 14f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.46f;
            shape.radiusThickness = 0.55f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1.00f, 0.95f, 0.65f), 0.0f),
                    new GradientColorKey(new Color(1.00f, 0.78f, 0.22f), 0.6f),
                    new GradientColorKey(new Color(1.00f, 0.62f, 0.12f), 1.0f)
                },
                new[]
                {
                    new GradientAlphaKey(0.0f, 0.0f),
                    new GradientAlphaKey(0.95f, 0.20f),
                    new GradientAlphaKey(0.75f, 0.72f),
                    new GradientAlphaKey(0.0f, 1.0f)
                });
            col.color = new ParticleSystem.MinMaxGradient(g);

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.35f),
                new Keyframe(0.35f, 1.0f),
                new Keyframe(1f, 0.0f)));

            ParticleSystemRenderer psr = sparkGo.GetComponent<ParticleSystemRenderer>();
            psr.renderMode = ParticleSystemRenderMode.Billboard;
            psr.sharedMaterial = matSpark;
            psr.shadowCastingMode = ShadowCastingMode.Off;
            psr.receiveShadows = false;

            return SavePrefab("Pickup_WardrobeGlow", root);
        }

        // =====================================================================
        // Step 6: Unity 3D Orthographic RenderTexture -> 256x256 Sprite Icons
        // =====================================================================

        private static string RenderPrefabIcon(
            GameObject prefab,
            string iconName,
            Vector3 objectEuler,
            float paddingFraction,
            bool simulateParticles,
            Quaternion? overridePrefabRot = null,
            bool viewFromSideZ = false)
        {
            const int superSize = 512;
            const int finalSize = 256;

            Scene previewScene = EditorSceneManager.NewPreviewScene();
            GameObject subjectRoot = null;
            GameObject camGo = null;
            GameObject keyLightGo = null;
            GameObject fillLightGo = null;
            RenderTexture rt = null;
            Texture2D texBlack = null;
            Texture2D texWhite = null;
            Texture2D finalTex = null;

            // Preserve ambient lighting state
            AmbientMode prevAmbientMode = RenderSettings.ambientMode;
            Color prevAmbientSky = RenderSettings.ambientSkyColor;
            Color prevAmbientEquator = RenderSettings.ambientEquatorColor;
            Color prevAmbientGround = RenderSettings.ambientGroundColor;

            try
            {
                RenderSettings.ambientMode = AmbientMode.Trilight;
                RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.74f, 1f);
                RenderSettings.ambientEquatorColor = new Color(0.56f, 0.52f, 0.46f, 1f);
                RenderSettings.ambientGroundColor = new Color(0.36f, 0.32f, 0.30f, 1f);

                subjectRoot = new GameObject("IconSubjectRoot");
                SceneManager.MoveGameObjectToScene(subjectRoot, previewScene);

                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, previewScene);
                instance.transform.SetParent(subjectRoot.transform, false);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = overridePrefabRot ?? Quaternion.identity;

                // Neutralize PigChef bone compensation for clean upright studio photo
                Transform visualRoot = instance.transform.Find("VisualRoot");
                if (visualRoot != null)
                {
                    visualRoot.localPosition = Vector3.zero;
                    visualRoot.localRotation = Quaternion.identity;
                }

                subjectRoot.transform.rotation = Quaternion.Euler(objectEuler);

                if (simulateParticles)
                {
                    ParticleSystem[] systems = instance.GetComponentsInChildren<ParticleSystem>(true);
                    foreach (ParticleSystem ps in systems)
                    {
                        ps.Simulate(0.65f, true, true);
                    }
                }

                // Compute tight world bounds across solid mesh renderers (expanding top slightly for crown flames)
                Bounds bounds = ComputeHierarchyBounds(subjectRoot, includeParticles: false);
                if (simulateParticles)
                {
                    Vector3 maxPt = bounds.max;
                    maxPt.y += 0.14f;
                    bounds.Encapsulate(maxPt);
                }
                Vector3 center = bounds.center;

                // Studio key & fill directional lights in preview scene
                keyLightGo = new GameObject("IconKeyLight");
                SceneManager.MoveGameObjectToScene(keyLightGo, previewScene);
                Light keyLight = keyLightGo.AddComponent<Light>();
                keyLight.type = LightType.Directional;
                keyLight.color = new Color(1.00f, 0.95f, 0.86f);
                keyLight.intensity = 1.05f;
                keyLight.shadows = LightShadows.None;
                keyLightGo.transform.rotation = Quaternion.Euler(32f, -42f, 0f);

                fillLightGo = new GameObject("IconFillLight");
                SceneManager.MoveGameObjectToScene(fillLightGo, previewScene);
                Light fillLight = fillLightGo.AddComponent<Light>();
                fillLight.type = LightType.Directional;
                fillLight.color = new Color(0.68f, 0.78f, 0.96f);
                fillLight.intensity = 0.48f;
                fillLight.shadows = LightShadows.None;
                fillLightGo.transform.rotation = Quaternion.Euler(-18f, 145f, 0f);

                // Orthographic studio camera looking at subject center
                camGo = new GameObject("IconStudioCamera");
                SceneManager.MoveGameObjectToScene(camGo, previewScene);
                Camera cam = camGo.AddComponent<Camera>();
                cam.scene = previewScene;
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 20f;
                cam.cullingMask = ~0;
                cam.allowHDR = false;
                cam.allowMSAA = false;

                UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
                urpCam.renderPostProcessing = false;
                urpCam.renderShadows = false;
                urpCam.antialiasing = AntialiasingMode.None;

                Vector3 viewDir = viewFromSideZ ? Vector3.forward : new Vector3(0f, 0f, -1f);
                camGo.transform.position = center - viewDir * 4.0f;
                camGo.transform.LookAt(center, Vector3.up);

                // Project 8 AABB corners into camera space for tight orthographic framing
                Vector3 ext = bounds.extents;
                float maxHalfX = 0f;
                float maxHalfY = 0f;
                for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 corner = center + new Vector3(ext.x * sx, ext.y * sy, ext.z * sz);
                    Vector3 camLocal = camGo.transform.InverseTransformPoint(corner);
                    maxHalfX = Mathf.Max(maxHalfX, Mathf.Abs(camLocal.x));
                    maxHalfY = Mathf.Max(maxHalfY, Mathf.Abs(camLocal.y));
                }
                cam.orthographicSize = Mathf.Max(maxHalfX, maxHalfY) * (1f + paddingFraction);

                rt = new RenderTexture(superSize, superSize, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                rt.antiAliasing = 1;
                rt.Create();
                cam.targetTexture = rt;

                // Dual-background matting pass 1: black background
                cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                cam.Render();
                texBlack = ReadRenderTexture(rt);

                // Dual-background matting pass 2: white background
                cam.backgroundColor = new Color(1f, 1f, 1f, 0f);
                cam.Render();
                texWhite = ReadRenderTexture(rt);

                cam.targetTexture = null;

                // Recover exact anti-aliased RGBA32 + 2x2 box-filter downsample to 256x256
                Color[] blackPx = texBlack.GetPixels();
                Color[] whitePx = texWhite.GetPixels();
                Color[] superRgba = new Color[superSize * superSize];

                for (int i = 0; i < superRgba.Length; i++)
                {
                    Color cb = blackPx[i];
                    Color cw = whitePx[i];
                    float dr = Mathf.Clamp01(cw.r - cb.r);
                    float dg = Mathf.Clamp01(cw.g - cb.g);
                    float db = Mathf.Clamp01(cw.b - cb.b);
                    float alphaStd = Mathf.Clamp01(1f - (dr + dg + db) / 3f);

                    // Handle additive particles (like crown flame) where white pass saturates to (1,1,1)
                    bool whiteSaturated = cw.r > 0.995f && cw.g > 0.995f && cw.b > 0.995f;
                    float alpha = alphaStd;
                    if (whiteSaturated && alphaStd < 0.99f)
                    {
                        float maxBlack = Mathf.Max(cb.r, Mathf.Max(cb.g, cb.b));
                        if (maxBlack > 0.02f)
                            alpha = Mathf.Clamp01(Mathf.Max(alphaStd, maxBlack));
                    }

                    if (alpha < 0.01f)
                    {
                        superRgba[i] = new Color(0f, 0f, 0f, 0f);
                    }
                    else
                    {
                        float invA = 1f / alpha;
                        superRgba[i] = new Color(
                            Mathf.Clamp01(cb.r * invA),
                            Mathf.Clamp01(cb.g * invA),
                            Mathf.Clamp01(cb.b * invA),
                            alpha);
                    }
                }

                // Downsample 512x512 -> 256x256 using alpha-weighted averaging (clean halo-free edges)
                finalTex = new Texture2D(finalSize, finalSize, TextureFormat.RGBA32, false, false);
                Color[] outPx = new Color[finalSize * finalSize];
                int visiblePixels = 0;

                for (int y = 0; y < finalSize; y++)
                {
                    for (int x = 0; x < finalSize; x++)
                    {
                        Color p00 = superRgba[(y * 2) * superSize + (x * 2)];
                        Color p10 = superRgba[(y * 2) * superSize + (x * 2 + 1)];
                        Color p01 = superRgba[(y * 2 + 1) * superSize + (x * 2)];
                        Color p11 = superRgba[(y * 2 + 1) * superSize + (x * 2 + 1)];

                        float aSum = p00.a + p10.a + p01.a + p11.a;
                        float aAvg = aSum * 0.25f;
                        if (aSum > 0.001f)
                        {
                            float r = (p00.r * p00.a + p10.r * p10.a + p01.r * p01.a + p11.r * p11.a) / aSum;
                            float g = (p00.g * p00.a + p10.g * p10.a + p01.g * p01.a + p11.g * p11.a) / aSum;
                            float b = (p00.b * p00.a + p10.b * p10.a + p01.b * p01.a + p11.b * p11.a) / aSum;
                            outPx[y * finalSize + x] = new Color(r, g, b, aAvg);
                            if (aAvg > 0.1f) visiblePixels++;
                        }
                        else
                        {
                            outPx[y * finalSize + x] = new Color(0f, 0f, 0f, 0f);
                        }
                    }
                }

                float coveragePct = (100f * visiblePixels) / (finalSize * finalSize);
                Debug.Log($"{LogPrefix} Rendered {iconName}.png (256x256 RGBA32): visiblePixels={visiblePixels} ({coveragePct:F1}% coverage)");
                if (visiblePixels < 1500)
                    throw new InvalidOperationException($"Rendered icon '{iconName}' appears blank/empty ({visiblePixels} visible pixels). Ensure Unity is NOT run with -nographics.");

                finalTex.SetPixels(outPx);
                finalTex.Apply(false, false);

                string assetPath = $"{IconsDir}/{iconName}.png";
                File.WriteAllBytes(assetPath, finalTex.EncodeToPNG());
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

                TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100f;
                    importer.sRGBTexture = true;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }

                return assetPath;
            }
            finally
            {
                RenderSettings.ambientMode = prevAmbientMode;
                RenderSettings.ambientSkyColor = prevAmbientSky;
                RenderSettings.ambientEquatorColor = prevAmbientEquator;
                RenderSettings.ambientGroundColor = prevAmbientGround;

                if (rt != null) { rt.Release(); UnityEngine.Object.DestroyImmediate(rt); }
                if (texBlack != null) UnityEngine.Object.DestroyImmediate(texBlack);
                if (texWhite != null) UnityEngine.Object.DestroyImmediate(texWhite);
                if (finalTex != null) UnityEngine.Object.DestroyImmediate(finalTex);
                if (subjectRoot != null) UnityEngine.Object.DestroyImmediate(subjectRoot);
                if (camGo != null) UnityEngine.Object.DestroyImmediate(camGo);
                if (keyLightGo != null) UnityEngine.Object.DestroyImmediate(keyLightGo);
                if (fillLightGo != null) UnityEngine.Object.DestroyImmediate(fillLightGo);
                EditorSceneManager.ClosePreviewScene(previewScene);
            }
        }

        private static Bounds ComputeHierarchyBounds(GameObject root, bool includeParticles)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bool hasBounds = false;
            Bounds total = new Bounds(root.transform.position, Vector3.zero);
            foreach (Renderer r in renderers)
            {
                if (!includeParticles && r is ParticleSystemRenderer)
                    continue;
                Bounds b = r.bounds;
                if (b.size.sqrMagnitude < 1e-8f)
                    continue;
                if (!hasBounds)
                {
                    total = b;
                    hasBounds = true;
                }
                else
                {
                    total.Encapsulate(b);
                }
            }
            if (!hasBounds)
                total = new Bounds(root.transform.position, Vector3.one * 0.5f);
            return total;
        }

        private static Texture2D ReadRenderTexture(RenderTexture rt)
        {
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply(false, false);
            RenderTexture.active = prev;
            return tex;
        }

        // =====================================================================
        // Step 7: Procedural 16-bit PCM WAV AudioClips (44100 Hz mono)
        // =====================================================================

        private static string GeneratePanClangWav()
        {
            const int sampleRate = 44100;
            const float duration = 0.55f;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            // Deterministic cast-iron skillet CLANG: sharp metallic transient + inharmonic bell/plate modes
            float f0 = 512f;
            float[] ratios = { 1.00f, 1.58f, 2.13f, 2.76f, 3.41f, 4.19f, 5.23f, 6.47f };
            float[] amps   = { 0.42f, 0.34f, 0.28f, 0.22f, 0.16f, 0.12f, 0.08f, 0.05f };
            float[] decays = { 5.2f,  6.8f,  8.5f,  11.0f, 14.5f, 18.0f, 23.0f, 28.0f };
            System.Random rng = new System.Random(20260401);

            float prevNoise = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float s = 0f;

                // Subtle attack ramp (1.2ms) so impact feels crisp without DC click
                float attack = Mathf.Clamp01(t / 0.0012f);

                // Inharmonic cast-iron metallic partials with subtle 5.5Hz acoustic shimmer
                for (int m = 0; m < ratios.Length; m++)
                {
                    float freq = f0 * ratios[m];
                    float shimmer = 1f + 0.08f * Mathf.Sin(2f * Mathf.PI * (5.5f + m * 1.3f) * t);
                    float env = Mathf.Exp(-decays[m] * t);
                    s += amps[m] * env * shimmer * Mathf.Sin(2f * Mathf.PI * freq * t + m * 0.7f);
                }

                // Punchy metallic strike transient (first 14ms: high-passed crisp noise + 185Hz body thump)
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float hpNoise = noise - 0.65f * prevNoise;
                prevNoise = noise;
                float transientEnv = Mathf.Exp(-t * 140f);
                float bodyThump = 0.35f * Mathf.Exp(-t * 55f) * Mathf.Sin(2f * Mathf.PI * 185f * t);
                s += 0.45f * transientEnv * hpNoise + bodyThump;

                // Clean tail fade-out over final 35ms
                float tailFade = t > (duration - 0.035f) ? Mathf.Clamp01((duration - t) / 0.035f) : 1f;
                s = (float)Math.Tanh(s * 1.15f) * 0.90f * attack * tailFade;
                samples[i] = s;
            }

            return SaveWavAudioClip("Sfx_PanClang", samples, sampleRate);
        }

        private static string GenerateEquipChimeWav()
        {
            const int sampleRate = 44100;
            const float duration = 0.45f;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            // Rising C-major culinary sparkle chime: C5 -> E5 -> G5 -> C6
            float[] noteFreqs = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float[] noteStarts = { 0.000f, 0.055f, 0.110f, 0.165f };
            float[] noteAmps = { 0.34f, 0.36f, 0.38f, 0.44f };

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float s = 0f;

                for (int n = 0; n < noteFreqs.Length; n++)
                {
                    float nt = t - noteStarts[n];
                    if (nt < 0f) continue;

                    float env = Mathf.Clamp01(nt / 0.005f) * Mathf.Exp(-nt * 9.5f);
                    float f = noteFreqs[n];
                    // Pure bell fundamental + warm 2nd harmonic + sparkling 3rd harmonic
                    float bell = 0.72f * Mathf.Sin(2f * Mathf.PI * f * nt)
                               + 0.20f * Mathf.Exp(-nt * 16f) * Mathf.Sin(2f * Mathf.PI * f * 2f * nt)
                               + 0.08f * Mathf.Exp(-nt * 24f) * Mathf.Sin(2f * Mathf.PI * f * 3f * nt);
                    s += noteAmps[n] * env * bell;
                }

                float tailFade = t > (duration - 0.04f) ? Mathf.Clamp01((duration - t) / 0.04f) : 1f;
                samples[i] = Mathf.Clamp(s * 0.92f * tailFade, -1f, 1f);
            }

            return SaveWavAudioClip("Sfx_EquipChime", samples, sampleRate);
        }

        private static string SaveWavAudioClip(string clipName, float[] samples, int sampleRate)
        {
            string assetPath = $"{AudioDir}/{clipName}.wav";
            using (FileStream fs = new FileStream(assetPath, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int dataBytes = samples.Length * 2;
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);               // PCM chunk size
                bw.Write((short)1);         // AudioFormat = PCM
                bw.Write((short)1);         // Mono
                bw.Write(sampleRate);       // SampleRate
                bw.Write(sampleRate * 2);   // ByteRate
                bw.Write((short)2);         // BlockAlign
                bw.Write((short)16);        // BitsPerSample
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    short pcm = (short)Mathf.RoundToInt(Mathf.Clamp(samples[i], -1f, 1f) * 32767f);
                    bw.Write(pcm);
                }
            }

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            AudioImporter importer = (AudioImporter)AssetImporter.GetAtPath(assetPath);
            if (importer != null)
            {
                importer.forceToMono = true;
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.PCM;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }

            return assetPath;
        }

        // =====================================================================
        // Step 9: Self-Verification of Built AssetBundle
        // =====================================================================

        private static void VerifyBuiltBundle(string bundlePath)
        {
            AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
            if (bundle == null)
                throw new InvalidOperationException($"AssetBundle.LoadFromFile returned null for: {bundlePath}");

            try
            {
                string[] allNames = bundle.GetAllAssetNames();
                Debug.Log($"{LogPrefix} Loaded built bundle ({allNames.Length} assets): {string.Join(", ", allNames)}");

                string[] equipmentPrefabs = { "Hat_GoldenToque", "Hat_FlamingPepperCrown", "Weapon_GoldenCleaver", "Weapon_CastIronPan" };
                foreach (string name in equipmentPrefabs)
                {
                    GameObject go = bundle.LoadAsset<GameObject>(name);
                    if (go == null) throw new InvalidOperationException($"Missing GameObject asset in bundle: {name}");
                    AssertZeroMonoBehaviours(go, name);
                    AssertLayerRecursively(go, CharactersLayer, name);
                }

                string[] vfxPrefabs = { "Vfx_ChefClangBurst", "Pickup_WardrobeGlow" };
                foreach (string name in vfxPrefabs)
                {
                    GameObject go = bundle.LoadAsset<GameObject>(name);
                    if (go == null) throw new InvalidOperationException($"Missing VFX GameObject asset in bundle: {name}");
                    AssertZeroMonoBehaviours(go, name);
                }

                string[] sprites = { "Icon_GoldenToque", "Icon_FlamingPepperCrown", "Icon_GoldenCleaver", "Icon_CastIronPan" };
                foreach (string name in sprites)
                {
                    Sprite sp = bundle.LoadAsset<Sprite>(name);
                    if (sp == null) throw new InvalidOperationException($"Missing Sprite asset in bundle: {name}");
                    if (Mathf.RoundToInt(sp.rect.width) != 256 || Mathf.RoundToInt(sp.rect.height) != 256)
                        throw new InvalidOperationException($"Sprite '{name}' unexpected size: {sp.rect.width}x{sp.rect.height}");
                }

                string[] clips = { "Sfx_PanClang", "Sfx_EquipChime" };
                foreach (string name in clips)
                {
                    AudioClip clip = bundle.LoadAsset<AudioClip>(name);
                    if (clip == null) throw new InvalidOperationException($"Missing AudioClip asset in bundle: {name}");
                    if (clip.length <= 0.1f)
                        throw new InvalidOperationException($"AudioClip '{name}' has invalid length: {clip.length}s");
                }
            }
            finally
            {
                bundle.Unload(true);
            }
        }

        private static void AssertZeroMonoBehaviours(GameObject go, string assetName)
        {
            MonoBehaviour[] mbs = go.GetComponentsInChildren<MonoBehaviour>(true);
            if (mbs.Length > 0)
                throw new InvalidOperationException($"Prefab '{assetName}' has {mbs.Length} MonoBehaviour(s); expected 0.");
        }

        private static void AssertLayerRecursively(GameObject go, int expectedLayer, string assetName)
        {
            if (go.layer != expectedLayer)
                throw new InvalidOperationException($"Prefab '{assetName}' node '{go.name}' has layer {go.layer}; expected {expectedLayer}.");
            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++)
                AssertLayerRecursively(t.GetChild(i).gameObject, expectedLayer, assetName);
        }
    }
}
