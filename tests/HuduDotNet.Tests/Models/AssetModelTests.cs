using HuduDotNet.Models.Assets;

namespace HuduDotNet.Tests.Models;

public class AssetModelTests
{
    #region GetFieldValue

    [Fact]
    public void GetFieldValue_ExistingField_ReturnsValue()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "server-01" }]
        };

        Assert.Equal("server-01", asset.GetFieldValue("Hostname"));
    }

    [Fact]
    public void GetFieldValue_CaseInsensitive_ReturnsValue()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "server-01" }]
        };

        Assert.Equal("server-01", asset.GetFieldValue("hostname"));
        Assert.Equal("server-01", asset.GetFieldValue("HOSTNAME"));
    }

    [Fact]
    public void GetFieldValue_MissingField_ReturnsNull()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "server-01" }]
        };

        Assert.Null(asset.GetFieldValue("NonExistent"));
    }

    [Fact]
    public void GetFieldValue_EmptyFields_ReturnsNull()
    {
        var asset = new Asset();

        Assert.Null(asset.GetFieldValue("Anything"));
    }

    #endregion

    #region SetFieldValue

    [Fact]
    public void SetFieldValue_ExistingField_UpdatesValue()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "old-value" }]
        };

        asset.SetFieldValue("Hostname", "new-value");

        Assert.Single(asset.Fields);
        Assert.Equal("new-value", asset.GetFieldValue("Hostname"));
    }

    [Fact]
    public void SetFieldValue_ExistingField_CaseInsensitive_UpdatesValue()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "old-value" }]
        };

        asset.SetFieldValue("hostname", "new-value");

        Assert.Single(asset.Fields);
        Assert.Equal("new-value", asset.Fields[0].Value);
    }

    [Fact]
    public void SetFieldValue_NewField_AddsField()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "server-01" }]
        };

        asset.SetFieldValue("IP Address", "192.168.1.1");

        Assert.Equal(2, asset.Fields.Count);
        Assert.Equal("192.168.1.1", asset.GetFieldValue("IP Address"));
    }

    [Fact]
    public void SetFieldValue_NullValue_SetsToNull()
    {
        var asset = new Asset
        {
            Fields = [new AssetFieldValue { Label = "Hostname", Value = "server-01" }]
        };

        asset.SetFieldValue("Hostname", null);

        Assert.Null(asset.GetFieldValue("Hostname"));
    }

    #endregion
}
