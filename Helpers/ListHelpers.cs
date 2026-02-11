using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Helpers
{
    public static class ListHelpers
    {
        public static void MergeLists<TTarget>(IList Source, IList<TTarget> Target,
            Func<object, TTarget> createMethod, Action<object, TTarget> updateMethod)
            where TTarget : class
        {
            if (Source.Count > Target.Count)
            {
                // adding
                int start = Target.Count;
                for (int index = start; index < Source.Count; index++)
                {
                    var item = Source[index];
                    if (item != null)
                    {
                        var child = createMethod(item);
                        Target.Add(child);
                    }
                }
                if (start > 0)
                {
                    for (int index = 0; index < start; index++)
                    {
                        var item = Source[index];
                        if (item != null)
                        {
                            updateMethod(item, Target[index]);
                        }
                    }
                }
            }
            else if (Source.Count < Target.Count)
            {
                if (Source.Count == 0)
                {
                    Target.Clear();
                    return;
                }

                // removing
                while (Target.Count > Source.Count)
                    Target.RemoveAt(Target.Count - 1);

                for (int index = 0; index < Source.Count; index++)
                {
                    var item = Source[index];
                    if (item != null)
                        updateMethod(item, Target[index]);
                }
            }
            else
            {
                for (int index = 0; index < Source.Count; index++)
                {
                    var item = Source[index];
                    if (item != null)
                        updateMethod(item, Target[index]);
                }
            }
        }

        public static void UpdateList<TTarget>(IList<TTarget> Source, IList<TTarget> Target)
            where TTarget : class
        {
            var toBeRemoved = Target.Where(x => !Source.Contains(x)).ToList();
            foreach (var item in toBeRemoved)
            {
                Target.Remove(item);
            }
            if (Target.Count == 0)
            {

            }
            int index = 0;
            foreach (var item in Source)
            {
                if (Target.Contains(item))
                    index = Target.IndexOf(item) + 1;
                else
                {
                    Target.Insert(index, item);
                    index++;
                }
            }
        }

        public static void UpdateList<TTarget>(IList<TTarget> Source, IList<TTarget> Target, Func<TTarget, TTarget, bool> predicate)
            where TTarget : class
        {
            List<TTarget> toBeRemoved = [];
            List<TTarget> updated = [];
            foreach (var sourceItem in Source)
            {
                var existing = Target.FirstOrDefault(x => predicate(x, sourceItem));
                if (existing == null)
                {
                    Target.Add(sourceItem);
                    updated.Add(sourceItem);
                }
                else
                {
                    updated.Add(existing);
                    sourceItem.CopyProperties(existing);
                }
            }

            foreach (var item in Target)
            {
                if (!updated.Contains(item))
                    toBeRemoved.Add(item);
            }

            foreach (var item in toBeRemoved)
            {
                Target.Remove(item);
            }
        }

        public static bool HasData([NotNullWhen(true)] this ICollection? list)
        {
            return list != null && list.Count > 0;
        }

        public static bool HasItems([NotNullWhen(true)] this ICollection? list)
        {
            return list.HasData();
        }

        public static bool IsEmpty(this ICollection? list)
        {
            return list == null || list.Count == 0;
        }

        public static void RemoveWhere<T>(this IList<T> list, Func<T, bool> where)
        {
            var all = list.Where(where).ToList();
            foreach (var item in all)
            {
                list.Remove(item);
            }
        }

        public static void BubbleToTop<T>(this IList<T> list, T item)
        {
            var index = list.IndexOf(item);
            if (index > 0)
            {
                list.RemoveAt(index);
                list.Insert(0, item);
            }
        }
    }
}
