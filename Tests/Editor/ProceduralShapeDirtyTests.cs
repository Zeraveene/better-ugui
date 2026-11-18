using NUnit.Framework;
using UnityEngine;

namespace Zeraveene.BetterUGUI.Tests
{
    public sealed class ProceduralShapeDirtyTests
    {
        private GameObject _object;
        private ProceduralShape _shape;
        private int _vertices;
        private int _materials;
        private int _geometry;

        [SetUp]
        public void SetUp()
        {
            _object = new GameObject("Dirty notification test", typeof(RectTransform), typeof(ProceduralShape));
            _shape = _object.GetComponent<ProceduralShape>();
            _vertices = _materials = _geometry = 0;
            _shape.RegisterDirtyVerticesCallback(() => _vertices++);
            _shape.RegisterDirtyMaterialCallback(() => _materials++);
            _shape.GeometryChanged += () => _geometry++;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_object);

        [Test]
        public void UnchangedFillPropertiesDoNotNotify()
        {
            _shape.RenderType = _shape.RenderType;
            _shape.FillMethod = _shape.FillMethod;
            _shape.FillAmount = _shape.FillAmount;
            _shape.FillOrigin = _shape.FillOrigin;
            _shape.FillClockwise = _shape.FillClockwise;
            Assert.That(_vertices, Is.Zero);
            Assert.That(_materials, Is.Zero);
            Assert.That(_geometry, Is.Zero);
        }

        [Test]
        public void ChangedFillPropertiesNotifyVerticesOnly()
        {
            _shape.RenderType = ProceduralShapeRenderType.Filled;
            _shape.FillMethod = UnityEngine.UI.Image.FillMethod.Radial90;
            _shape.FillAmount = 0.5f;
            _shape.FillOrigin = 1;
            _shape.FillClockwise = false;
            Assert.That(_vertices, Is.EqualTo(5));
            Assert.That(_materials, Is.Zero);
            Assert.That(_geometry, Is.Zero);
        }

        [Test]
        public void FillAmountComparesAfterClampingAndPreservesSmallChanges()
        {
            _shape.FillAmount = 2f;
            Assert.That(_vertices, Is.Zero);
            _shape.FillAmount = -1f;
            _shape.FillAmount = -2f;
            Assert.That(_shape.FillAmount, Is.Zero);
            Assert.That(_vertices, Is.EqualTo(1));
            _shape.FillAmount = 0.5f;
            _shape.FillAmount = 0.50000006f;
            Assert.That(_shape.FillAmount, Is.EqualTo(0.50000006f));
            Assert.That(_vertices, Is.EqualTo(3));
        }

        [TestCase(UnityEngine.UI.Image.FillMethod.Horizontal, 1)]
        [TestCase(UnityEngine.UI.Image.FillMethod.Vertical, 1)]
        [TestCase(UnityEngine.UI.Image.FillMethod.Radial90, 3)]
        [TestCase(UnityEngine.UI.Image.FillMethod.Radial180, 3)]
        [TestCase(UnityEngine.UI.Image.FillMethod.Radial360, 3)]
        public void FillOriginComparesAfterMethodSpecificClamping(UnityEngine.UI.Image.FillMethod method, int maximum)
        {
            _shape.FillMethod = method;
            _vertices = 0;
            _shape.FillOrigin = -10;
            Assert.That(_vertices, Is.Zero);
            _shape.FillOrigin = 10;
            _shape.FillOrigin = 20;
            Assert.That(_shape.FillOrigin, Is.EqualTo(maximum));
            Assert.That(_vertices, Is.EqualTo(1));
            _shape.FillOrigin = -1;
            _shape.FillOrigin = -2;
            Assert.That(_shape.FillOrigin, Is.Zero);
            Assert.That(_vertices, Is.EqualTo(2));
        }

        [Test]
        public void FillOriginRetainsIndependentValuesWhenSwitchingMethods()
        {
            _shape.FillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            _shape.FillOrigin = 1;
            _shape.FillMethod = UnityEngine.UI.Image.FillMethod.Radial90;
            _shape.FillOrigin = 3;
            _shape.FillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            Assert.That(_shape.FillOrigin, Is.EqualTo(1));
            _shape.FillMethod = UnityEngine.UI.Image.FillMethod.Radial90;
            Assert.That(_shape.FillOrigin, Is.EqualTo(3));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void GeometryScalarNotifiesOnlyWhenClampedValueChanges(bool border)
        {
            System.Action<float> assign = value =>
            {
                if (border) _shape.BorderWidth = value;
                else _shape.FalloffDistance = value;
            };
            assign(-1f);
            assign(-2f);
            Assert.That(_vertices, Is.Zero);
            Assert.That(_materials, Is.Zero);
            Assert.That(_geometry, Is.Zero);
            assign(0.5f);
            assign(0.5f);
            assign(0.50000006f);
            Assert.That(_vertices, Is.EqualTo(2));
            Assert.That(_materials, Is.EqualTo(2));
            Assert.That(_geometry, Is.EqualTo(2));
        }
    }
}
