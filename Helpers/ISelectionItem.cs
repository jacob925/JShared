using System.Collections;

namespace Helpers
{
    public interface ISelectionItemList
    {
    }

    public interface ISelectionItem
    {
        IList ChildItems { get; }
        string Title { get; }
    }
}
