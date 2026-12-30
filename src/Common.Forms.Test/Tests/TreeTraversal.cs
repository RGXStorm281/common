namespace RobinEpple.Common.Forms.Test.Tests;

using RobinEpple.Common.Forms;
using RobinEpple.Common.Forms.Nodes;
using RobinEpple.Common.Forms.Test.Mocks;

[TestClass]
public class TreeTraversal
{
	[TestMethod]
	public void BreadthFirst_ShouldVisitLayersInOrder()
	{
		// Build the structure.
		var form = new FormBuilder("Test")
			.WithBooleanNode("Boolean")
			.WithTextNode("Text")
			.WithNumberNode("Number")
			.WithFileNode("File")
			.WithTimestampNode("Timestamp")
			.WithCollectionNode(
				"Collection",
				(builder, _) =>
					builder.UseTemplate("CollectionTemplate", builder => builder.WithBooleanNode("InstanceBoolean"))
			)
			.WithTemplatedSection(
				"Template",
				(builder, _) =>
					builder.UseTemplate("SectionTemplate", builder => builder.WithBooleanNode("InstanceBoolean"))
			)
			.WithSection("SubForm", (builder, _) => builder.WithBooleanNode("SubFormBoolean"))
			.Build();

		// Get all nodes.
		var booleanNode = (IBooleanNode)form.Nodes.First(node => node.Name == "Boolean");
		var textNode = (ITextNode)form.Nodes.First(node => node.Name == "Text");
		var numberNode = (INumberNode)form.Nodes.First(node => node.Name == "Number");
		var fileNode = (IFileNode)form.Nodes.First(node => node.Name == "File");
		var timestampNode = (ITimestampNode)form.Nodes.First(node => node.Name == "Timestamp");

		var collectionNode = (ICollectionNode)form.Nodes.First(node => node.Name == "Collection");
		collectionNode.Instantiate(collectionNode.Templates.First());
		collectionNode.Instantiate(collectionNode.Templates.First());
		var collectionInstance1 = collectionNode.Instances.First();
		var collectionInstance2 = collectionNode.Instances.Skip(1).First();
		var collectionInstance1Boolean = (IBooleanNode)
			collectionInstance1.Nodes.First(node => node.Name == "InstanceBoolean");
		var collectionInstance2Boolean = (IBooleanNode)
			collectionInstance2.Nodes.First(node => node.Name == "InstanceBoolean");

		var templateNode = (ITemplateNode)form.Nodes.First(node => node.Name == "Template");
		templateNode.Instantiate(templateNode.Templates.First());
		var templateInstance = templateNode.Instance!;
		var templateInstanceBoolean = (IBooleanNode)
			templateInstance.Nodes.First(node => node.Name == "InstanceBoolean");

		var subFormNode = (IForm)form.Nodes.First(node => node.Name == "SubForm");
		var subFormBoolean = (IBooleanNode)subFormNode.Nodes.First(node => node.Name == "SubFormBoolean");

		// Index nodes according to traversal.
		var indexer = new BreadthFirstIndexer();
		indexer.RunOn(form);

		// Make sure the nodes have been visited in the correct order.
		// Layer 1
		Assert.AreEqual(0, form.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(1, booleanNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(2, textNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(3, numberNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(4, fileNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(5, timestampNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(6, collectionNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(7, templateNode.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(8, subFormNode.Tags[BreadthFirstIndexer.IndexTagName]);
		// Layer 2
		Assert.AreEqual(9, collectionInstance1.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(10, collectionInstance2.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(11, templateInstance.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(12, subFormBoolean.Tags[BreadthFirstIndexer.IndexTagName]);
		// Layer 3
		Assert.AreEqual(13, collectionInstance1Boolean.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(14, collectionInstance2Boolean.Tags[BreadthFirstIndexer.IndexTagName]);
		Assert.AreEqual(15, templateInstanceBoolean.Tags[BreadthFirstIndexer.IndexTagName]);
	}

	[TestMethod]
	public void DepthFirst_ShouldVisitBranchesInOrder()
	{
		// Build the structure.
		var form = new FormBuilder("Test")
			.WithBooleanNode("Boolean")
			.WithTextNode("Text")
			.WithNumberNode("Number")
			.WithFileNode("File")
			.WithTimestampNode("Timestamp")
			.WithCollectionNode(
				"Collection",
				(builder, _) =>
					builder.UseTemplate("CollectionTemplate", builder => builder.WithBooleanNode("InstanceBoolean"))
			)
			.WithTemplatedSection(
				"Template",
				(builder, _) =>
					builder.UseTemplate("SectionTemplate", builder => builder.WithBooleanNode("InstanceBoolean"))
			)
			.WithSection("SubForm", (builder, _) => builder.WithBooleanNode("SubFormBoolean"))
			.Build();

		// Get all nodes.
		var booleanNode = (IBooleanNode)form.Nodes.First(node => node.Name == "Boolean");
		var textNode = (ITextNode)form.Nodes.First(node => node.Name == "Text");
		var numberNode = (INumberNode)form.Nodes.First(node => node.Name == "Number");
		var fileNode = (IFileNode)form.Nodes.First(node => node.Name == "File");
		var timestampNode = (ITimestampNode)form.Nodes.First(node => node.Name == "Timestamp");

		var collectionNode = (ICollectionNode)form.Nodes.First(node => node.Name == "Collection");
		collectionNode.Instantiate(collectionNode.Templates.First());
		collectionNode.Instantiate(collectionNode.Templates.First());
		var collectionInstance1 = collectionNode.Instances.First();
		var collectionInstance2 = collectionNode.Instances.Skip(1).First();
		var collectionInstance1Boolean = (IBooleanNode)
			collectionInstance1.Nodes.First(node => node.Name == "InstanceBoolean");
		var collectionInstance2Boolean = (IBooleanNode)
			collectionInstance2.Nodes.First(node => node.Name == "InstanceBoolean");

		var templateNode = (ITemplateNode)form.Nodes.First(node => node.Name == "Template");
		templateNode.Instantiate(templateNode.Templates.First());
		var templateInstance = templateNode.Instance!;
		var templateInstanceBoolean = (IBooleanNode)
			templateInstance.Nodes.First(node => node.Name == "InstanceBoolean");

		var subFormNode = (IForm)form.Nodes.First(node => node.Name == "SubForm");
		var subFormBoolean = (IBooleanNode)subFormNode.Nodes.First(node => node.Name == "SubFormBoolean");

		// Index nodes according to traversal.
		var indexer = new DepthFirstIndexer();
		indexer.RunOn(form);

		// Make sure the nodes have been visited in the correct order.
		Assert.AreEqual(0, form.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(1, booleanNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(2, textNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(3, numberNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(4, fileNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(5, timestampNode.Tags[DepthFirstIndexer.IndexTagName]);
		// Branch 1
		Assert.AreEqual(6, collectionNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(7, collectionInstance1.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(8, collectionInstance1Boolean.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(9, collectionInstance2.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(10, collectionInstance2Boolean.Tags[DepthFirstIndexer.IndexTagName]);
		// Branch 2
		Assert.AreEqual(11, templateNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(12, templateInstance.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(13, templateInstanceBoolean.Tags[DepthFirstIndexer.IndexTagName]);
		// Branch 3
		Assert.AreEqual(14, subFormNode.Tags[DepthFirstIndexer.IndexTagName]);
		Assert.AreEqual(15, subFormBoolean.Tags[DepthFirstIndexer.IndexTagName]);
	}
}
