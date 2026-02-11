using System.Diagnostics.CodeAnalysis;

namespace Helpers
{
    [AttributeUsage(AttributeTargets.All)]
    public class OrderByAttribute : Attribute
    {
        public static readonly OrderByAttribute Default = new OrderByAttribute();

        public virtual long OrderBy => OrderByValue;

        protected long OrderByValue { get; set; }

        public OrderByAttribute()
            : this(0)
        {
        }

        public OrderByAttribute(long orderBy)
        {
            OrderByValue = orderBy;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj != null && obj is OrderByAttribute descriptionAttribute)
            {
                return descriptionAttribute.OrderBy == OrderBy;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return OrderBy.ToString().GetHashCode();
        }

        public override bool IsDefaultAttribute()
        {
            return Equals(Default);
        }
    }
}


