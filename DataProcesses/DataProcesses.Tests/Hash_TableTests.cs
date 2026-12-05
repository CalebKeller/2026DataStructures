namespace DataProcesses.Tests;

public class Hash_TableTests
{
    [Fact]
    public void AdditionAndPrinting()
    {
        Hash_Table hash_Table = new Hash_Table(5);

        hash_Table.Set("test1", 5);
        hash_Table.Set("test2", 50);
        hash_Table.Set("test3", 13);

        hash_Table.PrintTable().ShouldBe(
    $"0: | null |{Environment.NewLine}" +
    $"1: [test1 = 5] {Environment.NewLine}" +
    $"2: [test3 = 13] {Environment.NewLine}" +
    $"3: | null |{Environment.NewLine}" +
    $"4: [test2 = 50] ");
    }

    [Fact]
    public void RemoveWorks()
    {
        Hash_Table hash_Table = new Hash_Table(5);

        hash_Table.Set("test1", 5);
        hash_Table.Set("test2", 50);
        hash_Table.Set("test3", 13);

        hash_Table.Remove("test3");

        hash_Table.PrintTable().ShouldBe(
        $"0: | null |{Environment.NewLine}" +
        $"1: [test1 = 5] {Environment.NewLine}" +
        $"2: | null |{Environment.NewLine}" +
        $"3: | null |{Environment.NewLine}" +
        $"4: [test2 = 50] ");
    }

    [Fact]
    public void HashWorks()
    {
        // Given
    
        // When
    
        // Then
    }
}