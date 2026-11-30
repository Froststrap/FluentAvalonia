namespace FluentAvalonia.UI.Controls;

/// <summary>
/// Provides methods that support mapping between an item's unique identifier and index
/// </summary>
public interface IFAKeyIndexMapping
{
    /// <summary>
    /// Retrieves the unique identifier (key) for the item at the specified index
    /// </summary>
    /// <param name="index">The index of the item to get the key for</param>
    /// <returns>The unique identifier (key) for the item at the specified _index_</returns>
    string KeyFromIndex(int index);
}
