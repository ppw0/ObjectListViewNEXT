# ObjectListView

ObjectListView (OLV) is a third-party WinForms control/library that builds on the standard .NET ListView. Its main purpose is to let you display C# objects directly rather than manually constructing ListViewItem and ListViewSubItem objects.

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

The important conceptual difference is that with ListView, your code creates ListViewItems based on your objects, which are incorporated into ListView. With ObjectListView, your objects are incorporated into the OLV control first, and your rows and columns are automatically generated based on that.

OLV also adds quite a lot beyond this basic object mapping: sorting, grouping, filtering, editable cells, checkboxes, images, custom renderers, virtual lists for large datasets, and TreeListView for hierarchical data.

# ObjectListViewNEXT

The purpose of this fork is to introduce small, incremental, but important changes to modernize the project as well as address certain performance problems that have been present since the project's inception.
