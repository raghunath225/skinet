using System;
using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T> 
{
Expression<Func<T, bool>>? Criteria { get; }
Expression<Func<T, Object>>? OrderBy { get; }
Expression<Func<T, Object>>? OrderByDescending { get; }
bool isDistinct { get; }
int Take { get; }
int skip { get; }
bool IsPagingEnabled { get; }
    IQueryable<T> ApplyCriteria(IQueryable<T> query);
}
public interface ISpecification<T, TOutput> : ISpecification<T>
{
    Expression<Func<T, TOutput?>>? Select { get; }
}