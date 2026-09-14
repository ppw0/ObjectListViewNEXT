using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using BrightIdeasSoftware.Design;
using NUnit.Framework;

namespace BrightIdeasSoftware.Tests {
    [TestFixture]
    public class TestDesignTime {
        [Test]
        public void Test_Designer_InitializesOnDesignSurface() {
            using var surface = new DesignSurface(typeof(Form));
            var host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
            var control = (ObjectListView)host.CreateComponent(typeof(ObjectListView));
            Assert.That(host.GetDesigner(control), Is.TypeOf<ObjectListViewDesigner>());
        }

        [Test]
        public void Test_EditorServiceContext_HasCompatibleEditMethod() {
            var context = typeof(ControlDesigner).Assembly.GetType(
                "System.Windows.Forms.Design.EditorServiceContext", throwOnError: true);
            var method = context.GetMethod("EditValue", BindingFlags.Public | BindingFlags.Static,
                null, new[] { typeof(ComponentDesigner), typeof(object), typeof(string) }, null);
            Assert.That(method, Is.Not.Null);
        }

        [Test]
        public void Test_HeaderImageKey_CreatesImageEditor() {
            var property = TypeDescriptor.GetProperties(typeof(OLVColumn))[nameof(OLVColumn.HeaderImageKey)];
            var editor = property.GetEditor(typeof(UITypeEditor));
            Assert.That(editor, Is.Not.Null);
            Assert.That(editor.GetType().FullName, Is.EqualTo("System.Windows.Forms.Design.ImageIndexEditor"));
            Assert.That(editor.GetType().Assembly, Is.SameAs(typeof(ControlDesigner).Assembly));
        }
    }
}
