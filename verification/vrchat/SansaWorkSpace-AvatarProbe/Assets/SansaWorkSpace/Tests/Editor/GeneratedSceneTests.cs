using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SansaWorkSpace.AvatarProbe.Tests
{
    /// <summary>
    /// Read-only assertions for a generated AV01 scene in an isolated verification project.
    /// Run after generation, separately from unit tests. No source scene is saved or edited.
    /// </summary>
    [TestFixture]
    [Category("AvatarProbeIntegration")]
    public sealed class GeneratedSceneTests
    {
        private const string ScenePath = "Assets/SansaWorkSpace/Generated/AV01/AV-01-AvatarProbe.unity";
        private Scene scene;
        private bool openedByTest;

        [SetUp]
        public void OpenGeneratedScene()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), Is.Not.Null,
                "Generate AV01 in a disposable verification project before running integration tests.");
            scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
                openedByTest = true;
            }
        }

        [TearDown]
        public void CloseGeneratedScene()
        {
            if (openedByTest && scene.IsValid() && scene.isLoaded)
                EditorSceneManager.CloseScene(scene, true);
            openedByTest = false;
        }

        /// <summary>Finds the single expected avatar root without depending on SDK assembly names.</summary>
        private GameObject AvatarRoot()
        {
            var roots = scene.GetRootGameObjects().Where(root =>
                root.GetComponents<Component>().Any(c =>
                    c != null && c.GetType().Name == "VRCAvatarDescriptor")).ToArray();
            Assert.That(roots, Has.Length.EqualTo(1), "Expected exactly one avatar descriptor root.");
            return roots[0];
        }

        [Test]
        [Description("GEN-I-001: generated scene can be loaded; check avatar and missing scripts")]
        public void GEN_I_001_SceneLoads()
        {
            Assert.That(scene.isLoaded, Is.True);
            Assert.That(AvatarRoot(), Is.Not.Null);
            foreach (var root in scene.GetRootGameObjects())
                foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject),
                        Is.Zero, "Missing script at " + transform.name);
        }

        [Test]
        [Description("GEN-I-002: initial AV01 tablet structure and white material")]
        public void GEN_I_002_TabletProperties()
        {
            var avatar = AvatarRoot();
            var tablets = Enumerable.Range(0, avatar.transform.childCount)
                .Select(i => avatar.transform.GetChild(i))
                .Where(t => t.name == "TabletProbe").ToArray();
            Assert.That(tablets, Has.Length.EqualTo(1));
            var tablet = tablets[0];
            Assert.That(Vector3.Distance(tablet.localPosition, new Vector3(0.4f, 1.2f, 0.4f)), Is.LessThan(0.00001f));
            Assert.That(Quaternion.Angle(tablet.localRotation, Quaternion.identity), Is.LessThan(0.001f));
            Assert.That(Vector3.Distance(tablet.localScale, new Vector3(0.32f, 0.20f, 0.01f)), Is.LessThan(0.00001f));
            Assert.That(tablet.GetComponent<Collider>(), Is.Null);
            Assert.That(tablet.GetComponent<MeshFilter>(), Is.Not.Null);
            var renderer = tablet.GetComponent<MeshRenderer>();
            Assert.That(renderer, Is.Not.Null);
            Assert.That(renderer.sharedMaterial, Is.Not.Null);
            Assert.That(renderer.sharedMaterial.shader.name, Is.EqualTo("Unlit/Color"));
            Assert.That(renderer.sharedMaterial.color, Is.EqualTo(Color.white));
        }
    }
}
