namespace DataProcesses.Tests;

public class Hash_TableTests
{
    public Hash_Table basicHashTable;
    public Hash_TableTests()
    {
        basicHashTable = new Hash_Table(5);

        basicHashTable.Set("test1", 5);
        basicHashTable.Set("test2", 50);
        basicHashTable.Set("test3", 13);
    }
    
    [Fact]
    public void AdditionAndPrinting()
    {
        basicHashTable.PrintTable().ShouldBe(
    $"0: | null |{Environment.NewLine}" +
    $"1: [test1 = 5] {Environment.NewLine}" +
    $"2: [test3 = 13] {Environment.NewLine}" +
    $"3: | null |{Environment.NewLine}" +
    $"4: [test2 = 50] ");
    }

    [Fact]
    public void RemoveWorks()
    {
        basicHashTable.Remove("test3");

        basicHashTable.PrintTable().ShouldBe(
        $"0: | null |{Environment.NewLine}" +
        $"1: [test1 = 5] {Environment.NewLine}" +
        $"2: | null |{Environment.NewLine}" +
        $"3: | null |{Environment.NewLine}" +
        $"4: [test2 = 50] ");
    }

    [Fact]
    public void GetWorks()
    {
        basicHashTable.Get("test1").ShouldBe(5);
    }

    [Fact]
    public void KeysWorks()
    {
        basicHashTable.Keys()[0].ShouldBe("test1");
        basicHashTable.Keys()[1].ShouldBe("test3");
        basicHashTable.Keys()[2].ShouldBe("test2");
    }

    [Fact]
    public void ContainsKeyWorks()
    {
        basicHashTable.ContainsKey("test1").ShouldBeTrue();
        basicHashTable.ContainsKey("test00").ShouldBeFalse();
    }
}
