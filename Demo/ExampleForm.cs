using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BrightIdeasSoftware;

namespace ObjectListViewDemo {
    public sealed class ExampleForm : Form {
        public ExampleForm() {
            InitializeExamples();
        }

        private void InitializeExamples() {
            Text = "ObjectListViewNEXT examples";
            ClientSize = new Size(900, 600);

            var people = new[] {
                new Person { Name = "Alice", Occupation = "Engineer", Progress = 75 },
                new Person { Name = "Boris", Occupation = "Designer", Progress = 40 },
                new Person { Name = "Clara", Occupation = "Engineer", Progress = 95 }
            };
            var list = new ObjectListView {
                CellEditActivation = ObjectListView.CellEditActivateMode.DoubleClick,
                Dock = DockStyle.Fill,
                FullRowSelect = true,
                ShowGroups = false,
                UseFiltering = true,
                View = View.Details
            };
            list.AllColumns.AddRange(new[] {
                new OLVColumn("Name", nameof(Person.Name)) { Width = 220 },
                new OLVColumn("Occupation", nameof(Person.Occupation)) { Width = 220 },
                new OLVColumn("Progress (0–100)", nameof(Person.Progress)) {
                    Renderer = new BarRenderer(0, 100), Width = 240
                }
            });
            list.RebuildColumns();
            list.SetObjects(people);
            list.CellEditValidating += (_, e) => {
                if (e.Column.AspectName == nameof(Person.Progress) &&
                    (!int.TryParse(Convert.ToString(e.NewValue), out int progress) || progress < 0 || progress > 100)) {
                    e.Cancel = true;
                }
            };

            var filter = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Filter by name, occupation or progress" };
            filter.TextChanged += (_, _) => {
                list.ModelFilter = TextMatchFilter.Contains(list, filter.Text);
            };
            var instructions = new Label {
                AutoSize = false, Dock = DockStyle.Bottom, Height = 44,
                Text = "Double-click a cell to edit; Enter commits and Escape cancels. Progress accepts 0–100. Clear the filter to show every row."
            };
            var listPage = new TabPage("Filtering, editing and rendering");
            listPage.Controls.Add(list);
            listPage.Controls.Add(filter);
            listPage.Controls.Add(instructions);

            var root = new Node { Name = "Projects" };
            root.Children.Add(new Node { Name = "ObjectListViewNEXT" });
            root.Children[0].Children.Add(new Node { Name = "Port regression tests" });
            root.Children[0].Children.Add(new Node { Name = "Preserve examples" });
            root.Children.Add(new Node { Name = "Documentation" });
            var tree = new TreeListView {
                CanExpandGetter = model => ((Node)model).Children.Count > 0,
                ChildrenGetter = model => ((Node)model).Children,
                Dock = DockStyle.Fill,
                FullRowSelect = true,
                ShowGroups = false,
                View = View.Details
            };
            tree.AllColumns.Add(new OLVColumn("Project / task", nameof(Node.Name)) { Width = 700 });
            tree.RebuildColumns();
            tree.Roots = new[] { root };
            var treePage = new TabPage("Tree");
            treePage.Controls.Add(tree);

            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(listPage);
            tabs.TabPages.Add(treePage);
            Controls.Add(tabs);
        }

        [STAThread]
        public static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ExampleForm());
        }
    }

    public sealed class Node {
        public List<Node> Children { get; } = new List<Node>();
        public string Name { get; set; }
    }

    public sealed class Person {
        public string Name { get; set; }
        public string Occupation { get; set; }
        public int Progress { get; set; }
    }
}
