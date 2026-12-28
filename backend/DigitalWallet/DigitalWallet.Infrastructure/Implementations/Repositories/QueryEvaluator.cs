using DigitalWallet.Application.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Implementations.Repositories
{
    internal static class QueryEvaluator
    {
        public static IQueryable<TIn> ApplyCriteria<TIn, TOut>(
            IQueryable<TIn> inputQuery,
            BaseSpecification<TIn, TOut> specification)
            where TIn : class
            where TOut : class
        {
            if (specification.Criteria is not null)
                inputQuery = inputQuery.Where(specification.Criteria);

            foreach (var include in specification.Includes)
                inputQuery = inputQuery.Include(include);

            return inputQuery;
        }

        public static IQueryable<TOut> CreateQuery<TIn, TOut>(IQueryable<TIn> inputQuery,

            BaseSpecification<TIn, TOut> specification
            )
            where TIn : class
            where TOut : class
        {

            inputQuery = ApplyCriteria(inputQuery, specification);
            
            var projectedQuery = inputQuery.Select(specification.Projection);
            return projectedQuery;

        }

    }
}
