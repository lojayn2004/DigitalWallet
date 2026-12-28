using System.Linq.Expressions;

namespace DigitalWallet.Application.Contracts
{
    public class BaseSpecification<TIn, Tout>
        where TIn : class
        where Tout : class
    {
        public Expression<Func<TIn, bool>>? Criteria { get; protected init; }

        public List<Expression<Func<TIn, object>>> Includes { get; } = new();

        public Expression<Func<TIn, Tout>> Projection { get; protected set; }



        protected BaseSpecification(Expression<Func<TIn, bool>>? criteria)
        {
            if (criteria is not null)
                Criteria = criteria;
        }

        protected void AddInclude(Expression<Func<TIn, object>> include)
        {
            Includes.Add(include);
        }


     


    }
}
