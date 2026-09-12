# ObjectListView

ObjectListView (OLV) is a third-party WinForms control/library that builds on
the standard .NET ListView. Its main purpose is to let you display C# objects
directly rather than manually constructing ListViewItem and ListViewSubItem
objects.

For example, with a normal ListView, you might write:

```
foreach (var customer in customers)
{
    var item = new ListViewItem(customer.Name);
    item.SubItems.Add(customer.Email);
    item.SubItems.Add(customer.Age.ToString());

    listView1.Items.Add(item);
}
```

With ObjectListView, you configure columns to correspond to properties:

```
nameColumn.AspectName = "Name";
emailColumn.AspectName = "Email";
ageColumn.AspectName = "Age";

objectListView1.SetObjects(customers);
```

Where your model could simply be

```
public class Customer
{
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
}
```

The important conceptual difference is that with ListView, your code creates
ListViewItems based on your objects, which are incorporated into ListView. With
ObjectListView, your objects are incorporated into the OLV control first, and
your rows and columns are automatically generated based on that.

OLV also adds quite a lot beyond this basic object mapping: sorting, grouping,
filtering, editable cells, checkboxes, images, custom renderers, virtual lists
for large datasets, and TreeListView for hierarchical data.

# ObjectListViewNEXT

The purpose of this fork is to introduce small, incremental, but important
changes to modernize the project as well as address certain performance
problems that have been present since the project's inception.

The solution contains

* the [project file](ObjectListView/ObjectListViewNEXT.csproj),
* the [modern demo project](cs/trunk/Demo/Demo.csproj), and
* the [NUnit regression suite](cs/trunk/Tests/Tests.csproj).

Application reference and build instructions are included below.

## Build and run

Requirements

* .NET 10 SDK (>= 10.0.401)
* Windows 10 (>= 10.0.19041.0)

To build and run this project, run these commands from the repository root:

```powershell
dotnet restore cs\trunk\ObjectListViewNEXT.sln --configfile NuGet.Config --locked-mode -warnaserror
dotnet build cs\trunk\ObjectListViewNEXT.sln -c Debug --no-restore -warnaserror
dotnet test cs\trunk\Tests\Tests.csproj -c Debug --no-build --no-restore
dotnet run --project cs\trunk\Demo\Demo.csproj -c Debug --no-build
```

## NuGet

The NuGet package ID is `ObjectListViewNEXT`. The project and repository links
point to this fork. Builds create packages locally.

## Updating dependencies

SDK roll-forward is disabled so builds use the pinned SDK. When
changing package references, run restore without `--locked-mode`, review the
changed `packages.lock.json` files, and then commit those lock-file changes.

When upgrading the .NET SDK, update `global.json` explicitly.

For IDE use, the solution metadata requires Visual Studio 2026 or later. The
pinned SDK may require a newer servicing release. Visual Studio is not required
for command-line builds.
